using Lub;

class Record
{
    public const int RankingNum = 10;
    List<int> storedScores = GtgArrays.Make(10, () => 0);
    int storedLastScore = 0;
    int storedLastRank = -1;
    public void Load()
    {
        for (int i = 0; i < 10; i++)
            storedScores[(i)] = (10 - i) * 10000;
    }

    public void Update()
    {
    }

    public void Save()
    {
        GtgPreference.Save(this);
    }

    public void RecordScore(int s)
    {
        storedLastScore = s;
        storedLastRank = -1;
        for (int i = 0; i < 10; i++)
            if (s > storedScores[(i)])
            {
                for (int j = 8; j >= i; j--)
                    storedScores[(j + 1)] = storedScores[(j)];
                storedLastRank = i;
                storedScores[(i)] = s;
                break;
            }

        Save();
    }

    public List<int> Scores()
    {
        return storedScores;
    }

    public int LastScore()
    {
        return storedLastScore;
    }

    public int LastRank()
    {
        return storedLastRank;
    }
}

static class GtgPreference
{
    public static void Load(Record entry, string text)
    {
        List<string> parts = text.SplitBy(",");
        if (parts.Count != 10)
            return;
        List<int> values = GtgArrays.Make(10, () => 0);
        for (int i = 0; i < 10; i++)
        {
            values[(i)] = GameMath.parseNonnegative(parts[(i)]);
            if (values[(i)] < 0 || i > 0 && values[(i)] > values[(i - 1)])
                return;
        }

        for (int i = 0; i < 10; i++)
            entry.Scores()[(i)] = values[(i)];
    }

    public static void Save(Record entry)
    {
        string text = "";
        for (int i = 0; i < 10; i++)
        {
            if (i > 0)
                text = $"{text},";
            text = $"{text}{entry.Scores()[(i)]}";
        }

        if (FrameHost.Available())
            FrameHost.Send("scores.save", text);
    }
}
