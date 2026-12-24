using Lub;

class Sound
{
    public Cue GetCue(string name)
    {
        return Cue.Make(name);
    }

    public static List<string> names = [
        "EnemyDestroyed",
        "Extend",
        "HomingLaser",
        "Laser",
        "MiddleEnemyDestroyed",
        "PlayerDestroyed",
        "PlayerLaser",
        "Shot"
    ];
    public Vector3 ListenerPos = new Vector3 { };
    public void PlaySe3D(string name, Vector3 pos, Vector3 vel = null)
    {
        var cue = Cue.Make(name);
        cue.Apply3D(new AudioListener { Position = ListenerPos.Copy() }, new AudioEmitter { Position = pos.Copy(), Velocity = vel == null ? new Vector3 { } : vel.Copy() });
        cue.Play();
    }

    float fadeoutCnt = -1;
    public void Initialize()
    {
    }

    public void Update()
    {
        if (fadeoutCnt > 0)
        {
            fadeoutCnt = Math.Max(0, fadeoutCnt - SimulationTime.Step);
            if (FrameHost.Available())
                FrameHost.Send("music.volume", $"{fadeoutCnt / 120f}");
            if (fadeoutCnt == 0)
                StopBgm();
        }
    }

    public void PlayBgm(string name)
    {
        StopBgm();
        fadeoutCnt = -1;
        int index = name == "Gtg1" ? 0 : name == "Gtg2" ? 1 : 2;
        if (FrameHost.Available())
            FrameHost.Send("music.loop", $"{index}");
    }

    public void StopBgm()
    {
        if (FrameHost.Available())
            FrameHost.Send("music.stop", "");
    }

    public void FadeoutBgm()
    {
        fadeoutCnt = 120;
    }

    public void PlaySe(string name)
    {
        for (int i = 0; i < names.Count; i++)
            if (names[(i)] == name && FrameHost.Available())
                FrameHost.Send("sound.play", $"{i}");
    }
}

class AudioListener
{
    public Vector3 Position = new Vector3 { };
}

class AudioEmitter
{
    public Vector3 Position = new Vector3 { };
    public Vector3 Velocity = new Vector3 { };
}

enum AudioStopOptions
{
    Immediate
}

class Cue
{
    static int nextId = 0;
    public required int Id;
    public required int Index;
    bool playing = false;
    Vector3 position = new Vector3 { };
    public static Cue Make(string name)
    {
        nextId++;
        var index = -1;
        for (int i = 0; i < Sound.names.Count; i++)
            if (Sound.names[i] == name)
                .Index = i;
        return new Cue { Id = nextId, Index = index };
    }

    public void Apply3D(AudioListener listener, AudioEmitter emitter)
    {
        position = emitter.Position - listener.Position;
        if (playing && FrameHost.Available())
            FrameHost.Send("spatial.update", $"{Id},{PositionText()}");
    }

    string PositionText()
    {
        return $"{position.X},{position.Y},{position.Z}";
    }

    public void Play()
    {
        if (Index < 0)
            return;
        playing = true;
        if (FrameHost.Available())
            FrameHost.Send("spatial.play", $"{Id},{Index},{(Index == 2 || Index == 3 ? "1" : "0")},{PositionText()}");
    }

    public void Stop(AudioStopOptions options)
    {
        playing = false;
        if (FrameHost.Available())
            FrameHost.Send("spatial.stop", $"{Id}");
    }
}
