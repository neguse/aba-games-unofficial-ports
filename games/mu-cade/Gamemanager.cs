// Copyright 2006 Kenta Cho. Some rights reserved.
using Lub;

class GameManager
{
    public const string LAST_REPLAY_FILE_NAME = "last.rpl";
    public const int RANK_DOWN_INTERVAL = 60 * 1000;
    public const int BGM_CHANGE_INTERVAL = 2 * 60 * 1000;
    // TODO(tcs): give pad a value
    public RecordableTwinStickPad pad;
    // TODO(tcs): give world a value
    public World world;
    // TODO(tcs): give field a value
    public Field field;
    // TODO(tcs): give enemies a value
    public EnemyPool enemies;
    // TODO(tcs): give bullets a value
    public BulletPool bullets;
    // TODO(tcs): give ship a value
    public Ship ship;
    // TODO(tcs): give particles a value
    public ParticlePool particles;
    // TODO(tcs): give connectedParticles a value
    public ConnectedParticlePool connectedParticles;
    // TODO(tcs): give tailParticles a value
    public TailParticlePool tailParticles;
    // TODO(tcs): give starParticles a value
    public StarParticlePool starParticles;
    // TODO(tcs): give numIndicators a value
    public NumIndicatorPool numIndicators;
    // TODO(tcs): give stageManager a value
    public StageManager stageManager;
    // TODO(tcs): give titleManager a value
    public TitleManager titleManager;
    // TODO(tcs): give _replayData a value
    public ReplayData _replayData;
    public Rand rand = new Rand { };
    public int score = 0;
    public int nextExtendScore = 0;
    public int time = 0;
    public int rankDownTime = 0;
    public int bgmChangeTime = 0;
    public int bgmStartCnt = 0;
    public int left = 0;
    public int state = 0;
    public bool escPressed = false;
    public bool pPressed = false;
    public bool aPressed = false;
    public bool paused = false;
    public int pauseCnt = 0;
    public bool _isGameOver = false;
    public int gameOverCnt = 0;
    // TODO(tcs): give prefManager a value
    public PrefManager prefManager;
    public void init_0()
    {
        BarrageManager.load();
        SoundManager.loadSounds();
        prefManager = new PrefManager { };
        prefManager.load();
        OdeBody.initFirst();
        Letter.init_0();
        Ship.init_0();
        Enemy.init_0();
        SimpleBullet.init_0();
        Particle.init_0();
        ConnectedParticle.init_0();
        TailParticle.init_0();
        Field.init_0();
        pad = new RecordableTwinStickPad { };
        world = new World { };
        field = Field.Make(world, this);
        // TODO(tcs): this is no TinyC#: type object
        // TODO(tcs): this is no TinyC#: DefaultExpression
        List<object> pargs = default(List<object>);
        pargs = McdArrays.Append(pargs, field);
        particles = ParticlePool.Make(256, pargs);
        connectedParticles = ConnectedParticlePool.Make(540, pargs);
        starParticles = StarParticlePool.Make(128, pargs);
        numIndicators = NumIndicatorPool.Make(16, null);
        field.setStarParticles(starParticles);
        ship = Ship.Make(world, pad, field, particles, connectedParticles, this);
        field.setShip(ship);
        // TODO(tcs): this is no TinyC#: type object
        // TODO(tcs): this is no TinyC#: DefaultExpression
        List<object> tpargs = default(List<object>);
        tpargs = McdArrays.Append(tpargs, field);
        tpargs = McdArrays.Append(tpargs, ship);
        tailParticles = TailParticlePool.Make(32, tpargs);
        // TODO(tcs): this is no TinyC#: type object
        // TODO(tcs): this is no TinyC#: DefaultExpression
        List<object> bargs = default(List<object>);
        bargs = McdArrays.Append(bargs, field);
        bargs = McdArrays.Append(bargs, ship);
        bargs = McdArrays.Append(bargs, this);
        bargs = McdArrays.Append(bargs, particles);
        bargs = McdArrays.Append(bargs, world);
        bullets = BulletPool.Make(256, 256, bargs);
        ship.setBullets(bullets);
        // TODO(tcs): this is no TinyC#: type object
        // TODO(tcs): this is no TinyC#: DefaultExpression
        List<object> eargs = default(List<object>);
        eargs = McdArrays.Append(eargs, field);
        eargs = McdArrays.Append(eargs, particles);
        eargs = McdArrays.Append(eargs, connectedParticles);
        eargs = McdArrays.Append(eargs, tailParticles);
        eargs = McdArrays.Append(eargs, numIndicators);
        eargs = McdArrays.Append(eargs, ship);
        eargs = McdArrays.Append(eargs, this);
        enemies = EnemyPool.Make(64, eargs);
        enemies.init_1_World(world);
        stageManager = StageManager.Make(field, ship, bullets, world, enemies);
        titleManager = new TitleManager { field = field, stageManager = stageManager, prefManager = prefManager };
    }

