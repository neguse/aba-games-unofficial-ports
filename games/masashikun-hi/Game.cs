// Copyright (C) 2000 Kenta Cho. SPDX-License-Identifier: GPL-2.0-or-later
// TinyC# browser adaptation (2026-09-24, 2026-10-25, 2026-12-24).
using Lub;

// 1 歩の間のマウス。Motion は動いた長さ、Button は 1 が押した、2 が押し続けている、0 が離している。
record struct MoveInput(int Motion, int Button);

static class Game
{
    static float elapsed = 0;
    static int dx = 0;
    static int dy = 0;
    static int keyMove = 0;
    static bool buttonHeld = false;
    static bool pressPending = false;
    static bool scoresLoaded = false;
    // この frame に進めた歩ごとの入力。試験が読む。
    public static List<MoveInput> steps = [];

    public static void Init()
    {
        MasMain.initall();
        // 並びは起動のたびに違う。
        MasMath.Seed = Bits.OfFloat(Sys.Seconds());
    }

    // MasPanel が呼ぶ操作 (原作のメニューとマウスの代わり)。
    public static void Button(bool down)
    {
        if (down && !buttonHeld) pressPending = true;
        buttonHeld = down;
    }

    public static void Move(int x, int y)
    {
        if (!MasForm.hidden)
            return;
        dx += x;
        dy += y;
    }

    public static void Shift()
    {
        if (MasForm.hidden)
            keyMove += 768;
    }

    public static void Blur()
    {
        if (MasMain.mlspe > 0 && !MasScores.hscsf)
            Pause();
    }

    public static void Start(int n)
    {
        MasScores.hscsf = false;
        MasMain.sucf = n == 0;
        dx = 0;
        dy = 0;
        keyMove = 0;
        MasForm.mousebt = 0;
        buttonHeld = false;
        pressPending = false;
        if (n == 0)
            MasKak.initkaktitle();
        else if (n == 1)
            MasKak.initkak();
        else if (n == 2)
            MasTob.inittob();
        else if (n == 3)
            MasOok.initook();
        else if (n == 4)
            MasHng.inithng();
        else if (n == 5)
            MasGfi.initgfi();
        else
            MasTitle.inittitle();
    }

    public static void Pause()
    {
        if (MasScores.hscsf)
            return;
        if (MasMain.mlspe == -1)
            MasTitle.endpause();
        else
            MasTitle.startpause();
        dx = 0;
        dy = 0;
        keyMove = 0;
        MasForm.mousebt = 0;
        buttonHeld = false;
        pressPending = false;
    }

    public static void Frame(float dt)
    {
        foreach (var e in Input.Events())
        {
            if (e is KeyDownEvent down)
                MasPanel.OnKey(down.Key);
        }

        if (!scoresLoaded && GameSave.Ready("scores"))
        {
            scoresLoaded = true;
            if (GameSave.Load("scores") is { } scores)
                MasScores.Load(scores);
        }

        MasPanel.Update(dt);
        steps.Clear();
        if (!MasScores.hscsf)
        {
            elapsed += Math.Min(dt, 0.25f);
            if (elapsed >= 0.033f)
            {
                MasForm.mousemv = MasForm.hidden ? MasMath.Round(MasMath.Sqrt((float)dx * dx + (float)dy * dy)) + keyMove : 0;
                dx = 0;
                dy = 0;
                keyMove = 0;
                while (elapsed >= 0.033f && !MasScores.hscsf)
                {
                    elapsed -= 0.033f;
                    MasForm.mousebt = pressPending ? 1 : buttonHeld ? 2 : 0;
                    pressPending = false;
                    steps.Add(new MoveInput(MasForm.mousemv, MasForm.mousebt));
                    MasMain.moveall();
                    if (MasForm.mousebt == 1)
                        MasForm.mousebt = 2;
                    MasForm.mousemv = 0;
                }

                MasForm.spans.Clear();
                MasMain.putall();
            }
        }
        else
            elapsed = 0;
        MasForm.Frame();
    }

    public static void Quit()
    {
        MasScores.Save();
    }
}
