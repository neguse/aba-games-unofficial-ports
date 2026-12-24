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
        manager.init(); manager.start();
    }
    public static void Frame(float dt)
    {
        if (!scoresLoaded && GameSave.Ready("scores"))
        {
            scoresLoaded = true;
            if (GameSave.Load("scores") is { } scores) manager.prefManager.load(scores);
        }
        int input = GameInput.Mask();
        manager.pad.directions = input & 15;
        manager.pad.buttons = input & 48;
        manager.pad.pause = (input & 64) != 0;
        manager.pad.escape = (input & 128) != 0;
        elapsed += Math.Min(dt, 0.1f);
        while (elapsed >= 0.016f) { manager.move(); elapsed -= 0.016f; }
        shader = Gfx.UseShader("tumiki", GameShaders.vertex, GameShaders.fragment);
        GameAudio.Update(dt);
        Gfx.BeginPass(new PassOptions { Target = Scene.Target, ClearColor = manager.field.clearColor });
        manager.draw();
        Gfx.EndPass();
    }
    public static void Quit() { manager.prefManager.save(); manager.close(); }
}
