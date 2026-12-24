using Lub;
using Lubx;

// Steam Frame と WebXR の手の入力、視点、可変の刻み、描画の試験。
// dotnet run --project tests/torus-trooper/frame/FrameTests.csproj -c Release -- --backend vulkan --readback-fixed-latency
class FrameTests : IGame
{
    RenderingTests rendering = new RenderingTests { };
    RenderingReadback readback = new RenderingReadback { };
    bool started = false;
    bool finished = false;

    // 握っていて、何も押していない手
    static XrInput Hand() => new XrInput(true, Vec2.Zero, 0, 0, false, false, false, false, null, null);

    public static GameManager NewManager()
    {
        var g = new GameManager { };
        Game.manager = g;
        g.init_0();
        g.start();
        return g;
    }

    public void Init()
    {
        rendering.Init();
    }

    public void Frame(float dt)
    {
        // shader を読み終えるまで待つ。App.Quit の後も、frame はもう 1 つ来る
        if (finished || !rendering.Ready())
            return;
        if (!started)
        {
            started = true;
            Checks();
        }
        if (readback.Frame(rendering))
        {
            finished = true;
            Verify.Section("GPU original RGB replacement/alpha/additive/multiply, XR output transfer, antialiased line coverage and texture color/alpha modulation");
            Verify.End();
        }
    }

    static void Checks()
    {
        TtRender.Begin();
        TtVerification.Main();
        Verify.Near(TtVerification.failures, 0, 0, "tests/torus-trooper/GameVerification.cs");
        DeltaTimeTests.Run();
        var game = NewManager();
        Batches();
        FrameControls.Read(game, Hand() with { Trigger = 1 }, Hand() with { Trigger = 1 });
        Verify.Check(game.pad.buttons == 0, "Triggers must not start a game or replay");
        FrameControls.Read(game, null, Hand() with { Primary = true });
        Verify.Check(game.pad.buttons == PadButton.A, "A starts game");
        game.startInGame();
        var world = Matrix(TtRender.WorldView(game.ship));
        var point = world.MulPoint(Vec3.Zero);
        // NaN と無限大は、自分を引くと 0 にならない
        Verify.Check(point.X - point.X == 0 && point.Y - point.Y == 0 && point.Z - point.Z == 0, "Camera coordinates must survive the tunnel's shared return vector");
        Verify.Check(Math.Abs(world.Determinant()) > 0, "World camera must be invertible");
        Verify.Section("finite world camera transform");
        Anchors();
        ViewSwitch(game);
        Views(game);
        Triggers(game);
    }

    // 行ベクトルに右から掛ける行列 (TtRender の並び) を、列ベクトルに左から掛ける行列にする。
    static Mat4 Matrix(List<float> m) => new Mat4(
        m[0], m[4], m[8], m[12],
        m[1], m[5], m[9], m[13],
        m[2], m[6], m[10], m[14],
        m[3], m[7], m[11], m[15]);

    static void Batches()
    {
        var mesh = new Mesh { key = "frame-binding-test" };
        mesh.Vertex(0, 0, 0, null);
        mesh.Vertex(1, 0, 0, null);
        mesh.Line(0, 1);
        TtRender.Begin();
        TtRender.Draw(mesh, Transform.Translate(Transform.Identity(), 1, 0, 0), [1, 0, 0, 1], 1, GlBlend.SrcAlphaOne, GfxCull.None);
        TtRender.Draw(mesh, Transform.Translate(Transform.Identity(), 2, 0, 0), [0, 1, 0, 1], 1, GlBlend.SrcAlphaOne, GfxCull.None);
        var first = TtRender.commands[0];
        var second = TtRender.commands[1];
        Verify.Check(first.Tint[0] == 1 && first.Tint[1] == 0 && second.Tint[0] == 0 && second.Tint[1] == 1, "Batched draws must retain independent colors");
        Verify.Check(first.Model[12] == 1, "Deferred model must survive a later binding call");
        mesh.Clear();
        Verify.Check(mesh.vertexCount() == 0 && mesh.count() == 0, "Dynamic mesh reuse clears geometry");
        Verify.Check(TtRender.batchCount == 1, "Compatible adjacent draws share one batch");
        Verify.Section("reusable mesh and batched draw isolation");
    }

    static XrView Pose(Quat orientation)
    {
        var eye = Gfx.UseTextureEmpty("pose-test", 16, 16, GfxPixelFormat.Rgba8, new TextureOptions { Target = true });
        return new XrView(eye, 16, 16, new Vec3(1, 2, 3), orientation, Mat4.Identity);
    }

