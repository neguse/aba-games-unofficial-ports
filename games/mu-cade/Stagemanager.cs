// Copyright 2006 Kenta Cho. Some rights reserved.

class StageManager
{
    public const int MAX_BLOCKS_NUM = 16;
    public required Field field;
    public required BulletPool bullets;
    public required EnemyPool enemies;
    public required Rand rand;
    public float rank = 0;
    public float trgRank = 0;
    // TODO(tcs): this is no TinyC#: default
    public List<Appearance> appearances = McdArrays.Make<Appearance>(32, () => default);
    public int appearanceIdx = 0;
    public int appearanceNextIdx = 0;
    public float appearanceCnt = 0;
    // TODO(tcs): give _blockSpec a value
    public EnemySpec _blockSpec;
    public int cnt = 0;
    public int rankDownCnt = 0;
    public bool idle = false;
    public static StageManager Make(Field field, Ship ship, BulletPool bullets, World world, EnemyPool enemies)
    {
        var made = new StageManager { field = field, bullets = bullets, enemies = enemies, rand = new Rand { } };
        for (int idx_a = 0; idx_a < 32; idx_a++)
            made.appearances[idx_a] = Appearance.Make(field, ship, bullets, world, made);
        made._blockSpec = Block.Make(field, ship, bullets, world);
        return made;
    }

    public void start_1(int randSeed)
    {
        initRank();
        rand.setSeed(randSeed);
        Enemy.setRandSeed(randSeed);
        EnemySpecBase.setRandSeed(randSeed);
        SimpleBullet.setRandSeed(randSeed);
        Ship.setRandSeed(randSeed);
        ShipTail.setRandSeed(randSeed);
        Shot.setRandSeed(randSeed);
        EnhancedShot.setRandSeed(randSeed);
        Particle.setRandSeed(randSeed);
        ConnectedParticle.setRandSeed(randSeed);
        TailParticle.setRandSeed(randSeed);
        Field.setRandSeed(randSeed);
        SoundManager.setRandSeed(randSeed);
        McdPhysics.Seed(randSeed);
        clearAppearances();
        cnt = 0;
        rankDownCnt = 0;
    }

    public void initRank()
    {
        rank = 0;
        trgRank = 30;
    }

    public void clearAppearances()
    {
        appearanceNextIdx = 0;
        appearanceIdx = appearanceNextIdx;
        appearanceCnt = 0;
    }

