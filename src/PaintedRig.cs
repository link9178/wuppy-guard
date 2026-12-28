using Godot;
using static System.MathF;

namespace WuppyGuard;

internal sealed class PaintedRig : CompanionRig {
    internal const float FallDuration=67f/60, RecoveryDuration=1.58f, CampRecoveryDuration=125f/60;
    internal const float BraceFrame=.15f;
    readonly Sprite2D hair,blush,shadow;
    readonly Sprite2D[] drops=new Sprite2D[2],dreams=new Sprite2D[2],sparks=new Sprite2D[6];
    readonly Cowlick cowlick=new();
    readonly PaintedArt.Face neutral;
    readonly bool camp;
    readonly Color tint;
    readonly PoseBlend body;

    public PaintedRig(Node2D root,PaintedArt art,Art effects,bool camp){
        this.camp=camp;
        neutral=camp?art.Rest:art.Ready;
        tint=camp?new(.89f,.95f,.80f):Colors.White;
        shadow=Effect(root,effects,"shadow","GroundShadow");
        body=new(root,art.Skin,camp,neutral.Eye,tint);

        var tuft=art.Tuft;
        hair=new Sprite2D{Name="Cowlick",Texture=tuft.Texture,Centered=false,Offset=tuft.Offset,
            Scale=Vector2.One*tuft.Scale,TextureFilter=CanvasItem.TextureFilterEnum.LinearWithMipmaps};
        root.AddChild(hair);
        blush=Effect(root,effects,"paintedBlush","CowlickBlush");
        blush.Scale=Vector2.One*.29f;
        var hearts=new Sprite2D[2];
        for(int i=0;i<2;i++){
            hearts[i]=Effect(root,effects,"heart","CowlickHeart"+i);
            drops[i]=Effect(root,effects,"drop","Sweat"+i);
            dreams[i]=Effect(root,effects,"zzz","Sleep"+i);
        }
        cowlick.Attach(hair,blush,hearts,new Vector2(tuft.Width*.52f,Max(9,tuft.Height*.55f)),tuft.Height*.53f,tuft.Height);
        for(int i=0;i<sparks.Length;i++)sparks[i]=Effect(root,effects,"star","Spark"+i);
    }

    static Sprite2D Effect(Node2D parent,Art art,string key,string name){
        var sprite=new Sprite2D{Name=name,Texture=art.Parts[key],Visible=false,
            TextureFilter=CanvasItem.TextureFilterEnum.LinearWithMipmaps};
        parent.AddChild(sprite);
        return sprite;
    }

    public bool Input(InputEvent evt)=>cowlick.Input(evt);
    public void CancelCowlick()=>cowlick.Cancel();

    static float Smooth(float value){
        value=Math.Clamp(value,0,1);
        return value*value*(3-2*value);
    }

    static float Pulse(float time,float start,float peak,float end)=>
        Smooth((time-start)/(peak-start))*(1-Smooth((time-peak)/(end-peak)));

    static void Show(CanvasItem node,float opacity){
        node.Visible=opacity>.005f;
        node.Modulate=new Color(1,1,1,opacity);
    }

    static void EffectAt(Sprite2D sprite,Vector2 position,float scale,float angle,float opacity){
        Show(sprite,opacity);
        sprite.Position=position;
        sprite.Scale=Vector2.One*scale;
        sprite.Rotation=angle;
    }

    public void Draw(float dt,float time,float hit,float fall,float rise,float drowsy,float groundProgress,
        float block,float nod,float slump,bool dead,bool visible,bool rightSeat){
        bool recovering=!dead&&rise<(camp?CampRecoveryDuration:RecoveryDuration);
        float braceWeight=camp?0:block;
        float progress=dead||recovering?groundProgress:BraceFrame*braceWeight;
        float standing=1-Smooth(progress/BraceFrame);
        float groundContact=dead?Pulse(fall,.82f*FallDuration,.87f*FallDuration,FallDuration):0;
        float poseOffset=rightSeat?-26:0;
        float breath=camp?0:Sin(time*3.25f)*.7f;
        float tremble=slump*Sin(time*24)*.55f;
        // Recoil is already in the skeleton. Only idle motion moves the sprite.
        var offset=new Vector2(poseOffset+tremble*standing,
            camp?0:(breath+2*slump+3*nod)*standing);
        var tuft=body.Draw(progress,offset);
        hair.Position=new(tuft.X,tuft.Y);
        hair.Modulate=tint;
        float lag=.055f*Pulse(fall,.10f,.32f,.54f)-.055f*Pulse(rise,.23f,.49f,.78f);
        float shy=cowlick.Pose(dt,visible&&!dead&&!recovering&&braceWeight<.35f,tuft.Z+lag);
        blush.Position=neutral.Cheek+offset;
        float blink=Smooth((.080f-Abs((time+.6f)%4.1f-.15f))/.062f);
        body.SetSquint(Max(shy*.82f,Max(nod,blink))*(1-Smooth(progress/.12f)));

        EffectAt(shadow,new Vector2(poseOffset+(camp?-43:3)+21*groundProgress,groundProgress*8-2),
            .48f+.18f*groundProgress+.025f*groundContact,0,camp?.65f:.86f);
        for(int i=0;i<2;i++){
            float dropPhase=(time*1.2f+i*.5f)%1;
            var sweatOrigin=blush.Position+new Vector2(-45,-30);
            EffectAt(drops[i],sweatOrigin+new Vector2(-12*dropPhase,43*dropPhase*dropPhase),.34f,-.28f,
                slump*standing*Sin(dropPhase*PI));
            float dream=(drowsy*.85f+i*.5f)%1;
            EffectAt(dreams[i],blush.Position+new Vector2(-56-18*dream,-55-46*dream),.30f+.16f*dream,-.25f,
                nod*Sin(dream*PI));
        }
        for(int i=0;i<sparks.Length;i++){
            float t=recovering?(rise-.12f-i*.06f)/1.17f:(hit-i*.013f)/.30f;
            float opacity=t is >=0 and <1?Sin(t*PI):0;
            if(opacity<=.005f){sparks[i].Hide();continue;}
            var direction=Vector2.Right.Rotated(i*PI/3);
            var point=recovering?new Vector2(direction.X*88,-20-140*t+direction.Y*38)
                :new Vector2(87,-139)+direction*(27+49*t);
            EffectAt(sparks[i],point,.14f+.31f*opacity,1.3f*t,opacity);
        }
    }
}
