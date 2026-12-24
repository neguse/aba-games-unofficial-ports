// Copyright 2004 Kenta Cho. Some rights reserved.

class StageManager
{
    public static List<int> BOSS_RANKS = [100, 160, 250];
    public const float LEVEL_UP_RATIO = 0.5f;
    public static List<List<float>> TUNNEL_COLOR_PATTERN_POLY = [
        [0.7f, 0.9f, 1],
        [0.6f, 1, 0.8f],
        [0.9f, 0.7f, 0.6f],
        [0.8f, 0.8f, 0.8f],
        [0.5f, 0.9f, 0.9f],
        [0.7f, 0.9f, 0.6f],
        [0.8f, 0.5f, 0.9f],
    ];
    public static List<List<float>> TUNNEL_COLOR_PATTERN_LINE = [
        [0.6f, 0.7f, 1],
        [0.4f, 0.8f, 0.6f],
        [0.7f, 0.5f, 0.6f],
        [0.6f, 0.6f, 0.6f],
        [0.4f, 0.7f, 0.7f],
        [0.6f, 0.7f, 0.5f],
        [0.6f, 0.4f, 1],
    ];
    public required Tunnel tunnel;
    public required Torus torus;
    public required EnemyPool enemies;
    public required Ship ship;
    public List<ShipSpec> smallShipSpec = [];
    public List<ShipSpec> middleShipSpec = [];
    public List<ShipSpec> bossShipSpec = [];
    public required Rand rand;
    public float nextSmallAppDist = 0;
    public float nextMiddleAppDist = 0;
    public float nextBossAppDist = 0;
    public int bossNum = 0;
    public int bossAppRank = 0;
    public int zoneEndRank = 0;
    public int bossSpecIdx = 0;
    public float _level = 0;
    public int grade = 0;
    public float bossModeEndCnt = 0;
    public bool _middleBossZone = false;
    public int tunnelColorPolyIdx = 0;
    public int tunnelColorLineIdx = 0;
    public const int TUNNEL_COLOR_CHANGE_INTERVAL = 60;
    public float tunnelColorChangeCnt = 0;
    public static StageManager Make(Tunnel tunnel, EnemyPool enemies, Ship ship)
    {
        var itsRand = new Rand { };
        var itsTorus = Torus.Make();
        ShipSpec.createBulletShape();
        var stageManager = new StageManager { tunnel = tunnel, enemies = enemies, ship = ship, rand = itsRand, torus = itsTorus };
        {
            stageManager.middleShipSpec.Clear();
            stageManager.bossShipSpec.Clear();
            stageManager.smallShipSpec.Clear();
        }
        return stageManager;
    }

    public void start(float level, int grade, int seed)
    {
        rand.setSeed(seed);
        torus.create(seed);
        tunnel.start(torus);
        _level = level - LEVEL_UP_RATIO;
        this.grade = grade;
        zoneEndRank = 0;
        _middleBossZone = false;
        Slice.darkLine = true;
        Slice.darkLineRatio = 1;
        tunnelColorPolyIdx = TUNNEL_COLOR_PATTERN_POLY.Count + GameMath.integer(level) - 2;
        tunnelColorLineIdx = TUNNEL_COLOR_PATTERN_LINE.Count + GameMath.integer(level) - 2;
        createNextZone();
    }

