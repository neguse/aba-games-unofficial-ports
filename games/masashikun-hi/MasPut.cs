// Copyright (C) 2000 Kenta Cho. SPDX-License-Identifier: GPL-2.0-or-later
// TinyC# browser adaptation (2026-09-24, 2026-12-24).

static class MasPut
{
    public const int moulen = 1024;
    public static int lwidth = 0;
    public static List<Moudat> mountdata = [];
    public static int scd = 0;
    public static int tlx = 0;
    public static int tly = 0;
    public static int xwd = 0;
    public static int ywd = 0;
    public static int zoomwd = 0;
    public static int lcolor = 0;
    public const int dftwidth = (640 * 256);
    public const int dftheight = (480 * 256);
    public const int dftwidth2 = 640;
    public const int dftheight2 = 480;
    public static void initmountdata()
    {
        mountdata = [];
        for (int i = 0; i < moulen; i++)
            mountdata.Add(new Moudat { });
    }

    public static void setlcolor(int c)
    {
        lcolor = c;
    }

    public static void setzoom(int x, int y, int zoom)
    {
        xwd = x;
        ywd = y;
        zoomwd = zoom;
    }

    public static void setthicklinefirst(int x, int y)
    {
        tlx = ((MasMath.Div(((((x - xwd)) * MasForm.sxmax) * zoomwd), dftwidth) + MasMath.Random(3)) - 1);
        tly = ((MasMath.Div(((((y - ywd)) * MasForm.symax) * zoomwd), dftheight) + MasMath.Random(3)) - 1);
    }

    public static bool putthickline(int x, int y)
    {
        bool result = false;
        int sx = 0;
        int sy = 0;
        int scx = 0;
        int scy = 0;
        sx = ((MasMath.Div(((((x - xwd)) * MasForm.sxmax) * zoomwd), dftwidth) + MasMath.Random(3)) - 1);
        sy = ((MasMath.Div(((((y - ywd)) * MasForm.symax) * zoomwd), dftheight) + MasMath.Random(3)) - 1);
        scx = ((MasMath.Div(((sx + tlx)), 2) + MasMath.Random(3)) - 1);
        scy = ((MasMath.Div(((sy + tly)), 2) + MasMath.Random(3)) - 1);
        result = MasForm.putline(tlx, tly, scx, scy, lwidth, lcolor);
        result = (MasForm.putline(scx, scy, sx, sy, lwidth, lcolor) && result);
        tlx = sx;
        tly = sy;
        return result;
    }

    public static void setthicklinefirst2(int x, int y)
    {
        tlx = ((MasMath.Div((x * MasForm.sxmax), dftwidth2) + MasMath.Random(3)) - 1);
        tly = ((MasMath.Div((y * MasForm.symax), dftheight2) + MasMath.Random(3)) - 1);
    }

    public static bool putthickline2(int x, int y)
    {
        bool result = false;
        int sx = 0;
        int sy = 0;
        int scx = 0;
        int scy = 0;
        sx = ((MasMath.Div((x * MasForm.sxmax), dftwidth2) + MasMath.Random(3)) - 1);
        sy = ((MasMath.Div((y * MasForm.symax), dftheight2) + MasMath.Random(3)) - 1);
        scx = ((MasMath.Div(((sx + tlx)), 2) + MasMath.Random(3)) - 1);
        scy = ((MasMath.Div(((sy + tly)), 2) + MasMath.Random(3)) - 1);
        result = MasForm.putline(tlx, tly, scx, scy, lwidth, lcolor);
        result = (MasForm.putline(scx, scy, sx, sy, lwidth, lcolor) && result);
        tlx = sx;
        tly = sy;
        return result;
    }

    public static void movemount(int pmount)
    {
        scd = MasMath.Div((((scd * 3) + mountdata[pmount].d)), 4);
    }

