// Copyright 2004 Kenta Cho. Some rights reserved.
using Lub;

class Letter
{
    static int nextMesh = 0;
    // TODO(tcs): give meshes a value
    public static List<Mesh> meshes;
    public const float LETTER_WIDTH = 2.1f;
    public const float LETTER_HEIGHT = 3.0f;
    public const int COLOR_NUM = 4;
    public static List<List<float>> COLOR_RGB = [
        [1, 1, 1],
        [0.9f, 0.7f, 0.5f]
    ];
    public const int LETTER_NUM = 44;
    public const int DISPLAY_LIST_NUM = LETTER_NUM * COLOR_NUM;
    public static void init_0()
    {
        List<float> model = Transform.Identity(); List<float> tint = null; Mesh mesh = null; int meshIndex = 0;
        // TODO(tcs): fill this list: every item needs a value
        meshes = [];

        for (int j = 0; j < COLOR_NUM; j++)
        {
            for (int i = 0; i < LETTER_NUM; i++)
            {
                mesh = new Mesh { key = $"Letter-{nextMesh}" }; nextMesh++; meshes[meshIndex] = mesh; model = Transform.Identity(); tint = null;
                appendLetter(mesh, model, tint, i, j);
                meshIndex++;
            }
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

    public static float getHeight(float s)
    {
        return s * LETTER_HEIGHT;
    }

    public static void drawLetter_6(List<float> model, List<float> tint, Blend? blend, GfxCull cull, float lineWidth, int n, float x, float y, float s, float d, int c)
    {
        List<float> parent1 = model;
        model = Transform.Translate(model, x, y, 0);
        model = Transform.Scale(model, s, s, s);
        model = Transform.Rotate(model, d, 0, 0, 1);
        { Mesh shape2 = meshes[n + c * LETTER_NUM]; if (shape2.count() > 0) TtRender.Draw(shape2, model, tint, lineWidth, blend, cull); }
        model = parent1;
    }

    public static void drawLetterRev(List<float> model, List<float> tint, Blend? blend, GfxCull cull, float lineWidth, int n, float x, float y, float s, float d, int c)
    {
        List<float> parent1 = model;
        model = Transform.Translate(model, x, y, 0);
        model = Transform.Scale(model, s, -s, s);
        model = Transform.Rotate(model, d, 0, 0, 1);
        { Mesh shape2 = meshes[n + c * LETTER_NUM]; if (shape2.count() > 0) TtRender.Draw(shape2, model, tint, lineWidth, blend, cull); }
        model = parent1;
    }

    // TODO(tcs): there is no char: a character is a string (s.Chars()), its number an int (s.CodeAt(at))
    public static int convertCharToInt(char c)
    {
        int idx = 0;
        if ((c >= '0') && (c <= '9'))
        {
            idx = c - '0';
        }
        else if ((c >= 'A') && (c <= 'Z'))
        {
            idx = c - 'A' + 10;
        }
        else if ((c >= 'a') && (c <= 'z'))
        {
            idx = c - 'a' + 10;
        }
        else if (c == '.')
        {
            idx = 36;
        }
        else if (c == '-')
        {
            idx = 38;
        }
        else if (c == '+')
        {
            idx = 39;
        }
        else if (c == '_')
        {
            idx = 37;
        }
        else if (c == '!')
        {
            idx = 42;
        }
        else if (c == '/')
        {
            idx = 43;
        }

        return idx;
    }

    public static void drawString(List<float> model, List<float> tint, Blend? blend, GfxCull cull, float lineWidth, string str, float lx, float y, float s, int d = LetterDirection.TO_RIGHT, int cl = 0, bool rev = false, float od = 0)
    {
        lx = lx + (LETTER_WIDTH * s / 2);
        y = y + (LETTER_HEIGHT * s / 2);
        float x = lx;
        int idx = 0;
        float ld = 0;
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

        ld = ld + (od);
        var strBytes = str;
        for (int ci = 0; ci < strBytes.ByteCount(); ci++)
        {
            // TODO(tcs): there is no char: a character is a string (s.Chars()), its number an int (s.CodeAt(at))
            char c = (char)strBytes.ByteAt(ci);
            if (c != ' ')
            {
                idx = convertCharToInt(c);
                if (rev)
                    drawLetterRev(model, tint, blend, cull, lineWidth, idx, x, y, s, ld, cl);
                else
                    drawLetter_6(model, tint, blend, cull, lineWidth, idx, x, y, s, ld, cl);
            }

            if (od == 0)
            {
                switch (d)
                {
                    case LetterDirection.TO_RIGHT:
                        x = x + (s * LETTER_WIDTH);
                        break;
                    case LetterDirection.TO_DOWN:
                        y = y + (s * LETTER_WIDTH);
                        break;
                    case LetterDirection.TO_LEFT:
                        x = x - (s * LETTER_WIDTH);
                        break;
                    case LetterDirection.TO_UP:
                        y = y - (s * LETTER_WIDTH);
                        break;
                }
            }
            else
            {
                x = x + (GameMath.cos(ld * Math.PI / 180) * s * LETTER_WIDTH);
                y = y + (GameMath.sin(ld * Math.PI / 180) * s * LETTER_WIDTH);
            }
        }
    }

    public static void drawNum(List<float> model, List<float> tint, Blend? blend, GfxCull cull, float lineWidth, int num, float lx, float y, float s, int d = LetterDirection.TO_RIGHT, int cl = 0, int dg = 0)
    {
        lx = lx + (LETTER_WIDTH * s / 2);
        y = y + (LETTER_HEIGHT * s / 2);
        int n = num;
        float x = lx;
        float ld = 0;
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

        int digit = dg;
        while (true)
        {
            drawLetter_6(model, tint, blend, cull, lineWidth, n % 10, x, y, s, ld, cl);
            switch (d)
            {
                case LetterDirection.TO_RIGHT:
                    x = x - (s * LETTER_WIDTH);
                    break;
                case LetterDirection.TO_DOWN:
                    y = y - (s * LETTER_WIDTH);
                    break;
                case LetterDirection.TO_LEFT:
                    x = x + (s * LETTER_WIDTH);
                    break;
                case LetterDirection.TO_UP:
                    y = y + (s * LETTER_WIDTH);
                    break;
            }

            n = GameMath.integer(n / (10));
            digit--;
            if ((n <= 0) && (digit <= 0))
                break;
        }
    }

    public static void drawNumSign(List<float> model, List<float> tint, Blend? blend, GfxCull cull, float lineWidth, int num, float lx, float ly, float s, int cl)
    {
        float dg = 0;
        if (num < 100)
            dg = 2;
        else if (num < 1000)
            dg = 3;
        else if (num < 10000)
            dg = 4;
        else
            dg = 5;
        float x = lx + LETTER_WIDTH * s * dg / 2;
        float y = ly + LETTER_HEIGHT * s / 2;
        int n = num;
        while (true)
        {
            drawLetterRev(model, tint, blend, cull, lineWidth, n % 10, x, y, s, 0, cl);
            x = x - (s * LETTER_WIDTH);
            n = GameMath.integer(n / (10));
            if (n <= 0)
                break;
        }
    }

    public static void drawTime(List<float> model, List<float> tint, Blend? blend, GfxCull cull, float lineWidth, int time, float lx, float y, float s, int cl = 0)
    {
        int n = time;
        if (n < 0)
            n = 0;
        float x = lx;
        for (int i = 0; i < 7; i++)
        {
            if (i != 4)
            {
                drawLetter_6(model, tint, blend, cull, lineWidth, n % 10, x, y, s, LetterDirection.TO_RIGHT, cl);
                n = GameMath.integer(n / (10));
            }
            else
            {
                drawLetter_6(model, tint, blend, cull, lineWidth, n % 6, x, y, s, LetterDirection.TO_RIGHT, cl);
                n = GameMath.integer(n / (6));
            }

            if (((i & 1) == 1) || (i == 0))
            {
                switch (i)
                {
                    case 3:
                        drawLetter_6(model, tint, blend, cull, lineWidth, 41, x + s * 1.16f, y, s, LetterDirection.TO_RIGHT, cl);
                        break;
                    case 5:
                        drawLetter_6(model, tint, blend, cull, lineWidth, 40, x + s * 1.16f, y, s, LetterDirection.TO_RIGHT, cl);
                        break;
                    default:
                        break;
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

    public static void appendLetter(Mesh mesh, List<float> model, List<float> tint, int idx, int c)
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
            if (c == 2)
                appendBoxLine(mesh, model, tint, x, y, size, length, deg);
            else if (c == 3)
                appendBoxPoly(mesh, model, tint, x, y, size, length, deg);
            else
                appendBox(mesh, model, tint, x, y, size, length, deg, COLOR_RGB[c][0], COLOR_RGB[c][1], COLOR_RGB[c][2]);
            i++;
        }
    }

    public static void appendBox(Mesh mesh, List<float> model, List<float> tint, float x, float y, float width, float height, float deg, float r, float g, float b)
    {
        List<float> parent1 = model;
        model = Transform.Translate(model, x - width / 2, y - height / 2, 0);
        model = Transform.Rotate(model, deg, 0, 0, 1);
        tint = [r, g, b, 0.5f];
        int part2 = mesh.vertexCount();
        appendBoxPart(mesh, model, tint, width, height);
        mesh.Fan(part2, mesh.vertexCount() - part2);
        tint = [r, g, b, 1];
        int part3 = mesh.vertexCount();
        appendBoxPart(mesh, model, tint, width, height);
        mesh.LineStrip(part3, mesh.vertexCount() - part3, true);
        model = parent1;
    }

    public static void appendBoxLine(Mesh mesh, List<float> model, List<float> tint, float x, float y, float width, float height, float deg)
    {
        List<float> parent1 = model;
        model = Transform.Translate(model, x - width / 2, y - height / 2, 0);
        model = Transform.Rotate(model, deg, 0, 0, 1);
        int part2 = mesh.vertexCount();
        appendBoxPart(mesh, model, tint, width, height);
        mesh.LineStrip(part2, mesh.vertexCount() - part2, true);
        model = parent1;
    }

    public static void appendBoxPoly(Mesh mesh, List<float> model, List<float> tint, float x, float y, float width, float height, float deg)
    {
        List<float> parent1 = model;
        model = Transform.Translate(model, x - width / 2, y - height / 2, 0);
        model = Transform.Rotate(model, deg, 0, 0, 1);
        int part2 = mesh.vertexCount();
        appendBoxPart(mesh, model, tint, width, height);
        mesh.Fan(part2, mesh.vertexCount() - part2);
        model = parent1;
    }

    public static void appendBoxPart(Mesh mesh, List<float> model, List<float> tint, float width, float height)
    {
        mesh.Vertex(-width / 2, 0, 0, tint, model);
        mesh.Vertex(-width / 3 * 1, -height / 2, 0, tint, model);
        mesh.Vertex(width / 3 * 1, -height / 2, 0, tint, model);
        mesh.Vertex(width / 2, 0, 0, tint, model);
        mesh.Vertex(width / 3 * 1, height / 2, 0, tint, model);
        mesh.Vertex(-width / 3 * 1, height / 2, 0, tint, model);
    }

    public static List<List<List<float>>> spData = [
        [
            [0, 1.15f, 0.65f, 0.3f, 0],
            [-0.6f, 0.55f, 0.65f, 0.3f, 90],
            [0.6f, 0.55f, 0.65f, 0.3f, 90],
            [-0.6f, -0.55f, 0.65f, 0.3f, 90],
            [0.6f, -0.55f, 0.65f, 0.3f, 90],
            [0, -1.15f, 0.65f, 0.3f, 0],
            [0, 0, 0, 0, 99999],
        ],
        [
            [0.5f, 0.55f, 0.65f, 0.3f, 90],
            [0.5f, -0.55f, 0.65f, 0.3f, 90],
            [0, 0, 0, 0, 99999],
        ],
        [
            [0, 1.15f, 0.65f, 0.3f, 0],
            [0.65f, 0.55f, 0.65f, 0.3f, 90],
            [0, 0, 0.65f, 0.3f, 0],
            [-0.65f, -0.55f, 0.65f, 0.3f, 90],
            [0, -1.15f, 0.65f, 0.3f, 0],
            [0, 0, 0, 0, 99999],
        ],
        [
            [0, 1.15f, 0.65f, 0.3f, 0],
            [0.65f, 0.55f, 0.65f, 0.3f, 90],
            [0, 0, 0.65f, 0.3f, 0],
            [0.65f, -0.55f, 0.65f, 0.3f, 90],
            [0, -1.15f, 0.65f, 0.3f, 0],
            [0, 0, 0, 0, 99999],
        ],
        [
            [-0.65f, 0.55f, 0.65f, 0.3f, 90],
            [0.65f, 0.55f, 0.65f, 0.3f, 90],
            [0, 0, 0.65f, 0.3f, 0],
            [0.65f, -0.55f, 0.65f, 0.3f, 90],
            [0, 0, 0, 0, 99999],
        ],
        [
            [0, 1.15f, 0.65f, 0.3f, 0],
            [-0.65f, 0.55f, 0.65f, 0.3f, 90],
            [0, 0, 0.65f, 0.3f, 0],
            [0.65f, -0.55f, 0.65f, 0.3f, 90],
            [0, -1.15f, 0.65f, 0.3f, 0],
            [0, 0, 0, 0, 99999],
        ],
        [
            [0, 1.15f, 0.65f, 0.3f, 0],
            [-0.65f, 0.55f, 0.65f, 0.3f, 90],
            [0, 0, 0.65f, 0.3f, 0],
            [-0.65f, -0.55f, 0.65f, 0.3f, 90],
            [0.65f, -0.55f, 0.65f, 0.3f, 90],
            [0, -1.15f, 0.65f, 0.3f, 0],
            [0, 0, 0, 0, 99999],
        ],
        [
            [0, 1.15f, 0.65f, 0.3f, 0],
            [0.65f, 0.55f, 0.65f, 0.3f, 90],
            [0.65f, -0.55f, 0.65f, 0.3f, 90],
            [0, 0, 0, 0, 99999],
        ],
        [
            [0, 1.15f, 0.65f, 0.3f, 0],
            [-0.65f, 0.55f, 0.65f, 0.3f, 90],
            [0.65f, 0.55f, 0.65f, 0.3f, 90],
            [0, 0, 0.65f, 0.3f, 0],
            [-0.65f, -0.55f, 0.65f, 0.3f, 90],
            [0.65f, -0.55f, 0.65f, 0.3f, 90],
            [0, -1.15f, 0.65f, 0.3f, 0],
            [0, 0, 0, 0, 99999],
        ],
        [
            [0, 1.15f, 0.65f, 0.3f, 0],
            [-0.65f, 0.55f, 0.65f, 0.3f, 90],
            [0.65f, 0.55f, 0.65f, 0.3f, 90],
            [0, 0, 0.65f, 0.3f, 0],
            [0.65f, -0.55f, 0.65f, 0.3f, 90],
            [0, -1.15f, 0.65f, 0.3f, 0],
            [0, 0, 0, 0, 99999],
        ],
        [
            [0, 1.15f, 0.65f, 0.3f, 0],
            [-0.65f, 0.55f, 0.65f, 0.3f, 90],
            [0.65f, 0.55f, 0.65f, 0.3f, 90],
            [0, 0, 0.65f, 0.3f, 0],
            [-0.65f, -0.55f, 0.65f, 0.3f, 90],
            [0.65f, -0.55f, 0.65f, 0.3f, 90],
            [0, 0, 0, 0, 99999],
        ],
        [
            [-0.18f, 1.15f, 0.45f, 0.3f, 0],
            [-0.65f, 0.55f, 0.65f, 0.3f, 90],
            [0.45f, 0.55f, 0.65f, 0.3f, 90],
            [-0.18f, 0, 0.45f, 0.3f, 0],
            [-0.65f, -0.55f, 0.65f, 0.3f, 90],
            [0.65f, -0.55f, 0.65f, 0.3f, 90],
            [0, -1.15f, 0.65f, 0.3f, 0],
            [0, 0, 0, 0, 99999],
        ],
        [
            [0, 1.15f, 0.65f, 0.3f, 0],
            [-0.65f, 0.55f, 0.65f, 0.3f, 90],
            [-0.65f, -0.55f, 0.65f, 0.3f, 90],
            [0, -1.15f, 0.65f, 0.3f, 0],
            [0, 0, 0, 0, 99999],
        ],
        [
            [-0.15f, 1.15f, 0.45f, 0.3f, 0],
            [-0.65f, 0.55f, 0.65f, 0.3f, 90],
            [0.45f, 0.45f, 0.65f, 0.3f, 90],
            [-0.65f, -0.55f, 0.65f, 0.3f, 90],
            [0.65f, -0.55f, 0.65f, 0.3f, 90],
            [0, -1.15f, 0.65f, 0.3f, 0],
            [0, 0, 0, 0, 99999],
        ],
        [
            [0, 1.15f, 0.65f, 0.3f, 0],
            [-0.65f, 0.55f, 0.65f, 0.3f, 90],
            [0, 0, 0.65f, 0.3f, 0],
            [-0.65f, -0.55f, 0.65f, 0.3f, 90],
            [0, -1.15f, 0.65f, 0.3f, 0],
            [0, 0, 0, 0, 99999],
        ],
        [
            [0, 1.15f, 0.65f, 0.3f, 0],
            [-0.65f, 0.55f, 0.65f, 0.3f, 90],
            [0, 0, 0.65f, 0.3f, 0],
            [-0.65f, -0.55f, 0.65f, 0.3f, 90],
            [0, 0, 0, 0, 99999],
        ],
        [
            [0, 1.15f, 0.65f, 0.3f, 0],
            [-0.65f, 0.55f, 0.65f, 0.3f, 90],
            [0.05f, 0, 0.3f, 0.3f, 0],
            [-0.65f, -0.55f, 0.65f, 0.3f, 90],
            [0.65f, -0.55f, 0.65f, 0.3f, 90],
            [0, -1.15f, 0.65f, 0.3f, 0],
            [0, 0, 0, 0, 99999],
        ],
        [
            [-0.65f, 0.55f, 0.65f, 0.3f, 90],
            [0.65f, 0.55f, 0.65f, 0.3f, 90],
            [0, 0, 0.65f, 0.3f, 0],
            [-0.65f, -0.55f, 0.65f, 0.3f, 90],
            [0.65f, -0.55f, 0.65f, 0.3f, 90],
            [0, 0, 0, 0, 99999],
        ],
        [
            [0, 0.55f, 0.65f, 0.3f, 90],
            [0, -0.55f, 0.65f, 0.3f, 90],
            [0, 0, 0, 0, 99999],
        ],
        [
            [0.65f, 0.55f, 0.65f, 0.3f, 90],
            [0.65f, -0.55f, 0.65f, 0.3f, 90],
            [-0.7f, -0.7f, 0.3f, 0.3f, 90],
            [0, -1.15f, 0.65f, 0.3f, 0],
            [0, 0, 0, 0, 99999],
        ],
        [
            [-0.65f, 0.55f, 0.65f, 0.3f, 90],
            [0.4f, 0.55f, 0.65f, 0.3f, 100],
            [-0.25f, 0, 0.45f, 0.3f, 0],
            [-0.65f, -0.55f, 0.65f, 0.3f, 90],
            [0.6f, -0.55f, 0.65f, 0.3f, 80],
            [0, 0, 0, 0, 99999],
        ],
        [
            [-0.65f, 0.55f, 0.65f, 0.3f, 90],
            [-0.65f, -0.55f, 0.65f, 0.3f, 90],
            [0, -1.15f, 0.65f, 0.3f, 0],
            [0, 0, 0, 0, 99999],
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
            [0, 0, 0, 0, 99999],
        ],
        [
            [0, 1.15f, 0.65f, 0.3f, 0],
            [-0.65f, 0.55f, 0.65f, 0.3f, 90],
            [0.65f, 0.55f, 0.65f, 0.3f, 90],
            [-0.65f, -0.55f, 0.65f, 0.3f, 90],
            [0.65f, -0.55f, 0.65f, 0.3f, 90],
            [0, 0, 0, 0, 99999],
        ],
        [
            [0, 1.15f, 0.65f, 0.3f, 0],
            [-0.65f, 0.55f, 0.65f, 0.3f, 90],
            [0.65f, 0.55f, 0.65f, 0.3f, 90],
            [-0.65f, -0.55f, 0.65f, 0.3f, 90],
            [0.65f, -0.55f, 0.65f, 0.3f, 90],
            [0, -1.15f, 0.65f, 0.3f, 0],
            [0, 0, 0, 0, 99999],
        ],
        [
            [0, 1.15f, 0.65f, 0.3f, 0],
            [-0.65f, 0.55f, 0.65f, 0.3f, 90],
            [0.65f, 0.55f, 0.65f, 0.3f, 90],
            [0, 0, 0.65f, 0.3f, 0],
            [-0.65f, -0.55f, 0.65f, 0.3f, 90],
            [0, 0, 0, 0, 99999],
        ],
        [
            [0, 1.15f, 0.65f, 0.3f, 0],
            [-0.65f, 0.55f, 0.65f, 0.3f, 90],
            [0.65f, 0.55f, 0.65f, 0.3f, 90],
            [-0.65f, -0.55f, 0.65f, 0.3f, 90],
            [0.65f, -0.55f, 0.65f, 0.3f, 90],
            [0, -1.15f, 0.65f, 0.3f, 0],
            [0.05f, -0.55f, 0.45f, 0.3f, 60],
            [0, 0, 0, 0, 99999],
        ],
        [
            [0, 1.15f, 0.65f, 0.3f, 0],
            [-0.65f, 0.55f, 0.65f, 0.3f, 90],
            [0.65f, 0.55f, 0.65f, 0.3f, 90],
            [-0.2f, 0, 0.45f, 0.3f, 0],
            [-0.65f, -0.55f, 0.65f, 0.3f, 90],
            [0.45f, -0.55f, 0.65f, 0.3f, 80],
            [0, 0, 0, 0, 99999],
        ],
        [
            [0, 1.15f, 0.65f, 0.3f, 0],
            [-0.65f, 0.55f, 0.65f, 0.3f, 90],
            [0, 0, 0.65f, 0.3f, 0],
            [0.65f, -0.55f, 0.65f, 0.3f, 90],
            [0, -1.15f, 0.65f, 0.3f, 0],
            [0, 0, 0, 0, 99999],
        ],
        [
            [-0.5f, 1.15f, 0.55f, 0.3f, 0],
            [0.5f, 1.15f, 0.55f, 0.3f, 0],
            [0.1f, 0.55f, 0.65f, 0.3f, 90],
            [0.1f, -0.55f, 0.65f, 0.3f, 90],
            [0, 0, 0, 0, 99999],
        ],
        [
            [-0.65f, 0.55f, 0.65f, 0.3f, 90],
            [0.65f, 0.55f, 0.65f, 0.3f, 90],
            [-0.65f, -0.55f, 0.65f, 0.3f, 90],
            [0.65f, -0.55f, 0.65f, 0.3f, 90],
            [0, -1.15f, 0.65f, 0.3f, 0],
            [0, 0, 0, 0, 99999],
        ],
        [
            [-0.65f, 0.55f, 0.65f, 0.3f, 90],
            [0.65f, 0.55f, 0.65f, 0.3f, 90],
            [-0.5f, -0.55f, 0.65f, 0.3f, 90],
            [0.5f, -0.55f, 0.65f, 0.3f, 90],
            [-0.1f, -1.15f, 0.45f, 0.3f, 0],
            [0, 0, 0, 0, 99999],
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
            [0, 0, 0, 0, 99999],
        ],
        [
            [-0.4f, 0.6f, 0.85f, 0.3f, 360 - 120],
            [0.4f, 0.6f, 0.85f, 0.3f, 360 - 60],
            [-0.4f, -0.6f, 0.85f, 0.3f, 360 - 240],
            [0.4f, -0.6f, 0.85f, 0.3f, 360 - 300],
            [0, 0, 0, 0, 99999],
        ],
        [
            [-0.4f, 0.6f, 0.85f, 0.3f, 360 - 120],
            [0.4f, 0.6f, 0.85f, 0.3f, 360 - 60],
            [-0.1f, -0.55f, 0.65f, 0.3f, 90],
            [0, 0, 0, 0, 99999],
        ],
        [
            [0, 1.15f, 0.65f, 0.3f, 0],
            [0.3f, 0.4f, 0.65f, 0.3f, 120],
            [-0.3f, -0.4f, 0.65f, 0.3f, 120],
            [0, -1.15f, 0.65f, 0.3f, 0],
            [0, 0, 0, 0, 99999],
        ],
        [
            [0, -1.15f, 0.3f, 0.3f, 0],
            [0, 0, 0, 0, 99999],
        ],
        [
            [0, -1.15f, 0.8f, 0.3f, 0],
            [0, 0, 0, 0, 99999],
        ],
        [
            [0, 0, 0.9f, 0.3f, 0],
            [0, 0, 0, 0, 99999],
        ],
        [
            [-0.5f, 0, 0.45f, 0.3f, 0],
            [0.45f, 0, 0.45f, 0.3f, 0],
            [0.1f, 0.55f, 0.65f, 0.3f, 90],
            [0.1f, -0.55f, 0.65f, 0.3f, 90],
            [0, 0, 0, 0, 99999],
        ],
        [
            [0, 1.0f, 0.4f, 0.2f, 90],
            [0, 0, 0, 0, 99999],
        ],
        [
            [-0.19f, 1.0f, 0.4f, 0.2f, 90],
            [0.2f, 1.0f, 0.4f, 0.2f, 90],
            [0, 0, 0, 0, 99999],
        ],
        [
            [0.56f, 0.25f, 1.1f, 0.3f, 90],
            [0, -1.0f, 0.3f, 0.3f, 90],
            [0, 0, 0, 0, 99999],
        ],
        [
            [0.8f, 0, 1.75f, 0.3f, 120],
            [0, 0, 0, 0, 99999],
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
