using Lub;

class Game : IGame
{
    // TODO(tcs): give frame a value
    public static GtgFrame frame;
    XrView desktop = new XrView(new TextureRef {  }, 0, 0, new Vec3 {  }, new Quat {  }, new Mat4 {  });
    bool profile = Args.Value("profile") == "1";
    public void Init()
    {
        frame = new GtgFrame { };
        frame.LoadContent();
        FrameHost.Load();
    }

    // TODO(tcs): read here what the engine told by calling: if (App.Quitting()) OnQuit();
    public void Frame(float dt)
        => DrawInput(dt, Xr.Input(XrHand.Left), Xr.Input(XrHand.Right), Xr.Focused());

    public void DrawInput(float dt, XrInput leftHand, XrInput rightHand, bool focused)
    {
        FrameHost.Begin();
        var leftOrNull = Xr.View(XrEye.Left, 0.05f, 100);
        var right = Xr.View(XrEye.Right, 0.05f, 100);
        bool immersive = Xr.Active();
        if (immersive)
        {
            if (leftOrNull == null || right == null) return;
            Pad.Read(leftHand, rightHand, frame.IsInGame() && frame.PauseTicks() >= 0);
        }
        else
        {
            var (width, height) = Gfx.Size();
            // TODO(tcs): this is no TinyC#: part of a value set
            desktop.Width = width; // TODO(tcs): this is no TinyC#: part of a value set
            desktop.Height = height;
            leftOrNull = desktop; right = null; focused = true;
            Pad.ReadDesktop();
        }
        var left = leftOrNull ?? throw new Exception("no left");
        if (focused)
        {
            if (profile) Profiler.BeginScope("gtg.update");
            frame.Advance(dt);
            if (profile) Profiler.EndScope("gtg.update");
        }
        GtgRender.Immersive = immersive;
        frame.Draw();
        // TODO(tcs): nothing shows that right is there
        GtgRender.Present(left, right ?? throw new Exception("no right"));
        FrameHost.End(focused);
    }

    // TODO(tcs): this runs in the last frame now, before anything is drawn
    public void OnQuit()
    {
        frame.SaveScores();
    }
}
