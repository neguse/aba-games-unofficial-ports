using Lub;

static class BrowserHooks
{
    public static void Command(int command, float value)
    {
        var game = Game.manager.inGameState;
        var ship = Game.manager.ship;
        if (command == 0)
        {
            game.score = 7654321;
            game.nextExtend = int.MaxValue;
            game.time = 0;
            ship.isGameOver = false;
            ship._speed = 0;
            ship.targetSpeed = 0;
            ship.regenerativeCharge = 0;
        }
    }

    public static void Report()
    {
        var g = Game.manager;
        var game = g.inGameState;
        var ship = g.ship;
        int inGame = g.inGame ? 1 : 0;
        int shots = 0;
        foreach (var shot in g.shots.pool.actor)
        {
            if (shot.exists)
                shots++;
        }

        float charge = ship.chargingShot is { } charging ? charging.chargeCnt : 0;
        Host.Send("test.xr", $"{inGame},{game.time},{g.pad.directions},{g.pad.buttons},{game.pauseCnt},{shots},{charge},{(Xr.Active() ? 1 : 0)},{(Xr.Focused() ? 1 : 0)},0,{(TtRender.FirstPerson ? 1 : 0)},{TtRender.projection[12]}");
        Host.Send("test.state", $"{inGame},{g.titleManager.grade},{ship.grade},{ship.pos().x},{shots},{game.pauseCnt},{game.time},{charge},{(Ship.replayMode ? 1 : 0)},{g.prefManager.prefData.gradeData[2].hiScore},{ship.speed()},{ship.cnt},{(g.titleManager.replayMode() ? 1 : 0)},{game.gameOverCnt},{(Ship.cameraMode ? 1 : 0)},{(Ship.drawFrontMode ? 1 : 0)}");
    }
}
