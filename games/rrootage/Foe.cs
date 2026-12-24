// Copyright 2002-2003 Kenta Cho. All rights reserved.
using Lub;

static class RrFoe
{
    public static List<Foe> foe = Make(RrConstants.FOE_MAX, () => new Foe { });
    public static void removeFoeCommand(Foe fe)
    {
        if (fe.spc == RrConstants.BATTERY)
            return;
        fe.spc = RrConstants.NOT_EXIST_TMP;
    }

    public static void removeFoeForced(Foe fe)
    {
        fe.spc = RrConstants.NOT_EXIST;
        if (((fe.cmd) != null))
        {
            fe.cmd = null;
        }
    }

    public static void removeFoe(Foe fe)
    {
        if (fe.spc == RrConstants.BATTERY)
            return;
        removeFoeForced(fe);
    }

    public static void initFoes()
    {
        int i = 0;
        {
            i = 0;
            while (i < RrConstants.FOE_MAX)
            {
                removeFoeForced((foe[(i)]));
                i++;
            }
        }
    }

    public static void closeFoes()
    {
        int i = 0;
        {
            i = 0;
            while (i < RrConstants.FOE_MAX)
            {
                if (((foe[(i)].cmd) != null))
                    foe[(i)].cmd = null;
                i++;
            }
        }
    }

    public static int foeIdx = RrConstants.FOE_MAX;
    public static Foe getNextFoe()
    {
        int i = 0;
        {
            i = 0;
            while (i < RrConstants.FOE_MAX)
            {
                foeIdx--;
                if (foeIdx < 0)
                    foeIdx = RrConstants.FOE_MAX - 1;
                if (foe[(foeIdx)].spc == RrConstants.NOT_EXIST)
                    break;
                i++;
            }
        }

        if (i >= RrConstants.FOE_MAX)
            return null;
        return (foe[(foeIdx)]);
    }

    public static Foe addFoe(Foe foe, int d, int spd, int color)
    {
        Foe fe = null;
        if ((((foe.limiter.on) != 0)) && (foe.spc == RrConstants.BATTERY))
            return null;
        fe = getNextFoe();
        if (!(((fe) != null)))
            return null;
        fe.copyFrom(foe);
        fe.spos = new Vector
        {
            x = fe.pos.x,
            y = fe.pos.y
        };
        fe.ppos = new Vector
        {
            x = fe.pos.x,
            y = fe.pos.y
        };
        {
            fe.vel.y = 0;
            fe.vel.x = fe.vel.y;
        }

        {
            fe.mv.y = 0;
            fe.mv.x = fe.mv.y;
        }

        fe.cnt = 0;
        fe.slowMvCnt = 0;
        fe.d = d;
        fe.spd = spd;
        fe.grzRng = 0;
        fe.color = color;
        fe.shapeType = 2;
        if (RrAttract.mode == RrConstants.IKA_MODE)
        {
            switch (foe.ikaType)
            {
                case RrConstants.IKA_FIX or RrConstants.IKA_ALTERNATE:
                    fe.color--;
                    break;
                case RrConstants.IKA_HALF:
                    if (((fe.fireCnt & 1) != 0))
                        fe.color--;
                    break;
                case RrConstants.IKA_ALTERNATE_SHOT:
                    break;
            }

            fe.color = fe.color & (1);
        }

        fe.limiter.cnt++;
        fe.spc = RrConstants.BULLET;
        return fe;
    }

