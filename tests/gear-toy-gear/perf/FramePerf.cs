using Lub;

// 決まった操作で遊び続け、1 frame ごとにゲームが使った CPU の時間を frames.csv に書く。XR の session で動かす。
// `-- SECONDS RANK` で、測る長さと、遊び始めたときの難しさを変える。
class FramePerf : IGame
{
    float seconds = 60;
    float rank = 8;
    float start = -1;
    int frame = 0;
    int playingFrames = 0;
    bool wasPlaying = false;
    List<Sample> samples = [];

    public void Init()
    {
        var args = App.Args();
        if (args.Count > 0)
            seconds = args[0].ToFloatOrNull() ?? seconds;
        if (args.Count > 1)
            rank = args[1].ToFloatOrNull() ?? rank;
        Game.Init();
        Game.frame.Seed(1234);
    }

    public void Frame(float dt)
    {
        if (Xr.View(XrEye.Left, 0.05f, 100) == null)
            return;
        if (start < 0)
            start = Sys.Seconds();
        float elapsed = Sys.Seconds() - start;
        var actors = Game.frame.actors;
        bool playing = Game.frame.IsInGame() && !actors.gameState.IsInGameOver();
        if (playing && !wasPlaying && rank > 0)
        {
            Stage.Rank = rank;
            actors.stage.targetRank = rank;
        }
        wasPlaying = playing;
        if (playing)
            playingFrames++;
        float phase = elapsed % 12;
        var stick = new Vec2(Math.Sin(phase * Math.PI / 3) * 0.8f, Math.Cos(phase * Math.PI / 3) * 0.8f);
        var hand = new XrInput(true, Vec2.Zero, 0, 0, false, false, false, false, null, null);
        var left = hand with { Stick = stick, Trigger = phase >= 6 ? 0.9f : 0 };
        var right = hand with { Trigger = phase < 6 ? 0.9f : 0, Primary = frame % 144 < 30 };
        float before = Sys.Seconds();
        Game.DrawInput(dt, left, right, true);
        float cpu = (Sys.Seconds() - before) * 1000;
        int bullets = actors.bullets.Count();
        int particles = actors.particles.Count();
        samples.Add(new Sample(elapsed, cpu, playing, Stage.Rank, Stage.GameSpeed, bullets, particles));
        if (frame % 1440 == 0)
            Console.WriteLine($"BENCH frame={frame + 1} seconds={elapsed} playing={playing} rank={Stage.Rank} bullets={bullets} particles={particles}");
        frame++;
        if (elapsed >= seconds)
            End();
    }

    void End()
    {
        List<string> lines = ["frame,seconds,cpuMs,game,rank,speed,bullets,particles"];
        for (int i = 0; i < samples.Count; i++)
        {
            var s = samples[i];
            lines.Add($"{i},{s.Seconds},{s.Cpu},{s.Playing},{s.Rank},{s.Speed},{s.Bullets},{s.Particles}");
        }
        if (Io.SaveText("frames.csv", $"{lines.Join("\n")}\n") is { } error)
            throw new Exception($"frames.csv: {error}");
        bool passed = playingFrames > frame / 2;
        Console.WriteLine($"BENCH {(passed ? "PASS" : "FAIL")} frames={frame} playing={playingFrames}");
        if (!passed)
            throw new Exception("the game was not played for half of the time");
        App.Quit();
    }

    public void Quit()
    {
        Game.Quit();
    }
}

record struct Sample(float Seconds, float Cpu, bool Playing, float Rank, float Speed, int Bullets, int Particles);
