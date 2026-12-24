// Copyright 2005 Kenta Cho. Some rights reserved.
using Lub;

class ReplayData
{
    // TODO(tcs): give padInputRecord a value
    public InputRecord<PadState> padInputRecord;
    // TODO(tcs): give twinStickInputRecord a value
    public InputRecord<TwinStickState> twinStickInputRecord;
    // TODO(tcs): give mouseAndPadInputRecord a value
    public InputRecord<MouseAndPadState> mouseAndPadInputRecord;
    public int seed = 0;
    public int score = 0;
    public int gameMode = 0;
    public float shipTurnSpeed = 0;
    public bool shipReverseFire = false;
    public void save(string fileName)
    {
        string input = gameMode == 0 ? padInputRecord.encode() : gameMode == 3 ? mouseAndPadInputRecord.encode() : twinStickInputRecord.encode();
        string data = $"1|{seed}|{score}|{shipTurnSpeed}|{(shipReverseFire ? "1" : "0")}|{gameMode}|{input}";
        GameSave.Save("replay", data);
    }

    public bool loadData(string data)
    {
        List<string> v = data.SplitBy("|");
        if ((v.Count != 7) || (v[0] != "1"))
            return false;
        seed = v[1].ToIntOrNull() ?? 0;
        score = v[2].ToIntOrNull() ?? 0;
        shipTurnSpeed = v[3].ToFloatOrNull() ?? 0;
        shipReverseFire = v[4] == "1";
        gameMode = v[5].ToIntOrNull() ?? 0;
        if (((((gameMode < 0) || (gameMode > 3)) || (score < 0)) || (shipTurnSpeed < 0)) || (shipTurnSpeed > 5))
            return false;
        if (gameMode == 0)
        {
            padInputRecord = new InputRecord<PadState> { replayData = new PadState { } };
            padInputRecord.decode(v[6]);
        }
        else if (gameMode == 3)
        {
            mouseAndPadInputRecord = new InputRecord<MouseAndPadState> { replayData = new MouseAndPadState { } };
            mouseAndPadInputRecord.decode(v[6]);
        }
        else
        {
            twinStickInputRecord = new InputRecord<TwinStickState> { replayData = new TwinStickState { } };
            twinStickInputRecord.decode(v[6]);
        }

        return true;
    }
}
