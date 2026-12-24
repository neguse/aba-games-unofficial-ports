using Lub;
// Copyright 2005 Kenta Cho. Some rights reserved.

class GameManager
{
    public float interval = 16;
    public float slowdownRatio = 0;
    public static float shipTurnSpeed = 1;
    public static bool shipReverseFire = false;
    public RecordablePad pad = new RecordablePad { };
    public RecordableTwinStick twinStick = new RecordableTwinStick { };
    public RecordableMouse mouse = new RecordableMouse { };
    public RecordableMouseAndPad mouseAndPad = new RecordableMouseAndPad { };
    public PrefManager prefManager = new PrefManager { };
    public GrScreen screen = new GrScreen { };
    public Field field = new Field { };
    public Ship ship = new Ship { };
    public ShotPool shots = new ShotPool { };
    public BulletPool bullets = new BulletPool { };
    public EnemyPool enemies = new EnemyPool { };
    public SparkPool sparks = new SparkPool { };
    public SmokePool smokes = new SmokePool { };
    public FragmentPool fragments = new FragmentPool { };
    public SparkFragmentPool sparkFragments = new SparkFragmentPool { };
    public WakePool wakes = new WakePool { };
    public CrystalPool crystals = new CrystalPool { };
    public NumIndicatorPool numIndicators = new NumIndicatorPool { };
    public StageManager stageManager = new StageManager { };
    public TitleManager titleManager = new TitleManager { };
    public ScoreReel scoreReel = new ScoreReel { };
    public TitleState titleState = new TitleState { };
    public InGameState inGameState = new InGameState { };
    // 遊んでいるか。false なら題の画面。
    public bool isInGame = false;
    public bool escPressed = false;
    public void init()
    {
        Letter.init();
        Shot.init();
        Fragment.init();
        SparkFragment.init();
        field.init();
        scoreReel.init();
        sparks.init(120);
        wakes.init(100);
        smokes.init(200);
        fragments.init(60);
        sparkFragments.init(40);
        crystals.init(80);
        numIndicators.init(50);
        bullets.init(240);
        enemies.init(40);
        shots.init(50);
        titleManager.init();
    }

    GameState state()
    {
        if (isInGame)
            return inGameState;
        return titleState;
    }

    public void start()
    {
        loadLastReplay();
        startTitle();
    }

    public void startTitle(bool fromGameover = false)
    {
        if (fromGameover)
            saveLastReplay();
        titleState.replayData = inGameState.replayData;
        isInGame = false;
        startState();
    }

    public void startInGame(int gameMode)
    {
        isInGame = true;
        inGameState.gameMode = gameMode;
        startState();
    }

    public void startState()
    {
        state().start();
    }

    public void saveErrorReplay()
    {
        if (isInGame)
            inGameState.saveReplay("error.rpl");
    }

    public void saveLastReplay()
    {
        if (inGameState.replayData != null)
            inGameState.saveReplay("last.rpl");
    }

    public void loadLastReplay()
    {
        inGameState.resetReplay();
        Game.replayRequested = true;
    }

    public void initInterval()
    {
        interval = 16;
    }

    public void addSlowdownRatio(float sr)
    {
        slowdownRatio = slowdownRatio + (sr);
    }

    public void move()
    {
        if (pad.escape)
        {
            if (!escPressed)
            {
                escPressed = true;
                if (isInGame)
                {
                    startTitle();
                }
                else
                {
                    return;
                }

                return;
            }
        }
        else
        {
            escPressed = false;
        }

        state().move();
    }

    public void draw()
    {
        state().draw(screen.eye());
        List<float> model = screen.eye();
        field.drawSideWalls(model);
        state().drawFront(model);
        state().drawOrtho(Transform.Ortho());
    }
}

interface GameState
{
    void start();
    void move();
    void draw(List<float> model);
    void drawLuminous(List<float> model);
    void drawFront(List<float> model);
    void drawOrtho(List<float> model);
}

