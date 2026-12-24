using Lub;
using Lubx;

// mesh.vs.slang と mesh.fs.slang が、原作の重ね方と線の太さで描くか。
class RenderingTests : IRenderingSteps
{
    const string output = "mesh.output.slang";
    static readonly TextureOptions target = new TextureOptions { Target = true };
    static readonly TextureOptions plain = new TextureOptions { };
    static readonly List<byte> whitePixel = [255, 255, 255, 255];
    static readonly List<byte> titlePixel = [128, 64, 192, 128];
    Mesh quad = new Mesh { key = "tt-test-quad" };
    Mesh line = new Mesh { key = "tt-test-line" };

    public void Init()
    {
        List<Vec2> corners = [new Vec2(-1, -1), new Vec2(1, -1), new Vec2(1, 1), new Vec2(-1, 1)];
        foreach (var p in corners)
            quad.Vertex(p.X, p.Y, 0, [0.6f, 0.2f, 0.1f, 0.25f]);
        quad.Quads(0, 4);
        line.Vertex(-0.75f, 0, 0, [1, 1, 1, 1]);
        line.Vertex(0.75f, 0, 0, [1, 1, 1, 1]);
        line.Line(0, 1);
    }

    static ShaderRef? Shader() => Assets.Shader("tt-render-test", "mesh.vs.slang", "mesh.fs.slang");

    public bool Ready() => Shader() != null && Assets.Shader("output-test", output, output) != null;

    public int StepCount() => 6;

    public void Draw(int step, RenderingReadback readback)
    {
        var scene = Gfx.UseTextureEmpty("tt-test-scene", 16, 16, GfxPixelFormat.Rgba8, target);
        if (step < 4)
        {
            DrawMesh(scene, quad, new Color(0.1f, 0.2f, 0.3f), White(), [0.7f, 0.6f, 0.5f, 0.4f], false, Blending(step));
            readback.Read(scene, $"tt-test-read-{step}", $"Original blend {step}", Blended(step));
            readback.Output(scene, output, $"output-{step}");
        }
        if (step == 4)
        {
            DrawMesh(scene, line, new Color(0, 0, 0), White(), [1, 1, 1, 1], false, GlBlend.SrcAlphaOne);
            readback.Read(scene, "tt-test-line-upper", "Upper half-pixel line coverage", [0.5f, 0.5f, 0.5f], 7);
            readback.Read(scene, "tt-test-line-lower", "Lower half-pixel line coverage", [0.5f, 0.5f, 0.5f], 8);
            readback.Read(scene, "tt-test-line-outside", "Outside line coverage", [0, 0, 0], 6);
        }
        if (step == 5)
        {
            var image = Gfx.UseTexture("tt-test-title", 1, 1, GfxPixelFormat.Rgba8, titlePixel, 1, plain);
            DrawMesh(scene, quad, new Color(0, 0, 0), image, [0.5f, 0.75f, 0.25f, 0.5f], true, GlBlend.SrcAlphaOne);
            float alpha = 128f / 255 * 0.5f;
            readback.Read(scene, "tt-test-title-read", "Texture modulation and one alpha multiplication",
                [128f / 255 * 0.5f * alpha, 64f / 255 * 0.75f * alpha, 192f / 255 * 0.25f * alpha]);
        }
    }

    static Blend? Blending(int step)
    {
        if (step == 0)
            return null;
        if (step == 1)
            return GlBlend.SrcAlphaOneMinusSrcAlpha;
        return step == 2 ? GlBlend.SrcAlphaOne : GlBlend.DstColorZero;
    }

    // 半透明と加算は、不透明に clear した画面の alpha を 1 のまま残す (作品選択の画面が画面の texture の alpha で重ねる)。
    static List<float> Blended(int step)
    {
        if (step == 0)
            return [0.6f, 0.2f, 0.1f];
        if (step == 1)
            return [0.225f, 0.2f, 0.25f, 1];
        return step == 2 ? [0.25f, 0.25f, 0.325f, 1] : [0.06f, 0.04f, 0.03f];
    }

    static TextureRef White() => Gfx.UseTexture("tt-test-white", 1, 1, GfxPixelFormat.Rgba8, whitePixel, 1, plain);

    static void DrawMesh(TextureRef scene, Mesh mesh, Color clear, TextureRef image, List<float> tint, bool textured, Blend? blend)
    {
        if (Shader() is not { } shader)
            return;
        // 1 つの描画に渡す数。行列、色、線の太さと絵の有無、絵の大きさ。
        List<float> data = [.. Transform.Identity(), .. tint, 1, 0, 0, textured ? 1 : 0, 1, 1, 0, 0];
        Gfx.BeginPass(new PassOptions { Target = scene, ClearColor = clear });
        Gfx.Draw(shader, mesh.count(), [
            new Binding("verts", Gfx.FrameData(mesh.vertices)),
            new Binding("faces", Gfx.FrameData(mesh.faces)),
            new Binding("draws", Gfx.FrameData(data)),
            new Binding("image", image),
            new Binding("viewport", new Vec4(16, 16, 0, 0)),
            new Binding("batch", new Vec4(0, 0, 0, 0)),
        ], new DrawOptions { Blend = blend, Depth = false, Cull = GfxCull.None });
        Gfx.EndPass();
    }
}
