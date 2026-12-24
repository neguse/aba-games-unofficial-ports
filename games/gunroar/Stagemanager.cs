// Copyright 2005 Kenta Cho. Some rights reserved.

class StageManager
{
    public const float RANK_INC_BASE = 0.0018f;
    public const int BLOCK_DENSITY_MIN = 0;
    public const int BLOCK_DENSITY_MAX = 3;
    public GunroarRand rand = new GunroarRand { };
    public float rank = 1;
    public float baseRank = 1;
    public float addRank = 0;
    public float rankVel = 0;
    public float rankInc = 0;
    public List<EnemyAppearance> enemyApp = [new EnemyAppearance { }, new EnemyAppearance { }, new EnemyAppearance { }];
    public int blockDensity = 2;
    public int batteryNum = 0;
    // 次に地形の上に出す台。まだ作っていなければ null。
    EnemySpec? platformEnemySpec = null;
    public bool bossMode = false;
    public int bossAppCnt = 0;
    public int bossAppTime = 0;
    public int bossAppTimeBase = 0;
    public int bgmStartCnt = 0;
    public void setRandSeed(int seed)
    {
        rand.setSeed(seed);
    }

    public void start(float rankIncRatio)
    {
        baseRank = 1;
        rank = 1;

        rankVel = 0;
        addRank = 0;

        rankInc = RANK_INC_BASE * rankIncRatio;
        blockDensity = rand.nextInt(BLOCK_DENSITY_MAX - BLOCK_DENSITY_MIN + 1) + BLOCK_DENSITY_MIN;
        bossMode = false;
        bossAppTimeBase = 60 * 1000;
        resetBossMode();
        gotoNextBlockArea();
        bgmStartCnt = -1;
    }

    public void startBossMode()
    {
        bossMode = true;
        bossAppCnt = 2;
        SoundManager.fadeBgm();
        bgmStartCnt = 120;
        rankVel = 0;
    }

    public void resetBossMode()
    {
        if (bossMode)
        {
            bossMode = false;
            SoundManager.fadeBgm();
            bgmStartCnt = 120;
            bossAppTimeBase = bossAppTimeBase + (30 * 1000);
        }

        bossAppTime = bossAppTimeBase;
    }

    public void move()
    {
        var field = Game.manager.field;
        var ship = Game.manager.ship;
        var enemies = Game.manager.enemies;
        bgmStartCnt--;
        if (bgmStartCnt == 0)
        {
            if (bossMode)
                SoundManager.playNamedBgm("gr0.ogg");
            else
                SoundManager.nextBgm();
        }

        if (bossMode)
        {
            addRank = addRank * (0.999f);
            if ((!enemies.hasBoss()) && (bossAppCnt <= 0))
                resetBossMode();
        }
        else
        {
            float rv = field.lastScrollY / ship.scrollSpeedBase - 2;
            bossAppTime = bossAppTime - (17);
            if (bossAppTime <= 0)
            {
                bossAppTime = 0;
                startBossMode();
            }

            if (rv > 0)
            {
                rankVel = rankVel + (rv * rv * 0.0004f * baseRank);
            }
            else
            {
                rankVel = rankVel + (rv * baseRank);
                if (rankVel < 0)
                    rankVel = 0;
            }

            addRank = addRank + (rankInc * (rankVel + 1));
            addRank = addRank * (0.999f);
            baseRank = baseRank + (rankInc + addRank * 0.0001f);
        }

        rank = baseRank + addRank;
        foreach (var ea in enemyApp)
            ea.move(enemies, field);
    }

    public void shipDestroyed()
    {
        rankVel = 0;
        if (!bossMode)
            addRank = 0;
        else
            addRank = addRank / (2);
    }

