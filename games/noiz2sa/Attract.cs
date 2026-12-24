// Copyright 2002 Kenta Cho. All rights reserved.

static class NrAttract
{
    public static int score = 0;
    public static int nextExtend = 0;
    public static int neAdd = 0;
    public static int dsc = 0;
    public static int left = 0;
    public static int stage = 0;
    public static int ssSc = 0;
    public static int hsScene = 0;
    public static int hsScSc = 0;
    public static int hsOfs = 0;
    public static HiScore hiScore = new HiScore { };
    public static void initHiScore()
    {
        for (int i = 0; i < NrConstants.STAGE_NUM; i++)
        {
            hiScore.stageScore[(i)] = NrConstants.DEFAULT_HISCORE;
            for (int j = 0; j < NrConstants.SCENE_NUM; j++)
            {
                hiScore.sceneScore[(i)][(j)] = NrConstants.DEFAULT_SCENE_HISCORE;
            }
        }

        for (int i = 0; i < NrConstants.ENDLESS_STAGE_NUM; i++)
        {
            hiScore.stageScore[(i + NrConstants.STAGE_NUM)] = NrConstants.DEFAULT_HISCORE;
        }

        hiScore.stage = 0;
    }

    public static void initGameState(int stg)
    {
        score = 0;
        ssSc = 0;
        nextExtend = 200000;
        neAdd = 300000;
        dsc = -1;
        left = 2;
        stage = stg;
        hiScore.stage = stage;

        hsScene = -1;
        drawRPanel();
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
                NrSound.playChunk(6);
            }
        }
    }

    public static int extendShip()
    {
        if (left > 8)
            return 0;
        left++;
        drawRPanel();
        return 1;
    }

    public static int decrementShip()
    {
        left--;
        drawRPanel();
        if (left < 0)
            return 1;
        return 0;
    }

    public static void addLeftBonus()
    {
        nextExtend = 999999999;
        addScore(left * 100000);
    }

    public static void setClearScore()
    {
        int rss = hiScore.sceneScore[(stage)][(NrBarrage.scene)];
        int ss = score - ssSc;
        hsScene = NrBarrage.scene;
        hsOfs = ss - rss;
        hsScSc = ss;
        if (ss > rss)
        {
            hiScore.sceneScore[(stage)][(NrBarrage.scene)] = ss;
        }

        drawRPanel();
        ssSc = score;
    }

    public static void setHiScore()
    {
        if (score > hiScore.stageScore[(stage)])
        {
            hiScore.stageScore[(stage)] = score;
        }
        NrPreference.savePreference();
    }

    public static void showScore()
    {
        dsc = -1;
    }

    public static void drawScore()
    {
        if (dsc == score)
            return;
        dsc = score;
        NrScreen.clearLPanel();
        _ = NrScreen.drawNum(score, 118, 24, 28, 16 * 1 - 12, 16 * 1 - 3);
        _ = NrScreen.drawNum(NrBonus.bonusScore, 24, 14, 16, 16 * 1 - 12, 16 * 1 - 3);
    }

    public static void drawRPanel()
    {
        int y = 0;
        string str = "LEFT";
        NrScreen.clearRPanel();
        if (left >= 0)
        {
            NrLetter.drawString(str, 34, 272, 24, 3, 16 * 1 - 12, 16 * 1 - 3, NrScreen.rpbuf);
            NrLetter.drawLetter(left, 34, 450, 24, 3, 16 * 2 - 10, 16 * 2 - 1, NrScreen.rpbuf);
        }

        y = 24;
        if (((!(((NrBarrage.endless) != 0)))))
        {
            y = NrScreen.drawNumRight(stage + 1, 124, y, 24, 16 * 1 - 12, 16 * 1 - 3);
            NrLetter.drawLetter(38, 124, y, 24, 3, 16 * 1 - 12, 16 * 1 - 3, NrScreen.rpbuf);
            y = GameMath.integer(y + (24 * 1.7f));
            if (NrBarrage.scene >= 10)
            {
                NrLetter.drawLetter(14, 124, y, 24, 3, 16 * 1 - 12, 16 * 1 - 3, NrScreen.rpbuf);
                return;
            }
        }

        _ = NrScreen.drawNumRight(NrBarrage.scene + 1, 124, y, 24, 16 * 1 - 12, 16 * 1 - 3);
        if (hsScene >= 0)
        {
            y = NrConstants.SCENE_STAT_SIZE;
            y = NrScreen.drawNumRight(stage + 1, NrConstants.SCENE_STAT_X, y, NrConstants.SCENE_STAT_SIZE, 16 * 1 - 12, 16 * 1 - 3);
            NrLetter.drawLetter(38, NrConstants.SCENE_STAT_X, y, NrConstants.SCENE_STAT_SIZE, 3, 16 * 1 - 12, 16 * 1 - 3, NrScreen.rpbuf);
            y = GameMath.integer(y + (NrConstants.SCENE_STAT_SIZE * 1.7f));
            y = NrScreen.drawNumRight(hsScene + 1, NrConstants.SCENE_STAT_X, y, NrConstants.SCENE_STAT_SIZE, 16 * 1 - 12, 16 * 1 - 3);
            y = GameMath.integer(y + (NrConstants.SCENE_STAT_SIZE * 1.7f * 2));
            y = NrScreen.drawNumRight(hsScSc, NrConstants.SCENE_STAT_X, y, NrConstants.SCENE_STAT_SIZE, 16 * 1 - 12, 16 * 1 - 3);
            y = GameMath.integer(y + (NrConstants.SCENE_STAT_SIZE * 1.7f));
            if (hsOfs >= 0)
            {
                NrLetter.drawLetter(39, NrConstants.SCENE_STAT_X, y, NrConstants.SCENE_STAT_SIZE, 3, 16 * 2 - 12, 16 * 2 - 3, NrScreen.rpbuf);
                y = GameMath.integer(y + (NrConstants.SCENE_STAT_SIZE * 1.7f));
                _ = NrScreen.drawNumRight(hsOfs, NrConstants.SCENE_STAT_X, y, NrConstants.SCENE_STAT_SIZE, 16 * 2 - 12, 16 * 2 - 3);
            }
            else
            {
                NrLetter.drawLetter(38, NrConstants.SCENE_STAT_X, y, NrConstants.SCENE_STAT_SIZE, 3, 16 * 4 - 12, 16 * 4 - 3, NrScreen.rpbuf);
                y = GameMath.integer(y + (NrConstants.SCENE_STAT_SIZE * 1.7f));
                _ = NrScreen.drawNumRight(-hsOfs, NrConstants.SCENE_STAT_X, y, NrConstants.SCENE_STAT_SIZE, 16 * 4 - 12, 16 * 4 - 3);
            }
        }
    }

    public static List<int> stageX = Lists.Repeat(0, NrConstants.STG_BOX_NUM);
    public static List<int> stageY = Lists.Repeat(0, NrConstants.STG_BOX_NUM);
    public static void initAttractManager()
    {
        int x = 0;
        int y = 0;
        int s = 0;
        y = NrConstants.LAYER_HEIGHT / 3 + NrConstants.STG_BOX_SIZE / 2;
        s = 0;
        for (int i = 0; i < 6; i++)
        {
            x = NrConstants.STG_BOX_SIZE / 2 + NrConstants.STG_BOX_SIZE / 2;
            switch (i)
            {
                case 0 or 1 or 2 or 3:
                    for (int j = 0; j <= i; j++)
                    {
                        stageX[(s)] = x;
                        stageY[(s)] = y;
                        s++;
                        x = GameMath.integer(x + (NrConstants.STG_BOX_SIZE * 1.2f));
                    }

                    break;
                case 4:
                    for (int j = 0; j <= 2; j++)
                    {
                        stageX[(s)] = x;
                        stageY[(s)] = y;
                        s++;
                        x = GameMath.integer(x + (NrConstants.STG_BOX_SIZE * 1.2f));
                    }

                    x = GameMath.integer(x + (NrConstants.STG_BOX_SIZE * 1.2f));
                    stageX[(s)] = x;
                    stageY[(s)] = y;
                    s++;
                    break;
                case 5:
                    y = y + (NrConstants.STG_BOX_SIZE / 3);
                    stageX[(s)] = x;
                    stageY[(s)] = y;
                    break;
                default:
                    break;
            }
            y = GameMath.integer(y + (NrConstants.STG_BOX_SIZE * 1.2f));
        }
    }

    public static int titleCnt = 0;
    public static int slcStg = 0;
    public static int mnp = 0;
    public static int initTitleAtr()
    {
        NrSound.stopMusic();
        titleCnt = 0;
        slcStg = hiScore.stage;
        mnp = 0;
        return slcStg;
    }

    public static void drawTitle()
    {
        for (int i = 0; i < 7; i++)
        {
            NrScreen.drawSprite(i, 162 + i * 46, 16);
        }
    }

    public static List<List<int>> stgMv = [
        [
            0,
            0,
            1,
            0
        ],
        [
            -1,
            1,
            2,
            0
        ],
        [
            0,
            0,
            2,
            -1
        ],
        [
            -2,
            1,
            3,
            0
        ],
        [
            -2,
            1,
            3,
            -1
        ],
        [
            0,
            0,
            3,
            -1
        ],
        [
            -3,
            1,
            4,
            0
        ],
        [
            -3,
            1,
            4,
            -1
        ],
        [
            -3,
            1,
            4,
            -1
        ],
        [
            0,
            0,
            3,
            -1
        ],
        [
            -4,
            1,
            4,
            0
        ],
        [
            -4,
            1,
            3,
            -1
        ],
        [
            -4,
            1,
            2,
            -1
        ],
        [
            0,
            0,
            1,
            -1
        ],
        [
            -4,
            0,
            0,
            0
        ],
    ];
    public static void moveTitleMenu()
    {
        int pad = NrScreen.getPadState();
        int btn = NrScreen.getButtonState();
        int p = -1;
        int sm = 0;
        if (((pad & NrConstants.PAD_DOWN) != 0))
        {
            p = 2;
        }
        else if (((pad & NrConstants.PAD_UP) != 0))
        {
            p = 0;
        }
        else if (((pad & NrConstants.PAD_RIGHT) != 0))
        {
            p = 1;
        }
        else if (((pad & NrConstants.PAD_LEFT) != 0))
        {
            p = 3;
        }
        else if (btn == 0)
        {
            mnp = 1;
        }

        if ((((((mnp) != 0)) && (p >= 0))))
        {
            mnp = 0;
            sm = stgMv[(slcStg)][(p)];
            slcStg = slcStg + (sm);
            if (sm != 0)
            {
                NrCore.initTitleStage(slcStg);
            }

            titleCnt = 16;
        }

        if ((((((mnp) != 0)) && ((((btn & NrConstants.PAD_BUTTON1)) != 0)))))
        {
            if (slcStg == NrConstants.STAGE_NUM + NrConstants.ENDLESS_STAGE_NUM)
            {
                NrScreen.quitLast();
                return;
            }

            hiScore.stage = slcStg;
            NrCore.initGame(slcStg);
        }

        titleCnt++;
    }

    public static void drawTitleMenu()
    {
        string stgChr = "STAGE";
        string endlessChr = "ENDLESS";
        string hardChr = "HARD";
        string extChr = "EXTREME";
        string insChr = "INSANE";
        string quitChr = "QUIT";
        for (int i = 0; i < NrConstants.STG_BOX_NUM; i++)
        {
            if (i == slcStg)
            {
                int sz = NrConstants.STG_BOX_SIZE + 6 + NrAngles.sctbl[((titleCnt * 16) & (NrConstants.DIV - 1))] / 24;
                NrScreen.drawBox(stageX[(i)], stageY[(i)], sz, sz, 16 * 2 - 14, 16 * 2 - 3, NrScreen.buf);
                if (i < NrConstants.STAGE_NUM)
                {
                    NrLetter.drawStringBuf(stgChr, 180, 80, 12, 2, 16 * 1 - 14, 16 * 1 - 2, NrScreen.buf, 0);
                    _ = NrScreen.drawNumCenter(i + 1, 308, 80, 12, 16 * 1 - 14, 16 * 1 - 2);
                }
                else
                {
                    switch (i)
                    {
                        case 10:
                            NrLetter.drawStringBuf(endlessChr, 188, 80, 12, 2, 16 * 1 - 14, 16 * 1 - 2, NrScreen.buf, 0);
                            break;
                        case 11:
                            NrLetter.drawStringBuf(endlessChr, 93, 80, 12, 2, 16 * 1 - 14, 16 * 1 - 2, NrScreen.buf, 0);
                            NrLetter.drawStringBuf(hardChr, 248, 80, 12, 2, 16 * 1 - 14, 16 * 1 - 2, NrScreen.buf, 0);
                            break;
                        case 12:
                            NrLetter.drawStringBuf(endlessChr, 36, 80, 12, 2, 16 * 1 - 14, 16 * 1 - 2, NrScreen.buf, 0);
                            NrLetter.drawStringBuf(extChr, 190, 80, 12, 2, 16 * 1 - 14, 16 * 1 - 2, NrScreen.buf, 0);
                            break;
                        case 13:
                            NrLetter.drawStringBuf(endlessChr, 56, 80, 12, 2, 16 * 1 - 14, 16 * 1 - 2, NrScreen.buf, 0);
                            NrLetter.drawStringBuf(insChr, 210, 80, 12, 2, 16 * 1 - 14, 16 * 1 - 2, NrScreen.buf, 0);
                            break;
                        case 14:
                            NrLetter.drawStringBuf(quitChr, 230, 80, 12, 2, 16 * 1 - 14, 16 * 1 - 2, NrScreen.buf, 0);
                            break;
                        default:
                            break;
                    }
                }

                if (i < NrConstants.STAGE_NUM + NrConstants.ENDLESS_STAGE_NUM)
                {
                    _ = NrScreen.drawNumCenter(hiScore.stageScore[(i)], 308, 112, 12, 16 * 1 - 14, 16 * 1 - 2);
                }
            }

            NrScreen.drawBox(stageX[(i)], stageY[(i)], NrConstants.STG_BOX_SIZE, NrConstants.STG_BOX_SIZE, 16 * 1 - 14, 16 * 1 - 3, NrScreen.buf);
            if (i < 9)
            {
                _ = NrScreen.drawNumCenter(i + 1, stageX[(i)], stageY[(i)], 12, 16 * 1 - 16, 16 * 1 - 1);
            }
            else
            {
                switch (i)
                {
                    case 9:
                        _ = NrScreen.drawNumCenter(10, stageX[(i)] + 8, stageY[(i)], 12, 16 * 1 - 16, 16 * 1 - 1);
                        break;
                    case 10:
                        NrLetter.drawLetterBuf(14, stageX[(i)], stageY[(i)], 12, 2, 16 * 1 - 16, 16 * 1 - 1, NrScreen.buf, 0);
                        break;
                    case 11:
                        NrLetter.drawLetterBuf(14, stageX[(i)] - 8, stageY[(i)], 12, 2, 16 * 1 - 16, 16 * 1 - 1, NrScreen.buf, 0);
                        NrLetter.drawLetterBuf(17, stageX[(i)] + 8, stageY[(i)], 12, 2, 16 * 1 - 16, 16 * 1 - 1, NrScreen.buf, 0);
                        break;
                    case 12:
                        NrLetter.drawLetterBuf(14, stageX[(i)] - 8, stageY[(i)], 12, 2, 16 * 1 - 16, 16 * 1 - 1, NrScreen.buf, 0);
                        NrLetter.drawLetterBuf(14, stageX[(i)] + 8, stageY[(i)], 12, 2, 16 * 1 - 16, 16 * 1 - 1, NrScreen.buf, 0);
                        break;
                    case 13:
                        NrLetter.drawLetterBuf(14, stageX[(i)] - 8, stageY[(i)], 12, 2, 16 * 1 - 16, 16 * 1 - 1, NrScreen.buf, 0);
                        NrLetter.drawLetterBuf(18, stageX[(i)] + 8, stageY[(i)], 12, 2, 16 * 1 - 16, 16 * 1 - 1, NrScreen.buf, 0);
                        break;
                    case 14:
                        NrLetter.drawLetterBuf(26, stageX[(i)], stageY[(i)], 12, 2, 16 * 1 - 16, 16 * 1 - 1, NrScreen.buf, 0);
                        break;
                    default:
                        break;
                }
            }
        }
    }

    public static int goCnt = 0;
    public static void initGameoverAtr()
    {
        goCnt = 0;
        mnp = 0;
        NrSound.fadeMusic();
    }

    public static void moveGameover()
    {
        int btn = NrScreen.getButtonState();
        if ((((goCnt > 900) || ((((((((goCnt > 128) && (((mnp) != 0))))) && ((((btn & NrConstants.PAD_BUTTON1)) != 0)))))))))
        {
            setHiScore();
            NrCore.initTitle();
            return;
        }

        if (btn == 0)
        {
            mnp = 1;
        }

        goCnt++;
    }

    public static void drawGameover()
    {
        string goChr = "GAME OVER";
        int y = 0;
        if (goCnt < 128)
        {
            y = NrConstants.LAYER_HEIGHT / 3 * goCnt / 128;
        }
        else
        {
            y = NrConstants.LAYER_HEIGHT / 3;
        }

        NrLetter.drawStringBuf(goChr, 24, y, 20, 2, 16 * 4 - 10, 16 * 1 - 1, NrScreen.buf, 0);
    }

    public static int scCnt = 0;
    public static void initStageClearAtr()
    {
        scCnt = 0;
        mnp = 0;
        NrSound.fadeMusic();
    }

    public static void moveStageClear()
    {
        int btn = NrScreen.getButtonState();
        if ((((scCnt > 900) || ((((((((scCnt > 128) && (((mnp) != 0))))) && ((((btn & NrConstants.PAD_BUTTON1)) != 0)))))))))
        {
            setHiScore();
            NrCore.initTitle();
            return;
        }

        if (btn == 0)
        {
            mnp = 1;
        }

        scCnt++;
    }

    public static void drawStageClear()
    {
        string scChr = "STAGE CLEAR";
        int y = 0;
        if (scCnt < 128)
        {
            y = NrConstants.LAYER_HEIGHT - NrConstants.LAYER_HEIGHT / 3 * 2 * scCnt / 128;
        }
        else
        {
            y = NrConstants.LAYER_HEIGHT / 3;
        }

        NrLetter.drawStringBuf(scChr, 24, y, 16, 2, 16 * 3 - 10, 16 * 1 - 1, NrScreen.buf, 0);
    }

    public static int psCnt = 0;
    public static void movePause()
    {
        psCnt++;
    }

    public static void drawPause()
    {
        string psChr = "PAUSE";
        if ((psCnt & 63) < 32)
        {
            NrLetter.drawStringBuf(psChr, 92, NrConstants.LAYER_HEIGHT / 3, 20, 2, 16 * 2 - 10, 16 * 1 - 1, NrScreen.buf, 0);
        }
    }
}
