// Copyright 2002 Kenta Cho. All rights reserved.

static class NrFoe
{
    public static List<Foe> foe = Make(NrConstants.FOE_MAX, () => new Foe { });
    public static int foeCnt = 0;
    public static List<int> enNum = Make(NrConstants.FOE_TYPE_MAX, () => 0);
    public static void removeFoeForcedNoDeleteCmd(Foe fe)
    {
        if (fe.spc == NrConstants.FOE)
        {
            foeCnt--;
            enNum[(fe.type)]--;
        }

        fe.spc = NrConstants.NOT_EXIST;
    }

    public static void removeFoeForced(Foe fe)
    {
        removeFoeForcedNoDeleteCmd(fe);
        if (((fe.cmd) != null))
        {
            fe.cmd = null;
        }
    }

    public static void removeFoe(Foe fe)
    {
        if (fe.type == NrConstants.BOSS_TYPE)
            return;
        removeFoeForcedNoDeleteCmd(fe);
    }

    public static void initFoes()
    {
        int j = 0;
        for (int i = 0; i < NrConstants.FOE_MAX; i++)
        {
            removeFoeForced((foe[(i)]));
        }

        foeCnt = 0;
        for (int i = 0; i < NrConstants.FOE_TYPE_MAX; i++)
        {
            enNum[(i)] = 0;
        }
    }

    public static void closeFoes()
    {
        int j = 0;
        for (int i = 0; i < NrConstants.FOE_MAX; i++)
        {
            if (((foe[(i)].cmd) != null))
                foe[(i)].cmd = null;
        }
    }

    public static int foeIdx = NrConstants.FOE_MAX;
    public static Foe getNextFoe()
    {
        int i = 0;
        while (i < NrConstants.FOE_MAX)
        {
            foeIdx--;
            if (foeIdx < 0)
                foeIdx = NrConstants.FOE_MAX - 1;
            if (foe[(i)].spc == NrConstants.NOT_EXIST)
                break;
            i++;
        }

        if (i >= NrConstants.FOE_MAX)
            return null;
        return (foe[(i)]);
    }

    public static Foe addFoe(int x, int y, float rank, int d, int spd, int type, int shield, int parser)
    {
        int i = 0;
        Foe fe = getNextFoe();
        if (((!(((fe) != null)))))
            return null;
        fe.parser = parser;
        fe.cmd = FoeCommand.Make(parser, fe);
        fe.pos.x = x;
        fe.pos.y = y;
        {
            fe.ppos = new Vector
            {
                x = (fe.pos).x,
                y = (fe.pos).y
            };
            fe.spos = new Vector
            {
                x = (fe.ppos).x,
                y = (fe.ppos).y
            };
        }

        fe.vel.y = 0;
        fe.vel.x = fe.vel.y;

        fe.rank = rank;
        fe.d = d;
        fe.spd = spd;
        fe.spc = NrConstants.FOE;
        fe.type = type;
        fe.shield = shield;
        fe.cnt = 0;
        fe.color = 0;
        fe.hit = 0;
        foeCnt++;
        enNum[(type)]++;
        return fe;
    }

    public static Foe addFoeBossActiveBullet(int x, int y, float rank, int d, int spd, int parser)
    {
        Foe fe = addFoe(x, y, rank, d, spd, NrConstants.BOSS_TYPE, 0, parser);
        if (((!(((fe) != null)))))
            return null;
        foeCnt--;
        enNum[(NrConstants.BOSS_TYPE)]--;
        fe.spc = NrConstants.BOSS_ACTIVE_BULLET;
        return fe;
    }

    public static void addFoeActiveBullet(Vector pos, float rank, int d, int spd, int color, PatternState state)
    {
        Foe fe = getNextFoe();
        if (((!(((fe) != null)))))
            return;
        fe.cmd = FoeCommand.Make(-1, fe, state);
        {
            fe.pos = new Vector
            {
                x = (pos).x,
                y = (pos).y
            };
            fe.ppos = new Vector
            {
                x = (fe.pos).x,
                y = (fe.pos).y
            };
            fe.spos = new Vector
            {
                x = (fe.ppos).x,
                y = (fe.ppos).y
            };
        }

        fe.vel.y = 0;
        fe.vel.x = fe.vel.y;

        fe.rank = rank;
        fe.d = d;
        fe.spd = spd;
        fe.spc = NrConstants.ACTIVE_BULLET;
        fe.type = 0;
        fe.cnt = 0;
        fe.color = color;
    }