    public static Foe addFoeBattery(int x, int y, float rank, int d, int spd, int xReverse, List<int> morphParser, int morphCnt, int morphHalf, float morphRank, float speedRank, int color, List<int> bulletShape, List<float> bulletSize, Limiter limiter, int ikaType, int parser)
    {
        Foe foe = new Foe { };
        int i = 0;
        foe.pos.x = x;
        foe.pos.y = y;
        foe.rank = rank;
        foe.xReverse = xReverse;
        {
            i = 0;
            while (i < RrConstants.MORPH_PATTERN_MAX)
            {
                foe.morphParser[(i)] = morphParser[(i)];
                i++;
            }
        }

        foe.morphCnt = morphCnt;
        foe.morphHalf = morphHalf;
        foe.morphRank = morphRank;
        foe.speedRank = speedRank;
        {
            i = 0;
            while (i < RrConstants.BULLET_TYPE_NUM)
            {
                foe.bulletShape[(i)] = bulletShape[(i)];
                foe.bulletSize[(i)] = bulletSize[(i)];
                i++;
            }
        }

        foe.limiter = limiter;
        foe.ikaType = ikaType;
        foe.cntTotal = 0;
        Foe fe = addFoe(foe, d, spd, color);
        if (!(((fe) != null)))
            return null;
        fe.cmd = FoeCommand.Make(parser, fe);
        fe.spc = RrConstants.BATTERY;
        fe.parser = parser;
        fe.fireCnt = RrRandom.randN(2);
        return fe;
    }

    public static void addFoeActiveBullet(Foe foe, int d, int spd, int color, PatternState state)
    {
        Foe fe = null;
        fe = addFoe(foe, d, spd, color);
        if (!(((fe) != null)))
            return;
        fe.cmd = FoeCommand.Make(-1, fe, state);
        fe.spc = RrConstants.ACTIVE_BULLET;
        if (fe.morphCnt > 0)
            fe.shapeType = 0;
        else
            fe.shapeType = 1;
    }

    public static void addFoeNormalBullet(Foe foe, int d, int spd, int color)
    {
        Foe fe = null;
        if ((foe.morphCnt > 0) && (((!(((foe.morphHalf) != 0))) || ((((foe.fireCnt & 1)) != 0)))))
        {
            fe = addFoe(foe, d, spd, color);
            if (!(((fe) != null)))
                return;
            fe.morphCnt--;
            fe.morphRank = fe.morphRank * (0.77f);
            fe.cmd = FoeCommand.Make(foe.morphParser[(fe.morphCnt & (RrConstants.MORPH_PATTERN_MAX - 1))], fe);
            fe.spc = RrConstants.ACTIVE_BULLET;
            if (fe.morphCnt > 0)
                fe.shapeType = 0;
            else
                fe.shapeType = 1;
            return;
        }

        fe = addFoe(foe, d, spd, color);
        if (!(((fe) != null)))
            return;
        fe.cmd = null;
        fe.spc = RrConstants.BULLET;
        fe.shapeType = 2;
    }

    public static void clearFoeShape(Foe fe, int shape)
    {
        float x = 0;
        float y = 0;
        int d = 0;
        if (fe.spc == RrConstants.BATTERY)
            return;
        x = (float)fe.pos.x / RrConstants.FIELD_SCREEN_RATIO;
        y = -(float)fe.pos.y / RrConstants.FIELD_SCREEN_RATIO;
        d = (fe.d * fe.xReverse) & 1023;
        if (((shape) != 0))
        {
            RrFrag.addShapeFrag(x, y, fe.bulletSize[(fe.shapeType)], d, fe.cnt, fe.bulletShape[(fe.shapeType)], fe.mv.x, fe.mv.y);
        }
        else
        {
            RrFrag.addShapeFrag(x, y, fe.bulletSize[(fe.shapeType)], d, fe.cnt, -1, fe.mv.x, fe.mv.y);
        }
    }

