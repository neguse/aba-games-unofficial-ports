using Lub;

static class BrowserHooks
{
    public static void Command(int command, float value)
    {
        var f = Game.frame;
        var p = f.player;
        if (command == 0)
        {
            for (int i = 0; i < 100; i++)
                p.GetBonus(p.Pos);
        }
        if (command == 1)
        {
            f.stage.appearanceWaitCnt = 0;
            f.stage.appearanceCntDec = 31;
        }
        if (command == 2)
        {
            p.score = 7654321;
            p.left = 0;
            p.Destroy();
            p.gameoverCnt = 599;
        }
    }

    public static void Report()
    {
        var f = Game.frame;
        var p = f.player;
        int boss = 0;
        for (int i = 0; i < f.balls.Length(); i++)
        {
            if (f.balls.pool.actors[i].BaseRadius > 5)
                boss++;
        }

        Host.Send("test.state", $"{f.state.Number()},{p.Pos.X},{p.Pos.Y},{p.deg},{p.shotCnt},{p.dashCnt},{(p.IsInHyper ? 1 : 0)},{f.storedPauseCnt},{p.cnt},{f.entry.Scores()[0]},{boss},{(p.isInReplay ? 1 : 0)},{Pad.input},{f.grenades.Length()},{(Xr.Active() ? 1 : 0)},{(Xr.Focused() ? 1 : 0)}");
    }
}
