// Copyright 2002-2003 Kenta Cho. All rights reserved.
using Lub;

static class RrAttract
{
    public static int score = 0;
    public static int nextExtend = 0;
    public static int neAdd = 0;
    public static int left = 0;
    public static int stage = 0;
    public static int scene = 0;
    public static float rank = 0;
    public static int seed = 0;
    public static int bombUsed = 0;
    public static int shipUsed = 0;
    public static int mode = 0;
    public static HiScore hiScore = new HiScore { };
    public static void initHiScore()
    {
        int i = 0;
        int j = 0;
        {
            j = 0;
            while (j < RrConstants.MODE_NUM)
            {
                {
                    i = 0;
                    while (i < RrConstants.STAGE_NUM)
                    {
                        hiScore.score[(j)][(i)] = RrConstants.DEFAULT_HISCORE;
                        hiScore.cleard[(j)][(i)] = 0;
                        i++;
                    }
                }
                j++;
            }
        }

        {
            hiScore.mode = 0;
            hiScore.stage = hiScore.mode;
        }
    }

    public static List<List<float>> bgColor = [
        [
            0.0f,
            0.0f,
            0.0f
        ],
        [
            0.1f,
            0.1f,
            0.3f
        ],
        [
            0.3f,
            0.1f,
            0.3f
        ],
        [
            0.1f,
            0.3f,
            0.1f
        ],
    ];
    public static void setMode(int m)
    {
        mode = m;
        RrScreen.clearColor = new Color(bgColor[m][0], bgColor[m][1], bgColor[m][2]);
    }

    public static void gotoNextScene()
    {
        scene++;
        seed = seed * 8513 + 179;
        RrBoss.createBoss(seed, rank, scene);
        {
            shipUsed = 0;
            bombUsed = shipUsed;
        }
    }

    public static void initStageState(int stg)
    {
        float rb = 0;
        int rn = 0;
        int sn = 0;
        int i = 0;
        scene = -1;
        rn = GameMath.integer(stg / RrConstants.SAME_RANK_STAGE_NUM);
        sn = stg % RrConstants.SAME_RANK_STAGE_NUM;
        if (sn == RrConstants.SAME_RANK_STAGE_NUM - 1)
        {
            seed = RrRandom.rand();
        }
        else
        {
            seed = stg * 10357 + 5449 + mode * 947;
        }

        rank = 0.1f;
        rb = 0;
        {
            i = 0;
            while (i < rn)
            {
                rb = rb + (RrConstants.RANK_UP_BASE);
                rank = rank + (rb);
                i++;
            }
        }

        if ((stg >= RrConstants.STAGE_NUM) || (stg < 0))
            rank = 0;
        gotoNextScene();
    }

    public static string stageStr = "1A";
    public static void makeStageStr(int stg)
    {
        stageStr = $"{AsciiText.At("1234567890", GameMath.integer(GameMath.integer(stg / 4)))}{AsciiText.At("ABCR", stg % 4)}";
    }

    public static void initGameStateFirst()
    {
        score = 0;
        nextExtend = 200000;
        neAdd = 300000;
        left = 2;
        stage = 0;
    }

    public static void initGameState(int stg)
    {
        initGameStateFirst();
        {
            stage = stg;
            hiScore.stage = stage;
        }

        hiScore.mode = mode;
        makeStageStr(stg);
        initStageState(stg);
    }

    public static void addScore(int s)
    {
        score = score + (s);
        if (score >= nextExtend)
        {
            nextExtend = nextExtend + (neAdd);
            neAdd = 500000;
            if (((extendShip()) != 0))
            {
                RrSound.playChunk(8);
            }
        }
    }

    public static int extendShip()
    {
        if (left > 8)
            return 0;
        left++;
        return 1;
    }

    public static int decrementShip()
    {
        left--;
        if (left < 0)
            return 1;
        return 0;
    }

    public static void addLeftBonus()
    {
        nextExtend = 999999999;
        addScore(left * 100000);
    }

