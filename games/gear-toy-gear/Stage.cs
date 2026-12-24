// Copyright 2009 Kenta Cho. Some rights reserved.

class Stage
{
    const float playerDepthSpeedBase = 5;
    static readonly List<float> basePillarInterval = [
        50,
        40,
        15,
        50,
        50,
        150,
        150,
        100,
        7
    ];
    const int stageTicksBase = 300;
    public static Random Random = new Random { };
    public static float PlayerDepthSpeed = 0;
    public static float GameSpeed = 0;
    public static float GameSpeedSqrt = 0;
    public static float BackgroundR = 0;
    public static float BackgroundG = 0;
    public static float BackgroundB = 0;
    public static float Rank = 0;
    public float ticks = 0;
    float enemyTicks = 0;
    float enemyTicksBase = 0;
    float enemyFormCount = 0;
    float enemyFormCountBase = 0;
    float enemyFormTicks = 0;
    float enemyFormTicksBase = 0;
    float middleEnemyTicks = 0;
    float middleEnemyTicksBase = 0;
    float pillarTicks = 0;
    float pillarTicksRate = 0;
    EnemyType enemyType = new EnemyType { };
    EnemyMotionType enemyMotionType = new EnemyMotionType { };
    MiddleEnemyWeaponType middleEnemyWeaponType = MiddleEnemyWeaponType.Laser;
    int middleEnemyFireInterval = 0;
    public StagePillarType pillarType = StagePillarType.Bar;
    public float stageTicks = 0;
    float targetBackgroundR = 0;
    float targetBackgroundG = 0;
    float targetBackgroundB = 0;
    public float targetRank = 0;
    public int stageCount = 0;
    public bool isBossStage = false;
    public void Start(int randomSeed)
    {
        Random.SetSeed(randomSeed);
        PlayerDepthSpeed = playerDepthSpeedBase;
        GameSpeedSqrt = 1;
        GameSpeed = 1;
        ticks = 0;
        stageTicks = 0;
        BackgroundB = 0;
        BackgroundG = 0;
        BackgroundR = 0;
        {
            targetBackgroundB = 0;
            targetBackgroundG = targetBackgroundB;
            targetBackgroundR = targetBackgroundG;
        }

        Rank = 0.5f;
        targetRank = 1;
        stageCount = 0;
        isBossStage = false;
        middleEnemyTicksBase = 0;
        middleEnemyTicks = 0;
        enemyFormTicksBase = 0;
        enemyFormTicks = 0;
        enemyFormCountBase = 0;
        enemyFormCount = 0;
        enemyTicksBase = 0;
        enemyTicks = 0;
        pillarTicksRate = 0;
        pillarTicks = pillarTicksRate;

        enemyType = new EnemyType { };
        enemyMotionType = new EnemyMotionType { };
        middleEnemyWeaponType = MiddleEnemyWeaponType.Laser;
        middleEnemyFireInterval = 0;
        pillarType = StagePillarType.Bar;
    }

