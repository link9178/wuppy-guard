using Godot;
using System.Text.Json;
using static System.MathF;

namespace WuppyGuard;

// Each rig carries its own input state. All texture coordinates below refer to
// original, already-baked pixels. The spring never stretches the two lobes.
internal sealed class CatTuft {
    static readonly Dictionary<string,float[][]> tracks=ReadTracks();
    static Dictionary<string,float[][]> ReadTracks(){
        using var s=typeof(CatTuft).Assembly.GetManifestResourceStream("Cat/tuft-track.json")!;
        return JsonSerializer.Deserialize<Dictionary<string,float[][]>>(s)!;
    }
    const float Hold=.23f, Period=.25f;
    readonly Node2D parent;
    readonly Sprite2D body;
    readonly CanvasLayer overlay;
    readonly Polygon2D tip;
    readonly Line2D strand;
    readonly ShaderMaterial ink;
    readonly Vector2[] curve=new Vector2[19];
    readonly Func<Texture2D> source;
    readonly ShaderMaterial scalp;
    readonly Dictionary<string,float[][]> poses;
    readonly bool hat;
    Vector2 anchor,pressed,pointer,drag,velocity,released;
    float angle,turn,releaseTurn,hold,age,envelope;
    bool available,down,dragged;
    public bool Active => (down && hold>=Hold) || released!=Vector2.Zero;

    // Locally compress the tuft at its joint as it lifts, keeping the brim and
    // forehead attached. At rest the original sprite has no material override.
    static readonly Shader compress=new(){Code="""
        shader_type canvas_item;
        uniform vec2 joint;
        uniform vec2 up_axis;
        uniform float lift;
        uniform float span;
        void fragment(){
            vec2 q=UV/TEXTURE_PIXEL_SIZE-joint;
            float x=abs(dot(q,vec2(-up_axis.y,up_axis.x)));
            float y=dot(q,up_axis);
            float band=1.0-smoothstep(span-6.0,span+5.0,x);
            float offset=smoothstep(-3.0,3.0,y)*(1.0-smoothstep(4.0,35.0,y));
            vec2 uv=UV+up_axis*(lift*band*offset)*TEXTURE_PIXEL_SIZE;
            COLOR=texture(TEXTURE,uv);
        }
        """};

    // The ribbon includes transparent margins. Integrate core and rim over one
    // display pixel so the white centre stays continuous at low render scales.
    static readonly Shader inkShader=new(){Code="""
        shader_type canvas_item;
        uniform float diameter;
        float coverage(float d, float r, float pixel){
            return clamp((min(d+pixel*.5,r)-max(d-pixel*.5,-r))/pixel,0.0,1.0);
        }
        void fragment(){
            float v=(UV.y-.5)*8.0;
            float pixel=max(.001,length(vec2(dFdx(v),dFdy(v))));
            float edge=coverage(v,diameter*.5,pixel);
            float middle=coverage(v,diameter*.26,pixel);
            COLOR=vec4(mix(COLOR.rgb,vec3(1.0,.985,.965),middle/max(edge,.001)),COLOR.a*edge);
        }
        """};

    public CatTuft(Node2D root,Sprite2D sprite,string skin,Func<Texture2D> texture){
        parent=root; body=sprite; source=texture;
        hat=skin=="moon";
        poses=new[]{"idle","rest","play","low"}.ToDictionary(k=>k,k=>tracks[skin+"-"+k]);
        scalp=new ShaderMaterial{Shader=compress};
        scalp.SetShaderParameter("span",hat?26f:23f);
        ink=new ShaderMaterial{Shader=inkShader};
        strand=new Line2D{Name="CatStrand",Width=8,Material=ink,Visible=false,
            TextureMode=Line2D.LineTextureMode.Stretch,DefaultColor=new Color(hat?"#513828":"#211f38")};
        // Only the moving tuft crosses the card hand and camp controls.
        overlay=new CanvasLayer{Name="CatTuftLayer",Layer=80,Visible=false};
        root.AddChild(overlay);
        overlay.AddChild(strand);
        // Silhouette cut along the ink on play frame zero, in atlas pixels.
        Vector2[] uv=hat?
            [new(195,87),new(184,86),new(180,83),new(170,79),new(166,76),
             new(168,71),new(173,67),new(180,65),new(187,65),new(195,69),
             new(201,66),new(211,65),new(219,68),new(224,73),new(224,76),
             new(218,79),new(212,83),new(209,86)]:
            [new(213,137),new(204,136),new(198,134),new(190,132),new(188,129),
             new(193,117),new(202,115),new(213,118),new(221,114),new(230,116),
             new(235,124),new(232,128),new(226,132),new(221,136)];
        var pivot=hat?new Vector2(196,86):new Vector2(213,136);
        tip=new Polygon2D{Name="CatTuft",Polygon=uv.Select(p=>p-pivot).ToArray(),UV=uv,
            TextureFilter=CanvasItem.TextureFilterEnum.LinearWithMipmaps,Antialiased=true,Visible=false};
        overlay.AddChild(tip);
    }

