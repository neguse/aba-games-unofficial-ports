// Copyright 2006 Kenta Cho. Some rights reserved.
using Lub;

class Frame
{
    public const string LAST_REPLAY_FILE_NAME = "last.rpl";
    public RecordablePad pad = new RecordablePad { };
    public Field field = new Field { };
    public Player player = new Player { };
    public PlayerSpec playerSpec = new PlayerSpec { };
    public EnemyPool enemies = new EnemyPool { };
    public BulletPool bullets = new BulletPool { };
    public ParticlePool particles = new ParticlePool { };
    public ParticlePool bonusParticles = new ParticlePool { };
    public PillarPool pillars = new PillarPool { };
    public Stage stage = new Stage { };
    public Title title = new Title { };
    public Preference preference = new Preference { };
    public GameState gameState = new GameState { };
    // 題の後ろで流す replay。まだ無ければ null。
    public ReplayData? replayData = null;
    public TitanionRand rand = new TitanionRand { };

    public void init_0()
    {
        preference.init();
        Letter.init_0();
        field.init();
        enemies.init(128, playerSpec.ghostEnemySpec);
        bullets.init(1024, stage.bulletSpec);
        pillars.init(48, stage.pillarShapes[0]);
        var triangleParticleSpec = new TriangleParticleSpec { };
        var lineParticleSpec = new LineParticleSpec { };
        var quadParticleSpec = new QuadParticleSpec { };
        var bonusParticleSpec = new BonusParticleSpec { };
        particles.init(1024, triangleParticleSpec, lineParticleSpec, quadParticleSpec, bonusParticleSpec);
        bonusParticles.init(256, triangleParticleSpec, lineParticleSpec, quadParticleSpec, bonusParticleSpec);
        gameState.init();
        title.setMode(preference.lastMode);
        title.init_0();
        playerSpec.init();
        loadLastReplay();
    }

    public void start_0()
    {
        startTitle();
    }

    public void startInGame(int mode)
    {
        gameState.startInGame((int)mode);
        _ = player.replayMode(false);
        pad.startRecord();
        var data = new ReplayData { inputRecord = pad.inputRecord, seed = rand.nextInt32() };
        replayData = data;
        clearAll();
        field.setUp_0();
        player.setUp_0();
        stage.start_1(data.seed);
        Sound.clearMarkedSes();
        Sound.playBgm();
    }

    public void startTitle()
    {
        startReplay_0();
        title.start_0();
    }

    public void startReplay_0()
    {
        gameState.startTitle();
        if (replayData is { } recorded)
        {
            _ = player.replayMode(true);
            pad.startReplay_1(recorded.inputRecord);
        }

        clearAll();
        field.setUp_0();
        if (replayData is { } replay)
        {
            _ = gameState.mode_1(replay.mode);
            gameState.setExtendScore();
            _ = gameState.inReplay(true);
            player.setUp_0();
            stage.start_1(replay.seed);
        }
        else
        {
            field.setEyePos(new Vector { x = 0, y = 0 });
        }

        Sound.clearMarkedSes();
        Sound.haltBgm();
    }

    public void clearAll()
    {
        enemies.clear();
        bullets.clear();
        particles.clear();
        bonusParticles.clear();
        pillars.clear();
    }

    public void breakLoop()
    {
    }

    public void move_0()
    {
        gameState.move_0();
        field.move_0();
        if (gameState.isInGame() || replayData != null)
        {
            if ((!((gameState.paused()))))
            {
                stage.move_0();
                pillars.move_0();
                player.move_0();
                enemies.move_0();
                bullets.move_0();
                particles.move_0();
                bonusParticles.move_0();
            }
        }

        if (gameState.isTitle())
            title.move_0();
    }

    public void handleSound()
    {
        Sound.playMarkedSes();
    }

    public void addSlowdownRatio(float sr)
    {
        slowdownRatio = slowdownRatio + (sr);
    }

    public void draw_0()
    {
        List<float> model = field.setLookAt();
        List<float>? color = null; Blend? blend = GlBlend.SrcAlphaOne;
        if (gameState.isInGame() || replayData != null)
        {
            pillars.drawOutside(model, color, blend);
            field.drawBack(model, color, blend);
            enemies.drawPillarBack(model, color, blend);
            pillars.drawCenter(model, color, blend);
            enemies.drawBack(model, color, blend);
            field.drawFront(model, color, blend);
            particles.draw_0(model, color, blend);
            bonusParticles.draw_0(model, color, blend);
            enemies.drawFront(model, color, blend);
            player.draw_0(model, color, blend);
            bullets.draw_0(model, color, blend);
            model = field.beginDrawingFront();
            gameState.draw_0(model, color, blend);
            if (gameState.isTitle())
                title.draw_0(model, color, blend);
            player.drawState_0(model, color, blend);
            model = field.resetLookAt();
            gameState.drawLeft(model, color, blend);
        }
        else
        {
            pillars.drawOutside(model, color, blend);
            field.drawBack(model, color, blend);
            field.drawFront(model, color, blend);
            model = field.beginDrawingFront();
            if (gameState.isTitle())
                title.draw_0(model, color, blend);
        }
    }