    public void createNextZone()
    {
        _level = _level + (LEVEL_UP_RATIO);
        _middleBossZone = !(_middleBossZone);
        if (Slice.darkLine)
        {
            tunnelColorPolyIdx++;
            tunnelColorLineIdx++;
        }

        Slice.darkLine = !(Slice.darkLine);
        tunnelColorChangeCnt = TUNNEL_COLOR_CHANGE_INTERVAL;
        enemies.clear();
        closeShipSpec();
        smallShipSpec.Clear();
        for (int i = 0; i < 2 + rand.nextInt(2); i++)
        {
            ShipSpec ss = new ShipSpec { };
            ss.createSmall(rand, _level * 1.8f, grade);
            smallShipSpec.Add(ss);
        }

        middleShipSpec.Clear();
        for (int i = 0; i < 2 + rand.nextInt(2); i++)
        {
            ShipSpec ss = new ShipSpec { };
            ss.createMiddle(rand, _level * 1.9f);
            middleShipSpec.Add(ss);
        }

        {
            nextMiddleAppDist = 0;
            nextSmallAppDist = nextMiddleAppDist;
        }

        setNextSmallAppDist();
        setNextMiddleAppDist();
        bossShipSpec.Clear();
        if (((_middleBossZone) && (_level > 5)) && (rand.nextInt(3) != 0))
        {
            bossNum = 1 + rand.nextInt(GameMath.integer(GameMath.sqrt(_level / 5)) + 1);
            if (bossNum > 4)
                bossNum = 4;
        }
        else
        {
            bossNum = 1;
        }

        for (int i = 0; i < bossNum; i++)
        {
            ShipSpec ss = new ShipSpec { };
            float lv = _level * 2.0f / bossNum;
            if (_middleBossZone)
                lv = lv * (1.33f);
            ss.createBoss(rand, lv, 0.8f + grade * 0.04f + rand.nextFloat(0.03f), _middleBossZone);
            bossShipSpec.Add(ss);
        }

        bossAppRank = BOSS_RANKS[grade] - bossNum + zoneEndRank;
        zoneEndRank = zoneEndRank + (BOSS_RANKS[grade]);
        ship.setBossApp(bossAppRank, bossNum, zoneEndRank);
        bossSpecIdx = 0;
        nextBossAppDist = 9999999;
        bossModeEndCnt = -1;
    }

    public void move()
    {
        if (ship.inBossMode())
        {
            if (nextBossAppDist > 99999)
            {
                nextBossAppDist = rand.nextInt(50) + 100;
                {
                    nextMiddleAppDist = 9999999;
                    nextSmallAppDist = nextMiddleAppDist;
                }
            }

            nextBossAppDist = nextBossAppDist - (ship.speed() * SimulationTime.Step);
            if ((bossNum > 0) && (nextBossAppDist <= 0))
            {
                addEnemy(bossShipSpec[bossSpecIdx], Ship.IN_SIGHT_DEPTH_DEFAULT * 4, rand);
                bossNum--;
                nextBossAppDist = rand.nextInt(30) + 60;
                bossSpecIdx++;
            }

            if ((bossNum <= 0) && (enemies.getNum() <= 0))
                ship.gotoNextZoneForced();
            return;
        }
        else
        {
            if (nextBossAppDist < 99999)
            {
                bossModeEndCnt = 60;
                {
                    nextBossAppDist = 9999999;
                    nextMiddleAppDist = nextBossAppDist;
                    nextSmallAppDist = nextMiddleAppDist;
                }
            }

            if (bossModeEndCnt >= 0)
            {
                bossModeEndCnt -= SimulationTime.Step;
                ship.clearVisibleBullets();
                if (bossModeEndCnt < 0)
                {
                    createNextZone();
                    ship.startNextZone();
                }
            }
        }

        nextSmallAppDist = nextSmallAppDist - (ship.speed() * SimulationTime.Step);
        if (nextSmallAppDist <= 0)
        {
            addEnemy(smallShipSpec[rand.nextInt(smallShipSpec.Count)], Ship.IN_SIGHT_DEPTH_DEFAULT * (4 + rand.nextFloat(0.5f)), rand);
            setNextSmallAppDist();
        }

        nextMiddleAppDist = nextMiddleAppDist - (ship.speed() * SimulationTime.Step);
        if (nextMiddleAppDist <= 0)
        {
            addEnemy(middleShipSpec[rand.nextInt(middleShipSpec.Count)], Ship.IN_SIGHT_DEPTH_DEFAULT * (4 + rand.nextFloat(0.5f)), rand);
            setNextMiddleAppDist();
        }

        if (tunnelColorChangeCnt > 0)
        {
            tunnelColorChangeCnt -= SimulationTime.Step;
            if (Slice.darkLine)
            {
                Slice.darkLineRatio = Slice.darkLineRatio + (SimulationTime.Step / TUNNEL_COLOR_CHANGE_INTERVAL);
            }
            else
            {
                Slice.darkLineRatio = Slice.darkLineRatio - (SimulationTime.Step / TUNNEL_COLOR_CHANGE_INTERVAL);
                float cRatio = tunnelColorChangeCnt / TUNNEL_COLOR_CHANGE_INTERVAL;
                int cpIdxPrev = (tunnelColorPolyIdx - 1) % TUNNEL_COLOR_PATTERN_POLY.Count;
                int cpIdxNow = tunnelColorPolyIdx % TUNNEL_COLOR_PATTERN_POLY.Count;
                Slice.polyR = TUNNEL_COLOR_PATTERN_POLY[cpIdxPrev][0] * cRatio + TUNNEL_COLOR_PATTERN_POLY[cpIdxNow][0] * (1 - cRatio);
                Slice.polyG = TUNNEL_COLOR_PATTERN_POLY[cpIdxPrev][1] * cRatio + TUNNEL_COLOR_PATTERN_POLY[cpIdxNow][1] * (1 - cRatio);
                Slice.polyB = TUNNEL_COLOR_PATTERN_POLY[cpIdxPrev][2] * cRatio + TUNNEL_COLOR_PATTERN_POLY[cpIdxNow][2] * (1 - cRatio);
                int clIdxPrev = (tunnelColorLineIdx - 1) % TUNNEL_COLOR_PATTERN_LINE.Count;
                int clIdxNow = tunnelColorLineIdx % TUNNEL_COLOR_PATTERN_LINE.Count;
                Slice.lineR = TUNNEL_COLOR_PATTERN_LINE[clIdxPrev][0] * cRatio + TUNNEL_COLOR_PATTERN_LINE[clIdxNow][0] * (1 - cRatio);
                Slice.lineG = TUNNEL_COLOR_PATTERN_LINE[clIdxPrev][1] * cRatio + TUNNEL_COLOR_PATTERN_LINE[clIdxNow][1] * (1 - cRatio);
                Slice.lineB = TUNNEL_COLOR_PATTERN_LINE[clIdxPrev][2] * cRatio + TUNNEL_COLOR_PATTERN_LINE[clIdxNow][2] * (1 - cRatio);
            }
        }
    }

