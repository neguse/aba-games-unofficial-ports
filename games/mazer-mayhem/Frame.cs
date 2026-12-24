// Copyright 2008 Kenta Cho. Some rights reserved.
using Lub;

class MmFrame
{
    const float slowdownStartObjectNum = 150.0f;
    // TODO(tcs): a field cannot start with a call: set it in Init(), or let Random be made with new
    static Random random = Random.Make();
    Vector4 storedLightVector = new Vector4 { };
    Color storedBackgroundColor = new Color { };
    // TODO(tcs): give pad a value
    Pad pad;
    Int32 randomSeed = 0;
    // TODO(tcs): give field a value
    Field field;
    // TODO(tcs): give walls a value
    WallPool walls;
    // TODO(tcs): give turrets a value
    TurretPool turrets;
    // TODO(tcs): give bullets a value
    BulletPool bullets;
    // TODO(tcs): give balls a value
    public BallPool balls;
    // TODO(tcs): give particles a value
    ParticlePool particles;
    // TODO(tcs): give addedParticles a value
    ParticlePool addedParticles;
    // TODO(tcs): give bonuses a value
    BonusPool bonuses;
    // TODO(tcs): give addedBonuses a value
    BonusPool addedBonuses;
    // TODO(tcs): give player a value
    public Player player;
    // TODO(tcs): give shots a value
    ShotPool shots;
    // TODO(tcs): give grenades a value
    public GrenadePool grenades;
    // TODO(tcs): give playerBoards a value
    BoardPool playerBoards;
    // TODO(tcs): give ballBoards a value
    BoardPool ballBoards;
    // TODO(tcs): give stage a value
    public Stage stage;
    float cnt = 0;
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
    // TODO(tcs): give title a value
    Title title;
    bool bPressed = false;
    bool sPressed = false;
    // TODO(tcs): give entry a value
    public Record entry;
    // TODO(tcs): give replay a value
    Replay replay;
    // TODO(tcs): give sound a value
    Sound sound;
    float delayRatio = 0;
    int storedScreenWidth = 0;
    int storedScreenHeight = 0;
    public void LoadContent()
    {
        // TODO(tcs): LightVector is a method now: set it with a method of its own
        LightVector() = new Vector4 { X = 0.4f, Y = 0.2f, Z = 0.6f, W = 0 };
        // TODO(tcs): BackgroundColor is a method now: set it with a method of its own
        BackgroundColor() = new Color { R = 210, G = 210, B = 210, A = 255 };
        storedScreenWidth = 640;
        storedScreenHeight = 480;
        storedProjMatrix = (Matrix.CreatePerspectiveFieldOfView(Math.PI / 2, 640f / 480f, 0.1f, 100000)).Copy();
        BallShape.Init();
        Letter.Load();
        stageData = MmData.Stages();
        InitializeActors();
        StartTitle();
    }

    void InitializeActors()
    {
        pad = new Pad { };
        replay = new Replay { };
        entry = new Record { };
        entry.Load();
        sound = new Sound { };
        sound.Initialize();
        field = Field.Make(this, pad);
        particles = ParticlePool.Make(512, this);
        addedParticles = ParticlePool.Make(256, null);
        walls = WallPool.Make(128, this, field);
        stage = Stage.Make(this, walls, sound);
        playerBoards = BoardPool.Make(4, this);
        ballBoards = BoardPool.Make(4, this);
        player = Player.Make(this, field, pad, stage, walls, playerBoards, ballBoards, addedParticles, entry, replay, sound);
        bonuses = BonusPool.Make(360, this, player);
        addedBonuses = BonusPool.Make(360, null, null);
        bullets = BulletPool.Make(360, this, field, walls, addedParticles, addedBonuses, player);
        turrets = TurretPool.Make(128, bullets);
        balls = BallPool.Make(64, this, turrets, bullets, addedParticles, addedBonuses, player, field, stage, sound);
        shots = ShotPool.Make(64, this, field, balls, walls, addedParticles, addedBonuses, player, sound);
        grenades = GrenadePool.Make(8, this, balls, addedParticles, bullets, sound);
        stage.SetParams(player, balls, turrets, bullets);
        player.SetParams(balls, bullets, shots, grenades);
        turrets.SetParams(balls);
        bullets.SetParams(turrets, balls);
        title = Title.Make(this, pad, entry);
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
        stage.CreateMaze(stageData[(0)]);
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
        addedParticles.ClearAll();
        bonuses.ClearAll();
        addedBonuses.ClearAll();
        shots.ClearAll();
        grenades.ClearAll();
        playerBoards.ClearAll();
        ballBoards.ClearAll();
    }

