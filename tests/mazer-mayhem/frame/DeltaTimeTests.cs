using Lub;

// 刻みの長さが違っても、同じ速さで進むか。
static class DeltaTimeTests
{
    public static void Run()
    {
        List<int> rates = [60, 90, 120, 144, 0];
        foreach (var hz in rates)
        {
            var clock = new SimulationClock { };
            Physics(clock, hz);
            var frame = FrameTests.NewFrame(1);
            PlayerAndBullet(frame, clock, hz);
            Replays(frame, hz);
            PauseToRestart(frame, hz);
            Verify.Section($"MM variable time {hz}: physics, movement, turn, fire, bullet, slowdown, replay, pause, dash, hyper, gameover/restart");
        }
    }

    static CircleParticle Moving()
    {
        var particle = new CircleParticle { };
        particle.SetVelocity(new Vector3(0.5f, -0.25f, 0.1f));
        return particle;
    }

    static void Physics(SimulationClock clock, int hz)
    {
        var physics = Moving();
        var reference = Moving();
        for (int i = 0; i < 120; i++)
        {
            reference.AddMasslessForce(new Vector3(0.2f, 0.1f, 0));
            reference.Update();
        }
        foreach (var dt in Verify.Schedule(hz, 2))
        {
            clock.Begin(dt, 1f / 60);
            while (clock.Next())
            {
                physics.AddMasslessForce(new Vector3(0.2f, 0.1f, 0));
                physics.Update();
            }
        }
        Verify.Near(physics.Pos.X, reference.Pos.X, 0.005f, $"physics x {hz}");
        Verify.Near(physics.Pos.Y, reference.Pos.Y, 0.005f, $"physics y {hz}");
        Verify.Near(physics.Velocity().X, reference.Velocity().X, 0.0001f, $"velocity {hz}");
    }

    static void UpdatePlayer(SimulationClock clock, int hz)
    {
        foreach (var dt in Verify.Schedule(hz, 1))
        {
            clock.Begin(dt, 1f / 60);
            while (clock.Next())
                Game.frame.player.Update();
        }
    }

    static void PlayerAndBullet(MmFrame frame, SimulationClock clock, int hz)
    {
        var player = frame.player;
        player.restartCnt = -1;
        player.Pos = new Vector3(0, 0, 1);
        player.Pos2 = Vector2.Zero;
        Pad.Read(FrameTests.Hand() with { Stick = new Vec2(0.3f, 0) }, null);
        float startX = player.Pos.X;
        UpdatePlayer(clock, hz);
        Verify.Near(player.Pos.X - startX, frame.pad.ThumbStickLeft().X * 0.5f * 60, 0.001f, $"movement {hz}");
        Pad.Read(null, FrameTests.Hand() with { Trigger = 0.8f });
        UpdatePlayer(clock, hz);
        Verify.Near(player.deg, 0.025f * 0.8f * 60, 0.0001f, $"turn {hz}");
        player.fireCnt = 0;
        player.aPressed = true;
        var shots = frame.shots;
        shots.ClearAll();
        Pad.Read(null, FrameTests.Hand() with { Primary = true });
        int fired = 0;
        foreach (var dt in Verify.Schedule(hz, 1))
        {
            clock.Begin(dt, 1f / 60);
            while (clock.Next())
            {
                player.Update();
                fired += shots.Length();
                shots.ClearAll();
            }
        }
        Verify.Near(fired, 62, 0, $"fire cadence {hz}");

        var bullet = new Bullet { IsActivated = true, IsTop = true, Cnt = 30, Pos = new Vector3(0, 0, 1), Vel = new Vector3(0.5f, 0, 0), Speed = 1, Dir = Quaternion.Identity };
        var bullets = frame.bullets;
        bullets.ClearAll();
        _ = bullets.Add(bullet);
        foreach (var dt in Verify.Schedule(hz, 1))
        {
            clock.Begin(dt, 1f / 60);
            while (clock.Next())
                bullets.Update();
        }
        Verify.Near(bullet.Pos.X, 30, 0.001f, $"bullet travel {hz}");
        float ticks = 0;
        foreach (var dt in Verify.Schedule(hz, 2))
        {
            clock.Begin(dt, 2f / 60);
            while (clock.Next())
                ticks += SimulationTime.Step;
        }
        Verify.Near(ticks, 60, 0.001f, $"intentional slowdown {hz}");
    }