    public void setNextSmallAppDist()
    {
        nextSmallAppDist = nextSmallAppDist + (rand.nextInt(16) + 6);
    }

    public void setNextMiddleAppDist()
    {
        nextMiddleAppDist = nextMiddleAppDist + (rand.nextInt(200) + 33);
    }

    public void addEnemy(ShipSpec spec, float y, Rand rand)
    {
        Enemy en = enemies.getInstance();
        if (!((en != null)))
            return;
        Slice sl = tunnel.getSlice(y);
        float x = 0;
        if (sl.isNearlyRound())
        {
            x = rand.nextFloat(Math.PI);
        }
        else
        {
            float ld = sl.getLeftEdgeDeg();
            float rd = sl.getRightEdgeDeg();
            float wd = rd - ld;
            if (wd < 0)
                wd = wd + (Math.PI * 2);
            x = ld + rand.nextFloat(wd);
        }

        if (x < 0)
            x = x + (Math.PI * 2);
        else if (x >= Math.PI * 2)
            x = x - (Math.PI * 2);
        en.set_6(spec, x, y, rand);
    }

    public void closeStage()
    {
        closeShipSpec();
        torus.close();
    }

    public void close()
    {
        closeStage();
        ShipSpec.closeBulletShape();
    }

    public void closeShipSpec()
    {
        if ((smallShipSpec != null && smallShipSpec.Count > 0))
            foreach (var ss in smallShipSpec)
                ss.close();
        if ((middleShipSpec != null && middleShipSpec.Count > 0))
            foreach (var ss in middleShipSpec)
                ss.close();
        if ((bossShipSpec != null && bossShipSpec.Count > 0))
            foreach (var ss in bossShipSpec)
                ss.close();
    }

    public float level()
    {
        return _level;
    }

    public bool middleBossZone()
    {
        return _middleBossZone;
    }
}

