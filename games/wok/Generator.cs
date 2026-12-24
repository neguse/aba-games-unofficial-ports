// Copyright 2001 Kenta Cho. All rights reserved.

static class WkGenerator
{
    public static List<Generator> generator = Make(WkConstants.GENERATOR_MAX, () => new Generator { });
    public static void initGenerators()
    {
        int i = 0;
        {
            i = 0;
            while (i < WkConstants.GENERATOR_MAX)
            {
                generator[(i)].cnt = 0;
                i++;
            }
        }
    }

    public static int generatorIdx = WkConstants.GENERATOR_MAX;
    public static int getNextGeneratorIdx()
    {
        int i = 0;
        {
            i = 0;
            while (i < WkConstants.GENERATOR_MAX)
            {
                generatorIdx--;
                if (generatorIdx < 0)
                    generatorIdx = WkConstants.GENERATOR_MAX - 1;
                if (generator[(generatorIdx)].cnt == 0)
                    break;
                i++;
            }
        }

        if (i == WkConstants.GENERATOR_MAX)
            return 0;
        return 1;
    }

    public static void addGenerator(int spc)
    {
        int i = 0;
        if (getNextGeneratorIdx() == 0)
            return;
        generator[(generatorIdx)].spc = spc;
        switch (spc)
        {
            case WkConstants.FIRE:
                generator[(generatorIdx)].x = WkRandom.randN(WkConstants.SCREEN_WIDTH / 3) + WkConstants.SCREEN_WIDTH / 6;
                generator[(generatorIdx)].y = WkRandom.randN(WkConstants.SCREEN_HEIGHT / 2) + WkConstants.SCREEN_HEIGHT / 4;
                generator[(generatorIdx)].apCnt = 0;
                generator[(generatorIdx)].cnt = WkRandom.randN(120) + 120;
                break;
            case WkConstants.VOLCANO:
                generator[(generatorIdx)].x = WkRandom.randN(WkConstants.SCREEN_WIDTH / 4) + WkConstants.SCREEN_WIDTH / 5;
                generator[(generatorIdx)].y = WkRandom.randN(WkConstants.SCREEN_HEIGHT / 4) + WkConstants.SCREEN_HEIGHT / 2;
                generator[(generatorIdx)].apCnt = 0;
                generator[(generatorIdx)].cnt = WkRandom.randN(150) + 200;
                break;
            case WkConstants.TREE:
            {
                i = 0;
                while (i < 3)
                {
                    generator[(generatorIdx)].spc = spc;
                    generator[(generatorIdx)].x = WkRandom.randN(WkConstants.SCREEN_WIDTH / 2) + WkConstants.SCREEN_WIDTH / 5;
                    generator[(generatorIdx)].y = WkRandom.randN(WkConstants.SCREEN_HEIGHT / 5) + WkConstants.SCREEN_HEIGHT / 5;
                    generator[(generatorIdx)].apCnt = -WkRandom.randN(40) * i;
                    generator[(generatorIdx)].cnt = WkRandom.randN(100) + 100;
                    if (getNextGeneratorIdx() == 0)
                        return;
                    i++;
                }
            }

                break;
            case WkConstants.BUCKET:
                generator[(generatorIdx)].x = WkRandom.randN(WkConstants.SCREEN_WIDTH / 3) + WkConstants.SCREEN_WIDTH / 2;
                generator[(generatorIdx)].y = 0;
                generator[(generatorIdx)].apCnt = 0;
                generator[(generatorIdx)].cnt = WkRandom.randN(50) + 200;
                break;
            case WkConstants.CLOUD:
            {
                i = 0;
                while (i < 2)
                {
                    generator[(generatorIdx)].spc = spc;
                    generator[(generatorIdx)].x = WkRandom.randN(WkConstants.SCREEN_WIDTH / 2) + WkConstants.SCREEN_WIDTH / 5;
                    generator[(generatorIdx)].y = WkRandom.randN(WkConstants.SCREEN_HEIGHT / 4);
                    generator[(generatorIdx)].apCnt = 0;
                    generator[(generatorIdx)].cnt = WkRandom.randN(200) + 50;
                    if (getNextGeneratorIdx() == 0)
                        return;
                    i++;
                }
            }

                break;
            case WkConstants.WATER_TAP:
                generator[(generatorIdx)].x = 0;
                generator[(generatorIdx)].y = WkRandom.randN(WkConstants.SCREEN_HEIGHT / 4);
                generator[(generatorIdx)].apCnt = 0;
                generator[(generatorIdx)].cnt = WkRandom.randN(250) + 100;
                break;
        }
    }

