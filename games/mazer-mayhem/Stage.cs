// Copyright 2008 Kenta Cho. Some rights reserved.

class Stage
{
    public static readonly Random random = new Random { };
    public const float AreaSize = 90.0f;
    public const int AreaWidth = 3;
    public const int AreaCenterOffset = 1;
    List<List<Area>> areas = [];
    int playerStartAreaX = 0;
    int playerStartAreaY = 0;
    QuadListShape floorShape = new QuadListShape { };
    float appearanceCnt = 0;
    public float appearanceCntDec = 0;
    public float appearanceWaitCnt = 0;
    int bgmIndex = 0;
    int bgmIndexOfs = 0;

    public static void SetRandomSeed(int s)
    {
        random.SetSeed(s);
    }

    public void Init()
    {
        floorShape.Initializeintbytebytebytebyte(AreaWidth * AreaWidth * 9, 100, 100, 0, 100);
    }

    public void SetFloorShape(int x, int y)
    {
        floorShape.BeginAdd();
        for (int bx = x - AreaCenterOffset; bx <= x + AreaCenterOffset; bx++)
            for (int by = y - AreaCenterOffset; by <= y + AreaCenterOffset; by++)
                if (areas[bx][by].HasFloor)
                    areas[bx][by].AddFloor(floorShape);
        floorShape.EndAdd();
    }

    static readonly List<string> bgmNames = ["Mm1", "Mm2", "Mm3"];
    public void Update()
    {
        var frame = Game.frame;
        if (appearanceWaitCnt > 0)
        {
            appearanceWaitCnt -= SimulationTime.Step;
            if (appearanceWaitCnt <= 0)
            {
                if (!frame.player.IsInGameover() && frame.IsInGame())
                    frame.sound.PlayBgm(bgmNames[bgmIndex]);
                bgmIndex += bgmIndexOfs;
                if (bgmIndex >= bgmNames.Count)
                    bgmIndex = 0;
                else if (bgmIndex < 0)
                    bgmIndex = bgmNames.Count - 1;
            }

            return;
        }

        appearanceCnt -= appearanceCntDec / (frame.balls.Length() + 0.1f) * SimulationTime.Step;
        appearanceCntDec += 0.0075f * SimulationTime.Step;
        if (appearanceCntDec > 30.0f)
        {
            appearanceCntDec = -10000.0f;
            areas[1][1].AddBossBall();
        }

        if (appearanceCnt <= 0)
        {
            areas[1][1].AddBalls();
            appearanceCnt = 200.0f;
        }
    }

    public void GoToNextStage()
    {
        var frame = Game.frame;
        frame.balls.DestroyAll();
        frame.bullets.ChangeToBonusAll();
        frame.player.EndHyperMode();
        frame.sound.FadeoutBgm();
        appearanceWaitCnt = 180;
        appearanceCnt = 0.0f;
        appearanceCntDec = 10.0f;
    }

    public void Draw()
    {
        floorShape.Draw();
    }

    public void AddAreas(int sx, int sy, int w, int h)
    {
        for (int x = sx; x < sx + w; x++)
            for (int y = sy; y < sy + h; y++)
                areas[x][y].Add();
    }

    public void RemoveAreas(int sx, int sy, int w, int h)
    {
        for (int x = sx; x < sx + w; x++)
            for (int y = sy; y < sy + h; y++)
                areas[x][y].Remove();
    }

    // 上下左右、その後に斜め
    static readonly List<List<int>> degOfs = [
        [0, -1],
        [1, 0],
        [0, 1],
        [-1, 0],
        [1, -1],
        [1, 1],
        [-1, 1],
        [-1, -1]
    ];
    public void CreateMaze(List<string> data)
    {
        int w = (data[0].ByteCount() - 1) / 2 + 2;
        int h = (data.Count - 1) / 2 + 2;
        areas = [];
        for (int x = 0; x < w; x++)
        {
            List<Area> column = [];
            for (int y = 0; y < h; y++)
                column.Add(new Area { pos = new Vector2(x * AreaSize * 2, y * AreaSize * 2) });
            areas.Add(column);
        }

        for (int x = 1; x < w - 1; x++)
        {
            for (int y = 1; y < h - 1; y++)
            {
                var area = areas[x][y];
                int mb = MazeBlock(data, x * 2 - 1, y * 2 - 1);
                if (mb != 1)
                {
                    for (int i = 0; i < 4; i++)
                    {
                        if (MazeBlock(data, x * 2 - 1 + degOfs[i][0], y * 2 - 1 + degOfs[i][1]) == 1)
                        {
                            area.HasWalls[i] = true;
                            area.SetWalls(i);
                        }
                    }

                    for (int i = 4; i < 8; i++)
                    {
                        if (MazeBlock(data, x * 2 - 1 + degOfs[i][0], y * 2 - 1 + degOfs[i][1]) == 1)
                            area.HasWalls[i] = true;
                    }

                    if (mb != 2)
                    {
                        area.SetWallBalls();
                    }
                    else
                    {
                        playerStartAreaX = x;
                        playerStartAreaY = y;
                    }

                    area.HasFloor = true;
                }
            }
        }

        Game.frame.player.SetStartPos(playerStartAreaX, playerStartAreaY);
        bgmIndex = random.Nextint(bgmNames.Count);
        bgmIndexOfs = random.Nextint(2) * 2 - 1;
        appearanceWaitCnt = 1;
        appearanceCnt = 0.0f;
        appearanceCntDec = 10.0f;
    }

