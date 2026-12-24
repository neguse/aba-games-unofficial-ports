using Lub;
using Lubx;

// game.vs.slang と game.fs.slang が、原作の重ね方で描くか。
class RenderingTests : IRenderingSteps
{
    const float background = 210 / 255f;
    static readonly TextureOptions target = new TextureOptions { Target = true };
    // 1 つの描画に渡す数。4 つの行列は単位行列で、87 番が 1 なら XR の眼に描く。
    List<float> data = Lists.Repeat(0f, 88);

    public void Init()
    {
        for (int matrix = 0; matrix < 4; matrix++)
            for (int i = 0; i < 4; i++)
                data[matrix * 16 + i * 5] = 1;
        data[87] = 1;
    }

    static ShaderRef? Shader() => Assets.Shader("mm-render-test", "game.vs.slang", "game.fs.slang");

    public bool Ready() => Shader() != null;

    public int StepCount() => 2;

    public void Draw(int step, RenderingReadback readback)
    {
        var scene = Gfx.UseTextureEmpty("mm-scene-test", 16, 16, GfxPixelFormat.Rgba8, target);
        var depth = Gfx.UseTextureEmpty("mm-depth-test", 16, 16, GfxPixelFormat.Depth24Stencil8, target);
        if (step == 0)
        {
            Gfx.BeginPass(new PassOptions { Target = scene, DepthTarget = depth, ClearDepth = 1, ClearColor = new Color(background, background, background) });
            Triangle(0.2f, new Vector4(0.6f, 0.2f, 0.1f, 0.25f), true);
            Triangle(0.8f, new Vector4(0, 1, 0, 1), true);
            Gfx.EndPass();
            readback.Read(scene, "mm-depth-read", "MM original alpha over gray and rear occlusion",
                [0.6f * 0.25f + background * 0.75f, 0.2f * 0.25f + background * 0.75f, 0.1f * 0.25f + background * 0.75f]);
            readback.Output(scene);
            return;
        }
        Gfx.BeginPass(new PassOptions { Target = scene, DepthTarget = depth, ClearDepth = 1 });
        Triangle(0.8f, new Vector4(0, 1, 0, 1), true);
        Triangle(0.9f, new Vector4(1, 0, 0, 0.5f), false);
        Gfx.EndPass();
        readback.Read(scene, "mm-hud-read", "MM depth reset and HUD draw order", [0.5f, 0.5f, 0]);
    }

    // 画面を覆う三角形 1 つ
    void Triangle(float z, Vector4 color, bool depth)
    {
        if (Shader() is not { } shader)
            return;
        List<Vector2> corners = [new Vector2(-1, -1), new Vector2(3, -1), new Vector2(-1, 3)];
        List<float> vertices = [];
        foreach (var p in corners)
        {
            List<float> vertex = [
                p.X / 0.06f, p.Y / 0.06f, z / 0.06f, 1,
                0, 0, 1, 1,
                color.X, color.Y, color.Z, color.W,
                0, 0, 0, 0,
            ];
            foreach (var value in vertex)
                vertices.Add(value);
        }
        Gfx.Draw(shader, 3, [
            new Binding("vertices", Gfx.FrameData(vertices)),
            new Binding("parameters", Gfx.FrameData(data)),
            new Binding("eye", Gfx.FrameData([Mat4.Identity])),
        ], new DrawOptions { Cull = GfxCull.None, Blend = MmRender.AlphaBlend, Depth = depth, DepthWrite = depth });
    }
}
