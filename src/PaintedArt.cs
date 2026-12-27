using Godot;

namespace WuppyGuard;

internal sealed class PaintedArt {
    static readonly PaintedArt?[] Sets=new PaintedArt[2];
    static readonly (ImageTexture Icon,ImageTexture Detail)?[] Portraits=new (ImageTexture,ImageTexture)?[2];
    static HairLayer? sharedTuft;
    const float HeadWidth=116;
    const float TuftHeight=13;

    public static PaintedArt Get(int skin)=>Sets[skin]??=new(skin);

    public static Texture2D Portrait(int skin,bool detail){
        var icons=Portraits[skin]??=ReadPortrait(skin);
        return detail?icons.Detail:icons.Icon;
    }

    static (ImageTexture Icon,ImageTexture Detail) ReadPortrait(int skin){
        using var source=Load(skin==0?"c-sun-icon":"c-moon-icon");
        var bounds=VisibleBounds(source.GetData(),source.GetWidth(),source.GetHeight());
        using var figure=source.GetRegion(bounds);
        const int detailSize=328,iconSize=90;
        float scale=304f/Math.Max(bounds.Size.X,bounds.Size.Y);
        figure.Resize(Mathf.RoundToInt(bounds.Size.X*scale),Mathf.RoundToInt(bounds.Size.Y*scale),Image.Interpolation.Lanczos);
        using var portrait=Image.CreateEmpty(detailSize,detailSize,false,Image.Format.Rgba8);
        var size=figure.GetSize();
        portrait.BlitRect(figure,new Rect2I(Vector2I.Zero,size),(new Vector2I(detailSize,detailSize)-size)/2);
        var detail=Texture(portrait);
        portrait.ClearMipmaps();
        portrait.Resize(iconSize,iconSize,Image.Interpolation.Lanczos);
        return (Texture(portrait),detail);
    }

    internal sealed record Pose(ImageTexture Texture,Vector2 Position,float Scale,Vector2 Head,
        Vector2 Hair,float HairAngle,Vector2 Cheek,Vector2 EyeUv);
    internal sealed record HairLayer(ImageTexture Texture,Vector2 Offset,float Scale,float Width,float Height);
    readonly record struct Landmarks(float HeadWidth,Vector2I Ground,Vector2I Head,Vector2I Hair,
        float HairAngle=0,Vector2I Cheek=default,Vector2I Eye=default,Rect2I Crown=default);

    public readonly Pose Ready,Brace,Down,Rest,Stumble,Kneel;
    public HairLayer Tuft=>sharedTuft??=ReadTuft();

    PaintedArt(int skin){
        bool moon=skin==1;
        string prefix=moon?"c-moon":"c-sun";
        // Register every drawing to the assumed ground contact and the width of the silver bob,
        // independent of the shield, hat and the dimensions of the transparent canvas.
        Ready=ReadPose(prefix,"ready",moon
            ?new(535,new(454,1186),new(487,341),new(534,180),-.04f,new(550,432),new(519,385),new(464,130,132,70))
            :new(528,new(464,1169),new(489,365),new(526,195),-.04f,new(560,464),new(533,419),new(303,40,403,168)),-22);
        Brace=ReadPose(prefix,"brace",moon
            ?new(515,new(462,1167),new(479,470),new(601,332),.26f,Crown:new(539,270,119,81))
            :new(510,new(459,1157),new(477,458),new(555,321),.24f,Crown:new(328,154,409,180)),-22);
        Down=ReadPose(prefix,"down",moon
            ?new(533,new(726,718),new(900,360),new(1024,245),.42f,Crown:new(951,183,153,79))
            :new(535,new(721,716),new(893,344),new(1027,201),.42f,Crown:new(842,47,370,223)),-17);
        Rest=ReadPose(prefix,"rest",moon
            ?new(466,new(558,953),new(651,294),new(678,166),-.12f,new(618,379),new(597,346),new(621,118,124,61))
            :new(469,new(548,927),new(676,274),new(678,130),-.12f,new(617,369),new(597,332),new(568,62,207,83)),-38);
        Stumble=ReadPose(prefix,"stumble",moon
            ?new(540,new(548,904),new(766,421),new(875,262),.40f)
            :new(540,new(590,859),new(796,363),new(945,209),.51f),-16);
        Kneel=ReadPose(prefix,"kneel",moon
            ?new(603,new(463,990),new(669,391),new(768,205),.06f)
            :new(582,new(493,950),new(689,317),new(780,119),.03f),-33);
    }

