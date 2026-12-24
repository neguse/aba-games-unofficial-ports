using Lub;

class PrefManager
{
    public PrefData prefData = new PrefData { };
    public void load()
    {
        prefData.init_0();
    }

    public void loadText(string text)
    {
        List<string> parts = text.SplitBy(",");
        if (parts.Count != 20)
            return;
        List<int> values = McdArrays.Make(20, () => 0);
        for (int i_0 = 0; i_0 < 20; i_0++)
        {
            values[i_0] = GameMath.parseNonnegative(parts[i_0]);
            if (values[i_0] < 0 || i_0 % 2 == 0 && i_0 >= 2 && values[i_0] > values[i_0 - 2])
                return;
        }

        for (int i_1 = 0; i_1 < 10; i_1++)
        {
            prefData.highScore[i_1] = values[i_1 * 2];
            prefData.time[i_1] = values[i_1 * 2 + 1];
        }
    }

    public void save()
    {
        string text = "";
        for (int i = 0; i < 10; i++)
        {
            if (i > 0)
                text = $"{text},";
            text = $"{text}{prefData.highScore[i]},{prefData.time[i]}";
        }

        GameSave.Save("scores", text);
    }
}

class PrefData
{
    public const int RANKING_NUM = 10;
    public List<int> highScore = McdArrays.Make(10, () => 0);
    public List<int> time = McdArrays.Make(10, () => 0);
    public void init_0()
    {
        for (int i = 0; i < 10; i++)
        {
            highScore[i] = (10 - i) * 10000;
            time[i] = (10 - i) * 10000;
        }
    }

    public void recordResult(int score, int t)
    {
        for (int i = 0; i < 10; i++)
        {
            if (score > highScore[i])
            {
                for (int j = 9; j >= i + 1; j--)
                {
                    highScore[j] = highScore[j - 1];
                    time[j] = time[j - 1];
                }

                highScore[i] = score;
                time[i] = t;
                return;
            }
        }
    }
}