    public void start_0()
    {
        time = 0;
        score = time;
        startTitle();
    }

    public void startInGame()
    {
        state = GameManagerGameState.IN_GAME;
        _ = ship.replayMode_1(false);
        _replayData = new ReplayData { };
        RecordableTwinStickPad rtsp = pad;
        rtsp.startRecord();
        _replayData.twinStickPadInputRecord = rtsp.inputRecord;
        _replayData.seed = rand.nextInt32();
        initGame();
        score = 0;
        time = 0;
        SoundManager.playBgm();
    }

    public void startTitle()
    {
        SoundManager.haltBgm();
        titleManager.start_0();
        restartTitle();
    }

    public void restartTitle()
    {
        state = GameManagerGameState.TITLE;
        _replayData = new ReplayData { };
        _replayData.seed = rand.nextInt32();
        initGame();
        aPressed = true;
    }

    public void initGame()
    {
        clearAll();
        world.init_0();
        ship.start_0();
        field.start_0();
        stageManager.start_1(_replayData.seed);
        SoundManager.clearMarkedSes();
        _isGameOver = false;
        paused = false;
        rankDownTime = RANK_DOWN_INTERVAL;
        bgmChangeTime = BGM_CHANGE_INTERVAL;
        bgmStartCnt = -1;
        nextExtendScore = 50000;
        left = 0;
    }

    public void clearAll()
    {
        enemies.clear();
        bullets.clear();
        ship.clear();
        particles.clear();
        connectedParticles.clear();
        tailParticles.clear();
        starParticles.clear();
        numIndicators.clear();
        field.clear();
        world.close();
    }

    public void close()
    {
        world.close();
        SoundManager.haltBgm();
        Letter.close();
        BarrageManager.unload();
    }

    public void move_0()
    {
        handleEscKey();
        if (state == GameManagerGameState.IN_GAME && !(_isGameOver))
        {
            handlePauseKey();
            if (paused)
            {
                pauseCnt++;
                return;
            }
        }

        field.move_0();
        stageManager.move_0();
        world.resetJointFeedback();
        enemies.clearContactJoint();
        ship.clearContactJoint();
        enemies.move_0();
        bullets.move_0();
        switch (state)
        {
            case GameManagerGameState.IN_GAME or GameManagerGameState.REPLAY:
                ship.move_0();
                break;
            case GameManagerGameState.TITLE:
                ship.moveInTitle();
                break;
        }

        particles.move_0();
        connectedParticles.move_0();
        connectedParticles.recordLinePoints_0();
        tailParticles.move_0();
        starParticles.move_0();
        numIndicators.move_0();
        world.move_1(0.05f);
        enemies.checkFeedbackForce();
        ship.checkFeedbackForce();
        world.removeAllContactJoints();
        if (state != GameManagerGameState.TITLE)
        {
            if (!(_isGameOver))
            {
                handleRank();
                handleSound();
                time += 16;
            }
            else
            {
                gameOverCnt++;
                if (gameOverCnt < 60)
                    handleSound();
                if (gameOverCnt > 1000)
                    startTitle();
            }
        }

        if (state != GameManagerGameState.IN_GAME)
        {
            titleManager.move_0();
            checkGameStart();
        }
    }

    public void handleEscKey()
    {
        if (pad.escape())
        {
            if (!(escPressed))
            {
                escPressed = true;
                if (state == GameManagerGameState.IN_GAME)
                    startTitle();
                else Scene.End();
            }
        }
        else
        {
            escPressed = false;
        }
    }

    public void handlePauseKey()
    {
        if (pad.pause())
        {
            if (!(pPressed))
            {
                pPressed = true;
                paused = !(paused);
                pauseCnt = 0;
            }
        }
        else
        {
            pPressed = false;
        }
    }

    public void checkGameStart()
    {
        // TODO(tcs): this is no TinyC#: DefaultExpression
        TwinStickPadState input = default(TwinStickPadState);
        input = pad.getState_1(false);
        if ((input.button & TwinStickPadStateButton.A) != 0)
        {
            if (!(aPressed))
                startInGame();
            aPressed = true;
        }
        else
        {
            aPressed = false;
        }
    }

    public void handleRank()
    {
        if (time >= rankDownTime)
        {
            stageManager.downRank();
            rankDownTime += RANK_DOWN_INTERVAL;
        }
    }

    public void handleSound()
    {
        if (state != GameManagerGameState.IN_GAME)
            return;
        SoundManager.playMarkedSes();
        if (time >= bgmChangeTime)
        {
            SoundManager.fadeBgm();
            bgmChangeTime += BGM_CHANGE_INTERVAL;
            bgmStartCnt = 180;
        }

        if (bgmStartCnt > 0)
        {
            bgmStartCnt--;
            if (bgmStartCnt == 0)
                SoundManager.nextBgm();
        }
    }