    public void Update()
    {
        int an = bullets.Length() + GameMath.integer((bonuses.Length() * 0.66f));
        if (an > slowdownStartObjectNum)
            delayRatio = 1.0f + ((float)an - slowdownStartObjectNum) / slowdownStartObjectNum;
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
            addedParticles.AddToForced(particles);
            addedBonuses.AddTo(bonuses);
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
        // TODO(tcs): EffectColor is a method now: set it with a method of its own
        EffectColor() = new Vector4 { X = 0.5f, Y = 0.5f, Z = 1.0f, W = 0.75f };
        // TODO(tcs): BlurColor is a method now: set it with a method of its own
        BlurColor() = new Vector4 { X = 0, Y = 0, Z = 0.5f, W = 0.7f };
        // TODO(tcs): BlurThickness is a method now: set it with a method of its own
        BlurThickness() = 0.05f;
        walls.Draw();
        ChangeTechnique("SimpleFogTech");
        stage.Draw();
    }

    void DrawInGame()
    {
        field.SetEyePosition();
        // TODO(tcs): EffectColor is a method now: set it with a method of its own
        EffectColor() = new Vector4 { X = 1, Y = 0.5f, Z = 0.25f, W = 1.0f };
        // TODO(tcs): BlurColor is a method now: set it with a method of its own
        BlurColor() = new Vector4 { X = 0, Y = 0, Z = 0, W = 0.5f };
        // TODO(tcs): BlurThickness is a method now: set it with a method of its own
        BlurThickness() = 0.1f;
        balls.Draw();
        player.Draw();
        // TODO(tcs): EffectColor is a method now: set it with a method of its own
        EffectColor() = new Vector4 { X = 0.5f, Y = 0.5f, Z = 1.0f, W = 0.75f };
        // TODO(tcs): BlurColor is a method now: set it with a method of its own
        BlurColor() = new Vector4 { X = 0, Y = 0, Z = 0.5f, W = 0.7f };
        // TODO(tcs): BlurThickness is a method now: set it with a method of its own
        BlurThickness() = 0.05f;
        walls.Draw();
        Vector4 lv = (storedLightVector).Copy();
        lv.Z *= -1;
        // TODO(tcs): LightVector is a method now: set it with a method of its own
        LightVector() = (lv).Copy();
        // TODO(tcs): EffectColor is a method now: set it with a method of its own
        EffectColor() = new Vector4 { X = 1, Y = 0.5f, Z = 0.25f, W = 0.4f };
        // TODO(tcs): BlurColor is a method now: set it with a method of its own
        BlurColor() = new Vector4 { X = 0, Y = 0, Z = 0, W = 0.8f };
        // TODO(tcs): BlurThickness is a method now: set it with a method of its own
        BlurThickness() = 0.1f;
        balls.DrawReflection();
        lv.Z *= -1;
        // TODO(tcs): LightVector is a method now: set it with a method of its own
        LightVector() = (lv).Copy();
        ChangeTechnique("BoardTech");
        DepthEnabled = false;
        playerBoards.Draw();
        ballBoards.Draw();
        DepthEnabled = true;
        ChangeTechnique("BlurTech");
        // TODO(tcs): EffectColor is a method now: set it with a method of its own
        EffectColor() = new Vector4 { X = 0.5f, Y = 0.5f, Z = 0.5f, W = 0.2f };
        // TODO(tcs): BlurColor is a method now: set it with a method of its own
        BlurColor() = new Vector4 { X = 0.1f, Y = 0.1f, Z = 0.1f, W = 0.1f };
        // TODO(tcs): BlurThickness is a method now: set it with a method of its own
        BlurThickness() = 0.2f;
        grenades.Draw();
        float bc = (Math.Sin((cnt % 60) * (Math.PI * 2 / 60)) + 1.0f) / 2;
        // TODO(tcs): EffectColor is a method now: set it with a method of its own
        EffectColor() = new Vector4 { X = 0.5f + bc * 0.5f, Y = 0.25f + bc * 0.75f, Z = 0.75f + bc * 0.25f, W = 1.0f };
        bullets.Draw();
        // TODO(tcs): EffectColor is a method now: set it with a method of its own
        EffectColor() = new Vector4 { X = 0.75f, Y = 1, Z = 0.5f, W = 0.3f };
        // TODO(tcs): BlurColor is a method now: set it with a method of its own
        BlurColor() = new Vector4 { X = 0.5f, Y = 1, Z = 0, W = 0.6f };
        // TODO(tcs): BlurThickness is a method now: set it with a method of its own
        BlurThickness() = 0.2f;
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
        LookAt(new Vector3 { X = 0, Y = 0, Z = -1 }, (Vector3.Zero()).Copy(), (Vector3.Up()).Copy());
        balls.DrawState();
        player.DrawState();
        DepthEnabled = true;
    }

