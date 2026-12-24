// Copyright 2002-2003 Kenta Cho. All rights reserved.
using Lub;

static class RrShip
{
    public static Ship ship = new Ship { };
    public static int bonusScore = 0;
    public static int bomb = 0;
    public static void resetPlayer()
    {
        bonusScore = 10;
        bomb = 3;
        ship.grzf = 0;
        ship.rollingCnt = ship.grzf;
        ship.grzInvCnt = ship.rollingCnt;

        ship.grzWdt = RrConstants.GRZ_WIDTH;
        ship.absEng = 0;
        ship.rfMtrDec = 0;
        ship.rfCnt = ship.rfMtrDec;

        ship.rfMtr = RrConstants.RF_METER_MAX;
        ship.reflects = 0;
    }

    public static int btn2f = 0;
    public static void initShip()
    {
        ship.pos.x = 0;
        ship.pos.y = GameMath.integer(RrConstants.FIELD_HEIGHT_8 / 5) * 2;
        ship.cnt = 0;
        ship.laserCnt = 0;
        ship.invCnt = RrConstants.SHIP_INVINCIBLE_CNT_BASE;
        ship.bombCnt = 0;
        ship.d = 0;
        ship.grzCnt = 0;
        ship.colorChgCnt = 0;
        ship.color = ship.colorChgCnt;

        ship.fldWdt = RrConstants.FLD_WIDTH;
        btn2f = 0;
        switch (RrAttract.mode)
        {
            case RrConstants.NORMAL_MODE:
                ship.speed = RrConstants.SHIP_SPEED;
                break;
            case RrConstants.PSY_MODE:
                ship.speed = RrConstants.SHIP_SLOW_SPEED;
                break;
            case RrConstants.IKA_MODE or RrConstants.GW_MODE:
                ship.speed = RrConstants.SHIP_IKAGW_SPEED;
                break;
            default:
                break;
        }

        resetPlayer();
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
        int pad = RrInput.getPadState();
        int btn = RrInput.getButtonState();
        int sd = -1;
        Vector bossPos = new Vector { };
        if (((pad & RrConstants.PAD_RIGHT) != 0))
        {
            sd = 2;
        }

        if (((pad & RrConstants.PAD_LEFT) != 0))
        {
            sd = 6;
        }

        if (((pad & RrConstants.PAD_DOWN) != 0))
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

        if (((pad & RrConstants.PAD_UP) != 0))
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

        if (((btn & RrConstants.PAD_BUTTON1) != 0))
        {
            if (RrCore.status == RrConstants.IN_GAME)
            {
                RrLaser.addLaser();
                if (ship.laserCnt == 0)
                {
                    RrSound.playChunk(0);
                }
                else
                {
                    if ((ship.laserCnt & 15) == 1)
                        RrSound.playChunk(1);
                }

                ship.laserCnt++;
            }

            switch (RrAttract.mode)
            {
                case RrConstants.NORMAL_MODE:
                    if (ship.speed > RrConstants.SHIP_SLOW_SPEED)
                    {
                        ship.speed = ship.speed - (RrConstants.SHIP_SLOW_DOWN);
                    }

                    break;
                default:
                    break;
            }
        }
        else
        {
            switch (RrAttract.mode)
            {
                case RrConstants.NORMAL_MODE:
                    if (ship.speed < RrConstants.SHIP_SPEED)
                    {
                        ship.speed = ship.speed + (RrConstants.SHIP_SLOW_DOWN);
                    }

                    break;
                default:
                    break;
            }

            if (ship.laserCnt > 0)
            {
                RrSound.haltChunk(1);
                ship.laserCnt = 0;
            }
        }

        if (((((btn & RrConstants.PAD_BUTTON2)) != 0)) && (RrCore.status == RrConstants.IN_GAME))
        {
            switch (RrAttract.mode)
            {
                case RrConstants.NORMAL_MODE:
                    if (((bomb > 0) && (((ship.bombCnt <= 0) || (ship.bombCnt > RrConstants.BOMB_NEXT_READY_CNT)))) && (ship.invCnt < RrConstants.SHIP_INVINCIBLE_CNT_BASE - 30))
                    {
                        bomb--;
                        RrAttract.bombUsed++;
                        ship.bombCnt = 1;
                        ship.bombWdt = 0;
                        ship.bombPos = new Vector
                        {
                            x = ship.pos.x,
                            y = ship.pos.y
                        };
                        ship.invCnt = GameMath.integer(RrConstants.SHIP_INVINCIBLE_CNT_BASE / 2);
                        RrSound.playChunk(3);
                    }

                    break;
                case RrConstants.PSY_MODE:
                    ship.rollingCnt = RrConstants.ROLLING_CNT_BASE;
                    if (ship.speed > RrConstants.SHIP_ROLLING_SPEED)
                    {
                        ship.speed = ship.speed - (RrConstants.SHIP_SLOW_DOWN);
                    }

                    break;
                case RrConstants.IKA_MODE:
                    if ((((btn2f) != 0)) && (ship.colorChgCnt <= 0))
                    {
                        ship.colorChgCnt = RrConstants.COLOR_CHG_CNT;
                        btn2f = 0;
                        RrSound.playChunk(12);
                    }

                    break;
                case RrConstants.GW_MODE:
                    if (ship.rfMtr >= RrConstants.RF_METER_MAX)
                    {
                        ship.rfMtrDec = ship.rfMtrDec + (RrConstants.RF_METER_DEC);
                        if (ship.rfMtrDec >= RrConstants.RF_METER_MAX)
                        {
                            ship.rfMtr = 0;
                            ship.rfMtrDec = ship.rfMtr;

                            ship.rfCnt = 120;
                            ship.invCnt = 150;
                            RrSound.playChunk(13);
                        }
                    }

                    break;
                default:
                    break;
            }
        }
        else
        {
            switch (RrAttract.mode)
            {
                case RrConstants.PSY_MODE:
                    if (ship.rollingCnt > 0)
                    {
                        ship.rollingCnt--;
                        if (ship.speed < RrConstants.SHIP_SPEED)
                        {
                            ship.speed = ship.speed + (RrConstants.SHIP_SLOW_DOWN);
                        }
                    }
                    else
                    {
                        if (ship.speed < RrConstants.SHIP_SLOW_SPEED)
                        {
                            ship.speed = ship.speed + (RrConstants.SHIP_SLOW_DOWN);
                        }
                        else if (ship.speed > RrConstants.SHIP_SLOW_SPEED)
                        {
                            ship.speed = ship.speed - (RrConstants.SHIP_SLOW_DOWN);
                        }
                    }

                    break;
                case RrConstants.IKA_MODE:
                    btn2f = 1;
                    break;
                case RrConstants.GW_MODE:
                    ship.rfMtrDec = 0;
                    break;
                default:
                    break;
            }
        }

        switch (RrAttract.mode)
        {
            case RrConstants.NORMAL_MODE:
                if (ship.bombCnt > 0)
                {
                    ship.bombCnt++;
                    ship.bombPos.y = ship.bombPos.y - (RrConstants.BOMB_UP_SPEED);
                    if (ship.bombCnt < 20)
                    {
                        ship.bombWdt = ship.bombWdt + (RrConstants.BOMB_SPEED);
                    }
                    else if (ship.bombCnt > RrConstants.BOMB_CNT - 20)
                    {
                        ship.bombWdt = ship.bombWdt - (RrConstants.BOMB_SPEED);
                    }

                    RrFoe.wipeBullets((ship.bombPos), ship.bombWdt);
                    if (ship.bombCnt > RrConstants.BOMB_CNT)
                        ship.bombCnt = 0;
                }

                ship.d = ship.d + (2.8f);
                break;
            case RrConstants.PSY_MODE:
                if ((ship.rollingCnt > 0) && (ship.grzWdt == RrConstants.GRZ_WIDTH))
                {
                    ship.grzWdt = RrConstants.GRZ_WIDTH * 2;
                }
                else
                {
                    ship.grzWdt = RrConstants.GRZ_WIDTH;
                }

                if (ship.grzCnt >= RrConstants.INVINCIBLE_GRZ_NUM)
                {
                    ship.grzCnt = ship.grzCnt - (RrConstants.INVINCIBLE_GRZ_NUM);
                    ship.grzInvCnt = RrConstants.INVINCIBLE_GRZ_CNT;
                    for (int i = 0; i < 32; i++)
                    {
                        RrFrag.addGrazeFrag(ship.pos.x, ship.pos.y, RrRandom.randNS(30000), RrRandom.randNS(30000));
                    }

                    ship.invCnt = 0;
                    RrSound.playChunk(10);
                }

                if (ship.grzInvCnt > 0)
                {
                    ship.grzInvCnt--;
                }

                ship.d = ship.d + (ship.rollingCnt * 0.3f);
                if (((ship.grzf) != 0))
                {
                    RrSound.playChunk(9);
                    ship.grzf = 0;
                }

                break;
            case RrConstants.IKA_MODE:
                if (ship.colorChgCnt > 0)
                {
                    ship.colorChgCnt--;
                    if (ship.colorChgCnt == GameMath.integer(RrConstants.COLOR_CHG_CNT / 2))
                    {
                        ship.color = ship.color ^ (1);
                    }

                    if (ship.colorChgCnt < GameMath.integer(RrConstants.COLOR_CHG_CNT / 2))
                    {
                        ship.fldWdt = GameMath.integer((GameMath.integer(RrConstants.COLOR_CHG_CNT / 2) - ship.colorChgCnt) * RrConstants.FLD_WIDTH / (GameMath.integer(RrConstants.COLOR_CHG_CNT / 2)));
                    }
                    else
                    {
                        ship.fldWdt = GameMath.integer((ship.colorChgCnt - GameMath.integer(RrConstants.COLOR_CHG_CNT / 2)) * RrConstants.FLD_WIDTH / (GameMath.integer(RrConstants.COLOR_CHG_CNT / 2)));
                    }
                }

                if (ship.absEng >= RrConstants.ABSENG_CNT)
                {
                    ship.absEng = ship.absEng - (RrConstants.ABSENG_CNT);
                    bossPos = RrBoss.getBossPos();
                    RrShot.addShot(ship.pos.x, ship.pos.y, bossPos.x - ship.pos.x, bossPos.y - ship.pos.y, ship.color);
                    RrSound.playChunk(11);
                }

                ship.d = ship.d + (1.5f);
                break;
            case RrConstants.GW_MODE:
                if (ship.rfCnt > 0)
                {
                    if (ship.rfCnt > 20)
                    {
                        ship.rfWdt = GameMath.integer(RrConstants.RF_WIDTH * (ship.rfCnt - 20) / 200) + GameMath.integer(RrConstants.RF_WIDTH / 2);
                    }
                    else
                    {
                        ship.rfWdt = GameMath.integer(RrConstants.RF_WIDTH * (20 - ship.rfCnt) / 8) + GameMath.integer(RrConstants.RF_WIDTH / 2);
                        if (ship.rfCnt == 20)
                            RrSound.playChunk(14);
                    }

                    ship.rfCnt--;
                }
                else if (ship.rfMtr < RrConstants.RF_METER_MAX)
                {
                    ship.rfMtr = ship.rfMtr + (RrConstants.RF_METER_INC);
                    if (ship.rfMtr >= RrConstants.RF_METER_MAX)
                    {
                        ship.rfMtr = RrConstants.RF_METER_MAX;
                        RrSound.playChunk(15);
                    }
                }

                if (((ship.reflects) != 0))
                {
                    ship.reflects = 0;
                    RrSound.playChunk(11);
                }

                ship.d = ship.d + (3.2f);
                break;
            default:
                break;
        }

        if (sd >= 0)
        {
            ship.pos.x = ship.pos.x + (GameMath.signedShift((ship.speed * shipMv[(sd)][(0)]), 8));
            ship.pos.y = ship.pos.y + (GameMath.signedShift((ship.speed * shipMv[(sd)][(1)]), 8));
            if (ship.pos.x < GameMath.integer(-RrConstants.FIELD_WIDTH_8 / 2) + RrConstants.SHIP_FIELD_WIDTH * RrConstants.SHIP_SCREEN_EDGE_WIDTH)
            {
                ship.pos.x = GameMath.integer(-RrConstants.FIELD_WIDTH_8 / 2) + RrConstants.SHIP_FIELD_WIDTH * RrConstants.SHIP_SCREEN_EDGE_WIDTH;
            }
            else if (ship.pos.x > GameMath.integer(RrConstants.FIELD_WIDTH_8 / 2) - RrConstants.SHIP_FIELD_WIDTH * RrConstants.SHIP_SCREEN_EDGE_WIDTH)
            {
                ship.pos.x = GameMath.integer(RrConstants.FIELD_WIDTH_8 / 2) - RrConstants.SHIP_FIELD_WIDTH * RrConstants.SHIP_SCREEN_EDGE_WIDTH;
            }

            if (ship.pos.y < GameMath.integer(-RrConstants.FIELD_HEIGHT_8 / 2) + RrConstants.SHIP_FIELD_WIDTH * RrConstants.SHIP_SCREEN_EDGE_WIDTH)
            {
                ship.pos.y = GameMath.integer(-RrConstants.FIELD_HEIGHT_8 / 2) + RrConstants.SHIP_FIELD_WIDTH * RrConstants.SHIP_SCREEN_EDGE_WIDTH;
            }
            else if (ship.pos.y > GameMath.integer(RrConstants.FIELD_HEIGHT_8 / 2) - RrConstants.SHIP_FIELD_WIDTH * RrConstants.SHIP_SCREEN_EDGE_WIDTH)
            {
                ship.pos.y = GameMath.integer(RrConstants.FIELD_HEIGHT_8 / 2) - RrConstants.SHIP_FIELD_WIDTH * RrConstants.SHIP_SCREEN_EDGE_WIDTH;
            }
        }

        ship.cnt++;
        if (ship.invCnt > 0)
            ship.invCnt--;
    }

