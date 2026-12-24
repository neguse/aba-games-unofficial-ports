// Copyright 2002 Kenta Cho. All rights reserved.

static class NrLetter
{
    public static void drawLetterBuf(int idx, int lx, int ly, int ltSize, int d, int color1, int color2, PixelLayer buf, int panel)
    {
        int i = 0;
        float x = 0;
        float y = 0;
        float length = 0;
        float size = 0;
        float t = 0;
        int deg = 0;
        i = 0;
        while (true)
        {
            deg = GameMath.integer(NrData.letters[(idx)][(i)][(4)]);
            if (deg > 99990)
                break;
            x = NrData.letters[(idx)][(i)][(0)];
            y = NrData.letters[(idx)][(i)][(1)];
            size = NrData.letters[(idx)][(i)][(2)];
            length = NrData.letters[(idx)][(i)][(3)];
            size = size * (1.3f);
            length = length * (1.1f);
            switch (d)
            {
                case 0:
                    x = -x;
                    y = y;
                    break;
                case 1:
                    t = x;
                    x = -y;
                    y = -t;
                    deg = deg + (90);
                    break;
                case 2:
                    x = x;
                    y = -y;
                    deg = deg + (180);
                    break;
                case 3:
                    t = x;
                    x = y;
                    y = t;
                    deg = deg + (270);
                    break;
            }

            deg = deg % (180);
            if (((panel) != 0))
            {
                if ((deg < 45) || (deg > 135))
                {
                    NrScreen.drawBoxPanel(GameMath.integer((x * ltSize)) + lx, GameMath.integer((y * ltSize)) + ly, GameMath.integer((size * ltSize)), GameMath.integer((length * ltSize)), color1, color2, buf);
                }
                else
                {
                    NrScreen.drawBoxPanel(GameMath.integer((x * ltSize)) + lx, GameMath.integer((y * ltSize)) + ly, GameMath.integer((length * ltSize)), GameMath.integer((size * ltSize)), color1, color2, buf);
                }
            }
            else
            {
                if ((deg <= 45) || (deg > 135))
                {
                    NrScreen.drawBox(GameMath.integer((x * ltSize)) + lx, GameMath.integer((y * ltSize)) + ly, GameMath.integer((size * ltSize)), GameMath.integer((length * ltSize)), color1, color2, buf);
                }
                else
                {
                    NrScreen.drawBox(GameMath.integer((x * ltSize)) + lx, GameMath.integer((y * ltSize)) + ly, GameMath.integer((length * ltSize)), GameMath.integer((size * ltSize)), color1, color2, buf);
                }
            }
            i++;
        }
    }

    public static void drawLetter(int idx, int lx, int ly, int ltSize, int d, int color1, int color2, PixelLayer buf)
    {
        drawLetterBuf(idx, lx, ly, ltSize, d, color1, color2, buf, 1);
    }

    public static void drawStringBuf(string str, int lx, int ly, int ltSize, int d, int color1, int color2, PixelLayer buf, int panel)
    {
        int x = lx;
        int y = ly;
        int i = 0;
        int c = 0;
        int idx = 0;
        {
            i = 0;
            var strBytes = str;
            while (true)
            {
                if (i >= strBytes.ByteCount())
                    break;
                string letter = AsciiText.At(strBytes, i);
                if (letter != " ")
                {
                    idx = AsciiText.IndexOf("0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ", letter.ToUpperAscii());
                    if (idx < 0)
                    {
                        if (letter == ".")
                            idx = 36;
                        else if (letter == "-")
                            idx = 38;
                        else if (letter == "+")
                            idx = 39;
                        else
                            idx = 37;
                    }

                    drawLetterBuf(idx, x, y, ltSize, d, color1, color2, buf, panel);
                }

                switch (d)
                {
                    case 0:
                        x = GameMath.integer(x - (ltSize * 1.7f));
                        break;
                    case 1:
                        y = GameMath.integer(y - (ltSize * 1.7f));
                        break;
                    case 2:
                        x = GameMath.integer(x + (ltSize * 1.7f));
                        break;
                    case 3:
                        y = GameMath.integer(y + (ltSize * 1.7f));
                        break;
                }
                i++;
            }
        }
    }

    public static void drawString(string str, int lx, int ly, int ltSize, int d, int color1, int color2, PixelLayer buf)
    {
        drawStringBuf(str, lx, ly, ltSize, d, color1, color2, buf, 1);
    }
}
