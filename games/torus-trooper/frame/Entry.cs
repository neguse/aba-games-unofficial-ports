using Lub;

// Steam Frame で配るときの、.NET の入口。
// `-- profile` を付けて起動すると、5 秒ごとに様子を 1 行出す。
class Entry : IGame
{
    Standalone app = new Standalone { };
    bool profile = false;
    float since = 0;
    int frames = 0;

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
        frames++;
        float seconds = Sys.Seconds() - since;
        if (seconds < 5)
            return;
        var manager = Game.manager;
        Console.WriteLine($"TT fps={frames / seconds} focused={Xr.Focused()} game={manager.inGame} speed={manager.ship._speed} charge={manager.ship.chargingShot != null} audio={Audio.Info().Device}");
        since = Sys.Seconds();
        frames = 0;
    }
}
