using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Events;
using MegaCrit.Sts2.Core.Nodes.Events;
using MegaCrit.Sts2.Core.Nodes.Rooms;

namespace WuppyGuard;

internal sealed class RescueEvent
{
    private static readonly ConditionalWeakTable<NEventLayout, RescueEvent> Scenes = new();
    private readonly string rescueArt;
    private readonly TextureRect portrait;
    private Tween? animation;

    private readonly WuppyInTrouble trouble;

    private RescueEvent(TextureRect portrait, CharacterModel character, WuppyInTrouble trouble)
    {
        this.portrait = portrait;
        this.trouble = trouble;
        rescueArt = "02-救援-" + Rescuer(character);
    }

    internal static void Install(Harmony harmony)
    {
        try
        {
            var enter = AccessTools.Method(typeof(NEventLayout), nameof(NEventLayout.SetEvent));
            var choose = AccessTools.Method(typeof(NEventRoom), "BeforeOptionChosen");
            if (enter == null || choose == null) return;
            harmony.Patch(choose, postfix: new HarmonyMethod(typeof(RescueEvent), nameof(Chosen)));
            harmony.Patch(enter, postfix: new HarmonyMethod(typeof(RescueEvent), nameof(Enter)));
        }
        catch (Exception e) { GD.PushWarning("[WuppyGuard] event hooks: " + e.Message); }
    }

    // Check the selected model only. A loaded assembly can register several characters.
    private static string Rescuer(CharacterModel hero)
    {
        string id = hero.Id.Entry;
        const string watcher = "观者-Watcher";
        const string fallback = "新增角色通用-Generic";
        switch (id.ToUpperInvariant())
        {
            case "IRONCLAD": return "铁甲战士-Ironclad";
            case "SILENT": return "静默猎手-Silent";
            case "DEFECT": return "故障机器人-Defect";
            case "NECROBINDER": return "亡灵契约师-Necrobinder";
            case "REGENT": return "储君-Regent";
            case "FOOL": return "愚者-Fool";
        }
        if (IsWatcher(id) || IsWatcher(hero.GetType().Name)) return watcher;
        try
        {
            if (IsWatcher(hero.Title.GetFormattedText()) || IsWatcher(hero.ShortTitle.GetFormattedText()))
                return watcher;
        }
        catch (Exception e) { GD.PushWarning("[WuppyGuard] character title: " + e.Message); }
        return fallback;
    }

