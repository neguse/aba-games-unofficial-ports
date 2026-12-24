class Replay
{
    public int RandomSeed = 0;
    public List<ReplayData> data = [];
    int cursor = 0;
    public float NextStep() => cursor < data.Count ? data[cursor].Step : 1;
    public void StartRecord()
    {
        data.Clear();
        cursor = 0;
    }

    public void Add(ReplayData value)
    {
        data.Add(value);
    }

    public void StartReplay()
    {
        cursor = 0;
    }

    public bool HasNext()
    {
        return cursor < data.Count;
    }

    public ReplayData Get()
    {
        var value = data[cursor];
        cursor++;
        return value;
    }

    public bool IsAvailable()
    {
        return data.Count > 0;
    }
}

// 1 step の長さと入力
record struct ReplayData(float Step, Vector2 Stick, float LeftTrigger, float RightTrigger);
