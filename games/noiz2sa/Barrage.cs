// Copyright 2002 Kenta Cho. All rights reserved.

static class NrBarrage
{
    public static List<List<Barrage>> barragePattern = [];
    public static List<List<Barrage>> barrageQueue = [];
    public static List<int> barragePatternNum = Lists.Repeat(0, NrConstants.BARRAGE_TYPE_NUM);
    // この場面で出す barrageNum 個。
    public static List<Barrage> barrage = [];
    public static int rnd = 0;
    public static int scene = 0;
    public static int endless = 0;
    public static int insane = 0;
    public static int sceneCnt = 0;
    public static float level = 0;
    public static float levelInc = 0;
    public static void initBarrages(int seed, float startLevel, float li)
    {
        int n1 = 0;
        int n2 = 0;
        int rn = 0;
        barrageQueue.Clear();
        foreach (var patterns in barragePattern)
            barrageQueue.Add([.. patterns]);

        NrFoe.processSpeedDownBulletsNum = NrConstants.DEFAULT_SPEED_DOWN_BULLETS_NUM;
        if (seed >= 0)
        {
            rnd = seed;
            endless = 0;
            insane = 0;
        }
        else
        {
            rnd = NrRandom.visualSeed;
            endless = 1;
            if (seed == -2)
                insane = 1;
            else
                insane = 0;
            if (seed == -3)
                NrFoe.processSpeedDownBulletsNum = NrConstants.EASY_SPEED_DOWN_BULLETS_NUM;
            else if (seed == -4)
                NrFoe.processSpeedDownBulletsNum = NrConstants.HARD_SPEED_DOWN_BULLETS_NUM;
        }

        for (int i = 0; i < NrConstants.BARRAGE_TYPE_NUM; i++)
        {
            int bn = barragePatternNum[(i)];
            rn = 60 + NrBarrage.nextMod(4);
            for (int j = 0; j < rn; j++)
            {
                n1 = NrBarrage.nextMod(bn);
                n2 = NrBarrage.nextMod(bn);
                Barrage tb = barrageQueue[(i)][(n1)];
                barrageQueue[(i)][(n1)] = barrageQueue[(i)][(n2)];
                barrageQueue[(i)][(n2)] = tb;
            }

            for (int j = 0; j < bn; j++)
            {
                barrageQueue[(i)][(j)].maxRank = new PatternNumber((float)(NrBarrage.nextMod(70)) / 100 + 0.3f, 0);
                barrageQueue[(i)][(j)].frq = 1;
            }
        }

        scene = -1;
        sceneCnt = 0;
        level = startLevel;
        levelInc = li;
    }

    public static void rollBarragePattern(List<Barrage> br, int brNum)
    {
        int n = GameMath.integer(((float)brNum / ((float)(NrBarrage.nextMod(32)) / 32 + 1) + 0.5f));
        if (n == 0)
            return;
        if (n > brNum)
            n = brNum;
        var tbr = br[(0)];
        for (int i = 0; i < n - 1; i++)
        {
            br[(i)] = br[(i + 1)];
        }

        br[(n - 1)] = tbr;
        br[(0)].maxRank = PatternNumber.Add(br[(0)].maxRank,br[(0)].maxRank);
        while (below(1,br[(0)].maxRank))
            br[(0)].maxRank = PatternNumber.Subtract(br[(0)].maxRank, new PatternNumber(0.7f, 0));
    }

    static bool below(float value,PatternNumber rank){
        var difference=PatternNumber.Subtract(new PatternNumber(value, 0), rank);
        return difference.High<0||(difference.High==0&&difference.Low<0);
    }

