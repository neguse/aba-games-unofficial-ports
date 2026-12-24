using Lub;

class Game : IGame
{
    // TODO(tcs): give manager a value
    public static P47GameManager manager;
    float elapsed = 0;
    bool scoresLoaded = false;
    // TODO(tcs): give shader a value
    public static ShaderRef shader;
    string shaderSource = "";

    public void Init()
    {
        manager = new P47GameManager { };
        manager.init(); manager.start();
    }
    public void Frame(float dt)
    {
        if (App.Quitting()) OnQuit();
        if (!scoresLoaded && GameSave.Ready("scores"))
        {
            scoresLoaded = true;
            if (GameSave.Load("scores") is { } scores)
            {
                manager.prefManager.load(scores);
                if (manager.state == P47GameManager.TITLE_STATE)
                {
                    manager.difficulty = manager.prefManager.selectedDifficulty;
                    manager.parsecSlot = manager.prefManager.selectedParsecSlot;
                    manager.mode = manager.prefManager.selectedMode;
                    manager.startTitle();
                }
            }
        }
        int input = GameInput.Mask();
        manager.pad.directions = input & 15;
        manager.pad.buttons = input & 48;
        manager.pad.pause = (input & 64) != 0;
        manager.pad.escape = (input & 128) != 0;
        elapsed += Math.Min(dt, 0.1f);
        while (elapsed >= manager.interval / 1000) { manager.move(); elapsed -= manager.interval / 1000; }
        string source = $"{GameShaders.vertex}{GameShaders.fragment}";
        // TODO(tcs): Version of ShaderRef is gone
        shader = Gfx.UseShader("parsec47", GameShaders.vertex, GameShaders.fragment);
        shaderSource = source;
        GameAudio.Update(dt);
        if (shader == null) return;
        Gfx.BeginPass(new PassOptions { Target = Scene.Target, ClearColor = new Color(0, 0, 0) });
        manager.draw();
        Gfx.EndPass();
    }
    // TODO(tcs): this runs in the last frame now, before anything is drawn
    public void OnQuit() { manager.prefManager.save(); manager.close(); }
}
