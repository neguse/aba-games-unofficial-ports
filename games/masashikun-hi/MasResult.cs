// Copyright (C) 2000 Kenta Cho. SPDX-License-Identifier: GPL-2.0-or-later
// TinyC# browser adaptation (2026-09-24, 2026-12-24).

static class MasResult
{
    public static int resultcou = 0;
    public static List<Hscdat> ttlhsc = [new Hscdat { }, new Hscdat { }, new Hscdat { }, new Hscdat { }];
    public static void clearttlhsc()
    {
        int i = 0;
        {
            i = 1;
            while (i <= 3)
            {
                ttlhsc[i].rec = 0;
                ttlhsc[i].name = "---";
                i++;
            }
        }
    }

    public static void setttlhiscore(int rec)
    {
        int i = 0;
        int n = 0;
        n = 0;
        {
            i = 1;
            while (i <= 3)
            {
                if ((rec > ttlhsc[i].rec))
                {
                    n = i;
                    break;
                }
                i++;
            }
        }

        if ((n == 0))
            return;
        {
            i = 3;
            while (i >= (n + 1))
            {
                ttlhsc[i] = ttlhsc[(i - 1)].Copy();
                i--;
            }
        }

        ttlhsc[n].rec = rec;
        {
            i = 1;
            while (i <= 3)
            {
                MasScores.sethiscore(i, ($"{ttlhsc[i].rec}point"), ttlhsc[i].name);
                i++;
            }
        }

        MasScores.settitle("Best of Masashi");
        ttlhsc[n].name = MasScores.entername(n, ($"{rec}point"));
    }

    public static void putttlhiscore()
    {
        int i = 0;
        {
            i = 1;
            while (i <= 3)
            {
                MasScores.sethiscore(i, ($"{ttlhsc[i].rec}point"), ttlhsc[i].name);
                i++;
            }
        }

        MasScores.settitle("Best of Masashi");
        MasScores.show();
    }

    public static void initresult()
    {
        MasHira.clearhira();
        resultcou = 0;
        _ = MasMain.setmainloopspe(16);
    }

    public static void moveresult()
    {
        List<string> kyonum = [
            "ｶｹﾇｹﾛ",
            "ﾄﾋﾞﾊﾞｺ",
            "ｵｵｵｶ",
            "ﾋﾄﾅｹﾞ",
            "ﾌｱｲﾔｰ"
        ];
        int i = 0;
        int y = 0;
        int sc = 0;
        int mmv = 0;
        int mbt = 0;
        string s = "";
        int c = 0;
        resultcou = resultcou + (1);
        MasHira.sethira2("ｻｲｼｭｳｹｯｶ", 100, 0, 40, 1);
        y = 64;
        c = MasMath.Div(((resultcou - 16)), 16);
        if ((c > 4))
            c = 4;
        if ((resultcou >= 16))
        {
            i = 0;
            while (i <= c)
            {
                MasHira.sethira2(kyonum[i], 0, y, 42, 1);
                s = $"{MasMain.score[i]}";
                MasHira.sethira2(s, (540 - (MasText.Length(s) * 50)), (y - 8), 50, 1);
                MasHira.sethira2("ﾃﾝ", 540, y, 42, 1);
                y = y + (64);
                i++;
            }
        }

        if ((resultcou == 112))
        {
            sc = 0;
            {
                i = 0;
                while (i <= 4)
                {
                    sc = sc + (MasMain.score[i]);
                    i++;
                }
            }

            s = $"{sc}";
            MasHira.sethira2(s, (540 - (MasText.Length(s) * 50)), (380 - 8), 50, 9999);
            MasHira.sethira2("ﾃﾝ", 540, 380, 42, 9999);
            setttlhiscore(sc);
        }

        mmv = MasForm.mousemv;
        mbt = MasForm.mousebt;
        if ((((((((resultcou > 112)) && ((mbt == 1)))) || ((resultcou > 350)))) && !(MasScores.hscsf)))
            MasTitle.inittitle();
    }

    public static void putresult()
    {
        {
            int choice1 = resultcou;
            if ((choice1 >= 96 && choice1 <= 350))
            {
                MasPut.setthicklinefirst2(8, 365);
                _ = MasPut.putthickline2(632, 365);
            }
        }
    }
}
