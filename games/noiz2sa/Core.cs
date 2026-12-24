// Copyright 2002 Kenta Cho. All rights reserved.

static class NrCore
{
    public static int status = 0;
    public static List<List<float>> stagePrm = [
        [
            13,
            0.5f,
            0.12f
        ],
        [
            2,
            1.8f,
            0.15f
        ],
        [
            3,
            3.2f,
            0.1f
        ],
        [
            90,
            6.0f,
            0.3f
        ],
        [
            5,
            5.0f,
            0.6f
        ],
        [
            6,
            10.0f,
            0.6f
        ],
        [
            7,
            5.0f,
            2.2f
        ],
        [
            98,
            12.0f,
            1.5f
        ],
        [
            9,
            10.0f,
            2.0f
        ],
        [
            79,
            21.0f,
            1.5f
        ],
        [
            -3,
            5.0f,
            0.7f
        ],
        [
            -1,
            10.0f,
            1.2f
        ],
        [
            -4,
            15.0f,
            1.8f
        ],
        [
            -2,
            16.0f,
            1.8f
        ],
        [
            0,
            -1.0f,
            0.0f
        ],
    ];
    // 起動のときに 1 度だけ呼ぶ。
    public static void Init()
    {
        NrAngles.tantbl = NrData.tangent;
        NrAngles.sctbl = NrData.sine;
        NrFoe.foe = NrArrays.Make(NrConstants.FOE_MAX, () => new Foe { });
        NrShot.shot = NrArrays.Make(NrConstants.SHOT_MAX, () => new Shot { });
        NrFrag.frag = NrArrays.Make(NrConstants.FRAG_MAX, () => new Frag { });
        NrBonus.bonus = NrArrays.Make(NrConstants.BONUS_MAX, () => new Bonus { });
        NrBackground.board = NrArrays.Make(NrConstants.BOARD_MAX, () => new Board { });
        NrAttract.hiScore.sceneScore = NrArrays.Make(NrConstants.STAGE_NUM, () => Lists.Repeat(0, NrConstants.SCENE_NUM));
        NrAttract.initHiScore();
        NrBarrage.initBarragemanager();
        NrAttract.initAttractManager();
        initTitle();
    }

    public static void initTitleStage(int stg)
    {
        NrFoe.initFoes();
        NrBarrage.initBarrages(GameMath.integer(stagePrm[(stg)][(0)]), stagePrm[(stg)][(1)], stagePrm[(stg)][(2)]);
    }

    public static void initTitle()
    {
        int stg = 0;
        status = NrConstants.TITLE;
        stg = NrAttract.initTitleAtr();
        NrShip.initShip();
        NrShot.initShots();
        NrFrag.initFrags();
        NrBonus.initBonuses();
        NrBackground.initBackground();
        NrBackground.setStageBackground(1);
        initTitleStage(stg);
    }

    public static void initGame(int stg)
    {
        status = NrConstants.IN_GAME;
        NrShip.initShip();
        NrShot.initShots();
        NrFoe.initFoes();
        NrFrag.initFrags();
        NrBonus.initBonuses();
        NrBackground.initBackground();
        NrBarrage.initBarrages(GameMath.integer(stagePrm[(stg)][(0)]), stagePrm[(stg)][(1)], stagePrm[(stg)][(2)]);
        NrAttract.initGameState(stg);
        if (stg < NrConstants.STAGE_NUM)
        {
            NrBackground.setStageBackground(stg % 5 + 1);
            NrSound.playMusic(stg % 5 + 1);
        }
        else
        {
            if (((!(((NrBarrage.insane) != 0)))))
            {
                NrBackground.setStageBackground(0);
                NrSound.playMusic(0);
            }
            else
            {
                NrBackground.setStageBackground(6);
                NrSound.playMusic(6);
            }
        }
    }

    public static void initGameover()
    {
        status = NrConstants.GAMEOVER;
        NrAttract.initGameoverAtr();
    }

    public static void initStageClear()
    {
        status = NrConstants.STAGE_CLEAR;
        NrAttract.initStageClearAtr();
    }

    public static void move()
    {
        switch (status)
        {
            case NrConstants.TITLE:
                NrAttract.moveTitleMenu();
                NrBackground.moveBackground();
                NrBarrage.addBullets();
                NrFoe.moveFoes();
                break;
            case NrConstants.IN_GAME:
                NrBackground.moveBackground();
                NrBarrage.addBullets();
                NrShot.moveShots();
                NrShip.moveShip();
                NrFoe.moveFoes();
                NrFrag.moveFrags();
                NrBonus.moveBonuses();
                break;
            case NrConstants.GAMEOVER:
                NrAttract.moveGameover();
                NrBackground.moveBackground();
                NrBarrage.addBullets();
                NrShot.moveShots();
                NrFoe.moveFoes();
                NrFrag.moveFrags();
                break;
            case NrConstants.STAGE_CLEAR:
                NrAttract.moveStageClear();
                NrBackground.moveBackground();
                NrShot.moveShots();
                NrShip.moveShip();
                NrFrag.moveFrags();
                NrBonus.moveBonuses();
                break;
            case NrConstants.PAUSE:
                NrAttract.movePause();
                break;
            default:
                break;
        }
    }

    public static void draw()
    {
        switch (status)
        {
            case NrConstants.TITLE:
                NrBackground.drawBackground();
                NrFoe.drawFoes();
                NrFoe.drawBulletsWake();
                NrScreen.blendScreen();
                NrFoe.drawBullets();
                NrAttract.drawScore();
                NrAttract.drawTitleMenu();
                break;
            case NrConstants.IN_GAME:
                NrBackground.drawBackground();
                NrBonus.drawBonuses();
                NrFoe.drawFoes();
                NrFoe.drawBulletsWake();
                NrFrag.drawFrags();
                NrScreen.blendScreen();
                NrShot.drawShots();
                NrShip.drawShip();
                NrFoe.drawBullets();
                NrAttract.drawScore();
                break;
            case NrConstants.GAMEOVER:
                NrBackground.drawBackground();
                NrFoe.drawFoes();
                NrFoe.drawBulletsWake();
                NrFrag.drawFrags();
                NrScreen.blendScreen();
                NrShot.drawShots();
                NrFoe.drawBullets();
                NrAttract.drawScore();
                NrAttract.drawGameover();
                break;
            case NrConstants.STAGE_CLEAR:
                NrBackground.drawBackground();
                NrBonus.drawBonuses();
                NrFrag.drawFrags();
                NrScreen.blendScreen();
                NrShot.drawShots();
                NrShip.drawShip();
                NrAttract.drawScore();
                NrAttract.drawStageClear();
                break;
            case NrConstants.PAUSE:
                NrBackground.drawBackground();
                NrBonus.drawBonuses();
                NrFoe.drawFoes();
                NrFoe.drawBulletsWake();
                NrFrag.drawFrags();
                NrScreen.blendScreen();
                NrShot.drawShots();
                NrShip.drawShip();
                NrFoe.drawBullets();
                NrAttract.drawScore();
                NrAttract.drawPause();
                break;
            default:
                break;
        }
    }

    public static int interval = NrConstants.INTERVAL_BASE;
    public static int tick = 0;
}
