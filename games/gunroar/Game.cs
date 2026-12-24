using Lub;

static class Game
{
    public static GameManager manager = new GameManager { };
    // この frame の shader。
    public static ShaderRef shader = new ShaderRef(0);
    static float elapsed = 0;
    static int inputMask = 0;
    static int mouseX = 320;
    static int mouseY = 240;
    static int mouseButtons = 0;
    static bool scoresLoaded = false;
    // GameManager.loadLastReplay が立て、記録を読み終えたら下ろす。
    public static bool replayRequested = false;
    public static void Init()
    {
        manager.init();
        manager.start();
        // 起動するたびに違う種にする。
        manager.inGameState.rand.setSeed(Bits.OfFloat(Sys.Seconds()));
    }

    // マウスを動かすかクリックしたときだけ、pointer をマウスの位置に合わせる。
    // ボタンはマウスと pad の両方から取り、フレームの間に押して離したクリックも押したことにする。
    static void readPointer()
    {
        if (!GameInput.Focused())
        {
            mouseButtons = 0;
            return;
        }
        var delta = Input.MouseDelta();
        if (delta.X != 0 || delta.Y != 0 || Input.MousePressed(MouseButton.Left) || Input.MousePressed(MouseButton.Right))
        {
            mouseX = (int)Math.Clamp(GameInput.PointerX(), 0, 640);
            mouseY = (int)Math.Clamp(GameInput.PointerY(), 0, 480);
        }
        var pad = GameInput.Pad();
        mouseButtons = (Input.MouseDown(MouseButton.Left) || Input.MousePressed(MouseButton.Left) || pad.A() ? 1 : 0) | (Input.MouseDown(MouseButton.Right) || pad.Secondary ? 2 : 0);
    }

    static void applyInput()
    {
        manager.pad.state.dir = (inputMask & 15) | ((inputMask >> 8) & 15) | ((inputMask >> 12) & 15);
        manager.pad.state.button = inputMask & 48;
        manager.pad.pause = (inputMask & 64) != 0;
        manager.pad.escape = (inputMask & 128) != 0;
        manager.twinStick.state.left.x = ((inputMask & 2048) != 0 ? 1 : 0) - ((inputMask & 1024) != 0 ? 1 : 0);
        manager.twinStick.state.left.y = ((inputMask & 256) != 0 ? 1 : 0) - ((inputMask & 512) != 0 ? 1 : 0);
        manager.twinStick.state.right.x = ((inputMask & 32768) != 0 ? 1 : 0) - ((inputMask & 16384) != 0 ? 1 : 0);
        manager.twinStick.state.right.y = ((inputMask & 4096) != 0 ? 1 : 0) - ((inputMask & 8192) != 0 ? 1 : 0);
        manager.mouse.state.x = (mouseX - 320) * 26f / 640;
        manager.mouse.state.y = -(mouseY - 240) * 19.5f / 480;
        manager.mouse.state.button = mouseButtons;
    }

    public static void Frame(float dt)
    {
        inputMask = GameInput.Mask();
        readPointer();
        if (!scoresLoaded && GameSave.Ready("scores"))
        {
            scoresLoaded = true;
            if (GameSave.Load("scores") is { } scores)
            {
                manager.prefManager.load(scores);
                if (!manager.isInGame)
                    manager.titleManager.gameMode = manager.prefManager.prefData.gameMode;
            }
        }

        if (replayRequested && GameSave.Ready("replay"))
        {
            replayRequested = false;
            var replay = new ReplayData { };
            if (GameSave.Load("replay") is { } text && text != "" && !manager.isInGame && replay.loadData(text))
            {
                manager.inGameState.replayData = replay;
                manager.startTitle();
            }
        }

        elapsed = elapsed + (Math.Min(dt, 0.1f));
        while (elapsed >= manager.interval / 1000)
        {
            elapsed = elapsed - (manager.interval / 1000);
            applyInput();
            manager.slowdownRatio = 0;
            manager.move();
            if (manager.slowdownRatio > 1)
                manager.interval = manager.interval + ((Math.Min(manager.slowdownRatio, 1.75f) * 16 - manager.interval) * 0.1f);
            else
                manager.interval = manager.interval + ((16 - manager.interval) * 0.08f);
        }

        shader = Gfx.UseShader("gunroar", GameShaders.vertex, GameShaders.fragment);
        GameAudio.Update(dt);
        Gfx.BeginPass(new PassOptions { Target = Scene.Target, ClearColor = new Color(0, 0, 0) });
        manager.draw();
        Gfx.EndPass();
    }

    public static void Quit()
    {
        manager.prefManager.save();
    }
}