    public string savedReplay = "";
    public float slowdownRatio = 0;
    public void saveLastReplay()
    {
        if (replayData is not { } data)
            return;
        data.score = gameState.score;
        data.mode = gameState.mode_0();
        data.stageRandomized = stage.randomized;
        savedReplay = data.encode();
        GameSave.Save("replay", savedReplay);
    }

    public void loadLastReplay()
    {
        replayData = null;
        if (savedReplay == "")
            return;
        ReplayData data = new ReplayData { };
        if (!((data.decode(savedReplay))))
            return;
        replayData = data;
        _ = gameState.lastGameScore(data.score);
        _ = gameState.lastGameMode(data.mode);
        stage.randomized = data.stageRandomized;
    }
}

class GameState
{
    public const int MODE_NUM = 3;
    public static List<string> MODE_NAME = [
        "CLASSIC",
        " BASIC ",
        "MODERN"
    ];
    public static bool stageRandomized = false;
    public const int MAX_LEFT = 4;
    public int scene = 0;
    public int score = 0;
    public int _lastGameScore = 0;
    public int _lastGameMode = 0;
    public int nextExtendScore = 0;
    public float _multiplier = 0;
    public int left = 0;
    public bool escPressed = false;
    public bool pPressed = false;
    public bool _paused = false;
    public int pauseCnt = 0;
    public bool _isGameOver = false;
    public int gameOverCnt = 0;
    public MeshShape playerShape = new MeshShape { builder = new PlayerShape { } };
    public MeshShape playerLineShape = new MeshShape { builder = new PlayerLineShape { } };
    public bool _inReplay = false;
    public int _mode = 0;
    public int extendScore = 0;
    public int proximityMultiplier = 0;
    public int pmDispCnt = 0;

    public void init()
    {
        clear();
        _lastGameScore = -1;
    }

    public void startInGame(int m)
    {
        var stage = Game.manager.stage;
        var preference = Game.manager.preference;
        scene = GameStateScene.IN_GAME;
        clear();
        _mode = m;
        left = 2;
        setExtendScore();
        _lastGameScore = -1;
        preference.setMode(_mode);
        stage.randomized = stageRandomized;
    }

    public void setExtendScore()
    {
        switch (_mode)
        {
            case GameStateMode.CLASSIC:
                extendScore = 100000;
                break;
            case GameStateMode.BASIC or GameStateMode.MODERN:
                extendScore = 1000000;
                break;
            default:
                break;
        }

        nextExtendScore = extendScore;
    }

    public void startTitle()
    {
        scene = GameStateScene.TITLE;
        clear();
        left = 2;
    }

    public void clear()
    {
        score = 0;
        _multiplier = 1.0f;
        left = 0;
        gameOverCnt = 0;
        _paused = false;
        _isGameOver = false;

        _inReplay = false;
        pmDispCnt = 0;
    }

    public void startGameOver()
    {
        var preference = Game.manager.preference;
        if ((!((isInGameAndNotGameOver()))))
            return;
        _isGameOver = true;
        gameOverCnt = 0;
        Sound.fadeBgm();
        _lastGameScore = score;
        _lastGameMode = mode_0();
        preference.recordResult(score, _mode);
        preference.save();
    }

    public void startGameOverWithoutRecording()
    {
        if (_isGameOver)
            return;
        _isGameOver = true;
        gameOverCnt = 0;
        Sound.fadeBgm();
    }

    public void backToTitle()
    {
        var frame = Game.manager;
        if (isTitle())
        {
            frame.startReplay_0();
            return;
        }

        if (gameOverCnt > 120)
        {
            frame.saveLastReplay();
            frame.startTitle();
        }
    }

    public void move_0()
    {
        var frame = Game.manager;
        handleEscKey();
        if (isInGameAndNotGameOver())
        {
            handlePauseKey();
            if (_paused)
            {
                pauseCnt++;
                return;
            }
        }

        if (isInGame())
        {
            if (!((_isGameOver)))
            {
                frame.handleSound();
            }
            else
            {
                gameOverCnt++;
                if (gameOverCnt < 60)
                    frame.handleSound();
                if (gameOverCnt > 1000)
                    backToTitle();
            }
        }
        else
        {
            if (_inReplay)
                frame.handleSound();
            if (_isGameOver)
            {
                gameOverCnt++;
                if (((_inReplay)) && ((gameOverCnt < 60)))
                    frame.handleSound();
                if (gameOverCnt > 120)
                    backToTitle();
            }
        }

        if (pmDispCnt > 0)
            pmDispCnt--;
    }

    public void handleEscKey()
    {
        var frame = Game.manager;
        if (frame.pad.escape)
        {
            if (!((escPressed)))
            {
                escPressed = true;
                if (scene == GameStateScene.IN_GAME)
                {
                    frame.loadLastReplay();
                    frame.startTitle();
                }
                else
                {
                    frame.breakLoop();
                }
            }
        }
        else
        {
            escPressed = false;
        }
    }

