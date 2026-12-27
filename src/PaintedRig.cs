using Godot;
using static System.MathF;

namespace WuppyGuard;

internal sealed class PaintedRig : CompanionRig {
    readonly Sprite2D hair,blush,shadow;
    readonly Sprite2D[] drops=new Sprite2D[2],dreams=new Sprite2D[2],sparks=new Sprite2D[6];
    readonly Cowlick cowlick=new();
    readonly PaintedArt art;
    readonly PaintedArt.Pose neutral;
    readonly bool camp;
    readonly Color tint;
    readonly PoseBlend body;

    public PaintedRig(Node2D root,PaintedArt art,Art effects,bool camp){
        this.art=art;
        this.camp=camp;
        neutral=camp?art.Rest:art.Ready;
        tint=camp?new(.89f,.95f,.80f):Colors.White;
        shadow=Effect(root,effects,"shadow","GroundShadow");
        body=new(root,art,neutral,tint);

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

    public void Draw(float dt,float time,float hit,float rise,float drowsy,float groundProgress,
        float block,float nod,float slump,bool dead,bool visible,bool rightSeat){
        bool recovering=!dead&&rise<1.35f;
        var middle=recovering?art.Kneel:art.Stumble;
        float braceWeight=camp?0:Smooth(block);
        float toMiddle=Smooth((groundProgress-.15f)/.27f);
        float toGround=Smooth((groundProgress-.62f)/.28f);
        float settled=(1-toMiddle)*(1-toGround);
        float middleOpacity=toMiddle*(1-toGround);
        float readyOpacity=settled*(1-braceWeight);
        float braceOpacity=settled*braceWeight;

        // A single curved path keeps the head moving through the knee pose in both directions.
        Vector2 start=neutral.Head.Lerp(art.Brace.Head,braceWeight);
        Vector2 end=art.Down.Head;
        Vector2 bend=middle.Head-(start+end)*.5f;
        float arc=4*groundProgress*(1-groundProgress);
        float poseOffset=rightSeat?-26:0;
        float breath=camp?0:Sin(time*3.25f)*.7f;
        float tremble=slump*Sin(time*24)*.55f;
        Vector2 motion=new(poseOffset+tremble*(1-groundProgress),(breath+2*slump+3*nod)*(1-groundProgress));
        Vector2 head=start.Lerp(end,groundProgress)+bend*arc+motion;
        // One tuft is registered to the blended crown, including on the beret and on the ground.
        hair.Position=head+(neutral.Hair-neutral.Head)*readyOpacity+(art.Brace.Hair-art.Brace.Head)*braceOpacity
            +(middle.Hair-middle.Head)*middleOpacity+(art.Down.Hair-art.Down.Head)*toGround;
        float hairAngle=neutral.HairAngle*readyOpacity+art.Brace.HairAngle*braceOpacity
            +middle.HairAngle*middleOpacity+art.Down.HairAngle*toGround;
        blush.Position=head+neutral.Cheek-neutral.Head;
        hair.Modulate=tint;
        float shy=cowlick.Pose(dt,visible&&!dead&&!recovering&&braceWeight<.35f,hairAngle);
        float blink=Smooth((.080f-Abs((time+.6f)%4.1f-.15f))/.062f);
        body.Draw(head,new(readyOpacity,braceOpacity,middleOpacity,toGround),Max(shy*.82f,Max(nod,blink)),
            recovering,neutral,art.Brace,middle,art.Down);

        EffectAt(shadow,new Vector2(poseOffset+3+21*groundProgress,groundProgress*8-2),
            .48f+.18f*groundProgress,0,camp?.65f:.86f);
        for(int i=0;i<2;i++){
            float fall=(time*1.2f+i*.5f)%1;
            var sweatOrigin=blush.Position+new Vector2(-45,-30);
            EffectAt(drops[i],sweatOrigin+new Vector2(-12*fall,43*fall*fall),.34f,-.28f,
                slump*(1-toGround)*Sin(fall*PI));
            float dream=(drowsy*.85f+i*.5f)%1;
            EffectAt(dreams[i],blush.Position+new Vector2(-56-18*dream,-55-46*dream),.30f+.16f*dream,-.25f,
                nod*Sin(dream*PI));
        }
        for(int i=0;i<sparks.Length;i++){
            float t=recovering?(rise-i*.06f)/1.17f:(hit-i*.013f)/.30f;
            float opacity=t is >=0 and <1?Sin(t*PI):0;
            if(opacity<=.005f){sparks[i].Hide();continue;}
            var direction=Vector2.Right.Rotated(i*PI/3);
            var point=recovering?new Vector2(direction.X*88,-20-140*t+direction.Y*38)
                :new Vector2(87,-139)+direction*(27+49*t);
            EffectAt(sparks[i],point,.14f+.31f*opacity,1.3f*t,opacity);
        }
    }
}
