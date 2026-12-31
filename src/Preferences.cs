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
    public static bool EventArt { get;private set; }=true;
    public static int NextSkin()=>Read("wuppy-guard.txt") switch {"moon"=>1,"cat-sun"=>2,"cat-moon"=>3,_=>0};
    public static string SkinId(int skin)=>skin switch {1=>"moon",2=>"cat-sun",3=>"cat-moon",_=>"sun"};
    public static void SaveSkin(int skin)=>Write("wuppy-guard.txt",SkinId(skin));
    public static void Load(){
        EventArt=Read("wuppy-event-art.txt")!="off";
        if(int.TryParse(Read("wuppy-low.txt"),out int value))Threshold=Math.Clamp(value,1,100);
    }
    public static void SetEventArt(bool enabled){
        Write("wuppy-event-art.txt",enabled?"on":"off");
        EventArt=enabled;
    }
    public static void SetThreshold(int value){
        value=Math.Clamp(value,1,100);
        Write("wuppy-low.txt",value.ToString());
        Threshold=value;
    }
}