    static void Advance(int hz, float seconds, bool draws)
    {
        foreach (var dt in Verify.Schedule(hz, seconds))
        {
            Game.frame.Advance(dt);
            if (draws)
                Game.frame.field.SetEyePosition();
        }
    }

    // 遊んだ通りの replay を、別の刻みで見る。
    static void Replay(int hz, float seconds, bool draws, List<float> saved, string name)
    {
        Game.frame.StartTitle();
        Pad.Read(null, null);
        Advance(hz, seconds, draws);
        Same(saved, 0.00001f, name);
    }

    static void Replays(MmFrame frame, int hz)
    {
        frame.Seed(3);
        frame.StartInGame();
        Pad.Read(FrameTests.Hand() with { Stick = new Vec2(0.2f, 0.2f) }, null);
        Advance(hz, 4, false);
        Replay(120, 4, false, State(), $"replay {hz}");

        frame.Seed(4);
        frame.StartInGame();
        Pad.Read(FrameTests.Hand() with { Stick = new Vec2(0, 0.5f) }, FrameTests.Hand() with { Primary = true, Trigger = 0.6f });
        Advance(hz, 15, true);
        Replay(90, 15, true, State(), $"combat replay {hz}");

        frame.Seed(5);
        frame.StartInGame();
        Pad.Read(FrameTests.Hand() with { Stick = new Vec2(0, 0.2f) }, FrameTests.Hand() with { Primary = true });
        Advance(hz, 1, false);
        Pad.Read(null, FrameTests.Hand() with { Menu = true });
        frame.Advance(1f / 144);
        Pad.Read(null, null);
        Advance(hz, 1.123f, false);
        Pad.Read(null, FrameTests.Hand() with { Menu = true });
        frame.Advance(1f / 144);
        Pad.Read(FrameTests.Hand() with { Stick = new Vec2(0, 0.2f) }, FrameTests.Hand() with { Primary = true });
        Advance(hz, 1, false);
        float seconds = 0;
        foreach (var data in frame.replay.data)
            seconds += data.Seconds;
        Replay(120, seconds, false, State(), $"paused replay {hz}");
    }

    static void PauseToRestart(MmFrame frame, int hz)
    {
        var player = frame.player;
        frame.StartInGame();
        Pad.Read(null, null);
        frame.Advance(1f / 60);
        var beforePause = State();
        Pad.Read(null, FrameTests.Hand() with { Menu = true });
        frame.Advance(1f / 60);
        Verify.Check(frame.PauseCnt() >= 0, $"pause {hz}");
        Pad.Read(FrameTests.Hand() with { Stick = new Vec2(1, 0) }, null);
        Advance(hz, 1, false);
        Same(beforePause, 0, $"paused {hz}");
        Pad.Read(null, FrameTests.Hand() with { Menu = true });
        frame.Advance(1f / 60);
        Verify.Check(frame.PauseCnt() < 0, $"resume {hz}");
        Pad.Read(null, null);
        frame.Advance(1f / 60);
        Pad.Read(FrameTests.Hand() with { Stick = new Vec2(0, 0.5f) }, FrameTests.Hand() with { Primary = true });
        frame.Advance(1f / 144);
        Verify.Check(frame.grenades.Length() > 0 && player.dashCnt > 0, $"A dash/grenade {hz}");
        for (int i = 0; i < 110; i++)
            player.GetBonus(player.Pos);
        Pad.Read(FrameTests.Hand() with { Trigger = 1 }, FrameTests.Hand() with { Trigger = 1 });
        Advance(hz, 0.1f, false);
        Verify.Check(player.IsInHyper, $"both-trigger hyper {hz}");
        player.left = 0;
        player.Destroy();
        Pad.Read(null, null);
        Advance(hz, 11, false);
        Verify.Check(!frame.IsInGame(), $"gameover returns to the title {hz}");
        Pad.Read(null, FrameTests.Hand() with { Primary = true });
        frame.Advance(1f / 60);
        Verify.Check(frame.IsInGame() && !player.IsInGameover(), $"replay/restart {hz}");
    }

    static List<float> State()
    {
        var frame = Game.frame;
        var player = frame.player;
        return [player.Pos.X, player.Pos.Y, player.Pos.Z, player.deg, player.baseRank, player.score, player.left, player.shotCnt,
            frame.shots.Length(), frame.balls.Length(), frame.bullets.Length()];
    }

    static void Same(List<float> expected, float tolerance, string name)
    {
        var actual = State();
        for (int i = 0; i < expected.Count; i++)
            Verify.Near(actual[i], expected[i], tolerance, $"{name} field {i}");
    }
}
