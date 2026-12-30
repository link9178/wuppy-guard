using Godot;
using static System.MathF;

namespace WuppyGuard;

internal sealed class Cowlick {
    const float HoldTime=.23f;
    static readonly float[] Widths=[5f,3.15f,1.15f];
    Sprite2D hair=null!,blush=null!;
    Sprite2D[] hearts=null!;
    readonly Line2D[] strand=new Line2D[Widths.Length];
    readonly Vector2[] points=new Vector2[21];
    Vector2 anchor,pointer,drag,velocity,release,hitSize;
    float tilt,releaseTilt;
    float hold,peak,elapsed,expression,hitHeight;
    bool held,available;
    int reaction;
    internal bool Blushing=>held || expression>.02f;

    public void Attach(Sprite2D tip,Sprite2D cheeks,Sprite2D[] effects,Vector2 size,float height){
        hair=tip;
        blush=cheeks;
        hearts=effects;
        hitSize=size+new Vector2(7,6);
        hitHeight=height;
        var parent=hair.GetParent();
        var colors=new[]{"#493242","#cfb1ac","#ffe3cf"};
        for(int i=0;i<strand.Length;i++){
            var line=new Line2D{Name="HairStrand"+i,Width=Widths[i],DefaultColor=new Color(colors[i]),
                Antialiased=true,Visible=false,BeginCapMode=Line2D.LineCapMode.Round,EndCapMode=Line2D.LineCapMode.Round};
            parent.AddChild(line);
            parent.MoveChild(line,hair.GetIndex());
            strand[i]=line;
        }
    }

    public bool Input(InputEvent evt){
        if(held && evt is InputEventMouseMotion move){
            pointer=move.Position;
            return true;
        }
        if(evt is not InputEventMouseButton {ButtonIndex:MouseButton.Left} mouse)return false;
        if(!mouse.Pressed && held){
            held=false;
            release=drag;
            releaseTilt=tilt;
            velocity=Vector2.Zero;
            elapsed=0;
            reaction=peak>=51?3:peak>=22?2:peak>=6?1:0;
            return true;
        }
        if(!mouse.Pressed || !available || !hair.IsVisibleInTree())return false;
        var transform=hair.GetParent<Node2D>().GetGlobalTransformWithCanvas();
        var point=transform.AffineInverse()*mouse.Position-anchor;
        var area=hitSize.Max(new Vector2(12,10)/transform.Scale.Abs());
        if(((point+Vector2.Down*hitHeight)/area).LengthSquared()>1)return false;
        held=true;
        pointer=mouse.Position;
        hold=peak=0;
        reaction=0;
        drag=release=velocity=Vector2.Zero;
        tilt=releaseTilt=0;
        return true;
    }

    public void Cancel(){
        available=held=false;
        hold=peak=expression=0;
        reaction=0;
        drag=release=velocity=Vector2.Zero;
        tilt=releaseTilt=0;
    }

    // Exact damped spring step for a stationary pointer over this frame.
    void Follow(Vector2 target,float dt){
        const float damping=32,frequency=28;
        var offset=drag-target;
        float decay=Exp(-damping*dt),c=Cos(frequency*dt),s=Sin(frequency*dt)/frequency;
        var rate=velocity+offset*damping;
        drag=target+(offset*c+rate*s)*decay;
        velocity=(velocity*c-(rate*damping+offset*(frequency*frequency))*s)*decay;
    }

    void Recoil(){
        if(release==Vector2.Zero)return;
        float strength=Min(1,release.Length()/100);
        float snap=.145f-.04f*strength;
        if(elapsed<snap){
            // Stop the strand at the scalp. Carry the remaining motion into rotation.
            float t=elapsed/snap;
            float remaining=(1-t)*(1-t)*(1+2*t);
            drag=release*remaining;
            tilt=releaseTilt*(1-t*t);
            return;
        }
        drag=Vector2.Zero;
        const float period=.25f;
        float time=elapsed-snap;
        if(time>=3*period){
            release=Vector2.Zero;
            tilt=0;
            return;
        }
        float swing=(release.X<0?1:-1)*.78f*Sqrt(strength);
        tilt=swing*Exp(-3.7f*time)*Sin(Tau*time/period);
    }

    public void Pose(float dt,bool enabled,float rotation){
        if(!enabled)Cancel();
        available=enabled;
        // The sprite starts each frame at the animated scalp anchor.
        anchor=hair.Position;
        if(held){
            hold+=dt;
            var local=hair.GetParent<Node2D>().GetGlobalTransformWithCanvas().AffineInverse()*pointer-anchor;
            float distance=Max(0,local.Length()-hitHeight);
            // Keep all three reactions within the linear range. Long pulls gain resistance.
            if(distance>55)distance=55+55*Log(distance/55);
            var target=hold>=HoldTime?local.Normalized()*distance:Vector2.Zero;
            Follow(target,dt);
            peak=Max(peak,drag.Length());
        }else{
            elapsed+=dt;
            Recoil();
        }
        bool shy=held&&hold>=HoldTime || reaction>0&&elapsed<.35f+.17f*reaction;
        expression=Mathf.Lerp(expression,shy?1:0,1-Exp(-32*dt));
        DrawStrand(rotation);
        blush.Visible=expression>.02f;
        blush.SelfModulate=new Color(1,1,1,expression);
        for(int i=0;i<hearts.Length;i++){
            float t=(elapsed-i*.065f)/.65f;
            var heart=hearts[i];
            heart.Visible=!held && i<reaction-1 && t>0 && t<1;
            if(!heart.Visible)continue;
            heart.Position=anchor+new Vector2((i==0?43:-31)*(1+t*.24f),-30-72*t);
            heart.Rotation=(i==0?.32f:-.26f)*(1+t);
            heart.Scale=Vector2.One*(.28f+.25f*Sin(PI*t));
            heart.Modulate=new Color(1,1,1,Min(1,(1-t)*3));
        }
    }

    void DrawStrand(float rotation){
        float length=drag.Length();
        hair.Position=anchor+drag;
        if(held && length<=1)tilt=0;
        hair.Rotation=rotation+tilt;
        foreach(var line in strand)line.Visible=length>1;
        if(length<=1)return;
        var direction=drag/length;
        var normal=new Vector2(-direction.Y,direction.X);
        float tension=length/(length+75);
        float curl=Min(length*.23f,24)*(1-tension);
        var a=anchor+Vector2.Up.Rotated(rotation)*curl;
        var b=anchor+drag*.71f+normal*curl*.55f;
        for(int i=0;i<points.Length;i++)
            points[i]=anchor.BezierInterpolate(a,b,hair.Position,i/(points.Length-1f));
        for(int i=0;i<strand.Length;i++){
            var line=strand[i];
            line.Modulate=hair.Modulate;
            line.Points=points;
            line.Width=Widths[i]*(1-.38f*tension);
        }
        if(held){
            tilt=Mathf.AngleDifference(rotation,Vector2.Up.AngleTo(hair.Position-b))*Min(1,length/18);
            hair.Rotation=rotation+tilt;
        }
    }
}