    public void move_0()
    {
        if (idle)
            return;
        cnt++;
        float cntInc = 1.0f + rank * 0.04f;
        int cn = enemies.countCentipedes();
        if (cn <= 0)
        {
            appearanceCnt = -1;
        }
        else
        {
            cntInc *= 1 + GameMath.integer(1 / cn);
        }

        appearanceCnt -= cntInc;
        if (appearanceCnt < 0)
        {
            int atypeMax = GameMath.integer((rank * 2.4f));
            if (atypeMax > 16)
                atypeMax = 16;
            int atype = rand.nextInt(atypeMax);
            switch (atype)
            {
                case 0:
                    addAppearance(rank, AppearanceEnemyType.CHASE, 0, 3, 500);
                    addAppearance(0, AppearanceEnemyType.BLOCK, 0, 6, 250);
                    appearanceCnt += 1500;
                    break;
                case 1:
                    addAppearance(rank, AppearanceEnemyType.TO_AND_FROM, 0, 3, 500);
                    addAppearance(0, AppearanceEnemyType.BLOCK, 0, 6, 250);
                    appearanceCnt += 1500;
                    break;
                case 2:
                    addAppearance(rank, AppearanceEnemyType.ROLL, 0, 3, 30);
                    appearanceCnt += 1200;
                    break;
                case 3:
                    addAppearance(rank, AppearanceEnemyType.CHASE, 0, 5, 20);
                    appearanceCnt += 1600;
                    break;
                case 4:
                    addAppearance(rank * 1.1f, AppearanceEnemyType.CHASE, 1, 1, 1);
                    addAppearance(0, AppearanceEnemyType.BLOCK, 0, 10, 20);
                    appearanceCnt += 800;
                    break;
                case 5:
                    addAppearance(rank * 0.9f, AppearanceEnemyType.CHASE, 0, 3, 500);
                    addAppearance(rank * 0.9f, AppearanceEnemyType.TO_AND_FROM, 0, 3, 500);
                    appearanceCnt += 1800;
                    break;
                case 6:
                    addAppearance(rank * 1.1f, AppearanceEnemyType.TO_AND_FROM, 1, 2, 400);
                    addAppearance(0, AppearanceEnemyType.BLOCK, 0, 9, 120);
                    appearanceCnt += 1000;
                    break;
                case 7:
                    addAppearance(rank * 0.9f, AppearanceEnemyType.CHASE, 0, 3, 500);
                    addAppearance(rank * 0.9f, AppearanceEnemyType.ROLL, 0, 3, 500);
                    appearanceCnt += 1800;
                    break;
                case 8:
                    addAppearance(rank * 1.1f, AppearanceEnemyType.ROLL, 1, 1, 1);
                    addAppearance(0, AppearanceEnemyType.BLOCK, 0, 10, 20);
                    appearanceCnt += 800;
                    break;
                case 9:
                    addAppearance(rank, AppearanceEnemyType.CHASE, 0, 7, 15);
                    appearanceCnt += 2000;
                    break;
                case 10:
                    addAppearance(rank, AppearanceEnemyType.CHASE, 1, 1, 1);
                    addAppearance(rank * 0.8f, AppearanceEnemyType.TO_AND_FROM, 1, 3, 400);
                    appearanceCnt += 1200;
                    break;
                case 11:
                    addAppearance(rank * 1.1f, AppearanceEnemyType.TO_AND_FROM, 2, 1, 1);
                    addAppearance(0, AppearanceEnemyType.BLOCK, 0, 8, 60);
                    appearanceCnt += 1000;
                    break;
                case 12:
                    addAppearance(rank, AppearanceEnemyType.CHASE, 0, 5, 300);
                    addAppearance(rank, AppearanceEnemyType.TO_AND_FROM, 2, 2, 400);
                    addAppearance(0, AppearanceEnemyType.BLOCK, 0, 6, 350);
                    appearanceCnt += 2000;
                    break;
                case 13:
                    addAppearance(rank, AppearanceEnemyType.CHASE, 2, 1, 1);
                    addAppearance(rank, AppearanceEnemyType.CHASE, 0, 3, 20);
                    appearanceCnt += 1200;
                    break;
                case 14:
                    addAppearance(rank * 1.1f, AppearanceEnemyType.ROLL, 2, 1, 1);
                    addAppearance(0, AppearanceEnemyType.BLOCK, 0, 10, 60);
                    appearanceCnt += 1000;
                    break;
                case 15:
                    addAppearance(rank, AppearanceEnemyType.TO_AND_FROM, 1, 2, 250);
                    addAppearance(rank, AppearanceEnemyType.CHASE, 1, 2, 250);
                    appearanceCnt += 2000;
                    break;
            }
        }

        bool forced = false;
        if (cn <= 0)
            forced = true;
        int idx = appearanceIdx;
        for (int i = 0; i < appearances.Count; i++)
        {
            if (idx == appearanceNextIdx)
                break;
            if (!(appearances[idx].move_3(rand, cntInc, forced)))
            {
                if (idx == appearanceIdx)
                {
                    appearanceIdx++;
                    if (appearanceIdx >= appearances.Count)
                        appearanceIdx = 0;
                }
            }

            idx++;
            if (idx >= appearances.Count)
                idx = 0;
        }

        if (rank > trgRank * 0.9f)
            rank = trgRank * 0.9f;
        rank += trgRank / GameMath.sqrt(trgRank - rank) * 0.0006f;
    }

    public void downRank()
    {
        if (rankDownCnt % 2 == 0)
        {
            rank *= 0.5f;
        }
        else
        {
            rank *= 0.1f;
            enemies.slowdown();
            bullets.slowdown();
            clearAppearances();
            appearanceCnt = 120;
        }

        trgRank += 20 / GameMath.sqrt(trgRank / 30);
        rankDownCnt++;
    }

    public void addAppearance(float rank, int type, int size, int num, int interval)
    {
        Appearance a = appearances[appearanceNextIdx];
        appearanceNextIdx++;
        if (appearanceNextIdx >= appearances.Count)
            appearanceNextIdx = 0;
        a.set_5_Single_Int32_Int32_Int32_Int32(rank, type, size, num, interval);
    }

    public Enemy set_9_EnemySpec_Single_Single_Single_Single_Single_Single_Single_Single(EnemySpec es, float x, float y, float z, float deg, float sx = 1, float sy = 1, float sz = 1, float massScale = 1)
    {
        // TODO(tcs): this is no TinyC#: DefaultExpression
        Enemy e = default(Enemy);
        // TODO(tcs): a question about the kind of a class: a union, an enum of kinds or a method of an interface
        if ((((es is Block ? (Block)es : null))) != null && enemies.countBlocks() > MAX_BLOCKS_NUM)
            return null;
        // TODO(tcs): a question about the kind of a class: a union, an enum of kinds or a method of an interface
        if ((((es is CentHead ? (JointedEnemySpec)es : null))) != null)
        {
            // TODO(tcs): this may not be there: take it out with is { } or is not { }
            // TODO(tcs): a question about the kind of a class: a union, an enum of kinds or a method of an interface
            e = (((es is CentHead ? (JointedEnemySpec)es : null))).setJointedEnemies_5(enemies, x, y, z, deg);
        }
        else
        {
            e = enemies.getInstance();
            if (!((e) != null))
                return null;
            if (!(e.set_10(es, x, y, z, deg, sx, sy, sz, massScale)))
                return null;
        }

        return e;
    }

