using Godot;
using static System.MathF;

namespace WuppyGuard;

internal sealed class Cowlick {
    const float HoldTime=.23f;
    Sprite2D hair=null!,blush=null!;
    Sprite2D[] hearts=null!;
    readonly Line2D[] strand=new Line2D[3];
    readonly Vector2[] points=new Vector2[21];
    Vector2 anchor,pointer,drag,release,hitSize;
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
        var widths=new[]{8f,5.5f,2f};
        var colors=new[]{"#493242","#cfb1ac","#ffe3cf"};
        for(int i=0;i<strand.Length;i++){
            var line=new Line2D{Name="HairStrand"+i,Width=widths[i],DefaultColor=new Color(colors[i]),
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
        release=Vector2.Zero;
        return true;
    }

    public void Cancel(){
        available=held=false;
        hold=peak=expression=0;
        reaction=0;
        drag=release=Vector2.Zero;
    }

    public void Pose(float dt,bool enabled,float rotation){
        if(!enabled)Cancel();
        available=enabled;
        // The sprite starts each frame at the animated scalp anchor.
        anchor=hair.Position;
        if(held){
            hold+=dt;
            var local=hair.GetParent<Node2D>().GetGlobalTransformWithCanvas().AffineInverse()*pointer-anchor;
            var target=hold>=HoldTime?local.Normalized()*Max(0,local.Length()-hitHeight):Vector2.Zero;
            drag=drag.Lerp(target,1-Exp(-35*dt));
            peak=Max(peak,drag.Length());
        }else{
            elapsed+=dt;
            const float damping=26,frequency=31;
            float spring=elapsed<.36f?Exp(-damping*elapsed)*(Cos(frequency*elapsed)+damping/frequency*Sin(frequency*elapsed)):0;
            // Tame the rebound near the face even after an extremely long pull.
            drag=release*(spring>=0?spring:Max(spring,-9f/Max(1,release.Length())));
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
        hair.Rotation=rotation;
        foreach(var line in strand)line.Visible=length>1;
        if(length<=1)return;
        var direction=drag/length;
        var normal=new Vector2(-direction.Y,direction.X);
        float curl=Min(length*.23f,24);
        var a=anchor+Vector2.Up.Rotated(rotation)*curl;
        var b=anchor+drag*.71f+normal*curl*.55f;
        for(int i=0;i<points.Length;i++)
            points[i]=anchor.BezierInterpolate(a,b,hair.Position,i/(points.Length-1f));
        for(int i=0;i<strand.Length;i++){
            var line=strand[i];
            line.Modulate=hair.Modulate;
            line.Points=points;
            line.Width=(i==0?8f:i==1?5.5f:2f)*(1-.23f*length/(length+95));
        }
        hair.Rotation=Mathf.LerpAngle(rotation,Vector2.Up.AngleTo(hair.Position-b),Math.Min(1,length/18));
    }
}

