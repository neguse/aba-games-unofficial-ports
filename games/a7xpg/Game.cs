using Lub;

class Game : IGame
{
    // TODO(tcs): give manager a value
    public static A7xGameManager manager;
    // TODO(tcs): give glow a value
    public static TextureRef glow;
    // TODO(tcs): give shader a value
    public static ShaderRef shader;
    string shaderSource = "";
    float elapsed = 0;
    bool scoresLoaded = false;
    public void Init()
    {
        manager = new A7xGameManager { };
        manager.init();
        manager.start();
        Rand.setSeed(Random.Shared.Next());
    }

    public void Frame(float dt)
    {
        if (App.Quitting()) OnQuit();
        if (!scoresLoaded && GameSave.Ready("scores"))
        {
            scoresLoaded = true;
            if (GameSave.Load("scores") is { } scores)
                manager.prefManager.load(scores);
        }

        int input = GameInput.Mask();
        manager.input.directions = input & 15;
        manager.input.buttons = input & 48;
        manager.input.pause = (input & 64) != 0;
        manager.input.escape = (input & 128) != 0;

        elapsed = elapsed + (Math.Min(dt, 0.1f));
        while (elapsed >= 0.016f)
        {
            manager.move();
            elapsed = elapsed - (0.016f);
        }

        string source = $"{GameShaders.vertex}{GameShaders.fragment}";
        // TODO(tcs): Version of ShaderRef is gone
        shader = Gfx.UseShader("a7xpg", GameShaders.vertex, GameShaders.fragment);
        shaderSource = source;
        // TODO(tcs): the version glow == null ? (int?)null : glow.Version is gone: UseTextureEmpty keeps what is in it until the size changes
        glow = Gfx.UseTextureEmpty("glow", 128, 128, GfxPixelFormat.Rgba8, new TextureOptions { Target = true });
        GameAudio.Update(dt);
        if (shader == null || glow == null) return;
        manager.draw();
    }

    // TODO(tcs): this runs in the last frame now, before anything is drawn
    public void OnQuit()
    {
        manager.prefManager.save();
        manager.close();
    }
}
