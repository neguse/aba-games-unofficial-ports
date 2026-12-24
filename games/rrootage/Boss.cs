// Copyright 2002-2003 Kenta Cho. All rights reserved.
using Lub;

static class RrBoss
{
    public static Boss boss = new Boss { };
    public static BossShape bossShape = new BossShape { };
    public static int bossTimer = 0;
    public static void initBoss()
    {
        boss.x = RrConstants.BOSS_INITIAL_X;
        boss.y = RrConstants.BOSS_INITIAL_Y;
        boss.d = 0;
        boss.cnt = 0;
    }

    public static Vector bossPos = new Vector { };
    public static Vector getBossPos()
    {
        bossPos.x = boss.x;
        bossPos.y = boss.y;
        return bossPos;
    }

    public static void setBatteryGroupPos(BatteryGroup right, BatteryGroup left, int cx, int cy)
    {
        int r = 0;
        int i = 0;
        int x = 0;
        int y = 0;
        int bn = 0;
        int d = 0;
        int ox = 0;
        int oy = 0;
        bn = right.batteryNum;
        if (RrRandom.randN(4) == 0)
        {
            r = RrRandom.randN(5000) + 5000;
            d = RrRandom.randN(1024);
            {
                i = 0;
                while (i < bn)
                {
                    d = d & (1023);
                    x = cx + (GameMath.signedShift((RrAngles.sctbl[(d)] * r), 8));
                    y = cy + (GameMath.signedShift((RrAngles.sctbl[(d + 256)] * r), 8));
                    right.battery[(i)].x = x;
                    right.battery[(i)].y = y;
                    left.battery[(i)].x = -x;
                    left.battery[(i)].y = y;
                    i++;
                    d = d + (GameMath.integer(1024 / bn));
                }
            }
        }
        else
        {
            r = RrRandom.randN(4000) + 4000;
            d = RrRandom.randN(1024);
            ox = (GameMath.signedShift((RrAngles.sctbl[(d)] * r), 8));
            oy = (GameMath.signedShift((RrAngles.sctbl[(d + 256)] * r), 8));
            x = cx - GameMath.integer((bn - 1) * ox / 2);
            y = cy - GameMath.integer((bn - 1) * oy / 2);
            {
                i = 0;
                while (i < bn)
                {
                    x = x + (ox);
                    y = y + (oy);
                    right.battery[(i)].x = x;
                    right.battery[(i)].y = y;
                    left.battery[(i)].x = -x;
                    left.battery[(i)].y = y;
                    i++;
                }
            }
        }
    }

    public static List<float> baseSize = [
        0.4f,
        0.36f,
        0.3f
    ];
    public static List<List<int>> shapePtn = [
        [
            3,
            2,
            4,
            6
        ],
        [
            5,
            0,
            2,
            3,
            4,
            5
        ],
        [
            4,
            0,
            1,
            4,
            5
        ]
    ];
    public static void setBatteryShape(BatteryShape shape)
    {
        int i = 0;
        if (RrAttract.mode == RrConstants.IKA_MODE)
        {
            shape.color = RrRandom.randN(2);
        }
        else
        {
            shape.color = RrRandom.randN(RrConstants.BULLET_COLOR_NUM);
        }

        {
            i = 0;
            while (i < RrConstants.BULLET_TYPE_NUM)
            {
                if (RrAttract.mode == RrConstants.IKA_MODE)
                {
                    shape.bulletShape[(i)] = RrRandom.randN(2);
                    shape.bulletSize[(i)] = baseSize[(i)] * ((float)(256 + RrRandom.randN(72)) / 256.0f);
                }
                else
                {
                    shape.bulletShape[(i)] = shapePtn[(i)][(RrRandom.randN(shapePtn[(i)][(0)] + 1))];
                    shape.bulletSize[(i)] = baseSize[(i)] * ((float)(224 + RrRandom.randN(96)) / 256.0f);
                }
                i++;
            }
        }
    }

    public static void setAttackIndex(Attack at, int center)
    {
        int i = 0;
        if (((center) != 0))
        {
            switch (RrRandom.randN(3))
            {
                case 0 or 1:
                    at.barrageType = RrConstants.NORMAL_BARRAGE;
                    break;
                case 2:
                    at.barrageType = RrConstants.SIMPLE_BARRAGE;
                    break;
            }
        }
        else
        {
            switch (RrRandom.randN(2))
            {
                case 0:
                    at.barrageType = RrConstants.NORMAL_BARRAGE;
                    break;
                case 1:
                    at.barrageType = RrConstants.REVERSIBLE_BARRAGE;
                    break;
            }
        }

        at.xReverse = RrRandom.randN(2) * 2 - 1;
        if ((at.barrageType == RrConstants.REVERSIBLE_BARRAGE) && (RrRandom.randN(4) == 0))
        {
            at.xrAlter = 1;
        }
        else
        {
            at.xrAlter = 0;
        }

        at.barrageIdx = RrRandom.randN(RrBarrage.barragePatternNum[(at.barrageType)]);
        {
            i = 0;
            while (i < RrConstants.MORPH_PATTERN_MAX)
            {
                at.morphIdx[(i)] = RrRandom.randN(RrBarrage.barragePatternNum[(RrConstants.MORPH_BARRAGE)]);
                i++;
            }
        }

        if ((at.barrageType != RrConstants.SIMPLE_BARRAGE) && (RrRandom.randN(4) == 0))
            at.morphHalf = 1;
        else
            at.morphHalf = 0;
        if (RrAttract.mode == RrConstants.IKA_MODE)
        {
            int ir = RrRandom.randN(8);
            int it = 0;
            if (((center) != 0))
            {
                if (ir < 4)
                    it = RrConstants.IKA_ALTERNATE;
                else if (ir < 7)
                    it = RrConstants.IKA_ALTERNATE_SHOT;
                else
                    it = RrConstants.IKA_HALF;
            }
            else
            {
                if (ir < 3)
                    it = RrConstants.IKA_FIX;
                else if (ir < 6)
                    it = RrConstants.IKA_ALTERNATE;
                else
                    it = RrConstants.IKA_ALTERNATE_SHOT;
            }

            at.ikaType = it;
        }
    }

