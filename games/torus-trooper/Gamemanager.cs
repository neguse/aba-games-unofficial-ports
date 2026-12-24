// Copyright 2004 Kenta Cho. Some rights reserved.
using Lub;

class GameManager
{
    SimulationClock clock = new SimulationClock { };
    // TODO(tcs): give advanceUpdate a value
    Action advanceUpdate;
    // TODO(tcs): give replayStep a value
    Func<float> replayStep;
    public void Advance(float seconds)
    {
        if (state == titleState && titleState.replayData != null)
            clock.AdvanceReplay(seconds, 0.016f, replayStep, advanceUpdate);
        else clock.Advance(seconds, 0.016f, advanceUpdate);
    }
    // TODO(tcs): give pad a value
    public RecordablePad pad;
    // TODO(tcs): give prefManager a value
    public PrefManager prefManager;
    // TODO(tcs): give tunnel a value
    public Tunnel tunnel;
    // TODO(tcs): give ship a value
    public Ship ship;
    // TODO(tcs): give shots a value
    public ShotPool shots;
    // TODO(tcs): give bullets a value
    public BulletActorPool bullets;
    // TODO(tcs): give enemies a value
    public EnemyPool enemies;
    // TODO(tcs): give particles a value
    public ParticlePool particles;
    // TODO(tcs): give floatLetters a value
    public FloatLetterPool floatLetters;
    // TODO(tcs): give stageManager a value
    public StageManager stageManager;
    // TODO(tcs): give titleManager a value
    public TitleManager titleManager;
    // TODO(tcs): give passedEnemies a value
    public EnemyPool passedEnemies;
    public Rand rand = new Rand { };
    public float interval = 0;
    // TODO(tcs): give state a value
    public GameState state;
    // TODO(tcs): give titleState a value
    public TitleState titleState;
    // TODO(tcs): give inGameState a value
    public InGameState inGameState;
    public bool escPressed = false;
    public void init_0()
    {
        // TODO(tcs): a function cannot be kept: an enum with a switch, or an interface
        advanceUpdate = () => move();
        // TODO(tcs): a function cannot be kept: an enum with a switch, or an interface
        replayStep = () => pad.padRecord.NextStep();
        BarrageManager.load();
        Letter.init_0();
        Shot.init_0();
        pad = new RecordablePad { };
        prefManager = new PrefManager { };
        interval = 16;
        tunnel = Tunnel.Make();
        ship = Ship.Make(pad, tunnel);
        // TODO(tcs): this is no TinyC#: type object
        List<object> fargs = [];
        fargs.Add(tunnel);
        floatLetters = FloatLetterPool.Make(16, fargs);
        // TODO(tcs): this is no TinyC#: type object
        List<object> bargs = [];
        bargs.Add(tunnel);
        bargs.Add(ship);
        bullets = BulletActorPool.Make(512, bargs);
        // TODO(tcs): this is no TinyC#: type object
        List<object> pargs = [];
        pargs.Add(tunnel);
        pargs.Add(ship);
        particles = ParticlePool.Make(1024, pargs);
        // TODO(tcs): this is no TinyC#: type object
        List<object> eargs = [];
        eargs.Add(tunnel);
        eargs.Add(bullets);
        eargs.Add(ship);
        eargs.Add(particles);
        enemies = EnemyPool.Make(64, eargs);
        passedEnemies = EnemyPool.Make(64, eargs);
        enemies.setPassedEnemies(passedEnemies);
        // TODO(tcs): this is no TinyC#: type object
        List<object> sargs = [];
        sargs.Add(tunnel);
        sargs.Add(enemies);
        sargs.Add(bullets);
        sargs.Add(floatLetters);
        sargs.Add(particles);
        sargs.Add(ship);
        shots = ShotPool.Make(64, sargs);
        ship.setParticles(particles);
        ship.setShots(shots);
        stageManager = StageManager.Make(tunnel, enemies, ship);
        SoundManager.loadSounds();
        titleManager = TitleManager.Make(prefManager, pad, ship, this);
        inGameState = InGameState.Make(tunnel, ship, shots, bullets, enemies, particles, floatLetters, stageManager, pad, prefManager, this);
        titleState = new TitleState
        {
            tunnel = tunnel,
            ship = ship,
            shots = shots,
            bullets = bullets,
            enemies = enemies,
            particles = particles,
            floatLetters = floatLetters,
            stageManager = stageManager,
            pad = pad,
            titleManager = titleManager,
            passedEnemies = passedEnemies,
            inGameState = inGameState,
        };
        inGameState.setSeed(rand.nextInt32());
        ship.setGameState(inGameState);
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
        titleState.setReplayData(inGameState.replayData());
        clock.Reset();
        state = titleState;
        startState();
    }

