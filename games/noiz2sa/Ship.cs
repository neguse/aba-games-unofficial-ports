// Copyright 2002 Kenta Cho. All rights reserved.

static class NrShip
{
    public static Ship ship = new Ship { };
    public static void initShip()
    {
        ship.pos.x = (NrConstants.SCAN_WIDTH / 2) << 8;
        ship.pos.y = (NrConstants.SCAN_HEIGHT / 5 * 4) << 8;
        ship.cnt = 0;
        ship.shotCnt = -1;
        ship.speed = NrConstants.SHIP_SPEED;
        ship.invCnt = NrConstants.SHIP_INVINCIBLE_CNT_BASE * (100 - NrBarrage.scene) / 100;
        if (ship.invCnt < 0)
            ship.invCnt = 0;
    }

    public static List<List<int>> shipMv = [
        [
            0,
            -256
        ],
        [
            181,
            -181
        ],
        [
            256,
            0
        ],
        [
            181,
            181
        ],
        [
            0,
            256
        ],
        [
            -181,
            181
        ],
        [
            -256,
            0
        ],
        [
            -181,
            -181
        ],
    ];
    public static void moveShip()
    {
        int pad = NrScreen.getPadState();
        int btn = NrScreen.getButtonState();
        int sd = -1;
        if (((pad & NrConstants.PAD_RIGHT) != 0))
        {
            sd = 2;
        }

        if (((pad & NrConstants.PAD_LEFT) != 0))
        {
            sd = 6;
        }

        if (((pad & NrConstants.PAD_DOWN) != 0))
        {
            switch (sd)
            {
                case 2:
                    sd = 3;
                    break;
                case 6:
                    sd = 5;
                    break;
                default:
                    sd = 4;
                    break;
            }
        }

        if (((pad & NrConstants.PAD_UP) != 0))
        {
            switch (sd)
            {
                case 2:
                    sd = 1;
                    break;
                case 6:
                    sd = 7;
                    break;
                default:
                    sd = 0;
                    break;
            }
        }

        if (((btn & NrConstants.PAD_BUTTON1) != 0))
        {
            if ((ship.shotCnt < 0) && (NrCore.status == NrConstants.IN_GAME))
            {
                NrShot.addShot((ship.pos));
                ship.shotCnt = NrConstants.SHOT_INTERVAL;
            }
        }

        ship.shotCnt--;
        if (((btn & NrConstants.PAD_BUTTON2) != 0))
        {
            if (ship.speed > NrConstants.SHIP_SLOW_SPEED)
            {
                ship.speed = ship.speed - (NrConstants.SHIP_SLOW_DOWN);
            }
        }
        else
        {
            if (ship.speed < NrConstants.SHIP_SPEED)
            {
                ship.speed = ship.speed + (NrConstants.SHIP_SLOW_DOWN);
            }
        }

        if (sd >= 0)
        {
            ship.pos.x = ship.pos.x + (GameMath.signedShift((ship.speed * shipMv[(sd)][(0)]), 8));
            ship.pos.y = ship.pos.y + (GameMath.signedShift((ship.speed * shipMv[(sd)][(1)]), 8));
            if (ship.pos.x < NrConstants.SHIP_SCAN_WIDTH * NrConstants.SHIP_SCREEN_EDGE_WIDTH)
            {
                ship.pos.x = NrConstants.SHIP_SCAN_WIDTH * NrConstants.SHIP_SCREEN_EDGE_WIDTH;
            }
            else if (ship.pos.x > NrConstants.SCAN_WIDTH_8 - NrConstants.SHIP_SCAN_WIDTH * NrConstants.SHIP_SCREEN_EDGE_WIDTH)
            {
                ship.pos.x = NrConstants.SCAN_WIDTH_8 - NrConstants.SHIP_SCAN_WIDTH * NrConstants.SHIP_SCREEN_EDGE_WIDTH;
            }

            if (ship.pos.y < NrConstants.SHIP_SCAN_WIDTH * NrConstants.SHIP_SCREEN_EDGE_WIDTH)
            {
                ship.pos.y = NrConstants.SHIP_SCAN_WIDTH * NrConstants.SHIP_SCREEN_EDGE_WIDTH;
            }
            else if (ship.pos.y > NrConstants.SCAN_HEIGHT_8 - NrConstants.SHIP_SCAN_WIDTH * NrConstants.SHIP_SCREEN_EDGE_WIDTH)
            {
                ship.pos.y = NrConstants.SCAN_HEIGHT_8 - NrConstants.SHIP_SCAN_WIDTH * NrConstants.SHIP_SCREEN_EDGE_WIDTH;
            }
        }

        ship.cnt++;
        if (ship.invCnt > 0)
            ship.invCnt--;
    }