class ShipSpec
{
    public const float SPEED_CHANGE_RATIO = 0.2f;
    public static List<BulletShape> bulletShape = [];
    // TODO(tcs): give _bitShape a value
    public static BitShape _bitShape;
    // TODO(tcs): give _shape a value
    public ShipShape _shape;
    // TODO(tcs): give _damagedShape a value
    public ShipShape _damagedShape;
    // TODO(tcs): give _barrage a value
    public Barrage _barrage;
    public int _shield = 0;
    public float baseSpeed = 0;
    public float shipSpeedRatio = 0;
    public float visualRange = 0;
    public float baseBank = 0;
    public int ocsMoveInterval = 0;
    public float bankMax = 0;
    public int _score = 0;
    public int _bitNum = 0;
    public int bitType = 0;
    public float bitDistance = 0;
    public float bitMd = 0;
    // TODO(tcs): give _bitBarrage a value
    public Barrage _bitBarrage;
    public bool _aimShip = false;
    public bool _hasLimitY = false;
    public bool _noFireDepthLimit = false;
    public bool _isBoss = false;
    public static void createBulletShape()
    {
        BulletShape bs = null;
        for (int i = 0; i < BulletShape.NUM; i++)
        {
            bs = new BulletShape { };
            bs.create(i);
            bulletShape.Add(bs);
        }

        _bitShape = new BitShape { };
        _bitShape.create();
    }

    public static void closeBulletShape()
    {
        foreach (var bs in bulletShape)
            bs.close();
    }

    public void createSmall(Rand rand, float level, int grade)
    {
        _shield = 1;
        baseSpeed = 0.05f + rand.nextFloat(0.1f);
        shipSpeedRatio = 0.25f + rand.nextFloat(0.25f);
        visualRange = 10 + rand.nextFloat(32);
        bankMax = 0.3f + rand.nextFloat(0.7f);
        if (rand.nextInt(3) == 0)
            baseBank = 0.1f + rand.nextFloat(0.2f);
        else
            baseBank = 0;
        int rs = rand.nextInt(99999);
        _shape = ShipShape.Make(rs);
        _shape.create(ShipShapeType.SMALL);
        _damagedShape = ShipShape.Make(rs);
        _damagedShape.create(ShipShapeType.SMALL, true);
        int brgInterval = 0;
        int biMin = GameMath.integer((160.0f / level));
        if (biMin > 80)
            biMin = 80;
        else if (biMin < 40)
            biMin = 40;
        biMin = biMin + ((Ship.GRADE_NUM - 1 - grade) * 8);
        brgInterval = biMin + rand.nextInt(80 + (Ship.GRADE_NUM - 1 - grade) * 8 - biMin);
        float brgRank = level;
        brgRank = brgRank / ((150.0f / brgInterval));
        _barrage = createBarrage(rand, brgRank, 0, brgInterval);
        _score = 100;
        _bitNum = 0;
        {
            _isBoss = false;
            _noFireDepthLimit = _isBoss;
            _hasLimitY = _noFireDepthLimit;
            _aimShip = _hasLimitY;
        }
    }

    public void createMiddle(Rand rand, float level)
    {
        _shield = 10;
        baseSpeed = 0.1f + rand.nextFloat(0.1f);
        shipSpeedRatio = 0.4f + rand.nextFloat(0.4f);
        visualRange = 10 + rand.nextFloat(32);
        bankMax = 0.2f + rand.nextFloat(0.5f);
        if (rand.nextInt(4) == 0)
            baseBank = 0.05f + rand.nextFloat(0.1f);
        else
            baseBank = 0;
        int rs = rand.nextInt(99999);
        _shape = ShipShape.Make(rs);
        _shape.create(ShipShapeType.MIDDLE);
        _damagedShape = ShipShape.Make(rs);
        _damagedShape.create(ShipShapeType.MIDDLE, true);
        _barrage = createBarrage(rand, level, 0, 0, 1, "middle", BulletShapeBSType.SQUARE);
        _score = 500;
        _bitNum = 0;
        {
            _isBoss = false;
            _noFireDepthLimit = _isBoss;
            _hasLimitY = _noFireDepthLimit;
            _aimShip = _hasLimitY;
        }
    }