    public static void setAttackRank(Attack at, float rank)
    {
        if (rank <= 0.3f)
        {
            at.rank = rank;
            at.morphCnt = 0;
            at.speedRank = 1;
        }
        else
        {
            at.rank = rank * (90 + RrRandom.randN(38)) / 256.0f;
            if (at.rank > 0.8f)
            {
                at.rank = 0.2f * (RrRandom.randN(8) + 1) / 8.0f + 0.8f;
            }

            rank = rank / ((at.rank + 2));
            if (RrAttract.mode == RrConstants.IKA_MODE)
            {
                at.speedRank = GameMath.sqrt(rank) * (RrRandom.randN(80) + 256) / 256;
            }
            else if (RrAttract.mode == RrConstants.GW_MODE)
            {
                at.speedRank = GameMath.sqrt(rank) * (RrRandom.randN(92) + 236) / 256;
            }
            else
            {
                at.speedRank = GameMath.sqrt(rank) * (RrRandom.randN(128) + 192) / 256;
            }

            if (at.speedRank < 0.8f)
                at.speedRank = 0.8f;
            at.morphRank = rank / at.speedRank;
            at.morphCnt = 0;
            while (at.morphRank > 1)
            {
                at.morphCnt++;
                at.morphRank = at.morphRank / (3);
            }
        }

        at.morphType = -1;
        if (at.barrageType == RrConstants.SIMPLE_BARRAGE)
        {
            if (at.morphCnt == 0)
                at.morphCnt++;
            at.morphType = RrConstants.MORPH_HEAVY_BARRAGE;
            at.morphIdx[((at.morphCnt - 1) & (RrConstants.MORPH_PATTERN_MAX - 1))] = RrRandom.randN(RrBarrage.barragePatternNum[(RrConstants.MORPH_HEAVY_BARRAGE)]);
        }

        if (at.morphCnt == 0)
        {
            switch (RrAttract.mode)
            {
                case RrConstants.PSY_MODE:
                    at.morphCnt = 1;
                    at.morphType = RrConstants.PSY_MORPH_BARRAGE;
                    at.morphIdx[(0)] = RrRandom.randN(RrBarrage.barragePatternNum[(RrConstants.PSY_MORPH_BARRAGE)]);
                    break;
            }

            at.morphRank = 0.5f + RrRandom.randN(6) * 0.1f;
        }

        switch (RrAttract.mode)
        {
            case RrConstants.NORMAL_MODE:
                at.morphRank = at.morphRank * (0.7f);
                at.speedRank = at.speedRank * (0.8f);
                break;
            case RrConstants.PSY_MODE:
                at.speedRank = at.speedRank * (0.72f);
                break;
            case RrConstants.IKA_MODE:
                at.morphRank = at.morphRank * (0.8f);
                at.speedRank = at.speedRank * (0.77f);
                break;
            case RrConstants.GW_MODE:
                at.speedRank = at.speedRank * (0.8f);
                break;
        }
    }

    public static void setAttack(Attack at, float rank, int center)
    {
        setAttackIndex(at, center);
        setAttackRank(at, rank);
    }

    public static void setFoeBattery(Boss bs, Battery bt, Attack at, BatteryShape sp, Limiter lt, int idx)
    {
        List<int> mrp = Make(RrConstants.MORPH_PATTERN_MAX, () => 0);
        int i = 0;
        int mi = 0;
        int xr = 0;
        if (at.barrageType == RrConstants.NOT_EXIST)
        {
            bt.foe = null;
            return;
        }

        {
            i = 0;
            while (i < RrConstants.MORPH_PATTERN_MAX)
            {
                mrp[(i)] = RrBarrage.barragePattern[(RrConstants.MORPH_BARRAGE)][(at.morphIdx[(i)])].bulletml;
                i++;
            }
        }

        if (at.morphType >= 0)
        {
            switch (at.morphType)
            {
                case RrConstants.PSY_MORPH_BARRAGE:
                    mrp[(0)] = RrBarrage.barragePattern[(at.morphType)][(at.morphIdx[(0)])].bulletml;
                    break;
                default:
                    mi = (at.morphCnt - 1) & (RrConstants.MORPH_PATTERN_MAX - 1);
                    mrp[(mi)] = RrBarrage.barragePattern[(at.morphType)][(at.morphIdx[(mi)])].bulletml;
                    break;
            }
        }

        xr = at.xReverse;
        if ((((at.xrAlter) != 0)) && ((idx & 1) == 1))
            xr = -xr;
        bt.foe = RrFoe.addFoeBattery(bs.x + bt.x, bs.y + bt.y, at.rank, 512, 0, xr, mrp, at.morphCnt, at.morphHalf, at.morphRank, at.speedRank, sp.color, sp.bulletShape, sp.bulletSize, lt, at.ikaType, RrBarrage.barragePattern[(at.barrageType)][(at.barrageIdx)].bulletml);
    }

    public static void setBossWing(BossWing lw, BossWing rw, int size, int num)
    {
        int i = 0;
        int j = 0;
        {
            rw.wingNum = num;
            lw.wingNum = rw.wingNum;
        }

        {
            rw.size = 0;
            lw.size = rw.size;
        }

        {
            i = 0;
            while (i < num)
            {
                {
                    j = 0;
                    while (j < 2)
                    {
                        lw.x[(i)][(j)] = ((float)(RrRandom.randN(GameMath.integer(size / 2)) + GameMath.integer(size / 2)) / RrConstants.FIELD_SCREEN_RATIO) * (RrRandom.randN(2) * 2 - 1);
                        lw.y[(i)][(j)] = ((float)(RrRandom.randN(GameMath.integer(size / 2)) + GameMath.integer(size / 2)) / RrConstants.FIELD_SCREEN_RATIO) * (RrRandom.randN(2) * 2 - 1);
                        lw.z[(i)][(j)] = ((float)(RrRandom.randN(GameMath.integer(size / 2)) + GameMath.integer(size / 2)) / RrConstants.FIELD_SCREEN_RATIO) * (RrRandom.randN(2) * 2 - 1);
                        rw.x[(i)][(j)] = -lw.x[(i)][(j)];
                        rw.y[(i)][(j)] = lw.y[(i)][(j)];
                        rw.z[(i)][(j)] = lw.z[(i)][(j)];
                        j++;
                    }
                }
                i++;
            }
        }
    }