class InGameState : GameState
{
    // 今の、または最後の遊びの記録。まだ無ければ null。
    public ReplayData? replayData = null;
    public static int GAME_MODE_NUM = 4;
    public static List<string> gameModeText = [
        "NORMAL",
        "TWIN STICK",
        "DOUBLE PLAY",
        "MOUSE"
    ];
    public bool isGameOver = false;
    public const float SCORE_REEL_SIZE_DEFAULT = 0.5f;
    public const float SCORE_REEL_SIZE_SMALL = 0.01f;
    public GunroarRand rand = new GunroarRand { };
    public int left = 0;
    public int time = 0;
    public int gameOverCnt = 0;
    public bool btnPressed = false;
    public int pauseCnt = 0;
    public bool pausePressed = false;
    public float scoreReelSize = SCORE_REEL_SIZE_DEFAULT;
    public int gameMode = 0;
    public void start()
    {
        var ship = Game.manager.ship;
        var pad = Game.manager.pad;
        var twinStick = Game.manager.twinStick;
        var mouseAndPad = Game.manager.mouseAndPad;
        var prefManager = Game.manager.prefManager;
        ship.unsetReplayMode();
        var data = new ReplayData { };
        replayData = data;
        prefManager.prefData.recordGameMode(gameMode);
        prefManager.save();
        switch (gameMode)
        {
            case InGameStateGameMode.NORMAL:
            {
                RecordablePad rp = pad;
                rp.startRecord();
                data.padInputRecord = rp.inputRecord;
                break;
            }

            case InGameStateGameMode.TWIN_STICK or InGameStateGameMode.DOUBLE_PLAY:
            {
                RecordableTwinStick rts = twinStick;
                rts.startRecord();
                data.twinStickInputRecord = rts.inputRecord;
                break;
            }

            case InGameStateGameMode.MOUSE:
            {
                mouseAndPad.startRecord();
                data.mouseAndPadInputRecord = mouseAndPad.inputRecord;
                break;
            }
            default:
                break;
        }

        data.seed = rand.nextInt32();
        data.shipTurnSpeed = GameManager.shipTurnSpeed;
        data.shipReverseFire = GameManager.shipReverseFire;
        data.gameMode = gameMode;
        SoundManager.enableBgm();
        SoundManager.enableSe();
        startInGame(data.seed);
    }

    public void startInGame(int seed)
    {
        var field = Game.manager.field;
        var ship = Game.manager.ship;
        var screen = Game.manager.screen;
        var stageManager = Game.manager.stageManager;
        clearAll();
        field.setRandSeed(seed);
        EnemyState.setRandSeed(seed);
        EnemySpec.setRandSeed(seed);
        Turret.setRandSeed(seed);
        Spark.setRandSeed(seed);
        Smoke.setRandSeed(seed);
        Fragment.setRandSeed(seed);
        SparkFragment.setRandSeed(seed);
        GrScreen.setRandSeed(seed);
        BaseShape.setRandSeed(seed);
        ship.setRandSeed(seed);
        Shot.setRandSeed(seed);
        stageManager.setRandSeed(seed);
        NumReel.setRandSeed(seed);
        NumIndicator.setRandSeed(seed);
        SoundManager.setRandSeed(seed);
        stageManager.start(1);
        field.start();
        ship.start(gameMode);
        initGameState();
        screen.setScreenShake(0, 0);
        gameOverCnt = 0;
        pauseCnt = 0;
        scoreReelSize = SCORE_REEL_SIZE_DEFAULT;
        isGameOver = false;
        SoundManager.playBgm();
    }

    public void initGameState()
    {
        var scoreReel = Game.manager.scoreReel;
        time = 0;
        left = 2;
        scoreReel.clear(9);
        NumIndicator.initTargetY();
    }

    public void move()
    {
        var pad = Game.manager.pad;
        var mouse = Game.manager.mouse;
        var gameManager = Game.manager;
        if (pad.pause)
        {
            if (!pausePressed)
            {
                if ((pauseCnt <= 0) && (!isGameOver))
                    pauseCnt = 1;
                else
                    pauseCnt = 0;
            }

            pausePressed = true;
        }
        else
        {
            pausePressed = false;
        }

        if (pauseCnt > 0)
        {
            pauseCnt++;
            return;
        }

        moveInGame();
        if (isGameOver)
        {
            gameOverCnt++;
            PadState input = pad.getState(false);
            MouseState mouseInput = mouse.getState(false);
            if (((input.button & PadStateButton.A) != 0) || ((gameMode == InGameStateGameMode.MOUSE) && ((mouseInput.button & MouseStateButton.LEFT) != 0)))
            {
                if ((gameOverCnt > 60) && (!btnPressed))
                    gameManager.startTitle(true);
                btnPressed = true;
            }
            else
            {
                btnPressed = false;
            }

            if (gameOverCnt == 120)
            {
                SoundManager.fadeBgm();
                SoundManager.disableBgm();
            }

            if (gameOverCnt > 1200)
                gameManager.startTitle(true);
        }
    }

