class TwinStickPadState
{
    public Vector left = new Vector { };
    public Vector right = new Vector { };
    public int button = 0;
    public void clear()
    {
        left.clear();
        right.clear();
        button = 0;
    }

    public TwinStickPadState Copy()
    {
        return new TwinStickPadState
        {
            left = new Vector { x = left.x, y = left.y },
            right = new Vector { x = right.x, y = right.y },
            button = button
        };
    }
}

static class TwinStickPad
{
    public static int input = 0;
}

class RecordableTwinStickPad
{
    public List<TwinStickPadState> inputRecord = [];
    public int cursor = 0;
    public bool pause()
    {
        return (TwinStickPad.input & 1024) != 0;
    }

    public bool escape()
    {
        return (TwinStickPad.input & 2048) != 0;
    }

    public TwinStickPadState getState_1(bool entry = true)
    {
        int input = TwinStickPad.input;
        var s = new TwinStickPadState { };
        s.left.x = (input & 4) != 0 ? -1 : (input & 8) != 0 ? 1 : 0;
        s.left.y = (input & 1) != 0 ? 1 : (input & 2) != 0 ? -1 : 0;
        s.right.x = (input & 64) != 0 ? -1 : (input & 128) != 0 ? 1 : 0;
        s.right.y = (input & 16) != 0 ? 1 : (input & 32) != 0 ? -1 : 0;
        s.button = ((input & 256) != 0 ? 1 : 0) | ((input & 512) != 0 ? 2 : 0);
        if (entry)
            inputRecord.Add(s.Copy());
        return s;
    }

    public void startRecord()
    {
        inputRecord = [];
    }

    public void startReplay(List<TwinStickPadState> data)
    {
        inputRecord = data;
        cursor = 0;
    }

    // 記録の次の 1 つ。終わっていれば null。
    public TwinStickPadState? replay()
    {
        if (cursor >= inputRecord.Count)
            return null;
        var result = inputRecord[cursor].Copy();
        cursor++;
        return result;
    }
}

class ReplayData
{
    public List<TwinStickPadState> twinStickPadInputRecord = [];
    public int seed = 0;
    public int score = 0;
    public int time = 0;
}

static class TwinStickPadStateButton
{
    public const int A = 1;
    public const int B = 2;
}
