// Copyright 2005 Kenta Cho. Some rights reserved.

interface ReplayInput
{
    string encode();
    void decode(string data);
}

class PadState : ReplayInput
{
    public int dir = 0;
    public int button = 0;
    public void clear()
    {
        {
            button = 0;
            dir = button;
        }
    }

    public string encode()
    {
        return $"{dir | button}";
    }

    public void decode(string data)
    {
        int v = data.ToIntOrNull() ?? 0;
        dir = v & 15;
        button = v & 48;
    }
}

// TODO(tcs): this is no TinyC#: where
class InputRecord<T>
    where T : ReplayInput
{
    public List<string> records = [];
    public List<int> lengths = [];
    public int index = 0;
    public int remaining = 0;
    public required T replayData;

    public void add(T data)
    {
        string encoded = data.encode();
        int last = records.Count - 1;
        if ((((last >= 0))) && (((records[last] == encoded))))
            lengths[last]++;
        else
        {
            records.Add(encoded);
            lengths.Add(1);
        }
    }

    public void reset()
    {
        {
            remaining = 0;
            index = remaining;
        }
    }

    public bool hasNext()
    {
        return index < records.Count;
    }

    public T next()
    {
        // TODO(tcs): this is no TinyC#: DefaultExpression
        if (index >= records.Count)
            return default(T);
        if (remaining == 0)
            remaining = lengths[index];
        replayData.decode(records[index]);
        remaining--;
        if (remaining == 0)
            index++;
        return replayData;
    }

    public string encode()
    {
        string data = "";
        for (int i = 0; i < records.Count; i++)
            data = $"{data}{lengths[i]}/{records[i]};";
        return data;
    }

    public void decode(string data)
    {
        List<string> rows = data.SplitBy(";");
        records.Clear();
        lengths.Clear();
        reset();
        for (int i = 0; i < rows.Count - 1; i++)
        {
            List<string> parts = rows[i].SplitBy("/");
            int n = parts[0].ToIntOrNull() ?? 0;
            if (n <= 0)
                return;
            replayData.decode(parts[1]);
            records.Add(parts[1]);
            lengths.Add(n);
        }
    }
}

class RecordablePad
{
    public PadState state = new PadState { };
    public bool pause = false;
    public bool escape = false;
    // TODO(tcs): give inputRecord a value
    public InputRecord<PadState> inputRecord;
    public PadState getNullState()
    {
        state.clear();
        return state;
    }

    public void startRecord()
    {
        inputRecord = new InputRecord<PadState> { replayData = new PadState { } };
    }

    public void startReplay_1(InputRecord<PadState> entry)
    {
        inputRecord = entry;
        entry.reset();
    }

    public PadState getState(bool doRecord = true)
    {
        if (doRecord)
            inputRecord.add(state);
        return state;
    }

    public PadState replay()
    {
        return inputRecord.next();
    }
}

static class PadStateButton
{
    public const int A = 16;
    public const int B = 32;
    public const int ANY = 48;
}

static class PadStateDir
{
    public const int UP = 1;
    public const int DOWN = 2;
    public const int LEFT = 4;
    public const int RIGHT = 8;
}