    // '0' は通路、'1' は壁、'2' は始まる所
    static int MazeBlock(List<string> data, int x, int y)
    {
        return data[y].ByteAt(x) - 48;
    }

    public WallHit CheckWallHit(Vector3 p, Vector3 v)
    {
        int x = GameMath.integer((p.X + AreaSize) / (AreaSize * 2));
        int y = GameMath.integer((p.Y + AreaSize) / (AreaSize * 2));
        return areas[x][y].CheckWallHit(p, v);
    }
}

// 壁に当たって跳ね返った後の所と速さ
record struct WallHit(Vector3 Pos, Vector3 Velocity);

class Area
{
    public const float WallWidth = 0.15f;
    public List<bool> HasWalls = Lists.Repeat(false, 8);
    public bool HasFloor = false;
    public AreaAreaType Type = AreaAreaType.Small;
    public float Rank = 0;
    public required Vector2 pos;
    List<Appearance> appearances = [];
    List<AppearanceWall> appearanceWalls = [];

    static readonly List<float> floorPoints = [-1, -1 + WallWidth * 2.5f, 1 - WallWidth * 2.5f, 1];
    static readonly List<List<int>> floorWallParams = [
        [1, 2],
        [7, 11],
        [13, 14],
        [4, 8],
        [3, 3],
        [15, 15],
        [12, 12],
        [0, 0]
    ];
    List<float> pointsAlpha = Lists.Repeat(0.0f, 16);
    public void AddFloor(QuadListShape shape)
    {
        for (int i = 0; i < 16; i++)
            pointsAlpha[i] = 0.3f;
        for (int i = 0; i < 8; i++)
        {
            if (HasWalls[i])
            {
                pointsAlpha[floorWallParams[i][0]] = 0;
                pointsAlpha[floorWallParams[i][1]] = 0;
            }
        }

        for (int i = 0; i < 9; i++)
            AddFloorQuad(shape, (i % 3) + i / 3 * 4);
    }

    void AddFloorQuad(QuadListShape shape, int idx)
    {
        AddPoint(shape, idx);
        AddPoint(shape, idx + 1);
        AddPoint(shape, idx + 5);
        AddPoint(shape, idx + 4);
    }

    void AddPoint(QuadListShape shape, int idx)
    {
        int xi = idx % 4;
        int yi = idx / 4;
        shape.Addfloatfloatfloatfloat(pos.X + Stage.AreaSize * floorPoints[xi], pos.Y + Stage.AreaSize * floorPoints[yi], -0.1f, pointsAlpha[idx]);
    }

    static readonly List<List<float>> wallParams = [
        [-1.0f, -1.0f, 2, 0],
        [1.0f, -1.0f, 0, 2],
        [-1.0f, 1.0f, 2, 0],
        [-1.0f, -1.0f, 0, 2]
    ];
    public void SetWalls(int d)
    {
        int bn = 3 + Stage.random.Nextint(3);
        float x = wallParams[d][0];
        float y = wallParams[d][1];
        float vx = wallParams[d][2] / bn;
        float vy = wallParams[d][3] / bn;
        float br = 1.0f / (bn + 1);
        x += vx / 2;
        y += vy / 2;
        for (int i = 0; i < bn; i++)
        {
            float radius = br * Stage.AreaSize * (Stage.random.NextDouble() * 0.5f + 0.75f);
            Vector3 p = new Vector3((x + (Stage.random.NextDouble() - 0.5f) * br) * Stage.AreaSize, (y + (Stage.random.NextDouble() - 0.5f) * br) * Stage.AreaSize, -Stage.random.NextDouble() * radius * 0.5f);
            Quaternion dir = Quaternion.CreateFromYawPitchRoll(Stage.random.NextDouble() * Math.PI, Stage.random.NextDouble() * Math.PI, Stage.random.NextDouble() * Math.PI);
            appearanceWalls.Add(new AppearanceWall(p, radius, dir));
            x += vx;
            y += vy;
        }
    }

