using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.RestSite;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.RestSite;
using MegaCrit.Sts2.Core.Nodes.Relics;
using Pet = MegaCrit.Sts2.Core.Models.Monsters.Wuppy;
using Badge = MegaCrit.Sts2.Core.Models.Relics.Wuppy;

namespace WuppyGuard;

internal static class Visuals {
    static readonly List<Guard> guards = new();
    internal static int Skin {get; private set;}
    internal static bool Legacy {get; private set;}

    internal static void Install(Harmony h) {
        try {Skin = Preferences.NextSkin();}
        catch(Exception e){GD.PushWarning("[WuppyGuard] "+e.Message);}
        try {Legacy=Preferences.NextAppearance()==1;}
        catch(IOException e){GD.PushWarning("[WuppyGuard] "+e.Message);}
        try {Preferences.Load();} catch(IOException e){GD.PushWarning("[WuppyGuard] "+e.Message);}
        ((SceneTree)Engine.GetMainLoop()).ProcessFrame += RegisterOptions;
        var input=AccessTools.Method(typeof(NGame),"_Input");
        if(input!=null)h.Patch(input,prefix:new HarmonyMethod(typeof(Visuals),nameof(GameInput)));
        ((SceneTree)Engine.GetMainLoop()).Root.FocusExited += CancelCowlicks;
        Hook(typeof(NCreature), "_Ready", nameof(Battle));
        if(AccessTools.Method(typeof(NCreature),"WuppyTweenHelper")!=null)
            Hook(typeof(NCreature),"WuppyTweenHelper",nameof(Footing));
        Hook(typeof(NRestSiteCharacter), "_Ready", nameof(Camp));
        Hook(typeof(NRelic), "Reload", nameof(Relic));
        try {
            var iconGetter=AccessTools.PropertyGetter(typeof(RelicModel),nameof(RelicModel.BigIcon));
            if(iconGetter!=null)h.Patch(iconGetter,prefix:new HarmonyMethod(typeof(Visuals),nameof(DetailIcon)));
        }catch(Exception e){GD.PushWarning("[WuppyGuard] detail icon "+e.Message);}
        try {
            var target=AccessTools.Method(typeof(RestoreRestSiteOption),"DoLocalPostSelectVfx");
            if(target?.ReturnType==typeof(Task))
                h.Patch(target,prefix:new HarmonyMethod(typeof(Visuals),nameof(ShowRise)));
        } catch(Exception e){GD.PushWarning("[WuppyGuard] "+e.Message);}
        ((SceneTree)Engine.GetMainLoop()).ProcessFrame += Tick;
        GD.Print("[WuppyGuard] ready, style=",Legacy?"legacy":"C"," outfit=",Skin==0?"sun":"moon");
        void Hook(Type t, string method, string postfix) {
            try {
                var target=AccessTools.Method(t,method);
                if(target==null) throw new MissingMethodException(t.Name,method);
                h.Patch(target,postfix:new HarmonyMethod(typeof(Visuals),postfix));
            }catch(Exception e){GD.PushWarning("[WuppyGuard] "+e.Message);}
        }
    }
    static void CancelCowlicks(){
        foreach(var guard in guards)guard.CancelCowlick();
    }
    static bool GameInput(NGame __instance,InputEvent __0){
        if(__0 is not InputEventMouse)return true;
        for(int i=guards.Count-1;i>=0;i--){
            if(!guards[i].Input(__0))continue;
            __instance.GetViewport().SetInputAsHandled();
            return false;
        }
        return true;
    }
    static void RegisterOptions(){
        ((SceneTree)Engine.GetMainLoop()).ProcessFrame -= RegisterOptions;
        try {RitsuOptions.Register();GD.Print("[WuppyGuard] Ritsu settings ready");}
        catch(FileNotFoundException){ /* Standalone wardrobe remains available. */ }
        catch(Exception e){GD.PushWarning("[WuppyGuard] settings: "+e);}
    }
    // Use the native vertical tween as a progress value. Its horizontal starting
    // point already includes our previous adjustment when Osty leaves or returns.
    static void Footing(NCreature __instance, NCreature __0) {
        if(__instance.Entity.Monster is not Pet || !__instance.Visuals.HasNode("DreChena"))return;
        var b=__instance.Visuals.Bounds;
        var signedY=b.Position.Y+b.Size.Y*.5f;
        var front=Math.Clamp((-signedY-185f)/200f,0f,1f);
        float dy=-signedY-b.Size.Y*.5f-3f;
        if(front==0 && __instance.Entity.PetOwner?.Osty==null){
            __instance.Position=new(__instance.Position.X,__0.Position.Y+dy*__instance.Visuals.Scale.Y);
            return;
        }
        float x=__0.Hitbox.Size.X+50;
        // The initial palm centre is 150 units past the owner's right edge.
        // Clear both health bars and allow room for the prone pose.
        float forward=__0.Hitbox.Size.X*.5f+150+249;
        x=Mathf.Lerp(x,Math.Max(x,forward),front);
        __instance.Position=__0.Position+new Vector2(x,dy*__instance.Visuals.Scale.Y);
        guards.Find(g=>g.Matches(__instance.Visuals))?.SetFront(__instance,__0,front,x);
    }
    static void Battle(NCreature __instance) {
        try {
            if(__instance.Entity.Monster is Pet){
                var v=__instance.Visuals;
                if(v.HasNode("DreChena"))return;
                guards.Add(new Guard(v, __instance.Entity, null));
                var center=v.Bounds.Position+v.Bounds.Size*.5f;
                v.Bounds.Size=new(181,234);
                v.Bounds.Position=center-v.Bounds.Size*.5f;
            }
        }catch(Exception e){GD.PushWarning("[WuppyGuard] battle "+e);}
    }
    static void Camp(NRestSiteCharacter __instance) {
        try {
            var relic=__instance.Player.Relics.OfType<Badge>().FirstOrDefault();
            if(relic!=null&&!__instance.HasNode("DreChena")) guards.Add(Guard.AtFire(__instance,relic));
        }catch(Exception e){GD.PushWarning("[WuppyGuard] camp "+e);}
    }
    static bool ShowRise(RestoreRestSiteOption __instance, ref Task __result) {
        try {
            var owner=AccessTools.Property(typeof(RestSiteOption),"Owner")?.GetValue(__instance);
            var match=guards.FirstOrDefault(g=>g.Alive && g.AtSeatOf(owner));
            if(match==null)return true;
            __result=match.AnimateRestore();
            return false;
        }catch(Exception e){GD.PushWarning("[WuppyGuard] "+e.Message);return true;}
    }
    static void Relic(NRelic __instance,RelicModel? ____model) {
        try {
            if(!__instance.IsNodeReady() || __instance.Icon==null || ____model is not Badge) return;
            SetIcon(__instance);
        }catch(Exception e){GD.PushWarning("[WuppyGuard] icon "+e.Message);}
    }
    static void SetIcon(NRelic n){
        n.Icon.Texture=Legacy?Art.Get(Skin).Icon:PaintedArt.Portrait(Skin,detail:false);
        n.Outline.Visible=false;
    }
    static bool DetailIcon(RelicModel __instance, ref Texture2D __result){
        if(__instance is not Badge)return true;
        try{
            __result=Legacy?Art.Get(Skin).DetailIcon:PaintedArt.Portrait(Skin,detail:true);
            return false;
        }catch(Exception e){
            GD.PushWarning("[WuppyGuard] detail icon "+e.Message);
            return true;
        }
    }
    static void Tick(){
        for(int i=guards.Count-1;i>=0;i--){
            var a=guards[i];
            try {
                if(a.Alive){a.Tick();continue;}
            }catch(Exception e){
                GD.PushWarning("[WuppyGuard] stopped visual "+e);
                a.Restore();
            }
            guards.RemoveAt(i);
        }
    }
}
