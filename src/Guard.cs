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
    public bool Matches(NCreatureVisuals target)=>view==target;
    public bool Input(InputEvent evt)=>Alive&&root.IsVisibleInTree()&&art.Input(evt);
    public void CancelCowlick()=>art.CancelCowlick();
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
    public Guard(NCreatureVisuals? v,Creature? pet,Badge? relic,NRestSiteCharacter? seat=null) {
        view=v;this.pet=pet;this.relic=relic;this.seat=seat;previous=Hp;
        down=downAtChange=previous<=0?1:0;
        try {
            var vectorArt=Art.Get(Visuals.Skin);
            art=Visuals.Legacy?new LegacyRig(root,vectorArt,Camp):new PaintedRig(root,PaintedArt.Get(Visuals.Skin),vectorArt,Camp);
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
        if(view!=null && GodotObject.IsInstanceValid(view))view.Body.Visible=true;
        if(GodotObject.IsInstanceValid(root))root.QueueFree();
    }
    static float Ease(float t){t=Math.Clamp(t,0,1);return t*t*(3-2*t);}
    static float Mix(float a,float b,float t)=>a+(b-a)*t;
    static float Approach(float value,float target,float speed,float dt)=>Mix(value,target,1-Exp(-speed*dt));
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
            root.GlobalTransform=new Transform2D(new Vector2(right&&Visuals.Legacy?-sz:sz,0),new Vector2(0,sz),placement);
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
        block=hit<.11f?Mix(blockAtHit,1,Ease(hit/.11f)):1-Ease((hit-.20f)/.37f);
        down=dead?Mix(downAtChange,1,Ease((fall-.06f)/.78f)):Mix(downAtChange,0,Ease((rise-.14f)/1.04f));
        slump=Approach(slump,low?1:0,14,dt);
        Locate();
        string s=dead?(fall<.84f?"fall":"down"):rise<1.35f?"rise":Camp?"sit":hit<.55f?"hit":low?"low":drowsy<2.45f?"idle":"guard";
#if DEBUG
        if(s!=state)GD.Print("[GUARD] ",s," hp=",hp," max=",MaxHp," camp=",Camp," scale=",root.GlobalScale," pos=",root.GlobalPosition," t=",time);
#endif
        if(s!=state){
            root.SetMeta("pose",s);
            state=s;
        }
        art.Draw(dt,time,hit,rise,drowsy,down,block,nod,slump,dead,root.IsVisibleInTree(),rightSeat);
    }
}

