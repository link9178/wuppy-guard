using Godot;

namespace WuppyGuard;

internal static class Preferences {
    static string PathFor(string name)=>ProjectSettings.GlobalizePath("user://"+name);
    static string Read(string name){
        var path=PathFor(name);
        return File.Exists(path)?File.ReadAllText(path).Trim():"";
    }
    static void Write(string name,string value){
        var path=PathFor(name);
        var tmp=path+"."+Guid.NewGuid().ToString("N")+".tmp";
        try { File.WriteAllText(tmp,value); File.Move(tmp,path,true); }
        finally { if(File.Exists(tmp)) File.Delete(tmp); }
    }
    public static int Threshold { get;private set; }=20;
    public static int NextSkin()=>Read("wuppy-guard.txt")=="moon"?1:0;
    public static void SaveSkin(int skin)=>Write("wuppy-guard.txt",skin==1?"moon":"sun");
    public static int NextAppearance()=>Read("wuppy-appearance.txt")=="legacy"?1:0;
    public static void SaveAppearance(int appearance)=>Write("wuppy-appearance.txt",appearance==1?"legacy":"painted");
    public static void Load(){
        if(int.TryParse(Read("wuppy-low.txt"),out int value))Threshold=Math.Clamp(value,1,100);
    }
    public static void SetThreshold(int value){
        value=Math.Clamp(value,1,100);
        Write("wuppy-low.txt",value.ToString());
        Threshold=value;
    }
}
