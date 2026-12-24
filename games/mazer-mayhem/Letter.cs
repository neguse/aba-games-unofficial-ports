// Copyright 2008 Kenta Cho. Some rights reserved.

class Letter
{
    static List<LetterData> letters = [];
    public static void Load()
    {
        letters = MmData.Letters();
    }

    public static float DrawQuadListShapestringfloatfloatfloat(QuadListShape shape, string s, float x, float y, float sz)
    {
        float lsz = 0;
        for (int letterIndex = 0; letterIndex < s.ByteCount(); letterIndex++)
        {
            if (AsciiText.At(s, letterIndex) != " ")
            {
                int ci = ConvertCharToInt(AsciiText.At(s, letterIndex));
                lsz = 0.75f + (ci * 14992 % 50) * 0.01f;
                lsz *= sz;
                x += lsz;
                letters[ci].Draw(shape, x, y + lsz, lsz);
            }
            else
            {
                lsz = sz;
                x += lsz;
            }

            x += lsz;
        }

        return x;
    }

    public static float DrawQuadListShapeintfloatfloatfloat(QuadListShape shape, int n, float x, float y, float sz)
    {
        float s = 0;
        while (true)
        {
            int ln = n % 10;
            s = 0.5f;
            if (ln > 0)
                s += 0.25f + ln * 0.05f;
            s *= sz;
            x -= s * 0.8f;
            letters[ln].Draw(shape, x, y + s, s);
            x -= s * 0.8f;
            n /= 10;
            if (n <= 0)
                break;
        }

        return x;
    }

    public static float DrawQuadListShapeintintfloatfloatfloat(QuadListShape shape, int n, int nn, float x, float y, float sz)
    {
        float s = 0;
        for (int i = 0; i < nn; i++)
        {
            int ln = n % 10;
            s = 0.5f;
            if (ln > 0)
                s += 0.25f + ln * 0.05f;
            s *= sz;
            x -= s * 0.8f;
            letters[ln].Draw(shape, x, y + s, s);
            x -= s * 0.8f;
            n /= 10;
        }

        return x;
    }

    public static float DrawFixedSize(QuadListShape shape, int n, int nn, float x, float y, float sz)
    {
        for (int i = 0; i < nn; i++)
        {
            int ln = n % 10;
            x -= sz * 0.8f;
            letters[ln].Draw(shape, x, y + sz, sz);
            x -= sz * 0.8f;
            n /= 10;
        }

        return x;
    }

    public static int ConvertCharToInt(string c)
    {
        int index = AsciiText.IndexOf("0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ._-+??!/", c.ToUpperAscii());
        return index < 0 ? 0 : index;
    }
}

class LetterData
{
    // 4 つの角 (x と y) ずつの棒
    public required List<float> Points;

    public void Draw(QuadListShape shape, float x, float y, float sz)
    {
        for (int i = 0; i < Points.Count / 8; i++)
        {
            shape.Addfloatfloatfloat(x + Points[i * 8 + 0] * sz, y + Points[i * 8 + 1] * sz, 0);
            shape.Addfloatfloatfloat(x + Points[i * 8 + 2] * sz, y + Points[i * 8 + 3] * sz, 0);
            shape.Addfloatfloatfloat(x + Points[i * 8 + 4] * sz, y + Points[i * 8 + 5] * sz, 0);
            shape.Addfloatfloatfloat(x + Points[i * 8 + 6] * sz, y + Points[i * 8 + 7] * sz, 0);
        }
    }
}
