class Replay
{
    public bool IsAvailable = false;
    public int RandomSeed = 0;
    public List<ReplayData> data = [];
    int cursor = 0;
    public float NextStep() => cursor < data.Count ? data[cursor].Step : 1;
    public bool NextEmit() => cursor < data.Count ? data[cursor].Emit : true;
    public float NextSeconds() => cursor < data.Count ? data[cursor].Seconds : 1f / 60;
    public void StartRecord()
    {
        IsAvailable = true;
        data.Clear();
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
}

// 1 step の長さと入力
record struct ReplayData(float Step, float Seconds, bool Emit, Vector2 Stick, float LeftTrigger, float RightTrigger, bool ButtonA);
