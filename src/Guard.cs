using Godot;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.RestSite;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.Nodes.Vfx.Utilities;
using Badge = MegaCrit.Sts2.Core.Models.Relics.Wuppy;
using static System.MathF;

namespace WuppyGuard;
internal sealed class Guard {
    readonly NCreatureVisuals? view;
    readonly NRestSiteCharacter? seat;
    readonly Creature? pet;
    readonly Badge? relic;
    readonly Node2D root=new(){Name="DreChena"};
    readonly CompanionRig art;
    float time,hit=5,fall=5,rise=5,waiting,drowsy=9,slump;
    float? battleWorldScale;
    float block,blockAtHit,down,downAtChange,nod;
    bool rightSeat;
    int previous;
    string state="";
    Vector2 placement;
    NCreature? companion,leader;
    float frontFraction,baseX,growth;
    Vector2? quotePress;
    NSpeechBubbleVfx? quote;
    public bool Matches(NCreatureVisuals target)=>view==target;
    public bool Input(InputEvent evt){
        if(!Alive || !root.IsVisibleInTree() || HasOverlay)return false;
        if(art is CatRig && evt is InputEventMouseButton {Pressed:true} && !CanSpeak)return false;
        if(art.Input(evt)){quotePress=null;return true;}
        if(evt is not InputEventMouseButton {ButtonIndex:MouseButton.Left} mouse)return false;
        if(mouse.Pressed){
            if(!CanSpeak || !HitsCompanion(mouse.Position))return false;
            quotePress=mouse.Position;
            return true;
        }
        if(quotePress is not {} start)return false;
        quotePress=null;
        if(CanSpeak && start.DistanceSquaredTo(mouse.Position)<=144 && HitsCompanion(mouse.Position))Speak();
        return true;
    }
    public void CancelCowlick(){
        art.CancelCowlick();
        quotePress=null;
    }
    static bool HasOverlay=>MegaCrit.Sts2.Core.Nodes.Screens.Map.NMapScreen.Instance?.Visible==true ||
        MegaCrit.Sts2.Core.Nodes.Screens.Overlays.NOverlayStack.Instance?.ScreenCount>0 ||
        MegaCrit.Sts2.Core.Nodes.Screens.Capstones.NCapstoneContainer.Instance?.InUse==true;

    bool CanSpeak=>Camp || (CombatManager.Instance.IsInProgress &&
        NTargetManager.Instance?.IsInSelection!=true && NPlayerHand.Instance?.InCardPlay!=true &&
        NPlayerHand.Instance?.IsInCardSelection!=true);

    bool HitsCompanion(Vector2 screenPoint){
        var p=root.GetGlobalTransformWithCanvas().AffineInverse()*screenPoint;
        if(rightSeat)p.X+=26;
        if(art is CatRig cat)return cat.OverTuft(screenPoint) || InOval(p,new(-10,down>.55f?-60:-84),new(118,down>.55f?59:88));
        if(down>.55f){
            return Camp
                ?InOval(p,new(-85,-51),new(66,53)) || InOval(p,new(0,-26),new(84,30))
                :InOval(p,new(25,-50),new(65,53)) || InOval(p,new(-60,-27),new(92,31));
        }
        return Camp
            ?InOval(p,new(-18,-149),new(62,58)) || InOval(p,new(-12,-69),new(72,66))
            :InOval(p,new(-14,-177),new(66,54)) || InOval(p,new(47,-92),new(106,91));
    }
    static bool InOval(Vector2 point,Vector2 center,Vector2 radius)=>((point-center)/radius).LengthSquared()<=1;
    static readonly string[] CampLines=["嗯？","怎么了？","好好休息吧！"];