    static Image Load(string imageName){
        using var stream=typeof(PaintedArt).Assembly.GetManifestResourceStream($"WuppyGuard.ArtAssets.{imageName}.png")
            ??throw new FileNotFoundException("Missing companion image",imageName);
        using var buffer=new MemoryStream();
        stream.CopyTo(buffer);
        var image=new Image();
        if(image.LoadPngFromBuffer(buffer.ToArray())==Error.Ok){
            image.Convert(Image.Format.Rgba8);
            return image;
        }
        image.Dispose();
        throw new InvalidDataException("Unreadable companion image: "+imageName);
    }

    static Pose ReadPose(string prefix,string state,Landmarks marks,float footX){
        using var image=Load(prefix+"-"+state);
        if(prefix=="c-sun"&&state=="rest"){
            using var expression=Load(prefix+"-expression");
            Rect2I[] regions=[new(563,254,70,44),new(555,300,79,56),new(623,367,68,36)];
            foreach(var area in regions)image.BlendRect(expression,area,area.Position);
        }
        if(marks.Crown.HasArea()){
            // Limit the hair-free paint to the crown so the approved face and costume are unchanged.
            using var crown=Load(prefix+"-"+state+"-crown");
            if(crown.GetSize()!=image.GetSize())throw new InvalidDataException("Misaligned crown: "+prefix+"-"+state);
            image.BlitRect(crown,marks.Crown,marks.Crown.Position);
        }
        int width=image.GetWidth(),height=image.GetHeight();
        var bounds=VisibleBounds(image.GetData(),width,height);
        float scale=HeadWidth/marks.HeadWidth;
        var pivot=new Vector2(footX,0);
        Vector2 Map(Vector2I coordinate)=>pivot+(Vector2)(coordinate-marks.Ground)*scale;
        using var cropped=image.GetRegion(bounds);
        var eyeUv=(Vector2)(marks.Eye-bounds.Position)/(Vector2)bounds.Size;
        return new(Texture(cropped),Map(bounds.Position),scale,Map(marks.Head),Map(marks.Hair),marks.HairAngle,Map(marks.Cheek),eyeUv);
    }

    static HairLayer ReadTuft(){
        // This is the small painted cowlick from the approved C camp artwork.
        using var reference=Load("c-sun-rest");
        var root=new Vector2I(678,131);
        Vector2[] mask=[new(583,66),new(769,66),new(769,118),new(738,114),new(700,122),
            new(684,135),new(672,135),new(645,112),new(583,105)];
        var area=new Rect2I(583,66,187,70);
        using var clipped=reference.GetRegion(area);
        var pixels=clipped.GetData();
        int cutWidth=area.Size.X,cutHeight=area.Size.Y;
        for(int y=0;y<cutHeight;y++){
            for(int x=0;x<cutWidth;x++){
                if(!Geometry2D.IsPointInPolygon((Vector2)(area.Position+new Vector2I(x,y)),mask))
                    pixels[(y*cutWidth+x)*4+3]=0;
            }
        }
        var visible=VisibleBounds(pixels,cutWidth,cutHeight);
        float scale=TuftHeight/(root.Y-area.Position.Y-visible.Position.Y);
        clipped.SetData(cutWidth,cutHeight,false,Image.Format.Rgba8,pixels);
        return new(Texture(clipped),(Vector2)(area.Position-root),scale,visible.Size.X*scale,TuftHeight);
    }

    static Rect2I VisibleBounds(byte[] pixels,int width,int height){
        int left=width,top=height,right=-1,bottom=-1;
        for(int y=0;y<height;y++){
            for(int x=0;x<width;x++){
                if(pixels[(y*width+x)*4+3]<192)continue;
                left=Math.Min(left,x);top=Math.Min(top,y);
                right=Math.Max(right,x);bottom=Math.Max(bottom,y);
            }
        }
        if(right<0)throw new InvalidDataException("Empty companion pose");
        return new Rect2I(left,top,right-left+1,bottom-top+1).Grow(4).Intersection(new(0,0,width,height));
    }

    static ImageTexture Texture(Image image){
        image.FixAlphaEdges();
        image.GenerateMipmaps();
        return ImageTexture.CreateFromImage(image);
    }
}