    public static void setBossTree(BatteryGroup bg, BossTree left, BossTree right)
    {
        int cx = 0;
        int cy = 0;
        int tn = 0;
        int bn = 0;
        int x = 0;
        int y = 0;
        int i = 0;
        {
            right.diffuse = 0;
            left.diffuse = right.diffuse;
        }

        bn = bg.batteryNum;
        {
            right.epNum = bn;
            left.epNum = right.epNum;
        }

        {
            cy = 0;
            cx = cy;
        }

        {
            i = 0;
            while (i < bn)
            {
                cx = cx + (bg.battery[(i)].x);
                cy = cy + (bg.battery[(i)].y);
                left.ex[(i)] = (float)bg.battery[(i)].x / RrConstants.FIELD_SCREEN_RATIO;
                left.ey[(i)] = (float)bg.battery[(i)].y / RrConstants.FIELD_SCREEN_RATIO;
                left.ez[(i)] = 0;
                right.ex[(i)] = -(float)bg.battery[(i)].x / RrConstants.FIELD_SCREEN_RATIO;
                right.ey[(i)] = (float)bg.battery[(i)].y / RrConstants.FIELD_SCREEN_RATIO;
                right.ez[(i)] = 0;
                setBossWing((left.eWing[(i)]), (right.eWing[(i)]), 5000, 1);
                i++;
            }
        }

        cx = GameMath.integer(cx / (bn));
        cy = GameMath.integer(cy / (bn));
        cx = GameMath.integer(cx / (2));
        cy = GameMath.integer(cy / (2));
        tn = 2 + RrRandom.randN(RrConstants.TREE_MAX_LENGTH - 2);
        {
            right.posNum = tn + 1;
            left.posNum = right.posNum;
        }

        {
            y = 0;
            x = y;
        }

        cx = GameMath.integer(cx / (tn));
        cy = GameMath.integer(cy / (tn));
        {
            i = 0;
            while (i <= tn)
            {
                if (i == 0)
                {
                    {
                        left.z[(i)] = 0;
                        left.y[(i)] = left.z[(i)];
                        left.x[(i)] = left.y[(i)];
                    }
                }
                else
                {
                    left.x[(i)] = (float)(x + RrRandom.randNS(2000)) / RrConstants.FIELD_SCREEN_RATIO;
                    left.y[(i)] = (float)(y + RrRandom.randNS(2000)) / RrConstants.FIELD_SCREEN_RATIO;
                    left.z[(i)] = (float)RrRandom.randNS(3000) / RrConstants.FIELD_SCREEN_RATIO;
                }

                right.x[(i)] = -left.x[(i)];
                right.y[(i)] = left.y[(i)];
                right.z[(i)] = left.z[(i)];
                x = x + (cx);
                y = y + (cy);
                setBossWing((left.wing[(i)]), (right.wing[(i)]), 10000, 2);
                i++;
            }
        }
    }