    public void Update()
    {
        var gameState = Game.frame.actors.gameState;
        var enemies = Game.frame.actors.enemies;
        var middleEnemies = Game.frame.actors.middleEnemies;
        stageTicks -= SimulationTime.Step;
        if (isBossStage)
        {
            if (stageTicks + SimulationTime.Step > 420)
            {
                if (SimulationTime.Crossed(stageTicks, 420))
                    AddBosses();
            }
            else if (middleEnemies.Count() <= 0 || stageTicks <= 120)
            {
                middleEnemies.FinishBossStage();
                stageTicks = 120;
                Rank /= 2;
                targetRank += 0.7f;
                isBossStage = false;
                if ((stageCount / 7) % 2 == 0)
                    gameState.FadeoutBgm();
            }
        }

        if (stageTicks <= 0)
            GoToNextStage();
        if (SimulationTime.Crossed(stageTicks, 30))
        {
            targetBackgroundR = CreateBackgroundColor();
            targetBackgroundG = CreateBackgroundColor();
            targetBackgroundB = CreateBackgroundColor();
        }

        BackgroundR += (targetBackgroundR - BackgroundR) * SimulationTime.Blend(0.1f);
        BackgroundG += (targetBackgroundG - BackgroundG) * SimulationTime.Blend(0.1f);
        BackgroundB += (targetBackgroundB - BackgroundB) * SimulationTime.Blend(0.1f);
        enemyTicks -= GameSpeed * SimulationTime.Step;
        if (enemyTicks <= 0 || (enemyTicks < 9999 && enemies.Count() <= 0))
        {
            enemyMotionType.AppearingAngle = Stage.Random.NextDouble() * Math.PI * 2;
            enemyFormCount = enemyFormCountBase;
            enemyTicks = enemyTicksBase * (Random.NextDouble() + 3);
            enemyFormTicks = 0;
        }

        if (enemyFormCount > 0)
        {
            enemyFormTicks -= GameSpeed * SimulationTime.Step;
            if (enemyFormTicks <= 0)
            {
                enemies.Add(enemyType, enemyMotionType);
                enemyFormCount--;
                enemyFormTicks = SimulationTime.Repeat(enemyFormTicks, enemyFormTicksBase);
            }
        }

        middleEnemyTicks -= GameSpeed * SimulationTime.Step;
        if (middleEnemyTicks <= 0)
        {
            float ea = Random.NextDouble() * Math.PI * 2;
            float ar = 0;
            if (Random.NextDouble() < 0.3f)
            {
                ar = (0.005f + Random.NextDouble() * 0.005f) * (Random.Nextint(2) * 2 - 1);
            }

            middleEnemies.Add(Tube.Radius * 0.8f, ea, ar, middleEnemyWeaponType, middleEnemyFireInterval);
            middleEnemyTicks = SimulationTime.Repeat(middleEnemyTicks, middleEnemyTicksBase * (Random.NextDouble() + 1));
        }

        pillarTicks -= GameSpeed * SimulationTime.Step;
        if (pillarTicks <= 0)
        {
            AddPillars();
            pillarTicks = SimulationTime.Repeat(pillarTicks, basePillarInterval[pillarType.Number()] * (Random.NextDouble() * 3 + 1) * pillarTicksRate);
        }

        ticks += SimulationTime.Step;
        PlayerDepthSpeed = playerDepthSpeedBase * GameSpeed;
        gameState.SetMultiplier(GameMath.integer((GameSpeed - 1) * 32) + 1);
        if (SimulationTime.Emit) gameState.AddScoreint(1);
    }

    public void Draw()
    {
        if (stageCount % 7 == 1 && stageTicks > stageTicksBase - 60)
            _ = Letter.AddstringVector3floatQuaternionfloat($"STAGE {stageCount / 7 + 1}", new Vector3(-10, 0, 0), 1 + stageTicks * 0.002f, Quaternion.Identity, 0.7f);
    }

    public void GoToNextStage()
    {
        var gameState = Game.frame.actors.gameState;
        var player = Game.frame.actors.player;
        stageCount++;
        if (stageCount % 7 == 1)
        {
            player.IncrementAccel();
            if ((stageCount / 7) % 2 == 0)
                gameState.StartBgm();
        }

        if (stageCount % 7 == 0)
        {
            isBossStage = true;
            pillarTicks = 999999;
            middleEnemyTicks = 999999;
            enemyTicks = 999999;
            stageTicks = 300 + 120 + GameMath.integer(320 / GameSpeed);
            return;
        }

        isBossStage = false;
        if (Random.Nextint(4) == 0)
            pillarTicks = 999999;
        else
            pillarType = StagePillarTypeNumbers.Of(Random.Nextint(basePillarInterval.Count));
        if (Random.Nextint(3) == 0)
        {
            middleEnemyTicks = Random.Nextint(60);
            middleEnemyTicksBase = 300;
            middleEnemyFireInterval = GameMath.integer(60.0f / Rank);
            middleEnemyWeaponType = MiddleEnemyWeaponTypeNumbers.Of(Random.Nextint(2));
        }
        else
        {
            middleEnemyTicks = 999999;
        }

        if ((pillarTicks >= 9999 && middleEnemyTicks >= 9999) || Random.Nextint(3) > 0)
        {
            enemyType.FireInterval = (75 + Random.Nextint(50)) / Rank;
            enemyType.FireSpeed = (3 + Random.NextDouble() * 4) * Rank;
            InitializeForEnemy(Random.Nextint(4), enemyType, enemyMotionType);
            if (Random.Nextint(3) == 0)
                enemyType.IsFiringStraight = false;
            if (Random.Nextint(4) == 0)
            {
                enemyMotionType.IsAppearingFromFront = true;
                if (enemyMotionType.TargetZ > 0)
                    enemyMotionType.TargetZ = Field.BackDepth * 2;
            }

            enemyTicks = enemyTicksBase;
        }
        else
        {
            enemyTicks = 999999;
        }

        if (middleEnemyTicks >= 9999 && enemyTicks >= 9999)
            pillarTicksRate = 0.5f;
        else if (middleEnemyTicks < 9999 && enemyTicks < 9999)
            pillarTicksRate = 2;
        else
            pillarTicksRate = 1;
        pillarTicksRate /= Rank;
        pillarTicks = basePillarInterval[pillarType.Number()] * (Random.NextDouble() * 3 + 1) * pillarTicksRate;
        Rank += (targetRank - Rank) * 0.1f;
        stageTicks = stageTicksBase;
    }

