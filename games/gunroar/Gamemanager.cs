using Lub;
// Copyright 2005 Kenta Cho. Some rights reserved.

class GameManager
{
    public float interval = 16;
    public float slowdownRatio = 0;
    public static float shipTurnSpeed = 1;
    public static bool shipReverseFire = false;
    // TODO(tcs): give pad a value
    public RecordablePad pad;
    // TODO(tcs): give twinStick a value
    public RecordableTwinStick twinStick;
    // TODO(tcs): give mouse a value
    public RecordableMouse mouse;
    // TODO(tcs): give mouseAndPad a value
    public RecordableMouseAndPad mouseAndPad;
    // TODO(tcs): give prefManager a value
    public PrefManager prefManager;
    // TODO(tcs): give screen a value
    public GrScreen screen;
    // TODO(tcs): give field a value
    public Field field;
    // TODO(tcs): give ship a value
    public Ship ship;
    // TODO(tcs): give shots a value
    public ShotPool shots;
    // TODO(tcs): give bullets a value
    public BulletPool bullets;
    // TODO(tcs): give enemies a value
    public EnemyPool enemies;
    // TODO(tcs): give sparks a value
    public SparkPool sparks;
    // TODO(tcs): give smokes a value
    public SmokePool smokes;
    // TODO(tcs): give fragments a value
    public FragmentPool fragments;
    // TODO(tcs): give sparkFragments a value
    public SparkFragmentPool sparkFragments;
    // TODO(tcs): give wakes a value
    public WakePool wakes;
    // TODO(tcs): give crystals a value
    public CrystalPool crystals;
    // TODO(tcs): give numIndicators a value
    public NumIndicatorPool numIndicators;
    // TODO(tcs): give stageManager a value
    public StageManager stageManager;
    // TODO(tcs): give titleManager a value
    public TitleManager titleManager;
    // TODO(tcs): give scoreReel a value
    public ScoreReel scoreReel;
    // TODO(tcs): give state a value
    public GameState state;
    // TODO(tcs): give titleState a value
    public TitleState titleState;
    // TODO(tcs): give inGameState a value
    public InGameState inGameState;
    public bool escPressed = false;
    public void init()
    {
        Letter.init();
        Shot.init_0();
        BulletShape.init();
        EnemyShape.init();
        Turret.init();
        TurretShape.init();
        Fragment.init_0();
        SparkFragment.init_0();
        Crystal.init_0();
        prefManager = new PrefManager { };
        screen = new GrScreen { };
        pad = new RecordablePad { };
        twinStick = new RecordableTwinStick { };
        mouse = new RecordableMouse { };
        mouseAndPad = new RecordableMouseAndPad { mouse = mouse, pad = pad };
        field = Field.Make();
        // TODO(tcs): this is no TinyC#: type object
        List<object> pargs = [];
        sparks = SparkPool.Make(120, pargs);
        pargs.Add(field);
        wakes = WakePool.Make(100, pargs);
        pargs.Add(wakes);
        smokes = SmokePool.Make(200, pargs);
        // TODO(tcs): this is no TinyC#: type object
        List<object> fargs = [];
        fargs.Add(field);
        fargs.Add(smokes);
        fragments = FragmentPool.Make(60, fargs);
        sparkFragments = SparkFragmentPool.Make(40, fargs);
        ship = Ship.Make(pad, twinStick, mouse, mouseAndPad, field, screen, sparks, smokes, fragments, wakes);
        // TODO(tcs): this is no TinyC#: type object
        List<object> cargs = [];
        cargs.Add(ship);
        CrystalPool crystals = CrystalPool.Make(80, cargs);
        scoreReel = ScoreReel.Make();
        // TODO(tcs): this is no TinyC#: type object
        List<object> nargs = [];
        nargs.Add(scoreReel);
        NumIndicatorPool numIndicators = NumIndicatorPool.Make(50, nargs);
        // TODO(tcs): this is no TinyC#: type object
        List<object> bargs = [];
        bargs.Add(this);
        bargs.Add(field);
        bargs.Add(ship);
        bargs.Add(smokes);
        bargs.Add(wakes);
        bargs.Add(crystals);
        bullets = BulletPool.Make(240, bargs);
        // TODO(tcs): this is no TinyC#: type object
        List<object> eargs = [];
        eargs.Add(field);
        eargs.Add(screen);
        eargs.Add(bullets);
        eargs.Add(ship);
        eargs.Add(sparks);
        eargs.Add(smokes);
        eargs.Add(fragments);
        eargs.Add(sparkFragments);
        eargs.Add(numIndicators);
        eargs.Add(scoreReel);
        enemies = EnemyPool.Make(40, eargs);
        // TODO(tcs): this is no TinyC#: type object
        List<object> sargs = [];
        sargs.Add(field);
        sargs.Add(enemies);
        sargs.Add(sparks);
        sargs.Add(smokes);
        sargs.Add(bullets);
        shots = ShotPool.Make(50, sargs);
        ship.setShots(shots);
        ship.setEnemies(enemies);
        stageManager = StageManager.Make(field, enemies, ship, bullets, sparks, smokes, fragments, wakes);
        ship.setStageManager(stageManager);
        field.setStageManager(stageManager);
        field.setShip(ship);
        enemies.setStageManager(stageManager);
        SoundManager.loadSounds();
        titleManager = TitleManager.Make(prefManager, pad, mouse, field, this);
        inGameState = InGameState.Make(this, screen, pad, twinStick, mouse, mouseAndPad, field, ship, shots, bullets, enemies, sparks, smokes, fragments, sparkFragments, wakes, crystals, numIndicators, stageManager, scoreReel, prefManager);
        titleState = TitleState.Make(this, screen, pad, twinStick, mouse, mouseAndPad, field, ship, shots, bullets, enemies, sparks, smokes, fragments, sparkFragments, wakes, crystals, numIndicators, stageManager, scoreReel, titleManager, inGameState);
        ship.setGameState(inGameState);
    }