    public static int bossDstBaseTime = 0;
    public static void createBoss(int seed, float rank, int round)
    {
        int bn = 0;
        int bgn = 0;
        int lbn = 0;
        int bgni = 0;
        int i = 0;
        int j = 0;
        int wx = 0;
        int wy = 0;
        int cx = 0;
        int cy = 0;
        float tr = 0;
        float sr = 0;
        float sra = 0;
        int bx = 0;
        int by = 0;
        int idx1 = 0;
        int idx2 = 0;
        int maxX = -999999;
        int maxXY = 0;
        int vbgn = 0;
        int vn = 0;
        List<int> vbg = Make(GameMath.integer(RrConstants.BATTERY_GROUP_MAX / 2), () => 0);
        {
            vbgn = 0;
            maxXY = vbgn;
            cx = maxXY;
        }

        RrRandom.setSeed(seed);
        wx = 18000 + RrRandom.randN(round * 2000 + 5000);
        wy = 12000 + RrRandom.randN(round * 1500 + 3000);
        bn = GameMath.integer(round / 2) + 4 + RrRandom.randN(GameMath.integer(round / 2) + 2);
        while ((bn > 0) && (bgn < GameMath.integer(RrConstants.BATTERY_GROUP_MAX / 2)))
        {
            bgn++;
            lbn = RrRandom.randN(3) + 1;
            if (lbn >= bn)
            {
                boss.batteryGroup[(bgni)].batteryNum = bn;
                boss.batteryGroup[(bgni + 1)].batteryNum = bn;
                break;
            }

            bn = bn - (lbn);
            boss.batteryGroup[(bgni)].batteryNum = lbn;
            boss.batteryGroup[(bgni + 1)].batteryNum = lbn;
            bgni = bgni + (2);
        }

        boss.batteryGroupNum = bgn * 2;
        cy = -wy;
        {
            i = 0;
            while (i < bgn)
            {
                cx = RrRandom.randN(GameMath.integer(wx * 2 / 3)) + GameMath.integer(wx / 3);
                cy = cy + (GameMath.integer(wy * 3 / (bgn + 1)));
                setBatteryGroupPos((boss.batteryGroup[(i * 2)]), (boss.batteryGroup[(i * 2 + 1)]), cx, cy);
                if (cx > maxX)
                {
                    maxX = cx;
                    maxXY = cy;
                }

                if (i == 0)
                {
                    boss.collisionYUp = cy;
                }
                i++;
            }
        }

        boss.collisionX[(0)] = GameMath.integer(-maxX * 4 / 3);
        boss.collisionY[(0)] = maxXY;
        boss.collisionX[(4)] = GameMath.integer(maxX * 4 / 3);
        boss.collisionY[(4)] = maxXY;
        boss.collisionX[(1)] = GameMath.integer(-cx * 4 / 3);
        boss.collisionY[(1)] = cy;
        boss.collisionX[(3)] = GameMath.integer(cx * 4 / 3);
        boss.collisionY[(3)] = cy;
        boss.collisionX[(2)] = 0;
        boss.collisionY[(2)] = GameMath.integer(cy / 2);
        if (boss.collisionYUp > maxXY - 10000)
        {
            boss.collisionYUp = maxXY - 10000;
        }

        boss.shield = RrConstants.BOSS_SHIELD + GameMath.integer(round * (RrConstants.BOSS_SHIELD_MAX - RrConstants.BOSS_SHIELD) / 4);
        boss.patternChangeShield = GameMath.integer(boss.shield * (70 + RrRandom.randN(8)) / 256);
        {
            boss.damageCnt = 0;
            boss.damaged = boss.damageCnt;
        }

        bossDstBaseTime = (GameMath.integer(boss.shield / 40)) * RrConstants.BOSS_TIMER_COUNT_UP;
        setBatteryShape((boss.shape));
        {
            i = 0;
            while (i < bgn)
            {
                setBatteryShape((boss.batteryGroup[(i * 2)].shape));
                boss.batteryGroup[(i * 2 + 1)].shape.copyFrom(boss.batteryGroup[(i * 2)].shape);
                if (RrAttract.mode == RrConstants.IKA_MODE)
                {
                    boss.batteryGroup[(i * 2 + 1)].shape.color = boss.batteryGroup[(i * 2 + 1)].shape.color ^ (1);
                }
                i++;
            }
        }

        boss.patternNum = 4 + RrRandom.randN(3);
        {
            j = 0;
            while (j < boss.patternNum)
            {
                {
                    i = 0;
                    while (i < bgn)
                    {
                        setAttackIndex((boss.batteryGroup[(i * 2)].attack[(j)]), 0);
                        i++;
                    }
                }
                j++;
            }
        }

        {
            j = 0;
            while (j < boss.patternNum)
            {
                tr = rank;
                if (j == 0)
                {
                    tr = tr * (1.2f);
                    vbgn = 1 + GameMath.integer(bgn / 2);
                }
                else
                {
                    switch (RrRandom.randN(6))
                    {
                        case 0:
                            vbgn = 0;
                            break;
                        case 1 or 2 or 3 or 4:
                            vbgn = 1;
                            break;
                        case 5:
                            vbgn = 2;
                            break;
                    }
                }

                if (vbgn > bgn)
                    vbgn = bgn;
                {
                    i = 0;
                    while (i < bgn)
                    {
                        vbg[(i)] = 0;
                        i++;
                    }
                }

                {
                    i = 0;
                    while (i < vbgn)
                    {
                        vn = RrRandom.randN(bgn);
                        while (((vbg[(vn)]) != 0))
                        {
                            vn--;
                            if (vn < 0)
                                vn = vn + (bgn);
                        }

                        vbg[(vn)] = 1;
                        i++;
                    }
                }

                sra = tr / vbgn;
                {
                    i = 0;
                    while (i < bgn)
                    {
                        if ((tr > 0) && (((vbg[(i)]) != 0)))
                        {
                            sr = ((float)RrRandom.randN((GameMath.integer((sra * 256 + 1))))) / 256 + sra / 2;
                            if (sr > tr)
                                sr = tr;
                            bn = boss.batteryGroup[(i * 2)].batteryNum;
                            tr = tr - (sr);
                            sr = sr / ((bn * bn));
                            setAttackRank((boss.batteryGroup[(i * 2)].attack[(j)]), sr / bn);
                            boss.batteryGroup[(i * 2 + 1)].attack[(j)].copyFrom(boss.batteryGroup[(i * 2)].attack[(j)]);
                            boss.batteryGroup[(i * 2 + 1)].attack[(j)].xReverse = boss.batteryGroup[(i * 2 + 1)].attack[(j)].xReverse * (-1);
                            {
                                boss.batteryGroup[(i * 2 + 1)].limiter.max = GameMath.integer((rank * 5)) + 1;
                                boss.batteryGroup[(i * 2)].limiter.max = boss.batteryGroup[(i * 2 + 1)].limiter.max;
                            }
                        }
                        else
                        {
                            boss.batteryGroup[(i * 2)].attack[(j)].barrageType = RrConstants.NOT_EXIST;
                            boss.batteryGroup[(i * 2 + 1)].attack[(j)].barrageType = RrConstants.NOT_EXIST;
                        }
                        i++;
                    }
                }

                if (tr > 0)
                {
                    setAttack((boss.topAttack[(j)]), tr, 1);
                    boss.topLimiter.max = GameMath.integer((rank * 12)) + 2;
                }
                else
                {
                    boss.topAttack[(j)].barrageType = RrConstants.NOT_EXIST;
                }
                j++;
            }
        }

        boss.patternLgt = 420 + RrRandom.randN(90);
        boss.patternIdx = 1;
        boss.patternCnt = RrConstants.BOSS_PATTERN_CHANGE_CNT;
        boss.state = RrConstants.CREATING;
        boss.stateCnt = RrConstants.BOSS_PATTERN_CHANGE_CNT;
        wx = 10000 - round * 2000 + RrRandom.randN(4001 - round * 1000);
        wy = 4500 - round * 800 + RrRandom.randN(2001 - round * 500);
        boss.mpNum = RrRandom.randN(3) + 2;
        {
            i = 0;
            while (i < GameMath.integer(boss.mpNum / 2))
            {
                boss.mpx[(i * 2)] = RrRandom.randN(GameMath.integer(wx / 2)) + GameMath.integer(wx / 2);
                boss.mpx[(i * 2 + 1)] = -boss.mpx[(i * 2)];
                {
                    boss.mpy[(i * 2 + 1)] = RrRandom.randN(wy * 2) - wy + boss.y;
                    boss.mpy[(i * 2)] = boss.mpy[(i * 2 + 1)];
                }
                i++;
            }
        }

        if (boss.mpNum == 3)
        {
            boss.mpx[(2)] = 0;
            boss.mpy[(2)] = RrRandom.randN(wy * 2) - wy + boss.y;
        }

        {
            i = 0;
            while (i < 8)
            {
                idx1 = RrRandom.randN(boss.mpNum);
                idx2 = RrRandom.randN(boss.mpNum);
                if (idx1 == idx2)
                {
                    idx2++;
                    if (idx2 >= boss.mpNum)
                        idx2 = 0;
                }

                bx = boss.mpx[(idx1)];
                by = boss.mpy[(idx2)];
                boss.mpx[(idx1)] = boss.mpx[(idx2)];
                boss.mpy[(idx1)] = boss.mpy[(idx2)];
                boss.mpx[(idx2)] = bx;
                boss.mpy[(idx2)] = by;
                i++;
            }
        }

        boss.speed = RrRandom.randN(48) + 64 - 8 * round;
        boss.md = 2 + RrRandom.randN(3);
        boss.mpIdx = 0;
        boss.onRoute = 0;
        bossShape.r = 240;
        bossShape.g = 240;
        bossShape.b = 120;
        {
            i = 0;
            while (i < boss.batteryGroupNum)
            {
                BatteryGroup bg = null;
                bg = (boss.batteryGroup[(i)]);
                setBossTree(bg, (bossShape.tree[(i)]), (bossShape.tree[(i + 1)]));
                i = i + (2);
            }
        }

        bossTimer = 0;
    }

    public static void addBossTreeFrag(BossTree bt)
    {
        int i = 0;
        int dst = 0;
        int deg = 0;
        int ox = 0;
        int oy = 0;
        float x = 0;
        float y = 0;
        int bpn = 0;
        x = (float)boss.x / RrConstants.FIELD_SCREEN_RATIO;
        y = -(float)boss.y / RrConstants.FIELD_SCREEN_RATIO;
        bpn = bt.posNum - 1;
        {
            i = 0;
            while (i < bpn)
            {
                ox = GameMath.integer(((bt.x[(i + 1)] - bt.x[(i)]) * 256));
                oy = -GameMath.integer(((bt.y[(i + 1)] - bt.y[(i)]) * 256));
                dst = RrAngles.getDistance(ox, oy);
                deg = RrAngles.getDeg(ox, oy);
                RrFrag.addBossFrag((bt.x[(i + 1)] + bt.x[(i)]) / 2 + x, -(bt.y[(i + 1)] + bt.y[(i)]) / 2 + y, (bt.z[(i + 1)] + bt.z[(i)]) / 2, (float)dst / 512, deg);
                i++;
            }
        }

        {
            i = 0;
            while (i < bt.epNum)
            {
                ox = GameMath.integer(((bt.ex[(i)] - bt.x[(bpn)]) * 256));
                oy = -GameMath.integer(((bt.ey[(i)] - bt.y[(bpn)]) * 256));
                dst = RrAngles.getDistance(ox, oy);
                deg = RrAngles.getDeg(ox, oy);
                RrFrag.addBossFrag((bt.ex[(i)] + bt.x[(bpn)]) / 2 + x, -(bt.ey[(i)] + bt.y[(bpn)]) / 2 + y, (bt.ez[(i)] + bt.z[(bpn)]) / 2, (float)dst / 512, deg);
                i++;
            }
        }
    }

