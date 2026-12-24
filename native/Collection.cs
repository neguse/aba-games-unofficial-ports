using Lub;

// 一覧に並べる作品。Vr は、XR で立体に見える作品。
record struct GameInfo(string Id, string Title, bool Vr);

// 作品を選ぶ一覧と、選んだ作品を載せるアプリ。
// 作品は games/<Id>/Entry.tcsb で、開いている間だけ毎 frame 宣言して動かす。
class Collection : IGame
{
    // 平らな作品の画面の大きさ
    const int GameWidth = 640;
    const int GameHeight = 480;
    static readonly Color Heading = Color.Hex(0x83D9FF);
    static readonly Color Body = Color.Hex(0xE5EEFB);
    static readonly Color Faint = Color.Hex(0x84ACC7);

    Canvas canvas = new Canvas { };
    SelectionGate gate = new SelectionGate { };
    // 開いている作品。null なら一覧を出している。
    GameInfo? game = null;
    int selected = 0;
    bool previousConfirm = false;
    bool previousReturn = false;
    bool previousExit = false;
    int previousDirection = 0;
    float repeat = 0;
    string error = "";
    // 全部の作品を順に開いて動かす試し (--smoke-all) で、1 つの作品を動かす frame 数。0 なら試しではない。
    int smokeFrames = 0;
    // 開いている作品を動かした frame 数
    int played = 0;

    public void Init()
    {
        // 作品は、宣言が途切れた次の frame に閉じる。閉じるときに、記録を書き、音を止める。
        App.Config(new ConfigOptions { Width = Canvas.Width, Height = Canvas.Height, ResourceSweepAfterFrames = 1 });
        var args = App.Args();
        for (int i = 0; i + 1 < args.Count; i += 2)
        {
            if (args[i] == "--smoke-all" && args[i + 1].ToIntOrNull() is { } frames)
            {
                smokeFrames = frames;
                Open(0);
            }
            else if (args[i] == "--game" && Catalog.Games.IndexOrNull(x => x.Id == args[i + 1]) is { } index)
                Open(index);
            else
                Refuse($"{args[i]} {args[i + 1]}");
        }
        if (args.Count % 2 != 0) Refuse(args[args.Count - 1]);
    }

    static void Refuse(string words)
    {
        Console.WriteLine($"Unknown option or game: {words}");
        App.Quit(2);
    }

    public void Frame(float dt)
    {
        var left = Xr.Input(XrHand.Left);
        var right = Xr.Input(XrHand.Right);
        bool goBack = Input.KeyDown(Key.F12)
            || Input.GamepadDown(0, InputPadButton.Back) && Input.GamepadDown(0, InputPadButton.Start)
            || left is { } l && l.Active && l.StickClick && right is { } r && r.Active && r.StickClick;
        bool confirm = Input.KeyDown(Key.Enter) || Input.KeyDown(Key.Space) || Input.GamepadDown(0, InputPadButton.South)
            || right is { } a && a.Active && (a.Primary || a.Trigger > 0.65f);
        bool exitMenu = Input.KeyDown(Key.Escape) || Input.GamepadDown(0, InputPadButton.East)
            || right is { } b && b.Active && b.Secondary;
        gate.Update(confirm || Input.MouseDown(), goBack, exitMenu);
        if (goBack && !previousReturn && gate.Armed()) Close();
        if (game is not { } opened)
            Menu(dt, left, confirm, exitMenu);
        else if (gate.Armed())
            Play(opened, dt);
        else
            WaitForRelease(opened);
        previousReturn = goBack;
        previousConfirm = confirm;
        previousExit = exitMenu;
    }

    void Open(int index)
    {
        selected = index;
        game = Catalog.Games[index];
        error = "";
        played = 0;
        gate.Reset();
        Console.WriteLine($"ABA_GAME_STARTED {Catalog.Games[index].Id}");
    }

    void Close()
    {
        if (game is not { } closed) return;
        Console.WriteLine($"ABA_GAME_STOPPED {closed.Id}");
        game = null;
        gate.Reset();
        if (smokeFrames == 0) return;
        if (error != "")
        {
            Console.WriteLine($"ABA_SMOKE_FAILED {error}");
            App.Quit(1);
        }
        else if (selected + 1 < Catalog.Games.Count)
            Open(selected + 1);
        else
        {
            Console.WriteLine("ABA_SMOKE_ALL_PASSED");
            App.Quit();
        }
    }

    static AppRef Use(GameInfo info) => App.Use(info.Id, $"games/{info.Id}/Entry.tcsb", "");

    void WaitForRelease(GameInfo info)
    {
        _ = Use(info);
        var screen = Canvas.Target("collection-screen", Canvas.Width, Canvas.Height);
        Canvas.Begin(screen);
        canvas.Text(info.Title, 60, 250, 36, Body);
        canvas.Text("Release the select button to begin", 60, 315, 24, Body);
        Gfx.EndPass();
        canvas.Present(screen, Canvas.Width, Canvas.Height);
    }

