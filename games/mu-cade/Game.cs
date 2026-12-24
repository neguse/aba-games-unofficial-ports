using Lub;

static class Game
{
    public static GameManager manager = new GameManager { };
    // この frame の shader。
    public static ShaderRef shader = new ShaderRef(0);
    static float elapsed = 0;
    static bool scoresLoaded = false;

    public static void Init()
    {
        manager.init_0();
        manager.start_0();
        // 並びは起動のたびに違う。
        manager.rand.setSeed(Bits.OfFloat(Sys.Seconds()));
    }

    public static void Frame(float dt)
    {
        if (!scoresLoaded && GameSave.Ready("scores"))
        {
            scoresLoaded = true;
            if (GameSave.Load("scores") is { } scores)
            {
                manager.prefManager.loadText(scores);
                if (manager.state == GameManagerGameState.TITLE)
                    manager.titleManager.start_0();
            }
        }

        TwinStickPad.input = GameInput.Mask();

        elapsed = elapsed + (Math.Min(dt, 0.1f));
        while (elapsed >= 0.016f)
        {
            manager.move_0();
            elapsed = elapsed - (0.016f);
        }

        shader = Gfx.UseShader("mu-cade", GameShaders.vertex, GameShaders.fragment);
        GameAudio.Update(dt);
        Gfx.BeginPass(new PassOptions { Target = Scene.Target, ClearColor = new Color(0, 0, 0) });
        manager.draw();
        Gfx.EndPass();
    }

    public static void Quit()
    {
        manager.prefManager.save();
        manager.close();
    }
}