    public void SetWallBalls()
    {
        for (int i = 0; i < Stage.random.Nextint(10); i++)
        {
            float radius = (Stage.random.NextDouble() + 0.5f) * 6;
            Vector3 p = new Vector3((Stage.random.NextDouble() - 0.5f) * Stage.AreaSize, (Stage.random.NextDouble() - 0.5f) * Stage.AreaSize, -Stage.random.NextDouble() * radius * 0.5f);
            Quaternion dir = Quaternion.CreateFromYawPitchRoll(Stage.random.NextDouble() * Math.PI, Stage.random.NextDouble() * Math.PI, Stage.random.NextDouble() * Math.PI);
            appearanceWalls.Add(new AppearanceWall(p, radius, dir));
        }
    }

    public WallHit CheckWallHit(Vector3 p, Vector3 v)
    {
        float x = (p.X - pos.X) / Stage.AreaSize;
        float y = (p.Y - pos.Y) / Stage.AreaSize;
        if ((HasWalls[0] && y <= -1 + WallWidth && v.Y < 0) || (HasWalls[2] && y >= 1 - WallWidth && v.Y > 0))
        {
            v = v with { Y = v.Y * -1 };
            p = p with { Y = p.Y + v.Y * SimulationTime.Step };
        }

        if ((HasWalls[3] && x <= -1 + WallWidth && v.X < 0) || (HasWalls[1] && x >= 1 - WallWidth && v.X > 0))
        {
            v = v with { X = v.X * -1 };
            p = p with { X = p.X + v.X * SimulationTime.Step };
        }

        return new WallHit(p, v);
    }

    public void Add()
    {
        foreach (var w in appearanceWalls)
        {
            Wall wall = new Wall { };
            wall.Set(new Vector3(pos.X + w.Pos.X, pos.Y + w.Pos.Y, w.Pos.Z), w.Radius, w.Dir);
            _ = Game.frame.walls.Add(wall);
        }
    }

    public void AddBalls()
    {
        if (!HasFloor)
            return;
        SetRank();
        SetAppearances();
        AddAppearances();
    }

    public void AddBossBall()
    {
        if (!HasFloor)
            return;
        SetBossRank();
        SetAppearances();
        AddAppearances();
    }

    void AddAppearances()
    {
        foreach (var a in appearances)
            a.Add(Vector3.FromVector2(pos, 0), -1);
    }

    public void Remove()
    {
        var balls = Game.frame.balls;
        for (int i = 0; i < balls.pool.actorNum; i++)
            if (!balls.pool.isRemoved[i] && MathUtil.ContainsVector2Vector2float(balls.pool.actors[i].Pos2, pos, Stage.AreaSize))
                balls.Remove(i);
        var walls = Game.frame.walls.pool;
        for (int i = 0; i < walls.actorNum; i++)
            if (!walls.isRemoved[i] && MathUtil.ContainsVector2Vector2float(walls.actors[i].Pos2, pos, Stage.AreaSize))
                walls.Remove(i);
    }

    void SetRank()
    {
        Rank = Game.frame.player.Rank();
        switch (Stage.random.Nextint(4))
        {
            case 0 or 1:
                Type = AreaAreaType.Small;
                break;
            case 2:
                Type = AreaAreaType.Middle1;
                break;
            case 3:
                Type = AreaAreaType.ChainedMiddle;
                break;
            default:
                break;
        }
    }

    void SetBossRank()
    {
        Rank = Game.frame.player.Rank();
        Type = AreaAreaType.Big;
    }

    void SetAppearances()
    {
        appearances.Clear();
        int sn = 0;
        switch (Type)
        {
            case AreaAreaType.Small:
                sn = 4 + Stage.random.Nextint(2);
                AddSmallAppearances(Rank, sn);
                break;
            case AreaAreaType.Middle1:
                sn = 2 + Stage.random.Nextint(2);
                AddSmallAppearances(Rank, sn);
                AddMiddleAppearances(Rank, 1);
                break;
            case AreaAreaType.Middle2:
                AddMiddleAppearances(Rank, 2);
                break;
            case AreaAreaType.ChainedMiddle:
                sn = 2 + Stage.random.Nextint(2);
                AddSmallAppearances(Rank, sn);
                AddChainedMiddleAppearances(Rank, 1);
                break;
            case AreaAreaType.Big:
                AddBigAppearances(Rank);
                break;
        }
    }

    void AddSmallAppearances(float rank, int n)
    {
        Firing firing = new Firing { };
        Firing nextFiring = new Firing { };
        Firing subFiring = new Firing { };
        Firing subNextFiring = new Firing { };
        BallMovement bm = new BallMovement { };
        firing.Setfloatfloatintintfloatfloatfloat(rank / 3, 1.0f, 2, Stage.random.Nextint(2) - 1, 0.75f, 1.5f, 0.3f);
        firing.IsValid = true;
        firing.IsMorphed = false;
        firing.IsFiringNear = false;
        nextFiring.IsValid = false;
        bm.Mode = BallMovementMovementMode.Approach;
        bm.Speed = 0.5f + Stage.random.NextDouble() * Stage.random.NextDouble() * 2.5f;
        bm.Range = Stage.random.NextDouble() * 36.0f;
        bm.StayDuration = Stage.random.Nextint(180);
        BallAppearance ba = CreateBallAppearance(1.5f, 0.25f, BallAppearanceTurretsType.Aim, 1, firing, nextFiring, subFiring, subNextFiring, bm, 100);
        for (int i = 0; i < n; i++)
            SetAppearance(ba);
    }