    public static void drawShip(List<float> model, Blend? blend, string key)
    {
        float x = 0;
        float y = 0;
        float bx = 0;
        float by = 0;
        int inv = 0;
        int ic = 0;
        x = (float)ship.pos.x / RrConstants.FIELD_SCREEN_RATIO;
        y = -(float)ship.pos.y / RrConstants.FIELD_SCREEN_RATIO;
        switch (RrAttract.mode)
        {
            case RrConstants.NORMAL_MODE:
                if (ship.bombCnt > 0)
                {
                    bx = (float)ship.bombPos.x / RrConstants.FIELD_SCREEN_RATIO;
                    by = -(float)ship.bombPos.y / RrConstants.FIELD_SCREEN_RATIO;
                    RrScreen.drawBomb(model, blend, $"{key}-456", bx, by, (float)ship.bombWdt / RrConstants.FIELD_SCREEN_RATIO, ship.bombCnt);
                }

                break;
            case RrConstants.PSY_MODE:
                if (ship.grzInvCnt > 0)
                {
                    RrScreen.drawCircle(model, blend, $"{key}-677", x, y, 0.01f * ship.grzInvCnt, ship.grzInvCnt, 150, 180, 240, 220, 220, 230);
                }

                break;
            case RrConstants.IKA_MODE:
                if (ship.color == 0)
                {
                    RrScreen.drawCircle(model, blend, $"{key}-909", x, y, (float)ship.fldWdt / RrConstants.FIELD_SCREEN_RATIO, ship.cnt, 120, 120, 150, 255, 255, 255);
                }
                else
                {
                    RrScreen.drawCircle(model, blend, $"{key}-1085", x, y, (float)ship.fldWdt / RrConstants.FIELD_SCREEN_RATIO, ship.cnt, 200, 0, 0, 100, 0, 0);
                }

                break;
            case RrConstants.GW_MODE:
                if (ship.rfCnt > 0)
                {
                    RrScreen.drawCircle(model, blend, $"{key}-1318", x, y, (float)ship.rfWdt / RrConstants.FIELD_SCREEN_RATIO, ship.cnt, 200, 250, 200, 100, 200, 100);
                }

                break;
            default:
                break;
        }

        ic = ship.invCnt & 31;
        if ((ic > 0) && (ic < 16))
            inv = 1;
        RrScreen.drawShipShape(model, blend, $"{key}-1564", x, y, ship.d, inv);
    }

    public static void destroyShip()
    {
        float x = 0;
        float y = 0;
        if (((RrCore.status != RrConstants.IN_GAME) || (ship.invCnt > 0)) || (ship.grzInvCnt > 0))
            return;
        x = (float)ship.pos.x / RrConstants.FIELD_SCREEN_RATIO;
        y = -(float)ship.pos.y / RrConstants.FIELD_SCREEN_RATIO;
        RrFrag.addShipFrag(x, y);
        RrSound.playChunk(7);
        RrAttract.shipUsed++;
        resetPlayer();
        if (((RrAttract.decrementShip()) != 0))
        {
            RrCore.initGameover();
        }
        else
        {
            ship.invCnt = RrConstants.SHIP_INVINCIBLE_CNT_BASE;
            RrFoe.clearFoesZako();
        }
    }

    public static int getPlayerDeg(int x, int y)
    {
        return RrAngles.getDeg(ship.pos.x - x, ship.pos.y - y);
    }
}
