using Godot;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.RestSite;
using Badge = MegaCrit.Sts2.Core.Models.Relics.Wuppy;
using static System.MathF;

namespace WuppyGuard;
internal sealed class Guard {
    readonly NCreatureVisuals? view;
    readonly NRestSiteCharacter? seat;
    readonly Creature? pet;
    readonly Badge? relic;
    readonly Node2D root=new(){Name="DreChena"}, rig=new(), trunk=new(), head=new();
    readonly Sprite2D shield,shadow,iris,lid,tuft,tailA,tailB,skirt;
    readonly Cowlick cowlick=new();
    readonly Sprite2D shyEye;
    readonly Sprite2D[] sweat=new Sprite2D[2],spark=new Sprite2D[6],sleep=new Sprite2D[2];
    readonly Sprite2D[] legs=new Sprite2D[2],feet=new Sprite2D[2],arms=new Sprite2D[2],hands=new Sprite2D[2];
    readonly List<(Sprite2D sprite,string part)> pieces=new();
    float time,hit=5,fall=5,rise=5,waiting,drowsy=9,slump,scale=.85f;
    float block,blockAtHit,down,downAtChange,nod;
    int previous;
    string state="";
    Vector2 placement;
    NCreature? companion,leader;
    float frontFraction,baseX,growth;
    public bool Matches(NCreatureVisuals target)=>view==target;
    public bool Input(InputEvent evt)=>Alive&&root.IsVisibleInTree()&&cowlick.Input(evt);
    public void CancelCowlick()=>cowlick.Cancel();
    public void SetFront(NCreature node,NCreature owner,float progress,float x){
        companion=node;leader=owner;frontFraction=progress;baseX=x;
        FollowOsty(0);
    }
    void FollowOsty(float dt){
        if(frontFraction<=0 || !GodotObject.IsInstanceValid(companion) ||
           !GodotObject.IsInstanceValid(leader))return;
        // Avoid chasing Osty's attacks. Follow the size of the hand as it grows.
        // At 150 HP the centre moves 100 units and half-width grows by 115.
        float target=pet?.PetOwner?.Osty is {IsAlive:true} hand
            ? 215*Math.Clamp((hand.MaxHp-1)/149f,0f,1f) : 0;
        growth=Mathf.Lerp(growth,target,1-Exp(-6*dt));
        var pos=companion!.Position;
        companion.Position=new(leader!.Position.X+baseX+growth*frontFraction,pos.Y);
    }
    bool Camp=>seat!=null;
    int Hp=>pet?.CurrentHp??relic!.CurrentHp;
    int MaxHp=>pet?.MaxHp??relic!.MaxHp;
    public bool Alive=>GodotObject.IsInstanceValid(root)&&root.IsInsideTree()&&!root.IsQueuedForDeletion();
    public bool AtSeatOf(object? player)=>Camp && player!=null && relic!.Owner==player;
    public async Task AnimateRestore(){
        relic!.Flash();
        var tree=root.GetTree();
        await tree.ToSignal(tree.CreateTimer(previous==0 || rise<1.4f ? 1.55 : .35),SceneTreeTimer.SignalName.Timeout);
    }
    public static Guard AtFire(NRestSiteCharacter host,Badge relic)=>new(null,null,relic,host);
    Sprite2D Piece(Node2D parent,string name){
        var s=new Sprite2D{Scale=Vector2.One*.5f,TextureFilter=CanvasItem.TextureFilterEnum.LinearWithMipmaps};
        parent.AddChild(s);pieces.Add((s,name));return s;
    }
    public Guard(NCreatureVisuals? v,Creature? pet,Badge? relic,NRestSiteCharacter? seat=null) {
        view=v;this.pet=pet;this.relic=relic;this.seat=seat;previous=Hp;
        down=downAtChange=previous<=0?1:0;
        var art=Art.Get(Visuals.Skin);
        shadow=Piece(root,"shadow");
        if(Camp) Pose(Piece(root,"stump"),-21,-28);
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
        cowlick.Attach(tuft,blush,hearts);
        shield=Piece(root,"shield");
        for(int i=0;i<2;i++){sweat[i]=Piece(root,"drop");sleep[i]=Piece(root,"zzz");}
        for(int i=0;i<spark.Length;i++)spark[i]=Piece(root,"star");
        foreach(var (piece,key) in pieces)piece.Texture=art.Parts[key];
        if(Camp)root.ZIndex=2;
        try {
            if(Camp)seat!.AddChild(root);
            else {v!.AddChild(root);v.Body.Visible=false;}
            Tick();
        }catch{Restore();throw;}
    }
    public void Restore(){
        if(view!=null && GodotObject.IsInstanceValid(view))view.Body.Visible=true;
        if(GodotObject.IsInstanceValid(root))root.QueueFree();
    }
    static float Ease(float t){t=Math.Clamp(t,0,1);return t*t*(3-2*t);}
    static float Mix(float a,float b,float t)=>a+(b-a)*t;
    static float Approach(float value,float target,float speed,float dt)=>Mix(value,target,1-Exp(-speed*dt));
    static void Fade(Sprite2D sprite,float opacity){
        sprite.Visible=opacity>.012f;
        sprite.SelfModulate=new Color(1,1,1,opacity);
    }
    static void Pose(Sprite2D s,float x,float y,float rot=0,float sx=1,float sy=1){
        s.Position=new(x,y);s.Rotation=rot;s.Scale=new Vector2(sx,sy)*.5f;
    }
    void Locate(float down){
        if(Camp){
            // Keep the companion independent of a skin's origin, scale and mirrored skeleton.
            var host=seat!;
            var p=host.GlobalPosition;
            bool right=p.X>960;
            float width=host.Hitbox==null?160:host.Hitbox.GetGlobalRect().Size.X;
            var offset=host.Player.Character.Id.Entry.ToUpperInvariant() switch{
                "IRONCLAD"=>new Vector2(149,100), "SILENT"=>new Vector2(144,94),
                "DEFECT"=>new Vector2(153,104), "NECROBINDER"=>new Vector2(149,103),
                "REGENT"=>new Vector2(156,102), "FOOL"=>new Vector2(145,97),
                "WATCHER"=>new Vector2(148,151),"YESHUNGUANG-YE_SHUNGUANG"=>new Vector2(169,194),
                _=>new Vector2(Math.Clamp(width*.53f+60,133,164),100)
            };
            if(right)offset.X*=-1;
            if(host.Player.RunState.Players.Count>1)offset*=.78f;
            placement=p+offset;
            float sz=host.Player.RunState.Players.Count>1?.48f:.68f;
            root.GlobalTransform=new Transform2D(new Vector2(right?-sz:sz,0),new Vector2(0,sz),placement);
        }else{
            var b=view!.Bounds;
            var center=b.Position+b.Size*.5f;
            var owner=NCombatRoom.Instance?.GetCreatureNode(pet!.PetOwner?.Creature);
            if(owner?.Visuals?.Bounds is {} bounds){
                float height=bounds.Size.Y*Abs(owner.Visuals.GlobalScale.Y)/Max(.01f,Abs(view.GlobalScale.Y));
                scale=Math.Clamp(height*.68f/262f,.61f,.77f);
            }
            scale=Min(scale,.77f);
            var floor=center.Y+b.Size.Y*.5f-2;
            var scaleCap=Math.Max(.46f,(view.GlobalPosition.Y+floor*Abs(view.GlobalScale.Y)-134)/262f);
            float factor=Min(scale,scaleCap/Max(.05f,Abs(view.GlobalScale.Y)));
            root.Scale=Vector2.One*factor;
            root.Position=new(center.X,Mix(floor,Min(floor+9,-6),down));
            if(view.Body.Visible)view.Body.Visible=false;
        }
    }
    bool WaitingForPlayer(){
        if(Camp || pet?.PetOwner is not {} p || root.GetTree().Paused)return false;
        var manager=CombatManager.Instance;
        return manager.IsInProgress && !manager.IsPaused && !manager.PlayerActionsDisabled
            && manager.IsPartOfPlayerTurn(p) && !manager.IsPlayerReadyToEndTurn(p);
    }
    public void Tick(){
        root.Visible=!(MegaCrit.Sts2.Core.Nodes.Screens.Map.NMapScreen.Instance?.Visible==true ||
            MegaCrit.Sts2.Core.Nodes.Screens.Overlays.NOverlayStack.Instance?.ScreenCount>0 ||
            MegaCrit.Sts2.Core.Nodes.Screens.Capstones.NCapstoneContainer.Instance?.InUse==true);
        float dt=Math.Min(.12f,(float)root.GetProcessDeltaTime());
        FollowOsty(dt);
        time+=dt;hit+=dt;rise+=dt;fall+=dt;drowsy+=dt;
        int hp=Hp;
        bool dead=hp<=0,low=!Camp && hp>0 && 100L*hp<(long)Preferences.Threshold*MaxHp;
        if(hp<previous&&!Camp){blockAtHit=block;hit=0;}
        if(dead && previous>0){downAtChange=down;fall=0;rise=5;}
        if(previous<=0&&!dead){downAtChange=down;rise=0;fall=5;}
        previous=hp;
        if(!dead && !low && hit>.5f && WaitingForPlayer()){
            waiting+=dt;
            if(waiting>=18f){drowsy=0;waiting=0;}
        }else{waiting=0;drowsy=9;}
        float nodTarget=Ease(drowsy/.64f)*(1-Ease((drowsy-1.98f)/.43f));
        nod=Approach(nod,nodTarget,19,dt);
        float blink=Ease((.094f-Abs((time+1)%3.6f-.1f))/.057f);
        block=hit<.11f?Mix(blockAtHit,1,Ease(hit/.11f)):1-Ease((hit-.20f)/.37f);
        down=dead?Mix(downAtChange,1,Ease((fall-.06f)/.78f)):Mix(downAtChange,0,Ease((rise-.14f)/1.04f));
        float bob=Sin(time*3.25f);
        float lift=Sin(PI*Ease((rise-.12f)/1.18f));
        slump=Approach(slump,low?1:0,14,dt);
        float shake=slump*Sin(time*31f)*.58f;
        Locate(down);
        string s=dead?(fall<.84f?"fall":"down"):rise<1.35f?"rise":Camp?"sit":hit<.55f?"hit":low?"low":drowsy<2.45f?"idle":"guard";
#if DEBUG
        if(s!=state)GD.Print("[GUARD] ",s," hp=",hp," max=",MaxHp," camp=",Camp," scale=",root.GlobalScale," pos=",root.GlobalPosition," t=",time);
#endif
        state=s;
        float sit=Camp?1:0;
        float tuck=block*18+slump*6+nod*4;
        float brace=Sin(down*PI);
        float hipY=Mix(-82+sit*28+tuck,-25,down)-lift*15-sit*brace*27;
        float hipX=Mix(-12*block-sit*17,Camp?35:-34,down)+shake;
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
        float shy=cowlick.Pose(dt,root.IsVisibleInTree() && !dead && rise>1.2f && block<.45f,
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