    void AddMiddleAppearances(float rank, int n)
    {
        BallAppearance ba = CreateMiddleBallAppearances(rank, true, 500, 2.5f, 5.0f, 1);
        for (int i = 0; i < n; i++)
            SetAppearance(ba);
    }

    void AddChainedMiddleAppearances(float rank, int n)
    {
        BallAppearance ba1 = CreateMiddleBallAppearances(rank * 1.2f, true, 500, 1.5f, 10.0f, 4);
        BallAppearance ba2 = CreateMiddleBallAppearances(rank * 0.7f, false, 0, 1.5f, 10.0f, 0);
        for (int i = 0; i < n; i++)
            SetAppearanceChained(ba1, ba2);
    }

    BallAppearance CreateMiddleBallAppearances(float rank, bool isMoving, int score, float radius, float hardness, float speedRatio)
    {
        Firing firing = new Firing { };
        Firing nextFiring = new Firing { };
        Firing subFiring = new Firing { };
        Firing subNextFiring = new Firing { };
        BallMovement bm = new BallMovement { };
        if (isMoving)
            bm.Mode = BallMovementMovementMode.Approach;
        else
            bm.Mode = BallMovementMovementMode.None;
        bm.Speed = (0.1f + Stage.random.NextDouble() * 0.5f) * speedRatio;
        bm.Range = Stage.random.NextDouble() * 36.0f;
        bm.StayDuration = 180 + Stage.random.Nextint(360);
        BallAppearanceTurretsType type = BallAppearanceTurretsType.Aim;
        int turretNum = 0;
        switch (Stage.random.Nextint(6))
        {
            case 0:
                firing.Setfloatfloatintintfloatfloatfloat(rank, 0.5f, 0, Stage.random.Nextint(2) - 1, 1.25f, 1.0f, 0.4f);
                firing.IsValid = true;
                firing.IsMorphed = false;
                nextFiring.Setfloatfloatintintfloatfloatfloat(rank / 2, 0.5f, 1, Stage.random.Nextint(2) - 1, 1.25f, 1.0f, 0.4f);
                nextFiring.IsValid = true;
                nextFiring.IsMorphed = true;
                type = BallAppearanceTurretsType.Aim;
                turretNum = 1;
                break;
            case 1:
                firing.Setfloatfloatintintfloatfloatfloat(rank / 2, 0.5f, 0, Stage.random.Nextint(2) - 1, 1.25f, 1.0f, 0.4f);
                firing.IsValid = true;
                firing.IsMorphed = false;
                nextFiring.Setfloatfloatintintfloatfloatfloat(rank / 3, 0.5f, 0, Stage.random.Nextint(2) - 1, 1.25f, 1.0f, 0.4f);
                nextFiring.IsValid = true;
                nextFiring.IsMorphed = true;
                subFiring.Setfloatfloatintintfloatfloatfloat(rank / 4, 0.5f, 1, Stage.random.Nextint(2) - 1, 0.9f, 1.25f, 0.2f);
                subFiring.SetIntervalRatio(0.5f);
                subFiring.IsValid = true;
                subFiring.IsMorphed = false;
                subNextFiring.Setfloatfloatintintfloatfloatfloat(rank / 4, 0.5f, 2, Stage.random.Nextint(2) - 1, 0.9f, 1.25f, 0.2f);
                subNextFiring.IsValid = true;
                subNextFiring.IsMorphed = true;
                type = BallAppearanceTurretsType.Aim;
                turretNum = 3;
                break;
            case 2:
                firing.Setfloatfloatintintfloatfloatfloat(rank / 2, 0.5f, 0, Stage.random.Nextint(2) - 1, 1.25f, 1.0f, 0.4f);
                firing.IsValid = true;
                firing.IsMorphed = false;
                nextFiring.Setfloatfloatintintfloatfloatfloat(rank / 3, 0.5f, 1, Stage.random.Nextint(2) - 1, 1.25f, 1.0f, 0.4f);
                nextFiring.IsValid = true;
                nextFiring.IsMorphed = true;
                subFiring.Setfloatfloatintintfloatfloatfloat(rank / 2, 0.5f, 0, Stage.random.Nextint(2) - 1, 1.0f, 1.2f, 0.3f);
                subFiring.SetIntervalRatio(0.5f);
                subFiring.IsValid = true;
                subFiring.IsMorphed = false;
                subNextFiring.Setfloatfloatintintfloatfloatfloat(rank / 3, 0.5f, 1, Stage.random.Nextint(2) - 1, 1.0f, 1.2f, 0.3f);
                subNextFiring.IsValid = true;
                subNextFiring.IsMorphed = true;
                type = BallAppearanceTurretsType.Aim;
                turretNum = 2;
                break;
            case 3:
                turretNum = 3 + Stage.random.Nextint(3);
                firing.Setfloatfloatintintfloatfloatfloat(rank / turretNum, 0.5f, 3, Stage.random.Nextint(2) - 1, 1.0f, 0.5f, 0.5f);
                firing.IsValid = true;
                firing.IsMorphed = false;
                nextFiring.Setfloatfloatintintfloatfloatfloat(rank / turretNum, 0.5f, 1, Stage.random.Nextint(2) - 1, 1.0f, 0.5f, 0.5f);
                nextFiring.IsValid = true;
                nextFiring.IsMorphed = true;
                type = BallAppearanceTurretsType.Roll;
                break;
            case 4:
                turretNum = 2 + Stage.random.Nextint(2);
                firing.Setfloatfloatintintfloatfloatfloat(rank / turretNum / 2, 0.5f, 3, Stage.random.Nextint(2) - 1, 1.0f, 0.5f, 0.5f);
                firing.IsValid = true;
                firing.IsMorphed = false;
                nextFiring.Setfloatfloatintintfloatfloatfloat(rank / turretNum / 2, 0.5f, 1, Stage.random.Nextint(2) - 1, 1.0f, 0.5f, 0.5f);
                nextFiring.IsValid = true;
                nextFiring.IsMorphed = true;
                subFiring = firing.Copy();
                subFiring.IntervalCnt++;
                subNextFiring = nextFiring.Copy();
                subNextFiring.IntervalCnt++;
                type = BallAppearanceTurretsType.RollCross;
                break;
            case 5:
                turretNum = 2 + Stage.random.Nextint(2);
                firing.Setfloatfloatintintfloatfloatfloat(rank / turretNum / 2, 0.5f, 3, Stage.random.Nextint(2) - 1, 1.0f, 0.5f, 0.5f);
                firing.IsValid = true;
                firing.IsMorphed = false;
                nextFiring.Setfloatfloatintintfloatfloatfloat(rank / turretNum / 2, 0.5f, 1, Stage.random.Nextint(2) - 1, 1.0f, 0.5f, 0.5f);
                nextFiring.IsValid = true;
                nextFiring.IsMorphed = true;
                subFiring = firing.Copy();
                subNextFiring = nextFiring.Copy();
                type = BallAppearanceTurretsType.RollTwin;
                break;
            default:
                break;
        }

        return CreateBallAppearance(radius, hardness, type, turretNum, firing, nextFiring, subFiring, subNextFiring, bm, score);
    }

