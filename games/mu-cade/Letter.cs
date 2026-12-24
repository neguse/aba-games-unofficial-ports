// Copyright 2006 Kenta Cho. Some rights reserved.
using Lub;

class Letter
{
    // TODO(tcs): give meshes a value
    public static List<Mesh> meshes;
    public const float LETTER_WIDTH = 2.1f;
    public const float LETTER_HEIGHT = 3.0f;
    public const int LETTER_NUM = 44;
    public const int DISPLAY_LIST_NUM = LETTER_NUM;
    public static void init_0()
    {
        // TODO(tcs): fill this list: every item needs a value
        meshes = [];
        List<float> model = Transform.Identity(); List<float> tint = null; Mesh mesh = null;
        for (int i = 0; i < LETTER_NUM; i++)
        {
            mesh = new Mesh { key = $"letter-{i}" }; meshes[i] = mesh;
            appendLetter(mesh, model, tint, i);

        }
    }

    public static void close()
    {
        meshes = null;
    }

    public static float getWidth(int n, float s)
    {
        return n * s * LETTER_WIDTH;
    }

    public static float getWidthNum(int num, float s)
    {
        int dg = 1;
        int n = num;
        int c = 1;
        while (true)
        {
            if (n < 10)
                break;
            n = GameMath.integer(n / 10);
            c++;
        }

        return c * s * LETTER_WIDTH;
    }

    public static float getHeight(float s)
    {
        return s * LETTER_HEIGHT;
    }