    public static void setHiScore(int cleard)
    {
        if (score > hiScore.score[(mode)][(stage)])
        {
            hiScore.score[(mode)][(stage)] = score;
        }

        if (((cleard) != 0))
        {
            hiScore.cleard[(mode)][(stage)] = 1;
        }

        RrPreference.savePreference();
    }

    public static void drawScore(List<float> model, Blend? blend, string key)
    {
        _ = RrScreen.drawNum(model, blend, $"{key}-9", score, 118, 24, 28, 200, 200, 222);
        _ = RrScreen.drawNum(model, blend, $"{key}-61", GameMath.integer(RrShip.bonusScore / 10) * 10, 24, 14, 16, 200, 200, 222);
    }

    public static string lStr = "LEFT";
    public static string bStr = "BOMB";
    public static string okStr = "OK";
    public static void drawRPanel(List<float> model, Blend? blend, string key)
    {
        int y = 0;
        int ml = 0;
        if (left >= 0)
        {
            RrLetter.drawString(model, blend, $"{key}-85", lStr, 40 + 480, 280, 18, 1, 200, 200, 222);
            RrLetter.drawLetter(model, blend, $"{key}-179", left, 40 + 480, 420, 18, 1, 230, 180, 150);
            switch (mode)
            {
                case RrConstants.NORMAL_MODE:
                    RrLetter.drawString(model, blend, $"{key}-301", bStr, 90 + 480, 280, 18, 1, 200, 200, 222);
                    RrLetter.drawLetter(model, blend, $"{key}-431", RrShip.bomb, 90 + 480, 420, 18, 1, 230, 180, 150);
                    break;
                case RrConstants.PSY_MODE:
                    ml = GameMath.integer(RrShip.ship.grzCnt / 40);
                    RrScreen.drawBox(model, blend, $"{key}-681", 550, 460, 50, 8, 120, 120, 120);
                    RrScreen.drawBox(model, blend, $"{key}-742", 500 + ml, 460, ml, 8, 210, 210, 240);
                    break;
                case RrConstants.GW_MODE:
                    ml = GameMath.integer((RrShip.ship.rfMtr - RrShip.ship.rfMtrDec) / 40);
                    RrScreen.drawBox(model, blend, $"{key}-943", 550, 460, 50, 8, 120, 120, 120);
                    RrScreen.drawBox(model, blend, $"{key}-1004", 500 + ml, 460, ml, 8, 210, 240, 210);
                    if (ml >= 50)
                    {
                        RrLetter.drawString(model, blend, $"{key}-1019", okStr, 540, 460, 10, 0, 230, 240, 230);
                    }

                    break;
            }
        }

        y = 24;
        RrLetter.drawString(model, blend, $"{key}-1169", stageStr, 124 + 480, y, 24, 1, 200, 200, 222);
        y = GameMath.integer(y + (24 * 1.7f * 2));
        RrLetter.drawLetter(model, blend, $"{key}-1399", 38, 124 + 480, y, 24, 1, 200, 200, 222);
        y = GameMath.integer(y + (24 * 1.7f));
        _ = RrScreen.drawNumRight(model, blend, $"{key}-1393", scene + 1, 124 + 480, y, 24, 200, 200, 222);
    }

    public static List<int> stageX = Make(RrConstants.STG_BOX_NUM, () => 0);
    public static List<int> stageY = Make(RrConstants.STG_BOX_NUM, () => 0);
    public static void initAttractManager()
    {
        int i = 0;
        int j = 0;
        int x = 0;
        int y = 0;
        int s = 0;
        y = 172;
        s = 0;
        {
            i = 0;
            while (i < 12)
            {
                x = 180;
                if (i < 11)
                {
                    {
                        j = 0;
                        while (j < RrConstants.SAME_RANK_STAGE_NUM)
                        {
                            stageX[(s)] = x;
                            stageY[(s)] = y;
                            j++;
                            s++;
                            x = GameMath.integer(x + (RrConstants.STG_BOX_SIZE * 1.2f));
                        }
                    }
                }
                else
                {
                    stageX[(s)] = x;
                    stageY[(s)] = y;
                }
                i++;
                y = GameMath.integer(y + (RrConstants.STG_BOX_SIZE * 1.2f));
            }
        }
    }

