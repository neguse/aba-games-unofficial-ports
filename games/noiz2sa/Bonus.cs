// Copyright 2002 Kenta Cho. All rights reserved.

static class NrBonus
{
    public static List<Bonus> bonus = Make(NrConstants.BONUS_MAX, () => new Bonus { });
    public static int bonusScore = 0;
    public static void resetBonusScore()
    {
        bonusScore = 10;
        NrAttract.showScore();
    }

    public static void getBonus()
    {
        NrAttract.addScore(bonusScore);
        if (bonusScore < 1000)
            bonusScore = bonusScore + (10);
    }

    public static void missBonus()
    {
        bonusScore = bonusScore / (20);
        bonusScore = bonusScore * (10);
        if (bonusScore < 10)
            bonusScore = 10;
        NrAttract.showScore();
    }

    public static void initBonuses()
    {
        for (int i = 0; i < NrConstants.BONUS_MAX; i++)
        {
            bonus[(i)].cnt = NrConstants.NOT_EXIST;
        }

        resetBonusScore();
    }

    public static int bonusIdx = NrConstants.BONUS_MAX;
    public static void addBonus(Vector pos, Vector vel)
    {
        int i = 0;
        while (i < NrConstants.BONUS_MAX)
        {
            bonusIdx--;
            if (bonusIdx < 0)
                bonusIdx = NrConstants.BONUS_MAX - 1;
            if (bonus[(i)].cnt == NrConstants.NOT_EXIST)
                break;
            i++;
        }

        if (i >= NrConstants.BONUS_MAX)
            return;
        bonus[(i)].pos = new Vector
        {
            x = (pos).x,
            y = (pos).y
        };
        bonus[(i)].vel = new Vector
        {
            x = (vel).x,
            y = (vel).y
        };
        bonus[(i)].cnt = 0;
        bonus[(i)].down = 1;
    }

    public static void moveBonuses()
    {
        int d = 0;
        for (int i = 0; i < NrConstants.BONUS_MAX; i++)
        {
            if (bonus[(i)].cnt == NrConstants.NOT_EXIST)
                continue;
            var bn = bonus[(i)];
            bn.pos.x = bn.pos.x + (bn.vel.x);
            bn.pos.y = bn.pos.y + (bn.vel.y);
            bn.vel.x = bn.vel.x - (GameMath.signedShift(bn.vel.x, 6));
            if (bn.pos.x < NrConstants.SCAN_WIDTH_8 / 8)
            {
                bn.pos.x = NrConstants.SCAN_WIDTH_8 / 8;
                if (bn.vel.x < 0)
                    bn.vel.x = -bn.vel.x;
            }
            else if (bn.pos.x > NrConstants.SCAN_WIDTH_8 / 8 * 7)
            {
                bn.pos.x = NrConstants.SCAN_WIDTH_8 / 8 * 7;
                if (bn.vel.x > 0)
                    bn.vel.x = -bn.vel.x;
            }

            if (((bn.down) != 0))
            {
                bn.vel.y = bn.vel.y + (GameMath.signedShift((NrConstants.BONUS_SPEED - bn.vel.y), 6));
                if (bn.pos.y > NrConstants.SCAN_HEIGHT_8)
                {
                    bn.down = 0;
                    bn.pos.y = NrConstants.SCAN_HEIGHT_8;
                    bn.vel.y = -bn.vel.y;
                }
            }
            else
            {
                bn.vel.y = bn.vel.y + (GameMath.signedShift((-NrConstants.BONUS_SPEED - bn.vel.y), 6));
                if (bn.pos.y < 0)
                {
                    missBonus();
                    bn.cnt = NrConstants.NOT_EXIST;
                    continue;
                }
            }

            d = NrVector.vctDist((NrShip.ship.pos), (bn.pos));
            if (d < NrConstants.BONUS_ACQUIRE_WIDTH)
            {
                getBonus();
                NrSound.playChunk(5);
                bn.cnt = NrConstants.NOT_EXIST;
                continue;
            }
            else if (d < NrConstants.BONUS_INHALE_WIDTH)
            {
                bn.vel.x = bn.vel.x + (GameMath.signedShift((NrShip.ship.pos.x - bn.pos.x) * (NrConstants.BONUS_INHALE_WIDTH - d), 20));
                bn.vel.y = bn.vel.y + (GameMath.signedShift((NrShip.ship.pos.y - bn.pos.y) * (NrConstants.BONUS_INHALE_WIDTH - d), 20));
            }

            bn.cnt++;
        }
    }

    public static void drawBonuses()
    {
        int x = 0;
        int y = 0;
        int ox = 0;
        int oy = 0;
        int d = 0;
        for (int i = 0; i < NrConstants.BONUS_MAX; i++)
        {
            if (bonus[(i)].cnt == NrConstants.NOT_EXIST)
                continue;
            var bn = bonus[(i)];
            d = (bn.cnt * 8) & (NrConstants.DIV - 1);
            x = GameMath.signedShift((bn.pos.x / NrConstants.SCAN_WIDTH * NrConstants.LAYER_WIDTH), 8);
            y = GameMath.signedShift((bn.pos.y / NrConstants.SCAN_HEIGHT * NrConstants.LAYER_HEIGHT), 8);
            ox = GameMath.signedShift(NrAngles.sctbl[(d)], 5);
            oy = GameMath.signedShift(NrAngles.sctbl[(d + NrConstants.DIV / 4)], 5);
            NrScreen.drawBox(x + ox, y + oy, NrConstants.BONUS_DRAW_WIDTH, NrConstants.BONUS_DRAW_WIDTH, NrConstants.BONUS_COLOR_1, NrConstants.BONUS_COLOR_2, NrScreen.l1buf);
            NrScreen.drawBox(x - ox, y - oy, NrConstants.BONUS_DRAW_WIDTH, NrConstants.BONUS_DRAW_WIDTH, NrConstants.BONUS_COLOR_1, NrConstants.BONUS_COLOR_2, NrScreen.l1buf);
            NrScreen.drawBox(x + oy, y - ox, NrConstants.BONUS_DRAW_WIDTH, NrConstants.BONUS_DRAW_WIDTH, NrConstants.BONUS_COLOR_1, NrConstants.BONUS_COLOR_2, NrScreen.l1buf);
            NrScreen.drawBox(x - oy, y + ox, NrConstants.BONUS_DRAW_WIDTH, NrConstants.BONUS_DRAW_WIDTH, NrConstants.BONUS_COLOR_1, NrConstants.BONUS_COLOR_2, NrScreen.l1buf);
        }
    }
}
