using Lub;
using Lubx;

// game.vs.slang と game.fs.slang が、原作の重ね方で描くか。
class RenderingTests : IRenderingSteps
{
    static readonly TextureOptions target = new TextureOptions { Target = true };
    // 1 つの描画に渡す数。先頭の 2 つの行列は単位行列で、33 番が描き方、132 番からが 1 つの instance。
    List<float> data = Lists.Repeat(0f, 144);

    public void Init()
    {
        for (int i = 0; i < 4; i++)
        {
            data[i * 5] = 1;
            data[16 + i * 5] = 1;
        }
        data[33] = 5;
        data[135] = 1;
        data[139] = 1;
    }

    public int StepCount() => 7;

    public void Draw(int step, RenderingReadback readback)
    {
        var scene = Gfx.UseTextureEmpty("gtg-scene-test", 16, 16, GfxPixelFormat.Rgba8, target);
        var depth = Gfx.UseTextureEmpty("gtg-depth-test", 16, 16, GfxPixelFormat.Depth24Stencil8, target);
        var withDepth = new PassOptions { Target = scene, DepthTarget = depth, ClearColor = new Color(0, 0, 0, 0) };
        switch (step)
        {
            case 0:
                Batches();
                break;
            case 1:
                Gfx.BeginPass(withDepth);
                Triangle(0.1f, new Vector4(1, 1, 1, 0), true);
                Triangle(0.2f, new Vector4(0.6f, 0.2f, 0.1f, 0.25f), true);
                Triangle(0.8f, new Vector4(0, 1, 0, 1), true);
                Gfx.EndPass();
                readback.Read(scene, "gtg-depth-read", "GTG rear occlusion, transparent fragment discard and XNA alpha", [0.15f, 0.05f, 0.025f, 0.0625f]);
                readback.Output(scene);
                break;
            case 2:
                Gfx.BeginPass(new PassOptions { Target = scene, ClearColor = new Color(0, 0, 0, 0) });
                Triangle(0, new Vector4(0.6f, 0.2f, 0.1f, 0.25f), false);
                Triangle(0, new Vector4(0.2f, 0.8f, 0.4f, 0.5f), false);
                Gfx.EndPass();
                readback.Read(scene, "gtg-overlap-read", "GTG overlapping RGB and XNA alpha", [0.175f, 0.425f, 0.2125f, 0.28125f]);
                break;
            case 3:
                Gfx.BeginPass(withDepth);
                Triangle(0.8f, new Vector4(0, 1, 0, 1), true);
                Triangle(0.9f, new Vector4(1, 0, 0, 0.5f), false);
                Gfx.EndPass();
                readback.Read(scene, "gtg-hud-read", "GTG depth reset and HUD draw order", [0.5f, 0.5f, 0]);
                break;
            case 4:
                data[33] = 6;
                Gfx.BeginPass(new PassOptions { Target = scene, ClearColor = new Color(0.1f, 0.2f, 0.3f, 1) });
                Triangle(0, Vector4.Zero, false);
                Gfx.EndPass();
                float alpha = 40 / 255f;
                readback.Read(scene, "gtg-composite-read", "GTG edge composition uses the layer alpha",
                    [32 / 255f * alpha + 0.1f * (1 - alpha), 48 / 255f * alpha + 0.2f * (1 - alpha), 64 / 255f * alpha + 0.3f * (1 - alpha)]);
                break;
            case 5:
                data[33] = 7;
                Gfx.BeginPass(new PassOptions { Target = scene });
                Quad(Layer(), null);
                Gfx.EndPass();
                readback.Read(scene, "gtg-bloom-read", "GTG original 13 bloom samples divided by 5",
                    [32 / 255f * 2.6f, 48 / 255f * 2.6f, 64 / 255f * 2.6f, 40 / 255f * 2.6f]);
                break;
            default:
                data[33] = 6;
                Gfx.BeginPass(new PassOptions { Target = scene, ClearColor = new Color(0, 0, 0, 0) });
                List<byte> pixel = [64, 128, 192, 255];
                Quad(Gfx.UseTexture("gtg-sampler-source", 1, 1, GfxPixelFormat.Rgba8, pixel, 1, new TextureOptions { }), null);
                Gfx.EndPass();
                readback.Read(scene, "gtg-sampler-read", "GTG native texture sampler", [64 / 255f, 128 / 255f, 192 / 255f, 1]);
                break;
        }
    }

    static TextureRef Layer()
    {
        List<byte> pixel = [32, 48, 64, 40];
        return Gfx.UseTexture("gtg-test-source", 1, 1, GfxPixelFormat.Rgba8, pixel, 1, new TextureOptions { });
    }

    void Triangle(float z, Vector4 color, bool depth)
    {
        data[134] = z;
        data[140] = color.X;
        data[141] = color.Y;
        data[142] = color.Z;
        data[143] = color.W;
        Cover(Layer(), GtgRender.AlphaBlend, depth);
    }

    void Quad(TextureRef surface, Blend? blend)
    {
        Cover(surface, blend, false);
    }

    // 画面を覆う三角形 1 つ
    void Cover(TextureRef surface, Blend? blend, bool depth)
    {
        if (Assets.Shader("gtg-render-test", "game.vs.slang", "game.fs.slang") is not { } shader)
        {
            Verify.Check(false, "GTG shaders must compile");
            return;
        }
        List<float> vertices = [
            -1, -1, 0, 1, 1, 1, 1, 1,
            3, -1, 0, 1, 1, 1, 1, 1,
            -1, 3, 0, 1, 1, 1, 1, 1,
        ];
        Gfx.Draw(shader, 3, [
            new Binding("vertices", Gfx.UseBuffer("gtg-test-vertices", vertices, 1)),
            new Binding("parameters", Gfx.FrameData(data)),
            new Binding("eye", Gfx.FrameData([Mat4.Identity])),
            new Binding("surface", surface),
        ], new DrawOptions { Cull = GfxCull.None, Blend = blend, Depth = depth, DepthWrite = depth });
    }

    // 続けて描く同じ形は 1 つの描画にまとまり、視点が変われば分かれる。
    static void Batches()
    {
        var frame = new GtgFrame { Technique = "LetterTech", DepthEnabled = false };
        Game.frame = frame;
        var shape = CubeShape.Create(1, 1, 1);
        _ = GtgRender.Begin();
        Shape.BeginAddInstance();
        Shape.AddInstance(new Vector3(1, 2, 3), 1, Quaternion.Identity, new Vector4(1, 0, 0, 1));
        shape.Draw();
        Shape.BeginAddInstance();
        Shape.AddInstance(new Vector3(4, 5, 6), 1, Quaternion.Identity, new Vector4(0, 1, 0, 1));
        shape.Draw();
        Verify.Check(GtgRender.used == 1, "adjacent instances share a draw");
        var command = GtgRender.commands[0];
        Verify.Check(command.Data[132] == 1 && command.Data[144] == 4 && command.Data[140] == 1 && command.Data[153] == 1, "instance data");
        Verify.Check(command.Instances == 2, "instance count");
        frame.ViewMatrix.M[12] = 1;
        shape.Draw();
        Verify.Check(GtgRender.used == 2, "another view needs another draw");
        Verify.Section("adjacent instance batching preserves data and view changes");
    }
}
