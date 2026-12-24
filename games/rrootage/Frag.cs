// Copyright 2002-2003 Kenta Cho. All rights reserved.
using Lub;

static class RrFrag
{
    public static List<Frag> frag = Make(RrConstants.FRAG_MAX, () => new Frag { });
    public static int fragIdx = 0;
    public static void initFrags()
    {
        int i = 0;
        {
            i = 0;
            while (i < RrConstants.FRAG_MAX)
            {
                frag[(i)].cnt = 0;
                i++;
            }
        }

        fragIdx = RrConstants.FRAG_MAX;
    }

    public static List<List<int>> fragColors = [
        [
            100,
            255,
            100
        ],
        [
            240,
            240,
            240
        ],
        [
            240,
            240,
            120
        ],
        [
            255,
            255,
            255
        ],
        [
            128,
            128,
            128
        ],
        [
            255,
            255,
            255
        ],
        [
            100,
            100,
            255
        ],
        [
            220,
            220,
            200
        ],
    ];
    public static void addLineFrag(int x, int y, int z, int mx, int my, int mz, int width, int d1, int cp, int cnt)
    {
        int i = 0;
        Frag fr = null;
        {
            i = 0;
            while (i < RrConstants.FRAG_MAX)
            {
                fragIdx--;
                if (fragIdx < 0)
                    fragIdx = RrConstants.FRAG_MAX - 1;
                if (frag[(fragIdx)].cnt <= 0)
                    break;
                i++;
            }
        }

        if (i >= RrConstants.FRAG_MAX)
            return;
        fr = (frag[(fragIdx)]);
        fr.x = x / RrConstants.FIELD_SCREEN_RATIO;
        fr.y = y / RrConstants.FIELD_SCREEN_RATIO;
        fr.z = z / RrConstants.FIELD_SCREEN_RATIO;
        fr.mx = mx / RrConstants.FIELD_SCREEN_RATIO;
        fr.my = my / RrConstants.FIELD_SCREEN_RATIO;
        fr.mz = mz / RrConstants.FIELD_SCREEN_RATIO;
        fr.width = width / RrConstants.FIELD_SCREEN_RATIO;
        fr.d1 = d1;
        fr.d2 = 0;
        fr.md1 = RrRandom.randNS(32);
        fr.md2 = RrRandom.randNS(32);
        {
            i = 0;
            while (i < RrConstants.FRAG_COLOR_NUM)
            {
                fr.r[(i)] = fragColors[(cp + i)][(0)];
                fr.g[(i)] = fragColors[(cp + i)][(1)];
                fr.b[(i)] = fragColors[(cp + i)][(2)];
                i++;
            }
        }

        fr.cnt = cnt;
    }

    public static void addLineFragFloat(float x, float y, float z, int mx, int my, int mz, float width, int d1, int cp, int cnt)
    {
        int i = 0;
        Frag fr = null;
        {
            i = 0;
            while (i < RrConstants.FRAG_MAX)
            {
                fragIdx--;
                if (fragIdx < 0)
                    fragIdx = RrConstants.FRAG_MAX - 1;
                if (frag[(fragIdx)].cnt <= 0)
                    break;
                i++;
            }
        }

        if (i >= RrConstants.FRAG_MAX)
            return;
        fr = (frag[(fragIdx)]);
        fr.x = x;
        fr.y = y;
        fr.z = z;
        fr.mx = mx / RrConstants.FIELD_SCREEN_RATIO;
        fr.my = my / RrConstants.FIELD_SCREEN_RATIO;
        fr.mz = mz / RrConstants.FIELD_SCREEN_RATIO;
        fr.width = width;
        fr.d1 = d1;
        fr.d2 = 0;
        fr.md1 = RrRandom.randNS(5);
        fr.md2 = RrRandom.randNS(5);
        {
            i = 0;
            while (i < RrConstants.FRAG_COLOR_NUM)
            {
                fr.r[(i)] = fragColors[(cp + i)][(0)];
                fr.g[(i)] = fragColors[(cp + i)][(1)];
                fr.b[(i)] = fragColors[(cp + i)][(2)];
                i++;
            }
        }

        fr.cnt = cnt;
    }

