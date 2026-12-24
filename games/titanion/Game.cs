using Lub;

static class Game
{
    public static Frame manager = new Frame { };
    // この frame の shader。
    public static ShaderRef shader = new ShaderRef(0);
    static float elapsed = 0;
    static float interval = 16;
    static bool scoresLoaded = false;
    static bool replayLoaded = false;
    static int inputMask = 0;

    public static void Init()
    {
        manager.init_0();
        manager.start_0();
        // 起動するたびに違う種にする。
        manager.rand.setSeed(Bits.OfFloat(Sys.Seconds()));
    }

    static void applyInput()
    {
        manager.pad.state.dir = (inputMask & 15) | ((inputMask >> 8) & 15) | ((inputMask >> 12) & 15);
        manager.pad.state.button = inputMask & 48;
        manager.pad.pause = (inputMask & 64) != 0;
        manager.pad.escape = (inputMask & 128) != 0;
    }

    public static void Frame(float dt)
    {
        inputMask = GameInput.Mask();
        if (!scoresLoaded && GameSave.Ready("scores"))
        {
            scoresLoaded = true;
            if (GameSave.Load("scores") is { } scores)
            {
                manager.preference.load_1(scores);
                if (manager.gameState.isTitle())
                    manager.title.setMode(manager.preference.lastMode);
            }
        }

        if (!replayLoaded && GameSave.Ready("replay"))
        {
            replayLoaded = true;
            if (GameSave.Load("replay") is { } replay && replay != "" && manager.gameState.isTitle())
            {
                manager.savedReplay = replay;
                manager.loadLastReplay();
                manager.startTitle();
            }
        }

        elapsed = elapsed + (Math.Min(dt, 0.1f));
        while (elapsed >= interval / 1000)
        {
            elapsed = elapsed - (interval / 1000);
            applyInput();
            manager.slowdownRatio = 0;
            manager.move_0();
            if (manager.slowdownRatio > 1)
                interval = interval + ((Math.Min(manager.slowdownRatio, 1.5f) * 16 - interval) * 0.1f);
            else
                interval = interval + ((16 - interval) * 0.08f);
        }

        shader = Gfx.UseShader("titanion", GameShaders.vertex, GameShaders.fragment);
        GameAudio.Update(dt);
        Gfx.BeginPass(new PassOptions { Target = Scene.Target, ClearColor = new Color(0, 0, 0) });
        manager.draw_0();
        Gfx.EndPass();
    }

    public static void Quit()
    {
        manager.preference.save();
    }
}