    void AddBigAppearances(float rank)
    {
        Firing firing = new Firing { };
        Firing nextFiring = new Firing { };
        Firing subFiring = new Firing { };
        Firing subNextFiring = new Firing { };
        BallMovement bm = new BallMovement { };
        bm.Mode = BallMovementMovementMode.Approach;
        bm.Speed = 0.05f + Stage.random.NextDouble() * 0.2f;
        bm.Range = Stage.random.NextDouble() * 36.0f;
        bm.StayDuration = 180 + Stage.random.Nextint(360);
        bm.StayCnt = 0;
        BallAppearanceTurretsType type = BallAppearanceTurretsType.Aim;
        int turretNum = 0;
        int ballFireingType = Stage.random.Nextint(3);
        int ballNum = 1;
        float ir = Stage.random.NextDouble();
        switch (ballFireingType)
        {
            case 0:
                firing.Setintfloat(GameMath.integer(120.0f / (1.0f + ir)), 10.0f);
                firing.IsValid = true;
                firing.IsMorphed = false;
                nextFiring.IsValid = false;
                type = BallAppearanceTurretsType.BallTwin;
                turretNum = 2;
                ballNum = 2;
                break;
            case 1:
                firing.Setintfloat(GameMath.integer(120.0f / (1.0f + ir)), 5.0f);
                firing.IsValid = true;
                firing.IsMorphed = false;
                nextFiring.IsValid = false;
                type = BallAppearanceTurretsType.BallRoll;
                turretNum = 3;
                ballNum = 3;
                break;
            case 2:
                firing.Setintfloat(GameMath.integer(120.0f / (1.0f + ir)), 100.0f);
                firing.IsValid = true;
                firing.IsMorphed = false;
                nextFiring.IsValid = false;
                type = BallAppearanceTurretsType.BallAim;
                turretNum = 1;
                ballNum = 1;
                break;
            default:
                break;
        }

        subFiring.Setfloatfloatintintfloatfloatfloat(rank / 3, 0.5f, 0, Stage.random.Nextint(2) - 1, 1.25f, 1.2f, 0.3f);
        subFiring.IsValid = true;
        subFiring.IsMorphed = false;
        subNextFiring.Setfloatfloatintintfloatfloatfloat(rank / 3, 0.5f, 1, Stage.random.Nextint(2) - 1, 1.25f, 1.2f, 0.3f);
        subNextFiring.IsValid = true;
        subNextFiring.IsMorphed = true;
        BallAppearance ba = CreateBallAppearance(8.0f, 50.0f, type, turretNum, firing, nextFiring, subFiring, subNextFiring, bm, 1000);
        switch (Stage.random.Nextint(2))
        {
            case 0:
                turretNum = 2 + Stage.random.Nextint(2);
                firing.Setfloatfloatintintfloatfloatfloat(rank / turretNum / 2 / ballNum / (1 + ir), 0.5f, 3, Stage.random.Nextint(2) - 1, 1.0f, 0.7f, 0.4f);
                firing.IsValid = true;
                firing.IsMorphed = false;
                nextFiring.Setfloatfloatintintfloatfloatfloat(rank / turretNum / 2 / ballNum / (1 + ir), 0.5f, 2, Stage.random.Nextint(2) - 1, 1.0f, 0.7f, 0.4f);
                nextFiring.IsValid = true;
                nextFiring.IsMorphed = true;
                type = BallAppearanceTurretsType.Roll;
                break;
            case 1:
                turretNum = 1;
                firing.Setfloatfloatintintfloatfloatfloat(rank / turretNum / ballNum / (1 + ir), 0.5f, 4, Stage.random.Nextint(2) - 1, 1.0f, 1.0f, 0.4f);
                firing.IsValid = true;
                firing.IsMorphed = false;
                nextFiring.Setfloatfloatintintfloatfloatfloat(rank / turretNum / ballNum / (1 + ir), 0.5f, 2, Stage.random.Nextint(2) - 1, 1.0f, 1.0f, 0.4f);
                nextFiring.IsValid = true;
                nextFiring.IsMorphed = true;
                type = BallAppearanceTurretsType.Aim;
                break;
            default:
                break;
        }

        bm.Mode = BallMovementMovementMode.StayBullet;
        bm.Speed = 1.0f;
        switch (ballFireingType)
        {
            case 0:
                bm.Range = 24.0f + Stage.random.NextDouble() * 8.0f;
                break;
            case 1:
                bm.Range = 8.0f + Stage.random.NextDouble() * 3.0f;
                break;
            case 2:
                bm.Range = -24.0f - Stage.random.NextDouble() * 8.0f;
                break;
            default:
                break;
        }

        bm.StayDuration = 99999;
        BallAppearance sba = CreateBallAppearance(2.0f, 0.01f, type, turretNum, firing, nextFiring, subFiring, subNextFiring, bm, 0);
        SetAppearanceBoss(ba, sba);
    }

