using Godot;
using System.Text.Json;

namespace WuppyGuard;

internal sealed class PoseBlend {
    // The offline animation and the preview share this pixel grid and ground origin.
    static readonly Vector2 Cell=new(416,276), Origin=new(214,253);
    const int Columns=9;
    sealed record Clip(ImageTexture Texture,Vector3[] Hair);
    static readonly Dictionary<string,Clip> clips=new();
    static readonly Lazy<Dictionary<string,float[][]>> tracks=new(()=>{
        using var stream=Resource("motion-hair.json");
        return JsonSerializer.Deserialize<Dictionary<string,float[][]>>(stream)!;
    });
    static readonly Shader shader=new(){Code="""
        shader_type canvas_item;
        uniform sampler2D frames : source_color, filter_linear_mipmap, repeat_disable;
        uniform vec2 cell;
        uniform vec2 tile;
        uniform vec2 tile_scale;
        uniform vec2 eye;
        uniform float squint;
        uniform vec4 scene_tint : source_color;

        void fragment() {
            vec2 pixel=UV*cell;
            vec2 delta=(pixel-eye)/vec2(15.0,12.0);
            pixel.y+=delta.y*7.5*squint*(1.0-smoothstep(0.4,1.25,length(delta)));
            vec2 local=clamp(pixel,vec2(0.5),cell-vec2(0.5))/cell;
            COLOR=texture(frames,(tile+local)*tile_scale)*scene_tint;
        }
        """};
    readonly Clip clip;
    readonly ShaderMaterial material=new(){Shader=shader};
    readonly ColorRect body;

    static Stream Resource(string file)=>typeof(PoseBlend).Assembly
        .GetManifestResourceStream("WuppyGuard.ArtAssets."+file)??throw new FileNotFoundException(file);

    static Clip ReadClip(string key){
        if(clips.TryGetValue(key,out var cached))return cached;
        using var stream=Resource(key+".webp");
        using var bytes=new MemoryStream();
        stream.CopyTo(bytes);
        using var image=new Image();
        if(image.LoadWebpFromBuffer(bytes.ToArray())!=Error.Ok)throw new InvalidDataException(key);
        image.FixAlphaEdges();
        image.GenerateMipmaps();
        var hair=tracks.Value[key].Select(p=>new Vector3(p[0],p[1],p[2])).ToArray();
        return clips[key]=new(ImageTexture.CreateFromImage(image),hair);
    }

    public PoseBlend(Node2D root,int skin,bool camp,Vector2 eye,Color tint){
        clip=ReadClip($"c-{(skin==0?"sun":"moon")}-motion-{(camp?"camp":"fall")}");
        material.SetShaderParameter("frames",clip.Texture);
        material.SetShaderParameter("tile_scale",Cell/clip.Texture.GetSize());
        material.SetShaderParameter("cell",Cell);
        material.SetShaderParameter("eye",Origin+eye);
        material.SetShaderParameter("scene_tint",tint);
        body=new ColorRect{Name="PaintedBody",Size=Cell,Position=-Origin,Material=material,
            MouseFilter=Control.MouseFilterEnum.Ignore};
        root.AddChild(body);
    }
    static Vector2 Tile(int index)=>new(index%Columns,index/Columns);

    public Vector3 Draw(float progress,Vector2 offset){
        // Sample a complete exposure. Mixing two moving hands produces double contours.
        int index=Mathf.RoundToInt(Math.Clamp(progress,0,1)*(clip.Hair.Length-1));
        body.Position=offset-Origin;
        material.SetShaderParameter("tile",Tile(index));
        return clip.Hair[index]+new Vector3(offset.X,offset.Y,0);
    }
    public void SetSquint(float squint)=>material.SetShaderParameter("squint",squint);
}
