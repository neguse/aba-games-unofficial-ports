// Copyright 2006 Kenta Cho. Some rights reserved.
using Lub;

class Frame
{
    public const string LAST_REPLAY_FILE_NAME = "last.rpl";
    // TODO(tcs): give pad a value
    public RecordablePad pad;
    // TODO(tcs): give field a value
    public Field field;
    // TODO(tcs): give player a value
    public Player player;
    // TODO(tcs): give playerSpec a value
    public PlayerSpec playerSpec;
    // TODO(tcs): give enemies a value
    public EnemyPool enemies;
    // TODO(tcs): give bullets a value
    public BulletPool bullets;
    // TODO(tcs): give particles a value
    public ParticlePool particles;
    // TODO(tcs): give bonusParticles a value
    public ParticlePool bonusParticles;
    // TODO(tcs): give pillars a value
    public PillarPool pillars;
    // TODO(tcs): give stage a value
    public Stage stage;
    // TODO(tcs): give title a value
    public Title title;
    // TODO(tcs): give preference a value
    public Preference preference;
    // TODO(tcs): give gameState a value
    public GameState gameState;
    // TODO(tcs): give replayData a value
    public ReplayData replayData;
    // TODO(tcs): give rand a value
    public TitanionRand rand;
    public void init_0()
    {
        Sound.load_0();
        preference = Preference.Make();
        Letter.init_0();
        pad = new RecordablePad { };
        field = Field.Make(this);
        enemies = EnemyPool.Make(128);
        _ = enemies.field(field);
        bullets = BulletPool.Make(1024);
        pillars = PillarPool.Make(48);
        TriangleParticleSpec triangleParticleSpec = TriangleParticleSpec.Make(field);
        LineParticleSpec lineParticleSpec = new LineParticleSpec { field = field };
        QuadParticleSpec quadParticleSpec = new QuadParticleSpec { field = field };
        BonusParticleSpec bonusParticleSpec = new BonusParticleSpec { field = field };
        particles = ParticlePool.Make(1024, [triangleParticleSpec, lineParticleSpec, quadParticleSpec, bonusParticleSpec]);
        bonusParticles = ParticlePool.Make(256, [triangleParticleSpec, lineParticleSpec, quadParticleSpec, bonusParticleSpec]);
        triangleParticleSpec.setParticles(particles);
        gameState = GameState.Make(this, preference);
        title = Title.Make(preference, pad, this);
        title.setMode(preference.lastMode);
        title.init_0();
        playerSpec = PlayerSpec.Make(pad, gameState, field, enemies, bullets, particles);
        player = Player.Make(playerSpec);
        triangleParticleSpec.setPlayer(player);
        lineParticleSpec.setPlayer(player);
        quadParticleSpec.setPlayer(player);
        bonusParticleSpec.setPlayer(player);
        stage = Stage.Make(field, enemies, bullets, player, particles, bonusParticles, pillars, gameState);
        gameState.setStage(stage);
        rand = Titanionnew Rand { };
        loadLastReplay();
    }

    public void quit()
    {
        title.close();
        playerSpec.close();
        gameState.close();
        stage.close();
        Letter.close();
    }

    public void start_0()
    {
        startTitle();
    }

    public void startInGame(int mode)
    {
        gameState.startInGame((int)mode);
        _ = player.replayMode(false);
        RecordablePad rp = pad;
        rp.startRecord();
        replayData = new ReplayData { };
        replayData.inputRecord = rp.inputRecord;
        replayData.seed = rand.nextInt32();
        clearAll();
        field.set_0();
        player.set_0();
        stage.start_1(replayData.seed);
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
        if ((replayData) != null)
        {
            _ = player.replayMode(true);
            RecordablePad rp = pad;
            rp.startReplay_1(replayData.inputRecord);
        }

        clearAll();
        field.set_0();
        if ((replayData) != null)
        {
            _ = gameState.mode_1((int)replayData.mode);
            gameState.setExtendScore();
            _ = gameState.inReplay(true);
            player.set_0();
            stage.start_1(replayData.seed);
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
        if ((((gameState.isInGame())) || (((replayData) != null))))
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
        List<float> color = null; Blend? blend = GlBlend.SrcAlphaOne;
        if ((((gameState.isInGame())) || (((replayData) != null))))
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
        replayData.score = gameState.score;
        replayData.mode = gameState.mode_0();
        replayData.stageRandomized = stage.randomized;
        savedReplay = replayData.encode();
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
    public required Frame frame;
    public required Preference preference;
    public int scene = 0;
    // TODO(tcs): give stage a value
    public Stage stage;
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
    public required MeshShape playerShape;
    public required MeshShape playerLineShape;
    public bool _inReplay = false;
    public int _mode = 0;
    public int extendScore = 0;
    public int proximityMultiplier = 0;
    public int pmDispCnt = 0;
    public static GameState Make(Frame frame, Preference preference)
    {
        var made = new GameState
        {
            frame = frame,
            preference = preference,
            playerShape = MeshShape.Make(new PlayerShape { }),
            playerLineShape = MeshShape.Make(new PlayerLineShape { }),
        };
        made.clear();
        made._lastGameScore = -1;
        return made;
    }

    public void setStage(Stage stage)
    {
        this.stage = stage;
    }

    public void close()
    {
        playerShape.close();
        playerLineShape.close();
    }

    public void startInGame(int m)
    {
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
        {
            _paused = false;
            _isGameOver = _paused;
        }

        _inReplay = false;
        pmDispCnt = 0;
    }

    public void startGameOver()
    {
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
        stage.countShotFired();
    }

    public void countShotHit()
    {
        stage.countShotHit();
    }

    public void draw_0(List<float> model, List<float> color, Blend? blend)
    {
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

    public void drawLeft(List<float> model, List<float> color, Blend? blend)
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
