// Copyright 2006 Kenta Cho. Some rights reserved.
using Lub;

class Field
{
    public const float GRAVITY = 4.2f;
    public const float EYE_POS_Y = -2.5f;
    public const float EYE_POS_Z = 15f;
    public static Rand rand = new Rand { };
    public Vector _size = new Vector { x = 20, y = 15 };
    public Vector eyePos = new Vector { };
    public Vector eyePosSize = new Vector { x = 20 - 12, y = 15 - 9 };
    public Wall floorWall = new Wall { };
    // 始めに描くときに作る。
    static readonly Mesh fieldMesh = new Mesh { key = "field" };
    static readonly Mesh overlayMesh = new Mesh { key = "overlay-bars" };
    static readonly Mesh glyphQuad = new Mesh { key = "title-glyph" };
    public int cnt = 0;
    public static void setRandSeed(int seed)
    {
        rand.setSeed(seed);
    }

    public void start_0()
    {
                floorWall.ode.setWithoutBody();
        ShapeGroup s = new ShapeGroup { };
        s.addShape(Square.Make(9999999, 0, 0, _size.x * 2, _size.y * 2, -6, 10));
        s.setGeom(floorWall, Game.manager.world.space);
        cnt = 0;
        eyePos.y = 0;
        eyePos.x = eyePos.y;
    }

    public void clear()
    {
        floorWall.ode.remove_0();
    }

    public void move_0()
    {
        var starParticles = Game.manager.starParticles;
        cnt--;
        if (cnt < 0)
        {
            if (starParticles.getInstance() is { } sp)
            {
                float sz = 0.25f + rand.nextFloat(0.5f);
                float x = 0;
                float y = 0;
                if (rand.nextInt(2) == 0)
                {
                    x = rand.nextSignedFloat(_size.x * 2.0f);
                    y = _size.y + rand.nextFloat(_size.y) * 1.5f;
                    if (rand.nextInt(2) == 0)
                        y *= -1;
                }
                else
                {
                    x = _size.x + rand.nextFloat(_size.x) * 1.5f;
                    if (rand.nextInt(2) == 0)
                        x *= -1;
                    y = rand.nextSignedFloat(_size.y * 2.0f);
                }

                sp.setUp(x, y, 16, (0.05f + rand.nextFloat(0.05f)) / sz, sz);
            }

            cnt = 3;
        }

        setEyePos();
    }

    public void setEyePos()
    {
        var ship = Game.manager.ship;
        float tx = ship.pos().x;
        float ty = ship.pos().y;
        if (checkInField_1_Vector3(ship.pos()))
        {
            if (tx < -eyePosSize.x)
                tx = -eyePosSize.x;
            else if (tx > eyePosSize.x)
                tx = eyePosSize.x;
            if (ty < -eyePosSize.y)
                ty = -eyePosSize.y;
            else if (ty > eyePosSize.y)
                ty = eyePosSize.y;
        }

        eyePos.x += (tx - eyePos.x) * 0.05f;
        eyePos.y += (ty - eyePos.y) * 0.05f;
    }

    public List<float> setLookAt() { return Transform.LookAt(Transform.Perspective(), eyePos.x, eyePos.y + EYE_POS_Y, EYE_POS_Z, eyePos.x, eyePos.y, 0, 0, 1, 0); }

    public List<float> setLookAtTitle() { return Transform.LookAt(Transform.Perspective(), 0, EYE_POS_Y, EYE_POS_Z, 0, 0, 0, 0, 1, 0); }

