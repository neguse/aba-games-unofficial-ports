// SPDX-License-Identifier: GPL-2.0-or-later
// TinyC# browser adaptation (2026-10-25, 2026-12-24): the original Windows menu and dialogs.
using Lub;
using Lubx;

// ボタンを押したときにすること。Start は競技の番号を取る。
enum PanelAction { Start, PauseResume, Records, CloseMenu, PreviousCategory, NextCategory, CloseRanking, AskClear, CancelClear, ClearRecords, PreviousLetter, NextLetter, AddLetter, RemoveLetter }

// 描いたボタンの場所と、押したときにすること。
record struct MasPanelHit(float X, float Y, float W, float H, PanelAction Action, int Value);

// 原作の Windows のメニューとダイアログの代わり (競技の選択、ポーズ、記録の表示、記録を出したときの名前の入力、記録の消去)。
// 960x720 の UI 座標で、ゲームの絵の上に描く (MasForm.Frame の pass の中)。
// キーボード、マウス、pad のどれでも操作できる。名前は pad でも 1 文字ずつ選んで入れられる。
static class MasPanel
{
    static readonly List<string> Events = ["Five-event competition", "Kakenukero Dougenzaka", "Super Tobibako", "Oooka Sabaki", "Hitonage", "Gyaku Fire"];
    // 競技 1 から 5 を始める key。
    static readonly List<Key> EventKeys = [Key.F5, Key.F6, Key.F7, Key.F8, Key.F9];
    static readonly List<string> Categories = ["Kakenukero Dougenzaka", "Super Tobibako", "Oooka Sabaki", "Hitonage", "Gyaku Fire", "Overall"];
    static readonly List<string> Help = [
        "All five events. Click through each event's instructions.",
        "Move to build speed. Click to jump and run down the hill.",
        "Run, click at the arrow, build speed in the air, then click twice.",
        "Build strength, then click to pull the person toward your arrow.",
        "Move to spin. Hold the button to aim, then release to throw.",
        "Build speed. Click as the trampoline stretches to bounce higher."
    ];
    const string Alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789 -_.";
    const string Lower = "abcdefghijklmnopqrstuvwxyz";
    const string Upper = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
    static readonly List<Key> LetterKeys = [
        Key.A, Key.B, Key.C, Key.D, Key.E, Key.F, Key.G, Key.H, Key.I, Key.J, Key.K, Key.L, Key.M,
        Key.N, Key.O, Key.P, Key.Q, Key.R, Key.S, Key.T, Key.U, Key.V, Key.W, Key.X, Key.Y, Key.Z
    ];
    const string FontPath = "fonts/panel.ttf";

    static readonly List<MasPanelHit> hits = [];
    static PadInput previous = new PadInput { };
    static bool previousAction = false;
    static bool suppressButton = false;
    static bool confirmClear = false;
    static bool wasFocused = true;
    static int selected = 0;
    static int category = 0;
    static int letter = 0;
    static int pendingRank = 0;
    static bool menuOpen = true;
    static bool rankingOpen = false;
    static string playerName = "";
    static string rankingTitle = "";
    static List<string> rankingRows = [];
    // 名前の入力は KeyDown の event の key を届いた順に読む (1 frame に同じ key や複数の key が来ても落とさず、順番も保つ)。
    // OnKey が typed に溜め、Update が keys と入れ替えて読む。
    static List<Key> typed = [];
    static List<Key> keys = [];
    static Text text = new Text { Key = "mas_panel_text", Path = FontPath, Px = 26, AtlasSize = 512 };
    static SpriteBatch batch = new SpriteBatch { Key = "mas_panel", LogicalW = 960, LogicalH = 720 };
    static bool fontLoaded = false;

    static bool Visible()
    {
        return menuOpen || rankingOpen;
    }

    // ゲームの中でマウスを閉じ込める (競技の最中だけ)。
    static bool CaptureRequested()
    {
        return MasForm.hidden && MasMain.mlspe > 0 && !menuOpen && !rankingOpen;
    }

