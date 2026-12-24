// Copyright 2003 Kenta Cho. All rights reserved.
using Lub;

class LetterRender
{
    // TODO(tcs): give meshes a value
    public static List<Mesh> meshes;
    public static void appendBoxSolid(Mesh mesh, List<float> model, List<float> tint, float x, float y, float width, float height)
    {
        int part1 = mesh.vertexCount();
        mesh.Vertex(x, y, 0, tint, model);
        mesh.Vertex(x + width, y, 0, tint, model);
        mesh.Vertex(x + width, y + height, 0, tint, model);
        mesh.Vertex(x, y + height, 0, tint, model);
        mesh.Quads(part1, mesh.vertexCount() - part1);
    }

    public static void appendBoxLine(Mesh mesh, List<float> model, List<float> tint, float x, float y, float width, float height)
    {
        int part1 = mesh.vertexCount();
        mesh.Vertex(x, y, 0, tint, model);
        mesh.Vertex(x + width, y, 0, tint, model);
        mesh.Vertex(x + width, y + height, 0, tint, model);
        mesh.Vertex(x, y + height, 0, tint, model);
        mesh.LineStrip(part1, mesh.vertexCount() - part1, true);
    }

    public static void drawLetter(List<float> model, List<float> tint, Blend? blend, int n, float x, float y, float s)
    {
        List<float> parent1 = model;
        model = Transform.Translate(model, x, y, 0);
        model = Transform.Scale(model, s, s, s);
        { Mesh shape2 = meshes[n]; if (shape2.count() > 0) Gfx.Draw(Game.shader, shape2.count(), shape2.Bindings(model, tint, 1, 0, null, 640, 480),
            new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = blend }); }
        model = parent1;
    }

    public static void drawLetterReverse(List<float> model, List<float> tint, Blend? blend, int n, float x, float y, float s)
    {
        List<float> parent1 = model;
        model = Transform.Translate(model, x, y, 0);
        model = Transform.Scale(model, s, -s, s);
        { Mesh shape2 = meshes[n]; if (shape2.count() > 0) Gfx.Draw(Game.shader, shape2.count(), shape2.Bindings(model, tint, 1, 0, null, 640, 480),
            new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = blend }); }
        model = parent1;
    }

    public static void drawString(List<float> model, List<float> tint, Blend? blend, string str, float lx, float y, float s)
    {
        float x = lx;
        var strBytes = str;
        for (int i = 0; i < strBytes.ByteCount(); i++)
        {
            string c = AsciiText.At(strBytes, i);
            if (c != " ")
            {
                int idx = AsciiText.IndexOf("0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ._-+", c);
                if (idx < 0)
                {
                    idx = AsciiText.IndexOf("abcdefghijklmnopqrstuvwxyz", c);
                    idx = idx < 0 ? 37 : idx + 10;
                }

                drawLetter(model, tint, blend, idx, x, y, s);
            }

            x = x + (s * 1.7f);
        }
    }

    public static void drawNum(List<float> model, List<float> tint, Blend? blend, int num, float lx, float y, float s)
    {
        int n = num;
        float x = lx;
        while (true)
        {
            drawLetter(model, tint, blend, n % 10, x, y, s);
            x = x - (s * 1.7f);
            n = GameMath.integer(n / (10));
            if (n <= 0)
                break;
        }
    }

    public static void drawNumReverse(List<float> model, List<float> tint, Blend? blend, int num, float lx, float y, float s)
    {
        int n = num;
        float x = lx;
        while (true)
        {
            drawLetterReverse(model, tint, blend, n % 10, x, y, s);
            x = x - (s * 1.7f);
            n = GameMath.integer(n / (10));
            if (n <= 0)
                break;
        }
    }

    public static void drawTime(List<float> model, List<float> tint, Blend? blend, int time, float lx, float y, float s)
    {
        int n = time;
        float x = lx;
        for (int i = 0; i < 7; i++)
        {
            if (i != 4)
            {
                drawLetter(model, tint, blend, n % 10, x, y, s);
                n = GameMath.integer(n / (10));
            }
            else
            {
                drawLetter(model, tint, blend, n % 6, x, y, s);
                n = GameMath.integer(n / (6));
            }

            if ((i & 1) == 1 || i == 0)
            {
                switch (i)
                {
                    case 3:
                        drawLetter(model, tint, blend, 41, x + s * 1.16f, y, s);
                        break;
                    case 5:
                        drawLetter(model, tint, blend, 40, x + s * 1.16f, y, s);
                        break;
                    default:
                        break;
                }

                x = x - (s * 1.7f);
            }
            else
            {
                x = x - (s * 2.2f);
            }

            if (n <= 0)
                break;
        }
    }

    public static void appendBox(Mesh mesh, List<float> model, List<float> tint, float x, float y, float width, float height)
    {
        tint = [1, 1, 1, 0.5f];
        appendBoxSolid(mesh, model, tint, x - width, y - height, width * 2, height * 2);
        tint = [1, 1, 1, 1];
        appendBoxLine(mesh, model, tint, x - width, y - height, width * 2, height * 2);
    }

    public static void appendLetter(Mesh mesh, List<float> model, List<float> tint, int idx)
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
            deg = GameMath.integer(spData[idx][i][4]);
            if (deg > 99990)
                break;
            x = -spData[idx][i][0];
            y = -spData[idx][i][1];
            size = spData[idx][i][2];
            length = spData[idx][i][3];
            size = size * (0.66f);
            length = length * (0.6f);
            x = -x;
            y = y;
            deg = deg % (180);
            if (deg <= 45 || deg > 135)
                appendBox(mesh, model, tint, x, y, size, length);
            else
                appendBox(mesh, model, tint, x, y, length, size);
            i++;
        }
    }

    public static void createMeshes()
    {
        // TODO(tcs): fill this list: every item needs a value
        meshes = []; Mesh mesh = null; List<float> model = Transform.Identity(); List<float> tint = null;
        for (int i = 0; i < 42; i++)
        {
            mesh = new Mesh { key = $"LetterRender-{i}" }; meshes[i] = mesh;
            appendLetter(mesh, model, tint, i);

        }
    }

    public static void deleteMeshes() { meshes = null; }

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
            [0, 0.55f, 0.65f, 0.3f, 90],
            [0, -0.55f, 0.65f, 0.3f, 90],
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
            [-0.1f, 1.15f, 0.45f, 0.3f, 0],
            [-0.65f, 0.55f, 0.65f, 0.3f, 90],
            [0.45f, 0.55f, 0.65f, 0.3f, 90],
            [-0.1f, 0, 0.45f, 0.3f, 0],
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
            [-0.1f, 1.15f, 0.45f, 0.3f, 0],
            [-0.65f, 0.55f, 0.65f, 0.3f, 90],
            [0.45f, 0.4f, 0.65f, 0.3f, 90],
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
            [0.25f, 0, 0.25f, 0.3f, 0],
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
            [-0.65f, 0.55f, 0.65f, 0.3f, 90],
            [-0.65f, -0.55f, 0.65f, 0.3f, 90],
            [0.65f, -0.75f, 0.25f, 0.3f, 90],
            [0, -1.15f, 0.65f, 0.3f, 0],
            [0, 0, 0, 0, 99999],
        ],
        [
            [-0.65f, 0.55f, 0.65f, 0.3f, 90],
            [0.45f, 0.55f, 0.65f, 0.3f, 90],
            [-0.1f, 0, 0.45f, 0.3f, 0],
            [-0.65f, -0.55f, 0.65f, 0.3f, 90],
            [0.65f, -0.55f, 0.65f, 0.3f, 90],
            [0, 0, 0, 0, 99999],
        ],
        [
            [-0.65f, 0.55f, 0.65f, 0.3f, 90],
            [-0.65f, -0.55f, 0.65f, 0.3f, 90],
            [0, -1.15f, 0.65f, 0.3f, 0],
            [0, 0, 0, 0, 99999],
        ],
        [
            [-0.3f, 1.15f, 0.25f, 0.3f, 0],
            [0.3f, 1.15f, 0.25f, 0.3f, 0],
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
            [0.2f, -0.6f, 0.45f, 0.3f, 360 - 300],
            [0, 0, 0, 0, 99999],
        ],
        [
            [0, 1.15f, 0.65f, 0.3f, 0],
            [-0.65f, 0.55f, 0.65f, 0.3f, 90],
            [0.65f, 0.55f, 0.65f, 0.3f, 90],
            [-0.1f, 0, 0.45f, 0.3f, 0],
            [-0.65f, -0.55f, 0.65f, 0.3f, 90],
            [0.45f, -0.55f, 0.65f, 0.3f, 90],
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
            [-0.4f, 1.15f, 0.45f, 0.3f, 0],
            [0.4f, 1.15f, 0.45f, 0.3f, 0],
            [0, 0.55f, 0.65f, 0.3f, 90],
            [0, -0.55f, 0.65f, 0.3f, 90],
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
            [0, -1.15f, 0.45f, 0.3f, 0],
            [0, 0, 0, 0, 99999],
        ],
        [
            [-0.65f, 0.55f, 0.65f, 0.3f, 90],
            [0.65f, 0.55f, 0.65f, 0.3f, 90],
            [-0.65f, -0.55f, 0.65f, 0.3f, 90],
            [0.65f, -0.55f, 0.65f, 0.3f, 90],
            [-0.3f, -1.15f, 0.25f, 0.3f, 0],
            [0.3f, -1.15f, 0.25f, 0.3f, 0],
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
            [0, -0.55f, 0.65f, 0.3f, 90],
            [0, 0, 0, 0, 99999],
        ],
        [
            [0, 1.15f, 0.65f, 0.3f, 0],
            [0.35f, 0.5f, 0.65f, 0.3f, 360 - 60],
            [-0.35f, -0.5f, 0.65f, 0.3f, 360 - 240],
            [0, -1.15f, 0.65f, 0.3f, 0],
            [0, 0, 0, 0, 99999],
        ],
        [
            [0, -1.15f, 0.05f, 0.3f, 0],
            [0, 0, 0, 0, 99999],
        ],
        [
            [0, -1.15f, 0.65f, 0.3f, 0],
            [0, 0, 0, 0, 99999],
        ],
        [
            [0, 0, 0.65f, 0.3f, 0],
            [0, 0, 0, 0, 99999],
        ],
        [
            [-0.4f, 0, 0.45f, 0.3f, 0],
            [0.4f, 0, 0.45f, 0.3f, 0],
            [0, 0.55f, 0.65f, 0.3f, 90],
            [0, -0.55f, 0.65f, 0.3f, 90],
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
        ]
    ];
}
