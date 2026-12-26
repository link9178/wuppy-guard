using Godot;
using static System.MathF;

namespace WuppyGuard;

internal sealed class Cowlick {
    const float HoldTime=.23f;
    const float HairLength=29;
    Sprite2D hair=null!;
    Sprite2D blush=null!;
    Sprite2D[] hearts=null!;
    bool available,held;
    float hold,pull,peak,returnTime,releasePull,slide,releaseSlide,expression;
    float dragZoom;
    int reaction;
    Vector2 origin,pointer;

    public void Attach(Sprite2D hair,Sprite2D blush,Sprite2D[] hearts){
        this.hair=hair;
        this.blush=blush;
        this.hearts=hearts;
    }
    public bool Input(InputEvent evt){
        if(held && evt is InputEventMouseMotion motion){pointer=motion.Position;return false;}
        if(evt is not InputEventMouseButton {ButtonIndex:MouseButton.Left} mouse)return false;
        if(!mouse.Pressed && held){
            held=false;
            releasePull=pull;
            releaseSlide=slide;
            returnTime=0;
            reaction=peak>=51?3:peak>=22?2:peak>=6?1:0;
            return true;
        }else if(mouse.Pressed && available && hair.IsVisibleInTree()){
            Vector2 point=hair.GetGlobalTransformWithCanvas().AffineInverse()*mouse.Position;
            // The small target covers only the two locks above the head.
            if(new Vector2(point.X/83,(point.Y+29)/32).LengthSquared()>1)return false;
            dragZoom=hair.GetParent<Node2D>().GetGlobalTransformWithCanvas().Y.Length();
            if(dragZoom<=0)return false;
            origin=pointer=mouse.Position;
            held=true;
            hold=peak=pull=slide=0;
            reaction=0;
            return true;
        }
        return false;
    }

    public void Cancel(){
        available=held=false;
        hold=pull=peak=slide=releasePull=releaseSlide=0;
        reaction=0;
    }

    public float Pose(float dt,bool enabled,float rotation){
        if(!enabled)Cancel();
        available=enabled;
        if(held){
            hold+=dt;
            var motion=pointer-origin;
            float target=hold>=HoldTime?Max(0,-motion.Y/dragZoom):0;
            float smooth=1-Exp(-22*dt);
            pull=Mathf.Lerp(pull,target,smooth);
            // Only the tilt eases toward a limit. Length follows the full upward drag.
            float sideways=motion.X/dragZoom;
            slide=Mathf.Lerp(slide,sideways/(35+Abs(sideways))*pull/(HairLength+pull),smooth);
            peak=Max(peak,pull);
        }else{
            returnTime+=dt;
            const float damping=23, frequency=33;
            float spring=returnTime<.36f?Exp(-damping*returnTime)*
                (Cos(frequency*returnTime)+damping/frequency*Sin(frequency*returnTime)):0;
            pull=releasePull*spring;
            slide=releaseSlide*spring;
        }

        bool shy=held&&hold>=HoldTime || reaction>0&&returnTime<.35f+.17f*reaction;
        expression=Mathf.Lerp(expression,shy?1:0,1-Exp(-32*dt));
        float extension=Max(0,pull);
        float tension=extension/(HairLength+extension);
        hair.Rotation=rotation*(1-tension)+.23f*slide;
        // The origin of the hair artwork is at the scalp, so scaling leaves the root attached.
        hair.Scale=new Vector2(.5f*(1-.29f*tension),.5f*Max(.68f,1+pull/HairLength));
        blush.Visible=expression>.02f;
        blush.SelfModulate=new Color(1,1,1,expression);
        for(int i=0;i<hearts.Length;i++){
            float t=(returnTime-i*.065f)/.65f;
            bool show=!held && i<reaction-1 && t>0 && t<1;
            var heart=hearts[i];
            heart.Visible=show;
            if(!show)continue;
            heart.Position=new Vector2((i==0?43:-31)*(1+t*.24f),-86-72*t);
            heart.Rotation=(i==0?.32f:-.26f)*(1+t);
            heart.Scale=Vector2.One*(.28f+.25f*Sin(PI*t));
            heart.Modulate=new Color(1,1,1,Min(1,(1-t)*3));
        }
        return expression;
    }
}