    public void addScore_1(int sc)
    {
        if (state == GameManagerGameState.TITLE || _isGameOver)
            return;
        score += sc;
        if (score >= nextExtendScore)
        {
            if (left < 2)
            {
                left++;
                SoundManager.playSe("extend.wav");
            }

            if (nextExtendScore < 200000)
                nextExtendScore = 0;
            nextExtendScore += 200000;
        }
    }

    public void shipDestroyed()
    {
        left--;
        if (left < 0)
            startGameOver();
    }

    public void startGameOver()
    {
        if (_isGameOver || state == GameManagerGameState.TITLE)
            return;
        _isGameOver = true;
        gameOverCnt = 0;
        SoundManager.fadeBgm();
        if (state == GameManagerGameState.REPLAY)
            return;
        prefManager.prefData.recordResult(score, time);
        prefManager.save();
    }

    public void backToTitle()
    {
        if (gameOverCnt > 60)
            startTitle();
    }

    public void draw()
    {
        List<float> model = state == GameManagerGameState.IN_GAME || state == GameManagerGameState.REPLAY ? field.setLookAt() : field.setLookAtTitle();
        List<float> tint = [1, 1, 1, 1]; Blend? blend = GlBlend.SrcAlphaOne; string key = "scene";
        var stars = new Mesh { key = "stars" };
        starParticles.draw(model, tint, blend, "stars", stars);
        for (int i = 0; i + 1 < stars.vertexCount(); i += 2) stars.Line(i, i + 1);
        if (stars.count() > 0) Gfx.Draw(Game.shader, stars.count(), stars.Bindings(model, tint, 1),
            new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = blend });
        if (state == GameManagerGameState.IN_GAME || state == GameManagerGameState.REPLAY)
            field.draw(model, tint, blend, $"{key}-draw-1");
        enemies.drawSpectrum(model, tint, blend, $"{key}-drawSpectrum-1");
        if (state == GameManagerGameState.IN_GAME || state == GameManagerGameState.REPLAY)
        {
            enemies.drawShadow_0(model, tint, blend, $"{key}-drawShadow_0-1");
            enemies.draw(model, tint, blend, $"{key}-draw-2");
        }

        particles.draw(model, tint, blend, $"{key}-draw-3");
        connectedParticles.draw(model, tint, blend, $"{key}-draw-4");
        if (state == GameManagerGameState.IN_GAME || state == GameManagerGameState.REPLAY)
            tailParticles.draw(model, tint, blend, $"{key}-draw-5");
        bullets.drawSpectrum(model, tint, blend, $"{key}-drawSpectrum-2");
        if (state == GameManagerGameState.IN_GAME || state == GameManagerGameState.REPLAY)
        {
            bullets.drawShadow_0(model, tint, blend, $"{key}-drawShadow_0-2");
            bullets.draw(model, tint, blend, $"{key}-draw-6");
            ship.draw(model, tint, blend, $"{key}-draw-7");
            numIndicators.draw(model, tint, blend, $"{key}-draw-8");
        }

        field.drawOverlay(model, tint, blend, $"{key}-drawOverlay-1");
    }

    public void drawState(List<float> model, List<float> tint, Blend? blend, string key)
    {
        Letter.drawNum(model, tint, blend, $"{key}-drawNum-1", score, 120, 21, 6);
        Letter.drawTime(model, tint, blend, $"{key}-drawTime-1", time, 610, 30, 6);
        switch (state)
        {
            case GameManagerGameState.IN_GAME or GameManagerGameState.REPLAY:
                if (left > 0)
                {
                    float x = 320 - (left - 1) * 12;
                    for (int i = 0; i < left; i++)
                    {
                        ship.drawLeft(model, tint, blend, $"{key}-drawLeft-1-{i}", x, 35);
                        x += 24;
                    }
                }

                if (_isGameOver)
                {
                    if (gameOverCnt > 60)
                        Letter.drawString(model, tint, blend, $"{key}-drawString-1", "GAME OVER", 214, 200, 12);
                }
                else if (paused)
                {
                    if (pauseCnt % 120 < 60)
                        Letter.drawString(model, tint, blend, $"{key}-drawString-2", "PAUSE", 290, 420, 7);
                }

                if (state == GameManagerGameState.IN_GAME)
                    break;
                titleManager.draw(model, tint, blend, $"{key}-draw-1");
                break;
            case GameManagerGameState.TITLE:
                titleManager.draw(model, tint, blend, $"{key}-draw-2");
                break;
        }
    }

    public bool isGameOver_0()
    {
        return _isGameOver;
    }

    public bool isGameOver_1(bool v)
    {
        _isGameOver = v;
        return _isGameOver;
    }
}

static class GameManagerGameState
{
    public const int TITLE = 0;
    public const int REPLAY = 1;
    public const int IN_GAME = 2;
}
