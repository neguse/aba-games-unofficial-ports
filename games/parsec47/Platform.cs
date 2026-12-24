// Copyright 2003 Kenta Cho. All rights reserved.
using Lub;

class Pad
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
    public int getPadState() { return directions; }
    public int getButtonState() { return buttons; }
}

class P47PrefManager
{
    public const int MODE_NUM = 2;
    public const int DIFFICULTY_NUM = 4;
    public const int REACHED_PARSEC_SLOT_NUM = 10;
    // TODO(tcs): fill this list: every item needs a value
    public List<List<List<int>>> hiScore = [];
    // TODO(tcs): fill this list: every item needs a value
    public List<List<int>> reachedParsec = [];
    public int selectedDifficulty = 1;
    public int selectedParsecSlot = 0;
    public int selectedMode = 0;
    public static P47PrefManager Make()
    {
        var p47PrefManager = new P47PrefManager { };
        for (int index0 = 0; index0 < 2; index0++)
        {
            // TODO(tcs): fill this list: every item needs a value
            p47PrefManager.hiScore[index0] = []; p47PrefManager.reachedParsec[index0] = Lists.Repeat(0, 4);
            for (int index1 = 0; index1 < 4; index1++)
            {
                p47PrefManager.reachedParsec[index0][index1] = 0; p47PrefManager.hiScore[index0][index1] = Lists.Repeat(0, 10);
                for (int index2 = 0; index2 < 10; index2++) p47PrefManager.hiScore[index0][index1][index2] = 0;
            }
        }
        return p47PrefManager;
    }
    public void load(string data)
    {
        List<string> values = data.SplitBy(",");
        if (values.Count != 91) return;
        var numbers = Lists.Repeat(0, 91);
        for (int index3 = 0; index3 < 91; index3++)
        {
            numbers[index3] = GameMath.parseNonnegative(values[index3]);
            if (numbers[index3] < 0) return;
        }
        if (numbers[88] >= 4 || numbers[89] >= 10 || numbers[90] >= 2) return;
        int n = 0;
        for (int index4 = 0; index4 < 2; index4++) for (int index5 = 0; index5 < 4; index5++)
        {
            reachedParsec[index4][index5] = numbers[n]; n++;
            for (int index6 = 0; index6 < 10; index6++) { hiScore[index4][index5][index6] = numbers[n]; n++; }
        }
        selectedDifficulty = numbers[88]; selectedParsecSlot = numbers[89]; selectedMode = numbers[90];
    }
    public void save()
    {
        string data = "";
        for (int index7 = 0; index7 < 2; index7++) for (int index8 = 0; index8 < 4; index8++)
        {
            data = $"{data}{reachedParsec[index7][index8]},";
            for (int index9 = 0; index9 < 10; index9++) data = $"{data}{hiScore[index7][index8][index9]},";
        }
        data = $"{data}{selectedDifficulty},{selectedParsecSlot},{selectedMode}";
        GameSave.Save("scores", data);
    }
}

static class SoundManager
{
    public const int SHOT = 0;
    public const int ROLL_CHARGE = 1;
    public const int ROLL_RELEASE = 2;
    public const int SHIP_DESTROYED = 3;
    public const int GET_BONUS = 4;
    public const int EXTEND = 5;
    public const int ENEMY_DESTROYED = 6;
    public const int LARGE_ENEMY_DESTROYED = 7;
    public const int BOSS_DESTROYED = 8;
    public const int LOCK = 9;
    public const int LASER = 10;
    public const int BGM_NUM = 4;
    // TODO(tcs): give manager a value
    static P47GameManager manager;
    public static void init(P47GameManager game) { manager = game; }
    public static void close() { Sound.stopMusic(); }
    public static void playBgm(int n) { if (manager.state == P47GameManager.IN_GAME) GameAudio.PlayMusic(n, true); }
    public static void playSe(int n) { if (manager.state == P47GameManager.IN_GAME) GameAudio.Play(n); }
    public static void stopSe(int n) { GameAudio.Stop(n); }
}
static class Sound
{
    public static void stopMusic() { GameAudio.StopMusic(); }
    public static void fadeMusic() { GameAudio.FadeMusic(); }
}
