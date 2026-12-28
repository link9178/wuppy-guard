using Godot;
namespace WuppyGuard;

internal sealed partial class Art {
    static Art? effects;
    public static Art Effects=>effects??=new Art();
    public readonly Dictionary<string,ImageTexture> Parts=new();
    const string Ink="#1c1b30";
    void Part(string name,int halfWidth,int halfHeight,string paths){
        var svg=$"""<svg xmlns="http://www.w3.org/2000/svg" width="{2*halfWidth}" height="{2*halfHeight}" viewBox="{-halfWidth} {-halfHeight} {2*halfWidth} {2*halfHeight}"><g stroke="{Ink}" stroke-width="2.6" stroke-linejoin="round" stroke-linecap="round">{paths}</g></svg>""";
        using var img=new Image();
        if(img.LoadSvgFromString(svg,2f)!=Error.Ok)throw new InvalidDataException(name);
        img.FixAlphaEdges();
        img.GenerateMipmaps();
        Parts[name]=ImageTexture.CreateFromImage(img);
    }
    Art(){
        Part("paintedBlush",39,19,"""
            <ellipse cx="-5" cy="0" rx="27" ry="12" fill="#ea8780" stroke="none" opacity=".54"/>
            <path d="M-20 4l4 -6m4 7l5 -6m5 7l4 -6" fill="none" stroke="#ad575f" stroke-width="2.5"/>
            """);
        Part("heart",19,19,"""
            <path d="M0 -7C-10 -22 -27 -4 -12 6L0 16Q6 12 13 5C27 -7 10 -21 0 -7Z" fill="#e39a9a" stroke="#543447" stroke-width="2.2"/>
            <path d="M-11 -4q1 -6 6 -3" fill="none" stroke="#ffe4d1" stroke-width="2"/>
            """);
        Gear();
    }
}