    public static int titleCnt = 0;
    public static int slcStg = 0;
    public static int mnp = 0;
    public static int initTitleAtr()
    {
        RrSound.stopMusic();
        titleCnt = 0;
        slcStg = hiScore.stage;
        setMode(hiScore.mode);
        mnp = 0;
        return slcStg;
    }

    public static void moveTitleMenu()
    {
        int pad = RrInput.getPadState();
        int btn = RrInput.getButtonState();
        int bs = slcStg;
        if (((pad & RrConstants.PAD_DOWN) != 0))
        {
            if (((mnp) != 0))
            {
                if (slcStg < RrConstants.STAGE_NUM - RrConstants.SAME_RANK_STAGE_NUM)
                    slcStg = slcStg + (RrConstants.SAME_RANK_STAGE_NUM);
                else if (slcStg == RrConstants.QUIT_STAGE_NUM)
                    slcStg = -RrConstants.MODE_NUM;
                else
                    slcStg = RrConstants.QUIT_STAGE_NUM;
            }
        }
        else if (((pad & RrConstants.PAD_UP) != 0))
        {
            if (((mnp) != 0))
            {
                if (slcStg >= 0)
                    slcStg = slcStg - (RrConstants.SAME_RANK_STAGE_NUM);
                else
                    slcStg = RrConstants.QUIT_STAGE_NUM;
            }
        }
        else if (((pad & RrConstants.PAD_RIGHT) != 0))
        {
            if (((mnp) != 0))
            {
                if (slcStg >= 0)
                {
                    if (((slcStg % RrConstants.SAME_RANK_STAGE_NUM) < RrConstants.SAME_RANK_STAGE_NUM - 1) && (slcStg != RrConstants.QUIT_STAGE_NUM))
                    {
                        slcStg++;
                    }
                }
                else if (slcStg < -1)
                {
                    slcStg++;
                }
            }
        }
        else if (((pad & RrConstants.PAD_LEFT) != 0))
        {
            if (((mnp) != 0))
            {
                if (slcStg >= 0)
                {
                    if (((slcStg % RrConstants.SAME_RANK_STAGE_NUM) > 0) && (slcStg != RrConstants.QUIT_STAGE_NUM))
                    {
                        slcStg--;
                    }
                }
                else if (slcStg > -4)
                {
                    slcStg--;
                }
            }
        }
        else if (btn == 0)
        {
            mnp = 1;
        }

        if (slcStg != bs)
        {
            mnp = 0;
            RrCore.initTitleStage(slcStg);
            titleCnt = 0;
        }

        if ((((mnp) != 0)) && ((((btn & RrConstants.PAD_BUTTON1)) != 0)))
        {
            if (slcStg == RrConstants.QUIT_STAGE_NUM)
            {
                RrInput.quitLast();
            }
            else if (slcStg < 0)
            {
                mnp = 0;
                setMode(RrConstants.MODE_NUM + slcStg);
            }
            else
            {
                hiScore.stage = slcStg;
                RrCore.initGame(slcStg);
            }
        }

        if ((((mnp) != 0)) && ((((btn & RrConstants.PAD_BUTTON2)) != 0)))
        {
            mnp = 0;
            setMode((mode + 1) % RrConstants.MODE_NUM);
            RrCore.initTitleStage(slcStg);
            titleCnt = 0;
        }

        titleCnt++;
    }

