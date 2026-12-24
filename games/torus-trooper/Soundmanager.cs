// Copyright 2004 Kenta Cho. Some rights reserved.
using Lub;

static class SoundManager
{
    public static Rand rand = new Rand { };
    public static int prevBgmIdx = -1;
    public static int nextIdxMv = 0;
    public static bool seDisabled = false;
    public static List<string> names = [
        "shot",
        "charge",
        "charge_shot",
        "hit",
        "small_dest",
        "middle_dest",
        "boss_dest",
        "myship_dest",
        "extend",
        "timeup_beep"
    ];
    public static void setRandSeed(int seed)
    {
        rand.setSeed(seed);
    }

    public static void playBgm()
    {
        int i = rand.nextInt(TtData.musicCount);
        nextIdxMv = rand.nextInt(2) * 2 - 1;
        if (i == prevBgmIdx)
            i = (i + 1) % TtData.musicCount;
        prevBgmIdx = i;
        if (FrameHost.Available())
            FrameHost.Send("music.loop", $"{i}");
    }

    public static void nextBgm()
    {
        int i = prevBgmIdx + nextIdxMv;
        if (i < 0)
            i = TtData.musicCount - 1;
        else if (i >= TtData.musicCount)
            i = 0;
        prevBgmIdx = i;
        if (FrameHost.Available())
            FrameHost.Send("music.loop", $"{i}");
    }

    public static void fadeBgm()
    {
        if (FrameHost.Available())
            FrameHost.Send("music.fade", "");
    }

    public static void haltBgm()
    {
        if (FrameHost.Available())
            FrameHost.Send("music.stop", "");
    }

    public static void playSe(string name)
    {
        if (seDisabled)
            return;
        for (int i = 0; i < names.Count; i++)
            if ((names[i] == name) && (FrameHost.Available()))
                FrameHost.Send("sound.play", $"{i}");
    }

    public static void disableSe()
    {
        seDisabled = true;
    }

    public static void enableSe()
    {
        seDisabled = false;
    }
}
