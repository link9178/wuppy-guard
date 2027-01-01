using Godot;

namespace WuppyGuard;

// Cat and shield by 咲霜凌Sharlya, https://www.bilibili.com/opus/1264926275958472727
// Each exposure is from the local, licensed mesh bake. No human hair/face overlays.
internal sealed class CatRig : CompanionRig {
    static readonly Dictionary<string,ImageTexture> cache = new();
    readonly Sprite2D sprite;
    readonly string skin;
    readonly bool camp;
    readonly CatTuft tuft;
    float play=9;
    string current="";
    const int W=416,H=276;
    public CatRig(Node2D parent, bool atCamp, int outfit){
        camp=atCamp;
        skin=outfit==2?"sun":"moon";
        sprite=new Sprite2D{Name=outfit==2?"GoldCat":"BonnetCat",Centered=false,RegionEnabled=true,
            RegionFilterClipEnabled=true,TextureFilter=CanvasItem.TextureFilterEnum.LinearWithMipmaps};
        parent.AddChild(sprite);
        tuft=new CatTuft(parent,sprite,skin,()=>Load("play"));
        // Stage the damage and recovery tracks before a hit can trigger them.
        Load(camp?"camp":"fall");
        if(!camp)Load("hit");
    }
    ImageTexture Load(string name){
        string file=$"Cat/c-{skin}-motion-{name}.webp";
        if(cache.TryGetValue(file,out var tex))return tex;
        using var stream=typeof(CatRig).Assembly.GetManifestResourceStream(file)??throw new FileNotFoundException(file);
        using var bytes=new MemoryStream();
        stream.CopyTo(bytes);
        using var img=new Image();
        if(img.LoadWebpFromBuffer(bytes.ToArray())!=Error.Ok||img.GetWidth()!=9*W||img.GetHeight()%H!=0)
            throw new InvalidDataException(file);
        img.FixAlphaEdges();
        img.GenerateMipmaps();
        return cache[file]=ImageTexture.CreateFromImage(img);
    }
    public void Play()=>play=0;
    public bool OverTuft(Vector2 point)=>tuft.Contains(point);
    public bool Input(InputEvent evt)=>tuft.Input(evt);
    public void CancelCowlick(){tuft.Cancel();play=9;}
    public void Draw(float dt,float time,float hit,float fall,float rise,float drowsy,float groundProgress,
        float block,float nod,float slump,bool dead,bool visible,bool rightSeat){
        play+=dt;
        string name;
        int frame;
        int count=skin=="sun"?5:6;
        if(dead||groundProgress>0){
            name=camp?"camp":"fall";
            frame=Mathf.RoundToInt(Math.Clamp(groundProgress,0,1)*(camp?125:67));
        }else if(!camp&&hit<.6f){
            name="hit";frame=Math.Clamp((int)(hit*35),0,20);
        }else if(!tuft.Active && play<count*.12f){
            name="play";frame=(int)(play/.12f);
        }else if(camp){
            name="rest";frame=(int)(time*24)%72;
        }else if(slump>.48f){
            name="low";frame=(int)(time*24)%48;
        }else if(!tuft.Active && drowsy<2.45f){
            name="play";frame=(int)(drowsy/.12f)%count;
        }else{
            name="idle";frame=(int)(time*24)%84;
        }
        if(name!=current){
            sprite.Texture=Load(name);
            sprite.SetMeta("clip",name);
            current=name;
        }
        sprite.Position=new Vector2(-214-(rightSeat?26:0),-253);
        sprite.RegionRect=new Rect2(frame%9*W,frame/9*H,W,H);
        tuft.Pose(name,frame,dt,visible && !dead && groundProgress<=0 && name!="hit");
    }
}