    void SetAppearance(BallAppearance ba)
    {
        appearances.Add(new Appearance
        {
            Type = AppearanceAppearanceType.Normal,
            Pos = GetAppearancePos(),
            BallAppearance = ba.Copy()
        });
    }

    void SetAppearanceBoss(BallAppearance ba, BallAppearance sba)
    {
        appearances.Add(new Appearance
        {
            Type = AppearanceAppearanceType.Normal,
            Pos = new Vector3(0, 0, 24.0f),
            BallAppearance = ba,
            SubBallAppearance = sba
        });
    }

    void SetAppearanceChained(BallAppearance ba, BallAppearance cba)
    {
        appearances.Add(new Appearance
        {
            Type = AppearanceAppearanceType.Chained,
            Pos = GetAppearancePos(),
            BallAppearance = ba.Copy(),
            ChainedBallAppearance = cba.Copy()
        });
    }

    Vector3 GetAppearancePos()
    {
        return new Vector3((-0.8f + Stage.random.NextDouble() * 1.6f) * Stage.AreaSize, (-0.8f + Stage.random.NextDouble() * 1.6f) * Stage.AreaSize, 24.0f + Stage.random.NextDouble() * 16.0f);
    }

    // 渡した Firing と BallMovement は、呼んだ側がまた使うので写す。
    BallAppearance CreateBallAppearance(float r, float h, BallAppearanceTurretsType type, int turretNum, Firing firing, Firing nextFiring, Firing subFiring, Firing subNextFiring, BallMovement movement, int score)
    {
        BallAppearance ba = new BallAppearance { };
        ba.Radius = r;
        ba.Hardness = h;
        ba.Type = type;
        ba.TurretNum = turretNum;
        ba.Firing = firing.Copy();
        ba.NextFiring = nextFiring.Copy();
        ba.SubFiring = subFiring.Copy();
        ba.SubNextFiring = subNextFiring.Copy();
        ba.Movement = movement.Copy();
        ba.Score = score;
        return ba;
    }
}