    public static void drawLetter_1(List<float> model, List<float> tint, Blend? blend, string key, int n)
    {
        { Mesh shape1 = meshes[n]; if (shape1.count() > 0) Gfx.Draw(Game.shader, shape1.count(), shape1.Bindings(model, tint, 1),
            new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = blend }); }
    }

    public static void drawLetter_5(List<float> model, List<float> tint, Blend? blend, string key, int n, float x, float y, float s, float d)
    {
        List<float> parent1 = model;
        model = Transform.Translate(model, x, y, 0);
        model = Transform.Scale(model, s, s, s);
        model = Transform.Rotate(model, d, 0, 0, 1);
        { Mesh shape2 = meshes[n]; if (shape2.count() > 0) Gfx.Draw(Game.shader, shape2.count(), shape2.Bindings(model, tint, 1),
            new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = blend }); }
        model = parent1;
    }

    public static void drawLetterRev(List<float> model, List<float> tint, Blend? blend, string key, int n, float x, float y, float s, float d)
    {
        List<float> parent1 = model;
        model = Transform.Translate(model, x, y, 0);
        model = Transform.Scale(model, s, -s, s);
        model = Transform.Rotate(model, d, 0, 0, 1);
        { Mesh shape2 = meshes[n]; if (shape2.count() > 0) Gfx.Draw(Game.shader, shape2.count(), shape2.Bindings(model, tint, 1),
            new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = blend }); }
        model = parent1;
    }

    public static int convertCharToInt(string c){
        int idx=AsciiText.IndexOf("0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ._-+??!/", c);
        if(idx>=0)return idx;
        idx=AsciiText.IndexOf("abcdefghijklmnopqrstuvwxyz", c);
        return idx>=0?idx+10:0;
    }

    public static void drawString(List<float> model, List<float> tint, Blend? blend, string key, string str, float lx, float y, float s, int d = LetterDirection.TO_RIGHT, bool rev = false, float od = 0)
    {
        lx += LETTER_WIDTH * s / 2;
        y += LETTER_HEIGHT * s / 2;
        float x = lx;
        // TODO(tcs): this is no TinyC#: DefaultExpression
        int idx = default(int);
        // TODO(tcs): this is no TinyC#: DefaultExpression
        float ld = default(float);
        switch (d)
        {
            case LetterDirection.TO_RIGHT:
                ld = 0;
                break;
            case LetterDirection.TO_DOWN:
                ld = 90;
                break;
            case LetterDirection.TO_LEFT:
                ld = 180;
                break;
            case LetterDirection.TO_UP:
                ld = 270;
                break;
        }

        ld += od;
        var strBytes = str;
        for(int character=0;character<strBytes.ByteCount();character++)
        {
            string c=AsciiText.At(strBytes,character);
            if (c != " ")
            {
                idx = convertCharToInt(c);
                if (rev)
                    drawLetterRev(model, tint, blend, $"{key}-drawLetterRev-1-{character}", idx, x, y, s, ld);
                else
                    drawLetter_5(model, tint, blend, $"{key}-drawLetter_5-1-{character}", idx, x, y, s, ld);
            }

            if (od == 0)
            {
                switch (d)
                {
                    case LetterDirection.TO_RIGHT:
                        x += s * LETTER_WIDTH;
                        break;
                    case LetterDirection.TO_DOWN:
                        y += s * LETTER_WIDTH;
                        break;
                    case LetterDirection.TO_LEFT:
                        x -= s * LETTER_WIDTH;
                        break;
                    case LetterDirection.TO_UP:
                        y -= s * LETTER_WIDTH;
                        break;
                }
            }
            else
            {
                x += GameMath.cos(ld * Math.PI / 180) * s * LETTER_WIDTH;
                y += GameMath.sin(ld * Math.PI / 180) * s * LETTER_WIDTH;
            }
        }
    }

    public static void drawNum(List<float> model, List<float> tint, Blend? blend, string key, int num, float lx, float y, float s, int dg = 0, int headChar = -1, int floatDigit = -1)
    {
        lx += LETTER_WIDTH * s / 2;
        y += LETTER_HEIGHT * s / 2;
        int n = num;
        float x = lx;
        float ld = 0;
        int digit = dg;
        int fd = floatDigit;
        while (true)
        {
            if (fd <= 0)
            {
                drawLetter_5(model, tint, blend, $"{key}-drawLetter_5-1", n % 10, x, y, s, ld);
                x -= s * LETTER_WIDTH;
            }
            else
            {
                drawLetter_5(model, tint, blend, $"{key}-drawLetter_5-2", n % 10, x, y + s * LETTER_WIDTH * 0.25f, s * 0.5f, ld);
                x -= s * LETTER_WIDTH * 0.5f;
            }

            n = GameMath.integer(n / 10);
            digit--;
            fd--;
            if (n <= 0 && digit <= 0 && fd < 0)
                break;
            if (fd == 0)
            {
                drawLetter_5(model, tint, blend, $"{key}-drawLetter_5-3", 36, x, y + s * LETTER_WIDTH * 0.25f, s * 0.5f, ld);
                x -= s * LETTER_WIDTH * 0.5f;
            }
        }

        if (headChar >= 0)
            drawLetter_5(model, tint, blend, $"{key}-drawLetter_5-4", headChar, x + s * LETTER_WIDTH * 0.2f, y + s * LETTER_WIDTH * 0.2f, s * 0.6f, ld);
    }

    public static void drawNumSign(List<float> model, List<float> tint, Blend? blend, string key, int num, float lx, float ly, float s, int headChar = -1, int floatDigit = -1)
    {
        float x = lx;
        float y = ly;
        int n = num;
        int fd = floatDigit;
        while (true)
        {
            if (fd <= 0)
            {
                drawLetterRev(model, tint, blend, $"{key}-drawLetterRev-1", n % 10, x, y, s, 0);
                x -= s * LETTER_WIDTH;
            }
            else
            {
                drawLetterRev(model, tint, blend, $"{key}-drawLetterRev-2", n % 10, x, y - s * LETTER_WIDTH * 0.25f, s * 0.5f, 0);
                x -= s * LETTER_WIDTH * 0.5f;
            }

            n = GameMath.integer(n / 10);
            if (n <= 0)
                break;
            fd--;
            if (fd == 0)
            {
                drawLetterRev(model, tint, blend, $"{key}-drawLetterRev-3", 36, x, y - s * LETTER_WIDTH * 0.25f, s * 0.5f, 0);
                x -= s * LETTER_WIDTH * 0.5f;
            }
        }

        if (headChar >= 0)
            drawLetterRev(model, tint, blend, $"{key}-drawLetterRev-4", headChar, x + s * LETTER_WIDTH * 0.2f, y - s * LETTER_WIDTH * 0.2f, s * 0.6f, 0);
    }

    public static void drawTime(List<float> model, List<float> tint, Blend? blend, string key, int time, float lx, float y, float s)
    {
        int n = time;
        if (n < 0)
            n = 0;
        float x = lx;
        for (int i = 0; i < 7; i++)
        {
            if (i != 4)
            {
                drawLetter_5(model, tint, blend, $"{key}-drawLetter_5-1-{i}", n % 10, x, y, s, LetterDirection.TO_RIGHT);
                n = GameMath.integer(n / 10);
            }
            else
            {
                drawLetter_5(model, tint, blend, $"{key}-drawLetter_5-2-{i}", n % 6, x, y, s, LetterDirection.TO_RIGHT);
                n = GameMath.integer(n / 6);
            }

            if ((i & 1) == 1 || i == 0)
            {
                switch (i)
                {
                    case 3:
                        drawLetter_5(model, tint, blend, $"{key}-drawLetter_5-3-{i}", 41, x + s * 1.16f, y, s, LetterDirection.TO_RIGHT);
                        break;
                    case 5:
                        drawLetter_5(model, tint, blend, $"{key}-drawLetter_5-4-{i}", 40, x + s * 1.16f, y, s, LetterDirection.TO_RIGHT);
                        break;
                    default:
                        break;
                }

                x -= s * LETTER_WIDTH;
            }
            else
            {
                x -= s * LETTER_WIDTH * 1.3f;
            }

            if (n <= 0)
                break;
        }
    }

    public static void appendLetter(Mesh mesh, List<float> model, List<float> tint, int idx)
    {
        // TODO(tcs): this is no TinyC#: DefaultExpression
        float x = default(float);
        // TODO(tcs): this is no TinyC#: DefaultExpression
        float y = default(float);
        // TODO(tcs): this is no TinyC#: DefaultExpression
        float length = default(float);
        // TODO(tcs): this is no TinyC#: DefaultExpression
        float size = default(float);
        // TODO(tcs): this is no TinyC#: DefaultExpression
        float t = default(float);
        // TODO(tcs): this is no TinyC#: DefaultExpression
        float deg = default(float);
        int i = 0;
        while (true)
        {
            deg = GameMath.integer(spData[idx][i][4]);
            if (deg > 99990)
                break;
            x = -spData[idx][i][0];
            y = -spData[idx][i][1];
            size = spData[idx][i][2];
            length = spData[idx][i][3];
            y *= 0.9f;
            size *= 1.4f;
            length *= 1.05f;
            x = -x;
            y = y;
            deg %= 180;
            appendSegment(mesh, model, tint, x, y, size, length, deg);
            i++;
        }
    }

    public static void appendSegment(Mesh mesh, List<float> model, List<float> tint, float x, float y, float width, float height, float deg)
    {
        List<float> parent1 = model;
        model = Transform.Translate(model, x - width / 2, y, 0);
        model = Transform.Rotate(model, deg, 0, 0, 1);
        tint = [1, 1, 1, 0.5f];
        int part2 = mesh.vertexCount();
        appendSegmentPart(mesh, model, tint, width, height);
        mesh.Fan(part2, mesh.vertexCount() - part2);
        tint = [1, 1, 1, 1];
        int part3 = mesh.vertexCount();
        appendSegmentPart(mesh, model, tint, width, height);
        mesh.LineStrip(part3, mesh.vertexCount() - part3, true);
        model = parent1;
    }

    public static void appendSegmentPart(Mesh mesh, List<float> model, List<float> tint, float width, float height)
    {
        mesh.Vertex(-width / 2, 0, 0, tint, model);
        mesh.Vertex(-width / 3 * 1, -height / 2, 0, tint, model);
        mesh.Vertex(width / 3 * 1, -height / 2, 0, tint, model);
        mesh.Vertex(width / 2, 0, 0, tint, model);
        mesh.Vertex(width / 3 * 1, height / 2, 0, tint, model);
        mesh.Vertex(-width / 3 * 1, height / 2, 0, tint, model);
    }

    public static List<List<List<float>>> spData = McdData.Letters();
}

static class LetterDirection
{
    public const int TO_RIGHT = 0;
    public const int TO_DOWN = 1;
    public const int TO_LEFT = 2;
    public const int TO_UP = 3;
}
