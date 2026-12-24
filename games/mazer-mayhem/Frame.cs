// Copyright 2008 Kenta Cho. Some rights reserved.

class MmFrame
{
    const float slowdownStartObjectNum = 150.0f;
    static readonly Random random = new Random { };
    public Pad pad = new Pad { };
    int randomSeed = 0;
    public Field field = new Field { };
    public WallPool walls = new WallPool { };
    public TurretPool turrets = new TurretPool { };
    public BulletPool bullets = new BulletPool { };
    public BallPool balls = new BallPool { };
    public ParticlePool particles = new ParticlePool { };
    public BonusPool bonuses = new BonusPool { };
    // 次の step に加える particle と bonus
    public ActorPool<Particle> addedParticles = new ActorPool<Particle> { Capacity = 256 };
    public ActorPool<Bonus> addedBonuses = new ActorPool<Bonus> { Capacity = 360 };
    public Player player = new Player { };
    public ShotPool shots = new ShotPool { };
    public GrenadePool grenades = new GrenadePool { };
    public BoardPool playerBoards = new BoardPool { };
    public BoardPool ballBoards = new BoardPool { };
    public Stage stage = new Stage { };
    public float cnt = 0;
    float phase = 0;
    float replaySeconds = 0;
    public float StepSeconds = 0;
    public void Advance(float seconds)
    {
        if (!(seconds > 0)) return;
        float remaining = Math.Min(seconds, 0.1f);
        if (state == MmFrameGameState.Title && replay.IsAvailable)
        {
            replaySeconds += remaining;
            while (replaySeconds + 0.00001f >= replay.NextSeconds())
            {
                StepSeconds = replay.NextSeconds();
                replaySeconds -= StepSeconds;
                AdvanceStep(replay.NextStep(), true);
                if (state != MmFrameGameState.Title) break;
            }
        }
        else
        {
            while (remaining > 0.0000001f)
            {
                float step = Math.Min(remaining / Interval(), 1);
                StepSeconds = step * Interval();
                remaining -= StepSeconds;
                AdvanceStep(step, false);
            }
        }
        SimulationTime.Step = 1;
        SimulationTime.Emit = true;
        SimulationTime.Variable = false;
    }
    void AdvanceStep(float step, bool playback)
    {
        SimulationTime.Step = step;
        phase += step;
        bool emit = phase >= 1 - 0.0001f;
        if (emit) phase -= 1;
        SimulationTime.Emit = playback ? replay.NextEmit() : emit;
        SimulationTime.Variable = true;
        Update();
    }
    public float storedPauseCnt = 0;
    public MmFrameGameState state = MmFrameGameState.Title;
    List<List<string>> stageData = [];
    Title title = new Title { };
    bool bPressed = false;
    bool sPressed = false;
    public Record entry = new Record { };
    public Replay replay = new Replay { };
    public Sound sound = new Sound { };
    float delayRatio = 0;

    public void LoadContent()
    {
        random.SetSeed(1);
        SetLightVector(new Vector4(0.4f, 0.2f, 0.6f, 0));
        ProjMatrix = Matrix.CreatePerspectiveFieldOfView(Math.PI / 2, 640f / 480f, 0.1f, 100000);
        Letter.Load();
        stageData = MmData.Stages();
        entry.Load();
        particles.Init();
        walls.Init();
        stage.Init();
        playerBoards.Init();
        ballBoards.Init();
        player.Init();
        bonuses.Init();
        bullets.Init();
        balls.Init();
        shots.Init();
        grenades.Init();
        title.Init();
        StartTitle();
    }

    public void StartTitle()
    {
        phase = 0; replaySeconds = 0;
        state = MmFrameGameState.Title;
        randomSeed = replay.RandomSeed;
        Start();
        storedPauseCnt = -1;
        if (replay.IsAvailable)
            player.StartReplay();
        title.Start();
        sound.StopBgm();
    }

    public void StartInGame()
    {
        phase = 0; replaySeconds = 0;
        state = MmFrameGameState.InGame;
        randomSeed = random.Next();
        replay.RandomSeed = randomSeed;
        Start();
        storedPauseCnt = -1;
        sPressed = true;
        replay.StartRecord();
    }

    public void StartGameover()
    {
        sound.FadeoutBgm();
    }

