using Godot;

namespace WuppyGuard;

internal sealed class PoseBlend {
    static readonly Vector2 CanvasOrigin=new(-260,-340), CanvasSize=new(615,460);
    static Shader? shader;
    readonly ShaderMaterial material=new();
    readonly ColorRect body;

    const string Code="""
        shader_type canvas_item;
        uniform sampler2D ready_pose : source_color, filter_linear_mipmap, repeat_disable;
        uniform sampler2D brace_pose : source_color, filter_linear_mipmap, repeat_disable;
        uniform sampler2D stumble_pose : source_color, filter_linear_mipmap, repeat_disable;
        uniform sampler2D kneel_pose : source_color, filter_linear_mipmap, repeat_disable;
        uniform sampler2D down_pose : source_color, filter_linear_mipmap, repeat_disable;
        uniform vec4 ready_box;
        uniform vec4 brace_box;
        uniform vec4 middle_box;
        uniform vec4 down_box;
        uniform vec4 weights;
        uniform vec2 canvas_origin;
        uniform vec2 canvas_size;
        uniform vec2 eye;
        uniform vec3 scene_light;
        uniform float squint;
        uniform bool rising;

        vec4 layer(sampler2D sprite, vec4 rect, vec2 point, float weight, bool animated) {
            if (weight <= 0.001) return vec4(0.0);
            vec2 uv = (point - rect.xy) / rect.zw;
            if (any(lessThan(uv, vec2(0.0))) || any(greaterThan(uv, vec2(1.0)))) return vec4(0.0);
            if (animated) {
                vec2 delta = (uv - eye) / vec2(0.078, 0.070);
                float amount = (1.0 - smoothstep(0.42, 1.25, length(delta))) * squint;
                uv.y += delta.y * 0.044 * amount;
            }
            vec4 rgba = texture(sprite, uv);
            return vec4(rgba.rgb * rgba.a, rgba.a) * weight;
        }

        void fragment() {
            vec2 point = canvas_origin + UV * canvas_size;
            vec4 merged = layer(ready_pose, ready_box, point, weights.x, true)
                        + layer(brace_pose, brace_box, point, weights.y, false)
                        + layer(down_pose, down_box, point, weights.w, false);
            if (rising) merged += layer(kneel_pose, middle_box, point, weights.z, false);
            else merged += layer(stumble_pose, middle_box, point, weights.z, false);
            // Form one premultiplied mixture before drawing over the room. Overlapping art stays opaque.
            COLOR = vec4(scene_light * merged.rgb / max(merged.a, 0.001), merged.a);
        }
        """;

    public PoseBlend(Node2D root,PaintedArt art,PaintedArt.Pose neutral,Color light){
        material.Shader=shader??=new Shader{Code=Code};
        material.SetShaderParameter("ready_pose",neutral.Texture);
        material.SetShaderParameter("brace_pose",art.Brace.Texture);
        material.SetShaderParameter("down_pose",art.Down.Texture);
        material.SetShaderParameter("stumble_pose",art.Stumble.Texture);
        material.SetShaderParameter("kneel_pose",art.Kneel.Texture);
        material.SetShaderParameter("eye",neutral.EyeUv);
        material.SetShaderParameter("scene_light",new Vector3(light.R,light.G,light.B));
        material.SetShaderParameter("canvas_origin",CanvasOrigin);
        material.SetShaderParameter("canvas_size",CanvasSize);
        body=new ColorRect{Name="PaintedBody",Position=CanvasOrigin,Size=CanvasSize,
            MouseFilter=Control.MouseFilterEnum.Ignore,Material=material};
        root.AddChild(body);
    }

    public void Draw(Vector2 head,Vector4 weights,float squint,bool rising,
        PaintedArt.Pose neutral,PaintedArt.Pose brace,PaintedArt.Pose middle,PaintedArt.Pose down){
        material.SetShaderParameter("ready_box",AtHead(neutral,head));
        material.SetShaderParameter("brace_box",AtHead(brace,head));
        material.SetShaderParameter("middle_box",AtHead(middle,head));
        material.SetShaderParameter("down_box",AtHead(down,head));
        material.SetShaderParameter("squint",squint);
        material.SetShaderParameter("rising",rising);
        material.SetShaderParameter("weights",weights);
    }

    static Vector4 AtHead(PaintedArt.Pose pose,Vector2 head){
        Vector2 pos=pose.Position+head-pose.Head;
        var size=pose.Texture.GetSize()*pose.Scale;
        return new(pos.X,pos.Y,size.X,size.Y);
    }
}