    public static int barrageNum = 0;
    public static int bossMode = 0;
    public static int pax = 0;
    public static int pay = 0;
    public static int quickAppType = 0;
    public static void setBarrages(float level, int bm, int midMode)
    {
        int bpn = 0;
        int bn = 0;
        int i = 0;
        int barrageMax = 0;
        int addFrqLoop = 0;
        barrageNum = 0;
        barrage.Clear();
        barrageMax = NrBarrage.nextMod(3) + 4;
        bossMode = bm;
        if (((!(((midMode) != 0)))))
        {
            bpn = 0;
        }
        else
        {
            bpn = 1;
        }

        quickAppType = bpn;
        bn = 0;
        while (true)
        {
            if ((bn == 0) && (level < 0))
                break;
            if (((bossMode) != 0))
            {
                if (bn == 0)
                    bpn = 0;
                else
                    bpn = 2;
                if (bn >= NrConstants.BARRAGE_MAX)
                    break;
            }
            else
            {
                if (bn >= barrageMax)
                {
                    bn = 0;
                    addFrqLoop = 1;
                }
            }

            if (((addFrqLoop) != 0))
            {
                barrage[(bn)].frq++;
                level = PatternNumber.Subtract(new PatternNumber(level, 0), PatternNumber.Add(new PatternNumber(1, 0), barrage[(bn)].exactRank)).High;
                if (level < 0)
                    break;
            }
            else
            {
                barrageNum++;
                rollBarragePattern(barrageQueue[(bpn)], barragePatternNum[(bpn)]);
                barrage.Add(barrageQueue[(bpn)][(0)]);
                barrage[(bn)].frq = 1;
                if (below(level, barrageQueue[(bpn)][(0)].maxRank))
                {
                    if (level < 0)
                        level = 0;
                    barrage[(bn)].rank = level;
                    barrage[(bn)].exactRank=new PatternNumber(level, 0);
                    if ((((((!(((bossMode) != 0))))) || (bn > 0))))
                        break;
                }

                barrage[(bn)].exactRank = barrageQueue[(bpn)][(0)].maxRank;
                barrage[(bn)].rank = barrage[(bn)].exactRank.High;
                if (((!(((bossMode) != 0)))))
                {
                    level = PatternNumber.Subtract(new PatternNumber(level, 0), PatternNumber.Add(new PatternNumber(1, 0), barrageQueue[(bpn)][(0)].maxRank)).High;
                }
                else
                {
                    if (bn > 0)
                        level = PatternNumber.Subtract(new PatternNumber(level, 0), PatternNumber.Add(new PatternNumber(4, 0), PatternNumber.Multiply(barrageQueue[(bpn)][(0)].maxRank, new PatternNumber(6, 0)))).High;
                }

                bpn++;
                if (bpn >= NrConstants.BARRAGE_TYPE_NUM)
                {
                    if (((!(((midMode) != 0)))))
                    {
                        bpn = 0;
                    }
                    else
                    {
                        bpn = 1;
                    }
                }
            }
            bn++;
        }

        pax = (NrBarrage.nextMod((NrConstants.SCAN_WIDTH_8 * 2 / 3)) + (NrConstants.SCAN_WIDTH_8 / 6));
        pay = (NrBarrage.nextMod((NrConstants.SCAN_HEIGHT_8 / 6)) + (NrConstants.SCAN_HEIGHT_8 / 10));
        scene++;
    }

