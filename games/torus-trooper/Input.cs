// Copyright 2004 Kenta Cho. Some rights reserved.

static class PadDir
{
    public const int UP = 1;
    public const int DOWN = 2;
    public const int LEFT = 4;
    public const int RIGHT = 8;
}

static class PadButton
{
    public const int A = 16;
    public const int B = 32;
    public const int ANY = 48;
}

class RecordablePad
{
    public int directions = 0;
    public int buttons = 0;
    public int lastDirState = 0;
    public int lastButtonState = 0;
    public bool pause = false;
    public bool escape = false;
    public const int REPLAY_END = -1;
    // TODO(tcs): give padRecord a value
    public PadRecord padRecord;
    public int getDirState()
    {
        lastDirState = directions;
        return directions;
    }

    public int getButtonState()
    {
        lastButtonState = buttons;
        return buttons;
    }

    public void startRecord()
    {
        padRecord = new PadRecord { };
    }

    public void record()
    {
        padRecord.add(lastDirState | lastButtonState);
    }

    public void startReplay(PadRecord entry)
    {
        padRecord = entry;
        entry.reset();
    }

    public int replay()
    {
        return padRecord.hasNext() ? padRecord.next() : REPLAY_END;
    }
}

class PadRecord
{
    public List<int> data = [];
    public List<int> lengths = [];
    public List<float> steps = [];
    public int index = 0;
    public int remaining = 0;
    public float NextStep() => index < steps.Count ? steps[index] : 1;
    public void add(int value)
    {
        int last = data.Count - 1;
        if ((last >= 0) && (data[last] == value) && steps[last] == SimulationTime.Step)
            lengths[last]++;
        else
        {
            data.Add(value);
            lengths.Add(1);
            steps.Add(SimulationTime.Step);
        }
    }

    public void reset()
    {
        index = 0;
        remaining = 0;
    }

    public bool hasNext()
    {
        return index < data.Count;
    }

    public int next()
    {
        if (remaining <= 0)
            remaining = lengths[index];
        int value = data[index];
        remaining--;
        if (remaining == 0)
            index++;
        return value;
    }

    public string encode()
    {
        // TODO(tcs): fill this list: every item needs a value
        List<string> rows = [];
        for (int i = 0; i < data.Count; i++)
            rows[i] = $"{lengths[i]}/{data[i]}/{steps[i]};";
        return rows.Join("");
    }

    public bool decode(string text)
    {
        if (text == "" || text.ByteCount() > 32000000 || !text.EndsWith(";"))
            return false;
        List<string> rows = text.SplitBy(";");
        data.Clear();
        lengths.Clear();
        steps.Clear();
        reset();
        for (int i = 0; i < rows.Count - 1; i++)
        {
            List<string> p = rows[i].SplitBy("/");
            if (p.Count != 2 && p.Count != 3)
                return false;
            int n = GameMath.parseNonnegative(p[0]);
            int v = GameMath.parseNonnegative(p[1]);
            if ((((n <= 0) || (n > 1000000)) || (v < 0)) || (v > 63))
                return false;
            float step = 1;
            if (p.Count == 3)
            {
                step = SimulationTime.ParseStep(p[2]);
                if (!(step > 0) || step > 1) return false;
            }
            steps.Add(step);
            lengths.Add(n);
            data.Add(v);
        }

        return data.Count > 0;
    }
}

class ReplayData
{
    // TODO(tcs): give padRecord a value
    public PadRecord padRecord;
    public float level = 0;
    public int grade = 0;
    public int seed = 0;
    public void save(string name)
    {
        Game.savedReplay = $"2|{seed}|{GameMath.integer(level)}|{grade}|{padRecord.encode()}";
        if (Host.Available())
            Host.Send("replay.save", Game.savedReplay);
    }

    public void load(string name)
    {
        _ = decode(Game.savedReplay);
    }

    public bool decode(string text)
    {
        List<string> p = text.SplitBy("|");
        if ((p.Count != 5) || (p[0] != "1" && p[0] != "2"))
            return false;
        string seedText = p[1];
        var seedBytes = seedText;
        if (seedBytes.ByteCount() == 0 || seedBytes.ByteCount() > 11) return false;
        bool negative = seedBytes.ByteAt(0) == '-';
        int first = negative ? 1 : 0;
        if (first == seedBytes.ByteCount()) return false;
        int s = 0;
        for (int i = first; i < seedBytes.ByteCount(); i++) {
            int digit = seedBytes.ByteAt(i) >= '0' && seedBytes.ByteAt(i) <= '9' ? seedBytes.ByteAt(i) - '0' : -1;
            if (digit < 0 || s < -214748364 || (s == -214748364 && digit > (negative ? 8 : 7))) return false;
            s = s * 10 - digit;
        }
        if (!negative) s = -s;
        int l = GameMath.parseNonnegative(p[2]);
        int g = GameMath.parseNonnegative(p[3]);
        if (((l < 1) || (g < 0)) || (g >= 3))
            return false;
        var entry = new PadRecord { };
        if (!(entry.decode(p[4])))
            return false;
        seed = s;
        level = l;
        grade = g;
        padRecord = entry;
        return true;
    }
}
