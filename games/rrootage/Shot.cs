// Copyright 2002-2003 Kenta Cho. All rights reserved.
using Lub;

static class RrShot
{
    public static List<Shot> shot = Make(RrConstants.SHOT_MAX, () => new Shot { });
    public static void initShots()
    {
        int i = 0;
        {
            i = 0;
            while (i < RrConstants.SHOT_MAX)
            {
                shot[(i)].cnt = -1;
                i++;
            }
        }
    }

    public static int shotIdx = RrConstants.SHOT_MAX;
    public static void addShot(int x, int y, int ox, int oy, int color)
    {
        int i = 0;
        int d = 0;
        int ds = 0;
        Shot st = null;
        {
            i = 0;
            while (i < RrConstants.SHOT_MAX)
            {
                shotIdx--;
                if (shotIdx < 0)
                    shotIdx = RrConstants.SHOT_MAX - 1;
                if (shot[(shotIdx)].cnt < 0)
                    break;
                i++;
            }
        }

        if (i >= RrConstants.SHOT_MAX)
            return;
        st = (shot[(shotIdx)]);
        st.x = (float)x / RrConstants.FIELD_SCREEN_RATIO;
        st.y = -(float)y / RrConstants.FIELD_SCREEN_RATIO;
        d = RrAngles.getDeg(-ox, oy);
        ds = RrAngles.getDistance(ox, oy);
        st.mx = -(float)RrAngles.sctbl[(d)] * RrConstants.SHOT_SPEED / (RrConstants.FIELD_SCREEN_RATIO * 256);
        st.my = (float)RrAngles.sctbl[(d + 256)] * RrConstants.SHOT_SPEED / (RrConstants.FIELD_SCREEN_RATIO * 256);
        st.d = (float)d * 360 / 1024;
        st.color = color;
        st.cnt = GameMath.integer(ds / RrConstants.SHOT_SPEED);
        st.width = 0.07f;
        st.height = 0.1f;
    }

    public static void moveShots()
    {
        int i = 0;
        Shot st = null;
        if ((RrAttract.mode != RrConstants.IKA_MODE) && (RrAttract.mode != RrConstants.GW_MODE))
            return;
        {
            i = 0;
            // TODO(tcs): a for has one variable, one condition and one step
            for (; i < RrConstants.SHOT_MAX; i++)
            {
                if (shot[(i)].cnt < 0)
                    continue;
                st = (shot[(i)]);
                st.x = st.x + (st.mx / 2);
                st.y = st.y + (st.my / 2);
                st.height = st.height + (RrConstants.SHOT_HEIHGT_SPEED / 2);
                st.cnt--;
                if (st.cnt < 0)
                {
                    switch (RrAttract.mode)
                    {
                        case RrConstants.IKA_MODE:
                            RrBoss.damageBoss(64);
                            break;
                        case RrConstants.GW_MODE:
                            RrBoss.damageBoss(30);
                            break;
                    }
                }
            }
        }
    }

    public static void drawShots(List<float> model, Blend? blend, string key)
    {
        int i = 0;
        Shot st = null;
        if ((RrAttract.mode != RrConstants.IKA_MODE) && (RrAttract.mode != RrConstants.GW_MODE))
            return;
        {
            i = 0;
            // TODO(tcs): a for has one variable, one condition and one step
            for (; i < RrConstants.SHOT_MAX; i++)
            {
                if (shot[(i)].cnt < 0)
                    continue;
                st = (shot[(i)]);
                RrScreen.drawShot(model, blend, $"{key}-317-{i}", st.x, st.y, st.d, st.color, st.width, st.height);
            }
        }
    }
}
