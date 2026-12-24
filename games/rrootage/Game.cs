using Lub;
static class Game {
    // この frame の shader と絵。
    public static ShaderRef shader = new ShaderRef(0);
    public static TextureRef atlas = new TextureRef(0, 0);
    static float elapsed = 0;
    static bool pausePressed = false;
    static bool escapePressed = false;
    static bool scoresLoaded = false;
    public static void Init() {
        RrCore.Init();
        // 見た目の乱数は起動のたびに違う。
        RrRandom.visualSeed=Bits.OfFloat(Sys.Seconds());
    }
    public static void Frame(float dt) {
        RrInput.input=GameInput.Mask();
        if(!scoresLoaded&&GameSave.Ready("scores")){scoresLoaded=true;if(GameSave.Load("scores") is { } scores){RrPreference.loadPreference(scores);if(RrCore.status==RrConstants.TITLE)RrCore.initTitle();}}
        elapsed+=Math.Min(dt,0.1f);
        while(elapsed>=RrCore.interval/1000f) {
            elapsed-=RrCore.interval/1000f;
            bool pause=(RrInput.input&64)!=0;
            bool escape=(RrInput.input&128)!=0;
            if(pause&&!pausePressed){if(RrCore.status==RrConstants.IN_GAME)RrCore.status=RrConstants.PAUSE;else if(RrCore.status==RrConstants.PAUSE)RrCore.status=RrConstants.IN_GAME;}
            if(escape&&!escapePressed){RrPreference.savePreference();RrCore.initTitle();}
            pausePressed=pause;escapePressed=escape;
            RrCore.move();RrCore.tick++;
        }
        if(RrInput.quitRequested){RrInput.quitRequested=false;Scene.End();}
        shader = Gfx.UseShader("rrootage", GameShaders.vertex, GameShaders.fragment);
        GameAudio.Update(dt);
        var image = Png.Load("images/atlas.png");
        if (image.Pixels is not { } pixels) return;
        atlas = Gfx.UseTexture("atlas", RrData.atlasWidth, RrData.atlasHeight, GfxPixelFormat.Rgba8, pixels, image.Version, new TextureOptions { });
        Gfx.BeginPass(new PassOptions { Target = Scene.Target, ClearColor = RrScreen.clearColor });
        RrCore.draw(RrScreen.setEyepos(), GlBlend.SrcAlphaOne, "scene");
        Gfx.EndPass();
    }
    public static void Quit(){RrPreference.savePreference();}
}
