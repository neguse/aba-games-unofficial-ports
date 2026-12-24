using Lub;

class Game : IGame
{
    // TODO(tcs): give manager a value
    public static GameManager manager;
    public float elapsed = 0;
    bool scoresLoaded = false;
    // TODO(tcs): give shader a value
    public static ShaderRef shader;
    string shaderSource = "";
    public void Init()
    {
        manager = new GameManager { };
        manager.init_0();
        manager.start_0();
        manager.rand.setSeed(Random.Shared.Next());
    }

    public void Frame(float dt)
    {
        if (App.Quitting()) OnQuit();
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

        string source = $"{GameShaders.vertex}{GameShaders.fragment}";
        // TODO(tcs): Version of ShaderRef is gone
        shader = Gfx.UseShader("mu-cade", GameShaders.vertex, GameShaders.fragment);
        shaderSource = source;
        GameAudio.Update(dt);
        if (shader == null) return;
        Gfx.BeginPass(new PassOptions { Target = Scene.Target, ClearColor = new Color(0, 0, 0) });
        manager.draw();
        Gfx.EndPass();
    }

    // TODO(tcs): this runs in the last frame now, before anything is drawn
    public void OnQuit()
    {
        manager.prefManager.save();
        manager.close();
    }
}