    public static void addFoeNormalBullet(Vector pos, float rank, int d, int spd, int color)
    {
        Foe fe = getNextFoe();
        if (((!(((fe) != null)))))
            return;
        fe.cmd = null;
        {
            fe.pos = new Vector
            {
                x = (pos).x,
                y = (pos).y
            };
            fe.ppos = new Vector
            {
                x = (fe.pos).x,
                y = (fe.pos).y
            };
            fe.spos = new Vector
            {
                x = (fe.ppos).x,
                y = (fe.ppos).y
            };
        }

        fe.vel.y = 0;
        fe.vel.x = fe.vel.y;

        fe.rank = rank;
        fe.d = d;
        fe.spd = spd;
        fe.spc = NrConstants.BULLET;
        fe.type = 0;
        fe.cnt = 0;
        fe.color = color;
    }

    public static void wipeBullets(Vector pos, int width)
    {
        for (int i = 0; i < NrConstants.FOE_MAX; i++)
        {
            if ((foe[(i)].spc != NrConstants.ACTIVE_BULLET) && (foe[(i)].spc != NrConstants.BULLET))
                continue;
            var fe = foe[(i)];
            if (NrVector.vctDist(pos, (fe.pos)) < width)
            {
                NrBonus.addBonus((fe.pos), (fe.mv));
                removeFoeForced(fe);
            }
        }
    }

    public static List<int> foeSize = [
        30,
        40,
        56,
        96
    ];
    public static List<int> foeScanSize = [
        foeSize[(0)] * 256 * NrConstants.SCAN_WIDTH / NrConstants.LAYER_WIDTH / 4 * 3,
        foeSize[(1)] * 256 * NrConstants.SCAN_WIDTH / NrConstants.LAYER_WIDTH / 4 * 3,
        foeSize[(2)] * 256 * NrConstants.SCAN_WIDTH / NrConstants.LAYER_WIDTH / 4 * 3,
        foeSize[(3)] * 256 * NrConstants.SCAN_WIDTH / NrConstants.LAYER_WIDTH / 4 * 3,
    ];
    public static List<int> enemyScore = [
        500,
        1000,
        5000,
        50000
    ];
    public static int processSpeedDownBulletsNum = NrConstants.DEFAULT_SPEED_DOWN_BULLETS_NUM;
    public static int nowait = 0;
    public static void moveFoes()
    {
        int foeNum = 0;
        int mx = 0;
        int my = 0;
        int wl = 0;
        Vector bmv = new Vector { };
        Vector sofs = new Vector { };
        float ht = 0;
        float hd = 0;
        float inab = 0;
        float inaa = 0;
        for (int i = 0; i < NrConstants.FOE_MAX; i++)
        {
            if (foe[(i)].spc == NrConstants.NOT_EXIST)
                continue;
            var fe = foe[(i)];
            if (((fe.cmd) != null))
            {
                if (fe.type == NrConstants.BOSS_TYPE)
                {
                    if (fe.cmd.isEnd())
                    {
                        fe.cmd = null;
                        fe.cmd = FoeCommand.Make(fe.parser, fe);
                    }
                }

                fe.cmd.run();
                if (fe.spc == NrConstants.NOT_EXIST)
                {
                    if (((fe.cmd) != null))
                    {
                        fe.cmd = null;
                        fe.cmd = null;
                    }

                    continue;
                }
            }

            mx = (GameMath.signedShift((NrAngles.sctbl[(fe.d)] * fe.spd), 8)) + fe.vel.x;
            my = -(GameMath.signedShift((NrAngles.sctbl[(fe.d + 256)] * fe.spd), 8)) + fe.vel.y;
            fe.pos.x = fe.pos.x + (mx);
            fe.pos.y = fe.pos.y + (my);
            fe.mv.x = mx;
            fe.mv.y = my;
            wl = 2;
            if (fe.cnt < 4)
                wl = 0;
            else if (fe.cnt < 8)
                wl = 1;
            fe.ppos.x = fe.pos.x - (mx << wl);
            fe.ppos.y = fe.pos.y - (my << wl);
            fe.cnt++;
            if (fe.spc == NrConstants.FOE)
            {
                fe.hit = 0;
                for (int j = 0; j < NrConstants.SHOT_MAX; j++)
                {
                    if (NrShot.shot[(j)].cnt != NrConstants.NOT_EXIST)
                    {
                        if ((NrRandom.absN(fe.pos.x - NrShot.shot[(j)].pos.x) < foeScanSize[(fe.type)]) && (NrRandom.absN(fe.pos.y - NrShot.shot[(j)].pos.y) < foeScanSize[(fe.type)] + NrConstants.SHOT_SCAN_HEIGHT))
                        {
                            NrShot.shot[(j)].cnt = NrConstants.NOT_EXIST;
                            fe.shield--;
                            fe.hit = 1;
                            NrFrag.addShotFrag(NrShot.shot[(j)].pos);
                            if (fe.shield <= 0)
                            {
                                NrAttract.addScore(enemyScore[(fe.type)]);
                                wipeBullets((fe.pos), NrConstants.BULLET_WIPE_WIDTH * (fe.type + 1));
                                NrFrag.addEnemyFrag((fe.pos), mx, my, fe.type);
                                if (fe.type == NrConstants.BOSS_TYPE)
                                {
                                    NrBarrage.bossDestroied();
                                    NrSound.playChunk(3);
                                }
                                else
                                {
                                    NrSound.playChunk(2);
                                }

                                removeFoeForced(fe);
                                continue;
                            }

                            NrSound.playChunk(1);
                        }
                    }
                }
            }
            else
            {
                bmv = new Vector
                {
                    x = (fe.pos).x,
                    y = (fe.pos).y
                };
                NrVector.vctSub(bmv, (fe.ppos));
                inaa = NrVector.vctInnerProduct(bmv, bmv);
                if (inaa > 1.0f)
                {
                    sofs = new Vector
                    {
                        x = (NrShip.ship.pos).x,
                        y = (NrShip.ship.pos).y
                    };
                    NrVector.vctSub(sofs, (fe.ppos));
                    inab = NrVector.vctInnerProduct(bmv, sofs);
                    ht = inab / inaa;
                    if ((ht > 0.0f) && (ht < 1.0f))
                    {
                        hd = NrVector.vctInnerProduct(sofs, sofs) - inab * inab / inaa / inaa;
                        if ((hd >= 0) && (hd < NrConstants.SHIP_HIT_WIDTH))
                        {
                            NrShip.destroyShip();
                        }
                    }
                }
            }

            if ((((fe.ppos.x < 0) || (fe.ppos.x >= NrConstants.SCAN_WIDTH_8)) || (fe.ppos.y < 0)) || (fe.ppos.y >= NrConstants.SCAN_HEIGHT_8))
            {
                removeFoeForced(fe);
                continue;
            }

            foeNum++;
        }

        NrCore.interval = NrConstants.INTERVAL_BASE;
        if (((((((((!(((NrBarrage.insane) != 0))))) && (((!(((nowait) != 0)))))))) && (foeNum > processSpeedDownBulletsNum))))
        {
            NrCore.interval = NrCore.interval + ((foeNum - processSpeedDownBulletsNum) * NrConstants.INTERVAL_BASE / processSpeedDownBulletsNum);
            if (NrCore.interval > NrConstants.INTERVAL_BASE * 2)
                NrCore.interval = NrConstants.INTERVAL_BASE * 2;
        }
    }

