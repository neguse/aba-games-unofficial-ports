// Copyright 2002-2003 Kenta Cho. All rights reserved.

static class NrAngles
{
    public static List<int> tantbl = Make(NrConstants.TAN_TABLE_SIZE + 2, () => 0);
    public static List<int> sctbl = Make(NrConstants.SC_TABLE_SIZE + GameMath.integer(NrConstants.SC_TABLE_SIZE / 4), () => 0);
    public static int getDeg(int x, int y)
    {
        int tx = 0;
        int ty = 0;
        int f = 0;
        int od = 0;
        int tn = 0;
        if ((x == 0) && (y == 0))
        {
            return (512);
        }

        if (x < 0)
        {
            tx = -x;
            if (y < 0)
            {
                ty = -y;
                if (tx > ty)
                {
                    f = 1;
                    od = GameMath.integer(NrConstants.DIV * 3 / 4);
                    tn = GameMath.integer(ty * NrConstants.TAN_TABLE_SIZE / tx);
                }
                else
                {
                    f = -1;
                    od = NrConstants.DIV;
                    tn = GameMath.integer(tx * NrConstants.TAN_TABLE_SIZE / ty);
                }
            }
            else
            {
                ty = y;
                if (tx > ty)
                {
                    f = -1;
                    od = GameMath.integer(NrConstants.DIV * 3 / 4);
                    tn = GameMath.integer(ty * NrConstants.TAN_TABLE_SIZE / tx);
                }
                else
                {
                    f = 1;
                    od = GameMath.integer(NrConstants.DIV / 2);
                    tn = GameMath.integer(tx * NrConstants.TAN_TABLE_SIZE / ty);
                }
            }
        }
        else
        {
            tx = x;
            if (y < 0)
            {
                ty = -y;
                if (tx > ty)
                {
                    f = -1;
                    od = GameMath.integer(NrConstants.DIV / 4);
                    tn = GameMath.integer(ty * NrConstants.TAN_TABLE_SIZE / tx);
                }
                else
                {
                    f = 1;
                    od = 0;
                    tn = GameMath.integer(tx * NrConstants.TAN_TABLE_SIZE / ty);
                }
            }
            else
            {
                ty = y;
                if (tx > ty)
                {
                    f = 1;
                    od = GameMath.integer(NrConstants.DIV / 4);
                    tn = GameMath.integer(ty * NrConstants.TAN_TABLE_SIZE / tx);
                }
                else
                {
                    f = -1;
                    od = GameMath.integer(NrConstants.DIV / 2);
                    tn = GameMath.integer(tx * NrConstants.TAN_TABLE_SIZE / ty);
                }
            }
        }

        return ((od + tantbl[(tn)] * f) & (NrConstants.DIV - 1));
    }

    public static int getDistance(int x, int y)
    {
        if (x < 0)
            x = -x;
        if (y < 0)
            y = -y;
        if (x > y)
        {
            return x + (GameMath.signedShift(y, 1));
        }
        else
        {
            return y + (GameMath.signedShift(x, 1));
        }
    }

    public static float getDistanceFloat(float x, float y)
    {
        if (x < 0)
            x = -x;
        if (y < 0)
            y = -y;
        if (x > y)
        {
            return x + (y / 2);
        }
        else
        {
            return y + (x / 2);
        }
    }
}
