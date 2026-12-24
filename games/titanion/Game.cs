using Lub;

class Game : IGame
{
    // TODO(tcs): give manager a value
    public static Frame manager;
    float elapsed = 0;
    float interval = 16;
    bool scoresLoaded = false;
    bool replayLoaded = false;
    int inputMask = 0;
    // TODO(tcs): give shader a value
    public static ShaderRef shader;
    string shaderSource = "";
    public void Init()
    {
        manager = new Frame { };
        manager.init_0();
        manager.start_0();
        manager.rand.setSeed(Random.Shared.Next());
    }

    public void applyInput()
    {
        manager.pad.state.dir = (inputMask & 15) | ((inputMask >> 8) & 15) | ((inputMask >> 12) & 15);
        manager.pad.state.button = inputMask & 48;
        manager.pad.pause = (inputMask & 64) != 0;
        manager.pad.escape = (inputMask & 128) != 0;
    }

    public void Frame(float dt)
    {
        if (App.Quitting()) OnQuit();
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

        string source = $"{GameShaders.vertex}{GameShaders.fragment}";
        // TODO(tcs): Version of ShaderRef is gone
        shader = Gfx.UseShader("titanion", GameShaders.vertex, GameShaders.fragment);
        shaderSource = source;
        GameAudio.Update(dt);
        if (shader == null) return;
        Gfx.BeginPass(new PassOptions { Target = Scene.Target, ClearColor = new Color(0, 0, 0) });
        manager.draw_0();
        Gfx.EndPass();
    }

    // TODO(tcs): this runs in the last frame now, before anything is drawn
    public void OnQuit()
    {
        manager.preference.save();
        manager.quit();
    }
}