    public static void clearFoes()
    {
        for (int i = 0; i < NrConstants.FOE_MAX; i++)
        {
            if (foe[(i)].spc == NrConstants.NOT_EXIST)
                continue;
            var fe = foe[(i)];
            NrFrag.addClearFrag((fe.pos), (fe.mv));
            removeFoeForced(fe);
        }
    }

    public static void clearFoesZako()
    {
        for (int i = 0; i < NrConstants.FOE_MAX; i++)
        {
            if (((foe[(i)].spc == NrConstants.NOT_EXIST) || (foe[(i)].type == NrConstants.BOSS_TYPE)) || (foe[(i)].spc == NrConstants.BOSS_ACTIVE_BULLET))
                continue;
            var fe = foe[(i)];
            NrFrag.addClearFrag((fe.pos), (fe.mv));
            removeFoeForced(fe);
        }
    }

    public static void drawBulletsWake()
    {
        int x = 0;
        int y = 0;
        int sx = 0;
        int sy = 0;
        for (int i = 0; i < NrConstants.FOE_MAX; i++)
        {
            if (((foe[(i)].spc == NrConstants.NOT_EXIST) || (foe[(i)].spc == NrConstants.FOE)) || (foe[(i)].cnt >= 64))
                continue;
            var fe = foe[(i)];
            x = GameMath.signedShift((fe.pos.x / NrConstants.SCAN_WIDTH * NrConstants.LAYER_WIDTH), 8);
            y = GameMath.signedShift((fe.pos.y / NrConstants.SCAN_HEIGHT * NrConstants.LAYER_HEIGHT), 8);
            sx = GameMath.signedShift((fe.spos.x / NrConstants.SCAN_WIDTH * NrConstants.LAYER_WIDTH), 8);
            sy = GameMath.signedShift((fe.spos.y / NrConstants.SCAN_HEIGHT * NrConstants.LAYER_HEIGHT), 8);
            NrScreen.drawLine(x, y, sx, sy, 13 - fe.cnt / 5, 1, NrScreen.l1buf);
        }
    }

