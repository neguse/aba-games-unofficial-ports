using Lub;

static class Game
{
    public static A7xGameManager manager = new A7xGameManager { };
    // この frame の、光の絵と shader。
    public static TextureRef glow = new TextureRef(0, 0);
    public static ShaderRef shader = new ShaderRef(0);
    static float elapsed = 0;
    static bool scoresLoaded = false;

    public static void Init()
    {
        manager.init();
        manager.start();
        // 起動するたびに違う種にする。
        Rand.setSeed(Bits.OfFloat(Sys.Seconds()));
    }

    public static void Frame(float dt)
    {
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

        shader = Gfx.UseShader("a7xpg", GameShaders.vertex, GameShaders.fragment);
        glow = Gfx.UseTextureEmpty("glow", 128, 128, GfxPixelFormat.Rgba8, new TextureOptions { Target = true });
        GameAudio.Update(dt);
        manager.draw();
    }

    public static void Quit()
    {
        manager.prefManager.save();
        manager.close();
    }
}
