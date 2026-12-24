// Copyright 2003 Kenta Cho. All rights reserved.
using Lub;

class Input
{
    public const int PAD_UP = 1;
    public const int PAD_DOWN = 2;
    public const int PAD_LEFT = 4;
    public const int PAD_RIGHT = 8;
    public const int PAD_BUTTON1 = 16;
    public const int PAD_BUTTON2 = 32;
    public int directions = 0;
    public int buttons = 0;
    public bool pause = false;
    public bool escape = false;
    public int getPadState()
    {
        return directions;
    }

    public int getButtonState()
    {
        return buttons;
    }
}

class A7xPrefManager
{
    public int hiScore = 0;
    public void load(string data)
    {
        int score = GameMath.parseNonnegative(data);
        if (score >= 0)
            hiScore = score;
    }

    public void save()
    {
        GameSave.Save("scores", $"{hiScore}");
    }
}

class Sound
{
    public int index = 0;
    public void loadSound(string name)
    {
        index = name == "bgm2.ogg" ? 1 : name == "bgm3.ogg" ? 2 : 0;
    }

    public void loadChunk(string name, int channel)
    {
        List<string> names = [
            "getgold.wav",
            "boost.wav",
            "miss.wav",
            "invincible.wav",
            "invfast.wav",
            "enemyapp.wav",
            "enemycrash.wav",
            "extend.wav",
            "stagestart.wav",
            "stageend.wav",
            "startinv.wav",
            "accel.wav"
        ];
        for (int i = 0; i < names.Count; i++)
            if (names[i] == name)
                index = i;
    }

    public void playMusic()
    {
        GameAudio.PlayMusic(index, true);
    }

    public void playChunk()
    {
        GameAudio.Play(index);
    }

    public void haltChunk()
    {
        GameAudio.Stop(index);
    }

    public static void stopMusic()
    {
        GameAudio.StopMusic();
    }

    public static void fadeMusic()
    {
        GameAudio.FadeMusic();
    }

    public void free()
    {
    }
}
