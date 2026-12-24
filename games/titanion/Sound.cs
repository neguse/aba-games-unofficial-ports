// Copyright 2005 Kenta Cho. Some rights reserved.
using Lub;

static class Sound
{
    public static List<string> names = [
        "shot.wav",
        "explosion1.wav",
        "explosion2.wav",
        "explosion3.wav",
        "tractor.wav",
        "flying_down.wav",
        "player_explosion.wav",
        "flick.wav",
        "extend.wav"
    ];
    public static List<bool> marked = [
        false,
        false,
        false,
        false,
        false,
        false,
        false,
        false,
        false
    ];
    public static void clearMarkedSes()
    {
        for (int i = 0; i < marked.Count; i++)
            marked[i] = false;
    }

    public static TitanionRand rand = Titanionnew Rand { };
    public static bool bgmDisabled = false;
    public static bool seDisabled = false;
    public static int currentBgm = 0;
    public static int prevBgmIdx = 0;
    public static int nextIdxMv = 0;
    public static void load_0()
    {
    }

    public static void setRandSeed(int seed)
    {
        rand.setSeed(seed);
    }

    public static void playNamedBgm(string name)
    {
        currentBgm = AsciiText.IndexOf("123", AsciiText.At(name, 3));
        if (!bgmDisabled)
            GameAudio.PlayMusic(currentBgm, true);
    }

    public static void playBgm()
    {
        int index = rand.nextInt(3);
        nextIdxMv = rand.nextInt(2) * 2 - 1;
        prevBgmIdx = index;
        playNamedBgm($"ttn{index + 1}.ogg");
    }

    public static void nextBgm()
    {
        int index = prevBgmIdx + nextIdxMv;
        if (index < 0)
            index = 2;
        else if (index >= 3)
            index = 0;
        prevBgmIdx = index;
        playNamedBgm($"ttn{index + 1}.ogg");
    }

    public static void playCurrentBgm()
    {
        playNamedBgm($"ttn{currentBgm + 1}.ogg");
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
        for (int i = 0; i < names.Count; i++)
            if (marked[i])
            {
                GameAudio.Play(i);
                marked[i] = false;
            }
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
