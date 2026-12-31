using Godot;

namespace WuppyGuard;

internal sealed class PaintedArt {
    static readonly PaintedArt?[] Sets=new PaintedArt[2];
    static readonly (ImageTexture Icon,ImageTexture Detail)?[] Portraits=new (ImageTexture,ImageTexture)?[4];
    static HairLayer? sharedTuft;
    const float TuftHeight=13;

    public static PaintedArt Get(int skin)=>Sets[skin]??=new(skin);

    public static Texture2D Portrait(int skin,bool detail){
        if(skin>=2)skin=2;
        var icons=Portraits[skin]??=ReadPortrait(skin);
        return detail?icons.Detail:icons.Icon;
    }

    static (ImageTexture Icon,ImageTexture Detail) ReadPortrait(int skin){
        using var source=Load(skin>=2?"cat-icon":skin==0?"c-sun-icon":"c-moon-icon");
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

    internal sealed record Face(Vector2 Cheek,Vector2 Eye);
    internal sealed record HairLayer(ImageTexture Texture,Vector2 Offset,float Scale,float Width,float Height);
    public readonly Face Ready,Rest;
    public readonly int Skin;
    public HairLayer Tuft=>sharedTuft??=ReadTuft();

    PaintedArt(int skin){
        Skin=skin;
        // Face markers in the neutral skeleton frame relative to the ground pivot.
        Ready=new(new(-35,-146),new(skin==1?-41.63f:-42.37f,-155));
        Rest=new(new(-20,-141),new(-22,skin==1?-148.39f:-151.15f));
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