    public void close()
    {
        ship.close();
        BulletShape.close();
        EnemyShape.close();
        TurretShape.close();
        Fragment.close();
        SparkFragment.close();
        Crystal.close();
        titleState.close();
        Letter.close();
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
        // TODO(tcs): replayData is a method now: set it with a method of its own
        titleState.replayData() = inGameState.replayData();
        state = titleState;
        startState();
    }

    public void startInGame(int gameMode)
    {
        state = inGameState;
        // TODO(tcs): gameMode is a method now: set it with a method of its own
        inGameState.gameMode() = gameMode;
        startState();
    }

    public void startState()
    {
        state.start();
    }

    public void saveErrorReplay()
    {
        if (state == inGameState)
            inGameState.saveReplay("error.rpl");
    }

    public void saveLastReplay()
    {
        if (inGameState.replayData() != null)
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
                if (state == inGameState)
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

        state.move();
    }

    public void draw()
    {
        state.draw(screen.eye());
        List<float> model = screen.eye();
        field.drawSideWalls(model);
        state.drawFront(model);
        state.drawOrtho(Transform.Ortho());
    }
}

interface GameState
{
    public void start();
    public void move();
    public void draw(List<float> model);
    public void drawLuminous(List<float> model);
    public void drawFront(List<float> model);
    public void drawOrtho(List<float> model);
}