    public void handlePauseKey()
    {
        var frame = Game.manager;
        if (frame.pad.pause)
        {
            if (!((pPressed)))
            {
                pPressed = true;
                _paused = !((_paused));
                pauseCnt = 0;
            }
        }
        else
        {
            pPressed = false;
        }
    }

    public void addScore_2(int sc, bool noMultiplier = false)
    {
        if (!((_isGameOver)))
        {
            if (noMultiplier)
                score = score + (sc);
            else
                score = GameMath.integer(score + (sc * _multiplier));
            if (score >= nextExtendScore)
            {
                if (left < MAX_LEFT)
                {
                    left++;
                    Sound.playSe("extend.wav");
                }

                nextExtendScore = nextExtendScore + (extendScore);
                if (_mode == GameStateMode.MODERN)
                    extendScore = extendScore + (1000000);
            }
        }
    }

    public void addMultiplier(float mp)
    {
        if (!((_isGameOver)))
            _multiplier = _multiplier + (mp);
    }

    public void mulMultiplier(float mp)
    {
        if (!((_isGameOver)))
        {
            _multiplier = _multiplier * (mp);
            if (_multiplier < 1)
                _multiplier = 1;
        }
    }

    public void setProximityMultiplier(int pm)
    {
        proximityMultiplier = pm;
        pmDispCnt = 60;
    }

    public void destroyedPlayer()
    {
        left--;
        if (left < 0)
        {
            if (isInGame())
                startGameOver();
            else
                startGameOverWithoutRecording();
        }
    }

    public void countShotFired()
    {
        var stage = Game.manager.stage;
        stage.countShotFired();
    }

    public void countShotHit()
    {
        var stage = Game.manager.stage;
        stage.countShotHit();
    }

    public void draw_0(List<float> model, List<float>? color, Blend? blend)
    {
        var stage = Game.manager.stage;
        Letter.drawNum(model, color, blend, score, 132, 5, 7);
        Letter.drawNum(model, color, blend, nextExtendScore, 134, 25, 5);
        if (_lastGameScore >= 0)
        {
            Letter.drawNum(model, color, blend, _lastGameScore, 360, 5, 7);
        }

        Letter.drawNum(model, color, blend, GameMath.integer((_multiplier * 100)), 626, 4, 9, 3, 33, 2);
        if (pmDispCnt > 0)
            Letter.drawNum(model, color, blend, proximityMultiplier, 626, 30, 7, 0, 33);
        stage.drawPhaseNum(model, color, blend);
        if (isInGame())
        {
            if (!((_isGameOver)))
                stage.draw_0(model, color, blend);
            if (_isGameOver)
            {
                if (gameOverCnt > 60)
                {
                    Letter.drawString(model, color, blend, "GAME OVER", 214, 200, 12);
                    stage.drawGameover(model, color, blend);
                }
            }
            else if (_paused)
            {
                if (pauseCnt % 120 < 60)
                    Letter.drawString(model, color, blend, "PAUSE", 290, 420, 7);
            }

            Letter.drawString(model, color, blend, GameState.MODE_NAME[mode_0()], 540, 400, 5);
        }
    }

    public void drawLeft(List<float> model, List<float>? color, Blend? blend)
    {
        for (int i = 0; i < left; i++)
        {
            List<float> parent1 = model;
            model = Transform.Translate(model, -10.2f + i, -7.5f, -10);
            model = Transform.Scale(model, 0.6f, 0.6f, 0.6f);
            playerShape.draw_0(model, color, blend);
            color = [0, 0, 0, 1];
            playerLineShape.draw_0(model, color, blend);
            model = parent1;
        }
    }

    public bool isInGame()
    {
        return (scene == GameStateScene.IN_GAME);
    }

    public bool isInGameAndNotGameOver()
    {
        return (((scene == GameStateScene.IN_GAME)) && ((!((_isGameOver)))));
    }

    public bool isTitle()
    {
        return (scene == GameStateScene.TITLE);
    }

    public bool isGameOver()
    {
        return _isGameOver;
    }

    public bool paused()
    {
        return _paused;
    }

    public float multiplier()
    {
        return _multiplier;
    }

    public bool inReplay(bool v)
    {
        _inReplay = v;
        return _inReplay;
    }

    public int lastGameScore(int v)
    {
        _lastGameScore = v;
        return _lastGameScore;
    }

    public int lastGameMode(int v)
    {
        _lastGameMode = v;
        return _lastGameMode;
    }

    public int mode_0()
    {
        return _mode;
    }

    public int mode_1(int v)
    {
        _mode = v;
        return _mode;
    }
}

static class GameStateMode
{
    public const int CLASSIC = 0;
    public const int BASIC = 1;
    public const int MODERN = 2;
}

static class GameStateScene
{
    public const int TITLE = 0;
    public const int IN_GAME = 1;
}