    void AddBosses()
    {
        var middleEnemies = Game.frame.actors.middleEnemies;
        int bc = 3 + Random.Nextint(3);
        float a = Random.NextDouble() * Math.PI * 2;
        float ar = (0.005f + Random.NextDouble() * 0.005f) * (Random.Nextint(2) * 2 - 1);
        MiddleEnemyWeaponType wt = MiddleEnemyWeaponTypeNumbers.Of(Random.Nextint(2));
        float fi = 30.0f / Rank;
        float tz = Field.FireBoundaryDepth * (2.5f + Random.NextDouble());
        float ftr = 1;
        for (int i = 0; i < bc; i++)
        {
            middleEnemies.AddBoss(Tube.Radius * 0.75f, a, ar, wt, fi, tz, ftr);
            a += Math.PI * 2 / bc;
            ftr += 1;
        }
    }

    public void AddPillars()
    {
        var pillars = Game.frame.actors.pillars;
        int pc = 0;
        float r = 0;
        float a = 0;
        float x = 0;
        float y = 0;
        float yr = 0;
        int t = 0;
        int td = 0;
        switch (pillarType)
        {
            case StagePillarType.Bar or StagePillarType.Single or StagePillarType.ShortBar:
                float pa = Random.NextDouble() * Math.PI * 2;
                float ar = 0;
                if (pillarType != StagePillarType.ShortBar && Random.NextDouble() < 0.3f)
                {
                    ar = (0.01f + Random.NextDouble() * 0.01f) * (Random.Nextint(2) * 2 - 1);
                }

                float rr = 0;
                if (pillarType == StagePillarType.Single)
                {
                    pc = 1;
                    rr = Tube.Radius * (Random.NextDouble() * 0.5f + 0.4f);
                    r = Tube.Radius - rr / 2;
                }
                else if (pillarType == StagePillarType.ShortBar)
                {
                    pc = 8 + Random.Nextint(3) * 2;
                    rr = Tube.Radius * 2 / pc;
                    r = rr * ((float)pc / 2 - 0.5f);
                    pc = 2 + Random.Nextint(3);
                }
                else
                {
                    pc = 6 + Random.Nextint(4) * 2;
                    rr = Tube.Radius * 2 / pc;
                    r = rr * ((float)pc / 2 - 0.5f);
                }

                for (int i = 0; i < pc; i++)
                {
                    pillars.Addfloatfloatfloatfloatfloat(r, pa, rr / 2, ar, -((i % 2) * 2 - 1) * pc);
                    r -= rr;
                }

                break;
            case StagePillarType.Horizontal or StagePillarType.Vertical:
                y = Random.NextDouble() * Tube.Radius * 0.9f * (Random.Nextint(2) * 2 - 1);
                r = 10 + Random.NextDouble() * 10;
                SetLinePillars(y, r, (pillarType == StagePillarType.Horizontal), -1);
                break;
            case StagePillarType.HorizontalWall or StagePillarType.VerticalWall:
                yr = Random.Nextint(2) * 2 - 1;
                r = 10 + Random.NextDouble() * 10;
                t = 0;
                td = 30 + Random.Nextint(20);
                y = Tube.Radius * 0.9f;
                while (y >= -Random.NextDouble() * Tube.Radius * 0.3f)
                {
                    SetLinePillars(y * yr, r, (pillarType == StagePillarType.HorizontalWall), t);
                    t += td;
                    y -= r * 2;
                }

                break;
            case StagePillarType.Circle:
                r = 6 + Random.NextDouble() * 6;
                float cir = 30 + Random.NextDouble() * 50;
                float cer = Random.NextDouble() * (Tube.Radius * 0.9f - cir);
                a = Random.NextDouble() * Math.PI * 2;
                x = Math.Sin(a) * cer;
                y = Math.Cos(a) * cer;
                pc = GameMath.integer(cir * Math.PI / r);
                a = Random.NextDouble() * Math.PI * 2;
                for (int i = 0; i < pc; i++)
                {
                    pillars.Addfloatfloatfloatint(x + Math.Sin(a) * cir, y + Math.Cos(a) * cir, r, -1);
                    a += Math.PI * 2 / pc;
                }

                break;
            case StagePillarType.SmallSingle:
                r = 5 + Random.NextDouble() * 10;
                a = Random.NextDouble() * Math.PI * 2;
                pillars.Addfloatfloatfloatfloatfloat(Random.NextDouble() * (Tube.Radius - r), a, r, 0, 0);
                break;
        }
    }