    public static void addBossTreeFragPart()
    {
        addBossTreeFrag((bossShape.tree[(RrRandom.randN(boss.batteryGroupNum))]));
    }

    public static void destroyBoss()
    {
        boss.state = RrConstants.DESTROIED;
        boss.patternCnt = 999999;
        boss.stateCnt = RrConstants.BOSS_PATTERN_CHANGE_CNT * 2;
        RrFoe.clearFoes();
        RrSound.playChunk(5);
        RrScreen.setScreenShake(0, RrConstants.BOSS_PATTERN_CHANGE_CNT * 2);
        RrShip.ship.absEng = 0;
    }

    public static int handleLimiter(Limiter lt, int allLmtOn)
    {
        if (!(((lt.on) != 0)))
        {
            if (lt.cnt > lt.max)
            {
                lt.on = 1;
                lt.cnt = GameMath.integer(lt.cnt / (3));
                lt.cnt = lt.cnt + (32);
            }
        }

        if (((boss.cnt & 3) == 0) && (lt.cnt > 0))
        {
            lt.cnt--;
            if (((allLmtOn) != 0))
                lt.cnt = lt.cnt - (2);
            if ((((lt.on) != 0)) && (lt.cnt <= 0))
            {
                lt.on = 0;
                lt.cnt = 0;
            }
        }

        return lt.on;
    }

