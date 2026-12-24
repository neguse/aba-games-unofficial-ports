using Lub;

static class SoundManager
{
    static readonly List<string> names = [
        "shot.wav",
        "hit.wav",
        "bullethit.wav",
        "destroyed.wav",
        "addtail.wav",
        "breaktail.wav",
        "enhancedshot.wav",
        "shipdestroyed.wav",
        "extend.wav"
    ];
    static List<bool> marked = McdArrays.Make(9, () => false);
    static Rand rand = new Rand { };
    static int current = 0;
    static int step = 0;
    static bool bgmDisabled = false;
    static bool seDisabled = false;
    public static void setRandSeed(int seed)
    {
        rand.setSeed(seed);
    }

    public static void loadSounds()
    {
    }

    public static void playBgm()
    {
        current = rand.nextInt(4);
        step = rand.nextInt(2) * 2 - 1;
        playCurrentBgm();
    }

    public static void nextBgm()
    {
        current = (current + step + 4) % 4;
        playCurrentBgm();
    }

    public static void playCurrentBgm()
    {
        if (!(bgmDisabled))
            GameAudio.PlayMusic(current, true);
    }

    public static void fadeBgm()
    {
        GameAudio.FadeMusic();
    }

    public static void haltBgm()
    {
        GameAudio.StopMusic();
    }

    public static void playSe(string name)
    {
        if (seDisabled)
            return;
        for (int i = 0; i < names.Count; i++)
            if (names[i] == name)
                marked[i] = true;
    }

    public static void playMarkedSes()
    {
        for (int i = 0; i < marked.Count; i++)
            if (marked[i])
            {
                GameAudio.Play(i);
                marked[i] = false;
            }
    }

    public static void clearMarkedSes()
    {
        for (int i = 0; i < marked.Count; i++)
            marked[i] = false;
    }

    public static void disableSe()
    {
        seDisabled = true;
    }

    public static void enableSe()
    {
        seDisabled = false;
    }

    public static void disableBgm()
    {
        bgmDisabled = true;
    }

    public static void enableBgm()
    {
        bgmDisabled = false;
    }
}
