using Lub;
class Game : IGame {
    float elapsed = 0;
    // TODO(tcs): give shader a value
    public static ShaderRef shader;
    // TODO(tcs): give atlas a value
    public static TextureRef atlas;
    string shaderSource = "";
    bool pausePressed = false;
    bool escapePressed = false;
    bool scoresLoaded = false;
    public void Init() {
        RrAngles.tantbl=RrData.tangent;RrAngles.sctbl=RrData.sine;
        RrAttract.initHiScore();RrBarrage.initBarragemanager();RrAttract.initAttractManager();RrAttract.initGameStateFirst();RrCore.initTitle();
        RrRandom.visualSeed=Random.Shared.Next();
    }
    public void Frame(float dt) {
        if (App.Quitting()) OnQuit();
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
        string source = $"{GameShaders.vertex}{GameShaders.fragment}";
        // TODO(tcs): Version of ShaderRef is gone
        shader = Gfx.UseShader("rrootage", GameShaders.vertex, GameShaders.fragment);
        shaderSource = source;
        GameAudio.Update(dt);
        var image = Png.Load("images/atlas.png");
        if (image.Pixels is { } pixels)
            atlas = Gfx.UseTexture("atlas", RrData.atlasWidth, RrData.atlasHeight, GfxPixelFormat.Rgba8, pixels, image.Version,
                new TextureOptions { });
        if (shader == null || atlas == null) return;
        Gfx.BeginPass(new PassOptions { Target = Scene.Target, ClearColor = RrScreen.clearColor });
        RrCore.draw(RrScreen.setEyepos(), GlBlend.SrcAlphaOne, "scene");
        Gfx.EndPass();
    }
    // TODO(tcs): this runs in the last frame now, before anything is drawn
    public void OnQuit(){RrPreference.savePreference();}
}
