// Copyright 2002-2003 Kenta Cho. All rights reserved.
using Lub;

static class RrCore
{
    public static int status = 0;
    // 起動のときに 1 度だけ呼ぶ。
    public static void Init()
    {
        RrAngles.tantbl = RrData.tangent;
        RrAngles.sctbl = RrData.sine;
        RrFoe.foe = RrArrays.Make(RrConstants.FOE_MAX, () => new Foe { });
        RrFrag.frag = RrArrays.Make(RrConstants.FRAG_MAX, () => new Frag { });
        RrLaser.laser = RrArrays.Make(RrConstants.LASER_MAX, () => new Laser { });
        RrShot.shot = RrArrays.Make(RrConstants.SHOT_MAX, () => new Shot { });
        RrBackground.plane = RrArrays.Make(RrConstants.PLANE_MAX, () => new Plane { });
        RrBoss.boss = Boss.Make();
        RrBoss.bossShape = BossShape.Make();
        RrAttract.hiScore = HiScore.Make();
        RrScreen.Init();
        RrBarrage.initBarragemanager();
        RrAttract.initHiScore();
        RrAttract.initAttractManager();
        RrAttract.initGameStateFirst();
        initTitle();
    }

    public static void initTitleStage(int stg)
    {
        RrFoe.initFoes();
        RrAttract.initStageState(stg);
    }

    public static void initTitle()
    {
        int stg = 0;
        status = RrConstants.TITLE;
        stg = RrAttract.initTitleAtr();
        RrBoss.initBoss();
        RrShip.initShip();
        RrLaser.initLasers();
        RrFrag.initFrags();
        RrShot.initShots();
        RrBackground.initBackground(0);
        initTitleStage(stg);
        RrAttract.left = -1;
    }

    public static void initGame(int stg)
    {
        int sn = 0;
        status = RrConstants.IN_GAME;
        RrBoss.initBoss();
        RrFoe.initFoes();
        RrShip.initShip();
        RrLaser.initLasers();
        RrFrag.initFrags();
        RrShot.initShots();
        RrAttract.initGameState(stg);
        sn = stg % RrConstants.SAME_RANK_STAGE_NUM;
        RrBackground.initBackground(sn);
        if (sn == RrConstants.SAME_RANK_STAGE_NUM - 1)
        {
            RrSound.playMusic(RrRandom.rand() % (RrConstants.SAME_RANK_STAGE_NUM - 1));
        }
        else
        {
            RrSound.playMusic(sn);
        }
    }

    public static void initGameover()
    {
        status = RrConstants.GAMEOVER;
        RrAttract.initGameoverAtr();
    }

    public static void move()
    {
        switch (status)
        {
            case RrConstants.TITLE:
                RrAttract.moveTitleMenu();
                RrBoss.moveBoss();
                RrFoe.moveFoes();
                RrBackground.moveBackground();
                break;
            case RrConstants.IN_GAME or RrConstants.STAGE_CLEAR:
                RrShip.moveShip();
                RrBoss.moveBoss();
                RrLaser.moveLasers();
                RrShot.moveShots();
                RrFoe.moveFoes();
                RrFrag.moveFrags();
                RrBackground.moveBackground();
                break;
            case RrConstants.GAMEOVER:
                RrAttract.moveGameover();
                RrBoss.moveBoss();
                RrFoe.moveFoes();
                RrFrag.moveFrags();
                RrBackground.moveBackground();
                break;
            case RrConstants.PAUSE:
                RrAttract.movePause();
                break;
            default:
                break;
        }

        RrScreen.moveScreenShake();
    }

    public static void draw(List<float> model, Blend? blend, string key)
    {
        switch (status)
        {
            case RrConstants.TITLE:
                RrBackground.drawBackground(model, blend, $"{key}-75");
                RrBoss.drawBoss(model, blend, $"{key}-136");
                RrFoe.drawBulletsWake(model, blend, $"{key}-137");
                RrFoe.drawBullets(model, blend, $"{key}-227");
                model = Transform.Ortho();
                RrScreen.drawSideBoards(model, blend, $"{key}-301");
                RrAttract.drawTitle(model, blend, $"{key}-391");

                break;
            case RrConstants.IN_GAME or RrConstants.STAGE_CLEAR:
                RrBackground.drawBackground(model, blend, $"{key}-433");
                RrBoss.drawBoss(model, blend, $"{key}-606");
                RrLaser.drawLasers(model, blend, $"{key}-606");
                RrShot.drawShots(model, blend, $"{key}-692");
                RrFoe.drawBulletsWake(model, blend, $"{key}-526");
                RrFrag.drawFrags(model, blend, $"{key}-784");
                RrShip.drawShip(model, blend, $"{key}-925");
                RrFoe.drawBullets(model, blend, $"{key}-757");
                model = Transform.Ortho();
                RrScreen.drawSideBoards(model, blend, $"{key}-803");
                RrBoss.drawBossState(model, blend, $"{key}-893");

                break;
            case RrConstants.GAMEOVER:
                RrBackground.drawBackground(model, blend, $"{key}-882");
                RrBoss.drawBoss(model, blend, $"{key}-1251");
                RrFoe.drawBulletsWake(model, blend, $"{key}-888");
                RrFrag.drawFrags(model, blend, $"{key}-1286");
                RrFoe.drawBullets(model, blend, $"{key}-1203");
                model = Transform.Ortho();
                RrScreen.drawSideBoards(model, blend, $"{key}-1193");
                RrAttract.drawGameover(model, blend, $"{key}-1340");

                break;
            case RrConstants.PAUSE:
                RrBackground.drawBackground(model, blend, $"{key}-1240");
                RrBoss.drawBoss(model, blend, $"{key}-1754");
                RrLaser.drawLasers(model, blend, $"{key}-1641");
                RrShot.drawShots(model, blend, $"{key}-1813");
                RrFoe.drawBulletsWake(model, blend, $"{key}-1277");
                RrFrag.drawFrags(model, blend, $"{key}-1849");
                RrShip.drawShip(model, blend, $"{key}-2135");
                RrFoe.drawBullets(model, blend, $"{key}-1736");
                model = Transform.Ortho();
                RrScreen.drawSideBoards(model, blend, $"{key}-1668");
                RrBoss.drawBossState(model, blend, $"{key}-1816");
                RrAttract.drawPause(model, blend, $"{key}-2106");

                break;
            default:
                break;
        }
    }

    public static int interval = RrConstants.INTERVAL_BASE;
    public static int tick = 0;
}