class Appearance
{
    public AppearanceAppearanceType Type = AppearanceAppearanceType.Normal;
    public Vector3 Pos = Vector3.Zero;
    public BallAppearance BallAppearance = new BallAppearance { };
    public BallAppearance SubBallAppearance = new BallAppearance { };
    public BallAppearance ChainedBallAppearance = new BallAppearance { };

    public void Add(Vector3 p, int bid)
    {
        var balls = Game.frame.balls;
        switch (Type)
        {
            case AppearanceAppearanceType.Normal:
            {
                if (!balls.IsAbleToAdd())
                    return;
                Ball b = BallAppearance.CreateBall(p + Pos, bid, SubBallAppearance);
                _ = balls.Add(b);
            }

                break;
            case AppearanceAppearanceType.Chained:
            {
                if (balls.RemainingActorNum() < 3)
                    return;
                Ball b1 = BallAppearance.CreateBall(p + Pos, bid, SubBallAppearance);
                p = p with { X = p.X + b1.State.Radius * 2 };
                Ball b2 = ChainedBallAppearance.CreateBall(p + Pos, bid, SubBallAppearance);
                p = p with { X = p.X + b1.State.Radius * 2 };
                Ball b3 = ChainedBallAppearance.CreateBall(p + Pos, bid, SubBallAppearance);
                b3.TurretActivateInterval = 60;
                b2.TurretActivateInterval = 60;
                b1.TurretActivateInterval = 60;
                b1.TurretActivateCnt = -1;
                b2.TurretActivateCnt = -1;
                b3.TurretActivateCnt = 0;
                int id1 = balls.Add(b1);
                int id2 = balls.Add(b2);
                int id3 = balls.Add(b3);
                balls.SetNextBallId(id1, id2);
                balls.SetNextBallId(id2, id3);
                balls.SetRootBallId(id2, id1);
                balls.SetRootBallId(id3, id1);
            }

                break;
        }
    }
}

class BallAppearance
{
    public float Radius = 0;
    public float Hardness = 0;
    public BallAppearanceTurretsType Type = BallAppearanceTurretsType.Aim;
    public int TurretNum = 0;
    public Firing Firing = new Firing { };
    public Firing NextFiring = new Firing { };
    public Firing SubFiring = new Firing { };
    public Firing SubNextFiring = new Firing { };
    public BallMovement Movement = new BallMovement { };
    public int Score = 0;

