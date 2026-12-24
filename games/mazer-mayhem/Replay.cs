class Replay
{
    public bool IsAvailable = false;
    public int RandomSeed = 0;
    int playbackIndex = 0;
    public float NextStep() => playbackIndex < data.Count ? data[playbackIndex].Step : 1;
    public bool NextEmit() => playbackIndex < data.Count ? data[playbackIndex].Emit : true;
    public float NextSeconds() => playbackIndex < data.Count ? data[playbackIndex].Seconds : 1f / 60;
    public void SetPlaybackIndex(int value) { playbackIndex = value; }
    public List<ReplayData> data = [];
    public void StartRecord()
    {
        IsAvailable = true;
        data.Clear();
    }

    public void Add(ReplayData value)
    {
        data.Add(value.Copy());
    }

    public ReplayCursor GetEnumerator()
    {
        playbackIndex = 0;
        return new ReplayCursor { Replay = this };
    }
}

class ReplayCursor
{
    public required Replay Replay;
    int index = -1;

    public bool MoveNext()
    {
        index++;
        Replay.SetPlaybackIndex(index + 1);
        return index < Replay.data.Count;
    }

    public ReplayData Current()
    {
        return Replay.data[index].Copy();
    }
}

class ReplayData
{
    public float Step = 1;
    public float Seconds = 1f / 60;
    public bool Emit = true;
    public Vector2 Stick = new Vector2 { };
    public float LeftTrigger = 0;
    public float RightTrigger = 0;
    public bool ButtonA = false;
    public void Clear()
    {
        Stick.X = 0;
        Stick.Y = 0;
        LeftTrigger = 0;
        RightTrigger = 0;
        ButtonA = false;
    }

    public ReplayData Copy()
    {
        return new ReplayData
        {
            Step = Step,
            Seconds = Seconds,
            Emit = Emit,
            Stick = Stick.Copy(),
            LeftTrigger = LeftTrigger,
            RightTrigger = RightTrigger,
            ButtonA = ButtonA
        };
    }
}