    public void gotoNextBlockArea()
    {
        var enemies = Game.manager.enemies;
        if (bossMode)
        {
            bossAppCnt--;
            if (bossAppCnt == 0)
            {
                EnemySpec boss = ShipEnemySpec.Make(rank, ShipEnemySpecShipClass.BOSS, rand);
                if (enemies.getInstance() is { } en)
                {
                    if (boss.setFirstState(en.state, EnemyStateAppearanceType.CENTER))
                        en.set(boss);
                }
                else
                {
                    resetBossMode();
                }
            }

            foreach (var ea in enemyApp)
                ea.unset();
            return;
        }

        bool noSmallShip = false;
        if ((blockDensity < BLOCK_DENSITY_MAX) && (rand.nextInt(2) == 0))
            noSmallShip = true;
        else
            noSmallShip = false;
        blockDensity = blockDensity + (rand.nextSignedInt(1));
        if (blockDensity < BLOCK_DENSITY_MIN)
            blockDensity = BLOCK_DENSITY_MIN;
        else if (blockDensity > BLOCK_DENSITY_MAX)
            blockDensity = BLOCK_DENSITY_MAX;
        batteryNum = GameMath.integer(((blockDensity + rand.nextSignedFloat(1)) * 0.75f));
        float tr = rank;
        int largeShipNum = GameMath.integer(((2 - blockDensity + rand.nextSignedFloat(1)) * 0.5f));
        if (noSmallShip)
            largeShipNum = GameMath.integer(largeShipNum * 1.5f);
        else
            largeShipNum = GameMath.integer(largeShipNum * 0.5f);
        int appType = rand.nextInt(2);
        if (largeShipNum > 0)
        {
            float lr = tr * (0.25f + rand.nextFloat(0.15f));
            if (noSmallShip)
                lr = lr * (1.5f);
            tr = tr - (lr);
            enemyApp[0].set(ShipEnemySpec.Make(lr / largeShipNum, ShipEnemySpecShipClass.LARGE, rand), largeShipNum, appType, rand);
        }
        else
        {
            enemyApp[0].unset();
        }

        if (batteryNum > 0)
        {
            var platform = PlatformEnemySpec.Make();
            float pr = tr * (0.3f + rand.nextFloat(0.1f));
            PlatformEnemySpec.setParam(platform, pr / batteryNum, rand);
            platformEnemySpec = platform;
        }

        appType = (appType + 1) % 2;
        int middleShipNum = GameMath.integer(((4 - blockDensity + rand.nextSignedFloat(1)) * 0.66f));
        if (noSmallShip)
            middleShipNum = middleShipNum * (2);
        if (middleShipNum > 0)
        {
            float mr = 0;
            if (noSmallShip)
                mr = tr;
            else
                mr = tr * (0.33f + rand.nextFloat(0.33f));
            tr = tr - (mr);
            enemyApp[1].set(ShipEnemySpec.Make(mr / middleShipNum, ShipEnemySpecShipClass.MIDDLE, rand), middleShipNum, appType, rand);
        }
        else
        {
            enemyApp[1].unset();
        }

        if (!noSmallShip)
        {
            appType = EnemyStateAppearanceType.TOP;
            int smallShipNum = GameMath.integer((Math.Sqrt(3 + tr) * (1 + rand.nextSignedFloat(0.5f)) * 2)) + 1;
            if (smallShipNum > 256)
                smallShipNum = 256;
            enemyApp[2].set(SmallShipEnemySpec.Make(tr / smallShipNum, rand), smallShipNum, appType, rand);
        }
        else
        {
            enemyApp[2].unset();
        }
    }

    public void addBatteries(List<PlatformPos> platformPos, int platformPosNum)
    {
        var field = Game.manager.field;
        var enemies = Game.manager.enemies;
        if (platformEnemySpec is not { } platform)
            return;
        int ppn = platformPosNum;
        int bn = batteryNum;
        for (int i = 0; i < 100; i++)
        {
            if ((ppn <= 0) || (bn <= 0))
                break;
            int ppi = rand.nextInt(platformPosNum);
            for (int j = 0; j < platformPosNum; j++)
            {
                if (!platformPos[ppi].used)
                    break;
                ppi++;
                if (ppi >= platformPosNum)
                    ppi = 0;
            }

            if (platformPos[ppi].used)
                break;
            if (enemies.getInstance() is not { } en)
                break;
            platformPos[ppi].used = true;
            ppn--;
            Vector p = field.convertToScreenPos(GameMath.integer(platformPos[ppi].pos.x), GameMath.integer(platformPos[ppi].pos.y));
            if (!PlatformEnemySpec.setOnGround(platform, en.state, p.x, p.y, platformPos[ppi].deg))
                continue;
            for (int nearIndex = 0; nearIndex < platformPosNum; nearIndex++)
            {
                if (((Math.Abs(platformPos[ppi].pos.x - platformPos[nearIndex].pos.x) <= 1) && (Math.Abs(platformPos[ppi].pos.y - platformPos[nearIndex].pos.y) <= 1)) && (!platformPos[nearIndex].used))
                {
                    platformPos[nearIndex].used = true;
                    ppn--;
                }
            }

            en.set(platform);
            bn--;
        }
    }

    public void draw(List<float> model)
    {
        Letter.drawNum(model, GameMath.integer((rank * 1000)), 620, 10, 10, 0, 0, 33, 3);
        Letter.drawTime(model, bossAppTime, 120, 20, 7);
    }

    public float rankMultiplier()
    {
        return rank;
    }
}

class EnemyAppearance
{
    // 出す敵。出さない間は null。
    EnemySpec? spec = null;
    public float nextAppDist = 0;
    public float nextAppDistInterval = 1;
    public int appType = 0;
    public void set(EnemySpec s, int num, int appType, GunroarRand rand)
    {
        spec = s;
        nextAppDistInterval = ((float)Field.NEXT_BLOCK_AREA_SIZE) / num;
        nextAppDist = rand.nextFloat(nextAppDistInterval);
        this.appType = appType;
    }

    public void unset()
    {
        spec = null;
    }

    public void move(EnemyPool enemies, Field field)
    {
        if (spec is not { } next)
            return;
        nextAppDist = nextAppDist - (field.lastScrollY);
        if (nextAppDist <= 0)
        {
            nextAppDist = nextAppDist + (nextAppDistInterval);
            appear(enemies, next);
        }
    }

    void appear(EnemyPool enemies, EnemySpec next)
    {
        if (enemies.getInstance() is { } en)
        {
            if (next.setFirstState(en.state, appType))
                en.set(next);
        }
    }
}