    public void Start()
    {
        Stage.SetRandomSeed(randomSeed);
        ParticlePool.SetRandomSeed(randomSeed);
        BallPool.SetRandomSeed(randomSeed);
        Player.SetRandomSeed(randomSeed);
        BonusPool.SetRandomSeed(randomSeed);
        ClearActorPools();
        stage.CreateMaze(stageData[0]);
        field.Initiazlize();
        player.Start();
        cnt = 0;
        bPressed = true;
        delayRatio = 1.0f;
    }

    void ClearActorPools()
    {
        walls.ClearAll();
        bullets.ClearAll();
        turrets.ClearAll();
        balls.ClearAll();
        particles.ClearAll();
        addedParticles.Clear();
        bonuses.ClearAll();
        addedBonuses.Clear();
        shots.ClearAll();
        grenades.ClearAll();
        playerBoards.ClearAll();
        ballBoards.ClearAll();
    }

    public void Update()
    {
        int an = bullets.Length() + GameMath.integer(bonuses.Length() * 0.66f);
        if (an > slowdownStartObjectNum)
            delayRatio = 1.0f + (an - slowdownStartObjectNum) / slowdownStartObjectNum;
        else
            delayRatio = 1.0f;
        entry.Update();
        sound.Update();
        pad.Update();
        bool bp = false;
        if (pad.ButtonBack())
        {
            if (!bPressed)
                bp = true;
            bPressed = true;
        }
        else
        {
            bPressed = false;
        }

        cnt += SimulationTime.Step;
        switch (state)
        {
            case MmFrameGameState.Title:
                if (bp)
                {
                    Exit();
                    return;
                }

                if (replay.IsAvailable)
                    UpdateInGame();
                else
                    field.Deg += 0.002f * SimulationTime.Step;
                title.Update();
                break;
            case MmFrameGameState.InGame:
                if (bp)
                {
                    StartTitle();
                    return;
                }

                if (pad.ButtonStart())
                {
                    if (!sPressed)
                    {
                        sPressed = true;
                        if (storedPauseCnt < 0)
                            storedPauseCnt = 0;
                        else
                            storedPauseCnt = -1;
                    }
                }
                else
                {
                    sPressed = false;
                }

                if (storedPauseCnt >= 0)
                    storedPauseCnt += SimulationTime.Step;
                UpdateInGame();
                break;
        }
    }

    void UpdateInGame()
    {
        if (storedPauseCnt < 0)
        {
            addedParticles.AddToForced(particles.pool);
            addedBonuses.AddTo(bonuses.pool);
            playerBoards.Gc();
            ballBoards.Gc();
            shots.Gc();
            grenades.Gc();
            walls.Gc();
            balls.Gc();
            bullets.Gc();
            turrets.Gc();
            bonuses.Gc();
            particles.Gc();
        }

        UpdateActors(0);
        UpdateActors(1);
        UpdateActors(2);
        if (storedPauseCnt < 0)
        {
            player.Update();
            if (SimulationTime.Variable) field.UpdateScreenOffset();
        }
    }

    public void UpdateActors(int threadId)
    {
        switch (threadId)
        {
            case 0:
                if (storedPauseCnt >= 0)
                    break;
                stage.Update();
                playerBoards.Update();
                ballBoards.Update();
                walls.Update();
                balls.CheckCollisions();
                walls.CheckCollisions(balls);
                balls.Update();
                balls.UpdateTurrets();
                bullets.Update();
                shots.Update();
                grenades.Update();
                break;
            case 1:
                player.UpdateStateShape();
                if (storedPauseCnt >= 0)
                    break;
                bonuses.Update();
                break;
            case 2:
                if (storedPauseCnt >= 0)
                    break;
                particles.Update();
                break;
            default:
                break;
        }
    }

    public void Draw()
    {
        switch (state)
        {
            case MmFrameGameState.Title:
                if (replay.IsAvailable)
                    DrawInGame();
                else
                    DrawField();
                title.Draw();
                break;
            case MmFrameGameState.InGame:
                DrawInGame();
                break;
        }
    }

    void DrawField()
    {
        field.SetEyePosition();
        EffectColor = new Vector4(0.5f, 0.5f, 1.0f, 0.75f);
        BlurColor = new Vector4(0, 0, 0.5f, 0.7f);
        BlurThickness = 0.05f;
        walls.Draw();
        ChangeTechnique("SimpleFogTech");
        stage.Draw();
    }