    public static void drawTitle(List<float> model, Blend? blend, string key)
    {
        int i = 0;
        int r = 0;
        int g = 0;
        int b = 0;
        int sx = 0;
        int sy = 0;
        string stgChr = "STAGE";
        string quitChr = "QUIT";
        List<string> mdChr = [
            "NORMAL MODE",
            "PSY MODE",
            "IKA MODE",
            "GW MODE"
        ];
        List<int> mdChrX = [
            270,
            330,
            330,
            350
        ];
        // TODO(tcs): there is no char: a character is a string (s.Chars()), its number an int (s.CodeAt(at))
        // TODO(tcs): 'x' is a number now: compare it with s.ByteAt(at) or s.CodeAt(at), or write "x"
        List<char> mdIni = [
            'N',
            'P',
            'I',
            'G'
        ];
        RrScreen.drawTitleBoard(model, blend, $"{key}-554-{i}");
        {
            i = -RrConstants.MODE_NUM;
            while (i < RrConstants.STAGE_NUM + 1)
            {
                if (i < 0)
                {
                    if (4 + i == mode)
                    {
                        r = 100;
                        g = 100;
                        b = 240;
                    }
                    else
                    {
                        r = 150;
                        g = 150;
                        b = 200;
                    }
                }
                else if ((i < RrConstants.QUIT_STAGE_NUM) && (((hiScore.cleard[(mode)][(i)]) != 0)))
                {
                    r = 240;
                    g = 180;
                    b = 180;
                }
                else
                {
                    r = 210;
                    g = 210;
                    b = 240;
                }

                sx = stageX[(i + RrConstants.MODE_NUM)];
                sy = stageY[(i + RrConstants.MODE_NUM)];
                if (i == slcStg)
                {
                    int sz = GameMath.integer(RrConstants.STG_BOX_SIZE * 3 / 2);
                    if (titleCnt < 16)
                        sz = GameMath.integer(sz * titleCnt / 16);
                    RrScreen.drawBox(model, blend, $"{key}-1821-{i}", sx, sy, sz, sz, r, g, b);
                    sz = GameMath.integer(sz * 3 / 5);
                    if (i < 0)
                    {
                        int md = RrConstants.MODE_NUM + i;
                        RrLetter.drawString(model, blend, $"{key}-2034-{i}", mdChr[(md)], mdChrX[(md)], 133, 12, 0, 150, 150, 200);
                        RrLetter.drawLetter(model, blend, $"{key}-2174-{i}", mdIni[(md)] - 'A' + 10, sx, sy, sz, 0, 150, 150, 240);
                    }
                    else if (i < RrConstants.QUIT_STAGE_NUM)
                    {
                        makeStageStr(i);
                        RrLetter.drawString(model, blend, $"{key}-2348-{i}", stageStr, sx - sz, sy, sz, 0, 210, 210, 240);
                        RrLetter.drawString(model, blend, $"{key}-2429-{i}", stgChr, 330, 133, 12, 0, 210, 210, 240);
                        RrLetter.drawString(model, blend, $"{key}-2505-{i}", stageStr, 445, 133, 12, 0, 210, 210, 240);
                        _ = RrScreen.drawNumCenter(model, blend, $"{key}-2583-{i}", hiScore.score[(mode)][(i)], 466, 168, 12, 210, 210, 240);
                    }
                    else
                    {
                        RrLetter.drawLetter(model, blend, $"{key}-2998-{i}", 'Q' - 'A' + 10, sx, sy, sz, 0, 210, 210, 240);
                        RrLetter.drawString(model, blend, $"{key}-2880-{i}", quitChr, 410, 133, 12, 0, 210, 210, 240);
                    }
                }
                else
                {
                    RrScreen.drawBox(model, blend, $"{key}-3382-{i}", sx, sy, GameMath.integer(RrConstants.STG_BOX_SIZE / 2), GameMath.integer(RrConstants.STG_BOX_SIZE / 2), GameMath.integer(r * 2 / 3), GameMath.integer(g * 2 / 3), GameMath.integer(b * 2 / 3));
                }
                i++;
            }
        }

        RrLetter.drawString(model, blend, $"{key}-3259-{i}", mdChr[(mode)], mdChrX[(mode)], 455, 12, 0, 150, 150, 200);
    }

    public static int goCnt = 0;
    public static void initGameoverAtr()
    {
        goCnt = 0;
        mnp = 0;
        RrSound.fadeMusic();
    }