    // MasScores が記録を見せるときに呼ぶ。rank が 0 でなければ、その順位の名前を入れてもらう。
    public static void OnRanking(string title, int rank, string rows)
    {
        rankingTitle = title;
        pendingRank = rank;
        List<string> lines = MasText.Split(rows, "\n");
        rankingRows = [];
        for (int i = 0; i < 3; i++)
            rankingRows.Add(lines.Count > i ? lines[i].Replace("\t", " ") : "");
        rankingOpen = true;
        confirmClear = false;
        playerName = "";
        previousAction = false;
        suppressButton = true;
        Game.Button(false);
    }

    static void Start(int n)
    {
        if (rankingOpen || n < 0 || n > 6)
            return;
        selected = Math.Min(n, 5);
        menuOpen = false;
        previousAction = false;
        suppressButton = true;
        Game.Button(false);
        Game.Start(n);
    }

    static void Pause()
    {
        if (rankingOpen)
            return;
        Game.Button(false);
        Game.Pause();
        previousAction = false;
        if (MasMain.mlspe == -1)
            menuOpen = false;
    }

    static void ShowMenu()
    {
        if (rankingOpen)
            return;
        if (MasMain.mlspe > 0)
        {
            Game.Button(false);
            Game.Pause();
        }
        menuOpen = true;
        previousAction = false;
        suppressButton = true;
    }

    static void ShowRanking(int n)
    {
        if (pendingRank != 0)
            return;
        category = Math.Clamp(n, 0, 5);
        if (MasMain.mlspe > 0 && !rankingOpen)
            Game.Pause();
        Game.Button(false);
        MasScores.ShowCategory(category);
        suppressButton = true;
    }

    static void ClearRecords()
    {
        MasScores.Clear();
        MasScores.Save();
        MasScores.ShowCategory(category);
        confirmClear = false;
    }

    static void AppendText(string s)
    {
        if (!rankingOpen || pendingRank == 0)
            return;
        string value = ($"{playerName}{s}").Replace("\t", " ").Replace("\n", " ").Replace("\r", " ");
        playerName = value.Chars().Take(40).Join("");
    }

    static void RemoveLetter()
    {
        if (playerName != "")
            playerName = playerName.Slice(0, playerName.PreviousAt(playerName.ByteCount()));
    }

    static void PreviousLetter()
    {
        letter = (letter + Alphabet.ByteCount() - 1) % Alphabet.ByteCount();
    }

    static void NextLetter()
    {
        letter = (letter + 1) % Alphabet.ByteCount();
    }

    static void CloseRanking()
    {
        if (!rankingOpen)
            return;
        if (pendingRank != 0)
            MasScores.Accept(playerName);
        pendingRank = 0;
        rankingOpen = false;
        confirmClear = false;
        suppressButton = true;
    }

    static bool Rising(bool current, bool old)
    {
        return current && !old;
    }

    static bool Pressed(Key key)
    {
        return Input.KeyPressed(key);
    }

    public static void OnKey(Key key)
    {
        typed.Add(key);
    }

    // key が名前に入る文字なら、その文字 (US 配列)。
    static string? Typed(Key key, bool shift)
    {
        if (LetterKeys.IndexOrNull(k => k == key) is { } n)
            return (shift ? Upper : Lower).Slice(n, 1);
        return key switch
        {
            Key.Digit0 => "0",
            Key.Digit1 => "1",
            Key.Digit2 => "2",
            Key.Digit3 => "3",
            Key.Digit4 => "4",
            Key.Digit5 => "5",
            Key.Digit6 => "6",
            Key.Digit7 => "7",
            Key.Digit8 => "8",
            Key.Digit9 => "9",
            Key.Space => " ",
            Key.Minus => "-",
            Key.Comma => ",",
            Key.Period => ".",
            Key.Slash => "/",
            _ => null,
        };
    }