    public static int zakoAppCnt = 0;
    public static List<int> appFreq = [
        90,
        360,
        800
    ];
    public static List<int> shield = [
        3,
        6,
        9
    ];
    public static Foe? bossBullet = null;
    public static void addBullets()
    {
        int x = 0;
        int y = 0;
        int type = 0;
        int frq = 0;
        sceneCnt--;
        if (sceneCnt < 0)
        {
            if (((!(((insane) != 0)))))
                NrFoe.clearFoes();
            if ((((scene >= 0) && (((!(((endless) != 0))))))))
                NrAttract.setClearScore();
            if (scene % 10 == 8)
            {
                sceneCnt = 999999;
                zakoAppCnt = NrConstants.ZAKO_APP_TERM;
                setBarrages(level, (true ? 1 : 0), (false ? 1 : 0));
                addBossBullet();
            }
            else
            {
                sceneCnt = NrConstants.SCENE_TERM;
                if (scene % 10 == 3)
                {
                    setBarrages(level, (false ? 1 : 0), (true ? 1 : 0));
                }
                else
                {
                    setBarrages(level, (false ? 1 : 0), (false ? 1 : 0));
                }
            }

            level = level + (levelInc);
            if (NrCore.status == NrConstants.IN_GAME)
            {
                NrAttract.drawRPanel();
            }
            else
            {
                sceneCnt = 999999;
            }
        }

        if (sceneCnt < NrConstants.SCENE_END_TERM)
            return;
        for (int i = 0; i < barrageNum; i++)
        {
            if (((bossMode) != 0))
            {
                if (i > 0)
                    break;
                if (zakoAppCnt <= 0)
                    break;
                zakoAppCnt--;
            }

            type = barrage[(i)].type;
            if ((type == quickAppType) && (NrFoe.enNum[(type)] == 0))
            {
                x = pax;
                y = pay;
                _ = NrFoe.addFoe(x, y, barrage[(i)].rank, 512, 0, type, shield[(type)], barrage[(i)].bulletml);
            }

            frq = appFreq[(type)] / barrage[(i)].frq;
            if (frq < 2)
                frq = 2;
            if ((NrBarrage.nextMod(frq)) == 0)
            {
                x = NrBarrage.nextMod((NrConstants.SCAN_WIDTH_8 * 2 / 3)) + (NrConstants.SCAN_WIDTH_8 / 6);
                y = NrBarrage.nextMod((NrConstants.SCAN_HEIGHT_8 / 6)) + (NrConstants.SCAN_HEIGHT_8 / 10);
                if (type == quickAppType)
                {
                    pax = x;
                    pay = y;
                }

                _ = NrFoe.addFoe(x, y, barrage[(i)].rank, 512, 0, type, shield[(type)], barrage[(i)].bulletml);
            }
        }
    }

    public static void bossDestroied()
    {
        if (((!(((endless) != 0)))))
        {
            NrAttract.setClearScore();
            NrAttract.addLeftBonus();
            NrCore.initStageClear();
        }

        NrFoe.clearFoes();
        sceneCnt = 180;
        zakoAppCnt = 0;
    }

    public static void addBossBullet()
    {
        bossBullet = null;
        for (int i = 0; i < barrageNum; i++)
        {
            if (barrage[(i)].type != 2)
                continue;
            if (bossBullet == null)
            {
                bossBullet = NrFoe.addFoe(NrConstants.SCAN_WIDTH_8 / 2, NrConstants.SCAN_HEIGHT_8 / 5, barrage[(i)].rank, 512, 0, NrConstants.BOSS_TYPE, NrConstants.BOSS_SHIELD, barrage[(i)].bulletml);
            }
            else
            {
                _ = NrFoe.addFoeBossActiveBullet(NrConstants.SCAN_WIDTH_8 / 2, NrConstants.SCAN_HEIGHT_8 / 5, barrage[(i)].rank, 512, 0, barrage[(i)].bulletml);
            }
        }
    }

    public static int nextRand()
    {
        rnd = rnd * 8513 + 179;
        return rnd;
    }

    public static int nextMod(int n)
    {
        int bits = nextRand();
        return ((((GameMath.signedShift(bits, 1)) & 2147483647) % n) * 2 + (bits & 1)) % n;
    }

    public static void initBarragemanager()
    {
        barragePattern.Clear();
        for (int i = 0; i < NrConstants.BARRAGE_TYPE_NUM; i++)
        {
            int type = i;
            barragePatternNum[(i)] = NrData.barrages[(i)].Count;
            barragePattern.Add(NrData.barrages[(i)].Select(bulletml => new Barrage { bulletml = bulletml, type = type }));
        }
    }
}