    public void createBoss(Rand rand, float level, float speed, bool middleBoss)
    {
        _shield = 30;
        baseSpeed = 0.1f + rand.nextFloat(0.1f);
        shipSpeedRatio = speed;
        visualRange = 16 + rand.nextFloat(24);
        bankMax = 0.8f + rand.nextFloat(0.4f);
        baseBank = 0;
        int rs = rand.nextInt(99999);
        _shape = ShipShape.Make(rs);
        _shape.create(ShipShapeType.LARGE);
        _damagedShape = ShipShape.Make(rs);
        _damagedShape.create(ShipShapeType.LARGE, true);
        _barrage = createBarrage(rand, level, 0, 0, 1.2f, "middle", BulletShapeBSType.SQUARE, true);
        _score = 2000;
        {
            _isBoss = true;
            _noFireDepthLimit = _isBoss;
            _hasLimitY = _noFireDepthLimit;
            _aimShip = _hasLimitY;
        }

        if (middleBoss)
        {
            _bitNum = 0;
            return;
        }

        _bitNum = 2 + rand.nextInt(3) * 2;
        bitType = rand.nextInt(2);
        bitDistance = 0.33f + rand.nextFloat(0.3f);
        bitMd = 0.02f + rand.nextFloat(0.02f);
        float bitBrgRank = level;
        bitBrgRank = bitBrgRank / ((GameMath.integer(bitNum() / 2)));
        int brgInterval = 0;
        int biMin = GameMath.integer((120.0f / bitBrgRank));
        if (biMin > 60)
            biMin = 60;
        else if (biMin < 20)
            biMin = 20;
        brgInterval = biMin + rand.nextInt(60 - biMin);
        bitBrgRank = bitBrgRank / ((60.0f / brgInterval));
        _bitBarrage = createBarrage(rand, bitBrgRank, 0, brgInterval, 1, null, BulletShapeBSType.BAR, true);
        _bitBarrage.setNoXReverse();
    }

    public void close()
    {
        _shape.close();
    }

    public Barrage createBarrage(Rand rand, float level, int preWait, int postWait, float size = 1, string baseDir = null, int shapeIdx = 0, bool longRange = false)
    {
        if (level < 0)
            return null;
        float rank = GameMath.sqrt(level) / (8 - rand.nextInt(3));
        if (rank > 0.8f)
            rank = rand.nextFloat(0.2f) + 0.8f;
        level = level / ((rank + 2));
        float speedRank = GameMath.sqrt(rank) * (rand.nextFloat(0.2f) + 0.8f);
        if (speedRank < 1)
            speedRank = 1;
        if (speedRank > 2)
            speedRank = GameMath.sqrt(speedRank * 2);
        float morphRank = level / speedRank;
        int morphCnt = 0;
        while (morphRank > 1)
        {
            morphCnt++;
            morphRank = morphRank / (3);
        }

        Barrage br = new Barrage { };
        ResizableDrawable bsr = new ResizableDrawable { };
        // TODO(tcs): shape is a method now: set it with a method of its own
        bsr.shape() = bulletShape[shapeIdx];
        // TODO(tcs): size is a method now: set it with a method of its own
        bsr.size() = size * 1.25f;
        ResizableDrawable dbsr = new ResizableDrawable { };
        // TODO(tcs): shape is a method now: set it with a method of its own
        dbsr.shape() = bulletShape[shapeIdx + 1];
        // TODO(tcs): size is a method now: set it with a method of its own
        dbsr.size() = size * 1.25f;
        br.setShape(bsr, dbsr);
        br.setWait(preWait, postWait);
        br.setLongRange(longRange);
        List<int> ps = null;
        int psn = 0;
        if ((baseDir != null))
        {
            ps = BarrageManager.getInstanceList(baseDir);
            int pi = rand.nextInt(ps.Count);
            br.addBml_4(ps[pi], rank, true, speedRank);
        }
        else
        {
            br.addBml_5("basic", "straight.xml", rank, true, speedRank);
        }

        ps = BarrageManager.getInstanceList("morph");
        psn = ps.Count;
        for (int i = 0; i < morphCnt; i++)
        {
            int pi = rand.nextInt(ps.Count);
            while (ps[pi] < 0)
            {
                pi--;
                if (pi < 0)
                    pi = ps.Count - 1;
            }

            br.addBml_4(ps[pi], morphRank, true, speedRank);
            ps[pi] = -1;
            psn--;
        }

        return br;
    }

    public float setSpeed_1(float sp)
    {
        return changeSpeed(sp, baseSpeed);
    }