    public static void addLaserFrag(int x, int y, int width)
    {
        int wd = GameMath.integer(width / 4);
        int i = 0;
        int lx = x - GameMath.integer(width / 4) * 3;
        {
            i = 0;
            while (i < 4)
            {
                addLineFrag(lx, y, 0, RrRandom.randNS(512), 512 + RrRandom.randN(512), RrRandom.randNS(256), wd, 256, 0, 10 + RrRandom.randN(10));
                addLineFrag(lx, y, 0, RrRandom.randNS(512), 512 + RrRandom.randN(512), RrRandom.randNS(256), wd, 0, 0, 10 + RrRandom.randN(10));
                i++;
                lx = lx + (GameMath.integer(width / 2));
            }
        }
    }

    public static void addBossFrag(float x, float y, float z, float width, int d)
    {
        addLineFragFloat(x, y, z, RrRandom.randNS(1024), RrRandom.randNS(1024), RrRandom.randNS(1024), width, d, 2, 52 + RrRandom.randN(20));
    }

    public static void addShipFrag(float x, float y)
    {
        int i = 0;
        int d = 0;
        int s = 0;
        {
            i = 0;
            while (i < 80)
            {
                d = RrRandom.randN(1024);
                s = RrRandom.randN(128) + 128;
                addLineFragFloat(x, y, 0, GameMath.signedShift((RrAngles.sctbl[(d)] * s), 6), GameMath.signedShift((RrAngles.sctbl[(d + 256)] * s), 6), RrRandom.randNS(1024), 0.5f, -d & 1023, 0, 24 + RrRandom.randN(12));
                i++;
            }
        }
    }

    public static void addGrazeFrag(int x, int y, int mx, int my)
    {
        int d = RrAngles.getDeg(mx, -my);
        addLineFrag(x, -y, 0, (GameMath.signedShift(mx, 2)), (GameMath.signedShift(-my, 2)), RrRandom.randNS(1024), 5000, d, 6, 16);
        addLineFrag(x, -y, 0, (GameMath.signedShift(mx, 2)), (GameMath.signedShift(-my, 2)), RrRandom.randNS(1024), 2500, d, 6, 10);
    }

    public static void addLineFragOfs(float x, float y, float ox1, float oy1, float ox2, float oy2, int d, int mx, int my)
    {
        float cx = 0;
        float cy = 0;
        float ox = 0;
        float oy = 0;
        float lw = 0;
        int ld = 0;
        ox = (ox1 + ox2) / 2;
        oy = (oy1 + oy2) / 2;
        d = -d;
        d = d & (1023);
        cx = (ox * RrAngles.sctbl[(d + 256)] - oy * RrAngles.sctbl[(d)]) / 256.0f + x;
        cy = (ox * RrAngles.sctbl[(d)] + oy * RrAngles.sctbl[(d + 256)]) / 256.0f + y;
        ld = (RrAngles.getDeg(GameMath.integer(((ox1 - ox2) * 256)), GameMath.integer(((oy1 - oy2) * 256))) + d) & 1023;
        lw = RrAngles.getDistanceFloat(ox2 - ox1, oy2 - oy1) / 2;
        addLineFragFloat(cx, cy, 0, mx, -my, -RrRandom.randN(1024) - 1024, lw, ld, 4, 24 + RrRandom.randN(16));
    }