    // Prefixes differ between Workshop ports. Require a distinct character name,
    // so names such as "BirdWatcher" or "旁观者" don't match by substring.
    internal static bool IsWatcher(string label)
    {
        const string name = @"(?:the[\W_]*)?watcher|guan[\W_]*zhe|[观觀]者|ウォッチャー|와쳐";
        const string suffix = @"(?:character|model|mod|reborn|remake|redux|ported|sts2|v?\d+)*";
        return Regex.IsMatch(label, $@"(?<![\p{{L}}\d])(?:{name}){suffix}(?![\p{{L}}\d])",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
    }

    private static ImageTexture Read(string file)
    {
        string outfit = Visuals.Skin is 1 or 3 ? "moon" : "sun";
        string path = $"Event/{outfit}/{file}.png";
        using var stream = typeof(RescueEvent).Assembly.GetManifestResourceStream(path)
            ?? throw new FileNotFoundException(path);
        var bytes = new byte[stream.Length];
        stream.ReadExactly(bytes);
        using var image = new Image();
        if (image.LoadPngFromBuffer(bytes) != Error.Ok) throw new InvalidDataException(path);
        image.GenerateMipmaps();
        return ImageTexture.CreateFromImage(image);
    }

    private static void Enter(NEventLayout __instance, EventModel __0)
    {
        if (!Preferences.EventArt || __0 is not WuppyInTrouble trouble || trouble.IsFinished || trouble.Owner is not { } player) return;
        try
        {
            var node = __instance.GetNodeOrNull<TextureRect>("%Portrait");
            if (node == null) return;
            // The native portrait spans the entire 2560 x 1200 event backdrop.
            // Fit square art inside the left column below the status bar.
            var art = new TextureRect
            {
                Name = "WuppyRescue",
                Texture = Read("01-求援"),
                ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
                StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
                MouseFilter = Control.MouseFilterEnum.Ignore,
                TextureFilter = CanvasItem.TextureFilterEnum.LinearWithMipmaps,
                AnchorLeft = .14f, AnchorRight = .485f,
                AnchorTop = .117f, AnchorBottom = .905f,
                SelfModulate = new Color(1, 1, 1, 0)
            };
            var scene = new RescueEvent(art, player.Character, trouble);
            node.AddChild(art);
            node.SelfModulate = Colors.Black;
            scene.animation = art.CreateTween();
            scene.animation.TweenProperty(art, "self_modulate", Colors.White, .75);
            Scenes.AddOrUpdate(__instance, scene);
            GD.Print("[WuppyGuard] event ", player.Character.Id.Entry, " -> ", scene.rescueArt);
        }
        catch (Exception e) { GD.PushWarning("[WuppyGuard] event art: " + e.Message); }
    }

    // The room receives the resolved option, including the result of a shared vote.
    private static void Chosen(NEventRoom __instance, EventOption __0)
    {
        try
        {
            if (__0.IsProceed || __instance.Layout is not { } layout ||
                !Scenes.TryGetValue(layout, out var scene)) return;
            switch (__0.TextKey)
            {
                case "WUPPY_IN_TROUBLE.pages.INITIAL.options.HELP_IMMEDIATELY":
                    scene.Play(false, false);
                    break;
                case "WUPPY_IN_TROUBLE.pages.INITIAL.options.BE_CAUTIOUS":
                    scene.Play(false, true);
                    break;
                case "WUPPY_IN_TROUBLE.pages.INITIAL.options.IGNORE":
                    // Ignore awaits the potion screen. Don't spend the transition behind it.
                    scene.trouble.StateChanged += scene.AfterReward;
                    scene.portrait.TreeExiting += scene.Unsubscribe;
                    break;
            }
        }
        catch (Exception e) { GD.PushWarning("[WuppyGuard] event choice: " + e.Message); }
    }

    private void Unsubscribe() => trouble.StateChanged -= AfterReward;

    private void AfterReward(EventModel model)
    {
        if (!model.IsFinished) return;
        Unsubscribe();
        try { Play(true, false); }
        catch (Exception e) { GD.PushWarning("[WuppyGuard] event exit: " + e.Message); }
    }

    private void Play(bool leaving, bool cautious)
    {
        var target = Read(leaving ? "03-离开-01-半睁" : rescueArt);
        var final = leaving ? Read("03-离开-02-闭眼") : target;
        var material = new ShaderMaterial { Shader = new Shader { Code = Transition } };
        material.SetShaderParameter("progress", 0f);
        material.SetShaderParameter("target_frame", target);
        material.SetShaderParameter("final_frame", final);
        material.SetShaderParameter("leaving", leaving);
        material.SetShaderParameter("side", rescueArt.EndsWith("-Regent", StringComparison.Ordinal));
        if (animation?.IsValid() == true) animation.Kill();
        portrait.SelfModulate = Colors.White;
        portrait.Material = material;
        animation = portrait.CreateTween();
        if (cautious) animation.TweenInterval(.85);
        animation.TweenProperty(material, "shader_parameter/progress", 1f,
            leaving ? 3.6 : cautious ? 1.55 : .93);
    }

    private const string Transition = """
        shader_type canvas_item;
        uniform sampler2D target_frame : source_color, filter_linear_mipmap;
        uniform sampler2D final_frame : source_color, filter_linear_mipmap;
        uniform float progress = 0.0;
        uniform bool side;
        uniform bool leaving;
        void fragment(){
            if (leaving) {
                float hand = 1.0 - smoothstep(0.23, 0.33, distance(UV, vec2(0.15,0.28)));
                float first = smoothstep(0.10,0.39,progress);
                float last = smoothstep(0.61,0.94,progress);
                vec4 half_closed = texture(target_frame, UV);
                COLOR = mix(COLOR, half_closed, mix(first, step(0.44,first), hand));
                COLOR = mix(COLOR, texture(final_frame,UV), mix(last, step(0.61,last), hand));
                COLOR.rgb *= 1.0 - 0.22 * last;
            } else {
                vec2 origin = vec2(0.0, side ? 0.335 : 0.0);
                float radius = smoothstep(0.0,1.0,progress) * 1.65;
                float blend = smoothstep(0.0,0.19,radius - distance(UV,origin));
                COLOR = mix(COLOR, texture(target_frame,UV), blend);
                float pulse = 1.0 - smoothstep(0.0,0.22,abs(radius - (side ? 0.31 : 0.50)));
                COLOR.rgb += vec3(0.58,0.43,0.22)*pulse*(1.0-smoothstep(0.0,0.32,distance(UV,vec2(0.20,0.34))));
            }
        }
        """;
}
