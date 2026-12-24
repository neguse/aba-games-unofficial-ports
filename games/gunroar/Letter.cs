// Copyright 2005 Kenta Cho. Some rights reserved.
using Lub;

class Letter
{
    // TODO(tcs): give glyphs a value
    public static List<Mesh> glyphs;
    public const float LETTER_WIDTH = 2.1f;
    public const float LETTER_HEIGHT = 3.0f;
    public const int LINE_COLOR = 2;
    public const int POLY_COLOR = 3;
    public const int COLOR_NUM = 4;
    public static List<List<float>> COLOR_RGB = [
        [1, 1, 1],
        [0.9f, 0.7f, 0.5f]
    ];
    public const int LETTER_NUM = 44;
    public const int GLYPH_COUNT = LETTER_NUM * COLOR_NUM;
    public static void init()
    {
        // TODO(tcs): fill this list: every item needs a value
        glyphs = [];
        for (int j = 0; j < COLOR_NUM; j++)
        {
            for (int i = 0; i < LETTER_NUM; i++)
            {
                var mesh = new Mesh { key = $"letter-{i + j * LETTER_NUM}" };
                setLetter(mesh, null, i, j);
                glyphs[i + j * LETTER_NUM] = mesh;
            }
        }
    }

    public static void close()
    {
        glyphs = null;
    }

    public static float getWidth(int n, float s)
    {
        return n * s * LETTER_WIDTH;
    }

    public static float getHeight(float s)
    {
        return s * LETTER_HEIGHT;
    }

