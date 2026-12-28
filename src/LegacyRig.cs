using Godot;
using static System.MathF;

namespace WuppyGuard;

// The vector art and poses from 1.0.0, driven by the same room and HP events as the painted model.
internal sealed class LegacyRig : CompanionRig {
    readonly Node2D root,rig=new(),trunk=new(),head=new();
    readonly bool camp;
    readonly Sprite2D shield,shadow,iris,lid,tuft,tailA,tailB,skirt;
    readonly Cowlick cowlick=new();
    readonly Sprite2D shyEye;
    readonly Sprite2D[] sweat=new Sprite2D[2],spark=new Sprite2D[6],sleep=new Sprite2D[2];
    readonly Sprite2D[] legs=new Sprite2D[2],feet=new Sprite2D[2],arms=new Sprite2D[2],hands=new Sprite2D[2];
    readonly List<(Sprite2D sprite,string part)> pieces=new();
    Sprite2D Piece(Node2D parent,string name){
        var s=new Sprite2D{Scale=Vector2.One*.5f,TextureFilter=CanvasItem.TextureFilterEnum.LinearWithMipmaps};
        parent.AddChild(s);pieces.Add((s,name));return s;
    }
    public LegacyRig(Node2D root,Art art,bool camp){
        this.root=root;
        this.camp=camp;
        shadow=Piece(root,"shadow");
        if(camp) Pose(Piece(root,"stump"),-21,-28);
        root.AddChild(rig);
        for(int i=0;i<2;i++){legs[i]=Piece(rig,"thigh");feet[i]=Piece(rig,"boot");}
        rig.AddChild(trunk);
        arms[0]=Piece(trunk,"arm");hands[0]=Piece(trunk,"glove");
        skirt=Piece(trunk,"coat");
        arms[1]=Piece(trunk,"arm");hands[1]=Piece(trunk,"glove");
        trunk.AddChild(head);
        tailA=Piece(head,"tail");tailB=Piece(head,"tail");
        Piece(head,"head").Name="FaceBase";
        iris=Piece(head,"eye");iris.Name="RightEye";
        lid=Piece(head,"lid");
        shyEye=Piece(head,"shyEye");
        Pose(shyEye,Art.RightEyeX,Art.EyeY);
        var blush=Piece(head,"blush");
        blush.Name="CowlickBlush";
        Piece(head,"fringe").Name="Fringe";
        tuft=Piece(head,"sprout");
        tuft.Name="Cowlick";
        var hearts=new[]{Piece(head,"heart"),Piece(head,"heart")};
        for(int i=0;i<hearts.Length;i++)hearts[i].Name="CowlickHeart"+i;
        cowlick.Attach(tuft,blush,hearts,new(41.5f,16),14.5f,29,new(5,16));
        shield=Piece(root,"shield");
        for(int i=0;i<2;i++){sweat[i]=Piece(root,"drop");sleep[i]=Piece(root,"zzz");}
        for(int i=0;i<spark.Length;i++)spark[i]=Piece(root,"star");
        foreach(var (piece,key) in pieces)piece.Texture=art.Parts[key];
    }
    public bool Input(InputEvent evt)=>cowlick.Input(evt);
    public void CancelCowlick()=>cowlick.Cancel();
    static float Ease(float t){t=Math.Clamp(t,0,1);return t*t*(3-2*t);}
    static float Mix(float a,float b,float t)=>a+(b-a)*t;
    static void Fade(Sprite2D sprite,float opacity){
        sprite.Visible=opacity>.012f;
        sprite.SelfModulate=new Color(1,1,1,opacity);
    }
    static void Pose(Sprite2D s,float x,float y,float rot=0,float sx=1,float sy=1){
        s.Position=new(x,y);s.Rotation=rot;s.Scale=new Vector2(sx,sy)*.5f;
    }
    public void Draw(float dt,float time,float hit,float fall,float rise,float drowsy,float down,
        float block,float nod,float slump,bool dead,bool visible,bool rightSeat){
        float blink=Ease((.094f-Abs((time+1)%3.6f-.1f))/.057f);
        float bob=Sin(time*3.25f);
        float lift=Sin(PI*Ease((rise-.12f)/1.18f));
        float shake=slump*Sin(time*31f)*.58f;
        float sit=camp?1:0;
        float tuck=block*18+slump*6+nod*4;
        float brace=Sin(down*PI);
        float hipY=Mix(-82+sit*28+tuck,-25,down)-lift*15-sit*brace*27;
        float hipX=Mix(-12*block-sit*17,camp?35:-34,down)+shake;
        rig.Position=new(hipX,hipY);
        head.Scale=new Vector2(root.GlobalTransform.X.X<0?-1.06f:1.06f,1.02f);
        trunk.Rotation=Mix(.07f+.13f*block+.06f*slump-.16f*sit+.08f*nod,1.47f,down);
        trunk.Position=new(0,bob*1.4f*(1-down));
        head.Position=new(-7*down,-53+2*bob+5*block+4*nod+5*down);
        head.Rotation=Mix(-.08f+.028f*bob+.27f*block+.14f*slump+.23f*nod+.04f*Sin(drowsy*10)*nod,-.49f,down);
        tuft.Position=new(-5,-102);
        float hairSway=Sin(time*3.25f-.55f);
        Pose(tailA,-43,-17,.44f+.12f*hairSway+.26f*block,.88f,.85f);
        Pose(tailB,42,-17,-.4f-.08f*hairSway,-.7f,.7f);
        float closed=Max(Max(blink,nod),Max(block,down));
        float shy=cowlick.Pose(dt,visible && !dead && rise>1.2f && block<.45f,
            .09f*Sin(4*time)+.22f*block-.38f*lift);
        float eyelid=Ease((closed-.55f)/.36f);
        Fade(shyEye,shy);
        Fade(iris,(1-shy)*(1-eyelid));
        Fade(lid,(1-shy)*eyelid);
        Pose(iris,Art.RightEyeX,Art.EyeY,slump*.1f,1,1-.8f*closed);
        Pose(lid,Art.RightEyeX,Art.EyeY+1,block*.34f+down*.12f);
        skirt.Rotation=-.025f*bob-.08f*lift;
        // Hip, knee and toe rotate around different pivots, including a bent-knee seated pose.
        for(int i=0;i<2;i++){
            float sign=i==0?1:-1;
            float x=sign*Mix(13,5,down);
            float femur=Mix(-.25f*sign-.025f*shake-.68f*block,-1.94f+i*.39f,sit);
            float shin=Mix(-.07f*sign+.85f*block+.019f*shake,-.51f-i*.44f,sit);
            femur=Mix(femur,1.34f+sign*.12f,down);
            shin=Mix(shin,1.70f+sign*.19f,down);
            if(sit>0 && down>0 && down<1){
                // Fold the knees in while getting up so the feet clear the ground.
                femur-=brace*.8f;
                shin+=brace*.85f;
            }
            Pose(legs[i],x,0,femur,Mix(1,1.06f,sit),Mix(1,.86f,sit));
            var knee=new Vector2(x,0)+Vector2.Down.Rotated(femur)*Mix(39,34,sit);
            Pose(feet[i],knee.X,knee.Y,shin,Mix(1,1.05f,sit),Mix(1,.92f,sit));
            float elbow=Mix(i==0?-.96f:-.36f,-.22f+.69f*i,sit);
            float wrist=Mix(-1.75f+.38f*i,-1.15f+1.09f*i,sit);
            elbow=Mix(elbow-.42f*block+.15f*nod,-2.91f,down);
            wrist=Mix(wrist-.48f*block+.31f*nod+.024f*shake,-3.04f,down);
            float shoulder=Mix(sign*20,14+sign*2,down);
            Pose(arms[i],shoulder,-43,elbow);
            var joint=new Vector2(shoulder,-43)+Vector2.Down.Rotated(elbow)*30;
            Pose(hands[i],joint.X,joint.Y,wrist);
        }
        float guardX=Mix(65-27*block+shake+2*bob,78,sit);
        float guardY=Mix(-100-37*block+2*bob+8*slump+21*nod,-48,sit);
        Pose(shield,Mix(guardX,98,down)+14*brace,Mix(guardY,-13,down)-lift*20,
             Mix(.08f-.27f*block+.19f*nod+.18f*sit,1.54f,down)+.026f*shake,
             Mix(.55f+.41f*block-.15f*sit,.23f,down),Mix(.89f-.27f*sit,.72f,down));
        shield.Modulate=Colors.White.Lerp(new Color(1.9f,1.8f,1.55f),block*.76f);
        Pose(shadow,0,-2,0,1+.33f*down,1);
        for(int i=0;i<2;i++){
            float p=(time*1.21f+i*.5f)%1;
            Fade(sweat[i],slump);
            Pose(sweat[i],-55-25*p,-212+64*p*p,-.35f,.64f,.64f);
            sweat[i].Modulate=new Color(1,1,1,Sin(p*PI));
            float z=(drowsy*.85f+i*.5f)%1;
            sleep[i].Visible=nod>.16f;
            Pose(sleep[i],-61-25*z,-217-48*z,-.32f+z*.3f,.4f+.3f*z,.4f+.3f*z);
            sleep[i].Modulate=new Color(1,1,1,Sin(z*PI)*nod);
        }
        for(int i=0;i<spark.Length;i++){
            var star=spark[i];
            bool up=rise<1.6f;
            float p=up?(rise-i*.072f)/1.15f:hit/.39f;
            star.Visible=p>=0&&p<1;if(!star.Visible)continue;
            var dir=Vector2.Right.Rotated(i*1.0472f);
            var pos=up?new Vector2(dir.X*94,-20-158*p+dir.Y*45):shield.Position+dir*(39+62*p);
            float k=.72f*Sin(PI*p);
            Pose(star,pos.X,pos.Y,p*1.6f,k,k);
        }
    }
}