    static void Run(PanelAction action, int value)
    {
        switch (action)
        {
            case PanelAction.Start:
                Start(value);
                break;
            case PanelAction.PauseResume:
                menuOpen = false;
                Pause();
                break;
            case PanelAction.Records:
                ShowRanking(category);
                break;
            case PanelAction.CloseMenu:
                menuOpen = false;
                break;
            case PanelAction.PreviousCategory:
                ShowRanking((category + 5) % 6);
                break;
            case PanelAction.NextCategory:
                ShowRanking((category + 1) % 6);
                break;
            case PanelAction.CloseRanking:
                CloseRanking();
                break;
            case PanelAction.AskClear:
                confirmClear = true;
                break;
            case PanelAction.CancelClear:
                confirmClear = false;
                break;
            case PanelAction.ClearRecords:
                ClearRecords();
                break;
            case PanelAction.PreviousLetter:
                PreviousLetter();
                break;
            case PanelAction.NextLetter:
                NextLetter();
                break;
            case PanelAction.AddLetter:
                AppendText(Alphabet.Slice(letter, 1));
                break;
            case PanelAction.RemoveLetter:
                RemoveLetter();
                break;
        }
    }

    static void HandlePointer()
    {
        if (!Visible() || !Input.MousePressed(MouseButton.Left))
            return;
        float x = GameInput.PointerX() * 1.5f;
        float y = GameInput.PointerY() * 1.5f;
        foreach (var hit in hits)
            if (x >= hit.X && x < hit.X + hit.W && y >= hit.Y && y < hit.Y + hit.H)
            {
                Run(hit.Action, hit.Value);
                return;
            }
    }

    public static void Update(float dt)
    {
        var read = keys;
        keys = typed;
        typed = read;
        typed.Clear();
        bool focused = GameInput.Focused();
        if (wasFocused && !focused)
        {
            Game.Button(false);
            Game.Blur();
        }
        wasFocused = focused;
        bool capture = focused && CaptureRequested();
        if (capture != Input.MouseCaptured())
            Input.CaptureMouse(capture);
        if (!focused)
        {
            previous = new PadInput { };
            previousAction = false;
            suppressButton = true;
            return;
        }
        HandlePointer();
        var pad = GameInput.Pad();
        bool up = Rising((pad.LeftMask() & 1) != 0, (previous.LeftMask() & 1) != 0) || Pressed(Key.Up);
        bool down = Rising((pad.LeftMask() & 2) != 0, (previous.LeftMask() & 2) != 0) || Pressed(Key.Down);
        bool left = Rising((pad.LeftMask() & 4) != 0, (previous.LeftMask() & 4) != 0) || Pressed(Key.Left);
        bool right = Rising((pad.LeftMask() & 8) != 0, (previous.LeftMask() & 8) != 0) || Pressed(Key.Right);
        bool accept = Pressed(Key.Enter) || Rising(pad.Primary, previous.Primary);
        bool back = Pressed(Key.Escape) || Rising(pad.Back, previous.Back) || Rising(pad.Secondary, previous.Secondary);
        bool pause = Pressed(Key.F3) || Rising(pad.Start, previous.Start);
        if (rankingOpen)
        {
            if (confirmClear)
            {
                if (accept)
                    ClearRecords();
                else if (back)
                    confirmClear = false;
            }
            else if (pendingRank != 0)
            {
                bool shift = Input.KeyDown(Key.LeftShift) || Input.KeyDown(Key.RightShift);
                foreach (var key in keys)
                {
                    if (Typed(key, shift) is { } s)
                        AppendText(s);
                }
                if (Pressed(Key.Backspace) || Rising(pad.West, previous.West))
                    RemoveLetter();
                if (left || up)
                    PreviousLetter();
                if (right || down)
                    NextLetter();
                if (Rising(pad.Primary, previous.Primary))
                    AppendText(Alphabet.Slice(letter, 1));
                if (Pressed(Key.Enter) || pause || back)
                    CloseRanking();
            }
            else
            {
                if (left || up)
                    ShowRanking((category + 5) % 6);
                if (right || down)
                    ShowRanking((category + 1) % 6);
                if (Pressed(Key.Delete) || Rising(pad.North, previous.North))
                    confirmClear = true;
                if (accept || back || pause)
                    CloseRanking();
            }
        }
        else
        {
            if (Pressed(Key.F2))
                Start(0);
            for (int n = 0; n < EventKeys.Count; n++)
            {
                if (Pressed(EventKeys[n]))
                    Start(n + 1);
            }
            if (Pressed(Key.F10))
                ShowRanking(category);
            if (Pressed(Key.F11))
                Start(6);
            if (Pressed(Key.F4))
            {
                if (menuOpen)
                    menuOpen = false;
                else
                    ShowMenu();
            }
            if (pause)
                Pause();
            if (menuOpen)
            {
                if (up)
                    selected = (selected + 5) % 6;
                if (down)
                    selected = (selected + 1) % 6;
                if (accept)
                    Start(selected);
                if (Rising(pad.West, previous.West))
                    ShowRanking(category);
                if (back)
                    menuOpen = false;
            }
            else if (back && MasMain.mlspe > 0)
            {
                Game.Button(false);
                Game.Blur();
                previousAction = false;
                suppressButton = true;
            }
            else if (back && MasMain.mlspe <= 0)
                ShowMenu();

            if (!menuOpen && !rankingOpen)
                Play(dt, pad);
        }
        previous = pad;
    }