    public void moveInGame()
    {
        var field = Game.manager.field;
        var ship = Game.manager.ship;
        var sparks = Game.manager.sparks;
        var smokes = Game.manager.smokes;
        var fragments = Game.manager.fragments;
        var wakes = Game.manager.wakes;
        var screen = Game.manager.screen;
        var shots = Game.manager.shots;
        var enemies = Game.manager.enemies;
        var stageManager = Game.manager.stageManager;
        var bullets = Game.manager.bullets;
        var numIndicators = Game.manager.numIndicators;
        var scoreReel = Game.manager.scoreReel;
        var sparkFragments = Game.manager.sparkFragments;
        var crystals = Game.manager.crystals;
        field.move();
        ship.move();
        stageManager.move();
        enemies.move();
        shots.move();
        bullets.move();
        crystals.move();
        numIndicators.move();
        sparks.move();
        smokes.move();
        fragments.move();
        sparkFragments.move();
        wakes.move();
        screen.move();
        scoreReelSize = scoreReelSize + ((SCORE_REEL_SIZE_DEFAULT - scoreReelSize) * 0.05f);
        scoreReel.move();
        if (!isGameOver)
            time = time + (17);
        SoundManager.playMarkedSe();
    }

    public void draw(List<float> model)
    {
        var field = Game.manager.field;
        var ship = Game.manager.ship;
        var sparks = Game.manager.sparks;
        var smokes = Game.manager.smokes;
        var fragments = Game.manager.fragments;
        var wakes = Game.manager.wakes;
        var shots = Game.manager.shots;
        var enemies = Game.manager.enemies;
        var bullets = Game.manager.bullets;
        var sparkFragments = Game.manager.sparkFragments;
        var crystals = Game.manager.crystals;
        field.draw(model);
        var particles = new Mesh { key = "sparks-wakes" };
        wakes.draw(model, particles);
        sparks.draw(model, particles);
        for (int i = 0; i < particles.vertexCount(); i += 3) particles.Triangle(i, i + 1, i + 2);
        if (particles.count() > 0)
            Gfx.Draw(Game.shader, particles.count(), particles.Bindings(model, null, 1),
                new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = GlBlend.SrcAlphaOne });
        var smoke = new Mesh { key = "smoke" };
        smokes.draw(model, smoke);
        smoke.Quads(0, smoke.vertexCount());
        if (smoke.count() > 0)
            Gfx.Draw(Game.shader, smoke.count(), smoke.Bindings(model, null, 1),
                new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = GlBlend.SrcAlphaOneMinusSrcAlpha });
        fragments.draw(model);
        sparkFragments.draw(model);
        crystals.draw(model);
        enemies.draw(model);
        shots.draw(model);
        ship.draw(model);
        bullets.draw(model);
    }

    public void drawFront(List<float> model)
    {
        var ship = Game.manager.ship;
        var numIndicators = Game.manager.numIndicators;
        var scoreReel = Game.manager.scoreReel;
        ship.drawFront(model);
        scoreReel.draw(model, 11.5f + (SCORE_REEL_SIZE_DEFAULT - scoreReelSize) * 3, -8.2f - (SCORE_REEL_SIZE_DEFAULT - scoreReelSize) * 3, scoreReelSize);
        float x = -12;
        for (int i = 0; i < left; i++)
        {
            List<float> parent3 = model;
            model = Transform.Translate(model, x, -9, 0);
            model = Transform.Scale(model, 0.7f, 0.7f, 0.7f);
            ship.drawShape(model);
            model = parent3;
            x = x + (0.7f);
        }

        numIndicators.draw(model);
    }

    public void drawGameParams(List<float> model)
    {
        var stageManager = Game.manager.stageManager;
        stageManager.draw(model);
    }

    public void drawOrtho(List<float> model)
    {
        drawGameParams(model);
        if (isGameOver)
            Letter.drawString(model, "GAME OVER", 190, 180, 15);
        if ((pauseCnt > 0) && ((pauseCnt % 64) < 32))
            Letter.drawString(model, "PAUSE", 265, 210, 12);
    }

    public void drawLuminous(List<float> model)
    {
        var sparks = Game.manager.sparks;
        var smokes = Game.manager.smokes;
        var sparkFragments = Game.manager.sparkFragments;
        var particles = new Mesh { key = "luminous-sparks" };
        sparks.drawLuminous(model, particles);
        for (int i = 0; i < particles.vertexCount(); i += 3) particles.Triangle(i, i + 1, i + 2);
        if (particles.count() > 0)
            Gfx.Draw(Game.shader, particles.count(), particles.Bindings(model, null, 1),
                new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = GlBlend.SrcAlphaOne });
        sparkFragments.drawLuminous(model);
        var smoke = new Mesh { key = "luminous-smoke" };
        smokes.drawLuminous(model, smoke);
        smoke.Quads(0, smoke.vertexCount());
        if (smoke.count() > 0)
            Gfx.Draw(Game.shader, smoke.count(), smoke.Bindings(model, null, 1),
                new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = GlBlend.SrcAlphaOne });
    }

    public void shipDestroyed()
    {
        var ship = Game.manager.ship;
        var stageManager = Game.manager.stageManager;
        var prefManager = Game.manager.prefManager;
        var scoreReel = Game.manager.scoreReel;
        var gameManager = Game.manager;
        clearBullets();
        stageManager.shipDestroyed();
        gameManager.initInterval();
        left--;
        if (left < 0)
        {
            isGameOver = true;
            btnPressed = true;
            SoundManager.fadeBgm();
            scoreReel.accelerate();
            if (!ship.replayMode())
            {
                SoundManager.disableSe();
                prefManager.prefData.recordResult(scoreReel.actualScore, gameMode);
                prefManager.save();
                if (replayData is { } data)
                    data.score = scoreReel.actualScore;
            }
        }
    }

    public void clearBullets()
    {
        var bullets = Game.manager.bullets;
        bullets.clear();
    }

    public void shrinkScoreReel()
    {
        scoreReelSize = scoreReelSize + ((SCORE_REEL_SIZE_SMALL - scoreReelSize) * 0.08f);
    }

    public void saveReplay(string fileName)
    {
        if (replayData is { } data)
            data.save(fileName);
    }

    public void resetReplay()
    {
        replayData = null;
    }

    public void clearAll()
    {
        var sparks = Game.manager.sparks;
        var smokes = Game.manager.smokes;
        var fragments = Game.manager.fragments;
        var wakes = Game.manager.wakes;
        var shots = Game.manager.shots;
        var enemies = Game.manager.enemies;
        var bullets = Game.manager.bullets;
        var numIndicators = Game.manager.numIndicators;
        var sparkFragments = Game.manager.sparkFragments;
        var crystals = Game.manager.crystals;
        shots.clear();
        bullets.clear();
        enemies.clear();
        sparks.clear();
        smokes.clear();
        fragments.clear();
        sparkFragments.clear();
        wakes.clear();
        crystals.clear();
        numIndicators.clear();
    }
}

