// Copyright (C) 2000 Kenta Cho. SPDX-License-Identifier: GPL-2.0-or-later
// TinyC# browser adaptation (2026-09-24, 2026-10-25, 2026-12-24).
using Lub;

static class MasScores
{
    public static bool hscsf = false;
    public static int category = 0;
    public static int pendingRank = 0;
    public static string title = "";
    static string rows = "";
    public static List<Hscdat> Table(int n)
    {
        if (n == 0)
            return MasKak.kakhsc;
        if (n == 1)
            return MasTob.tobhsc;
        if (n == 2)
            return MasOok.ookhsc;
        if (n == 3)
            return MasHng.hnghsc;
        if (n == 4)
            return MasGfi.gfihsc;
        return MasResult.ttlhsc;
    }

    public static void Clear()
    {
        MasKak.clearkakhsc();
        MasTob.cleartobhsc();
        MasOok.clearookhsc();
        MasHng.clearhnghsc();
        MasGfi.cleargfihsc();
        MasResult.clearttlhsc();
    }

    public static void sethiscore(int rank, string entry, string name)
    {
        if (rank == 1)
            rows = "";
        rows = $"{rows}{entry}\t{name}\n";
    }

    public static void settitle(string value)
    {
        title = value;
        if (value == "Kakenukero Dougenzaka")
            category = 0;
        else if (value == "Super Tobibako")
            category = 1;
        else if (value == "Oooka Sabaki")
            category = 2;
        else if (value == "Hitonage")
            category = 3;
        else if (value == "Gyaku Fire")
            category = 4;
        else
            category = 5;
    }

    public static string entername(int rank, string entry)
    {
        pendingRank = rank;
        hscsf = true;
        MasPanel.OnRanking(title, rank, rows);
        return "";
    }

    public static void show()
    {
        MasPanel.OnRanking(title, 0, rows);
    }

    public static void Accept(string name)
    {
        if (!hscsf)
            return;
        Table(category)[pendingRank].name = name.Replace("\t", " ").Replace("\n", " ").Replace("\r", " ");
        hscsf = false;
        pendingRank = 0;
        Save();
    }

    public static void Save()
    {
        string text = "";
        for (int n = 0; n < 6; n++)
            for (int i = 1; i <= 3; i++)
            {
                Hscdat entry = Table(n)[i];
                text = $"{text}{entry.rec}\t{entry.name}\n";
            }

        GameSave.Save("scores", text);
    }

    public static void Load(string text)
    {
        List<string> rows = MasText.Split(text, "\n");
        if (rows.Count != 19)
            return;
        for (int n = 0; n < 6; n++)
            for (int i = 1; i <= 3; i++)
            {
                List<string> fields = MasText.Split(rows[n * 3 + i - 1], "\t");
                if (fields.Count != 2)
                    return;
                int value = MasMath.Parse(fields[0]);
                if (fields[0] != $"{value}" || fields[1].ByteCount() > 160 || value < -99999 || value > 100000000)
                    return;
            }

        for (int n = 0; n < 6; n++)
            for (int i = 1; i <= 3; i++)
            {
                List<string> fields = MasText.Split(rows[n * 3 + i - 1], "\t");
                Hscdat entry = Table(n)[i];
                entry.rec = MasMath.Parse(fields[0]);
                entry.name = fields[1];
            }
    }

    public static void ShowCategory(int n)
    {
        if (n == 0)
            MasKak.putkakhiscore();
        else if (n == 1)
            MasTob.puttobhiscore();
        else if (n == 2)
            MasOok.putookhiscore();
        else if (n == 3)
            MasHng.puthnghiscore();
        else if (n == 4)
            MasGfi.putgfihiscore();
        else
            MasResult.putttlhiscore();
    }
}
