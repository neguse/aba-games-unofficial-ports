// Copyright 2006 Kenta Cho. Some rights reserved.
using Lub;

class Preference
{
    public const int RANKING_NUM = 10;
    public const int MODE_NUM = 3;
    // TODO(tcs): fill this list: every item needs a value
    public List<List<int>> highScore = [];
    public int lastMode = 2;
    public static Preference Make()
    {
        var preference = new Preference { };
        for (int j = 0; j < 3; j++)
        {
            preference.highScore[j] = Lists.Repeat(0, 10);
            for (int i = 0; i < 10; i++)
                preference.highScore[j][i] = (10 - i) * 10000;
        }
        return preference;
    }

    public void load_1(string data)
    {
        List<string> fields = data.SplitBy(",");
        if (fields.Count != 31)
            return;
        List<int> values = Lists.Repeat(0, 31);
        for (int i = 0; i < 31; i++)
        {
            values[i] = GameMath.parseNonnegative(fields[i]);
            if (values[i] < 0)
                return;
        }

        if (values[30] > 2)
            return;
        for (int j = 0; j < 3; j++)
            for (int i = 0; i < 10; i++)
                highScore[j][i] = values[j * 10 + i];
        lastMode = values[30];
    }

    public void save()
    {
        string data = "";
        for (int j = 0; j < 3; j++)
            for (int i = 0; i < 10; i++)
                data = $"{data}{highScore[j][i]},";
        GameSave.Save("scores", $"{data}{lastMode}");
    }

    public void setMode(int mode)
    {
        lastMode = mode;
    }

    public void recordResult(int score, int mode)
    {
        lastMode = mode;
        for (int i = 0; i < 10; i++)
        {
            if (score > highScore[mode][i])
            {
                for (int j = 9; j > i; j--)
                    highScore[mode][j] = highScore[mode][j - 1];
                highScore[mode][i] = score;
                return;
            }
        }
    }
}