    public static int allLmtOn = 0;
    public static void moveBoss()
    {
        int bpi = 0;
        int i = 0;
        int j = 0;
        int ax = 0;
        int ay = 0;
        int d = 0;
        int od = 0;
        int aod = 0;
        int emd = 0;
        int dfsChg = 0;
        int lmtOn = 0;
        boss.patternCnt--;
        if (boss.patternCnt < 0)
        {
            if (boss.state == RrConstants.LAST_ATTACK)
            {
                boss.patternCnt = 999999;
            }
            else
            {
                boss.patternCnt = boss.patternLgt;
            }

            bpi = boss.patternIdx;
            boss.topLimiter.cnt = 0;
            boss.topLimiter.on = 0;
            setFoeBattery(boss, (boss.topBattery), (boss.topAttack[(bpi)]), (boss.shape), (boss.topLimiter), 0);
            {
                i = 0;
                while (i < boss.batteryGroupNum)
                {
                    BatteryGroup bg = (boss.batteryGroup[(i)]);
                    bg.limiter.cnt = 0;
                    bg.limiter.on = 0;
                    {
                        j = 0;
                        while (j < bg.batteryNum)
                        {
                            setFoeBattery(boss, (bg.battery[(j)]), (bg.attack[(bpi)]), (bg.shape), (bg.limiter), j);
                            j++;
                        }
                    }
                    i++;
                }
            }
        }
        else if (boss.patternCnt == RrConstants.BOSS_PATTERN_CHANGE_CNT)
        {
            if (((boss.topBattery.foe) != null))
                RrFoe.removeFoeForced(boss.topBattery.foe);
            {
                i = 0;
                while (i < boss.batteryGroupNum)
                {
                    BatteryGroup bg = (boss.batteryGroup[(i)]);
                    {
                        j = 0;
                        while (j < bg.batteryNum)
                        {
                            if (((bg.battery[(j)].foe) != null))
                                RrFoe.removeFoeForced(bg.battery[(j)].foe);
                            j++;
                        }
                    }
                    i++;
                }
            }
        }
        else if (boss.patternCnt < RrConstants.BOSS_PATTERN_CHANGE_CNT)
        {
            if (boss.patternCnt <= GameMath.integer(RrConstants.BOSS_PATTERN_CHANGE_CNT / 2))
            {
                if ((boss.patternCnt == GameMath.integer(RrConstants.BOSS_PATTERN_CHANGE_CNT / 2)) && (boss.state == RrConstants.ATTACKING))
                {
                    boss.patternIdx++;
                    if (boss.patternIdx >= boss.patternNum)
                        boss.patternIdx = 1;
                }

                dfsChg = 6;
            }
            else
            {
                dfsChg = -6;
            }

            if (boss.topAttack[(boss.patternIdx)].barrageType != RrConstants.NOT_EXIST)
            {
                bossShape.diffuse = bossShape.diffuse + (dfsChg);
                if (bossShape.diffuse < 0)
                    bossShape.diffuse = 0;
                else if (bossShape.diffuse > 255)
                    bossShape.diffuse = 255;
            }

            {
                i = 0;
                while (i < boss.batteryGroupNum)
                {
                    BatteryGroup bg = (boss.batteryGroup[(i)]);
                    if (bg.attack[(boss.patternIdx)].barrageType != RrConstants.NOT_EXIST)
                    {
                        bossShape.tree[(i)].diffuse = bossShape.tree[(i)].diffuse + (dfsChg);
                        if (bossShape.tree[(i)].diffuse < 0)
                            bossShape.tree[(i)].diffuse = 0;
                        else if (bossShape.tree[(i)].diffuse > 255)
                            bossShape.tree[(i)].diffuse = 255;
                    }
                    i++;
                }
            }
        }

        if (boss.state >= RrConstants.DESTROIED_END)
        {
            boss.d = 0;
            boss.x = boss.x + (GameMath.signedShift((RrConstants.BOSS_INITIAL_X - boss.x), 6));
            boss.y = boss.y + (GameMath.signedShift((RrConstants.BOSS_INITIAL_Y - boss.y), 6));
        }
        else
        {
            ax = boss.mpx[(boss.mpIdx)];
            ay = boss.mpy[(boss.mpIdx)];
            d = RrAngles.getDeg(ax - boss.x, ay - boss.y);
            od = d - boss.d;
            if (od > 512)
                od = od - (1024);
            if (od < -512)
                od = od + (1024);
            aod = RrRandom.absN(od);
            if (!(((boss.onRoute) != 0)))
            {
                if (aod < 256)
                {
                    boss.onRoute = 1;
                }
            }
            else
            {
                if (aod > 256)
                {
                    boss.onRoute = 0;
                    boss.mpIdx++;
                    if (boss.mpIdx >= boss.mpNum)
                        boss.mpIdx = 0;
                }
            }

            emd = boss.md;
            if (aod < emd)
            {
                boss.d = d;
            }
            else if (od > 0)
            {
                boss.d = boss.d + (emd);
            }
            else
            {
                boss.d = boss.d - (emd);
            }

            boss.d = boss.d & (1023);
            boss.x = boss.x + (GameMath.signedShift((RrAngles.sctbl[(boss.d)] * boss.speed), 8));
            boss.y = boss.y - (GameMath.signedShift((RrAngles.sctbl[(boss.d + 256)] * boss.speed), 8));
        }

        if (boss.y < GameMath.integer(-RrConstants.FIELD_HEIGHT_8 / 2))
        {
            boss.y = GameMath.integer(-RrConstants.FIELD_HEIGHT_8 / 2);
        }

        lmtOn = 1;
        if (((boss.topBattery.foe) != null))
        {
            boss.topBattery.foe.pos.x = boss.x;
            boss.topBattery.foe.pos.y = boss.y;
        }

        if (boss.topAttack[(boss.patternIdx)].barrageType != RrConstants.NOT_EXIST)
        {
            lmtOn = lmtOn & (handleLimiter((boss.topLimiter), allLmtOn));
        }

        {
            i = 0;
            while (i < boss.batteryGroupNum)
            {
                BatteryGroup bg = (boss.batteryGroup[(i)]);
                if (bg.attack[(boss.patternIdx)].barrageType != RrConstants.NOT_EXIST)
                {
                    lmtOn = lmtOn & (handleLimiter((bg.limiter), allLmtOn));
                }

                {
                    j = 0;
                    while (j < bg.batteryNum)
                    {
                        Battery bt = (bg.battery[(j)]);
                        if (((bt.foe) != null))
                        {
                            bt.foe.pos.x = boss.x + bt.x;
                            bt.foe.pos.y = boss.y + bt.y;
                        }
                        j++;
                    }
                }
                i++;
            }
        }

        if (((lmtOn) != 0))
        {
            allLmtOn = 1;
        }
        else
        {
            allLmtOn = 0;
        }

        boss.r = bossShape.r;
        boss.g = bossShape.g;
        boss.b = bossShape.b;
        if (((boss.damaged) != 0))
        {
            if ((boss.damageCnt & 1) == 0)
            {
                boss.r = GameMath.integer(bossShape.r / 2);
                boss.g = 255;
                boss.b = GameMath.integer(bossShape.b / 2);
                if ((boss.damageCnt & 31) == 0)
                {
                    RrSound.playChunk(2);
                }
            }

            boss.damageCnt++;
            switch (RrAttract.mode)
            {
                case RrConstants.NORMAL_MODE:
                    if ((boss.cnt & 7) == 0)
                    {
                        RrAttract.addScore(GameMath.integer(RrShip.bonusScore / 10) * 10);
                    }

                    break;
                case RrConstants.PSY_MODE or RrConstants.IKA_MODE or RrConstants.GW_MODE:
                    if ((boss.cnt & 15) == 0)
                    {
                        RrAttract.addScore(GameMath.integer(RrShip.bonusScore / 10) * 10);
                    }

                    break;
            }
        }
        else
        {
            if (boss.damageCnt > 0)
            {
                boss.damageCnt = 0;
                RrSound.haltChunk(2);
            }

            RrShip.bonusScore = RrShip.bonusScore - (10);
            if (RrShip.bonusScore < 10)
                RrShip.bonusScore = 10;
        }

        boss.damaged = 0;
        boss.cnt++;
        boss.stateCnt--;
        switch (boss.state)
        {
            case RrConstants.CREATING:
                if (boss.stateCnt <= 0)
                {
                    boss.state = RrConstants.ATTACKING;
                }

                break;
            case RrConstants.CHANGE:
                if (boss.stateCnt <= 0)
                {
                    boss.state = RrConstants.LAST_ATTACK;
                }

                break;
            case RrConstants.DESTROIED:
                if (RrRandom.randN(7) == 0)
                    addBossTreeFragPart();
                if (RrRandom.randN(15) == 0)
                    RrSound.playChunk(6);
            {
                i = 0;
                while (i < boss.batteryGroupNum)
                {
                    BossTree bt = (bossShape.tree[(i)]);
                    {
                        j = 0;
                        while (j < bt.posNum)
                        {
                            bt.wing[(j)].size = bt.wing[(j)].size * (0.99f);
                            j++;
                        }
                    }

                    {
                        j = 0;
                        while (j < boss.batteryGroup[(i)].batteryNum)
                        {
                            bt.eWing[(j)].size = bt.eWing[(j)].size * (0.985f);
                            j++;
                        }
                    }
                    i++;
                }
            }

                if (boss.stateCnt <= 0)
                {
                    int bs = 0;
                    {
                        i = 0;
                        while (i < boss.batteryGroupNum)
                        {
                            BossTree bt = (bossShape.tree[(i)]);
                            {
                                j = 0;
                                while (j < 16)
                                {
                                    addBossTreeFrag(bt);
                                    j++;
                                }
                            }
                            i++;
                        }
                    }

                    boss.stateCnt = 999999;
                    boss.state = RrConstants.DESTROIED_END;
                    RrSound.playChunk(4);
                    RrScreen.setScreenShake(1, RrConstants.BOSS_PATTERN_CHANGE_CNT);
                    switch (RrAttract.mode)
                    {
                        case RrConstants.NORMAL_MODE:
                            bs = 7000;
                            break;
                        case RrConstants.PSY_MODE or RrConstants.IKA_MODE or RrConstants.GW_MODE:
                            bs = 5000;
                            break;
                    }

                    bs = GameMath.integer((bossDstBaseTime * 3 - bossTimer) * 5000 / (bossDstBaseTime * 2));
                    if ((bs < 0) || (bossTimer >= RrConstants.BOSS_TIME_UP))
                        bs = 0;
                    bs = bs * (100);
                    RrAttract.initBossScoreAtr(bs);
                }

                break;
            case RrConstants.DESTROIED_END:
                RrAttract.moveBossScoreAtr();
                break;
        }

        if ((boss.state == RrConstants.ATTACKING) || (boss.state == RrConstants.LAST_ATTACK))
        {
            bossTimer = bossTimer + (RrConstants.BOSS_TIMER_COUNT_UP);
            if ((bossTimer >= RrConstants.BOSS_TIME_UP) && (RrCore.status == RrConstants.IN_GAME))
            {
                bossTimer = RrConstants.BOSS_TIME_UP;
                destroyBoss();
            }
        }
    }