    // TODO(tcs): make this property two methods, or a field
    public Matrix WorldMatrix()
    {
        set
        {
            storedWorldMatrix = (value).Copy();
        }
    }

    public Matrix ViewMatrix()
    {
        return (storedViewMatrix).Copy();
    }

    public Matrix ProjMatrix()
    {
        return (storedProjMatrix).Copy();
    }

    public bool Hud = false;
    public void LookAt(Vector3 from, Vector3 to, Vector3 up)
    {
        Hud = from.X == 0 && from.Y == 0 && from.Z == -1 && to.X == 0 && to.Y == 0 && to.Z == 0;
        storedViewMatrix = (Matrix.CreateLookAt((from).Copy(), (to).Copy(), (up).Copy())).Copy();
    }

    // TODO(tcs): make this property two methods, or a field
    public Vector4 LightVector()
    {
        set
        {
            storedLightVector = (value).Copy();
            storedLightVector.Normalize();
        }

        get
        {
            return (storedLightVector).Copy();
        }
    }

    // TODO(tcs): make this property two methods, or a field
    public Vector4 EffectColor()
    {
        set
        {
            storedEffectColor = (value).Copy();
        }
    }

    // TODO(tcs): make this property two methods, or a field
    public Vector4 BlurColor()
    {
        set
        {
            storedBlurColor = (value).Copy();
        }
    }

    // TODO(tcs): make this property two methods, or a field
    public Color BackgroundColor()
    {
        set
        {
            storedBackgroundColor = (value).Copy();
            Vector4 bgc = (new Vector4 { X = value.R, Y = value.G, Z = value.B, W = value.A } / 255.0f).Copy();
        }
    }

    // TODO(tcs): make this property two methods, or a field
    public Vector4 Velocity()
    {
        set
        {
            storedVelocity = (value).Copy();
        }
    }

    // TODO(tcs): make this property two methods, or a field
    public float BlurThickness()
    {
        set
        {
            storedBlurThickness = value;
        }
    }

    public int PauseCnt()
    {
        return (int)storedPauseCnt;
    }

    public int ScreenWidth()
    {
        return storedScreenWidth;
    }

    public int ScreenHeight()
    {
        return storedScreenHeight;
    }

    public bool IsInGame()
    {
        return (state == MmFrameGameState.InGame);
    }

    public Matrix storedWorldMatrix = (Matrix.Identity()).Copy();
    public Matrix storedViewMatrix = (Matrix.Identity()).Copy();
    public Matrix storedProjMatrix = (Matrix.Identity()).Copy();
    public Vector4 storedEffectColor = new Vector4 { X = 1, Y = 1, Z = 1, W = 1 };
    public Vector4 storedBlurColor = new Vector4 { };
    public Vector4 storedVelocity = new Vector4 { };
    public float storedBlurThickness = 0;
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
        random = Random.Make(seed);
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
};

static class MmFrameGameStateNumbers
{
    public static int Number(this MmFrameGameState name) => name switch
    {
        MmFrameGameState.Title => 0,
        MmFrameGameState.InGame => 1,
    };
}