    static void Anchors()
    {
        var ahead = new Vec3(0, 0, -1);
        var rear = Pose(new Quat(0, 1, 0, 0));
        var front = Pose(new Quat(0, 0, 0, 1));
        TtRender.Recenter();
        TtRender.UpdateAnchor(rear, rear, false);
        TtRender.UpdateAnchor(front, front, true);
        var anchor = TtRender.anchor.ToLocal();
        Verify.Check(anchor.MulDir(ahead).Z < -0.99f, "An unfocused startup pose must not lock the game behind the player");
        TtRender.UpdateAnchor(rear, rear, true);
        Verify.Check(anchor == TtRender.anchor.ToLocal(), "Head turns must retain the established game direction");
        TtRender.Recenter();
        TtRender.UpdateAnchor(rear, rear, true);
        anchor = TtRender.anchor.ToLocal();
        Verify.Check(anchor.MulDir(ahead).Z > 0.99f, "Game start recenter adopts the player's current heading");
        Verify.Check(anchor.M03 == 1 && anchor.M13 == 2 && anchor.M23 == 3, "Recenter adopts the current head position");
        Verify.Section("focused startup and game-start recenter");
    }

    static void ViewSwitch(GameManager game)
    {
        Verify.Check(!TtRender.FirstPerson, "Third person is the default");
        FrameControls.Read(game, null, Hand() with { StickClick = true });
        Verify.Check(TtRender.FirstPerson && game.pad.buttons == 0 && !game.pad.pause && !game.pad.escape, "Right stick click changes only the view");
        FrameControls.Read(game, null, Hand() with { StickClick = true });
        Verify.Check(TtRender.FirstPerson, "Holding the stick button must not repeat");
        FrameControls.Read(game, Hand() with { StickClick = true }, null);
        Verify.Check(TtRender.FirstPerson, "Left stick click must not change the view");
        FrameControls.Read(game, null, Hand() with { StickClick = true });
        Verify.Check(!TtRender.FirstPerson, "Second press returns to third person");
    }

    static Vec3 TrackPoint(GameManager game, float angle, float y)
    {
        var p = game.tunnel.getPos_1_Vector(new Vector { x = angle, y = y });
        return new Vec3(p.x, p.y, p.z);
    }

    static void Views(GameManager game)
    {
        var ship = game.ship;
        for (int mode = 0; mode < 2; mode++)
        {
            TtRender.FirstPerson = mode == 1;
            var distances = Lists.Repeat(0f, 8);
            for (int step = 0; step < 24; step++)
            {
                float angle = step % 8 * Math.PI / 4;
                ship._relPos.y = step / 8 * 5;
                ship._relPos.x = angle;
                ship._eyePos.x = angle;
                var world = Matrix(TtRender.WorldView(ship));
                var projected = world.MulPoint(TrackPoint(game, angle, ship._relPos.y + 3));
                var right = world.MulPoint(TrackPoint(game, angle - 0.01f, ship._relPos.y + 3));
                Verify.Check(projected.Z < 0 && right.X / -right.Z > projected.X / -projected.Z, "Right must remain screen-right around the entire tunnel in both views");
                var camera = world.Inverse().MulPoint(Vec3.Zero);
                var position = TrackPoint(game, angle, ship._relPos.y);
                var at = world.MulPoint(position);
                float distance = (camera - position).Length();
                if (mode == 1)
                {
                    Verify.Check(distance < 3, "First person stays near the ship");
                    continue;
                }
                Verify.Check(at.Z < 0 && at.Y < 0 && Math.Abs(at.Y / at.Z) < 0.7f, "Third-person ship stays visible below center");
                Verify.Check(distance > 10, "Chase camera remains behind the ship");
                if (step >= 8)
                    Verify.Check(distance > distances[step % 8] * 1.15f, "Acceleration must visibly increase third-person camera distance");
                distances[step % 8] = distance;
            }
        }
        TtRender.FirstPerson = false;
        ship._eyePos.x = 0;
        ship._relPos.x = 0;
        ship._relPos.y = 0;
        Verify.Section("camera switching, acceleration distance and full-circle steering visibility");
    }

    static void Triggers(GameManager game)
    {
        FrameControls.Read(game, Hand() with { Stick = new Vec2(-0.5f, 0.5f), Trigger = 0.8f }, Hand() with { Trigger = 0.8f, Secondary = true });
        Verify.Check(game.pad.directions == (PadDir.LEFT | PadDir.UP), "Steering and acceleration");
        Verify.Check(game.pad.buttons == PadButton.ANY && !game.pad.escape, "Charge and fire with no accidental exit");
        FrameControls.Read(game, Hand() with { Trigger = 0.3f }, Hand() with { Trigger = 0.3f });
        Verify.Check(game.pad.buttons == PadButton.ANY, "Trigger hysteresis");
        FrameControls.Read(game, Hand() with { Trigger = 0.1f }, Hand() with { Trigger = 0.8f });
        Verify.Check(game.pad.buttons == PadButton.A, "Release charge while retaining normal fire");
        game.inGameState.pauseCnt = 1;
        FrameControls.Read(game, null, Hand() with { Secondary = true });
        Verify.Check(game.pad.escape, "B leaves paused game");
        Verify.Section("Frame trigger semantics and menu mapping");
    }
}