    // 競技の最中のボタン、マウスの移動量、Shift。
    static void Play(float dt, PadInput pad)
    {
        bool action = Input.MouseDown(MouseButton.Left) || Input.KeyDown(Key.Space) || pad.Primary || pad.RightTrigger > 0.35f;
        bool quickPress = Input.MousePressed(MouseButton.Left) || Pressed(Key.Space);
        bool blocked = suppressButton;
        if (suppressButton)
        {
            if (!action && !quickPress)
                suppressButton = false;
            action = false;
        }
        if (!blocked && quickPress && !action && !previousAction)
        {
            if (MasMain.mlspe == -1)
                Pause();
            else
            {
                Game.Button(true);
                Game.Button(false);
            }
        }
        if (action != previousAction)
        {
            if (action && MasMain.mlspe == -1)
                Pause();
            else
                Game.Button(action);
            previousAction = action;
        }
        if (MasForm.hidden && MasMain.mlspe > 0)
        {
            var delta = GameInput.PointerMoved();
            var dx = delta.X;
            var dy = delta.Y;
            dx += (pad.LeftX + pad.RightX) * 800 * Math.Clamp(dt, 0, 0.25f);
            dy -= (pad.LeftY + pad.RightY) * 800 * Math.Clamp(dt, 0, 0.25f);
            if (dx != 0 || dy != 0)
                Game.Move((int)Math.Round(dx), (int)Math.Round(dy));
            if (Pressed(Key.LeftShift) || Pressed(Key.RightShift) || Rising(pad.LeftShoulder, previous.LeftShoulder) || Rising(pad.RightShoulder, previous.RightShoulder) || Rising(pad.West, previous.West))
                Game.Shift();
        }
    }

    // ------------------------------------------------------------------ draw

    // rgb は 0xRRGGBB。
    static Color Rgba(int rgb, float alpha)
    {
        return new Color(((rgb >> 16) & 255) / 255f, ((rgb >> 8) & 255) / 255f, (rgb & 255) / 255f, alpha);
    }

    static void Rect(float x, float y, float w, float h, int rgb, float alpha)
    {
        batch.Rect(x, y, w, h, Rgba(rgb, alpha));
    }

    // (x, y) は文字の左上。
    static void Label(string s, float x, float y, float size, int rgb)
    {
        float scale = size / text.Px;
        text.Draw(batch, s, x, y + text.Ascent() * scale, Rgba(rgb, 1), scale);
    }

    static void Button(string label, float x, float y, float w, PanelAction action, bool active, int value = 0)
    {
        Rect(x, y, w, 36, active ? 0x365C87 : 0x253345, 1);
        Label(label, x + 10, y + 8, 17, 0xF0F5FF);
        hits.Add(new MasPanelHit(x, y, w, 36, action, value));
    }

