using Lub;

// 刻みの長さが違っても、同じ速さで進むか。
static class DeltaTimeTests
{
    static readonly List<int> rates = [60, 90, 120, 144, 0];

    static float Distance(Vector3 a, Vector3 b)
        => Math.Sqrt((a.x - b.x) * (a.x - b.x) + (a.y - b.y) * (a.y - b.y) + (a.z - b.z) * (a.z - b.z));

    // 全速で飛ぶ間に、1 種類の粒子が frame ごとに見せる尾と、course に映るその尾の長さを、短い順に並べたもの。
    static List<float> FlightTrails(int type, List<float> frames)
    {
        var g = FrameTests.NewManager();
        g.startInGame();
        g.pad.buttons = 0;
        g.pad.directions = PadDir.UP;
        Particle.setRandSeed(123);
        var p = new Particle { meshKey = "trail-test" };
        var clock = new SimulationClock { };
        List<float> trails = [];
        float elapsed = 0;
        foreach (var dt in frames)
        {
            clock.Begin(dt, 0.016f);
            while (clock.Next())
            {
                g.ship.move();
                if (!p.exists)
                    p.set(new Vector { x = 0, y = 12 }, type == ParticlePType.STAR ? -12 : 2, 0, 0, 0, 1, 1, 1, 100, type);
                p.move();
            }
            elapsed += dt;
            if (elapsed < 6 || !p.exists)
                continue;
            trails.Add(Distance(p.sp, p.psp));
            if (p.inCourse)
                trails.Add(Distance(p.rsp, p.rpsp));
        }
        g.close();
        return trails.OrderBy(x => x);
    }

    static List<float> Snapshot(GameManager g)
    {
        int bullets = 0;
        foreach (var a in g.bullets.pool.actor)
        {
            if (a.exists)
                bullets++;
        }
        return [g.ship.pos().x, g.ship.pos().y, g.ship.speed(), g.stageManager.level(), g.inGameState.score, bullets, g.ship.fireShotCnt];
    }

    public static void Run()
    {
        List<float> reference = [];
        float? steering = null;
        foreach (var hz in rates)
        {
            var g = FrameTests.NewManager();
            g.rand.setSeed(12345);
            g.startInGame();
            var ship = g.ship;
            var clock = new SimulationClock { };
            g.pad.buttons = PadButton.A;
            g.pad.directions = PadDir.UP;
            ship.btnPressed = false;
            foreach (var dt in Verify.Schedule(hz, 2))
            {
                clock.Begin(dt, 0.016f);
                while (clock.Next())
                {
                    ship.move();
                    g.shots.move();
                    g.particles.move();
                }
            }
            if (reference.Count == 0)
                reference = [ship.pos().y, ship.speed(), ship.relPos().y];
            Verify.Near(ship.pos().y, reference[0], 0.5f, $"distance {hz}");
            Verify.Near(ship.speed(), reference[1], 0.01f, $"acceleration {hz}");
            Verify.Near(ship.relPos().y, reference[2], 0.11f, $"forward movement {hz}");
            Verify.Near(ship.fireShotCnt, 63, 0, $"fire rate {hz}");
            g.shots.clear();
            Charge(g, clock, hz);
            var tween = new PatternTween { };
            tween.Set(0, 20, 1, 3);
            Verify.Near(tween.Value(0.5f), 1.05f, 0.00001f, "fractional barrage tween");

            g.rand.setSeed(12345);
            g.startInGame();
            g.pad.directions = PadDir.LEFT;
            g.pad.buttons = 0;
            foreach (var dt in Verify.Schedule(hz, 0.5f))
            {
                clock.Begin(dt, 0.016f);
                while (clock.Next())
                    ship.move();
            }
            float steered = steering ?? ship.pos().x;
            steering = steered;
            Verify.Near(ship.pos().x, steered, 0.015f, $"steering {hz}");
            ship.cnt = 1;
            var center = ship.relPos();
            Verify.Check(ship.checkBulletHit(new Vector { x = center.x, y = center.y - 1 }, new Vector { x = center.x, y = center.y + 1 }), "swept bullet collision");
            TimedReplay(g, hz);
            Verify.Section($"TT variable time {hz}: distance, acceleration, fire, charge, replay");
            g.close();
        }
        Records();
        Trails();
        Verify.Section("original particle trail lengths at 60/90/120/144 Hz");
    }