class InGameState : GameState
{
    public required GameManager gameManager;
    public required GrScreen screen;
    public required RecordablePad pad;
    public required RecordableTwinStick twinStick;
    public required RecordableMouse mouse;
    public required RecordableMouseAndPad mouseAndPad;
    public required Field field;
    public required Ship ship;
    public required ShotPool shots;
    public required BulletPool bullets;
    public required EnemyPool enemies;
    public required SparkPool sparks;
    public required SmokePool smokes;
    public required FragmentPool fragments;
    public required SparkFragmentPool sparkFragments;
    public required WakePool wakes;
    public required CrystalPool crystals;
    public required NumIndicatorPool numIndicators;
    public required StageManager stageManager;
    public required ScoreReel scoreReel;
    public required ReplayData _replayData;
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
    public required GunroarRand rand;
    public required PrefManager prefManager;
    public required int left;
    public int time = 0;
    public int gameOverCnt = 0;
    public bool btnPressed = false;
    public int pauseCnt = 0;
    public bool pausePressed = false;
    public float scoreReelSize = 0;
    public int _gameMode = 0;
    public static InGameState Make(GameManager gameManager, GrScreen screen, RecordablePad pad, RecordableTwinStick twinStick, RecordableMouse mouse, RecordableMouseAndPad mouseAndPad, Field field, Ship ship, ShotPool shots, BulletPool bullets, EnemyPool enemies, SparkPool sparks, SmokePool smokes, FragmentPool fragments, SparkFragmentPool sparkFragments, WakePool wakes, CrystalPool crystals, NumIndicatorPool numIndicators, StageManager stageManager, ScoreReel scoreReel, PrefManager prefManager)
    {
        var made = new InGameState
        {
            gameManager = gameManager,
            screen = screen,
            pad = pad,
            twinStick = twinStick,
            mouse = mouse,
            mouseAndPad = mouseAndPad,
            field = field,
            ship = ship,
            shots = shots,
            bullets = bullets,
            enemies = enemies,
            sparks = sparks,
            smokes = smokes,
            fragments = fragments,
            sparkFragments = sparkFragments,
            wakes = wakes,
            crystals = crystals,
            numIndicators = numIndicators,
            stageManager = stageManager,
            scoreReel = scoreReel,
            prefManager = prefManager,
            rand = Gunroarnew Rand { },
            _replayData = null,
            left = 0,
        };
        {
            made.pauseCnt = 0;
            made.gameOverCnt = made.pauseCnt;
        }
        made.scoreReelSize = SCORE_REEL_SIZE_DEFAULT;
        return made;
    }

    public void start()
    {
        ship.unsetReplayMode();
        _replayData = new ReplayData { };
        prefManager.prefData.recordGameMode(_gameMode);
        prefManager.save();
        switch (_gameMode)
        {
            case InGameStateGameMode.NORMAL:
            {
                RecordablePad rp = pad;
                rp.startRecord();
                _replayData.padInputRecord = rp.inputRecord;
                break;
            }

            case InGameStateGameMode.TWIN_STICK or InGameStateGameMode.DOUBLE_PLAY:
            {
                RecordableTwinStick rts = twinStick;
                rts.startRecord();
                _replayData.twinStickInputRecord = rts.inputRecord;
                break;
            }

            case InGameStateGameMode.MOUSE:
            {
                mouseAndPad.startRecord();
                _replayData.mouseAndPadInputRecord = mouseAndPad.inputRecord;
                break;
            }
        }

        _replayData.seed = rand.nextInt32();
        _replayData.shipTurnSpeed = GameManager.shipTurnSpeed;
        _replayData.shipReverseFire = GameManager.shipReverseFire;
        _replayData.gameMode = _gameMode;
        SoundManager.enableBgm();
        SoundManager.enableSe();
        startInGame();
    }

    public void startInGame()
    {
        clearAll();
        int seed = _replayData.seed;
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
        ship.start(_gameMode);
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
        time = 0;
        left = 2;
        scoreReel.clear(9);
        NumIndicator.initTargetY();
    }

    public void move()
    {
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
            if (((input.button & PadStateButton.A) != 0) || ((gameMode() == InGameStateGameMode.MOUSE) && ((mouseInput.button & MouseStateButton.LEFT) != 0)))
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
                prefManager.prefData.recordResult(scoreReel.actualScore(), _gameMode);
                prefManager.save();
                _replayData.score = scoreReel.actualScore();
            }
        }
    }

    public void clearBullets()
    {
        bullets.clear();
    }

    public void shrinkScoreReel()
    {
        scoreReelSize = scoreReelSize + ((SCORE_REEL_SIZE_SMALL - scoreReelSize) * 0.08f);
    }

    public void saveReplay(string fileName)
    {
        _replayData.save(fileName);
    }

    public void resetReplay()
    {
        _replayData = null;
    }

    // TODO(tcs): make this property two methods, or a field
    public int gameMode()
    {
        get
        {
            return _gameMode;
        }

        set
        {
            _gameMode = value;
        }
    }

    public void clearAll()
    {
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

    // TODO(tcs): make this property two methods, or a field
    public ReplayData replayData()
    {
        get
        {
            return _replayData;
        }

        set
        {
            _replayData = value;
        }
    }
}