    public static void addShapeFrag(float x, float y, float size, int d, int cnt, int type, int mx, int my)
    {
        int sd = 0;
        float sz = 0;
        float sz2 = 0;
        switch (type)
        {
            case -1:
                sz = size / 2;
                addLineFragOfs(x, y, 0, -sz, 0, sz, d, mx, my);
                break;
            case 0:
                sz = size / 2;
                addLineFragOfs(x, y, -sz, -sz, sz, -sz, d, mx, my);
                addLineFragOfs(x, y, sz, -sz, 0, size, d, mx, my);
                addLineFragOfs(x, y, 0, size, -sz, -sz, d, mx, my);
                break;
            case 1:
                sz = size / 2;
                sd = (cnt * 23) & 1023;
                addLineFragOfs(x, y, 0, -size, sz, 0, sd, mx, my);
                addLineFragOfs(x, y, sz, 0, 0, size, sd, mx, my);
                addLineFragOfs(x, y, 0, size, -sz, 0, sd, mx, my);
                addLineFragOfs(x, y, -sz, 0, 0, -size, sd, mx, my);
                break;
            case 2:
                sz = size / 4;
                sz2 = size / 3 * 2;
                addLineFragOfs(x, y, -sz, -sz2, sz, -sz2, d, mx, my);
                addLineFragOfs(x, y, sz, -sz2, sz, sz2, d, mx, my);
                addLineFragOfs(x, y, sz, sz2, -sz, sz2, d, mx, my);
                addLineFragOfs(x, y, -sz, sz2, -sz, -sz2, d, mx, my);
                break;
            case 3:
                sz = size / 2;
                sd = (cnt * 37) & 1023;
                addLineFragOfs(x, y, -sz, -sz, sz, -sz, sd, mx, my);
                addLineFragOfs(x, y, sz, -sz, sz, sz, sd, mx, my);
                addLineFragOfs(x, y, sz, sz, -sz, sz, sd, mx, my);
                addLineFragOfs(x, y, -sz, sz, -sz, -sz, sd, mx, my);
                break;
            case 4:
                sz = size / 2;
                sd = (cnt * 53) & 1023;
                addLineFragOfs(x, y, -sz / 2, -sz, sz / 2, -sz, sd, mx, my);
                addLineFragOfs(x, y, sz / 2, -sz, sz, -sz / 2, sd, mx, my);
                addLineFragOfs(x, y, sz, -sz / 2, sz, sz / 2, sd, mx, my);
                addLineFragOfs(x, y, sz, sz / 2, -sz / 2, sz, sd, mx, my);
                addLineFragOfs(x, y, -sz / 2, sz, -sz, sz / 2, sd, mx, my);
                addLineFragOfs(x, y, -sz, sz / 2, -sz, -sz / 2, sd, mx, my);
                break;
            case 5:
                sz = size * 2 / 3;
                sz2 = size / 5;
                addLineFragOfs(x, y, -sz, -sz + sz2, sz, -sz + sz2, d, mx, my);
                addLineFragOfs(x, y, sz, -sz + sz2, 0, sz + sz2, d, mx, my);
                addLineFragOfs(x, y, 0, sz + sz2, -sz, -sz + sz2, d, mx, my);
                break;
            case 6:
                sz = size / 2;
                sd = (cnt * 13) & 1023;
                addLineFragOfs(x, y, -sz, -sz, 0, -sz, sd, mx, my);
                addLineFragOfs(x, y, 0, -sz, sz, 0, sd, mx, my);
                addLineFragOfs(x, y, sz, 0, sz, sz, sd, mx, my);
                addLineFragOfs(x, y, sz, sz, 0, sz, sd, mx, my);
                addLineFragOfs(x, y, 0, sz, -sz, 0, sd, mx, my);
                addLineFragOfs(x, y, -sz, 0, -sz, -sz, sd, mx, my);
                break;
        }
    }

    public static void moveFrags()
    {
        int i = 0;
        Frag fr = null;
        {
            i = 0;
            // TODO(tcs): a for has one variable, one condition and one step
            for (; i < RrConstants.FRAG_MAX; i++)
            {
                if (frag[(i)].cnt <= 0)
                    continue;
                fr = (frag[(i)]);
                fr.x = fr.x + (fr.mx);
                fr.y = fr.y + (fr.my);
                fr.z = fr.z + (fr.mz);
                fr.d1 = fr.d1 + (fr.md1);
                fr.d2 = fr.d2 + (fr.md2);
                fr.d1 = fr.d1 & (1023);
                fr.d2 = fr.d2 & (1023);
                fr.cnt--;
            }
        }
    }

    public static void drawFrags(List<float> model, Blend? blend, string key)
    {
        int c = 0;
        int i = 0;
        Frag fr = null;
        {
            i = 0;
            // TODO(tcs): a for has one variable, one condition and one step
            for (; i < RrConstants.FRAG_MAX; i++)
            {
                if (frag[(i)].cnt <= 0)
                    continue;
                fr = (frag[(i)]);
                c = fr.cnt & (RrConstants.FRAG_COLOR_NUM - 1);
                RrScreen.drawRollLine(model, blend, $"{key}-315-{i}", fr.x, fr.y, fr.z, fr.width, fr.r[(c)], fr.g[(c)], fr.b[(c)], 255, fr.d1, fr.d2);
            }
        }
    }
}
