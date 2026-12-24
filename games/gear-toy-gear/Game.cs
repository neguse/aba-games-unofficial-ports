using Lub;

static class Game
{
    public static GtgFrame frame = new GtgFrame { };
    public static void Init()
    {
        frame.LoadContent();
        FrameHost.Load();
    }

    public static void Frame(float dt)
        => DrawInput(dt, Xr.Input(XrHand.Left), Xr.Input(XrHand.Right), Xr.Focused());

    public static void DrawInput(float dt, XrInput? leftHand, XrInput? rightHand, bool focused)
    {
        FrameHost.Begin();
        XrView? left = null;
        XrView? right = null;
        bool immersive = Xr.Active();
        if (immersive)
        {
            left = Xr.View(XrEye.Left, 0.05f, 100);
            right = Xr.View(XrEye.Right, 0.05f, 100);
            if (left == null || right == null) return;
            Pad.Read(leftHand, rightHand, frame.IsInGame() && frame.PauseTicks() >= 0);
        }
        else
        {
            focused = true;
            Pad.ReadDesktop();
        }
        if (focused)
        {
            Profiler.BeginScope("gtg.update");
            frame.Advance(dt);
            Profiler.EndScope("gtg.update");
        }
        GtgRender.Immersive = immersive;
        frame.Draw();
        GtgRender.Present(left, right);
        FrameHost.End(focused);
    }

    public static void Quit()
    {
        frame.SaveScores();
    }
}