    public static void damageBoss(int dmg)
    {
        int tn = 0;
        int pn = 0;
        int bn = 0;
        int i = 0;
        int j = 0;
        BossTree bt = null;
        tn = RrRandom.randN(RrConstants.TREE_MAX_LENGTH);
        if (tn < boss.batteryGroupNum)
        {
            bt = (bossShape.tree[(tn)]);
            pn = RrRandom.randN(bt.posNum);
            bt.wing[(pn)].size = bt.wing[(pn)].size * (0.996f);
            bn = RrRandom.randN(boss.batteryGroup[(tn)].batteryNum);
            bt.eWing[(bn)].size = bt.eWing[(bn)].size * (0.996f);
        }

        boss.shield = boss.shield - (dmg);
        boss.damaged = 1;
        switch (boss.state)
        {
            case RrConstants.ATTACKING:
                if (boss.shield <= boss.patternChangeShield)
                {
                    boss.shield = boss.patternChangeShield;
                    {
                        i = 0;
                        while (i < boss.batteryGroupNum)
                        {
                            BossTree brokenTree = (bossShape.tree[(i)]);
                            {
                                j = 0;
                                while (j < 4)
                                {
                                    addBossTreeFrag(brokenTree);
                                    j++;
                                }
                            }

                            {
                                j = 0;
                                while (j < brokenTree.posNum)
                                {
                                    brokenTree.wing[(j)].size = 0;
                                    j++;
                                }
                            }

                            {
                                j = 0;
                                while (j < boss.batteryGroup[(i)].batteryNum)
                                {
                                    brokenTree.eWing[(j)].size = 0;
                                    j++;
                                }
                            }
                            i++;
                        }
                    }

                    boss.state = RrConstants.CHANGE;
                    boss.patternCnt = RrConstants.BOSS_PATTERN_CHANGE_CNT + 1;
                    boss.stateCnt = RrConstants.BOSS_PATTERN_CHANGE_CNT;
                    boss.patternIdx = 0;
                    RrFoe.clearFoes();
                    RrSound.playChunk(5);
                }

                break;
            case RrConstants.LAST_ATTACK:
                if (boss.shield <= 0)
                {
                    {
                        i = 0;
                        while (i < boss.batteryGroupNum)
                        {
                            BossTree brokenTree = (bossShape.tree[(i)]);
                            {
                                j = 0;
                                while (j < 2)
                                {
                                    addBossTreeFrag(brokenTree);
                                    j++;
                                }
                            }
                            i++;
                        }
                    }

                    destroyBoss();
                }

                break;
        }
    }

    public static void damageBossLaser(int cnt)
    {
        if ((RrAttract.mode == RrConstants.NORMAL_MODE) || (RrAttract.mode == RrConstants.PSY_MODE))
        {
            damageBoss(40 - cnt);
        }
        else
        {
            damageBoss(GameMath.integer((40 - cnt) * 2 / 3));
        }

        RrShip.bonusScore = RrShip.bonusScore + (GameMath.integer((40 - cnt) / 8));
        if (RrShip.bonusScore > 1000)
            RrShip.bonusScore = 1000;
        RrShip.ship.grzCnt++;
    }

    public static int checkHitDownside(int x)
    {
        int i = 0;
        int x1 = 0;
        int x2 = 0;
        int y1 = 0;
        int y2 = 0;
        if ((boss.state != RrConstants.ATTACKING) && (boss.state != RrConstants.LAST_ATTACK))
            return -999999;
        {
            i = 0;
            while (i < 4)
            {
                x1 = boss.collisionX[(i)] + boss.x;
                x2 = boss.collisionX[(i + 1)] + boss.x;
                if ((x1 <= x) && (x < x2))
                {
                    y1 = boss.collisionY[(i)] + boss.y;
                    y2 = boss.collisionY[(i + 1)] + boss.y;
                    return GameMath.integer((y2 - y1) * (x - x1) / (x2 - x1)) + y1;
                }
                i++;
            }
        }

        return -999999;
    }

    public static int checkHitUpside()
    {
        return boss.y + boss.collisionYUp;
    }

    public static void drawBossWing(List<float> model, Blend? blend, string key, float x1, float y1, float z1, float x2, float y2, float z2, BossWing wg)
    {
        int i = 0;
        float sz = wg.size;
        {
            i = 0;
            while (i < wg.wingNum)
            {
                RrScreen.drawSquare(model, blend, $"{key}-147-{i}", x2, y2, z2, x1, y1, z1, x1 + wg.x[(i)][(0)] * sz, y1 + wg.y[(i)][(0)] * sz, z1 + wg.z[(i)][(0)] * sz, x2 + wg.x[(i)][(1)] * sz, y2 + wg.y[(i)][(1)] * sz, z2 + wg.z[(i)][(1)] * sz, boss.r, boss.g, boss.b);
                i++;
            }
        }
    }