    public static int processSpeedDownBulletsNum = RrConstants.DEFAULT_SPEED_DOWN_BULLETS_NUM;
    public static int nowait = 0;
    public static void moveFoes()
    {
        int i = 0;
        Foe fe = null;
        int foeNum = 0;
        int mx = 0;
        int my = 0;
        Vector bmv = new Vector { };
        Vector sofs = new Vector { };
        int hd = 0;
        int inab = 0;
        int inaa = 0;
        int sd = 0;
        int sdx = 0;
        int sdy = 0;
        Vector bossPos = RrBoss.getBossPos();
        {
            i = 0;
            // TODO(tcs): a for has one variable, one condition and one step
            for (; i < RrConstants.FOE_MAX; i++)
            {
                if (foe[(i)].spc == RrConstants.NOT_EXIST)
                    continue;
                fe = (foe[(i)]);
                if (((fe.cmd) != null))
                {
                    if (fe.spc == RrConstants.BATTERY)
                    {
                        if (fe.cmd.isEnd())
                        {
                            fe.cmd = null;
                            fe.cmd = FoeCommand.Make(fe.parser, fe);
                            if (RrAttract.mode == RrConstants.IKA_MODE)
                            {
                                if ((fe.ikaType == RrConstants.IKA_ALTERNATE) || (fe.ikaType == RrConstants.IKA_ALTERNATE_SHOT))
                                {
                                    fe.color = fe.color ^ (1);
                                }
                            }
                        }
                    }

                    fe.cmd.run();
                    if (fe.spc == RrConstants.NOT_EXIST_TMP)
                    {
                        removeFoeForced(fe);
                        continue;
                    }

                    if (((fe.cntTotal < RrConstants.LIMITER_VANISH_CNT) && (((fe.spc == RrConstants.ACTIVE_BULLET) || (fe.spc == RrConstants.BULLET)))) && (((fe.limiter.on) != 0)))
                    {
                        clearFoeShape(fe, 0);
                        removeFoe(fe);
                        continue;
                    }
                }

                fe.cnt++;
                fe.cntTotal++;
                fe.ppos = new Vector
                {
                    x = fe.pos.x,
                    y = fe.pos.y
                };
                mx = GameMath.integer((((GameMath.signedShift((RrAngles.sctbl[(fe.d)] * fe.spd), 8)) + fe.vel.x) * fe.speedRank));
                my = GameMath.integer(((-(GameMath.signedShift((RrAngles.sctbl[(fe.d + 256)] * fe.spd), 8)) + fe.vel.y) * fe.speedRank));
                fe.mv.x = (mx * fe.xReverse);
                fe.mv.y = my;
                fe.pos.x = fe.pos.x + (fe.mv.x);
                fe.pos.y = fe.pos.y + (my);
                if (fe.spc != RrConstants.BATTERY)
                {
                    if (RrRandom.absN(mx) + RrRandom.absN(my) < RrConstants.SLOW_MOVE)
                    {
                        fe.slowMvCnt++;
                        if (fe.slowMvCnt > RrConstants.SLOW_MOVE_VANISH_CNT)
                        {
                            removeFoe(fe);
                            continue;
                        }
                    }
                    else
                    {
                        fe.slowMvCnt = 0;
                    }
                }

                if ((fe.spc != RrConstants.BATTERY) && (RrCore.status == RrConstants.IN_GAME))
                {
                    bmv = new Vector
                    {
                        x = fe.pos.x,
                        y = fe.pos.y
                    };
                    bmv.x = bmv.x - (fe.ppos.x);
                    bmv.y = bmv.y - (fe.ppos.y);
                    bmv.x = GameMath.signedShift(bmv.x, (2));
                    bmv.y = GameMath.signedShift(bmv.y, (2));
                    inaa = bmv.x * bmv.x + bmv.y * bmv.y;
                    if (inaa > 1)
                    {
                        sofs = new Vector
                        {
                            x = RrShip.ship.pos.x,
                            y = RrShip.ship.pos.y
                        };
                        sofs.x = sofs.x - (fe.ppos.x);
                        sofs.y = sofs.y - (fe.ppos.y);
                        sofs.x = GameMath.signedShift(sofs.x, (2));
                        sofs.y = GameMath.signedShift(sofs.y, (2));
                        inab = bmv.x * sofs.x + bmv.y * sofs.y;
                        if ((inab > 0) && (inab < inaa))
                        {
                            hd = sofs.x * sofs.x + sofs.y * sofs.y - GameMath.integer(GameMath.integer(inab * inab / inaa) / inaa);
                            if ((hd >= 0) && (hd < RrConstants.SHIP_HIT_WIDTH))
                            {
                                RrShip.destroyShip();
                                removeFoe(fe);
                                continue;
                            }
                        }
                    }

                    switch (RrAttract.mode)
                    {
                        case RrConstants.PSY_MODE or RrConstants.IKA_MODE:
                            if ((RrAttract.mode == RrConstants.PSY_MODE) && (RrShip.ship.invCnt <= 0))
                            {
                                sdx = fe.pos.x - RrShip.ship.pos.x;
                                sdy = fe.pos.y - RrShip.ship.pos.y;
                                sd = RrAngles.getDistance(sdx, sdy);
                                if (fe.grzRng > 0)
                                {
                                    fe.grzRng--;
                                }
                                else if (sd < RrShip.ship.grzWdt)
                                {
                                    fe.grzRng = -1;
                                }
                                else if (fe.grzRng == -1)
                                {
                                    RrFrag.addGrazeFrag(RrShip.ship.pos.x, RrShip.ship.pos.y, sdx, sdy);
                                    if (RrShip.ship.rollingCnt > 0)
                                    {
                                        RrShip.ship.grzCnt = RrShip.ship.grzCnt + (RrConstants.GRZ_METER_UP_ROLLING);
                                    }
                                    else
                                    {
                                        RrShip.ship.grzCnt = RrShip.ship.grzCnt + (RrConstants.GRZ_METER_UP);
                                    }

                                    RrShip.ship.grzf = 1;
                                    fe.grzRng = 24;
                                    RrAttract.addScore(50);
                                }
                            }
                            else
                            {
                                sdx = fe.pos.x - RrShip.ship.pos.x;
                                sdy = fe.pos.y - RrShip.ship.pos.y;
                                sd = RrAngles.getDistance(sdx, sdy);
                                if ((sd < RrShip.ship.fldWdt) && (fe.color == RrShip.ship.color))
                                {
                                    RrAttract.addScore(100);
                                    RrShip.ship.absEng++;
                                    removeFoe(fe);
                                    continue;
                                }
                            }

                            break;
                        case RrConstants.GW_MODE:
                            if (RrShip.ship.rfCnt > 0)
                            {
                                sdx = fe.pos.x - RrShip.ship.pos.x;
                                sdy = fe.pos.y - RrShip.ship.pos.y;
                                sd = RrAngles.getDistance(sdx, sdy);
                                if (sd < RrShip.ship.rfWdt)
                                {
                                    RrAttract.addScore(100);
                                    RrShip.ship.reflects = 1;
                                    RrShot.addShot(fe.pos.x, fe.pos.y, bossPos.x - fe.pos.x, bossPos.y - fe.pos.y, 2);
                                    removeFoe(fe);
                                    continue;
                                }
                            }

                            break;
                    }
                }

                if ((((fe.ppos.x < GameMath.integer(-RrConstants.FIELD_WIDTH_8 / 2)) || (fe.ppos.x >= GameMath.integer(RrConstants.FIELD_WIDTH_8 / 2))) || (fe.ppos.y < GameMath.integer(-RrConstants.FIELD_HEIGHT_8 / 2))) || (fe.ppos.y >= GameMath.integer(RrConstants.FIELD_HEIGHT_8 / 2)))
                {
                    removeFoe(fe);
                    continue;
                }

                foeNum++;
            }
        }

        RrCore.interval = RrConstants.INTERVAL_BASE;
        if ((!(((nowait) != 0))) && (foeNum > processSpeedDownBulletsNum))
        {
            RrCore.interval = RrCore.interval + (GameMath.integer((foeNum - processSpeedDownBulletsNum) * RrConstants.INTERVAL_BASE / processSpeedDownBulletsNum));
            if (RrCore.interval > RrConstants.INTERVAL_BASE * 2)
                RrCore.interval = RrConstants.INTERVAL_BASE * 2;
        }
    }