    public static void drawLetter_2(List<float> model, int n, int c, List<float> color = null)
    {
        var mesh = glyphs[n + c * LETTER_NUM];
        Gfx.Draw(Game.shader, mesh.count(), mesh.Bindings(model, color, 1),
            new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = GlBlend.SrcAlphaOne });
    }

    public static void drawLetter_6(List<float> model, int n, float x, float y, float s, float d, int c, List<float> color = null)
    {
        model = Transform.Translate(model, x, y, 0);
        model = Transform.Scale(model, s, s, s);
        model = Transform.Rotate(model, d, 0, 0, 1);
        var mesh = glyphs[n + c * LETTER_NUM];
        Gfx.Draw(Game.shader, mesh.count(), mesh.Bindings(model, color, 1),
            new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = GlBlend.SrcAlphaOne });
    }

    public static void drawLetterRev(List<float> model, int n, float x, float y, float s, float d, int c, List<float> color = null)
    {
        model = Transform.Translate(model, x, y, 0);
        model = Transform.Scale(model, s, -s, s);
        model = Transform.Rotate(model, d, 0, 0, 1);
        var mesh = glyphs[n + c * LETTER_NUM];
        Gfx.Draw(Game.shader, mesh.count(), mesh.Bindings(model, color, 1),
            new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = GlBlend.SrcAlphaOne });
    }

    public static int convertCharToInt(string c)
    {
        int index = AsciiText.IndexOf("0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ._-+  !/", c.ToUpperAscii());
        return index < 0 ? 0 : index;
    }

    public static void drawString(List<float> model, string str, float lx, float y, float s, int d = LetterDirection.TO_RIGHT, int cl = 0, bool rev = false, float od = 0, List<float> color = null)
    {
        lx = lx + (LETTER_WIDTH * s / 2);
        y = y + (LETTER_HEIGHT * s / 2);
        float x = lx;
        int idx = 0;
        float ld = 0;
        switch (d)
        {
            case LetterDirection.TO_RIGHT:
            {
                ld = 0;
                break;
            }

            case LetterDirection.TO_DOWN:
            {
                ld = 90;
                break;
            }

            case LetterDirection.TO_LEFT:
            {
                ld = 180;
                break;
            }

            case LetterDirection.TO_UP:
            {
                ld = 270;
                break;
            }
        }

        ld = ld + (od);
        var strBytes = str;
        for (int letterIndex = 0; letterIndex < strBytes.ByteCount(); letterIndex++)
        {
            string c = AsciiText.At(strBytes, letterIndex);
            if (c != " ")
            {
                idx = convertCharToInt(c);
                if (rev)
                    drawLetterRev(model, idx, x, y, s, ld, cl, color);
                else
                    drawLetter_6(model, idx, x, y, s, ld, cl, color);
            }

            if (od == 0)
            {
                switch (d)
                {
                    case LetterDirection.TO_RIGHT:
                    {
                        x = x + (s * LETTER_WIDTH);
                        break;
                    }

                    case LetterDirection.TO_DOWN:
                    {
                        y = y + (s * LETTER_WIDTH);
                        break;
                    }

                    case LetterDirection.TO_LEFT:
                    {
                        x = x - (s * LETTER_WIDTH);
                        break;
                    }

                    case LetterDirection.TO_UP:
                    {
                        y = y - (s * LETTER_WIDTH);
                        break;
                    }
                }
            }
            else
            {
                x = x + (GameMath.cos(ld * Math.PI / 180) * s * LETTER_WIDTH);
                y = y + (GameMath.sin(ld * Math.PI / 180) * s * LETTER_WIDTH);
            }
        }
    }

    public static void drawNum(List<float> model, int num, float lx, float y, float s, int cl = 0, int dg = 0, int headChar = -1, int floatDigit = -1, List<float> color = null)
    {
        lx = lx + (LETTER_WIDTH * s / 2);
        y = y + (LETTER_HEIGHT * s / 2);
        int n = num;
        float x = lx;
        float ld = 0;
        int digit = dg;
        int fd = floatDigit;
        while (true)
        {
            if (fd <= 0)
            {
                drawLetter_6(model, n % 10, x, y, s, ld, cl, color);
                x = x - (s * LETTER_WIDTH);
            }
            else
            {
                drawLetter_6(model, n % 10, x, y + s * LETTER_WIDTH * 0.25f, s * 0.5f, ld, cl, color);
                x = x - (s * LETTER_WIDTH * 0.5f);
            }

            n = n / (10);
            digit--;
            fd--;
            if (((n <= 0) && (digit <= 0)) && (fd < 0))
                break;
            if (fd == 0)
            {
                drawLetter_6(model, 36, x, y + s * LETTER_WIDTH * 0.25f, s * 0.5f, ld, cl, color);
                x = x - (s * LETTER_WIDTH * 0.5f);
            }
        }

        if (headChar >= 0)
            drawLetter_6(model, headChar, x + s * LETTER_WIDTH * 0.2f, y + s * LETTER_WIDTH * 0.2f, s * 0.6f, ld, cl, color);
    }

    public static void drawNumSign(List<float> model, int num, float lx, float ly, float s, int cl = 0, int headChar = -1, int floatDigit = -1, List<float> color = null)
    {
        float x = lx;
        float y = ly;
        int n = num;
        int fd = floatDigit;
        while (true)
        {
            if (fd <= 0)
            {
                drawLetterRev(model, n % 10, x, y, s, 0, cl, color);
                x = x - (s * LETTER_WIDTH);
            }
            else
            {
                drawLetterRev(model, n % 10, x, y - s * LETTER_WIDTH * 0.25f, s * 0.5f, 0, cl, color);
                x = x - (s * LETTER_WIDTH * 0.5f);
            }

            n = n / (10);
            if (n <= 0)
                break;
            fd--;
            if (fd == 0)
            {
                drawLetterRev(model, 36, x, y - s * LETTER_WIDTH * 0.25f, s * 0.5f, 0, cl, color);
                x = x - (s * LETTER_WIDTH * 0.5f);
            }
        }

        if (headChar >= 0)
            drawLetterRev(model, headChar, x + s * LETTER_WIDTH * 0.2f, y - s * LETTER_WIDTH * 0.2f, s * 0.6f, 0, cl, color);
    }

    public static void drawTime(List<float> model, int time, float lx, float y, float s, int cl = 0, List<float> color = null)
    {
        int n = time;
        if (n < 0)
            n = 0;
        float x = lx;
        for (int i = 0; i < 7; i++)
        {
            if (i != 4)
            {
                drawLetter_6(model, n % 10, x, y, s, LetterDirection.TO_RIGHT, cl, color);
                n = n / (10);
            }
            else
            {
                drawLetter_6(model, n % 6, x, y, s, LetterDirection.TO_RIGHT, cl, color);
                n = n / (6);
            }

            if (((i & 1) == 1) || (i == 0))
            {
                switch (i)
                {
                    case 3:
                    {
                        drawLetter_6(model, 41, x + s * 1.16f, y, s, LetterDirection.TO_RIGHT, cl, color);
                        break;
                    }

                    case 5:
                    {
                        drawLetter_6(model, 40, x + s * 1.16f, y, s, LetterDirection.TO_RIGHT, cl, color);
                        break;
                    }

                    default:
                    {
                        break;
                    }
                }

                x = x - (s * LETTER_WIDTH);
            }
            else
            {
                x = x - (s * LETTER_WIDTH * 1.3f);
            }

            if (n <= 0)
                break;
        }
    }

    public static void setLetter(Mesh mesh, List<float> color, int idx, int c)
    {
        float x = 0;
        float y = 0;
        float length = 0;
        float size = 0;
        float t = 0;
        float deg = 0;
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
            y = y * (0.9f);
            size = size * (1.4f);
            length = length * (1.05f);
            x = -x;
            y = y;
            deg = deg % (180);
            if (c == LINE_COLOR)
                setBoxLine(mesh, color, x, y, size, length, deg);
            else if (c == POLY_COLOR)
                setBoxPoly(mesh, color, x, y, size, length, deg);
            else
                setBox(mesh, color, x, y, size, length, deg, COLOR_RGB[c][0], COLOR_RGB[c][1], COLOR_RGB[c][2]);
            i++;
        }
    }

    public static void setBox(Mesh mesh, List<float> color, float x, float y, float width, float height, float deg, float r, float g, float b)
    {
        List<float> model = Transform.Identity();
        model = Transform.Translate(model, x - width / 2, y - height / 2, 0);
        model = Transform.Rotate(model, deg, 0, 0, 1);
        color = [r, g, b, 0.5f];
        int first1 = mesh.vertexCount();
        setBoxPart(mesh, color, model, width, height);
        mesh.Fan(first1, mesh.vertexCount() - first1);
        color = [r, g, b, 1];
        int first2 = mesh.vertexCount();
        setBoxPart(mesh, color, model, width, height);
        mesh.LineStrip(first2, mesh.vertexCount() - first2, true);
    }

    public static void setBoxLine(Mesh mesh, List<float> color, float x, float y, float width, float height, float deg)
    {
        List<float> model = Transform.Identity();
        model = Transform.Translate(model, x - width / 2, y - height / 2, 0);
        model = Transform.Rotate(model, deg, 0, 0, 1);
        int first1 = mesh.vertexCount();
        setBoxPart(mesh, color, model, width, height);
        mesh.LineStrip(first1, mesh.vertexCount() - first1, true);
    }

    public static void setBoxPoly(Mesh mesh, List<float> color, float x, float y, float width, float height, float deg)
    {
        List<float> model = Transform.Identity();
        model = Transform.Translate(model, x - width / 2, y - height / 2, 0);
        model = Transform.Rotate(model, deg, 0, 0, 1);
        int first1 = mesh.vertexCount();
        setBoxPart(mesh, color, model, width, height);
        mesh.Fan(first1, mesh.vertexCount() - first1);
    }

    public static void setBoxPart(Mesh mesh, List<float> color, List<float> model, float width, float height)
    {
        mesh.Vertex(-width / 2, 0, 0, color, model);
        mesh.Vertex(-width / 3 * 1, -height / 2, 0, color, model);
        mesh.Vertex(width / 3 * 1, -height / 2, 0, color, model);
        mesh.Vertex(width / 2, 0, 0, color, model);
        mesh.Vertex(width / 3 * 1, height / 2, 0, color, model);
        mesh.Vertex(-width / 3 * 1, height / 2, 0, color, model);
    }

    public static List<List<List<float>>> spData = [
        [
            [0, 1.15f, 0.65f, 0.3f, 0],
            [-0.6f, 0.55f, 0.65f, 0.3f, 90],
            [0.6f, 0.55f, 0.65f, 0.3f, 90],
            [-0.6f, -0.55f, 0.65f, 0.3f, 90],
            [0.6f, -0.55f, 0.65f, 0.3f, 90],
            [0, -1.15f, 0.65f, 0.3f, 0],
            [0, 0, 0, 0, 99999]
        ],
        [
            [0.5f, 0.55f, 0.65f, 0.3f, 90],
            [0.5f, -0.55f, 0.65f, 0.3f, 90],
            [0, 0, 0, 0, 99999]
        ],
        [
            [0, 1.15f, 0.65f, 0.3f, 0],
            [0.65f, 0.55f, 0.65f, 0.3f, 90],
            [0, 0, 0.65f, 0.3f, 0],
            [-0.65f, -0.55f, 0.65f, 0.3f, 90],
            [0, -1.15f, 0.65f, 0.3f, 0],
            [0, 0, 0, 0, 99999]
        ],
        [
            [0, 1.15f, 0.65f, 0.3f, 0],
            [0.65f, 0.55f, 0.65f, 0.3f, 90],
            [0, 0, 0.65f, 0.3f, 0],
            [0.65f, -0.55f, 0.65f, 0.3f, 90],
            [0, -1.15f, 0.65f, 0.3f, 0],
            [0, 0, 0, 0, 99999]
        ],
        [
            [-0.65f, 0.55f, 0.65f, 0.3f, 90],
            [0.65f, 0.55f, 0.65f, 0.3f, 90],
            [0, 0, 0.65f, 0.3f, 0],
            [0.65f, -0.55f, 0.65f, 0.3f, 90],
            [0, 0, 0, 0, 99999]
        ],
        [
            [0, 1.15f, 0.65f, 0.3f, 0],
            [-0.65f, 0.55f, 0.65f, 0.3f, 90],
            [0, 0, 0.65f, 0.3f, 0],
            [0.65f, -0.55f, 0.65f, 0.3f, 90],
            [0, -1.15f, 0.65f, 0.3f, 0],
            [0, 0, 0, 0, 99999]
        ],
        [
            [0, 1.15f, 0.65f, 0.3f, 0],
            [-0.65f, 0.55f, 0.65f, 0.3f, 90],
            [0, 0, 0.65f, 0.3f, 0],
            [-0.65f, -0.55f, 0.65f, 0.3f, 90],
            [0.65f, -0.55f, 0.65f, 0.3f, 90],
            [0, -1.15f, 0.65f, 0.3f, 0],
            [0, 0, 0, 0, 99999]
        ],
        [
            [0, 1.15f, 0.65f, 0.3f, 0],
            [0.65f, 0.55f, 0.65f, 0.3f, 90],
            [0.65f, -0.55f, 0.65f, 0.3f, 90],
            [0, 0, 0, 0, 99999]
        ],
        [
            [0, 1.15f, 0.65f, 0.3f, 0],
            [-0.65f, 0.55f, 0.65f, 0.3f, 90],
            [0.65f, 0.55f, 0.65f, 0.3f, 90],
            [0, 0, 0.65f, 0.3f, 0],
            [-0.65f, -0.55f, 0.65f, 0.3f, 90],
            [0.65f, -0.55f, 0.65f, 0.3f, 90],
            [0, -1.15f, 0.65f, 0.3f, 0],
            [0, 0, 0, 0, 99999]
        ],
        [
            [0, 1.15f, 0.65f, 0.3f, 0],
            [-0.65f, 0.55f, 0.65f, 0.3f, 90],
            [0.65f, 0.55f, 0.65f, 0.3f, 90],
            [0, 0, 0.65f, 0.3f, 0],
            [0.65f, -0.55f, 0.65f, 0.3f, 90],
            [0, -1.15f, 0.65f, 0.3f, 0],
            [0, 0, 0, 0, 99999]
        ],
        [
            [0, 1.15f, 0.65f, 0.3f, 0],
            [-0.65f, 0.55f, 0.65f, 0.3f, 90],
            [0.65f, 0.55f, 0.65f, 0.3f, 90],
            [0, 0, 0.65f, 0.3f, 0],
            [-0.65f, -0.55f, 0.65f, 0.3f, 90],
            [0.65f, -0.55f, 0.65f, 0.3f, 90],
            [0, 0, 0, 0, 99999]
        ],
        [
            [-0.18f, 1.15f, 0.45f, 0.3f, 0],
            [-0.65f, 0.55f, 0.65f, 0.3f, 90],
            [0.45f, 0.55f, 0.65f, 0.3f, 90],
            [-0.18f, 0, 0.45f, 0.3f, 0],
            [-0.65f, -0.55f, 0.65f, 0.3f, 90],
            [0.65f, -0.55f, 0.65f, 0.3f, 90],
            [0, -1.15f, 0.65f, 0.3f, 0],
            [0, 0, 0, 0, 99999]
        ],
        [
            [0, 1.15f, 0.65f, 0.3f, 0],
            [-0.65f, 0.55f, 0.65f, 0.3f, 90],
            [-0.65f, -0.55f, 0.65f, 0.3f, 90],
            [0, -1.15f, 0.65f, 0.3f, 0],
            [0, 0, 0, 0, 99999]
        ],
        [
            [-0.15f, 1.15f, 0.45f, 0.3f, 0],
            [-0.65f, 0.55f, 0.65f, 0.3f, 90],
            [0.45f, 0.45f, 0.65f, 0.3f, 90],
            [-0.65f, -0.55f, 0.65f, 0.3f, 90],
            [0.65f, -0.55f, 0.65f, 0.3f, 90],
            [0, -1.15f, 0.65f, 0.3f, 0],
            [0, 0, 0, 0, 99999]
        ],
        [
            [0, 1.15f, 0.65f, 0.3f, 0],
            [-0.65f, 0.55f, 0.65f, 0.3f, 90],
            [0, 0, 0.65f, 0.3f, 0],
            [-0.65f, -0.55f, 0.65f, 0.3f, 90],
            [0, -1.15f, 0.65f, 0.3f, 0],
            [0, 0, 0, 0, 99999]
        ],
        [
            [0, 1.15f, 0.65f, 0.3f, 0],
            [-0.65f, 0.55f, 0.65f, 0.3f, 90],
            [0, 0, 0.65f, 0.3f, 0],
            [-0.65f, -0.55f, 0.65f, 0.3f, 90],
            [0, 0, 0, 0, 99999]
        ],
        [
            [0, 1.15f, 0.65f, 0.3f, 0],
            [-0.65f, 0.55f, 0.65f, 0.3f, 90],
            [0.05f, 0, 0.3f, 0.3f, 0],
            [-0.65f, -0.55f, 0.65f, 0.3f, 90],
            [0.65f, -0.55f, 0.65f, 0.3f, 90],
            [0, -1.15f, 0.65f, 0.3f, 0],
            [0, 0, 0, 0, 99999]
        ],
        [
            [-0.65f, 0.55f, 0.65f, 0.3f, 90],
            [0.65f, 0.55f, 0.65f, 0.3f, 90],
            [0, 0, 0.65f, 0.3f, 0],
            [-0.65f, -0.55f, 0.65f, 0.3f, 90],
            [0.65f, -0.55f, 0.65f, 0.3f, 90],
            [0, 0, 0, 0, 99999]
        ],
        [
            [0, 0.55f, 0.65f, 0.3f, 90],
            [0, -0.55f, 0.65f, 0.3f, 90],
            [0, 0, 0, 0, 99999]
        ],
        [
            [0.65f, 0.55f, 0.65f, 0.3f, 90],
            [0.65f, -0.55f, 0.65f, 0.3f, 90],
            [-0.7f, -0.7f, 0.3f, 0.3f, 90],
            [0, -1.15f, 0.65f, 0.3f, 0],
            [0, 0, 0, 0, 99999]
        ],
        [
            [-0.65f, 0.55f, 0.65f, 0.3f, 90],
            [0.4f, 0.55f, 0.65f, 0.3f, 100],
            [-0.25f, 0, 0.45f, 0.3f, 0],
            [-0.65f, -0.55f, 0.65f, 0.3f, 90],
            [0.6f, -0.55f, 0.65f, 0.3f, 80],
            [0, 0, 0, 0, 99999]
        ],
        [
            [-0.65f, 0.55f, 0.65f, 0.3f, 90],
            [-0.65f, -0.55f, 0.65f, 0.3f, 90],
            [0, -1.15f, 0.65f, 0.3f, 0],
            [0, 0, 0, 0, 99999]
        ],
        [
            [-0.5f, 1.15f, 0.3f, 0.3f, 0],
            [0.1f, 1.15f, 0.3f, 0.3f, 0],
            [-0.65f, 0.55f, 0.65f, 0.3f, 90],
            [0.65f, 0.55f, 0.65f, 0.3f, 90],
            [-0.65f, -0.55f, 0.65f, 0.3f, 90],
            [0.65f, -0.55f, 0.65f, 0.3f, 90],
            [0, 0.55f, 0.65f, 0.3f, 90],
            [0, -0.55f, 0.65f, 0.3f, 90],
            [0, 0, 0, 0, 99999]
        ],
        [
            [0, 1.15f, 0.65f, 0.3f, 0],
            [-0.65f, 0.55f, 0.65f, 0.3f, 90],
            [0.65f, 0.55f, 0.65f, 0.3f, 90],
            [-0.65f, -0.55f, 0.65f, 0.3f, 90],
            [0.65f, -0.55f, 0.65f, 0.3f, 90],
            [0, 0, 0, 0, 99999]
        ],
        [
            [0, 1.15f, 0.65f, 0.3f, 0],
            [-0.65f, 0.55f, 0.65f, 0.3f, 90],
            [0.65f, 0.55f, 0.65f, 0.3f, 90],
            [-0.65f, -0.55f, 0.65f, 0.3f, 90],
            [0.65f, -0.55f, 0.65f, 0.3f, 90],
            [0, -1.15f, 0.65f, 0.3f, 0],
            [0, 0, 0, 0, 99999]
        ],
        [
            [0, 1.15f, 0.65f, 0.3f, 0],
            [-0.65f, 0.55f, 0.65f, 0.3f, 90],
            [0.65f, 0.55f, 0.65f, 0.3f, 90],
            [0, 0, 0.65f, 0.3f, 0],
            [-0.65f, -0.55f, 0.65f, 0.3f, 90],
            [0, 0, 0, 0, 99999]
        ],
        [
            [0, 1.15f, 0.65f, 0.3f, 0],
            [-0.65f, 0.55f, 0.65f, 0.3f, 90],
            [0.65f, 0.55f, 0.65f, 0.3f, 90],
            [-0.65f, -0.55f, 0.65f, 0.3f, 90],
            [0.65f, -0.55f, 0.65f, 0.3f, 90],
            [0, -1.15f, 0.65f, 0.3f, 0],
            [0.05f, -0.55f, 0.45f, 0.3f, 60],
            [0, 0, 0, 0, 99999]
        ],
        [
            [0, 1.15f, 0.65f, 0.3f, 0],
            [-0.65f, 0.55f, 0.65f, 0.3f, 90],
            [0.65f, 0.55f, 0.65f, 0.3f, 90],
            [-0.2f, 0, 0.45f, 0.3f, 0],
            [-0.65f, -0.55f, 0.65f, 0.3f, 90],
            [0.45f, -0.55f, 0.65f, 0.3f, 80],
            [0, 0, 0, 0, 99999]
        ],
        [
            [0, 1.15f, 0.65f, 0.3f, 0],
            [-0.65f, 0.55f, 0.65f, 0.3f, 90],
            [0, 0, 0.65f, 0.3f, 0],
            [0.65f, -0.55f, 0.65f, 0.3f, 90],
            [0, -1.15f, 0.65f, 0.3f, 0],
            [0, 0, 0, 0, 99999]
        ],
        [
            [-0.5f, 1.15f, 0.55f, 0.3f, 0],
            [0.5f, 1.15f, 0.55f, 0.3f, 0],
            [0.1f, 0.55f, 0.65f, 0.3f, 90],
            [0.1f, -0.55f, 0.65f, 0.3f, 90],
            [0, 0, 0, 0, 99999]
        ],
        [
            [-0.65f, 0.55f, 0.65f, 0.3f, 90],
            [0.65f, 0.55f, 0.65f, 0.3f, 90],
            [-0.65f, -0.55f, 0.65f, 0.3f, 90],
            [0.65f, -0.55f, 0.65f, 0.3f, 90],
            [0, -1.15f, 0.65f, 0.3f, 0],
            [0, 0, 0, 0, 99999]
        ],
        [
            [-0.65f, 0.55f, 0.65f, 0.3f, 90],
            [0.65f, 0.55f, 0.65f, 0.3f, 90],
            [-0.5f, -0.55f, 0.65f, 0.3f, 90],
            [0.5f, -0.55f, 0.65f, 0.3f, 90],
            [-0.1f, -1.15f, 0.45f, 0.3f, 0],
            [0, 0, 0, 0, 99999]
        ],
        [
            [-0.65f, 0.55f, 0.65f, 0.3f, 90],
            [0.65f, 0.55f, 0.65f, 0.3f, 90],
            [-0.65f, -0.55f, 0.65f, 0.3f, 90],
            [0.65f, -0.55f, 0.65f, 0.3f, 90],
            [-0.5f, -1.15f, 0.3f, 0.3f, 0],
            [0.1f, -1.15f, 0.3f, 0.3f, 0],
            [0, 0.55f, 0.65f, 0.3f, 90],
            [0, -0.55f, 0.65f, 0.3f, 90],
            [0, 0, 0, 0, 99999]
        ],
        [
            [
                -0.4f,
                0.6f,
                0.85f,
                0.3f,
                360 - 120
            ],
            [
                0.4f,
                0.6f,
                0.85f,
                0.3f,
                360 - 60
            ],
            [
                -0.4f,
                -0.6f,
                0.85f,
                0.3f,
                360 - 240
            ],
            [
                0.4f,
                -0.6f,
                0.85f,
                0.3f,
                360 - 300
            ],
            [0, 0, 0, 0, 99999]
        ],
        [
            [
                -0.4f,
                0.6f,
                0.85f,
                0.3f,
                360 - 120
            ],
            [
                0.4f,
                0.6f,
                0.85f,
                0.3f,
                360 - 60
            ],
            [-0.1f, -0.55f, 0.65f, 0.3f, 90],
            [0, 0, 0, 0, 99999]
        ],
        [
            [0, 1.15f, 0.65f, 0.3f, 0],
            [0.3f, 0.4f, 0.65f, 0.3f, 120],
            [-0.3f, -0.4f, 0.65f, 0.3f, 120],
            [0, -1.15f, 0.65f, 0.3f, 0],
            [0, 0, 0, 0, 99999]
        ],
        [
            [0, -1.15f, 0.3f, 0.3f, 0],
            [0, 0, 0, 0, 99999]
        ],
        [
            [0, -1.15f, 0.8f, 0.3f, 0],
            [0, 0, 0, 0, 99999]
        ],
        [
            [0, 0, 0.9f, 0.3f, 0],
            [0, 0, 0, 0, 99999]
        ],
        [
            [-0.5f, 0, 0.45f, 0.3f, 0],
            [0.45f, 0, 0.45f, 0.3f, 0],
            [0.1f, 0.55f, 0.65f, 0.3f, 90],
            [0.1f, -0.55f, 0.65f, 0.3f, 90],
            [0, 0, 0, 0, 99999]
        ],
        [
            [0, 1.0f, 0.4f, 0.2f, 90],
            [0, 0, 0, 0, 99999]
        ],
        [
            [-0.19f, 1.0f, 0.4f, 0.2f, 90],
            [0.2f, 1.0f, 0.4f, 0.2f, 90],
            [0, 0, 0, 0, 99999]
        ],
        [
            [0.56f, 0.25f, 1.1f, 0.3f, 90],
            [0, -1.0f, 0.3f, 0.3f, 90],
            [0, 0, 0, 0, 99999]
        ],
        [
            [0.8f, 0, 1.75f, 0.3f, 120],
            [0, 0, 0, 0, 99999]
        ]
    ];
}

static class LetterDirection
{
    public const int TO_RIGHT = 0;
    public const int TO_DOWN = 1;
    public const int TO_LEFT = 2;
    public const int TO_UP = 3;
}