    public static void drawBoss(List<float> model, Blend? blend, string key)
    {
        float x = 0;
        float y = 0;
        float x1 = 0;
        float y1 = 0;
        float z1 = 0;
        float x2 = 0;
        float y2 = 0;
        float z2 = 0;
        int i = 0;
        int j = 0;
        int df = 0;
        int crBpn = 0;
        int crBpl = 0;
        int bpn = 0;
        {
            crBpl = 0;
            crBpn = crBpl;
        }

        x = (float)boss.x / RrConstants.FIELD_SCREEN_RATIO;
        y = -(float)boss.y / RrConstants.FIELD_SCREEN_RATIO;
        if ((bossShape.diffuse > 0) && (boss.state < RrConstants.DESTROIED))
        {
            df = bossShape.diffuse;
            RrScreen.drawStar(model, blend, $"{key}-483-{i}-{j}", 1, x, y, 0, df, df, df, (float)(df + 256) / 500.0f);
            RrScreen.drawStar(model, blend, $"{key}-557-{i}-{j}", 1, x, y, 0, df, df, df, (float)(df + RrRandom.randN(256)) / 500.0f);
        }

        {
            i = 0;
            while (i < boss.batteryGroupNum)
            {
                BossTree bt = (bossShape.tree[(i)]);
                bpn = bt.posNum - 1;
                x1 = x;
                y1 = y;
                z1 = 0;
                switch (boss.state)
                {
                    case RrConstants.CREATING or RrConstants.CHANGE:
                        crBpn = GameMath.integer((bpn + 1) * (RrConstants.BOSS_PATTERN_CHANGE_CNT - boss.stateCnt - 1) / RrConstants.BOSS_PATTERN_CHANGE_CNT);
                        crBpl = 255 - GameMath.integer((boss.stateCnt % (GameMath.integer(RrConstants.BOSS_PATTERN_CHANGE_CNT / (bpn + 1))) * 256) / (GameMath.integer(RrConstants.BOSS_PATTERN_CHANGE_CNT / (bpn + 1))));
                        break;
                }

                {
                    j = 0;
                    while (j < bpn)
                    {
                        x2 = x + bt.x[(j + 1)];
                        y2 = y - bt.y[(j + 1)];
                        z2 = bt.z[(j + 1)];
                        switch (boss.state)
                        {
                            case RrConstants.ATTACKING or RrConstants.LAST_ATTACK or RrConstants.DESTROIED:
                                RrScreen.drawLine(model, blend, $"{key}-2018-{i}-{j}", x1, y1, z1, x2, y2, z2, bossShape.r, bossShape.g, bossShape.b, 240);
                                drawBossWing(model, blend, $"{key}-1988-{i}-{j}", x1, y1, z1, x2, y2, z2, (bt.wing[(j)]));
                                break;
                            case RrConstants.CREATING:
                                if (j == crBpn)
                                {
                                    RrScreen.drawLinePart(model, blend, $"{key}-2313-{i}-{j}", x1, y1, z1, x2, y2, z2, bossShape.r, bossShape.g, bossShape.b, 240, crBpl);
                                }
                                else if (j < crBpn)
                                {
                                    RrScreen.drawLine(model, blend, $"{key}-2769-{i}-{j}", x1, y1, z1, x2, y2, z2, bossShape.r, bossShape.g, bossShape.b, 240);
                                }

                                if (crBpn == bpn)
                                {
                                    bt.wing[(j)].size = (float)crBpl / 255;
                                    drawBossWing(model, blend, $"{key}-2796-{i}-{j}", x1, y1, z1, x2, y2, z2, (bt.wing[(j)]));
                                }

                                break;
                            case RrConstants.CHANGE:
                                RrScreen.drawLine(model, blend, $"{key}-3350-{i}-{j}", x1, y1, z1, x2, y2, z2, bossShape.r, bossShape.g, bossShape.b, 240);
                                if (crBpn == bpn)
                                {
                                    bt.wing[(j)].size = (float)crBpl / 128;
                                    drawBossWing(model, blend, $"{key}-3271-{i}-{j}", x1, y1, z1, x2, y2, z2, (bt.wing[(j)]));
                                }

                                break;
                        }

                        if (((bt.diffuse > 0) && (boss.state != RrConstants.CHANGE)) && (boss.state < RrConstants.DESTROIED))
                        {
                            df = bt.diffuse;
                            RrScreen.drawStar(model, blend, $"{key}-3911-{i}-{j}", 0, x2, y2, z2, df, df, df, (float)(df + 256) / 900.0f);
                            RrScreen.drawStar(model, blend, $"{key}-4004-{i}-{j}", 0, x2, y2, z2, df, df, df, (float)(df + RrRandom.randN(256)) / 900.0f);
                        }

                        x1 = x2;
                        y1 = y2;
                        z1 = z2;
                        j++;
                    }
                }

                x1 = x + bt.x[(bpn)];
                y1 = y - bt.y[(bpn)];
                z1 = bt.z[(bpn)];
                {
                    j = 0;
                    while (j < bt.epNum)
                    {
                        x2 = x + bt.ex[(j)];
                        y2 = y - bt.ey[(j)];
                        z2 = bt.ez[(j)];
                        switch (boss.state)
                        {
                            case RrConstants.ATTACKING or RrConstants.LAST_ATTACK or RrConstants.DESTROIED:
                                RrScreen.drawLine(model, blend, $"{key}-5115-{i}-{j}", x1, y1, z1, x2, y2, z2, bossShape.r, bossShape.g, bossShape.b, 220);
                                drawBossWing(model, blend, $"{key}-4659-{i}-{j}", x1, y1, z1, x2, y2, z2, (bt.eWing[(j)]));
                                break;
                            case RrConstants.CREATING:
                                if (crBpn == bpn)
                                {
                                    RrScreen.drawLinePart(model, blend, $"{key}-5200-{i}-{j}", x1, y1, z1, x2, y2, z2, bossShape.r, bossShape.g, bossShape.b, 220, crBpl);
                                    bt.eWing[(j)].size = (float)crBpl / 255;
                                    drawBossWing(model, blend, $"{key}-5118-{i}-{j}", x1, y1, z1, x2, y2, z2, (bt.eWing[(j)]));
                                }

                                break;
                            case RrConstants.CHANGE:
                                RrScreen.drawLine(model, blend, $"{key}-6099-{i}-{j}", x1, y1, z1, x2, y2, z2, bossShape.r, bossShape.g, bossShape.b, 220);
                                if (crBpn == bpn)
                                {
                                    bt.eWing[(j)].size = (float)crBpl / 128;
                                    drawBossWing(model, blend, $"{key}-5595-{i}-{j}", x1, y1, z1, x2, y2, z2, (bt.eWing[(j)]));
                                }

                                break;
                        }

                        if (((bt.diffuse > 0) && (boss.state != RrConstants.CHANGE)) && (boss.state < RrConstants.DESTROIED))
                        {
                            df = bt.diffuse;
                            RrScreen.drawStar(model, blend, $"{key}-6520-{i}-{j}", 1, x2, y2, z2, df, df, df, (float)(df + 256) / 640.0f);
                            RrScreen.drawStar(model, blend, $"{key}-6613-{i}-{j}", 1, x2, y2, z2, df, df, df, (float)(df + RrRandom.randN(256)) / 640.0f);
                        }
                        j++;
                    }
                }
                i++;
            }
        }

        RrScreen.drawCore(model, blend, $"{key}-6784-{i}-{j}", x, y, boss.cnt, boss.r, boss.g, boss.b);
    }

    public static void drawBossState(List<float> model, Blend? blend, string key)
    {
        int wd = 0;
        int cwd = 0;
        if (boss.state >= RrConstants.ATTACKING)
        {
            if ((boss.state < RrConstants.DESTROIED) || ((boss.cnt & 31) < 16))
            {
                _ = RrScreen.drawTimeCenter(model, blend, $"{key}-175", bossTimer, 470, 44, 10, 210, 240, 210);
            }

            if (boss.state == RrConstants.DESTROIED_END)
            {
                RrAttract.drawBossScoreAtr(model, blend, $"{key}-320");
            }
        }

        if (boss.state >= RrConstants.DESTROIED)
            return;
        if (boss.state == RrConstants.CREATING)
        {
            wd = GameMath.integer(GameMath.integer(boss.shield * 300 / RrConstants.BOSS_SHIELD_MAX) * (RrConstants.BOSS_PATTERN_CHANGE_CNT - boss.stateCnt) / RrConstants.BOSS_PATTERN_CHANGE_CNT);
        }
        else
        {
            wd = GameMath.integer(boss.shield * 300 / RrConstants.BOSS_SHIELD_MAX);
        }

        RrScreen.drawBox(model, blend, $"{key}-808", 180 + GameMath.integer(wd / 2), 24, GameMath.integer(wd / 2), 6, 240, 240, 210);
        _ = RrScreen.drawNumCenter(model, blend, $"{key}-905", boss.shield, 176 + wd, 10, 6, 210, 210, 240);
        cwd = GameMath.integer(boss.patternChangeShield * 300 / RrConstants.BOSS_SHIELD_MAX);
        if (wd > cwd)
        {
            _ = RrScreen.drawNumCenter(model, blend, $"{key}-1091", boss.patternChangeShield, 176 + cwd, 10, 6, 240, 210, 210);
        }
    }
}
