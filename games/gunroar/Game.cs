using Lub;

class Game : IGame
{
    // TODO(tcs): give manager a value
    public static GameManager manager;
    // TODO(tcs): give shader a value
    public static ShaderRef shader;
    string shaderSource = "";
    float elapsed = 0;
    int inputMask = 0;
    int mouseX = 320;
    int mouseY = 240;
    int mouseButtons = 0;
    bool scoresLoaded = false;
    // GameManager.loadLastReplay が立て、記録を読み終えたら下ろす。
    public static bool replayRequested = false;
    public void Init()
    {
        manager = new GameManager { };
        manager.init();
        manager.start();
        manager.inGameState.rand.setSeed(Random.Shared.Next());
    }

    // マウスを動かすかクリックしたときだけ、pointer をマウスの位置に合わせる。
    // ボタンはマウスと pad の両方から取り、フレームの間に押して離したクリックも押したことにする。
    void readPointer()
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

    public void applyInput()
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

    public void Frame(float dt)
    {
        if (App.Quitting()) OnQuit();
        inputMask = GameInput.Mask();
        readPointer();
        if (!scoresLoaded && GameSave.Ready("scores"))
        {
            scoresLoaded = true;
            if (GameSave.Load("scores") is { } scores)
            {
                manager.prefManager.load(scores);
                if (manager.state == manager.titleState)
                    manager.titleManager.gameMode = manager.prefManager.prefData.gameMode;
            }
        }

        if (replayRequested && GameSave.Ready("replay"))
        {
            replayRequested = false;
            string? textOrNull = GameSave.Load("replay");
            ReplayData replay = new ReplayData { };
            if (textOrNull is { } text && text != "" && manager.state == manager.titleState && replay.loadData(text))
            {
                // TODO(tcs): replayData is a method now: set it with a method of its own
                manager.inGameState.replayData() = replay;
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

        string source = $"{GameShaders.vertex}{GameShaders.fragment}";
        // TODO(tcs): Version of ShaderRef is gone
        shader = Gfx.UseShader("gunroar", GameShaders.vertex, GameShaders.fragment);
        shaderSource = source;
        GameAudio.Update(dt);
        if (shader == null)
            return;
        Gfx.BeginPass(new PassOptions { Target = Scene.Target, ClearColor = new Color(0, 0, 0) });
        manager.draw();
        Gfx.EndPass();
    }

    // TODO(tcs): this runs in the last frame now, before anything is drawn
    public void OnQuit()
    {
        manager.prefManager.save();
        manager.close();
    }
}
