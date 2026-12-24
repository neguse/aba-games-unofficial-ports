// Copyright 2005 Kenta Cho. Some rights reserved.
using Lub;

class PrefManager
{
    public PrefData prefData = new PrefData { };
    public void load(string data)
    {
        List<string> v = data.SplitBy(",");
        if (v.Count != 5)
            return;
        List<int> n = Lists.Repeat(0, 5);
        for (int i = 0; i < 5; i++)
        {
            n[i] = GameMath.parseNonnegative(v[i]);
            if (n[i] < 0)
                return;
        }

        if (n[4] > 3)
            return;
        for (int i = 0; i < 4; i++)
            prefData.scores[i] = n[i];
        prefData.gameMode = n[4];
    }

    public void save()
    {
        string s = "";
        for (int i = 0; i < 4; i++)
            s = $"{s}{prefData.scores[i]},";
        GameSave.Save("scores", $"{s}{prefData.gameMode}");
    }
}

class PrefData
{
    public List<int> scores = [0, 0, 0, 0];
    public int gameMode = 0;
    public void recordGameMode(int mode)
    {
        gameMode = mode;
    }

    public void recordResult(int score, int mode)
    {
        if (score > scores[mode])
            scores[mode] = score;
        gameMode = mode;
    }

    public int highScore(int mode)
    {
        return scores[mode];
    }
}
