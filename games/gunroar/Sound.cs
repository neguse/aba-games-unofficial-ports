// Copyright 2005 Kenta Cho. Some rights reserved.
using Lub;

static class SoundManager
{
    public static List<string> names = [
        "shot.wav",
        "lance.wav",
        "hit.wav",
        "turret_destroyed.wav",
        "destroyed.wav",
        "small_destroyed.wav",
        "explode.wav",
        "ship_destroyed.wav",
        "ship_shield_lost.wav",
        "score_up.wav"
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
        false,
        false
    ];
    public static GunroarRand rand = Gunroarnew Rand { };
    public static bool bgmDisabled = false;
    public static bool seDisabled = false;
    public static int currentBgm = 0;
    public static int prevBgmIdx = 0;
    public static int nextIdxMv = 0;
    public static void loadSounds()
    {
    }

    public static void setRandSeed(int seed)
    {
        rand.setSeed(seed);
    }

    public static void playNamedBgm(string name)
    {
        currentBgm = AsciiText.IndexOf("0123", AsciiText.At(name, 2));
        if ((!bgmDisabled))
            GameAudio.PlayMusic(currentBgm, true);
    }

    public static void playBgm()
    {
        int index = rand.nextInt(3) + 1;
        nextIdxMv = rand.nextInt(2) * 2 - 1;
        prevBgmIdx = index;
        playNamedBgm($"gr{index}.ogg");
    }

    public static void nextBgm()
    {
        int index = prevBgmIdx + nextIdxMv;
        if (index < 1)
            index = 3;
        else if (index >= 4)
            index = 1;
        prevBgmIdx = index;
        playNamedBgm($"gr{index}.ogg");
    }

    public static void playCurrentBgm()
    {
        playNamedBgm($"gr{currentBgm}.ogg");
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

    public static void playMarkedSe()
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
