using Lub;

// Steam Frame と WebXR の手の入力、可変の刻み、描画の試験。
// dotnet run --project tests/mazer-mayhem/frame/FrameTests.csproj -c Release -- --backend vulkan --readback-fixed-latency
class FrameTests : IGame
{
    RenderingTests rendering = new RenderingTests { };
    RenderingReadback readback = new RenderingReadback { };
    bool finished = false;

    // 握っていて、何も押していない手
    public static XrInput Hand() => new XrInput(true, Vec2.Zero, 0, 0, false, false, false, false,
        null, null);

    static MmFrame Title()
    {
        var frame = new MmFrame { };
        Game.frame = frame;
        frame.LoadContent();
        return frame;
    }

    public static MmFrame NewFrame(int seed)
    {
        var frame = Title();
        frame.Seed(seed);
        frame.StartInGame();
        return frame;
    }

    public void Init()
    {
        rendering.Init();
        Buttons();
        Verify.Section("MM Frame input");
        _ = Title();
        Particles();
        DeltaTimeTests.Run();
    }

    static void Buttons()
    {
        var pad = new Pad { };
        Pad.Read(Hand() with { Stick = new Vec2(0.1f, 0) }, null);
        Verify.Near(pad.ThumbStickLeft().Length(), 0, 0, "deadzone");
        Pad.Read(Hand() with { Stick = new Vec2(1, 1), Trigger = 0.4f }, Hand() with { Primary = true, Secondary = true, Trigger = 0.7f });
        Verify.Near(pad.ThumbStickLeft().Length(), 1, 0.00001f, "stick limit");
        Verify.Near(pad.LeftTrigger(), 0.4f, 0, "left trigger");
        Verify.Near(pad.RightTrigger(), 0.7f, 0, "right trigger");
        Verify.Check(pad.ButtonA() && !pad.ButtonBack(), "fire/back mapping");
        Pad.Read(null, Hand() with { Secondary = true, Menu = true }, true);
        Verify.Check(pad.ButtonBack() && pad.ButtonStart() && !pad.ButtonA(), "pause mapping");
        Pad.Read(Hand() with { Primary = true }, null);
        Verify.Check(pad.ButtonStart() && !pad.ButtonA() && !pad.ButtonBack(), "X pause mapping");
        Pad.Read(null, null);
        Verify.Near(pad.ThumbStickLeft().Length(), 0, 0, "disconnected stick");
    }

    static void Particles()
    {
        var particles = Game.frame.particles;
        var particle = new Particle
        {
            Pos = new Vector3(2, 3, 4),
            Vel = new Vector3(1, 0, 0),
            Dir = Quaternion.Identity,
            Cnt = 32,
            Size = 0.5f,
            R = 100,
            G = 150,
            B = 200
        };
        _ = particles.pool.Add(particle.Copy());
        particles.Update();
        particles.ClearAll();
        for (int i = 0; i < 256; i++)
            _ = particles.pool.Add(particle.Copy());
        // 割り当てた量は .NET でだけ測れるので、この試験は .NET の書き方を使う。
        long bytes = System.GC.GetAllocatedBytesForCurrentThread();
        particles.Update();
        bytes = System.GC.GetAllocatedBytesForCurrentThread() - bytes;
        Verify.Check(bytes <= 400 * 1024, $"particle update allocated {bytes} bytes");
        var vertices = particles.shape.list.Verts;
        Verify.Near(vertices[0].Position.X, 3.45f, 0.00001f, "particle first vertex x");
        Verify.Near(vertices[0].Position.Z, 3.95f, 0.00001f, "particle first vertex z");
        Verify.Near(vertices[1].Position.X, 2.95f, 0.00001f, "particle rotated vertex x");
        Verify.Near(vertices[1].Position.Z, 3.45f, 0.00001f, "particle rotated vertex z");
        Verify.Near(vertices[2].Position.X, -6.55f, 0.00001f, "particle trail x");
        Verify.Near(vertices[2].Position.Z, 4.45f, 0.00001f, "particle trail z");
        Verify.Check(vertices[0].Color.R == 100 && vertices[0].Color.A == 80 && vertices[2].Color.A == 0, "particle vertex colors");
        Verify.Section($"particle geometry and allocation: {bytes} bytes for 256 particles");
    }

    public void Frame(float dt)
    {
        // shader を読み終えるまで待つ。App.Quit の後も、frame はもう 1 つ来る
        if (finished || !rendering.Ready())
            return;
        if (readback.Frame(rendering))
        {
            finished = true;
            Verify.Section("MM GPU original alpha, depth, HUD order and XR output transfer");
            Verify.End();
        }
    }
}
