// Copyright 2004 Kenta Cho. Some rights reserved.
using Lub;

class GameManager
{
    SimulationClock clock = new SimulationClock { };
    public void Advance(float seconds)
    {
        if (!inGame && titleState.replayData != null)
        {
            clock.BeginReplay(seconds, 0.016f);
            while (clock.NextReplay(pad.padRecord.NextStep())) move();
        }
        else
        {
            clock.Begin(seconds, 0.016f);
            while (clock.Next()) move();
        }
    }
    public RecordablePad pad = new RecordablePad { };
    public PrefManager prefManager = new PrefManager { };
    public Tunnel tunnel = new Tunnel { };
    public Ship ship = new Ship { };
    public ShotPool shots = new ShotPool { };
    public BulletActorPool bullets = new BulletActorPool { };
    public EnemyPool enemies = new EnemyPool { };
    public ParticlePool particles = new ParticlePool { };
    public FloatLetterPool floatLetters = new FloatLetterPool { };
    public StageManager stageManager = new StageManager { };
    public TitleManager titleManager = new TitleManager { };
    public EnemyPool passedEnemies = new EnemyPool { };
    public Rand rand = new Rand { };
    public float interval = 0;
    // 遊んでいる間は inGameState、そうでなければ titleState が動く。
    public bool inGame = false;
    public TitleState titleState = new TitleState { };
    public InGameState inGameState = new InGameState { };
    public bool escPressed = false;
    public void init_0()
    {
        Letter.init_0();
        Shot.init_0();
        interval = 16;
        tunnel.init();
        ship.init();
        floatLetters.init(16);
        bullets.init(512);
        particles.init(1024);
        enemies.init(64);
        passedEnemies.init(64);
        shots.init(64);
        stageManager.init();
        titleManager.init();
        inGameState.setSeed(rand.nextInt32());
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
        inGame = false;
        startState();
    }

    public void startInGame()
    {
        clock.Reset();
        inGame = true;
        startState();
    }

    public GameState state()
    {
        if (inGame)
            return inGameState;
        return titleState;
    }

    public void startState()
    {
        var now = state();
        now.setGrade(prefManager.prefData.selectedGrade);
        now.setLevel(prefManager.prefData.selectedLevel);
        now.setSeed(rand.nextInt32());
        now.start();
    }

    public void close()
    {
        stageManager.close();
        titleState.close();
        ship.close();
        Shot.close();
        Letter.close();
    }

    public void saveErrorReplay()
    {
        if (inGame)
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
                if (inGame)
                {
                    startTitle();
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
        List<float> model = ship.setEyepos();
        var now = state();
        now.draw(model, null, GlBlend.SrcAlphaOne, GfxCull.None, 1);
        now.drawFront(Transform.Ortho(), null, GlBlend.SrcAlphaOne, GfxCull.None, 1);
    }
}

interface GameState
{
    void start();
    void move();
    void draw(List<float> model, List<float>? tint, Blend? blend, GfxCull cull, float lineWidth);
    void drawLuminous(List<float> model, List<float>? tint, Blend? blend, GfxCull cull, float lineWidth);
    void drawFront(List<float> model, List<float>? tint, Blend? blend, GfxCull cull, float lineWidth);
    void setLevel(float value);
    void setGrade(int value);
    void setSeed(int value);
}

class InGameState : GameState
{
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
    // 遊ぶまで、または記録を読むまでは null。
    public ReplayData? _replayData = null;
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
        var tunnel = Game.manager.tunnel;
        var enemies = Game.manager.enemies;
        var bullets = Game.manager.bullets;
        var floatLetters = Game.manager.floatLetters;
        var particles = Game.manager.particles;
        var ship = Game.manager.ship;
        var shots = Game.manager.shots;
        var stageManager = Game.manager.stageManager;
        var pad = Game.manager.pad;
        Ship.replayMode = false;
        shots.clear();
        bullets.clear();
        enemies.clear();
        particles.clear();
        floatLetters.clear();
        pad.startRecord();
        _replayData = new ReplayData { padRecord = pad.padRecord, level = _level, grade = _grade, seed = _seed };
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
        var stageManager = Game.manager.stageManager;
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
        var enemies = Game.manager.enemies;
        var bullets = Game.manager.bullets;
        var floatLetters = Game.manager.floatLetters;
        var particles = Game.manager.particles;
        var ship = Game.manager.ship;
        var shots = Game.manager.shots;
        var stageManager = Game.manager.stageManager;
        var pad = Game.manager.pad;
        var prefManager = Game.manager.prefManager;
        var gameManager = Game.manager;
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
            SoundManager.playSe("timeup_beep");
            nextBeepTime = nextBeepTime - (1000);
        }
    }

    public void decrementTime()
    {
        var ship = Game.manager.ship;
        time = time - (17 * SimulationTime.Step);
        if (timeChangedShowCnt >= 0)
            timeChangedShowCnt -= SimulationTime.Step;
        if ((Ship.replayMode) && (time < 0))
            if (!(ship.isGameOver))
                ship.isGameOver = true;
    }

    public void draw(List<float> model, List<float>? tint, Blend? blend, GfxCull cull, float lineWidth)
    {
        var tunnel = Game.manager.tunnel;
        var enemies = Game.manager.enemies;
        var bullets = Game.manager.bullets;
        var floatLetters = Game.manager.floatLetters;
        var particles = Game.manager.particles;
        var ship = Game.manager.ship;
        var shots = Game.manager.shots;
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

    public void drawLuminous(List<float> model, List<float>? tint, Blend? blend, GfxCull cull, float lineWidth)
    {
        var particles = Game.manager.particles;
        particles.drawLuminous(model, tint, blend, cull, lineWidth);
    }

    public void drawFront(List<float> model, List<float>? tint, Blend? blend, GfxCull cull, float lineWidth)
    {
        var ship = Game.manager.ship;
        var stageManager = Game.manager.stageManager;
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
        var bullets = Game.manager.bullets;
        bullets.clearVisible();
    }

    public void addScore(int sc)
    {
        var ship = Game.manager.ship;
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
        var stageManager = Game.manager.stageManager;
        float es = GameMath.integer((GameMath.integer((stageManager.level() * 0.5f)) + 10) * DEFAULT_EXTEND_SCORE / 10);
        if (es > MAX_EXTEND_SCORE)
            es = MAX_EXTEND_SCORE;
        nextExtend = GameMath.integer(nextExtend + (es));
    }

    public void extendShip()
    {
        changeTime(EXTEND_TIME, EXTEND_TIME_MSG);
        SoundManager.playSe("extend");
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
        if (_replayData is { } data)
            data.save(fileName);
    }

    public void loadReplay(string fileName)
    {
        var data = new ReplayData { };
        data.load(fileName);
        _replayData = data;
    }

    public void resetReplay()
    {
        _replayData = null;
    }

    public ReplayData? replayData()
    {
        return _replayData;
    }
}

