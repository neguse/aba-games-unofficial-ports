// Copyright 2006 Kenta Cho. Some rights reserved.
using Lub;

class TitleManager
{
    public required Field field;
    public required StageManager stageManager;
    public required PrefManager prefManager;
    public int cnt = 0;

    public void start_0()
    {
        cnt = 0;
    }

    public void move_0()
    {
        cnt++;
    }

    public void draw(List<float> model, List<float> tint, Blend? blend, string key, Mesh target = null)
    {
        float x = 250;
        float y = 50;
        float lsz = 50;
        float lof = 40;
        for (int i = 0; i < 5; i++)
        {
            blend = GlBlend.DstColorZero;
            tint = [1, 1, 1, 1];
            bool mask = true;
            field.drawLetter_4(model, tint, blend, $"{key}-drawLetter_4-1-{i}", i, x, y, lsz, mask);
            blend = GlBlend.OneOne;
            tint = [1, 1, 1, 1];
            mask = false;
            field.drawLetter_4(model, tint, blend, $"{key}-drawLetter_4-2-{i}", i, x, y, lsz, mask);
            if (i == 0)
                x += lof * 1.0f;
            else
                x += lof * 0.9f;
        }

        blend = GlBlend.SrcAlphaOne;
        if ((cnt % 120) < 60)
            Letter.drawString(model, tint, blend, $"{key}-drawString-1", "PUSH SHOT BUTTON TO START", 200, 430, 5);
        if ((cnt % 3600) == 0)
            stageManager.initRank();
        drawRanking(model, tint, blend, $"{key}-drawRanking-1");
    }

    public void drawRanking(List<float> model, List<float> tint, Blend? blend, string key)
    {
        int rn = GameMath.integer((cnt - 60) / 40);
        if (rn > PrefData.RANKING_NUM)
            rn = PrefData.RANKING_NUM;
        float y = 120;
        for (int i = 0; i < rn; i++)
        {
            // TODO(tcs): this is no TinyC#: DefaultExpression
            string rstr = default(string);
            switch (i)
            {
                case 0:
                    rstr = "1ST";
                    break;
                case 1:
                    rstr = "2ND";
                    break;
                case 2:
                    rstr = "3RD";
                    break;
                default:
                    rstr = $"{i + 1}TH";
                    break;
            }

            if (i < 9)
                Letter.drawString(model, tint, blend, $"{key}-drawString-1-{i}", rstr, 80, y, 7);
            else
                Letter.drawString(model, tint, blend, $"{key}-drawString-2-{i}", rstr, 66, y, 7);
            Letter.drawNum(model, tint, blend, $"{key}-drawNum-1-{i}", prefManager.prefData.highScore[i], 400, y, 6);
            Letter.drawTime(model, tint, blend, $"{key}-drawTime-1-{i}", prefManager.prefData.time[i], 600, y + 6, 6);
            y += 24;
        }
    }
}
