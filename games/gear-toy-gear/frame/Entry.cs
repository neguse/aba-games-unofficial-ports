using Lub;

// Steam Frame で配るときの入口。
// `-- profile` を付けて起動すると、2 秒ごとに様子を 1 行出す。
class Entry : IGame
{
    Standalone app = new Standalone { };
    bool profile = false;
    float since = 0;
    int frames = 0;
    float leftTrigger = 0;
    float rightTrigger = 0;

    public void Init()
    {
        profile = App.Args().Contains("profile");
        app.Init();
    }

    public void Frame(float dt)
    {
        app.Frame(dt);
        if (profile)
            Report();
    }

    void Report()
    {
        if (Xr.Input(XrHand.Left) is { } left)
            leftTrigger = Math.Max(leftTrigger, left.Trigger);
        if (Xr.Input(XrHand.Right) is { } right)
            rightTrigger = Math.Max(rightTrigger, right.Trigger);
        frames++;
        float seconds = Sys.Seconds() - since;
        if (seconds < 2)
            return;
        var frame = Game.frame;
        Console.WriteLine($"GTG fps={frames / seconds} focused={Xr.Focused()} game={frame.IsInGame()} pause={frame.PauseTicks()} lt_max={leftTrigger} rt_max={rightTrigger} speed={Stage.GameSpeed} audio={Audio.Info().Device}");
        since = Sys.Seconds();
        frames = 0;
        leftTrigger = 0;
        rightTrigger = 0;
    }
}