class TitleState : GameState
{
    public float _level = 0;
    public int _grade = 0;
    public int _seed = 0;
    // 見せる記録。無ければ null。
    public ReplayData? replayData = null;
    public float gameOverCnt = 0;

    public void close()
    {
        var titleManager = Game.manager.titleManager;
        titleManager.close();
    }

    public void setReplayData(ReplayData? rd)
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
        var titleManager = Game.manager.titleManager;
        SoundManager.haltBgm();
        SoundManager.disableSe();
        titleManager.start();
        clearAll();
        if (replayData is { } data)
            startReplay(data);
    }

    public void clearAll()
    {
        var enemies = Game.manager.enemies;
        var bullets = Game.manager.bullets;
        var floatLetters = Game.manager.floatLetters;
        var particles = Game.manager.particles;
        var shots = Game.manager.shots;
        var passedEnemies = Game.manager.passedEnemies;
        shots.clear();
        bullets.clear();
        enemies.clear();
        particles.clear();
        floatLetters.clear();
        passedEnemies.clear();
    }

    public void startReplay(ReplayData data)
    {
        var tunnel = Game.manager.tunnel;
        var ship = Game.manager.ship;
        var stageManager = Game.manager.stageManager;
        var pad = Game.manager.pad;
        var inGameState = Game.manager.inGameState;
        Ship.replayMode = true;
        pad.startReplay(data.padRecord);
        _level = data.level;
        _grade = data.grade;
        _seed = data.seed;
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
        var enemies = Game.manager.enemies;
        var bullets = Game.manager.bullets;
        var floatLetters = Game.manager.floatLetters;
        var particles = Game.manager.particles;
        var ship = Game.manager.ship;
        var shots = Game.manager.shots;
        var stageManager = Game.manager.stageManager;
        var titleManager = Game.manager.titleManager;
        var passedEnemies = Game.manager.passedEnemies;
        var inGameState = Game.manager.inGameState;
        if (ship.isGameOver)
        {
            gameOverCnt += SimulationTime.Step;
            if (gameOverCnt > 120)
            {
                clearAll();
                if (replayData is { } data)
                    startReplay(data);
            }
        }

        if (replayData != null)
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

    public void draw(List<float> model, List<float>? tint, Blend? blend, GfxCull cull, float lineWidth)
    {
        var tunnel = Game.manager.tunnel;
        var enemies = Game.manager.enemies;
        var bullets = Game.manager.bullets;
        var floatLetters = Game.manager.floatLetters;
        var particles = Game.manager.particles;
        var ship = Game.manager.ship;
        var shots = Game.manager.shots;
        var titleManager = Game.manager.titleManager;
        var passedEnemies = Game.manager.passedEnemies;
        if (replayData != null)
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

    public void drawLuminous(List<float> model, List<float>? tint, Blend? blend, GfxCull cull, float lineWidth)
    {
    }

    public void drawFront(List<float> model, List<float>? tint, Blend? blend, GfxCull cull, float lineWidth)
    {
        var titleManager = Game.manager.titleManager;
        var inGameState = Game.manager.inGameState;
        titleManager.drawFront(model, tint, blend, cull, lineWidth);
        if ((!(Ship.drawFrontMode)) || (titleManager.replayChangeRatio() < 1))
            return;
        inGameState.drawFront(model, tint, blend, cull, lineWidth);
    }
}
