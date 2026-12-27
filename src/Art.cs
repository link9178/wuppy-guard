using Godot;
namespace WuppyGuard;

// The same local pivot is used for both outfits. Rasterize each vector part once.
internal sealed partial class Art {
    static readonly Art?[] cache = new Art?[2];
    public static Art Get(int index) => cache[index] ??= new Art(index==1);
    public readonly Dictionary<string,ImageTexture> Parts=new();
    public Texture2D Icon=>Parts["icon"];
    public Texture2D DetailIcon=>Parts["detailIcon"];
    // Character-relative sides. The visible right eye is nearer the viewer.
    public const int RightEyeX=8, LeftEyeX=42, EyeY=-40;
    readonly bool night;
    const string Ink="#1c1b30";
    const string Defs="""
        <defs>
        <linearGradient id="hair" x1="0" y1="0" x2=".15" y2="1">
        <stop stop-color="#fffef8"/><stop offset=".44" stop-color="#eae9ee"/><stop offset="1" stop-color="#a3aac5"/></linearGradient>
        <linearGradient id="coat" x2=".8" y2=".6"><stop stop-color="#595563"/><stop offset=".55" stop-color="#363749"/><stop offset="1" stop-color="#232336"/></linearGradient>
        <linearGradient id="gold" x2=".6" y2="1"><stop stop-color="#fffac2"/><stop offset=".5" stop-color="#efc262"/><stop offset="1" stop-color="#aa6231"/></linearGradient>
        <linearGradient id="steel" x2="1" y2=".45"><stop stop-color="#b2bfda"/><stop offset=".29" stop-color="#555c76"/><stop offset=".7" stop-color="#858599"/><stop offset="1" stop-color="#32354e"/></linearGradient>
        <linearGradient id="iris" x2="0" y2="1"><stop stop-color="#8b3126"/><stop offset=".5" stop-color="#fda71b"/><stop offset="1" stop-color="#eaf989"/></linearGradient>
        <linearGradient id="blueIris" x2="0" y2="1"><stop stop-color="#355581"/><stop offset=".52" stop-color="#578ddb"/><stop offset="1" stop-color="#a0def6"/></linearGradient>
        <linearGradient id="skin" x2=".21" y2="1"><stop stop-color="#fffdfb"/><stop offset=".72" stop-color="#fff5f3"/><stop offset="1" stop-color="#dfd1da"/></linearGradient>
        </defs>
        """;
    void Part(string name,int halfWidth,int halfHeight,string paths){
        var svg=$"""<svg xmlns="http://www.w3.org/2000/svg" width="{2*halfWidth}" height="{2*halfHeight}" viewBox="{-halfWidth} {-halfHeight} {2*halfWidth} {2*halfHeight}">{Defs}<g stroke="{Ink}" stroke-width="2.6" stroke-linejoin="round" stroke-linecap="round">{paths}</g></svg>""";
        using var img=new Image();
        if(img.LoadSvgFromString(svg,name=="icon"?.55f:2f)!=Error.Ok)throw new InvalidDataException(name);
        img.FixAlphaEdges();
        img.GenerateMipmaps();
        Parts[name]=ImageTexture.CreateFromImage(img);
    }
    const string Face="""
        <path fill="url(#hair)" d="M-58 -37Q-63 -98 -11 -104Q36 -112 54 -81Q73 -59 56 -23Q53 -9 36 -6L19 -12L-10 3Q-49 12 -58 -37Z"/>
        <path fill="#ffecd9" d="M-35 -51Q-32 -90 12 -85Q52 -89 53 -51L51 -29Q49 -11 19 -2Q7 1 -20 -14L-30 -24Q-48 -25 -40 -42Z"/>
        <path fill="#f8caba" stroke="none" d="M-29 -39L-13 -62L39 -60L48 -53L48 -66L12 -84L-32 -75L-34 -35L-9 -10L-13 -23Z"/>
        <ellipse fill="#ffaf9b" stroke="none" opacity=".68" cx="40" cy="-24" rx="7" ry="3"/>
        <path d="M38 -20l2 -3m3 3l2 -3" stroke="#e88b82" stroke-width="1.2"/>
        <path d="M23 -15q4 3 8 0" stroke="#744d50" fill="none" stroke-width="1.9"/>
        """;
    const string Bangs="""
        <path fill="url(#hair)" d="M-11 -104Q-56 -103 -60 -57Q-66 -28 -50 -18L-54 -28Q-45 -4 -24 -7L-29 -14Q-21 -9 -16 -16Q-25 -35 -20 -52Q-13 -75 2 -85Q0 -72 -9 -60Q5 -66 16 -80Q18 -47 34 -31Q46 -20 55 -25Q68 -48 54 -81Q35 -112 -11 -104Z"/>
        <path fill="#858fae" stroke="none" opacity=".72" d="M-53 -73Q-66 -35 -42 -25L-43 -36Q-35 -17 -24 -15Q-29 -24 -27 -37Q-34 -47 -36 -74Q-48 -50 -43 -40Q-57 -55 -53 -73Z"/>
        <path fill="#a3acc5" stroke="none" opacity=".64" d="M24 -74Q26 -49 42 -35Q49 -29 55 -30Q54 -36 50 -41Q34 -48 24 -74Z"/>
        <path fill="#f9f8f3" stroke="none" d="M-32 -89Q-2 -107 23 -98L12 -93L19 -90Q-10 -98 -32 -70Z"/>
        <path d="M-36 -76Q-46 -45 -31 -33M-12 -100Q-16 -83 -24 -77M24 -95Q34 -85 36 -67M44 -81Q51 -69 54 -56" stroke="#9ba2b7" stroke-width="2" fill="none"/>
        <g fill="#fffef0" stroke="none"><path d="M-20 -84l3 7l7 2l-7 3l-3 7l-3 -7l-7 -3l7 -2Z"/><circle cx="-33" cy="-69" r="3"/><circle cx="39" cy="-76" r="3"/></g>
        """;
    const string Eye="""
        <path d="M-14 -9Q-1 -17 13 -10Q17 10 2 14Q-12 14 -14 -9Z" fill="#fff" stroke-width="2"/>
        <ellipse cx="3" cy="0" rx="10.3" ry="13" fill="url(#iris)" stroke="#87493a" stroke-width="1.2"/>
        <ellipse cx="3" cy="-2" rx="4.7" ry="7" fill="#873122" stroke="none"/>
        <path fill="#261f36" stroke="none" d="M-20 -17L-10 -14Q4 -20 17 -10Q0 -13 -12 -5L-21 -11L-14 -11Z"/>
        <path fill="white" stroke="none" d="M-2 -11L0 -7L4 -6L0 -4L-2 0L-4 -4L-8 -6L-4 -7Z"/>
        <circle fill="white" stroke="none" cx="8" cy="6" r="2.5"/>
        """;
    const string Tuft="""<path d="M0 2Q-18 -39 -42 -18Q-17 -17 0 2Q13 -21 32 -18Q20 -32 0 -13Z" fill="url(#hair)" stroke-width="2.3"/>""";
    const string Flower="""
        <path fill="#344465" d="M0 -10C-14 -30 -32 -1 -11 0C-33 10 -7 30 0 11C9 30 31 10 11 0C31 -11 9 -31 0 -10Z"/>
        <path fill="#7488ae" stroke="none" d="M-2 -4Q-20 -20 -13 -6L-3 -1Q-21 8 -8 10L0 3Q9 18 11 8L3 1Q19 -8 9 -12Z"/>
        <circle r="4.8" fill="url(#gold)" stroke-width="1.5"/>
        """;
    static string At(int x,int y,string body,double scale=1)=>FormattableString.Invariant($"<g transform='translate({x} {y}) scale({scale})'>{body}</g>");
    Art(bool night) {
        this.night=night;
        var horns=night?"""
            <path fill="#63433e" d="M-56 -61Q-64 -120 3 -112Q54 -114 56 -76L46 -84Q-6 -117 -49 -68Z"/>
            <path fill="#805945" d="M-43 -86C-75 -80 -62 -110 -45 -97C-49 -120 -16 -112 -33 -92Z M40 -90C27 -111 54 -119 53 -100Q75 -106 61 -86Z"/>
            <path d="M-49 -92l-6 -5m16 3l2 -9M47 -95l2 -8m5 11l6 -4" stroke="#f7d89b" stroke-width="4"/>
            """ : "";
        horns+="""
            <path d="M-51 -69L-44 -95L-26 -79L-30 -66Z M40 -84L53 -91L54 -72L47 -68Z" fill="url(#coat)"/>
            <path d="M-44 -84L-33 -76M49 -83l-4 4" stroke="#596180"/>
            <path d="M-47 -76L-64 -51L-51 -53L-43 -46L-39 -75Z" fill="#353c69"/>
            <path d="M-47 -71L-47 -56L-53 -59" stroke="#ffde71" fill="none"/>
            """;
        const string RoundedFace = """
            <path fill="url(#hair)" d="M-59 -42C-65 -80 -43 -105 -11 -106C29 -111 59 -94 63 -64C68 -34 55 -13 37 -9C29 -7 23 -10 19 -11C7 1 -3 5 -19 3C-41 3 -57 -13 -59 -42Z"/>
            <path fill="url(#skin)" d="M-35 -51Q-32 -90 12 -85Q52 -89 53 -51Q56 -38 53 -28C51 -12 37 -1 20 -1C6 2 -10 -6 -20 -13Q-28 -18 -30 -24Q-48 -25 -40 -42Z"/>
            <path fill="#e9d9e1" stroke="none" d="M-29 -39L-13 -62L39 -60L48 -53L48 -66L12 -84L-32 -75L-34 -35L-9 -10L-13 -23Z"/>
            <ellipse fill="#efa9b8" stroke="none" opacity=".62" cx="39" cy="-24" rx="8" ry="3.5"/>
            <path d="M38 -20l2 -3m3 3l2 -3" stroke="#cf829b" stroke-width="1.2"/>
            <path d="M23 -15q4 3 8 0" stroke="#744d50" fill="none" stroke-width="1.9"/>
            """;
        string leftEye=At(LeftEyeX,EyeY,Eye.Replace("url(#iris)","url(#blueIris)")
            .Replace("#87493a","#3f568e").Replace("#873122","#263e7d"),.66);
        Part("head",72,120,RoundedFace+leftEye);
        Part("fringe",72,120,Bangs+horns);
        Part("eye",24,21,Eye+"""<ellipse cx="-5" cy="7" rx="1.55" ry="1.2" fill="#ffdaa5" stroke="none"/>""");
        Part("lid",24,21,"""<path d="M-14 1Q0 10 13 0M-12 2L-17 0" fill="none" stroke-width="4"/>""");
        Part("sprout",46,32,Tuft);
        Part("paintedBlush",39,19,"""
            <ellipse cx="-5" cy="0" rx="27" ry="12" fill="#ea8780" stroke="none" opacity=".54"/>
            <path d="M-20 4l4 -6m4 7l5 -6m5 7l4 -6" fill="none" stroke="#ad575f" stroke-width="2.5"/>
            """);
        Part("shyEye",24,21,"""
            <path d="M-16 -5Q-7 -8 3 -1Q11 0 14 -5M-11 -6l-5 -4M-5 -5l-3 -7" fill="none" stroke="#422b3c" stroke-width="3.2"/>
            """);
        Part("blush",68,112,"""
            <ellipse cx="18" cy="-21" rx="15" ry="6.5" fill="#eb888c" stroke="none" opacity=".88"/>
            <path d="M8 -18l3 -5m4 6l3 -5m4 5l3 -5" fill="none" stroke="#a65467" stroke-width="2"/>
            <path d="M22 -14Q32 -10 42 -15L39 -9Q33 -4 25 -8Z" fill="#fff0f3" stroke="none"/>
            <path d="M28 -12q4 -4 8 0" fill="none" stroke="#854956" stroke-width="1.8"/>
            """);
        Part("heart",19,19,"""
            <path d="M0 -7C-10 -22 -27 -4 -12 6L0 16Q6 12 13 5C27 -7 10 -21 0 -7Z" fill="#e39a9a" stroke="#543447" stroke-width="2.2"/>
            <path d="M-11 -4q1 -6 6 -3" fill="none" stroke="#ffe4d1" stroke-width="2"/>
            """);
        Part("tail",46,54,"""
            <path fill="url(#hair)" d="M-7 0Q-5 14 -37 17Q-35 45 -3 40L-11 49Q18 46 14 20L21 25Q18 5 6 2Z"/>
            <path fill="#8792b0" stroke="none" d="M-34 21Q-23 39 6 26Q-2 36 -20 33Q-10 39 0 36L-4 44Q14 41 10 21L-5 12Z"/>
            <ellipse rx="12" ry="7" fill="#67453d"/><path d="M-6 -1L4 2" stroke="#c89464"/>
            """);
        string portrait=At(0,69,Face+leftEye+At(RightEyeX,EyeY,Eye)+Bangs+horns+At(-5,-102,Tuft),1.02);
        Part("icon",82,82,portrait);
        Part("detailIcon",82,82,portrait);
        Dress();
        Gear();
    }
}