    void Speak(){
        if(art is CatRig cat && Hp>0)cat.Play();
        if(GodotObject.IsInstanceValid(quote))return;
        Node? container=Camp?NRestSiteRoom.Instance:NCombatRoom.Instance?.CombatVfxContainer;
        if(container==null)return;
        string line=Hp<=0?"zzz......":Camp?CampLines[Random.Shared.Next(CampLines.Length)]:"站在妈妈身后!";
        string color=Visuals.Skin is 0 or 2?"#8DCBFF":"#D8A075";
        var origin=Camp
            ?root.ToGlobal(new Vector2((rightSeat?-1:1)*(Hp<=0?-42:47),Hp<=0?-166:-244))+Vector2.Up*48
            :root.ToGlobal(new Vector2(22,Hp<=0?-166:-326));
        quote=NSpeechBubbleVfx.Create($"[color={color}]{line}[/color]",rightSeat?DialogueSide.Right:DialogueSide.Left,origin,2.7,VfxColor.DarkGray);
        if(quote==null)return;
        quote.Name="WuppyGuardQuote";
        quote.MouseFilter=Control.MouseFilterEnum.Ignore;
        if(Camp)quote.ZIndex=8;
        container.AddChild(quote);
        if(Camp){
            // Fit between the rest options and the hair, keeping the original text size.
            const float fit=.76f;
            quote.Scale=Vector2.One*fit;
            if(quote.GetNodeOrNull<Control>("%Text") is {} label){
                label.PivotOffset=label.Size*.5f;
                label.Scale=Vector2.One/fit;
            }
        }
    }
    void CloseQuote(){
        quotePress=null;
        if(GodotObject.IsInstanceValid(quote)){
            quote!.Hide();
            quote.QueueFree();
        }
        quote=null;
    }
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
        double duration=previous<=0?RiseDuration+.16f:rise<RiseDuration?RiseDuration-rise+.16f:.35f;
        await tree.ToSignal(tree.CreateTimer(duration),SceneTreeTimer.SignalName.Timeout);
    }
    public static Guard AtFire(NRestSiteCharacter host,Badge relic)=>new(null,null,relic,host);
    public Guard(NCreatureVisuals? v,Creature? pet,Badge? relic,NRestSiteCharacter? seat=null) {
        view=v;this.pet=pet;this.relic=relic;this.seat=seat;previous=Hp;
        down=downAtChange=previous<=0?1:0;
        try {

            art=Visuals.Skin>=2?new CatRig(root,Camp,Visuals.Skin):new PaintedRig(root,PaintedArt.Get(Visuals.Skin),Art.Effects,Camp);
            if(Camp){
                root.ZIndex=2;
                seat!.AddChild(root);
            }else{
                v!.AddChild(root);
                v.Body.Visible=false;
            }
            Tick();
        }catch{Restore();throw;}
    }
    public void Restore(){
        CloseQuote();
        if(view!=null && GodotObject.IsInstanceValid(view))view.Body.Visible=true;
        if(GodotObject.IsInstanceValid(root))root.QueueFree();
    }
    static float Ease(float t){t=Math.Clamp(t,0,1);return t*t*(3-2*t);}
    static float Mix(float a,float b,float t)=>a+(b-a)*t;
    static float Approach(float value,float target,float speed,float dt)=>Mix(value,target,1-Exp(-speed*dt));
    static float Phase(float time,float start,float end)=>Ease((time-start)/(end-start));
    float FallDuration=>PaintedRig.FallDuration;
    float RiseDuration=>Camp?PaintedRig.CampRecoveryDuration:PaintedRig.RecoveryDuration;
    void Locate(){
        if(Camp){
            // Keep the companion independent of a skin's origin, scale and mirrored skeleton.
            var host=seat!;
            var p=host.GlobalPosition;
            bool right=p.X>960;
            rightSeat=right;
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
            root.GlobalTransform=new Transform2D(new Vector2(sz,0),new Vector2(0,sz),placement);
        }else{
            var b=view!.Bounds;
            var center=b.Position+b.Size*.5f;
            var floor=center.Y+b.Size.Y*.5f-2;
            var parentScale=view.GlobalScale.Abs();
            float vertical=Max(.05f,parentScale.Y);
            if(battleWorldScale==null){
                var owner=NCombatRoom.Instance?.GetCreatureNode(pet!.PetOwner?.Creature);
                float height=owner?.Visuals?.Bounds is {} bounds
                    ? bounds.Size.Y*Abs(owner.Visuals.GlobalScale.Y)/vertical:262;
                float scale=Math.Clamp(height*.68f/262f,.61f,.77f);
                float cap=Max(.46f,(view.GlobalPosition.Y+floor*vertical-134)/262f);
                battleWorldScale=Min(scale*vertical,cap);
            }
            root.Scale=new(battleWorldScale.Value/Max(.05f,parentScale.X),battleWorldScale.Value/vertical);
            root.Position=new(center.X,floor);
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
        root.Visible=!HasOverlay;
        float dt=Math.Min(.12f,(float)root.GetProcessDeltaTime());
        FollowOsty(dt);
        time+=dt;hit+=dt;rise+=dt;fall+=dt;drowsy+=dt;
        int hp=Hp;
        bool dead=hp<=0,low=!Camp && hp>0 && 100L*hp<(long)Preferences.Threshold*MaxHp;
        if(dead!=(previous<=0) || !root.IsVisibleInTree())CloseQuote();
        if(hp<previous&&!Camp){blockAtHit=block;hit=0;}
        if(dead && previous>0){
            downAtChange=Camp?down:Math.Max(down,PaintedRig.BraceFrame*block);
            fall=0;
            rise=5;
        }
        if(previous<=0&&!dead){downAtChange=down;rise=0;fall=5;}
        previous=hp;
        if(!dead && !low && hit>.5f && WaitingForPlayer()){
            waiting+=dt;
            if(waiting>=18f){drowsy=0;waiting=0;}
        }else{waiting=0;drowsy=9;}
        float nodTarget=Ease(drowsy/.64f)*(1-Ease((drowsy-1.98f)/.43f));
        nod=Approach(nod,nodTarget,19,dt);
        block=hit<.11f?Mix(blockAtHit,1,Phase(hit,0,.11f)):1-Phase(hit,.20f,.57f);
        // Easing and contact holds are authored on the rig timeline.
        float fallAmount=Math.Clamp(fall/FallDuration,0,1);
        float riseAmount=Math.Clamp(rise/RiseDuration,0,1);
        down=dead?Mix(downAtChange,1,fallAmount):Mix(downAtChange,0,riseAmount);
        slump=Approach(slump,low?1:0,14,dt);
        Locate();
        string s=dead?(fall<FallDuration?"fall":"down"):rise<RiseDuration?"rise":Camp?"sit":hit<.55f?"hit":low?"low":drowsy<2.45f?"idle":"guard";
        if(s!=state){
            root.SetMeta("pose",s);
            state=s;
        }
        art.Draw(dt,time,hit,fall,rise,drowsy,down,block,nod,slump,dead,root.IsVisibleInTree(),rightSeat);
    }
}