    public static void clearFoes()
    {
        int i = 0;
        Foe fe = null;
        {
            i = 0;
            // TODO(tcs): a for has one variable, one condition and one step
            for (; i < RrConstants.FOE_MAX; i++)
            {
                if (foe[(i)].spc == RrConstants.NOT_EXIST)
                    continue;
                fe = (foe[(i)]);
                clearFoeShape(fe, 0);
                removeFoeForced(fe);
            }
        }
    }

    public static void clearFoesZako()
    {
        int i = 0;
        Foe fe = null;
        {
            i = 0;
            // TODO(tcs): a for has one variable, one condition and one step
            for (; i < RrConstants.FOE_MAX; i++)
            {
                if ((foe[(i)].spc == RrConstants.NOT_EXIST) || (foe[(i)].spc == RrConstants.BATTERY))
                    continue;
                fe = (foe[(i)]);
                clearFoeShape(fe, 0);
                removeFoeForced(fe);
            }
        }
    }

    public static void wipeBullets(Vector pos, int width)
    {
        int i = 0;
        Foe fe = null;
        {
            i = 0;
            // TODO(tcs): a for has one variable, one condition and one step
            for (; i < RrConstants.FOE_MAX; i++)
            {
                if ((foe[(i)].spc == RrConstants.NOT_EXIST) || (foe[(i)].spc == RrConstants.BATTERY))
                    continue;
                fe = (foe[(i)]);
                if (RrVector.vctDist(pos, (fe.pos)) < width)
                {
                    clearFoeShape(fe, 1);
                    RrAttract.addScore(10);
                    removeFoeForced(fe);
                }
            }
        }
    }