class TitleState : GameState
{
    public required GameManager gameManager;
    public required GrScreen screen;
    public required RecordablePad pad;
    public required RecordableTwinStick twinStick;
    public required RecordableMouse mouse;
    public required RecordableMouseAndPad mouseAndPad;
    public required Field field;
    public required Ship ship;
    public required ShotPool shots;
    public required BulletPool bullets;
    public required EnemyPool enemies;
    public required SparkPool sparks;
    public required SmokePool smokes;
    public required FragmentPool fragments;
    public required SparkFragmentPool sparkFragments;
    public required WakePool wakes;
    public required CrystalPool crystals;
    public required NumIndicatorPool numIndicators;
    public required StageManager stageManager;
    public required ScoreReel scoreReel;
    // TODO(tcs): give _replayData a value
    public ReplayData _replayData;
    public required TitleManager titleManager;
    public required InGameState inGameState;
    public required int gameOverCnt;
    public static TitleState Make(GameManager gameManager, GrScreen screen, RecordablePad pad, RecordableTwinStick twinStick, RecordableMouse mouse, RecordableMouseAndPad mouseAndPad, Field field, Ship ship, ShotPool shots, BulletPool bullets, EnemyPool enemies, SparkPool sparks, SmokePool smokes, FragmentPool fragments, SparkFragmentPool sparkFragments, WakePool wakes, CrystalPool crystals, NumIndicatorPool numIndicators, StageManager stageManager, ScoreReel scoreReel, TitleManager titleManager, InGameState inGameState)
    {
        return new TitleState
        {
            gameManager = gameManager,
            screen = screen,
            pad = pad,
            twinStick = twinStick,
            mouse = mouse,
            mouseAndPad = mouseAndPad,
            field = field,
            ship = ship,
            shots = shots,
            bullets = bullets,
            enemies = enemies,
            sparks = sparks,
            smokes = smokes,
            fragments = fragments,
            sparkFragments = sparkFragments,
            wakes = wakes,
            crystals = crystals,
            numIndicators = numIndicators,
            stageManager = stageManager,
            scoreReel = scoreReel,
            titleManager = titleManager,
            inGameState = inGameState,
            gameOverCnt = 0,
        };
    }

    public void close()
    {
        titleManager.close();
    }

    public void start()
    {
        SoundManager.haltBgm();
        SoundManager.disableBgm();
        SoundManager.disableSe();
        titleManager.start();
        // TODO(tcs): replayData is a method now: set it with a method of its own
        if (replayData() != null)
            startReplay();
        else
            titleManager.replayData() = null;
    }

    public void startReplay()
    {
        ship.setReplayMode(_replayData.shipTurnSpeed, _replayData.shipReverseFire);
        switch (_replayData.gameMode)
        {
            case InGameStateGameMode.NORMAL:
            {
                RecordablePad rp = pad;
                rp.startReplay(_replayData.padInputRecord);
                break;
            }

            case InGameStateGameMode.TWIN_STICK or InGameStateGameMode.DOUBLE_PLAY:
            {
                RecordableTwinStick rts = twinStick;
                rts.startReplay(_replayData.twinStickInputRecord);
                break;
            }

            case InGameStateGameMode.MOUSE:
            {
                mouseAndPad.startReplay(_replayData.mouseAndPadInputRecord);
                break;
            }
        }

        // TODO(tcs): replayData is a method now: set it with a method of its own
        titleManager.replayData() = _replayData;
        // TODO(tcs): gameMode is a method now: set it with a method of its own
        inGameState.gameMode() = _replayData.gameMode;
        inGameState.startInGame();
    }

    public void move()
    {
        if (_replayData != null)
        {
            if (inGameState.isGameOver)
            {
                gameOverCnt++;
                if (gameOverCnt > 120)
                    startReplay();
            }

            inGameState.moveInGame();
        }

        titleManager.move();
    }

    public void draw(List<float> model)
    {
        if (_replayData != null)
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
        if (_replayData != null)
            inGameState.drawFront(model);
    }

    public void drawOrtho(List<float> model)
    {
        if (_replayData != null)
            inGameState.drawGameParams(model);
        titleManager.draw(model);
    }

    public void drawLuminous(List<float> model)
    {
        inGameState.drawLuminous(model);
    }

    // TODO(tcs): make this property two methods, or a field
    public ReplayData replayData()
    {
        get
        {
            return _replayData;
        }

        set
        {
            _replayData = value;
        }
    }
}

static class InGameStateGameMode
{
    public const int NORMAL = 0;
    public const int TWIN_STICK = 1;
    public const int DOUBLE_PLAY = 2;
    public const int MOUSE = 3;
}