    void SetLinePillars(float y, float r, bool isHorizonal, int apparanceTicks)
    {
        var pillars = Game.frame.actors.pillars;
        float l = Math.Sqrt(Tube.Radius * Tube.Radius - y * y);
        int c = GameMath.integer(l / r) + 2;
        float x = -r * (c - 1);
        for (int i = 0; i < c; i++)
        {
            if (isHorizonal)
                pillars.Addfloatfloatfloatint(x, y, r, apparanceTicks);
            else
                pillars.Addfloatfloatfloatint(y, x, r, apparanceTicks);
            x += r * 2;
        }
    }

    float CreateBackgroundColor()
    {
        if (Random.Nextint(3) == 0)
            return 0.3f + Random.NextDouble() * 0.1f;
        else
            return Random.NextDouble() * 0.2f;
    }

    void InitializeForEnemy(int kind, EnemyType et, EnemyMotionType mt)
    {
        switch (kind)
        {
            case 0: InitializeForEnemy1(et, mt); break;
            case 1: InitializeForEnemy2(et, mt); break;
            case 2: InitializeForEnemy3(et, mt); break;
            default: InitializeForEnemy4(et, mt); break;
        }
    }

    void InitializeForEnemy1(EnemyType et, EnemyMotionType mt)
    {
        float asr = (Random.NextDouble() * 0.5f + 0.5f) * (Random.Nextint(2) * 2 - 1);
        mt.AngleSpeed.Center = 0.05f * asr;
        mt.AngleSpeed.Amplitude = 0.025f * asr;
        mt.AngleSpeed.CycleSpeed = 0.1f;
        mt.Radius.Center = 0.6f * Tube.Radius;
        mt.Radius.Amplitude = 0.3f * Tube.Radius;
        mt.Radius.CycleSpeed = 0.1f;
        mt.AppearingAngle = Random.NextDouble() * Math.PI * 2;
        mt.TargetVelRatio = 0.2f;
        mt.IsAppearingFromFront = false;
        mt.TargetZ = Field.FireBoundaryDepth * (1.5f + Random.NextDouble() * 2);
        mt.VelZSpeed = 1.0f;
        mt.VelZSpeedDecayRate = 0.9f;
        et.IsFiringStraight = false;
        et.Scale = 8;
        et.Color = new Vector4(1, 0.7f, 0.3f, 0);
        enemyFormCountBase = 10;
        enemyFormTicksBase = 20;
        enemyTicksBase = 100;
    }

