using Lub;

// 刻みの長さが違っても、同じ速さで進むか。
static class DeltaTimeTests
{
    public static void Run()
    {
        float? acceleration = null;
        List<int> rates = [60, 90, 120, 144, 0];
        foreach (var hz in rates)
        {
            var frame = FrameTests.NewFrame(1);
            var a = frame.actors;
            var player = a.player;
            var clock = new SimulationClock { };
            Pad.Read(FrameTests.Hand() with { Stick = new Vec2(0.3f, 0) }, null);
            float startX = player.Pos.X;
            int shotCount = 0;
            foreach (var dt in Verify.Schedule(hz, 1))
            {
                clock.Begin(dt, 1f / 60);
                while (clock.Next())
                {
                    player.Update();
                    shotCount += a.shots.Count();
                    a.shots.Clear();
                }
            }
            Verify.Near(player.Pos.X - startX, frame.pad.ThumbStickLeft().X * 3 * 60, 0.001f, $"movement {hz}");
            Verify.Near(shotCount, 150, 0, $"autofire {hz}");
            player.IncrementAccel();
            Pad.Read(null, FrameTests.Hand() with { Trigger = 1 });
            UpdatePlayer(clock, hz, 2);
            float reached = acceleration ?? Stage.GameSpeed;
            acceleration = reached;
            Verify.Near(Stage.GameSpeed, reached, 0.01f, $"acceleration {hz}");
            Pad.Read(FrameTests.Hand() with { Trigger = 1 }, null);
            UpdatePlayer(clock, hz, 2);
            Verify.Near(Stage.GameSpeed, 1, 0.02f, $"braking {hz}");

            var bullet = new Bullet { Pos = new Vector3(0, 0, -100), Vel = new Vector3(0, 0, 2), Scale = 1, Orientation = Quaternion.Identity };
            Stage.GameSpeed = 1;
            foreach (var dt in Verify.Schedule(hz, 0.5f))
            {
                clock.Begin(dt, 1f / 60);
                while (clock.Next())
                    _ = a.bullets.UpdateT(bullet);
            }
            Verify.Near(bullet.Pos.Z, -40, 0.001f, $"bullet speed {hz}");
            Verify.Near(bullet.Orientation.Z, Math.Sin(1.5f), 0.0001f, $"bullet rotation {hz}");

            player.Pos = Vector3.Zero;
            int lives = a.gameState.left;
            var crossing = new Bullet { Pos = new Vector3(0, 0, -2), Vel = new Vector3(0, 0, 4), Scale = 8, Orientation = Quaternion.Identity };
            bool alive = true;
            clock.Begin(0.075f, 1f / 60);
            while (clock.Next())
                alive = alive && a.bullets.UpdateT(crossing);
            Verify.Near(a.gameState.left, lives - 1, 0, $"collision during stall {hz}");
            var stage = a.stage;
            stage.isBossStage = true;
            stage.stageTicks = 421.1f;
            for (int i = 0; i < 3; i++)
                UpdateStage(clock, 1f / 120);
            Verify.Check(a.middleEnemies.Count() > 0, $"fractional boss threshold {hz}");

            stage.Start(1);
            a.gameState.Initialize();
            clock.Reset();
            foreach (var dt in Verify.Schedule(hz, 2))
                UpdateStage(clock, dt);
            Verify.Near(a.gameState.score, 120, 0, $"time score {hz}");

            frame.Seed(3);
            frame.StartGame();
            Pad.Read(FrameTests.Hand() with { Stick = new Vec2(0.2f, 0.2f) }, null);
            foreach (var dt in Verify.Schedule(hz, 4))
                frame.Advance(dt);
            var saved = State();
            frame.StartTitle();
            Pad.Read(null, null);
            foreach (var dt in Verify.Schedule(120, 4))
                frame.Advance(dt);
            var actual = State();
            for (int i = 0; i < saved.Count; i++)
                Verify.Near(actual[i], saved[i], 0.00001f, $"replay {hz} field {i}");
            Verify.Check(!frame.replay.HasNext(), $"replay duration {hz}");
            Verify.Section($"GTG variable time {hz}: movement, fire, acceleration, brake, bullet, replay");
        }
        var stall = new SimulationClock { };
        float total = 0;
        float largest = 0;
        stall.Begin(0.075f, 1f / 60);
        while (stall.Next())
        {
            total += SimulationTime.Step;
            largest = Math.Max(largest, SimulationTime.Step);
        }
        Verify.Near(total, 4.5f, 0.00001f, "stall catch-up");
        Verify.Near(largest, 1, 0, "bounded collision step");
        stall.Begin(0, 1f / 60);
        Verify.Check(!stall.Next(), "zero dt update");
        Verify.Section("GTG stalled frame and zero dt");
    }

    static void UpdatePlayer(SimulationClock clock, int hz, float seconds)
    {
        foreach (var dt in Verify.Schedule(hz, seconds))
        {
            clock.Begin(dt, 1f / 60);
            while (clock.Next())
                Game.frame.actors.player.Update();
        }
    }

    static void UpdateStage(SimulationClock clock, float dt)
    {
        clock.Begin(dt, 1f / 60);
        while (clock.Next())
            Game.frame.actors.stage.Update();
    }

    static List<float> State()
    {
        var a = Game.frame.actors;
        return [a.player.Pos.X, a.player.Pos.Y, Stage.GameSpeed, Stage.Rank, a.gameState.IsInGameOver() ? 1 : 0, a.enemies.Count()];
    }
}
