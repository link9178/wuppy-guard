using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Modding;

namespace WuppyGuard;
[ModInitializer(nameof(Init))]
public static class Entry {
    public static void Init() {
        
        var h = new Harmony("local.wuppyguard.visual");
        Visuals.Install(h);
    }
}