    void InitializeForEnemy2(EnemyType et, EnemyMotionType mt)
    {
        mt.AngleSpeed.CycleSpeed = 0;
        mt.AngleSpeed.Amplitude = 0;
        mt.AngleSpeed.Center = 0;
        mt.Radius.Center = (Stage.Random.NextDouble() * 0.9f) * Tube.Radius;
        mt.Radius.CycleSpeed = 0;
        mt.Radius.Amplitude = 0;
        mt.AppearingAngle = Stage.Random.NextDouble() * Math.PI * 2;
        mt.TargetVelRatio = 1;
        mt.IsAppearingFromFront = false;
        mt.TargetZ = Field.FrontDepth * 2;
        mt.VelZSpeed = 0.6f;
        mt.VelZSpeedDecayRate = 0.9f;
        et.IsFiringStraight = true;
        et.Scale = 7;
        et.Color = new Vector4(0.7f, 1, 0.3f, 0);
        et.FireInterval /= 2;
        enemyFormCountBase = 1;
        enemyTicksBase = 5;
    }

    void InitializeForEnemy3(EnemyType et, EnemyMotionType mt)
    {
        float asr = (Stage.Random.Nextint(2) * 2 - 1);
        mt.AngleSpeed.Center = 0.025f * asr;
        mt.AngleSpeed.CycleSpeed = 0;
        mt.AngleSpeed.Amplitude = 0;
        mt.Radius.Center = (Stage.Random.NextDouble() * 0.3f + 0.6f) * Tube.Radius;
        mt.Radius.CycleSpeed = 0;
        mt.Radius.Amplitude = 0;
        mt.AppearingAngle = Stage.Random.NextDouble() * Math.PI * 2;
        mt.TargetVelRatio = 0.1f;
        mt.IsAppearingFromFront = false;
        mt.TargetZ = Field.FrontDepth * 2;
        mt.VelZSpeed = 0.2f;
        mt.VelZSpeedDecayRate = 0.9f;
        et.IsFiringStraight = false;
        et.Scale = 6;
        et.Color = new Vector4(0.9f, 0.3f, 0.3f, 0);
        enemyFormCountBase = 10;
        enemyFormTicksBase = 6;
        enemyTicksBase = 100;
    }

    void InitializeForEnemy4(EnemyType et, EnemyMotionType mt)
    {
        float rr = (Stage.Random.Nextint(2) * 2 - 1);
        mt.AngleSpeed.CycleSpeed = 0;
        mt.AngleSpeed.Amplitude = 0;
        mt.AngleSpeed.Center = 0;
        mt.Radius.Center = 0.5f * Tube.Radius;
        mt.Radius.Amplitude = 0.4f * rr * Tube.Radius;
        mt.Radius.CycleSpeed = Stage.Random.NextDouble() * 0.5f;
        mt.AppearingAngle = Stage.Random.NextDouble() * Math.PI * 2;
        mt.TargetVelRatio = 0.04f;
        mt.IsAppearingFromFront = false;
        mt.TargetZ = Field.FrontDepth * 2;
        mt.VelZSpeed = 0.3f + Stage.Random.NextDouble() * 0.4f;
        mt.VelZSpeedDecayRate = 0.9f;
        et.IsFiringStraight = true;
        et.Scale = 8;
        et.Color = new Vector4(0.7f, 0.7f, 0.5f, 0);
        enemyFormCountBase = 10;
        enemyFormTicksBase = 10;
        enemyTicksBase = 100;
    }
}

enum StagePillarType
{
    Bar,
    Single,
    ShortBar,
    Horizontal,
    Vertical,
    HorizontalWall,
    VerticalWall,
    Circle,
    SmallSingle
}

static class StagePillarTypeNumbers
{
    public static int Number(this StagePillarType name) => name switch
    {
        StagePillarType.Bar => 0,
        StagePillarType.Single => 1,
        StagePillarType.ShortBar => 2,
        StagePillarType.Horizontal => 3,
        StagePillarType.Vertical => 4,
        StagePillarType.HorizontalWall => 5,
        StagePillarType.VerticalWall => 6,
        StagePillarType.Circle => 7,
        StagePillarType.SmallSingle => 8,
    };

    public static StagePillarType Of(int number) => number switch
    {
        0 => StagePillarType.Bar,
        1 => StagePillarType.Single,
        2 => StagePillarType.ShortBar,
        3 => StagePillarType.Horizontal,
        4 => StagePillarType.Vertical,
        5 => StagePillarType.HorizontalWall,
        6 => StagePillarType.VerticalWall,
        7 => StagePillarType.Circle,
        8 => StagePillarType.SmallSingle,
        _ => throw new Exception($"no StagePillarType has the number {number}"),
    };
}
