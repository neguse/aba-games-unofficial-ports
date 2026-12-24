// Copyright 2006 Kenta Cho. Some rights reserved.

class StageManager
{
    public const int MAX_BLOCKS_NUM = 16;
    public Rand rand = new Rand { };
    public float rank = 0;
    public float trgRank = 0;
    public List<Appearance> appearances = [];
    public int appearanceIdx = 0;
    public int appearanceNextIdx = 0;
    public float appearanceCnt = 0;
    public EnemySpec _blockSpec = new Block { };
    public int cnt = 0;
    public int rankDownCnt = 0;
    public bool idle = false;
    public void init()
    {
        for (int i = 0; i < 32; i++)
            appearances.Add(new Appearance { });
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
        Ode.Seed(randSeed);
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
        var enemies = Game.manager.enemies;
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
                default:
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
        var bullets = Game.manager.bullets;
        var enemies = Game.manager.enemies;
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
        a.setUp(rank, type, size, num, interval);
    }

    // 敵を 1 つ出す。敵の数が足りないか、block が多すぎれば null。
    public Enemy? addEnemy(EnemySpec es, float x, float y, float z, float deg, float sx = 1, float sy = 1, float sz = 1, float massScale = 1)
    {
        var enemies = Game.manager.enemies;
        if (es is Block && enemies.countBlocks() > MAX_BLOCKS_NUM)
            return null;
        if (es is CentHead head)
            return head.setJointedEnemies_5(x, y, z, deg);
        if (enemies.getInstance() is not { } e)
            return null;
        return e.setUp(es, x, y, z, deg, sx, sy, sz, massScale) ? e : null;
    }

    public EnemySpec blockSpec()
    {
        return _blockSpec;
    }
}

class Appearance
{
    public EnemySpec spec = new Block { };
    public Vector blockAppPos = new Vector { };
    public float cnt = 0;
    public int num = 0;
    public int interval = 0;
    public int appType = 0;

    public void setUp(float rank, int type, int size, int num, int interval)
    {
        var field = Game.manager.field;
        var stageManager = Game.manager.stageManager;
        appType = AppearanceAppearanceType.NORMAL;
        switch (type)
        {
            case AppearanceEnemyType.TO_AND_FROM:
                spec = CentHeadToAndFrom.create(rank, size);
                break;
            case AppearanceEnemyType.CHASE:
                spec = CentHeadChase.create(rank, size);
                break;
            case AppearanceEnemyType.ROLL:
                spec = CentHeadRoll.create(rank, size);
                break;
            case AppearanceEnemyType.BLOCK:
                spec = stageManager.blockSpec();
                appType = AppearanceAppearanceType.BLOCK;
                blockAppPos.x = field.size().x * 2;
                blockAppPos.y = field.size().y * 2;
                break;
            default:
                break;
        }

        this.num = num;
        this.interval = interval;
        cnt = 0;
    }

    public bool move_3(Rand rand, float cntInc, bool forced)
    {
        var field = Game.manager.field;
        var stageManager = Game.manager.stageManager;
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
                    _ = stageManager.addEnemy(spec, rand.nextSignedFloat(field.size().x * 0.5f), rand.nextSignedFloat(field.size().y * 0.5f), 10, rand.nextSignedFloat(Math.PI));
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
                            default:
                                break;
                        }
                    }

                    if (GameMath.fabs(blockAppPos.x) >= field.size().x)
                        blockAppPos.x = rand.nextSignedFloat(field.size().x * 0.5f);
                    if (GameMath.fabs(blockAppPos.y) >= field.size().y)
                        blockAppPos.y = rand.nextSignedFloat(field.size().y * 0.5f);
                    _ = stageManager.addEnemy(spec, blockAppPos.x, blockAppPos.y, 10, rand.nextSignedFloat(Math.PI), xs, ys, zs, xs * ys * zs);
                    blockAppPos.x += rand.nextSignedFloat(0.5f);
                    blockAppPos.y += rand.nextSignedFloat(0.5f);
                    break;
                default:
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