    void Play(GameInfo info, float dt)
    {
        var app = Use(info);
        // XR では、Vr の作品は眼に直に描く。平らな作品の絵はいつも GameWidth × GameHeight で、ほかは window と同じ大きさ。
        var (width, height) = Gfx.Size();
        if (!info.Vr)
        {
            width = GameWidth;
            height = GameHeight;
        }
        var screen = Canvas.Target("collection-game", width, height);
        var place = WindowRect.Of(width, height);
        var input = new StepInput { MouseAt = place.Inside(Input.MousePos()) };
        foreach (var e in Input.Events())
        {
            input.Events.Add(e switch
            {
                MouseDownEvent down => new MouseDownEvent(down.Button, place.Inside(down.Position)),
                MouseUpEvent up => new MouseUpEvent(up.Button, place.Inside(up.Position)),
                MouseMoveEvent move => new MouseMoveEvent(place.Inside(move.Position), move.Delta),
                _ => e,
            });
        }
        if (!App.Step(app, screen, dt, input))
        {
            error = WhyStopped(info, app);
            Close();
            return;
        }
        if (!info.Vr || !Xr.Active()) canvas.Present(screen, width, height);
        played++;
        if (smokeFrames > 0 && played >= smokeFrames) Close();
    }

    // 動かなくなった作品の、一覧に出す理由。作品が自分で終わったのなら "" (終わるときは Scene.End を呼ぶ)。
    static string WhyStopped(GameInfo info, AppRef app)
    {
        var errors = App.Status(app).BuildErrors;
        if (errors.Count > 0) return errors[0].Text;
        foreach (var field in Sys.Inspect(app, "Scene", 0, 64))
            if (field.Name == "Ended" && field.Text == "true")
                return "";
        return $"{info.Title} stopped on an error. The log says where.";
    }

    void Menu(float dt, XrInput? left, bool confirm, bool exitMenu)
    {
        // 作品が閉じ込めたままの mouse を放す。
        if (Input.MouseCaptured()) Input.CaptureMouse(false);
        Move(dt, left);
        if (gate.Armed() && confirm && !previousConfirm) Open(selected);
        if (Input.KeyPressed(Key.R)) canvas.Recenter();
        if (gate.Armed() && exitMenu && !previousExit) App.Quit();
        var pointer = WindowRect.Of(Canvas.Width, Canvas.Height).Inside(Input.MousePos());
        bool clicked = gate.Armed() && !Xr.Active() && Input.MousePressed();
        var screen = Canvas.Target("collection-screen", Canvas.Width, Canvas.Height);
        Canvas.Begin(screen);
        canvas.Text("ABA GAMES", 36, 22, 38, Heading);
        canvas.Text($"{Catalog.Games.Count} games / one collection", 38, 72, 20, Body);
        for (int i = 0; i < Catalog.Games.Count; i++)
        {
            var info = Catalog.Games[i];
            float x = 36 + i % 2 * 448;
            float y = 122 + i / 2 * 68;
            bool active = i == selected;
            Canvas.Rect(x, y, 436, 58, Color.Hex(active ? 0x16496A : 0x0D1D32));
            canvas.Text(info.Title, x + 16, y + 6, 24, active ? Color.White : Color.Hex(0xD3E0F1));
            canvas.Text(info.Vr ? "VR + Desktop" : "2D screen + Desktop", x + 17, y + 35, 13, Faint);
            if (clicked && pointer.X >= x && pointer.X < x + 436 && pointer.Y >= y && pointer.Y < y + 58) Open(i);
        }
        canvas.Text("Select: arrows / stick    Play: Enter / A / trigger", 38, 610, 18, Body);
        canvas.Text("Return: F12 / Back + Start / both VR stick clicks", 38, 639, 17, Body);
        canvas.Text("R: recenter panel    Esc / B: quit from this list", 38, 666, 16, Faint);
        if (error != "")
        {
            Canvas.Rect(22, 96, 916, 28, Color.Hex(0x762C35));
            canvas.Text(error.Slice(0, Math.Min(95, error.ByteCount())), 28, 98, 16, Body);
        }
        Gfx.EndPass();
        canvas.Present(screen, Canvas.Width, Canvas.Height);
    }

    // 矢印、stick、十字キーで選ぶ。押し続けると、少し待ってから続けて動く。
    void Move(float dt, XrInput? left)
    {
        float ax = Input.GamepadAxis(0, InputPadAxis.LeftX);
        float ay = Input.GamepadAxis(0, InputPadAxis.LeftY);
        var stick = left is { } hand ? hand.Stick : Vec2.Zero;
        int direction = 0;
        if (Input.KeyDown(Key.Up) || Input.GamepadDown(0, InputPadButton.DpadUp) || ay < -0.5f || stick.Y > 0.5f) direction = -2;
        if (Input.KeyDown(Key.Down) || Input.GamepadDown(0, InputPadButton.DpadDown) || ay > 0.5f || stick.Y < -0.5f) direction = 2;
        if (Input.KeyDown(Key.Left) || Input.GamepadDown(0, InputPadButton.DpadLeft) || ax < -0.5f || stick.X < -0.5f) direction = -1;
        if (Input.KeyDown(Key.Right) || Input.GamepadDown(0, InputPadButton.DpadRight) || ax > 0.5f || stick.X > 0.5f) direction = 1;
        repeat -= dt;
        if (direction != 0 && (direction != previousDirection || repeat <= 0))
        {
            selected = Math.Clamp(selected + direction, 0, Catalog.Games.Count - 1);
            repeat = direction != previousDirection ? 0.35f : 0.12f;
        }
        previousDirection = direction;
    }
}