    public static void putmount(int pmount, int ox, int oy)
    {
        int d = 0;
        int i = 0;
        int spe = 0;
        int x1 = 0;
        int y1 = 0;
        int xo = 0;
        int yo = 0;
        int p = 0;
        x1 = ox;
        y1 = oy;
        p = pmount;
        setthicklinefirst(x1, y1);
        while (true)
        {
            d = (((mountdata[p].d - scd)) & 1023);
            if ((mountdata[p].obj != -(1)))
            {
                xo = x1;
                yo = y1;
                setthicklinefirst(xo, yo);
                i = 0;
                spe = mountdata[p].obj;
                while ((MasData.obd[spe].pd[i].x != -(32768)))
                {
                    xo = xo + ((MasMath.Div((MasData.obd[spe].pd[i].x * MasData.dcos[d]), 256) - MasMath.Div((MasData.obd[spe].pd[i].y * MasData.dsin[d]), 256)));
                    yo = yo + ((MasMath.Div((MasData.obd[spe].pd[i].x * MasData.dsin[d]), 256) + MasMath.Div((MasData.obd[spe].pd[i].y * MasData.dcos[d]), 256)));
                    _ = putthickline(xo, yo);
                    i = i + (1);
                }

                setthicklinefirst(x1, y1);
            }

            x1 = (x1 + MasMath.Div(MasData.dcos[d], 8));
            y1 = (y1 + MasMath.Div(MasData.dsin[d], 8));
            if ((putthickline(x1, y1) == false))
                break;
            p = p + (1);
        }

        x1 = ox;
        y1 = oy;
        p = pmount;
        setthicklinefirst(x1, y1);
        while (true)
        {
            p = p - (1);
            d = (((mountdata[p].d - scd)) & 1023);
            x1 = x1 - (MasMath.Div(MasData.dcos[d], 8));
            y1 = y1 - (MasMath.Div(MasData.dsin[d], 8));
            if ((putthickline(x1, y1) == false))
                break;
            if ((mountdata[p].obj != -(1)))
            {
                xo = x1;
                yo = y1;
                setthicklinefirst(xo, yo);
                i = 0;
                spe = mountdata[p].obj;
                while ((MasData.obd[spe].pd[i].x != -(32768)))
                {
                    xo = xo + ((MasMath.Div((MasData.obd[spe].pd[i].x * MasData.dcos[d]), 256) - MasMath.Div((MasData.obd[spe].pd[i].y * MasData.dsin[d]), 256)));
                    yo = yo + ((MasMath.Div((MasData.obd[spe].pd[i].x * MasData.dsin[d]), 256) + MasMath.Div((MasData.obd[spe].pd[i].y * MasData.dcos[d]), 256)));
                    _ = putthickline(xo, yo);
                    i = i + (1);
                }

                setthicklinefirst(x1, y1);
            }
        }
    }

    public static void putmount2(int pmount, int ox, int oy)
    {
        int d = 0;
        int i = 0;
        int spe = 0;
        int x1 = 0;
        int y1 = 0;
        int xo = 0;
        int yo = 0;
        int p = 0;
        bool pf = false;
        pf = false;
        x1 = ox;
        y1 = oy;
        p = pmount;
        setthicklinefirst(x1, y1);
        while (true)
        {
            d = (((mountdata[p].d - scd)) & 1023);
            if ((mountdata[p].obj != -(1)))
            {
                xo = x1;
                yo = y1;
                setthicklinefirst(xo, yo);
                i = 0;
                spe = mountdata[p].obj;
                while ((MasData.obd[spe].pd[i].x != -(32768)))
                {
                    xo = xo + ((MasMath.Div((MasData.obd[spe].pd[i].x * MasData.dcos[d]), 256) - MasMath.Div((MasData.obd[spe].pd[i].y * MasData.dsin[d]), 256)));
                    yo = yo + ((MasMath.Div((MasData.obd[spe].pd[i].x * MasData.dsin[d]), 256) + MasMath.Div((MasData.obd[spe].pd[i].y * MasData.dcos[d]), 256)));
                    _ = putthickline(xo, yo);
                    i = i + (1);
                }

                setthicklinefirst(x1, y1);
            }

            x1 = (x1 + MasMath.Div(MasData.dcos[d], 8));
            y1 = (y1 + MasMath.Div(MasData.dsin[d], 8));
            if ((p > 960))
                break;
            if (((putthickline(x1, y1) == false)))
            {
                if (pf)
                    break;
            }
            else
                pf = true;
            p = p + (1);
        }

        x1 = ox;
        y1 = oy;
        p = pmount;
        setthicklinefirst(x1, y1);
        while (true)
        {
            p = p - (1);
            d = (((mountdata[p].d - scd)) & 1023);
            x1 = x1 - (MasMath.Div(MasData.dcos[d], 8));
            y1 = y1 - (MasMath.Div(MasData.dsin[d], 8));
            if ((putthickline(x1, y1) == false))
                break;
            if ((mountdata[p].obj != -(1)))
            {
                xo = x1;
                yo = y1;
                setthicklinefirst(xo, yo);
                i = 0;
                spe = mountdata[p].obj;
                while ((MasData.obd[spe].pd[i].x != -(32768)))
                {
                    xo = xo + ((MasMath.Div((MasData.obd[spe].pd[i].x * MasData.dcos[d]), 256) - MasMath.Div((MasData.obd[spe].pd[i].y * MasData.dsin[d]), 256)));
                    yo = yo + ((MasMath.Div((MasData.obd[spe].pd[i].x * MasData.dsin[d]), 256) + MasMath.Div((MasData.obd[spe].pd[i].y * MasData.dcos[d]), 256)));
                    _ = putthickline(xo, yo);
                    i = i + (1);
                }

                setthicklinefirst(x1, y1);
            }
        }
    }

