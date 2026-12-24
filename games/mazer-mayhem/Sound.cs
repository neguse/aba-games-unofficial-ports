using Lub;

class Sound
{
    public static List<string> names = [
        "Bonus",
        "BurstBig",
        "BurstSmall",
        "Dash",
        "Extend",
        "Grenade",
        "Hit",
        "HyperStart",
        "PlayerDestroyed",
        "Shot",
        "ShotHyper"
    ];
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
        int index = name == "Mm1" ? 0 : name == "Mm2" ? 1 : 2;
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
            if (names[i] == name && FrameHost.Available())
                FrameHost.Send("sound.play", $"{i}");
    }
}