    public bool Contains(Vector2 screen){
        if(!available || !body.IsVisibleInTree())return false;
        var transform=parent.GetGlobalTransformWithCanvas();
        var r=new Vector2(hat?30:27,17).Max(new Vector2(12,10)/transform.Scale.Abs());
        var local=transform.AffineInverse()*screen-anchor;
        return ((local.Rotated(-angle)+Vector2.Down*10)/r).LengthSquared()<=1;
    }
    public bool Input(InputEvent e){
        if(down && e is InputEventMouseMotion motion){
            pointer=motion.Position;
            return dragged;
        }
        if(e is not InputEventMouseButton {ButtonIndex:MouseButton.Left} b)return false;
        if(b.Pressed){
            if(!Contains(b.Position))return false;
            down=true; dragged=false; hold=0;
            pressed=pointer=b.Position;
            // Let Guard remember the click until this becomes a real drag.
            return false;
        }
        if(!down)return false;
        down=false;
        if(!dragged)return false;
        dragged=false;
        released=drag;
        releaseTurn=turn;
        age=0; velocity=Vector2.Zero;
        return true;
    }
    public void Cancel(){
        available=down=dragged=false;
        hold=turn=age=envelope=0;
        drag=velocity=released=Vector2.Zero;
        Hide();
    }
    void Hide(){
        if(!tip.Visible)return;
        overlay.Visible=tip.Visible=strand.Visible=false;
        body.Material=null;
    }
    void Spring(float dt){
        var transform=parent.GetGlobalTransformWithCanvas();
        if(!dragged && transform.AffineInverse().BasisXform(pointer-pressed).LengthSquared()<25)return;
        dragged=true;
        envelope=0;
        released=Vector2.Zero;

        // Aim the centre of the two lobes at the cursor relative to the current
        // animated joint. Spring lag is transient even at full viewport reach.
        var aim=transform.AffineInverse()*pointer-anchor;
        var target=aim-aim.Normalized()*Min(10,aim.Length());
        const float damping=48,frequency=20;
        var offset=drag-target;
        float decay=Exp(-damping*dt),c=Cos(frequency*dt),s=Sin(frequency*dt)/frequency;
        var rate=velocity+offset*damping;
        drag=target+(offset*c+rate*s)*decay;
        velocity=(velocity*c-(rate*damping+offset*(frequency*frequency))*s)*decay;
        turn=Mathf.AngleDifference(angle,Vector2.Up.AngleTo(drag))*Min(1,drag.Length()/22);
    }
    void Recoil(float dt){
        if(released==Vector2.Zero)return;
        age+=dt;
        float strength=Min(1,released.Length()/100);
        float span=parent.GetGlobalTransformWithCanvas().BasisXform(released).Length();
        float snap=.145f-.04f*strength+.095f*Min(1,span/1000);
        if(age<snap){
            float t=age/snap;
            drag=released*((1-t)*(1-t)*(1+2*t));
            turn=releaseTurn*(1-t*t);
            return;
        }
        drag=Vector2.Zero;
        float time=age-snap;
        if(time>=3*Period){
            released=Vector2.Zero;
            turn=envelope=0;
            return;
        }
        envelope=.78f*Sqrt(strength)*Exp(-3.7f*time);
        turn=(released.X<0?1:-1)*envelope*Sin(Tau*time/Period);
    }
    public void Pose(string name,int frame,float dt,bool enabled){
        if(!enabled || !poses.TryGetValue(name,out var clip)){
            if(available)Cancel();
            return;
        }
        available=true;
        var joint=clip[frame];
        Vector2 p=new(joint[0],joint[1]);
        anchor=body.Position+p;
        angle=joint[2];
        if(down)hold+=dt;
        if(down && hold>=Hold)Spring(dt);
        if(!dragged)Recoil(dt);
        float length=drag.Length();
        tip.Position=anchor+drag;
        tip.Rotation=angle+turn;
        float lift=Min(1,Max(length/8,Max(envelope,Abs(turn))*4));
        if(lift<.01f){Hide();return;}
        overlay.Transform=parent.GetGlobalTransformWithCanvas();
        if(!tip.Visible){
            tip.Texture??=source();
            overlay.Visible=tip.Visible=true;
            body.Material=scalp;
        }
        scalp.SetShaderParameter("joint",body.RegionRect.Position+p);
        scalp.SetShaderParameter("up_axis",Vector2.Up.Rotated(angle));
        scalp.SetShaderParameter("lift",lift*(hat?19f:17f));
        tip.SelfModulate=new Color(1,1,1,Min(1,2*lift));
        strand.Visible=length>1;
        if(length<=1)return;
        float tension=length/(length+75);
        var normal=drag.Normalized().Orthogonal();
        float curl=Min(length*.23f,24)*(1-tension);
        var first=anchor+Vector2.Up.Rotated(angle)*curl;
        var second=anchor+drag*.71f+normal*curl*.55f;
        for(int i=0;i<curve.Length;i++)
            curve[i]=anchor.BezierInterpolate(first,second,tip.Position,i/(curve.Length-1f));
        strand.Points=curve;
        ink.SetShaderParameter("diameter",3.25f*(1-.28f*tension));
    }
}