class TitleState : GameState
{
    // 後ろで流す replay。無ければ null。
    public ReplayData? replayData = null;
    public int gameOverCnt = 0;
    public void start()
    {
        var titleManager = Game.manager.titleManager;
        SoundManager.haltBgm();
        SoundManager.disableBgm();
        SoundManager.disableSe();
        titleManager.start();
        if (replayData is { } replay)
            startReplay(replay);
        else
            titleManager.replayData = null;
    }

    void startReplay(ReplayData replay)
    {
        var ship = Game.manager.ship;
        var pad = Game.manager.pad;
        var twinStick = Game.manager.twinStick;
        var mouseAndPad = Game.manager.mouseAndPad;
        var titleManager = Game.manager.titleManager;
        var inGameState = Game.manager.inGameState;
        ship.setReplayMode(replay.shipTurnSpeed, replay.shipReverseFire);
        switch (replay.gameMode)
        {
            case InGameStateGameMode.NORMAL:
            {
                RecordablePad rp = pad;
                rp.startReplay(replay.padInputRecord);
                break;
            }

            case InGameStateGameMode.TWIN_STICK or InGameStateGameMode.DOUBLE_PLAY:
            {
                RecordableTwinStick rts = twinStick;
                rts.startReplay(replay.twinStickInputRecord);
                break;
            }

            case InGameStateGameMode.MOUSE:
            {
                mouseAndPad.startReplay(replay.mouseAndPadInputRecord);
                break;
            }
            default:
                break;
        }

        titleManager.replayData = replay;
        inGameState.gameMode = replay.gameMode;
        inGameState.startInGame(replay.seed);
    }

    public void move()
    {
        var titleManager = Game.manager.titleManager;
        var inGameState = Game.manager.inGameState;
        if (replayData is { } replay)
        {
            if (inGameState.isGameOver)
            {
                gameOverCnt++;
                if (gameOverCnt > 120)
                    startReplay(replay);
            }

            inGameState.moveInGame();
        }

        titleManager.move();
    }

    public void draw(List<float> model)
    {
        var field = Game.manager.field;
        var inGameState = Game.manager.inGameState;
        if (replayData != null)
        {
            inGameState.draw(model);
        }
        else
        {
            field.draw(model);
        }
    }

    public void drawFront(List<float> model)
    {
        var inGameState = Game.manager.inGameState;
        if (replayData != null)
            inGameState.drawFront(model);
    }

    public void drawOrtho(List<float> model)
    {
        var titleManager = Game.manager.titleManager;
        var inGameState = Game.manager.inGameState;
        if (replayData != null)
            inGameState.drawGameParams(model);
        titleManager.draw(model);
    }

    public void drawLuminous(List<float> model)
    {
        var inGameState = Game.manager.inGameState;
        inGameState.drawLuminous(model);
    }
}

static class InGameStateGameMode
{
    public const int NORMAL = 0;
    public const int TWIN_STICK = 1;
    public const int DOUBLE_PLAY = 2;
    public const int MOUSE = 3;
}