    public static void puthngman(int xc, int yc, int wx, int p)
    {
        int x = 0;
        int y = 0;
        int i = 0;
        i = 0;
        while ((MasData.md[p].pd[i].x != -(32768)))
        {
            if ((MasData.md[p].pd[i].x == -(32700)))
            {
                i = i + (1);
                x = x + (MasMath.Div((wx * ((y - yc))), 53));
                while ((MasData.md[p].pd[i].x != -(32760)))
                {
                    x = x + (MasData.md[p].pd[i].x);
                    y = y + (MasData.md[p].pd[i].y);
                    _ = putthickline(x, y);
                    i = i + (1);
                }

                i = i + (1);
            }
            else
            {
                x = (xc + MasData.md[p].pd[i].x);
                y = (yc + MasData.md[p].pd[i].y);
                setthicklinefirst((x + MasMath.Div((wx * ((y - yc))), 53)), y);
                i = i + (1);
                while ((MasData.md[p].pd[i].x != -(32760)))
                {
                    y = y + (MasData.md[p].pd[i].y);
                    x = x + (MasData.md[p].pd[i].x);
                    _ = putthickline((x + MasMath.Div((wx * ((y - yc))), 53)), y);
                    i = i + (1);
                }

                i = i + (1);
            }
        }
    }

    public static void putman(int xc, int yc, int d, int p)
    {
        int x = 0;
        int y = 0;
        int i = 0;
        i = 0;
        while ((MasData.md[p].pd[i].x != -(32768)))
        {
            x = ((xc + MasMath.Div((MasData.md[p].pd[i].x * MasData.dcos[d]), 256)) - MasMath.Div((MasData.md[p].pd[i].y * MasData.dsin[d]), 256));
            y = ((yc + MasMath.Div((MasData.md[p].pd[i].x * MasData.dsin[d]), 256)) + MasMath.Div((MasData.md[p].pd[i].y * MasData.dcos[d]), 256));
            setthicklinefirst(x, y);
            i = i + (1);
            while ((MasData.md[p].pd[i].x != -(32760)))
            {
                x = x + ((MasMath.Div((MasData.md[p].pd[i].x * MasData.dcos[d]), 256) - MasMath.Div((MasData.md[p].pd[i].y * MasData.dsin[d]), 256)));
                y = y + ((MasMath.Div((MasData.md[p].pd[i].x * MasData.dsin[d]), 256) + MasMath.Div((MasData.md[p].pd[i].y * MasData.dcos[d]), 256)));
                _ = putthickline(x, y);
                i = i + (1);
            }

            i = i + (1);
        }
    }
}