    public static void moveGameover()
    {
        int btn = RrInput.getButtonState();
        if ((goCnt > 900) || ((((goCnt > 128) && (((mnp) != 0))) && ((((btn & RrConstants.PAD_BUTTON1)) != 0)))))
        {
            setHiScore(0);
            RrCore.initTitle();
            return;
        }

        if (btn == 0)
        {
            mnp = 1;
        }

        goCnt++;
    }

    public static void drawGameover(List<float> model, Blend? blend, string key)
    {
        string goChr = "GAME OVER";
        int y = 0;
        if (goCnt < 128)
        {
            y = GameMath.integer(GameMath.integer(RrConstants.LAYER_HEIGHT / 3) * goCnt / 128);
        }
        else
        {
            y = GameMath.integer(RrConstants.LAYER_HEIGHT / 3);
        }

        RrLetter.drawString(model, blend, $"{key}-279", goChr, 184, y, 20, 0, 180, 180, 220);
    }

    public static int psCnt = 0;
    public static void movePause()
    {
        psCnt++;
    }

    public static void drawPause(List<float> model, Blend? blend, string key)
    {
        string psChr = "PAUSE";
        if ((psCnt & 63) < 32)
        {
            RrLetter.drawString(model, blend, $"{key}-86", psChr, 252, GameMath.integer(RrConstants.LAYER_HEIGHT / 3), 20, 0, 200, 200, 180);
        }
    }

    public static int bsCnt = 0;
    public static int bossScore = 0;
    public static int bsAdd = 0;
    public static void initBossScoreAtr(int bs)
    {
        bsCnt = 0;
        mnp = 0;
        bossScore = bs;
        bsAdd = GameMath.integer(GameMath.integer(bs / (1 + shipUsed + bombUsed)) / 10) * 10;
        if (scene > 3)
        {
            RrCore.status = RrConstants.STAGE_CLEAR;
            RrSound.fadeMusic();
        }
    }

    public static void moveBossScoreAtr()
    {
        int btn = RrInput.getButtonState();
        if (bsCnt == 128)
            addScore(bsAdd);
        if ((bsCnt > 600) || ((((bsCnt > 160) && (((mnp) != 0))) && ((((btn & RrConstants.PAD_BUTTON1)) != 0)))))
        {
            if (RrCore.status != RrConstants.STAGE_CLEAR)
            {
                gotoNextScene();
            }
            else
            {
                setHiScore(1);
                RrCore.initTitle();
            }

            return;
        }

        if (btn == 0)
        {
            mnp = 1;
        }

        bsCnt++;
    }

    public static void drawBossScoreAtr(List<float> model, Blend? blend, string key)
    {
        if (bsCnt < 32)
            return;
        _ = RrScreen.drawNumCenter(model, blend, $"{key}-53", bossScore, 450, 240, 16, 200, 200, 220);
        if (bsCnt < 64)
            return;
        RrScreen.drawBox(model, blend, $"{key}-187", 320, 272, 150, 4, 200, 200, 220);
        if (bsCnt < 96)
            return;
        _ = RrScreen.drawNumCenter(model, blend, $"{key}-254", 1, 230, 306, 16, 200, 200, 220);
        RrLetter.drawLetter(model, blend, $"{key}-364", 39, 260, 306, 16, 0, 200, 200, 220);
        _ = RrScreen.drawNumCenter(model, blend, $"{key}-365", shipUsed, 340, 306, 16, 200, 200, 220);
        if (mode == RrConstants.NORMAL_MODE)
        {
            RrLetter.drawLetter(model, blend, $"{key}-557", 39, 380, 306, 16, 0, 200, 200, 220);
            _ = RrScreen.drawNumCenter(model, blend, $"{key}-534", bombUsed, 450, 306, 16, 200, 200, 220);
        }

        if (bsCnt < 128)
            return;
        _ = RrScreen.drawNumCenter(model, blend, $"{key}-652", bsAdd, 450, 380, 19, 200, 220, 200);
        if (RrCore.status == RrConstants.STAGE_CLEAR)
        {
            string scChr = "STAGE CLEAR";
            RrLetter.drawString(model, blend, $"{key}-941", scChr, 190, 440, 15, 0, 180, 220, 180);
        }
    }
}