    static void Charge(GameManager g, SimulationClock clock, int hz)
    {
        if (g.shots.getInstance() is not { } shot)
        {
            Verify.Check(false, "a free shot");
            return;
        }
        shot.set(true);
        foreach (var dt in Verify.Schedule(hz, 1.44f))
        {
            clock.Begin(dt, 0.016f);
            while (clock.Next())
                shot.move();
        }
        shot.release();
        Verify.Near(shot.chargeCnt, 90, 0.001f, $"charge {hz}");
        Verify.Near(shot.range, 47, 0.001f, $"charge range {hz}");
        Verify.Near(shot.trgSize, 13.6f, 0.001f, $"charge power {hz}");
    }

    static void TimedReplay(GameManager g, int hz)
    {
        g.rand.setSeed(12345);
        g.startInGame();
        g.pad.buttons = PadButton.A;
        g.pad.directions = PadDir.UP;
        foreach (var dt in Verify.Schedule(hz, 4))
            g.Advance(dt);
        var expected = Snapshot(g);
        g.saveLastReplay();
        var replay = new ReplayData { };
        Verify.Check(replay.decode(Game.savedReplay), "timed replay decode");
        g.inGameState._replayData = replay;
        g.pad.buttons = 0;
        g.pad.directions = 0;
        g.startTitle();
        foreach (var dt in Verify.Schedule(120, 4))
            g.Advance(dt);
        var actual = Snapshot(g);
        for (int i = 0; i < expected.Count; i++)
            Verify.Near(actual[i], expected[i], 0.00001f, $"replay {hz} field {i}");
        Verify.Check(!replay.padRecord.hasNext(), $"replay duration {hz}");
    }

    static void Records()
    {
        var invalid = new ReplayData { };
        List<string> steps = ["0", "-1", "NaN", "Infinity", "1.1", "1E-", "1..2"];
        foreach (var step in steps)
            Verify.Check(!invalid.decode($"2|1|1|0|1/16/{step};"), $"invalid replay step {step}");
        var longRecord = new PadRecord { };
        for (int i = 0; i < 200000; i++)
        {
            SimulationTime.Step = i % 2 == 0 ? 0.4340278f : 0.4341f;
            longRecord.add(PadButton.A);
        }
        SimulationTime.Step = 1;
        var loaded = new PadRecord { };
        Verify.Check(loaded.decode(longRecord.encode()) && loaded.steps.Count == 200000, "long variable-time replay");
    }

    // 自機が次の slice に入るたびに tunnel を並べ直すので、そのとき粒子はどれも slice 1 つ分動く。
    // それでも、どの速さの画面でも、原作の 16 ms の刻みと同じ長さの尾を描く。
    static void Trails()
    {
        List<int> types = [ParticlePType.STAR, ParticlePType.JET, ParticlePType.SPARK];
        foreach (var type in types)
        {
            var original = FlightTrails(type, Lists.Repeat(0.016f, 625));
            float typical = original[original.Count / 2];
            float longest = original[original.Count - 1];
            foreach (var hz in rates)
            {
                var trails = FlightTrails(type, Verify.Schedule(hz, 10));
                Verify.Near(trails[trails.Count / 2], typical, typical * 0.05f, $"typical particle trail {type}/{hz}");
                Verify.Check(trails[trails.Count - 1] <= longest * 1.05f, $"longest particle trail {type}/{hz}: {trails[trails.Count - 1]} > {longest}");
            }
        }
    }
}