    public static void drawBulletsWake(List<float> model, Blend? blend, string key)
    {
        int i = 0;
        Foe fe = null;
        float x = 0;
        float y = 0;
        float sx = 0;
        float sy = 0;
        {
            i = 0;
            // TODO(tcs): a for has one variable, one condition and one step
            for (; i < RrConstants.FOE_MAX; i++)
            {
                if (((foe[(i)].spc == RrConstants.NOT_EXIST) || (foe[(i)].spc == RrConstants.BATTERY)) || (foe[(i)].cnt >= 64))
                    continue;
                fe = (foe[(i)]);
                x = (float)fe.pos.x / RrConstants.FIELD_SCREEN_RATIO;
                y = -(float)fe.pos.y / RrConstants.FIELD_SCREEN_RATIO;
                sx = (float)fe.spos.x / RrConstants.FIELD_SCREEN_RATIO;
                sy = -(float)fe.spos.y / RrConstants.FIELD_SCREEN_RATIO;
                RrScreen.drawLine(model, blend, $"{key}-588-{i}", x, y, 0, sx, sy, 0, 150, 180, 90, (63 - fe.cnt) * 3);
            }
        }
    }

    public static List<List<int>> bulletColor = [
        [
            180,
            100,
            50
        ],
        [
            100,
            100,
            140
        ],
        [
            150,
            100,
            120
        ],
        [
            100,
            120,
            150
        ],
    ];
    public static void drawBullets(List<float> model, Blend? blend, string key)
    {
        int i = 0;
        Foe fe = null;
        float x = 0;
        float y = 0;
        int bc = 0;
        int d = 0;
        int bt = 0;
        {
            i = 0;
            // TODO(tcs): a for has one variable, one condition and one step
            for (; i < RrConstants.FOE_MAX; i++)
            {
                if ((foe[(i)].spc == RrConstants.NOT_EXIST) || (foe[(i)].spc == RrConstants.BATTERY))
                    continue;
                fe = (foe[(i)]);
                x = (float)fe.pos.x / RrConstants.FIELD_SCREEN_RATIO;
                y = -(float)fe.pos.y / RrConstants.FIELD_SCREEN_RATIO;
                d = 1023 - RrAngles.getDeg(fe.pos.x - fe.ppos.x, fe.pos.y - fe.ppos.y);
                bt = fe.shapeType;
                if (RrAttract.mode == RrConstants.IKA_MODE)
                {
                    RrScreen.drawShapeIka(model, blend, $"{key}-646-{i}", x, y, fe.bulletSize[(bt)], d, fe.cnt & 1, fe.bulletShape[(bt)], fe.color);
                }
                else
                {
                    bc = fe.color % RrConstants.BULLET_COLOR_NUM;
                    RrScreen.drawShape(model, blend, $"{key}-914-{i}", x, y, fe.bulletSize[(bt)], d, fe.cnt, fe.bulletShape[(bt)], bulletColor[(bc)][(0)], bulletColor[(bc)][(1)], bulletColor[(bc)][(2)]);
                }
            }
        }
    }
}
