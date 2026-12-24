using Lub;

// Steam Frame と WebXR の手の入力、可変の刻み、描画の試験。
// dotnet run --project tests/gear-toy-gear/frame/FrameTests.csproj -c Release -- --backend vulkan --readback-fixed-latency
class FrameTests : IGame
{
    RenderingTests rendering = new RenderingTests { };
    RenderingReadback readback = new RenderingReadback { };
    bool finished = false;

    // 握っていて、何も押していない手
    public static XrInput Hand() => new XrInput(true, Vec2.Zero, 0, 0, false, false, false, false,
        null, null);

    static List<float> Snapshot(int tick)
    {
        var a = Game.frame.actors;
        return [tick, a.player.Pos.X, a.player.Pos.Y, Stage.GameSpeed, Stage.Rank, a.gameState.score, a.gameState.left,
            a.stage.stageCount, a.enemies.Count(), a.middleEnemies.Count(), a.bullets.Count()];
    }

    public static GtgFrame NewFrame(int seed)
    {
        var frame = new GtgFrame { };
        Game.frame = frame;
        frame.LoadContent();
        frame.Seed(seed);
        frame.StartGame();
        return frame;
    }

    public void Init()
    {
        rendering.Init();
        Buttons();
        SameAsKeyboard();
        AnalogReplay();
        Verify.Section("Frame input, 300 original-game updates, 600 analog replay updates");
        DeltaTimeTests.Run();
    }

    static void Buttons()
    {
        var pad = new Pad { };
        Pad.Read(Hand() with { Stick = new Vec2(0.1f, 0) }, null);
        Verify.Near(pad.ThumbStickLeft().Length(), 0, 0.00001f, "stick dead zone");
        Pad.Read(Hand() with { Stick = new Vec2(1, 1), Trigger = 0.4f }, Hand() with { Trigger = 0.7f });
        Verify.Near(pad.ThumbStickLeft().Length(), 1, 0.00001f, "full stick");
        Verify.Near(pad.LeftTrigger(), 0.4f, 0.00001f, "left trigger");
        Verify.Near(pad.RightTrigger(), 0.7f, 0.00001f, "right trigger");
        Pad.Read(null, null);
        Verify.Near(pad.ThumbStickLeft().Length(), 0, 0.00001f, "stick without hands");
        Verify.Near(pad.LeftTrigger(), 0, 0.00001f, "trigger without hands");
        Pad.Read(Hand() with { Trigger = 1 }, Hand() with { Trigger = 1, Menu = true });
        Verify.Check(pad.CheckGameStartPressed() == -1, "triggers and menu do not start the game");
        Pad.Read(null, Hand() with { Primary = true, Secondary = true, Stick = new Vec2(1, 0) });
        Verify.Check(pad.CheckGameStartPressed() == 4, "A starts the game");
        Verify.Near(pad.ThumbStickRight().Length(), 0, 0.00001f, "the right stick does nothing");
        Verify.Check(!pad.ButtonA() && !pad.ButtonB() && !pad.ButtonBack(), "menu buttons do not affect gameplay");
        Pad.Read(null, Hand() with { Secondary = true }, true);
        Verify.Check(pad.ButtonBack(), "B leaves the paused game");
    }

    // tests/gear-toy-gear/GameVerification.cs は、同じ操作を key で行った流れを原作の値と比べる。手の入力でも、その流れと同じになる。
    static void SameAsKeyboard()
    {
        List<List<float>> expected = [];
        var frame = NewFrame(1);
        Pad.ReadDesktop();
        for (int tick = 1; tick <= 300; tick++)
        {
            Pad.input = (tick % 240 < 120 ? 1 : 8) | 512;
            frame.Update();
            expected.Add(Snapshot(tick));
        }
        frame = NewFrame(1);
        for (int tick = 1; tick <= 300; tick++)
        {
            Pad.Read(Hand() with { Stick = tick % 240 < 120 ? new Vec2(0, 1) : new Vec2(1, 0) }, Hand() with { Trigger = 1 });
            frame.Update();
            var actual = Snapshot(tick);
            for (int i = 0; i < actual.Count; i++)
                Verify.Near(actual[i], expected[tick - 1][i], i >= 1 && i <= 4 ? 0.00002f : 0, $"tick {tick} field {i}");
        }
    }

    static void AnalogReplay()
    {
        var frame = NewFrame(1);
        List<List<float>> recording = [];
        for (int tick = 1; tick <= 600; tick++)
        {
            Pad.Read(Hand() with { Stick = new Vec2(0.5f, 0.3f), Trigger = tick > 400 ? 0.8f : 0 }, Hand() with { Trigger = tick <= 400 ? 0.65f : 0 });
            frame.Update();
            recording.Add(Snapshot(tick));
        }
        frame.StartTitle();
        Pad.Read(null, null);
        for (int tick = 1; tick <= 600; tick++)
        {
            frame.Update();
            var actual = Snapshot(tick);
            for (int i = 0; i < actual.Count; i++)
                Verify.Near(actual[i], recording[tick - 1][i], 0.00001f, $"replay {tick} field {i}");
        }
    }

    public void Frame(float dt)
    {
        // shader を読み終えるまで待つ。App.Quit の後も、frame はもう 1 つ来る
        if (finished || !GtgRender.Begin())
            return;
        if (readback.Frame(rendering))
        {
            finished = true;
            Verify.Section("GTG GPU XNA alpha, depth, HUD order, bloom gain, texture sampler and XR output transfer");
            Verify.End();
        }
    }
}
