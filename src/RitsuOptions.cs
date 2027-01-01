using STS2RitsuLib.Settings;
using STS2RitsuLib.Utils.Persistence;
using static STS2RitsuLib.Settings.ModSettingsText;

namespace WuppyGuard;
internal static class RitsuOptions {
    public static void Register(){
        const string mod="WuppyGuard";
        var skin=new ModSettingsCallbackValueBinding<int>(mod,"outfit",SaveScope.Global,Preferences.NextSkin,Preferences.SaveSkin,()=>{});
        var threshold=new ModSettingsCallbackValueBinding<int>(mod,"lowHp",SaveScope.Global,()=>Preferences.Threshold,Preferences.SetThreshold,()=>{});
        var eventArt=new ModSettingsCallbackValueBinding<bool>(mod,"eventArt",SaveScope.Global,()=>Preferences.EventArt,Preferences.SetEventArt,()=>{});
        ModSettingsRegistry.Register(mod,page=>page.WithTitle(Literal("站在妈妈身后！【瓦皮替换mod】")).AddSection("companion",section=>{
            section.WithTitle(Literal("同伴设置"));
            section.AddChoice("outfit",Literal("下次启动时的装扮"),skin,new[]{
                new ModSettingsChoiceOption<int>(0,Literal("原始装扮")),
                new ModSettingsChoiceOption<int>(1,Literal("晴夜闲游")),
                new ModSettingsChoiceOption<int>(2,Literal("猫猫 · 金领")),
                new ModSettingsChoiceOption<int>(3,Literal("猫猫 · 戴帽"))},
                Literal("猫猫与四叶盾原画：咲霜凌Sharlya（B站 UID 523950009）。轻点猫猫播放原动图，长按头顶拖动呆毛，松手回弹。"));
            section.AddIntSlider("lowHp",Literal("低血量动画阈值"),threshold,1,100,1,v=>v+"%",Literal("生命值低于该比例时触发。默认 20%。"));
            section.AddToggle("eventArt",Literal("事件配图替换"),eventArt,
                Literal("默认开启。下次进入「落难瓦皮」时，按装扮、玩家角色和选项显示德蕾琪娜的配图与动画。金领和戴帽猫猫分别沿用原装和晴夜闲游的事件图。关闭后使用原版事件图，不影响奖励和同伴互动。"));
        }));
    }
}