    public Ball CreateBall(Vector3 p, int bid, BallAppearance subBallAppearance)
    {
        var turrets = Game.frame.turrets;
        // 次の turret は、前の turret の値の残りから作る。
        Turret t = new Turret { };
        int tid = -1;
        float d = 0;
        float od = Math.PI * 2 / TurretNum;
        float dv = (Stage.random.NextDouble() + 0.5f) * 0.01f;
        if (Stage.random.Nextint(2) == 1)
            dv *= -1;
        float fd = Stage.random.NextDouble() * Math.PI * 2;
        int bnid = Game.frame.balls.NextId();
        if (bid >= 0)
            bnid = bid;
        switch (Type)
        {
            case BallAppearanceTurretsType.Aim:
                for (int i = 0; i < TurretNum; i++)
                {
                    if (!turrets.IsAbleToAdd())
                        break;
                    if (i == 0)
                        t.BulletId = AddBullet(bnid, subBallAppearance);
                    else
                        t.BulletId = AddBulletSub(bnid, subBallAppearance);
                    t.DegOfs = d;
                    t.Deg = d;
                    t.FiringDeg = 0;
                    t.NextId = tid;
                    t.Type = TurretTurretType.Aim;
                    tid = turrets.Add(t.Copy());
                    d += od;
                }

                break;
            case BallAppearanceTurretsType.BallAim:
                for (int i = 0; i < TurretNum; i++)
                {
                    if (!turrets.IsAbleToAdd())
                        break;
                    t.BulletId = AddBullet(bnid, subBallAppearance);
                    t.DegOfs = d;
                    t.Deg = d;
                    t.FiringDeg = 0;
                    t.NextId = tid;
                    t.Type = TurretTurretType.Aim;
                    tid = turrets.Add(t.Copy());
                    d += od;
                }

                break;
            case BallAppearanceTurretsType.Roll or BallAppearanceTurretsType.BallRoll:
                for (int i = 0; i < TurretNum; i++)
                {
                    if (!turrets.IsAbleToAdd())
                        break;
                    t.BulletId = AddBullet(bnid, subBallAppearance);
                    t.Deg = d;
                    t.DegVel = dv;
                    if (Type == BallAppearanceTurretsType.BallRoll)
                        t.FiringDeg = 0;
                    else
                        t.FiringDeg = fd;
                    t.NextId = tid;
                    t.Type = TurretTurretType.Roll;
                    tid = turrets.Add(t.Copy());
                    d += od;
                }

                break;
            case BallAppearanceTurretsType.BallTwin:
                od /= (1.5f + Stage.random.NextDouble());
                d = -od / 2;
                for (int i = 0; i < TurretNum; i++)
                {
                    if (!turrets.IsAbleToAdd())
                        break;
                    Firing.SetIntervalRatio((i % 2) * 0.5f);
                    t.BulletId = AddBullet(bnid, subBallAppearance);
                    t.DegOfs = d;
                    t.Deg = d;
                    t.FiringDeg = 0;
                    t.NextId = tid;
                    t.Type = TurretTurretType.AimRoll;
                    tid = turrets.Add(t.Copy());
                    d += od;
                }

                break;
            case BallAppearanceTurretsType.RollCross:
                for (int j = 0; j < 2; j++)
                {
                    d = 0;
                    for (int i = 0; i < TurretNum; i++)
                    {
                        if (!turrets.IsAbleToAdd())
                            break;
                        if (j == 0)
                            t.BulletId = AddBullet(bnid, subBallAppearance);
                        else
                            t.BulletId = AddBulletSub(bnid, subBallAppearance);
                        t.Deg = d;
                        t.DegVel = dv;
                        t.FiringDeg = fd;
                        t.NextId = tid;
                        t.Type = TurretTurretType.Roll;
                        tid = turrets.Add(t.Copy());
                        d += od;
                    }

                    if (!turrets.IsAbleToAdd())
                        break;
                    od *= -1;
                    fd *= -1;
                    dv *= -1;
                }

                break;
            case BallAppearanceTurretsType.RollTwin:
                for (int j = 0; j < 2; j++)
                {
                    d = 0;
                    for (int i = 0; i < TurretNum; i++)
                    {
                        if (!turrets.IsAbleToAdd())
                            break;
                        if (j == 0)
                            t.BulletId = AddBullet(bnid, subBallAppearance);
                        else
                            t.BulletId = AddBulletSub(bnid, subBallAppearance);
                        t.Deg = d;
                        t.DegVel = dv;
                        t.FiringDeg = fd;
                        t.NextId = tid;
                        t.Type = TurretTurretType.Roll;
                        tid = turrets.Add(t.Copy());
                        d += od;
                    }

                    if (!turrets.IsAbleToAdd())
                        break;
                    dv *= 2;
                }

                break;
        }

        if (turrets.IsAbleToAdd() && (Type == BallAppearanceTurretsType.BallAim || Type == BallAppearanceTurretsType.BallRoll || Type == BallAppearanceTurretsType.BallTwin))
        {
            t.BulletId = AddBulletSub(bnid, subBallAppearance);
            t.DegOfs = 0;
            t.Deg = 0;
            t.FiringDeg = 0;
            t.NextId = tid;
            t.Type = TurretTurretType.Aim;
            tid = turrets.Add(t.Copy());
        }

        Ball b = new Ball { };
        b.Set(p, Radius, Radius * 2.0f, Hardness, bid);
        b.TurretId = tid;
        b.Movement = Movement.Copy();
        b.Score = Score;
        return b;
    }

    int AddBullet(int bid, BallAppearance subBallAppearance)
    {
        Bullet b = new Bullet { };
        b.Set(Vector3.Zero, 0, 0, 0, bid, 0, 0, 0);
        b.Firing = Firing.Copy();
        b.NextFiring = NextFiring.Copy();
        b.SubBallAppearance = subBallAppearance.Copy();
        b.IsTop = true;
        return Game.frame.bullets.Add(b);
    }

    int AddBulletSub(int bid, BallAppearance subBallAppearance)
    {
        Bullet b = new Bullet { };
        b.Set(Vector3.Zero, 0, 0, 0, bid, 0, 0, 0);
        b.Firing = SubFiring.Copy();
        b.NextFiring = SubNextFiring.Copy();
        SubFiring.IntervalCnt++;
        SubNextFiring.IntervalCnt++;
        b.SubBallAppearance = subBallAppearance.Copy();
        b.IsTop = true;
        return Game.frame.bullets.Add(b);
    }

    public BallAppearance Copy()
    {
        return new BallAppearance
        {
            Radius = Radius,
            Hardness = Hardness,
            Type = Type,
            TurretNum = TurretNum,
            Firing = Firing.Copy(),
            NextFiring = NextFiring.Copy(),
            SubFiring = SubFiring.Copy(),
            SubNextFiring = SubNextFiring.Copy(),
            Movement = Movement.Copy(),
            Score = Score
        };
    }
}

// 区画の真ん中からの壁の所
record struct AppearanceWall(Vector3 Pos, float Radius, Quaternion Dir);

enum AreaAreaType
{
    Small,
    Middle1,
    Middle2,
    ChainedMiddle,
    Big,
}

enum AppearanceAppearanceType
{
    Normal,
    Chained,
}

enum BallAppearanceTurretsType
{
    Aim,
    Roll,
    RollCross,
    RollTwin,
    BallTwin,
    BallRoll,
    BallAim,
}
