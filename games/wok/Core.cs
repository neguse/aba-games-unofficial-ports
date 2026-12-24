// Copyright 2001 Kenta Cho. All rights reserved.

static class WkCore
{
    public static int aimScore = 0;
    public static int musicChangeScore = 0;
    public static int ballCnt = 0;
    public static int generatorCnt = 0;
    public static int status = 0;
    public static int missCnt = 0;
    public static void Init()
    {
        WkBall.Init();
        WkBoard.Init();
        WkGenerator.Init();
    }

    public static void initGame()
    {
        WkBall.initBalls();
        WkPan.initPan();
        WkBoard.initBoards();
        WkGenerator.initGenerators();
        status = WkConstants.IN_GAME;
        aimScore = 0;
        score = aimScore;

        musicChangeScore = WkConstants.MUSIC_CHANGE_SCORE;
        rank = WkConstants.RANK_BASE;
        ballCnt = 16;
        generatorCnt = 0;
        missCnt = 0;
        WkSound.playMusic(0);
    }

    public static void addScore(int amount)
    {
        aimScore = aimScore + (amount);
        if (aimScore > WkConstants.SCORE_MAX)
            aimScore = WkConstants.SCORE_MAX;
        if (aimScore > musicChangeScore)
        {
            WkSound.nextMusic();
            while (aimScore > musicChangeScore)
            {
                musicChangeScore = musicChangeScore + (WkConstants.MUSIC_CHANGE_SCORE);
            }
        }
    }

    public static void moveScore()
    {
        if (score < aimScore)
        {
            score++;
            score = GameMath.integer(score + ((aimScore - score) * 0.05f));
            WkSound.playChunk(1);
        }
    }

    public static List<int> generatorCntSub = [
        4800,
        5600,
        6400,
        6000,
        6500,
        7200,
    ];
    public static void addBalls()
    {
        if (ballCnt <= 0)
        {
            WkBall.addBall(WkRandom.randN(3), WkRandom.randN(3), WkRandom.randN(WkConstants.SCREEN_WIDTH / 2), -WkRandom.randN(16) - 32, WkRandom.randNS(8) * 0.1f, WkRandom.randN(10) * 0.1f);
            ballCnt = WkConstants.RANK_BASE * 48 / rank;
        }

        ballCnt--;
        generatorCnt = generatorCnt + ((rank / (WkConstants.RANK_BASE / 5)));
        if (WkRandom.randN(generatorCnt) > 7200)
        {
            int spc = WkRandom.randN(6);
            WkGenerator.addGenerator(spc);
            generatorCnt = generatorCnt - (generatorCntSub[(spc)]);
        }
    }

    public static void move()
    {
        switch (status)
        {
            case WkConstants.TITLE:
                rank = WkConstants.RANK_BASE;
                generatorCnt = 0;
                addBalls();
                WkBall.moveBalls();
                WkAttract.moveTitle();
                break;
            case WkConstants.IN_GAME:
                addBalls();
                WkBoard.moveBoards();
                WkBall.moveBalls();
                WkPan.movePan();
                WkGenerator.moveGenerators();
                moveScore();
                break;
            case WkConstants.MISS:
                WkBall.moveBalls();
                moveScore();
                missCnt++;
                if (missCnt > 120)
                {
                    score = aimScore;
                    if (score > hiScore)
                        hiScore = score;
                    WkPreference.Save();
                    WkAttract.initOver();
                }

                break;
            case WkConstants.GAMEOVER:
                WkAttract.moveOver();
                break;
            default:
                break;
        }
    }

    public static void draw()
    {
        switch (status)
        {
            case WkConstants.TITLE:
                WkBall.drawBalls();
                WkAttract.drawTitle();
                break;
            case WkConstants.IN_GAME:
                WkScreen.drawThrownZone();
                WkBoard.drawBoards();
                WkPan.drawPan();
                _ = WkScreen.drawNum(score, 0, 0);
                WkBall.drawBalls();
                WkGenerator.drawGenerators();
                break;
            case WkConstants.MISS:
                WkScreen.drawThrownZone();
                _ = WkScreen.drawNum(score, 0, 0);
                WkBall.drawBalls();
                break;
            case WkConstants.GAMEOVER:
                WkAttract.drawOver();
                break;
            default:
                break;
        }
    }

    public static int rank = 0;
    public static int score = 0;
    public static int hiScore = 1000000;
    public static void quitWok()
    {
        WkPreference.Save();
        Scene.End();
    }
}
