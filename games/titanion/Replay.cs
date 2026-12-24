// Copyright 2006 Kenta Cho. Some rights reserved.

class ReplayData
{
    // TODO(tcs): give inputRecord a value
    public InputRecord<PadState> inputRecord;
    public int seed = 0;
    public int score = 0;
    public int mode = 0;
    public bool stageRandomized = false;
    public string encode()
    {
        return $"1|{seed}|{score}|{mode}|{(stageRandomized ? "1" : "0")}|{inputRecord.encode()}";
    }

    public bool decode(string data)
    {
        List<string> parts = data.SplitBy("|");
        if (((parts.Count != 6)) || ((parts[0] != "1")))
            return false;
        seed = parts[1].ToIntOrNull() ?? 0;
        score = GameMath.parseNonnegative(parts[2]);
        mode = GameMath.parseNonnegative(parts[3]);
        if (((((score < 0)) || ((mode < 0)))) || ((mode > 2)))
            return false;
        stageRandomized = parts[4] == "1";
        inputRecord = new InputRecord<PadState> { replayData = new PadState { } };
        inputRecord.decode(parts[5]);
        return true;
    }
}