    public static void Draw()
    {
        hits.Clear();
        if (!fontLoaded)
            fontLoaded = Io.LoadBytes(FontPath).Data != null;
        if (!fontLoaded)
            return;
        batch.Begin();
        if (!Visible())
        {
            Rect(0, 678, 960, 42, 0x0B1422, 0.91f);
            Label("F2 / F5-F9: events   F3: pause   F4: menu   F10: records", 18, 689, 17, 0xDBE5F5);
        }
        else
        {
            Rect(0, 0, 960, 720, 0x050B15, 0.85f);
            Rect(105, 48, 750, 623, 0x122033, 1);
            if (rankingOpen)
                DrawRanking();
            else
                DrawMenu();
        }
        batch.Flush();
    }

    static void DrawRanking()
    {
        Label(rankingTitle, 135, 76, 26, 0xFFFFFF);
        for (int i = 0; i < rankingRows.Count; i++)
            Label($"{i + 1}.  {rankingRows[i]}", 145, 144 + i * 45, 21, 0xDDEBFF);
        if (confirmClear)
        {
            Label("Clear every record in all six categories?", 135, 328, 21, 0xFFCA93);
            Button("Clear all records", 135, 386, 275, PanelAction.ClearRecords, false);
            Button("Cancel", 450, 386, 275, PanelAction.CancelClear, false);
            Label("Enter / A: clear    Esc / B: cancel", 135, 457, 18, 0xB8CBE4);
        }
        else if (pendingRank != 0)
        {
            string next = Alphabet.Slice(letter, 1);
            Label("New record! Enter your name (up to 40 characters)", 135, 310, 19, 0xFFDC85);
            Rect(135, 348, 685, 48, 0x071322, 1);
            Label($"{playerName}_", 149, 360, 23, 0xFFFFFF);
            Label("Keyboard: type, Backspace to edit, Enter to save", 135, 418, 18, 0xC0D4EA);
            Label("Controller: arrows choose, A adds, X deletes, Start saves", 135, 451, 17, 0xC0D4EA);
            Button("<", 135, 491, 55, PanelAction.PreviousLetter, false);
            Button($"Add {(next == " " ? "SPACE" : next)}", 205, 491, 180, PanelAction.AddLetter, false);
            Button(">", 400, 491, 55, PanelAction.NextLetter, false);
            Button("Backspace", 470, 491, 160, PanelAction.RemoveLetter, false);
            Button("Save record", 135, 572, 275, PanelAction.CloseRanking, true);
        }
        else
        {
            Label($"Category: {Categories[category]}", 135, 319, 23, 0xCDE4FF);
            Button("Previous", 135, 364, 220, PanelAction.PreviousCategory, false);
            Button("Next", 380, 364, 220, PanelAction.NextCategory, false);
            Button("Close", 135, 464, 220, PanelAction.CloseRanking, true);
            Button("Clear all records", 380, 464, 270, PanelAction.AskClear, false);
            Label("Arrows: category   Enter / A: close   Delete / Y: clear", 135, 550, 18, 0xB8CBE4);
        }
    }

    static void DrawMenu()
    {
        Label("Masashikun Hi!", 135, 72, 29, 0xFFFFFF);
        Label("Choose an event with arrows + Enter / A, or click", 135, 117, 18, 0xC3D7F2);
        for (int i = 0; i < Events.Count; i++)
        {
            Button($"{(i == 0 ? "F2" : $"F{i + 4}")}  {Events[i]}", 135, 157 + i * 44, 675, PanelAction.Start, selected == i, i);
        }
        Button("F3  Pause / resume", 135, 445, 320, PanelAction.PauseResume, false);
        Button("F10  Records", 475, 445, 335, PanelAction.Records, false);
        Button("F11  Title", 135, 491, 320, PanelAction.Start, false, 6);
        Button("F4  Close menu", 475, 491, 335, PanelAction.CloseMenu, false);
        Label("Move mouse / sticks to build power; click / Space / A acts", 135, 554, 18, 0xC3D7F2);
        Label("Tap Shift / shoulder buttons to add movement. Esc pauses", 135, 585, 18, 0xC3D7F2);
        Label(Help[selected], 135, 624, 15, 0x95ADCF);
    }
}
