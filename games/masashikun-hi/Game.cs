// Copyright (C) 2000 Kenta Cho. SPDX-License-Identifier: GPL-2.0-or-later
// TinyC# browser adaptation (2026-09-24, 2026-10-25).
using Lub;

class Game : IGame
{
    float elapsed = 0;
    static int dx = 0;
    static int dy = 0;
    static int keyMove = 0;
    static bool buttonHeld = false;
    static bool pressPending = false;
    bool scoresLoaded = false;
    // Runs before each move step, while that step's mouse input is still set; the browser test observes it here.
    // TODO(tcs): give beforeMove a value
    public static Action beforeMove;
    public void Init()
    {
        MasMain.initall();
        MasMath.Seed = Random.Shared.Next();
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

    public void Frame(float dt)
    {
        if (App.Quitting()) OnQuit();
        foreach (var e in Input.Events()) OnEvent(e);
        if (!scoresLoaded && GameSave.Ready("scores"))
        {
            scoresLoaded = true;
            if (GameSave.Load("scores") is { } scores)
                MasScores.Load(scores);
        }

        MasPanel.Update(dt);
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
                    if (beforeMove != null) beforeMove();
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

    // TODO(tcs): take the event apart with a switch over its kinds
    // TODO(tcs): an InputEvent is one of several record structs: switch (e) { case KeyDownEvent down: … }
    public void OnEvent(InputEvent e)
    {
        // TODO(tcs): Kind of InputEvent is gone
        // TODO(tcs): Key of InputEvent is gone
        if (e.Kind == EventKind.KeyDown)
            MasPanel.OnKey(e.Key);
    }

    // TODO(tcs): this runs in the last frame now, before anything is drawn
    public void OnQuit()
    {
        MasScores.Save();
    }
}
