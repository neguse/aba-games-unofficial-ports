using Lub;
using Lubx;

static class Game
{
    public static GameManager manager = new GameManager { };
    public static string savedReplay = "";
    static bool wasImmersive = false;
    public static void Init()
    {
        manager.init_0();
        manager.start();
        // 起動してからの時間は毎回違うので、起動ごとに違う流れになる (--fixed-dt なら毎回 0 で、同じ流れになる)。
        manager.rand.setSeed(Bits.OfFloat(Sys.Seconds()));
    }

    public static ShaderRef? Shader() => Assets.Shader("tt-xr", "mesh.vs.slang", "mesh.fs.slang");

    public static void Frame(float dt)
        => DrawInput(dt, Xr.Input(XrHand.Left), Xr.Input(XrHand.Right), Xr.Focused());

    public static void DrawInput(float dt, XrInput? leftInput, XrInput? rightInput, bool focused)
    {
        Profiler.BeginScope("tt.audio.begin");
        FrameHost.Begin();
        Profiler.EndScope("tt.audio.begin");
        XrView? left = null;
        XrView? right = null;
        bool immersive = Xr.Active();
        if (immersive)
        {
            left = Xr.View(XrEye.Left, 0.05f, 500);
            right = Xr.View(XrEye.Right, 0.05f, 500);
            if (left == null || right == null) return;
            FrameControls.Read(manager, leftInput, rightInput);
            if (!wasImmersive) TtRender.Recenter();
        }
        else
        {
            focused = true;
            FrameControls.ReadDesktop(manager);
        }

        wasImmersive = immersive;
        bool wasTitle = !manager.inGame;
        Profiler.BeginScope("tt.update");
        if (focused)
            manager.Advance(dt);
        if (wasTitle && manager.inGame) TtRender.Recenter();
        Profiler.EndScope("tt.update");
        if (Shader() is not { } shader) return;
        Profiler.BeginScope("tt.geometry");
        TtRender.Begin();
        if (immersive)
        {
            var state = manager.state();
            state.draw(Transform.Identity(), null, GlBlend.SrcAlphaOne, GfxCull.None, 1);
            TtRender.Hud = true;
            state.drawFront(Transform.Ortho(), null, GlBlend.SrcAlphaOne, GfxCull.None, 1);
        }
        else manager.draw();
        Profiler.EndScope("tt.geometry");
        Profiler.BeginScope("tt.submit");
        TtRender.Present(shader, manager.ship, left, right);
        Profiler.EndScope("tt.submit");
        Profiler.BeginScope("tt.audio.end");
        FrameHost.End(focused, dt);
        Profiler.EndScope("tt.audio.end");
    }

    public static void Quit()
    {
        manager.prefManager.save();
        manager.close();
        FrameHost.SaveReplay();
    }
}