    public EnemySpec blockSpec()
    {
        return _blockSpec;
    }
}

class Appearance
{
    public required Field field;
    public required Ship ship;
    public required BulletPool bullets;
    public required World world;
    public required StageManager stageManager;
    // TODO(tcs): give spec a value
    public EnemySpec spec;
    public required Vector blockAppPos;
    public float cnt = 0;
    public required int num;
    public int interval = 0;
    public int appType = 0;
    public static Appearance Make(Field field, Ship ship, BulletPool bullets, World world, StageManager stageManager)
    {
        return new Appearance
        {
            field = field,
            ship = ship,
            bullets = bullets,
            world = world,
            stageManager = stageManager,
            blockAppPos = new Vector { },
            num = 0,
        };
    }

    public void set_5_Single_Int32_Int32_Int32_Int32(float rank, int type, int size, int num, int interval)
    {
        appType = AppearanceAppearanceType.NORMAL;
        switch (type)
        {
            case AppearanceEnemyType.TO_AND_FROM:
                spec = CentHeadToAndFrom.create(field, ship, bullets, world, rank, size);
                break;
            case AppearanceEnemyType.CHASE:
                spec = CentHeadChase.create(field, ship, bullets, world, rank, size);
                break;
            case AppearanceEnemyType.ROLL:
                spec = CentHeadRoll.create(field, ship, bullets, world, rank, size);
                break;
            case AppearanceEnemyType.BLOCK:
                spec = stageManager.blockSpec();
                appType = AppearanceAppearanceType.BLOCK;
                blockAppPos.x = field.size().x * 2;
                blockAppPos.y = field.size().y * 2;
                break;
        }

        this.num = num;
        this.interval = interval;
        cnt = 0;
    }

    public bool move_3(Rand rand, float cntInc, bool forced)
    {
        if (num <= 0)
            return false;
        if (forced)
        {
            if (cnt > 5)
                cnt = 5;
        }

        cnt -= cntInc;
        if (cnt < 0)
        {
            cnt = interval;
            switch (appType)
            {
                case AppearanceAppearanceType.NORMAL:
                    _ = stageManager.set_9_EnemySpec_Single_Single_Single_Single_Single_Single_Single_Single(spec, rand.nextSignedFloat(field.size().x * 0.5f), rand.nextSignedFloat(field.size().y * 0.5f), 10, rand.nextSignedFloat(Math.PI));
                    break;
                case AppearanceAppearanceType.BLOCK:
                    float xs = 1 + rand.nextFloat(1);
                    float ys = 1 + rand.nextFloat(1);
                    float zs = 1 + rand.nextFloat(1);
                    if (rand.nextInt(3) == 0)
                    {
                        switch (rand.nextInt(3))
                        {
                            case 0:
                                xs *= (2 + rand.nextFloat(2));
                                break;
                            case 1:
                                ys *= (2 + rand.nextFloat(2));
                                break;
                            case 2:
                                zs *= (2 + rand.nextFloat(2));
                                break;
                        }
                    }

                    if (GameMath.fabs(blockAppPos.x) >= field.size().x)
                        blockAppPos.x = rand.nextSignedFloat(field.size().x * 0.5f);
                    if (GameMath.fabs(blockAppPos.y) >= field.size().y)
                        blockAppPos.y = rand.nextSignedFloat(field.size().y * 0.5f);
                    _ = stageManager.set_9_EnemySpec_Single_Single_Single_Single_Single_Single_Single_Single(spec, blockAppPos.x, blockAppPos.y, 10, rand.nextSignedFloat(Math.PI), xs, ys, zs, xs * ys * zs);
                    blockAppPos.x += rand.nextSignedFloat(0.5f);
                    blockAppPos.y += rand.nextSignedFloat(0.5f);
                    break;
            }

            num--;
        }

        return true;
    }
}

static class AppearanceEnemyType
{
    public const int TO_AND_FROM = 0;
    public const int CHASE = 1;
    public const int ROLL = 2;
    public const int BLOCK = 3;
}

static class AppearanceAppearanceType
{
    public const int NORMAL = 0;
    public const int BLOCK = 1;
}
