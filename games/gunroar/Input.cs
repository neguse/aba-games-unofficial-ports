// Copyright 2005 Kenta Cho. Some rights reserved.

class PadState
{
    public int dir = 0;
    public int button = 0;
    public void clear()
    {
        button = 0;
        dir = 0;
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

class TwinStickState
{
    public Vector left = new Vector { };
    public Vector right = new Vector { };
    public void clear()
    {
        right.y = 0;
        right.x = 0;
        left.y = 0;
        left.x = 0;
    }

    public string encode()
    {
        return $"{left.x},{left.y},{right.x},{right.y}";
    }

    public void decode(string data)
    {
        List<string> v = data.SplitBy(",");
        left.x = v[0].ToFloatOrNull() ?? 0;
        left.y = v[1].ToFloatOrNull() ?? 0;
        right.x = v[2].ToFloatOrNull() ?? 0;
        right.y = v[3].ToFloatOrNull() ?? 0;
    }
}

class MouseState
{
    public float x = 0;
    public float y = 0;
    public int button = 0;
    public void clear()
    {
        button = 0;
    }

    public string encode()
    {
        return $"{x},{y},{button}";
    }

    public void decode(string data)
    {
        List<string> v = data.SplitBy(",");
        x = v[0].ToFloatOrNull() ?? 0;
        y = v[1].ToFloatOrNull() ?? 0;
        button = v[2].ToIntOrNull() ?? 0;
    }
}

class MouseAndPadState
{
    public MouseState mouseState = new MouseState { };
    public PadState padState = new PadState { };
    public string encode()
    {
        return $"{mouseState.encode()}:{padState.encode()}";
    }

    public void decode(string data)
    {
        List<string> v = data.SplitBy(":");
        mouseState.decode(v[0]);
        padState.decode(v[1]);
    }
}

// 続けて同じ入力は、数と 1 つの行にまとめる。
class InputRecord
{
    public List<string> records = [];
    public List<int> lengths = [];
    public int index = 0;
    public int remaining = 0;

    public void add(string encoded)
    {
        int last = records.Count - 1;
        if ((last >= 0) && (records[last] == encoded))
            lengths[last]++;
        else
        {
            records.Add(encoded);
            lengths.Add(1);
        }
    }

    public void reset()
    {
        remaining = 0;
        index = 0;
    }

    public bool hasNext()
    {
        return index < records.Count;
    }

    // 次の入力の行。終わりまで読んだら null。
    public string? next()
    {
        if (index >= records.Count)
            return null;
        string encoded = records[index];
        if (remaining == 0)
            remaining = lengths[index];
        remaining--;
        if (remaining == 0)
            index++;
        return encoded;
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
    // replay で読んだ入力。
    PadState replayState = new PadState { };
    public InputRecord inputRecord = new InputRecord { };
    public PadState getNullState()
    {
        state.clear();
        return state;
    }

    public void startRecord()
    {
        inputRecord = new InputRecord { };
    }

    public void startReplay(InputRecord entry)
    {
        inputRecord = entry;
        entry.reset();
    }

    public PadState getState(bool doRecord = true)
    {
        if (doRecord)
            inputRecord.add(state.encode());
        return state;
    }

    public PadState replay()
    {
        if (inputRecord.next() is { } encoded)
            replayState.decode(encoded);
        return replayState;
    }
}

class RecordableTwinStick
{
    public TwinStickState state = new TwinStickState { };
    // replay で読んだ入力。
    TwinStickState replayState = new TwinStickState { };
    public InputRecord inputRecord = new InputRecord { };
    public TwinStickState getNullState()
    {
        state.clear();
        return state;
    }

    public void startRecord()
    {
        inputRecord = new InputRecord { };
    }

    public void startReplay(InputRecord entry)
    {
        inputRecord = entry;
        entry.reset();
    }

    public TwinStickState getState(bool doRecord = true)
    {
        if (doRecord)
            inputRecord.add(state.encode());
        return state;
    }

    public TwinStickState replay()
    {
        if (inputRecord.next() is { } encoded)
            replayState.decode(encoded);
        return replayState;
    }
}

class RecordableMouse
{
    public MouseState state = new MouseState { };
    public MouseState getNullState()
    {
        state.clear();
        return state;
    }

    public MouseState getState(bool doRecord = true)
    {
        return state;
    }
}

class RecordableMouseAndPad
{
    // replay で読んだ入力。
    MouseAndPadState replayState = new MouseAndPadState { };
    public InputRecord inputRecord = new InputRecord { };
    public MouseAndPadState state = new MouseAndPadState { };
    public void startRecord()
    {
        inputRecord = new InputRecord { };
    }

    public void startReplay(InputRecord entry)
    {
        inputRecord = entry;
        entry.reset();
    }

    public MouseAndPadState getState(bool doRecord = true)
    {
        state.mouseState = Game.manager.mouse.state;
        state.padState = Game.manager.pad.state;
        if (doRecord)
            inputRecord.add(state.encode());
        return state;
    }

    public MouseAndPadState replay()
    {
        if (inputRecord.next() is { } encoded)
            replayState.decode(encoded);
        return replayState;
    }
}

static class MouseStateButton
{
    public const int LEFT = 1;
    public const int RIGHT = 2;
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