    void DrawInGame()
    {
        field.SetEyePosition();
        EffectColor = new Vector4(1, 0.5f, 0.25f, 1.0f);
        BlurColor = new Vector4(0, 0, 0, 0.5f);
        BlurThickness = 0.1f;
        balls.Draw();
        player.Draw();
        EffectColor = new Vector4(0.5f, 0.5f, 1.0f, 0.75f);
        BlurColor = new Vector4(0, 0, 0.5f, 0.7f);
        BlurThickness = 0.05f;
        walls.Draw();
        Vector4 lv = LightVector;
        lv = lv with { Z = lv.Z * -1 };
        SetLightVector(lv);
        EffectColor = new Vector4(1, 0.5f, 0.25f, 0.4f);
        BlurColor = new Vector4(0, 0, 0, 0.8f);
        BlurThickness = 0.1f;
        balls.DrawReflection();
        lv = lv with { Z = lv.Z * -1 };
        SetLightVector(lv);
        ChangeTechnique("BoardTech");
        DepthEnabled = false;
        playerBoards.Draw();
        ballBoards.Draw();
        DepthEnabled = true;
        ChangeTechnique("BlurTech");
        EffectColor = new Vector4(0.5f, 0.5f, 0.5f, 0.2f);
        BlurColor = new Vector4(0.1f, 0.1f, 0.1f, 0.1f);
        BlurThickness = 0.2f;
        grenades.Draw();
        float bc = (Math.Sin((cnt % 60) * (Math.PI * 2 / 60)) + 1.0f) / 2;
        EffectColor = new Vector4(0.5f + bc * 0.5f, 0.25f + bc * 0.75f, 0.75f + bc * 0.25f, 1.0f);
        bullets.Draw();
        EffectColor = new Vector4(0.75f, 1, 0.5f, 0.3f);
        BlurColor = new Vector4(0.5f, 1, 0, 0.6f);
        BlurThickness = 0.2f;
        bonuses.Draw();
        ChangeTechnique("SimpleFogTech");
        stage.Draw();
        ChangeTechnique("SimpleTech");
        particles.Draw();
        shots.Draw();
        grenades.DrawBurst();
        bullets.DrawShadow();
        ChangeTechnique("BoardTech");
        DepthEnabled = false;
        LookAt(new Vector3(0, 0, -1), Vector3.Zero, Vector3.Up);
        balls.DrawState();
        player.DrawState();
        DepthEnabled = true;
    }

    public bool Hud = false;
    public void LookAt(Vector3 from, Vector3 to, Vector3 up)
    {
        Hud = from.X == 0 && from.Y == 0 && from.Z == -1 && to.X == 0 && to.Y == 0 && to.Z == 0;
        ViewMatrix = Matrix.CreateLookAt(from, to, up);
    }

    public void SetLightVector(Vector4 value)
    {
        LightVector = value.Normalize();
    }

    public int PauseCnt()
    {
        return (int)storedPauseCnt;
    }

    public bool IsInGame()
    {
        return (state == MmFrameGameState.InGame);
    }

    // 次に描く形の値
    public Matrix WorldMatrix = new Matrix { };
    public Matrix ViewMatrix = new Matrix { };
    public Matrix ProjMatrix = new Matrix { };
    public Vector4 LightVector = Vector4.Zero;
    public Vector4 EffectColor = new Vector4(1, 1, 1, 1);
    public Vector4 BlurColor = Vector4.Zero;
    public Vector4 Velocity = Vector4.Zero;
    public float BlurThickness = 0;
    public bool DepthEnabled = true;
    public string Technique = "BlurLightingTech";
    public void ChangeTechnique(string name)
    {
        Technique = name;
    }

    public void Exit()
    {
        MmPreference.Save(entry);
        Scene.End();
    }

    public float Interval()
    {
        return delayRatio / 60f;
    }

    public void Render()
    {
        Technique = "BlurLightingTech";
        DepthEnabled = true;
        MmRender.Begin();
        Draw();
    }

    public void Seed(int seed)
    {
        random.SetSeed(seed);
    }

    public void LoadScores(string text)
    {
        MmPreference.Load(entry, text);
    }

    public void SaveScores()
    {
        MmPreference.Save(entry);
    }
}

enum MmFrameGameState
{
    Title,
    InGame,
}

static class MmFrameGameStateNumbers
{
    public static int Number(this MmFrameGameState name) => name switch
    {
        MmFrameGameState.Title => 0,
        MmFrameGameState.InGame => 1,
    };
}