    public static List<List<int>> foeColor = [
        [
            16 * 4 - 1,
            16 * 10 - 7
        ],
        [
            16 * 2 - 1,
            16 * 8 - 7
        ],
        [
            16 * 6 - 1,
            16 * 12 - 7
        ],
        [
            16 * 1 - 11,
            16 * 1 - 4
        ]
    ];
    public static void drawFoes()
    {
        int x = 0;
        int y = 0;
        int px = 0;
        int py = 0;
        int sz = 0;
        int cl1 = 0;
        int cl2 = 0;
        int d = 0;
        int md = 0;
        int di = 0;
        for (int i = 0; i < NrConstants.FOE_MAX; i++)
        {
            if (foe[(i)].spc != NrConstants.FOE)
                continue;
            var fe = foe[(i)];
            x = GameMath.signedShift((fe.pos.x / NrConstants.SCAN_WIDTH * NrConstants.LAYER_WIDTH), 8);
            y = GameMath.signedShift((fe.pos.y / NrConstants.SCAN_HEIGHT * NrConstants.LAYER_HEIGHT), 8);
            if (fe.cnt < 16)
            {
                sz = GameMath.signedShift((foeSize[(fe.type)] * fe.cnt), 4);
            }
            else
            {
                sz = foeSize[(fe.type)];
            }

            cl1 = foeColor[(fe.type)][(0)];
            cl2 = foeColor[(fe.type)][(1)];
            if (((fe.hit) != 0))
            {
                cl1 = NrConstants.FOE_HIT_COLOR;
            }

            NrScreen.drawBox(x, y, sz, sz, cl1, cl2, NrScreen.l1buf);
            d = (fe.cnt * 8) << 4;
            md = (NrConstants.DIV << 4) / fe.shield;
            sz = sz / (3);
            for (int j = 0; j < fe.shield; j++)
            {
                di = (GameMath.signedShift(d, 4)) & (NrConstants.DIV - 1);
                NrScreen.drawBox(x + (GameMath.signedShift((NrAngles.sctbl[(di)] * sz), 7)), y + (GameMath.signedShift((NrAngles.sctbl[(di + NrConstants.DIV / 4)] * sz), 7)), sz, sz, cl1, cl2, NrScreen.l1buf);
                d = d + (md);
            }
        }
    }

    public static List<List<int>> bulletColor = [
        [
            16 * 14 - 1,
            16 * 2 - 1
        ],
        [
            16 * 16 - 1,
            16 * 4 - 1
        ],
        [
            16 * 12 - 1,
            16 * 6 - 1
        ],
    ];
    public static void drawBullets()
    {
        int x = 0;
        int y = 0;
        int px = 0;
        int py = 0;
        int bc = 0;
        for (int i = 0; i < NrConstants.FOE_MAX; i++)
        {
            if ((foe[(i)].spc == NrConstants.NOT_EXIST) || (foe[(i)].spc == NrConstants.FOE))
                continue;
            var fe = foe[(i)];
            x = GameMath.signedShift((fe.pos.x / NrConstants.SCAN_WIDTH * NrConstants.LAYER_WIDTH), 8);
            y = GameMath.signedShift((fe.pos.y / NrConstants.SCAN_HEIGHT * NrConstants.LAYER_HEIGHT), 8);
            px = GameMath.signedShift((fe.ppos.x / NrConstants.SCAN_WIDTH * NrConstants.LAYER_WIDTH), 8);
            py = GameMath.signedShift((fe.ppos.y / NrConstants.SCAN_HEIGHT * NrConstants.LAYER_HEIGHT), 8);
            bc = fe.color % NrConstants.BULLET_COLOR_NUM;
            NrScreen.drawThickLine(x, y, px, py, bulletColor[(bc)][(0)], bulletColor[(bc)][(1)], NrConstants.BULLET_WIDTH);
        }
    }
}