    public float setSpeed_2(float sp, float shipSp)
    {
        float aimSpeed = shipSp * shipSpeedRatio;
        if (aimSpeed > baseSpeed)
            return changeSpeed(sp, aimSpeed);
        else
            return changeSpeed(sp, baseSpeed);
    }

    public float changeSpeed(float sp, float aim)
    {
        return sp + ((aim - sp) * SimulationTime.Blend(SPEED_CHANGE_RATIO));
    }

    public bool getRangeOfMovement(Vector range, Vector p, Tunnel tunnel)
    {
        range.x = 0;
        range.y = 0;
        float py = p.y;
        Slice cs = tunnel.getSlice(py);
        py = py + (visualRange);
        Slice vs = tunnel.getSlice(py);
        if (!(cs.isNearlyRound()))
        {
            range.x = cs.getLeftEdgeDeg();
            range.y = cs.getRightEdgeDeg();
            if (!(vs.isNearlyRound()))
            {
                float vld = vs.getLeftEdgeDeg();
                float vrd = vs.getRightEdgeDeg();
                if (Tunnel.checkDegInside(range.x, vld, vrd) == -1)
                    range.x = vld;
                if (Tunnel.checkDegInside(range.y, vld, vrd) == 1)
                    range.y = vrd;
            }

            return true;
        }
        else if (!(vs.isNearlyRound()))
        {
            range.x = vs.getLeftEdgeDeg();
            range.y = vs.getRightEdgeDeg();
            return true;
        }
        else
        {
            return false;
        }
    }

    public float tryToMove(float bank, float deg, float aimDeg)
    {
        float bk = aimDeg - deg;
        if (bk > Math.PI)
            bk = bk - (Math.PI * 2);
        else if (bk < -Math.PI)
            bk = bk + (Math.PI * 2);
        if (bk > bankMax)
            bk = bankMax;
        else if (bk < -bankMax)
            bk = -bankMax;
        return bank + ((bk - bank) * SimulationTime.Blend(0.1f));
    }

    public float handleLimitY(Vector pos, float limitY)
    {
        if (pos.y > limitY)
            pos.y = pos.y + ((limitY - pos.y) * SimulationTime.Blend(0.05f));
        else
            limitY = limitY + ((pos.y - limitY) * SimulationTime.Blend(0.05f));
        return limitY - 0.01f * SimulationTime.Step;
    }

    public float createBaseBank(Rand rand)
    {
        return rand.nextSignedFloat(baseBank);
    }

    public float getBitOffset(Vector ofs, float deg, int idx, float cnt)
    {
        switch (bitType)
        {
            case ShipSpecBitType.ROUND:
                float od = Math.PI * 2 / bitNum();
                float d = od * idx + cnt * bitMd;
                ofs.x = bitDistance * 2 * GameMath.sin(d);
                ofs.y = bitDistance * 2 * GameMath.cos(d) * 5;
                deg = Math.PI - GameMath.sin(d) * 0.05f;
                break;
            case ShipSpecBitType.LINE:
                float of = (idx % 2) * 2 - 1;
                int oi = GameMath.integer((GameMath.integer(idx / 2))) + 1;
                ofs.x = bitDistance * 1.5f * oi * of;
                ofs.y = 0;
                deg = Math.PI;
                break;
        }

        return deg;
    }

    public static BitShape bitShape()
    {
        return _bitShape;
    }

    public ShipShape shape()
    {
        return _shape;
    }

    public ShipShape damagedShape()
    {
        return _damagedShape;
    }

    public int shield()
    {
        return _shield;
    }

    public Barrage barrage()
    {
        return _barrage;
    }

    public int score()
    {
        return _score;
    }

    public bool aimShip()
    {
        return _aimShip;
    }

    public bool hasLimitY()
    {
        return _hasLimitY;
    }

    public bool noFireDepthLimit()
    {
        return _noFireDepthLimit;
    }

    public Barrage bitBarrage()
    {
        return _bitBarrage;
    }

    public int bitNum()
    {
        return _bitNum;
    }

    public bool isBoss()
    {
        return _isBoss;
    }
}

static class ShipSpecBitType
{
    public const int ROUND = 0;
    public const int LINE = 1;
}
