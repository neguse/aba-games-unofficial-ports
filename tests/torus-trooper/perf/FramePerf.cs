using Lub;

// 決まった操作で遊び続け、1 frame ごとにゲームが使った CPU の時間を frames.csv に書く。XR の session で動かす。
// `-- SECONDS GRADE LEVEL` で、測る長さと、難しさと、始める level を変える。
class FramePerf : IGame
{
    float seconds = 60;
    int grade = 2;
    int level = 10;
    float start = -1;
    int frame = 0;
    int playingFrames = 0;
    List<Sample> samples = [];

    public void Init()
    {
        var args = App.Args();
        if (args.Count > 0)
            seconds = args[0].ToFloatOrNull() ?? seconds;
        if (args.Count > 1)
            grade = args[1].ToIntOrNull() ?? grade;
        if (args.Count > 2)
            level = args[2].ToIntOrNull() ?? level;
        Game.Init();
        var manager = Game.manager;
        manager.rand.setSeed(1234);
        manager.prefManager.prefData.selectedGrade = grade;
        manager.prefManager.prefData.selectedLevel = level;
        manager.titleManager.start();
    }

    public void Frame(float dt)
    {
        if (App.Quitting())
            Game.Quit();
        if (Xr.View(XrEye.Left, 0.05f, 500) == null)
            return;
        if (start < 0)
            start = Sys.Seconds();
        float elapsed = Sys.Seconds() - start;
        var manager = Game.manager;
        bool playing = manager.inGame && !manager.ship.isGameOver;
        if (playing)
            playingFrames++;
        int phase = frame % 1440;
        var hand = new XrInput(true, Vec2.Zero, 0, 0, false, false, false, false, null, null);
        var left = hand;
        var right = hand with
        {
            Trigger = playing && playingFrames % 360 >= 30 ? 0.9f : 0,
            Primary = !playing && frame % 90 < 30,
            StickClick = phase == 960 || phase == 1200
        };
        if (playing)
            left = hand with { Stick = new Vec2(phase / 240 % 2 == 0 ? -0.8f : 0.8f, 0.8f), Trigger = phase >= 480 && phase < 720 ? 0.9f : 0 };
        float before = Sys.Seconds();
        Game.DrawInput(dt, left, right, true);
        float cpu = (Sys.Seconds() - before) * 1000;
        samples.Add(new Sample(elapsed, cpu, playing, manager.ship.chargingShot != null, TtRender.FirstPerson));
        if (frame % 1440 == 0)
            Console.WriteLine($"BENCH frame={frame + 1} seconds={elapsed} playing={playing} grade={grade} level={level}");
        frame++;
        if (elapsed >= seconds)
            End();
    }

    void End()
    {
        List<string> lines = ["frame,seconds,cpuMs,game,charge,first"];
        for (int i = 0; i < samples.Count; i++)
        {
            var s = samples[i];
            lines.Add($"{i},{s.Seconds},{s.Cpu},{s.Playing},{s.Charge},{s.First}");
        }
        if (Io.SaveText("frames.csv", $"{lines.Join("\n")}\n") is { } error)
            throw new Exception($"frames.csv: {error}");
        bool passed = playingFrames > frame / 2;
        Console.WriteLine($"BENCH {(passed ? "PASS" : "FAIL")} frames={frame} playing={playingFrames}");
        if (!passed)
            throw new Exception("the game was not played for half of the time");
        App.Quit();
    }
}

record struct Sample(float Seconds, float Cpu, bool Playing, bool Charge, bool First);
