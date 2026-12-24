// Copyright 2005 Kenta Cho. Some rights reserved.
using Lub;

class ReplayData
{
    public InputRecord padInputRecord = new InputRecord { };
    public InputRecord twinStickInputRecord = new InputRecord { };
    public InputRecord mouseAndPadInputRecord = new InputRecord { };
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
            padInputRecord.decode(v[6]);
        }
        else if (gameMode == 3)
        {
            mouseAndPadInputRecord.decode(v[6]);
        }
        else
        {
            twinStickInputRecord.decode(v[6]);
        }

        return true;
    }
}
