// Copyright 2004 Kenta Cho. All rights reserved.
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

class RankingItem
{
    public required int score;
    public required int stage;
}
class PrefManager
{
    public const int RANKING_NUM = 10;
    // TODO(tcs): fill this list: every item needs a value
    public List<RankingItem> ranking = [];
    public static PrefManager Make()
    {
        var prefManager = new PrefManager { };
        for (int i = 0; i < 10; i++) prefManager.ranking[i] = new RankingItem { score = (10 - i) * 10000, stage = 0 };
        return prefManager;
    }
    public void load(string data)
    {
        List<string> values = data.SplitBy(",");
        if (values.Count != 20) return;
        // TODO(tcs): fill this list: every item needs a value
        var items = [];
        for (int i = 0; i < 10; i++)
        {
            int score = GameMath.parseNonnegative(values[i * 2]);
            int stage = GameMath.parseNonnegative(values[i * 2 + 1]);
            if (score < 0 || stage < 0 || stage > 5) return;
            items[i] = new RankingItem { score = score, stage = stage };
        }
        ranking = items;
    }
    public void save()
    {
        string data = "";
        for (int i = 0; i < 10; i++) data = $"{data}{(i == 0 ? "" : ",")}{ranking[i].score},{ranking[i].stage}";
        GameSave.Save("scores", data);
    }
    public void setHiScore(int score, int stage)
    {
        int i = 0;
        while (i < 10)
        {
            if (ranking[i].score < score) break;
            i++;
        }
        if (i >= 10) return;
        for (int j = 9; j > i; j--) ranking[j] = ranking[j - 1];
        ranking[i] = new RankingItem { score = score, stage = stage };
        save();
    }
}

static class SoundManager
{
    public const int STAGE_BGM_NUM = 3;
    // TODO(tcs): give manager a value
    static GameManager manager;
    public static void init(GameManager game) { manager = game; }
    public static void close() { Music.haltMusic(); }
    public static void playBgm(int index) { PlayMusic(index, true); }
    public static void playBgmOnce(int index) { PlayMusic(index, false); }
    static void PlayMusic(int index, bool loop)
    {
        if (manager.state == GameState.IN_GAME || manager.state == GameState.START_GAME || manager.state == GameState.END_GAME)
            GameAudio.PlayMusic(index, loop);
    }
    public static void playSe(int index)
    {
        if (manager.state == GameState.IN_GAME || manager.state == GameState.START_GAME)
            GameAudio.Play(index);
    }
    public static void haltSe(int index) { GameAudio.Stop(index); }
}
static class Music
{
    public static void haltMusic() { GameAudio.StopMusic(); }
    public static void fadeMusic() { GameAudio.FadeMusic(); }
}
    static class Bgm { public const int STG1 = 0;
    public const int STG2 = 1;
    public const int STG3 = 2;
    public const int BOSS = 3;
    public const int LAST_BOSS = 4;
    public const int ENDING = 5; }
    static class Se
    {
        public const int SHIP_SHOT = 0;
        public const int STUCK = 1;
        public const int STUCK_BONUS = 2;
        public const int STUCK_DESTROYED = 3;
        public const int SHIP_DESTROYED = 4;
        public const int ENEMY_DAMAGED = 5;
        public const int SMALL_ENEMY_DESTROYED = 6;
        public const int ENEMY_DESTROYED = 7;
        public const int BOSS_DESTROYED = 8;
        public const int EXTEND = 9;
        public const int WARNING = 10;
        public const int PROPELLER = 11;
        public const int STUCK_BONUS_PUSHIN = 12;
    }
