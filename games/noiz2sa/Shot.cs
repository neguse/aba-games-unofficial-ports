// Copyright 2002 Kenta Cho. All rights reserved.

static class NrShot
{
    public static List<Shot> shot = Make(NrConstants.SHOT_MAX, () => new Shot { });
    public static void initShots()
    {
        for (int i = 0; i < NrConstants.SHOT_MAX; i++)
        {
            shot[(i)].cnt = NrConstants.NOT_EXIST;
        }
    }

    public static int shotIdx = NrConstants.SHOT_MAX;
    public static void addShot(Vector pos)
    {
        int i = 0;
        while (i < NrConstants.SHOT_MAX)
        {
            shotIdx--;
            if (shotIdx < 0)
                shotIdx = NrConstants.SHOT_MAX - 1;
            if (shot[(i)].cnt == NrConstants.NOT_EXIST)
                break;
            i++;
        }

        if (i >= NrConstants.SHOT_MAX)
            return;
        shot[(i)].pos = new Vector
        {
            x = (pos).x,
            y = (pos).y
        };
        shot[(i)].cnt = 0;
        NrSound.playChunk(0);
    }

    public static void moveShots()
    {
        for (int i = 0; i < NrConstants.SHOT_MAX; i++)
        {
            if (shot[(i)].cnt == NrConstants.NOT_EXIST)
                continue;
            var st = shot[(i)];
            st.pos.y = st.pos.y - (NrConstants.SHOT_SPEED);
            st.cnt++;
            if (st.pos.y < 0)
            {
                st.cnt = NrConstants.NOT_EXIST;
                continue;
            }
        }
    }

    public static void drawShots()
    {
        int x = 0;
        int y = 0;
        int d = 0;
        for (int i = 0; i < NrConstants.SHOT_MAX; i++)
        {
            if (shot[(i)].cnt == NrConstants.NOT_EXIST)
                continue;
            var st = shot[(i)];
            x = GameMath.signedShift((st.pos.x / NrConstants.SCAN_WIDTH * NrConstants.LAYER_WIDTH), 8);
            y = GameMath.signedShift((st.pos.y / NrConstants.SCAN_HEIGHT * NrConstants.LAYER_HEIGHT), 8);
            d = (st.cnt * 16) & (NrConstants.DIV / 8 - 1);
            NrScreen.drawBox(x + (GameMath.signedShift((NrAngles.sctbl[(d)] * NrConstants.SHOT_WIDTH), 8)), y, NrConstants.SHOT_WIDTH, NrConstants.SHOT_HEIGHT, 16 * 7 - 8, 16 * 7 - 1, NrScreen.buf);
            NrScreen.drawBox(x - (GameMath.signedShift((NrAngles.sctbl[(d)] * NrConstants.SHOT_WIDTH), 8)), y, NrConstants.SHOT_WIDTH, NrConstants.SHOT_HEIGHT, 16 * 7 - 8, 16 * 7 - 1, NrScreen.buf);
        }
    }
}