    public static void moveGenerators()
    {
        int i = 0;
        Generator gn = null;
        {
            i = 0;
            // TODO(tcs): a for has one variable, one condition and one step
            for (; i < WkConstants.GENERATOR_MAX; i++)
            {
                if (generator[(i)].cnt <= 0)
                    continue;
                WkSound.playChunk(0);
                gn = (generator[(i)]);
                switch (gn.spc)
                {
                    case WkConstants.FIRE:
                        if (WkRandom.randN(20) == 0)
                        {
                            WkBall.addBall(0, WkRandom.randN(2), gn.x + 48, gn.y, WkRandom.randNS(10) * 0.2f, -WkRandom.randN(10) * 0.3f - 0.3f);
                        }

                        break;
                    case WkConstants.VOLCANO:
                        if (WkRandom.randN(18) == 0)
                        {
                            WkBall.addBall(0, WkRandom.randN(3), gn.x + 48 + WkRandom.randNS(92), gn.y - WkRandom.randNS(48), WkRandom.randNS(10) * 0.1f, -WkRandom.randN(10) * 0.5f - 2);
                        }

                        break;
                    case WkConstants.TREE:
                        if (WkRandom.randN(32) == 0)
                        {
                            WkBall.addBall(1, 2, gn.x + 48 + WkRandom.randNS(128), gn.y + 48, WkRandom.randNS(30) * 0.1f, 1);
                        }

                        break;
                    case WkConstants.BUCKET:
                        if (WkRandom.randN(16) == 0)
                        {
                            WkBall.addBall(1, WkRandom.randN(2), gn.x - WkRandom.randN(32), gn.y + 80, -WkRandom.randNS(30) * 0.1f - 4, 0);
                        }

                        break;
                    case WkConstants.CLOUD:
                        if (WkRandom.randN(18) == 0)
                        {
                            WkBall.addBall(2, WkRandom.randN(3), gn.x + 48 + WkRandom.randNS(160), gn.y + 48, WkRandom.randNS(20) * 0.1f, WkRandom.randN(10) * 0.3f + 1);
                        }

                        break;
                    case WkConstants.WATER_TAP:
                        if (WkRandom.randN(12) == 0)
                        {
                            WkBall.addBall(2, 0, gn.x + 96, gn.y + 90, WkRandom.randNS(30) * 0.1f, WkRandom.randN(10) * 0.2f + 3);
                        }

                        break;
                }

                if (gn.cnt == 1)
                {
                    gn.apCnt--;
                    if (gn.apCnt <= 0)
                        gn.cnt = 0;
                }
                else
                {
                    if (gn.apCnt >= 16)
                    {
                        gn.cnt--;
                    }
                    else
                    {
                        gn.apCnt++;
                    }
                }
            }
        }
    }

    public static void drawGenerators()
    {
        int i = 0;
        Generator gn = null;
        {
            i = 0;
            // TODO(tcs): a for has one variable, one condition and one step
            for (; i < WkConstants.GENERATOR_MAX; i++)
            {
                if (generator[(i)].cnt <= 0)
                    continue;
                gn = (generator[(i)]);
                if (gn.apCnt >= 16)
                {
                    WkScreen.drawSprite(WkConstants.GEN_SPRITE_IDX + gn.spc, gn.x + WkRandom.randN(5) - 2, gn.y + WkRandom.randN(5) - 2);
                }
                else
                {
                    if (gn.apCnt >= 0)
                    {
                        WkScreen.drawSprite(gn.apCnt / 4 + WkConstants.PPL_SPRITE_IDX, gn.x + WkRandom.randN(9) - 4, gn.y + WkRandom.randN(9) - 4);
                    }
                }
            }
        }
    }
}
