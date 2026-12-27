using STS2RitsuLib.Settings;
using STS2RitsuLib.Utils.Persistence;
using static STS2RitsuLib.Settings.ModSettingsText;

namespace WuppyGuard;
internal static class RitsuOptions {
    public static void Register(){
        const string mod="WuppyGuard";
        var appearance=new ModSettingsCallbackValueBinding<int>(mod,"appearance",SaveScope.Global,Preferences.NextAppearance,Preferences.SaveAppearance,()=>{});
        var skin=new ModSettingsCallbackValueBinding<int>(mod,"outfit",SaveScope.Global,Preferences.NextSkin,Preferences.SaveSkin,()=>{});
        var threshold=new ModSettingsCallbackValueBinding<int>(mod,"lowHp",SaveScope.Global,()=>Preferences.Threshold,Preferences.SetThreshold,()=>{});
        ModSettingsRegistry.Register(mod,page=>page.WithTitle(Literal("站在妈妈身后！【瓦皮替换mod】")).AddSection("companion",section=>{
            section.WithTitle(Literal("同伴设置"));
            section.AddChoice("appearance",Literal("下次启动时的形象"),appearance,new[]{
                new ModSettingsChoiceOption<int>(0,Literal("新版1.1.1")),
                new ModSettingsChoiceOption<int>(1,Literal("旧版1.0.0"))});
            section.AddChoice("outfit",Literal("下次启动时的装扮"),skin,new[]{
                new ModSettingsChoiceOption<int>(0,Literal("原始装扮")),
                new ModSettingsChoiceOption<int>(1,Literal("晴夜闲游"))});
            section.AddIntSlider("lowHp",Literal("低血量动画阈值"),threshold,1,100,1,v=>v+"%",Literal("生命值低于该比例时触发。默认 20%。"));
        }));
    }
}
