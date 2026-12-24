using Lub;

static class BrowserHooks
{
    public static void Command(int command, float value)
    {
        if (command == 0)
            MasKak.setkakhiscore(12345);
    }

    static int lastMotion = 0;
    static int presses = 0;
    static int holds = 0;

    static void Observe()
    {
        foreach (var step in Game.steps)
        {
            if (step.Motion > 0)
                lastMotion = step.Motion;
            if (step.Button == 1)
                presses++;
            if (step.Button == 2)
                holds++;
        }
    }

    public static void Report()
    {
        Observe();
        Host.Send("test.state", $"{MasMain.mlspe},{MasKak.kakcou},{MasKak.myx},{MasKak.myp},{MasKak.speed},{lastMotion},{presses},{holds},{(MasScores.hscsf ? 1 : 0)},{MasKak.kakhsc[1].rec}");
    }
}