    public void startInGame()
    {
        clock.Reset();
        state = inGameState;
        startState();
    }

    public void startState()
    {
        state.setGrade(prefManager.prefData.selectedGrade);
        state.setLevel(prefManager.prefData.selectedLevel);
        state.setSeed(rand.nextInt32());
        state.start();
    }

    public void close()
    {
        stageManager.close();
        titleState.close();
        ship.close();
        Shot.close();
        Letter.close();
        BarrageManager.unload();
    }

    public void saveErrorReplay()
    {
        if (state == inGameState)
            inGameState.saveReplay("error.rpl");
    }

    public void saveLastReplay()
    {
        inGameState.saveReplay("last.rpl");
    }

    public void loadLastReplay()
    {
        inGameState.resetReplay();
    }

    public void move()
    {
        if (pad.escape)
        {
            if (!(escPressed))
            {
                escPressed = true;
                if (state == inGameState)
                {
                    startTitle();
                }
                else
                {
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
        List<float> model = ship.setEyepos();
        state.draw(model, null, GlBlend.SrcAlphaOne, GfxCull.None, 1);
        state.drawFront(Transform.Ortho(), null, GlBlend.SrcAlphaOne, GfxCull.None, 1);
    }
}

interface GameState
{
    void start();
    void move();
    void draw(List<float> model, List<float> tint, Blend? blend, GfxCull cull, float lineWidth);
    void drawLuminous(List<float> model, List<float> tint, Blend? blend, GfxCull cull, float lineWidth);
    void drawFront(List<float> model, List<float> tint, Blend? blend, GfxCull cull, float lineWidth);
    void setLevel(float value);
    void setGrade(int value);
    void setSeed(int value);
}

class InGameState : GameState
{
    public required Tunnel tunnel;
    public required Ship ship;
    public required ShotPool shots;
    public required BulletActorPool bullets;
    public required EnemyPool enemies;
    public required ParticlePool particles;
    public required FloatLetterPool floatLetters;
    public required StageManager stageManager;
    public float _level = 0;
    public int _grade = 0;
    public int _seed = 0;
    public const int DEFAULT_EXTEND_SCORE = 100000;
    public const int MAX_EXTEND_SCORE = 500000;
    public const int DEFAULT_TIME = 120000;
    public const int MAX_TIME = 120000;
    public const int SHIP_DESTROYED_PENALTY_TIME = -15000;
    public const string SHIP_DESTROYED_PENALTY_TIME_MSG = "-15 SEC.";
    public const int EXTEND_TIME = 15000;
    public const string EXTEND_TIME_MSG = "+15 SEC.";
    public const int NEXT_ZONE_ADDITION_TIME = 30000;
    public const string NEXT_ZONE_ADDITION_TIME_MSG = "+30 SEC.";
    public const int NEXT_LEVEL_ADDITION_TIME = 45000;
    public const string NEXT_LEVEL_ADDITION_TIME_MSG = "+45 SEC.";
    public const int BEEP_START_TIME = 15000;
    public required RecordablePad pad;
    public required PrefManager prefManager;
    public required GameManager gameManager;
    public int score = 0;
    public int nextExtend = 0;
    public float time = 0;
    public int nextBeepTime = 0;
    public float startBgmCnt = 0;
    public string timeChangedMsg = "";
    public float timeChangedShowCnt = 0;
    public float gameOverCnt = 0;
    public bool btnPressed = false;
    public float pauseCnt = 0;
    public bool pausePressed = false;
    public required ReplayData _replayData;
    public static InGameState Make(Tunnel tunnel, Ship ship, ShotPool shots, BulletActorPool bullets, EnemyPool enemies, ParticlePool particles, FloatLetterPool floatLetters, StageManager stageManager, RecordablePad pad, PrefManager prefManager, GameManager gameManager)
    {
        return new InGameState
        {
            tunnel = tunnel,
            ship = ship,
            shots = shots,
            bullets = bullets,
            enemies = enemies,
            particles = particles,
            floatLetters = floatLetters,
            stageManager = stageManager,
            pad = pad,
            prefManager = prefManager,
            gameManager = gameManager,
            _replayData = null,
        };
    }

    public void setLevel(float value)
    {
        _level = value;
    }

    public void setGrade(int value)
    {
        _grade = value;
    }

    public void setSeed(int value)
    {
        _seed = value;
    }

    public void start()
    {
        Ship.replayMode = false;
        shots.clear();
        bullets.clear();
        enemies.clear();
        particles.clear();
        floatLetters.clear();
        RecordablePad rp = pad;
        rp.startRecord();
        _replayData = new ReplayData { };
        _replayData.padRecord = rp.padRecord;
        _replayData.level = _level;
        _replayData.grade = _grade;
        _replayData.seed = _seed;
        Barrage.setRandSeed(_seed);
        Bullet.setRandSeed(_seed);
        Enemy.setRandSeed(_seed);
        FloatLetter.setRandSeed(_seed);
        Particle.setRandSeed(_seed);
        Shot.setRandSeed(_seed);
        SoundManager.setRandSeed(_seed);
        ship.start(_grade, _seed);
        stageManager.start(_level, _grade, _seed);
        initGameState();
        SoundManager.playBgm();
        startBgmCnt = -1;
        ship.setScreenShake(0, 0);
        gameOverCnt = 0;
        pauseCnt = 0;
        tunnel.setShipPos(0, 0, 0);
        tunnel.setSlices();
        SoundManager.enableSe();
    }

    public void initGameState()
    {
        score = 0;
        nextExtend = 0;
        setNextExtend();
        timeChangedShowCnt = -1;
        gotoNextZone(true);
    }

    public void gotoNextZone(bool isFirst = false)
    {
        clearVisibleBullets();
        if (isFirst)
        {
            time = DEFAULT_TIME;
            nextBeepTime = BEEP_START_TIME;
        }
        else
        {
            if (stageManager.middleBossZone())
            {
                changeTime(NEXT_ZONE_ADDITION_TIME, NEXT_ZONE_ADDITION_TIME_MSG);
            }
            else
            {
                changeTime(NEXT_LEVEL_ADDITION_TIME, NEXT_LEVEL_ADDITION_TIME_MSG);
                startBgmCnt = 90;
                SoundManager.fadeBgm();
            }
        }
    }

    public void move()
    {
        if (pad.pause)
        {
            if (!(pausePressed))
            {
                if ((pauseCnt <= 0) && (!(ship.isGameOver)))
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
            pauseCnt += SimulationTime.Step;
            return;
        }

        if (startBgmCnt > 0)
        {
            startBgmCnt -= SimulationTime.Step;
            if (startBgmCnt <= 0)
                SoundManager.nextBgm();
        }

        ship.move();
        stageManager.move();
        enemies.move();
        shots.move();
        bullets.move();
        particles.move();
        floatLetters.move();
        decrementTime();
        if (time < 0)
        {
            time = 0;
            if (!(ship.isGameOver))
            {
                ship.isGameOver = true;
                btnPressed = true;
                SoundManager.fadeBgm();
                SoundManager.disableSe();
                prefManager.prefData.recordResult(GameMath.integer(stageManager.level()), score);
                prefManager.save();
            }

            gameOverCnt += SimulationTime.Step;
            int btn = pad.getButtonState();
            if (((btn & PadButton.A) != 0))
            {
                if ((gameOverCnt > 60) && (!(btnPressed)))
                {
                    gameManager.startTitle(true);
                    return;
                }

                btnPressed = true;
            }
            else
            {
                btnPressed = false;
            }

            if (gameOverCnt > 1200)
                gameManager.startTitle();
        }
        else if (time <= nextBeepTime)
        {
            SoundManager.playSe("timeup_beep.wav");
            nextBeepTime = nextBeepTime - (1000);
        }
    }

    public void decrementTime()
    {
        time = time - (17 * SimulationTime.Step);
        if (timeChangedShowCnt >= 0)
            timeChangedShowCnt -= SimulationTime.Step;
        if ((Ship.replayMode) && (time < 0))
            if (!(ship.isGameOver))
                ship.isGameOver = true;
    }

    public void draw(List<float> model, List<float> tint, Blend? blend, GfxCull cull, float lineWidth)
    {
        cull = GfxCull.Front;
        tunnel.draw(model, tint, blend, cull, lineWidth);
        cull = GfxCull.None;
        particles.draw(model, tint, blend, cull, lineWidth);
        enemies.draw(model, tint, blend, cull, lineWidth);
        ship.draw(model, tint, blend, cull, lineWidth);
        blend = GlBlend.SrcAlphaOneMinusSrcAlpha;
        floatLetters.draw(model, tint, blend, cull, lineWidth);
        blend = GlBlend.SrcAlphaOne;
        blend = null;
        bullets.draw(model, tint, blend, cull, lineWidth);
        blend = GlBlend.SrcAlphaOne;
        shots.draw(model, tint, blend, cull, lineWidth);
    }

    public void drawLuminous(List<float> model, List<float> tint, Blend? blend, GfxCull cull, float lineWidth)
    {
        particles.drawLuminous(model, tint, blend, cull, lineWidth);
    }

    public void drawFront(List<float> model, List<float> tint, Blend? blend, GfxCull cull, float lineWidth)
    {
        ship.drawFront(model, tint, blend, cull, lineWidth);
        Letter.drawNum(model, tint, blend, cull, lineWidth, score, 610, 0, 15);
        Letter.drawString(model, tint, blend, cull, lineWidth, "/", 510, 40, 7);
        Letter.drawNum(model, tint, blend, cull, lineWidth, nextExtend - score, 615, 40, 7);
        if (time > BEEP_START_TIME)
            Letter.drawTime(model, tint, blend, cull, lineWidth, GameMath.integer(time), 220, 24, 15);
        else
            Letter.drawTime(model, tint, blend, cull, lineWidth, GameMath.integer(time), 220, 24, 15, 1);
        if ((timeChangedShowCnt >= 0) && ((timeChangedShowCnt % 64) > 32))
            Letter.drawString(model, tint, blend, cull, lineWidth, timeChangedMsg, 250, 24, 7, LetterDirection.TO_RIGHT, 1);
        Letter.drawString(model, tint, blend, cull, lineWidth, "LEVEL", 20, 410, 8, LetterDirection.TO_RIGHT, 1);
        Letter.drawNum(model, tint, blend, cull, lineWidth, GameMath.integer(stageManager.level()), 135, 410, 8);
        if (ship.isGameOver)
            Letter.drawString(model, tint, blend, cull, lineWidth, "GAME OVER", 140, 180, 20);
        if ((pauseCnt > 0) && ((pauseCnt % 64) < 32))
            Letter.drawString(model, tint, blend, cull, lineWidth, "PAUSE", 240, 185, 17);
    }

    public void shipDestroyed()
    {
        clearVisibleBullets();
        changeTime(SHIP_DESTROYED_PENALTY_TIME, SHIP_DESTROYED_PENALTY_TIME_MSG);
    }

    public void clearVisibleBullets()
    {
        bullets.clearVisible();
    }

    public void addScore(int sc)
    {
        if (ship.isGameOver)
            return;
        score = score + (sc);
        while (score > nextExtend)
        {
            setNextExtend();
            extendShip();
        }
    }

    public void setNextExtend()
    {
        float es = GameMath.integer((GameMath.integer((stageManager.level() * 0.5f)) + 10) * DEFAULT_EXTEND_SCORE / 10);
        if (es > MAX_EXTEND_SCORE)
            es = MAX_EXTEND_SCORE;
        nextExtend = GameMath.integer(nextExtend + (es));
    }

    public void extendShip()
    {
        changeTime(EXTEND_TIME, EXTEND_TIME_MSG);
        SoundManager.playSe("extend.wav");
    }

    public void changeTime(int ct, string msg)
    {
        time = time + (ct);
        if (time > MAX_TIME)
            time = MAX_TIME;
        nextBeepTime = (GameMath.integer(time / 1000)) * 1000;
        if (nextBeepTime > BEEP_START_TIME)
            nextBeepTime = BEEP_START_TIME;
        timeChangedShowCnt = 240;
        timeChangedMsg = msg;
    }

    public void saveReplay(string fileName)
    {
        _replayData.save(fileName);
    }

    public void loadReplay(string fileName)
    {
        _replayData = new ReplayData { };
        _replayData.load(fileName);
    }

    public void resetReplay()
    {
        _replayData = null;
    }

    public ReplayData replayData()
    {
        return _replayData;
    }
}

class TitleState : GameState
{
    public required Tunnel tunnel;
    public required Ship ship;
    public required ShotPool shots;
    public required BulletActorPool bullets;
    public required EnemyPool enemies;
    public required ParticlePool particles;
    public required FloatLetterPool floatLetters;
    public required StageManager stageManager;
    public float _level = 0;
    public int _grade = 0;
    public int _seed = 0;
    public required RecordablePad pad;
    public required TitleManager titleManager;
    public required EnemyPool passedEnemies;
    public required InGameState inGameState;
    // TODO(tcs): give replayData a value
    public ReplayData replayData;
    public float gameOverCnt = 0;

    public void close()
    {
        titleManager.close();
    }

    public void setReplayData(ReplayData rd)
    {
        replayData = rd;
    }

    public void setLevel(float value)
    {
        _level = value;
    }

    public void setGrade(int value)
    {
        _grade = value;
    }

    public void setSeed(int value)
    {
        _seed = value;
    }

    public void start()
    {
        SoundManager.haltBgm();
        SoundManager.disableSe();
        titleManager.start();
        clearAll();
        if ((replayData != null))
            startReplay();
    }

    public void clearAll()
    {
        shots.clear();
        bullets.clear();
        enemies.clear();
        particles.clear();
        floatLetters.clear();
        passedEnemies.clear();
    }

    public void startReplay()
    {
        Ship.replayMode = true;
        RecordablePad rp = pad;
        rp.startReplay(replayData.padRecord);
        _level = replayData.level;
        _grade = replayData.grade;
        _seed = replayData.seed;
        Barrage.setRandSeed(_seed);
        Bullet.setRandSeed(_seed);
        Enemy.setRandSeed(_seed);
        FloatLetter.setRandSeed(_seed);
        Particle.setRandSeed(_seed);
        Shot.setRandSeed(_seed);
        SoundManager.setRandSeed(_seed);
        ship.start(_grade, _seed);
        stageManager.start(_level, _grade, _seed);
        inGameState.initGameState();
        ship.setScreenShake(0, 0);
        gameOverCnt = 0;
        tunnel.setShipPos(0, 0, 0);
        tunnel.setSlices();
        tunnel.setSlicesBackward();
    }

    public void move()
    {
        if (ship.isGameOver)
        {
            gameOverCnt += SimulationTime.Step;
            if (gameOverCnt > 120)
            {
                clearAll();
                startReplay();
            }
        }

        if ((replayData != null))
        {
            ship.move();
            stageManager.move();
            enemies.move();
            shots.move();
            bullets.move();
            particles.move();
            floatLetters.move();
            passedEnemies.move();
            inGameState.decrementTime();
            titleManager.move(true);
        }
        else
        {
            titleManager.move(false);
        }
    }

    public void draw(List<float> model, List<float> tint, Blend? blend, GfxCull cull, float lineWidth)
    {
        if ((replayData != null))
        {
            float rcr = titleManager.replayChangeRatio() * 2.4f;
            if (rcr > 1)
                rcr = 1;
            float ratio = (3 + rcr) / 4;
            List<float> viewport = Transform.Identity(); viewport[0] = ratio; viewport[12] = ratio - 1;
            model = Transform.Multiply(viewport, model);
            cull = GfxCull.Front;
            tunnel.draw(model, tint, blend, cull, lineWidth);
            tunnel.drawBackward(model, tint, blend, cull, lineWidth);
            cull = GfxCull.None;
            particles.draw(model, tint, blend, cull, lineWidth);
            enemies.draw(model, tint, blend, cull, lineWidth);
            passedEnemies.draw(model, tint, blend, cull, lineWidth);
            ship.draw(model, tint, blend, cull, lineWidth);
            blend = GlBlend.SrcAlphaOneMinusSrcAlpha;
            floatLetters.draw(model, tint, blend, cull, lineWidth);
            blend = GlBlend.SrcAlphaOne;
            blend = null;
            bullets.draw(model, tint, blend, cull, lineWidth);
            blend = GlBlend.SrcAlphaOne;
            shots.draw(model, tint, blend, cull, lineWidth);
        }

        titleManager.draw(model, tint, blend, cull, lineWidth);
    }

    public void drawLuminous(List<float> model, List<float> tint, Blend? blend, GfxCull cull, float lineWidth)
    {
    }

    public void drawFront(List<float> model, List<float> tint, Blend? blend, GfxCull cull, float lineWidth)
    {
        titleManager.drawFront(model, tint, blend, cull, lineWidth);
        if ((!(Ship.drawFrontMode)) || (titleManager.replayChangeRatio() < 1))
            return;
        inGameState.drawFront(model, tint, blend, cull, lineWidth);
    }
}