    public void draw(List<float> model, List<float> tint, Blend? blend)
    {
        if (fieldMesh.count() == 0)
        {
            int part1 = fieldMesh.vertexCount();
            for (int z = 0; z > -8; z--)
            {
                float a = 1;
                if (z < 0)
                    a = 0.8f + z * 0.05f;
                appendSquare(-_size.x, -_size.y, _size.x * 2, _size.y * 2, z, a);
            }

            for (float w = 0.98f; w < 1.0f; w += 0.0033f)
                appendSquare(-_size.x * w, -_size.y * w, _size.x * w * 2, _size.y * w * 2, 0, 0.9f);
            for (float x = -0.9f; x < 1.0f; x += 0.1f)
            {
                fieldMesh.Vertex(_size.x * x, -_size.y, 0, [1, 1, 1, 1]);
                fieldMesh.Vertex(_size.x * x, -_size.y, -8, [0.4f, 0.4f, 0.4f, 1]);
                fieldMesh.Vertex(_size.x * x, _size.y, 0, [1, 1, 1, 1]);
                fieldMesh.Vertex(_size.x * x, _size.y, -8, [0.4f, 0.4f, 0.4f, 1]);
            }

            for (float y = -1; y < 1.1f; y += 0.1f)
            {
                fieldMesh.Vertex(-_size.x, _size.y * y, 0, [1, 1, 1, 1]);
                fieldMesh.Vertex(-_size.x, _size.y * y, -8, [0.4f, 0.4f, 0.4f, 1]);
                fieldMesh.Vertex(_size.x, _size.y * y, 0, [1, 1, 1, 1]);
                fieldMesh.Vertex(_size.x, _size.y * y, -8, [0.4f, 0.4f, 0.4f, 1]);
            }

            for (int vi = part1; vi + 1 < fieldMesh.vertexCount(); vi += 2) fieldMesh.Line(vi, vi + 1);
        }

        Gfx.Draw(Game.shader, fieldMesh.count(), fieldMesh.Bindings(model, tint, 1),
            new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = blend });
    }

    public void appendSquare(float x, float y, float w, float h, float z, float a)
    {
        LinePoint.appendLine(fieldMesh, x, y, z, x + w, y, z, a);
        LinePoint.appendLine(fieldMesh, x + w, y, z, x + w, y + h, z, a);
        LinePoint.appendLine(fieldMesh, x + w, y + h, z, x, y + h, z, a);
        LinePoint.appendLine(fieldMesh, x, y + h, z, x, y, z, a);
    }

    public static readonly List<List<float>> OVERLAY_BAR_POS = [
        [
            370,
            466,
            0,
            7
        ],
        [
            615,
            466,
            0,
            7
        ],
        [
            631,
            450,
            7,
            0
        ],
        [
            631,
            30,
            7,
            0
        ],
        [
            615,
            14,
            0,
            -7
        ],
        [
            25,
            14,
            0,
            -7
        ],
        [
            9,
            30,
            -7,
            0
        ],
        [
            9,
            450,
            -7,
            0
        ],
        [
            25,
            466,
            0,
            7
        ],
        [
            270,
            466,
            0,
            7
        ]
    ];
    public void drawOverlay(List<float> tint, Blend? blend, string key)
    {
        var gameManager = Game.manager;
        var model = Transform.Ortho();
        gameManager.drawState(model, tint, blend, $"{key}-drawState-1");
        if (overlayMesh.count() == 0)
        {
            for (int i = 1; i < OVERLAY_BAR_POS.Count; i++)
            {
                float x1 = OVERLAY_BAR_POS[i - 1][0];
                float y1 = OVERLAY_BAR_POS[i - 1][1];
                float ox1 = OVERLAY_BAR_POS[i - 1][2];
                float oy1 = OVERLAY_BAR_POS[i - 1][3];
                float x2 = OVERLAY_BAR_POS[i][0];
                float y2 = OVERLAY_BAR_POS[i][1];
                float ox2 = OVERLAY_BAR_POS[i][2];
                float oy2 = OVERLAY_BAR_POS[i][3];
                List<float> red = [1, 0, 0, 1];
                overlayMesh.Vertex(x1 - ox1, y1 - oy1, 0, red);
                overlayMesh.Vertex(x2 - ox2, y2 - oy2, 0, red);
                overlayMesh.Vertex(x2 + ox2, y2 + oy2, 0, red);
                overlayMesh.Vertex(x1 + ox1, y1 + oy1, 0, red);
                ox1 *= 0.5f;
                oy1 *= 0.5f;
                ox2 *= 0.5f;
                oy2 *= 0.5f;
                List<float> white = [1, 1, 1, 1];
                overlayMesh.Vertex(x1 - ox1, y1 - oy1, 0, white);
                overlayMesh.Vertex(x2 - ox2, y2 - oy2, 0, white);
                overlayMesh.Vertex(x2 + ox2, y2 + oy2, 0, white);
                overlayMesh.Vertex(x1 + ox1, y1 + oy1, 0, white);
            }

            overlayMesh.Quads(0, overlayMesh.vertexCount());
        }

        Gfx.Draw(Game.shader, overlayMesh.count(), overlayMesh.Bindings(model, tint, 1),
            new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = GlBlend.SrcAlphaOneMinusSrcAlpha });
        float x = 285;
        float y = 465;
        float lsz = 26;
        float lof = 20;
        for (int i_1 = 0; i_1 < 5; i_1++)
        {
            drawLetter_4(model, [1, 1, 1, 1], GlBlend.DstColorZero, i_1, x, y, lsz, true);
            drawLetter_4(model, [1, 0, 0, 1], GlBlend.OneOne, i_1, x, y, lsz, false);
            drawLetter_4(model, [1, 1, 1, 1], GlBlend.OneOne, i_1, x, y, lsz, false);
            if (i_1 == 0)
                x += lof * 1.0f;
            else
                x += lof * 0.9f;
        }
    }

    public void drawLetter_4(List<float> model, List<float> tint, Blend? blend, int i, float cx, float cy, float width, bool mask)
    {
        if (glyphQuad.count() == 0)
        {
            glyphQuad.Vertex(-0.5f, -0.5f, 0, [0, 0, 0, 1]);
            glyphQuad.Vertex(0.5f, -0.5f, 0, [1, 0, 0, 1]);
            glyphQuad.Vertex(0.5f, 0.5f, 0, [1, 1, 0, 1]);
            glyphQuad.Vertex(-0.5f, 0.5f, 0, [0, 1, 0, 1]);
            glyphQuad.Quads(0, 4);
        }

        model = Transform.Scale(Transform.Translate(model, cx, cy, 0), width, width, 1);
        Gfx.Draw(Game.shader, glyphQuad.count(), glyphQuad.Bindings(model, mask ? [1, 1, 1, 1] : tint, 1, 0, mask ? McdData.masks[i] : McdData.images[i]),
            new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = blend });
    }

    public bool checkInField_1_Vector(Vector p)
    {
        return _size.contains_2(p);
    }

    public bool checkInField_2(float x, float y)
    {
        return _size.contains_3(x, y);
    }

    public bool checkInField_1_Vector3(Vector3 p)
    {
        return (_size.contains_3(p.x, p.y) && GameMath.fabs(p.z) < 1);
    }

    public Vector size()
    {
        return _size;
    }
}

// 床。動かず、body を持たない。
class Wall
{
    public OdeBody ode = new OdeBody { };
}
