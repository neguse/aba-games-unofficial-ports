using Lub;

class Game : IGame
{
    // TODO(tcs): give manager a value
    public static GameManager manager;
    public const string savedReplay = "";
    // TODO(tcs): give shader a value
    public static ShaderRef shader;
    string vertex = "";
    string fragment = "";
    XrView desktop = new XrView(new TextureRef {  }, 0, 0, new Vec3 {  }, new Quat {  }, new Mat4 {  });
    bool wasImmersive = false;
    bool profile = Args.Value("profile") == "1";
    public void Init()
    {
        manager = new GameManager { };
        manager.init_0(); manager.start();
        manager.rand.setSeed(Random.Shared.Next());
    }
    // TODO(tcs): read here what the engine told by calling: if (App.Quitting()) OnQuit();
    public void Frame(float dt)
        => DrawInput(dt, Xr.Input(XrHand.Left), Xr.Input(XrHand.Right), Xr.Focused());
    public void DrawInput(float dt, XrInput leftInput, XrInput rightInput, bool focused)
    {
        if (profile) Profiler.BeginScope("tt.audio.begin");
        FrameHost.Begin();
        if (profile) Profiler.EndScope("tt.audio.begin");
        var leftOrNull = Xr.View(XrEye.Left, 0.05f, 500);
        var right = Xr.View(XrEye.Right, 0.05f, 500);
        bool immersive = Xr.Active();
        if (immersive)
        {
            if (leftOrNull == null || right == null) return;
            FrameControls.Read(manager, leftInput, rightInput);
            if (!wasImmersive) TtRender.Recenter();
        }
        else
        {
            var (width, height) = Gfx.Size();
            // TODO(tcs): this is no TinyC#: part of a value set
            desktop.Width = width; // TODO(tcs): this is no TinyC#: part of a value set
            desktop.Height = height;
            leftOrNull = desktop; right = null; focused = true;
            FrameControls.ReadDesktop(manager);
        }
        var left = leftOrNull ?? throw new Exception("no left");
        wasImmersive = immersive;
        bool wasTitle = manager.state == manager.titleState;
        if (profile) Profiler.BeginScope("tt.update");
        if (focused)
            manager.Advance(dt);
        if (wasTitle && manager.state == manager.inGameState) TtRender.Recenter();
        if (profile) Profiler.EndScope("tt.update");
        if (profile) Profiler.BeginScope("tt.shader");
        if (vertex == null)
        {
            var source = Io.LoadText("mesh.vs.slang").Text ?? throw new Exception("no source");
            // TODO(tcs): nothing shows that source is there
            vertex = source;
        }
        if (fragment == null)
        {
            var source = Io.LoadText("mesh.fs.slang").Text ?? throw new Exception("no source");
            // TODO(tcs): nothing shows that source is there
            fragment = source;
        }
        if (vertex == null || fragment == null) { if (profile) Profiler.EndScope("tt.shader"); return; }
        shader = Gfx.UseShader("tt-xr", vertex, fragment);
        if (profile) Profiler.EndScope("tt.shader");
        if (shader == null) return;
        if (profile) Profiler.BeginScope("tt.geometry");
        TtRender.Begin();
        if (immersive)
        {
            manager.state.draw(Transform.Identity(), null, GlBlend.SrcAlphaOne, GfxCull.None, 1);
            TtRender.Hud = true;
            manager.state.drawFront(Transform.Ortho(), null, GlBlend.SrcAlphaOne, GfxCull.None, 1);
        }
        else manager.draw();
        if (profile) Profiler.EndScope("tt.geometry");
        if (profile) Profiler.BeginScope("tt.submit");
        // TODO(tcs): nothing shows that right is there
        TtRender.Present(manager.ship, left, right ?? throw new Exception("no right"));
        if (profile) Profiler.EndScope("tt.submit");
        if (profile) Profiler.BeginScope("tt.audio.end");
        FrameHost.End(focused, dt);
        if (profile) Profiler.EndScope("tt.audio.end");
    }
    // TODO(tcs): this runs in the last frame now, before anything is drawn
    public void OnQuit()
    {
        manager.prefManager.save(); manager.close();
        FrameHost.SaveReplay();
    }
}