    public static void drawShip()
    {
        int x = 0;
        int y = 0;
        int d = 0;
        int ic = 0;
        x = GameMath.signedShift((ship.pos.x / NrConstants.SCAN_WIDTH * NrConstants.LAYER_WIDTH), 8);
        y = GameMath.signedShift((ship.pos.y / NrConstants.SCAN_HEIGHT * NrConstants.LAYER_HEIGHT), 8);
        d = (ship.cnt * 8) & (NrConstants.DIV / 8 - 1);
        d = d - (NrConstants.DIV / 4);
        ic = ship.invCnt & 31;
        if ((ic > 0) && (ic < 16))
        {
            NrScreen.drawBox(x, y, NrConstants.SHIP_DRAW_WIDTH, NrConstants.SHIP_DRAW_WIDTH, 16 * 2 - 1, 16 * 4 - 5, NrScreen.buf);
            return;
        }

        for (int i = 0; i < 4; i++)
        {
            d = d & ((NrConstants.DIV - 1));
            NrScreen.drawBox(x + (GameMath.signedShift((NrAngles.sctbl[(d)] * NrConstants.SHIP_DRUM_WIDTH), 8)), y - (GameMath.signedShift((NrAngles.sctbl[(d + NrConstants.DIV / 4)] * NrConstants.SHIP_DRUM_WIDTH), 10)), NrConstants.SHIP_DRUM_SIZE, NrConstants.SHIP_DRUM_WIDTH * 2, 16 * 3 - 10, 16 * 3 - 12, NrScreen.buf);
            d = d + (NrConstants.DIV / 8);
        }

        NrScreen.drawBox(x, y, NrConstants.SHIP_DRAW_WIDTH, NrConstants.SHIP_DRAW_WIDTH, 16 * 2 - 1, 16 * 4 - 5, NrScreen.buf);
        for (int i = 0; i < 4; i++)
        {
            d = d & ((NrConstants.DIV - 1));
            NrScreen.drawBox(x + (GameMath.signedShift((NrAngles.sctbl[(d)] * NrConstants.SHIP_DRUM_WIDTH), 8)), y - (GameMath.signedShift((NrAngles.sctbl[(d + NrConstants.DIV / 4)] * NrConstants.SHIP_DRUM_WIDTH), 10)), NrConstants.SHIP_DRUM_SIZE, NrConstants.SHIP_DRUM_WIDTH * 2, 16 * 3 - 7, 16 * 4 - 11, NrScreen.buf);
            d = d + (NrConstants.DIV / 8);
        }
    }

    public static void destroyShip()
    {
        if ((NrCore.status != NrConstants.IN_GAME) || (ship.invCnt > 0))
            return;
        NrFrag.addShipFrag((ship.pos));
        NrSound.playChunk(4);
        NrBonus.resetBonusScore();
        if (((NrAttract.decrementShip()) != 0))
        {
            NrCore.initGameover();
        }
        else
        {
            ship.invCnt = NrConstants.SHIP_INVINCIBLE_CNT_BASE * (100 - NrBarrage.scene) / 100;
            if (ship.invCnt < 0)
                ship.invCnt = 0;
            NrFoe.clearFoesZako();
        }
    }

    public static int getPlayerDeg(int x, int y)
    {
        return NrAngles.getDeg(ship.pos.x - x, ship.pos.y - y);
    }
}
