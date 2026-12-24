// Copyright 2006 Kenta Cho. Some rights reserved.
using Lub;

class Field
{
    public const float PIT_SIZE_Y_RATIO = 12.0f;
    public const float CIRCLE_RADIUS = 64.0f;
    public const float EYE_POS_DIST_RATIO = 1.25f;
    public const float X_EXPANSION_RATIO = 1.0f;
    public const float SIDEWALL_WIDTH = 145;
    public const float TORUS_Y = -24.0f;
    public required Frame frame;
    public Vector _size = new Vector { };
    public Vector _outerSize = new Vector { };
    // TODO(tcs): give _eyePos a value
    public Vector3 _eyePos;
    public float eyeDeg = 0;
    // TODO(tcs): give circlePos a value
    public Vector3 circlePos;
    public int cnt = 0;
    Mesh sidewall = new Mesh { key = "sidewall" };
    public static Field Make(Frame frame)
    {
        // TODO(tcs): give wallColor its value where it is declared
        List<float> wallColor;
        wallColor = [0.25f, 0.25f, 0.25f, 0.5f];
        var field = new Field { frame = frame };
        field.sidewall.Vertex(0, 0, 0, wallColor);
        field.sidewall.Vertex(SIDEWALL_WIDTH, 0, 0, wallColor);
        field.sidewall.Vertex(SIDEWALL_WIDTH, 480, 0, wallColor);
        field.sidewall.Vertex(0, 480, 0, wallColor);
        field.sidewall.Vertex(640, 0, 0, wallColor);
        field.sidewall.Vertex(640 - SIDEWALL_WIDTH, 0, 0, wallColor);
        field.sidewall.Vertex(640 - SIDEWALL_WIDTH, 480, 0, wallColor);
        field.sidewall.Vertex(640, 480, 0, wallColor);
        wallColor = [1.0f, 1.0f, 1.0f, 0.8f];
        field.sidewall.Vertex(SIDEWALL_WIDTH, 0, 0, wallColor);
        field.sidewall.Vertex(SIDEWALL_WIDTH, 480, 0, wallColor);
        field.sidewall.Vertex(640 - SIDEWALL_WIDTH, 0, 0, wallColor);
        field.sidewall.Vertex(640 - SIDEWALL_WIDTH, 480, 0, wallColor);
        field.sidewall.Quads(0, 8);
        field.sidewall.Line(8, 9);
        field.sidewall.Line(10, 11);
        field._size = new Vector { x = 12, y = 12 };
        field._outerSize = new Vector { x = 13, y = 13 };
        field._eyePos = new Vector3 { };
        field.circlePos = new Vector3 { };
        field.set_0();
        return field;
    }

    public void set_0()
    {
        {
            {
                _eyePos.z = 0;
                _eyePos.y = _eyePos.z;
            }

            _eyePos.x = _eyePos.y;
        }

        eyeDeg = 0;
        cnt = 0;
    }

    public bool contains_1(Vector p)
    {
        return contains_2(p.x, p.y);
    }

    public bool contains_2(float x, float y)
    {
        return _size.contains_3(x, y);
    }

    public bool containsOuter_1(Vector p)
    {
        return containsOuter_2(p.x, p.y);
    }

    public bool containsOuter_2(float x, float y)
    {
        return _outerSize.contains_3(x, y);
    }

    public bool containsOuterY(float y)
    {
        return (((y >= -_outerSize.y)) && ((y <= _outerSize.y)));
    }

    public bool containsIncludingPit(Vector p)
    {
        return (((p.y >= -_outerSize.y)) && ((p.y <= _size.y * PIT_SIZE_Y_RATIO * 1.1f)));
    }

    public float normalizeX(float x)
    {
        float rx = x;
        float hd = CIRCLE_RADIUS * Math.PI / X_EXPANSION_RATIO;
        if (rx < -hd)
            rx = hd * 2 - (-rx % (hd * 2));
        return (rx + hd) % (hd * 2) - hd;
    }

    public float calcCircularDist_2(Vector p1, Vector p2)
    {
        float ax = GameMath.fabs(normalizeX(p1.x - p2.x));
        float ay = GameMath.fabs(p1.y - p2.y);
        if (ax > ay)
            return ax + ay / 2;
        else
            return ay + ax / 2;
    }

    public float circularDistance()
    {
        return CIRCLE_RADIUS * Math.PI * 2 / X_EXPANSION_RATIO;
    }

    public Vector3 calcCircularPos_1(Vector p)
    {
        return calcCircularPos_2(p.x, p.y);
    }

    public Vector3 calcCircularPos_2(float x, float y)
    {
        float d = calcCircularDeg(x);
        if (y < _size.y)
        {
            circlePos.x = GameMath.sin(d) * CIRCLE_RADIUS;
            circlePos.z = GameMath.cos(d) * CIRCLE_RADIUS;
            circlePos.y = y;
        }
        else if (y < _size.y * 3)
        {
            float cd = (y - _size.y) * Math.PI / 2 / (_size.y * 2);
            float cr = CIRCLE_RADIUS * (0.8f + 0.2f * GameMath.cos(cd));
            circlePos.x = GameMath.sin(d) * cr;
            circlePos.z = GameMath.cos(d) * cr;
            circlePos.y = _size.y + GameMath.sin(cd) * CIRCLE_RADIUS * 0.2f;
        }
        else if (y < _size.y * 7)
        {
            float cd = (y - _size.y * 3) * Math.PI / 2 / (_size.y * 4);
            float cr = CIRCLE_RADIUS * (0.8f - 0.4f * GameMath.sin(cd));
            circlePos.x = GameMath.sin(d) * cr;
            circlePos.z = GameMath.cos(d) * cr;
            circlePos.y = _size.y - CIRCLE_RADIUS * 0.2f + GameMath.cos(cd) * CIRCLE_RADIUS * 0.4f;
        }
        else
        {
            float cr = CIRCLE_RADIUS * 0.4f;
            circlePos.x = GameMath.sin(d) * cr;
            circlePos.z = GameMath.cos(d) * cr;
            circlePos.y = _size.y - CIRCLE_RADIUS * 0.2f - (y - _size.y * 7);
        }

        return circlePos;
    }

    public float calcCircularDeg(float x)
    {
        return x * X_EXPANSION_RATIO / CIRCLE_RADIUS;
    }

    public float calcCircularDist_1(float d)
    {
        return d * CIRCLE_RADIUS / X_EXPANSION_RATIO;
    }

    public bool checkHitDist_4(Vector pos, Vector p, Vector pp, float dist)
    {
        float bmvx = 0;
        float bmvy = 0;
        float inaa = 0;
        bmvx = pp.x;
        bmvy = pp.y;
        bmvx = bmvx - (p.x);
        bmvy = bmvy - (p.y);
        bmvx = normalizeX(bmvx);
        inaa = bmvx * bmvx + bmvy * bmvy;
        if (inaa > 0.00001f)
        {
            float sofsx = 0;
            float sofsy = 0;
            float inab = 0;
            float hd = 0;
            sofsx = pos.x;
            sofsy = pos.y;
            sofsx = sofsx - (p.x);
            sofsy = sofsy - (p.y);
            sofsx = normalizeX(sofsx);
            inab = bmvx * sofsx + bmvy * sofsy;
            if (((inab >= 0)) && ((inab <= inaa)))
            {
                hd = sofsx * sofsx + sofsy * sofsy - inab * inab / inaa;
                if (((hd >= 0)) && ((hd <= dist)))
                    return true;
            }
        }

        return false;
    }

    public void addSlowdownRatio(float sr)
    {
        frame.addSlowdownRatio(sr);
    }

    public void setEyePos(Vector p)
    {
        eyeDeg = calcCircularDeg(p.x) * 0.25f;
        _eyePos.x = GameMath.sin(eyeDeg) * CIRCLE_RADIUS * EYE_POS_DIST_RATIO;
        _eyePos.z = GameMath.cos(eyeDeg) * CIRCLE_RADIUS * EYE_POS_DIST_RATIO;
    }

    public List<float> setLookAt()
    {
        return Transform.Translate(Transform.Rotate(Transform.Perspective(), -eyeDeg * 180 / Math.PI, 0, 1, 0), -_eyePos.x, -_eyePos.y, -_eyePos.z);
    }

    public List<float> resetLookAt()
    {
        return Transform.Translate(Transform.Perspective(), 0, 0, -1);
    }

    public List<float> beginDrawingFront()
    {
        List<float> model = Transform.Ortho(); drawSidewall(model, null, GlBlend.SrcAlphaOne); return model;
    }

    public void drawSidewall(List<float> model, List<float> color, Blend? blend)
    {
        Gfx.Draw(Game.shader, sidewall.count(), sidewall.Bindings(model, null, 1),
            new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = GlBlend.SrcAlphaOneMinusSrcAlpha });
    }

    public void move_0()
    {
        cnt++;
    }

    public void drawBack(List<float> model, List<float> color, Blend? blend)
    {
        List<float> parent1 = model;
        model = Transform.Translate(model, 0, TORUS_Y, 0);
        drawTorusShape(model, color, blend, Math.PI / 2);
        model = parent1;
    }

    public void drawFront(List<float> model, List<float> color, Blend? blend)
    {
        List<float> parent1 = model;
        model = Transform.Translate(model, 0, TORUS_Y, 0);
        drawTorusShape(model, color, blend, -Math.PI / 2);
        model = parent1;
    }

    public void drawTorusShape(List<float> model, List<float> color, Blend? blend, float d1s)
    {
        Vector3 cp = new Vector3 { };
        cp.y = 0;
        Vector3 ringOfs = new Vector3 { };
        float torusRad = CIRCLE_RADIUS * 0.9f;
        float ringRad = 0;
        float d1 = 0;
        blend = GlBlend.SrcAlphaOneMinusSrcAlpha;
        var part1 = new Mesh { key = $"Field-drawTorusShape-1-{d1s}" };
        ringRad = CIRCLE_RADIUS * 0.3f;
        d1 = d1s;
        int i = 0;
        while (i < 16)
        {
            float d2 = cnt * 0.003f;
            int j = 0;
            while (j < 16)
            {
                cp.x = GameMath.sin(d1) * torusRad;
                cp.z = GameMath.cos(d1) * torusRad;
                createRingOffset(ringOfs, cp, ringRad, d1, d2);
                color = [0.3f, 0.3f, 0.3f, 0.8f];
                part1.Vertex(ringOfs.x, ringOfs.y, ringOfs.z, color);
                createRingOffset(ringOfs, cp, ringRad, d1, d2 + Math.PI * 2 / 16);
                part1.Vertex(ringOfs.x, ringOfs.y, ringOfs.z, color);
                cp.x = GameMath.sin(d1 + Math.PI * 2 / 32) * torusRad;
                cp.z = GameMath.cos(d1 + Math.PI * 2 / 32) * torusRad;
                createRingOffset(ringOfs, cp, ringRad, d1 + Math.PI * 2 / 32, d2 + Math.PI * 2 / 16);
                part1.Vertex(ringOfs.x, ringOfs.y, ringOfs.z, color);
                createRingOffset(ringOfs, cp, ringRad, d1 + Math.PI * 2 / 32, d2);
                color = [0.3f, 0.3f, 0.3f, 0.2f];
                part1.Vertex(ringOfs.x, ringOfs.y, ringOfs.z, color);
                j++;
                d2 = d2 + (Math.PI * 2 / 16);
            }
            i++;
            d1 = d1 + (Math.PI * 2 / 32);
        }

        part1.Quads(0, part1.vertexCount());
        Gfx.Draw(Game.shader, part1.count(), part1.Bindings(model, null, 1),
            new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = blend });
        var part2 = new Mesh { key = $"Field-drawTorusShape-2-{d1s}" };
        ringRad = CIRCLE_RADIUS * 0.3f;
        color = [0.1f, 0.1f, 0.1f, 1];
        d1 = d1s;
        int i = 0;
        while (i < 16)
        {
            float d2 = cnt * 0.003f;
            int j = 0;
            while (j < 16)
            {
                cp.x = GameMath.sin(d1 + Math.PI * 2 / 32 * 0.1f) * torusRad;
                cp.z = GameMath.cos(d1 + Math.PI * 2 / 32 * 0.1f) * torusRad;
                createRingOffset(ringOfs, cp, ringRad, d1 + Math.PI * 2 / 32 * 0.1f, d2 + Math.PI * 2 / 16 * 0.1f);
                part2.Vertex(ringOfs.x, ringOfs.y, ringOfs.z, color);
                createRingOffset(ringOfs, cp, ringRad, d1 + Math.PI * 2 / 32 * 0.1f, d2 + Math.PI * 2 / 16 * 0.9f);
                part2.Vertex(ringOfs.x, ringOfs.y, ringOfs.z, color);
                cp.x = GameMath.sin(d1 + Math.PI * 2 / 32 * 0.9f) * torusRad;
                cp.z = GameMath.cos(d1 + Math.PI * 2 / 32 * 0.9f) * torusRad;
                createRingOffset(ringOfs, cp, ringRad, d1 + Math.PI * 2 / 32 * 0.9f, d2 + Math.PI * 2 / 32 * 0.1f);
                part2.Vertex(ringOfs.x, ringOfs.y, ringOfs.z, color);
                createRingOffset(ringOfs, cp, ringRad, d1 + Math.PI * 2 / 32 * 0.9f, d2 + Math.PI * 2 / 16 * 0.9f);
                part2.Vertex(ringOfs.x, ringOfs.y, ringOfs.z, color);
                j++;
                d2 = d2 + (Math.PI * 2 / 16);
            }
            i++;
            d1 = d1 + (Math.PI * 2 / 32);
        }

        part2.LineStrip(0, part2.vertexCount());
        Gfx.Draw(Game.shader, part2.count(), part2.Bindings(model, null, 1),
            new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = blend });
        blend = GlBlend.SrcAlphaOne;
    }

    public void createRingOffset(Vector3 ringOfs, Vector3 centerPos, float rad, float d1, float d2)
    {
        ringOfs.x = 0;
        ringOfs.y = 0;
        ringOfs.z = rad;
        ringOfs.rollX(d2);
        ringOfs.rollY(-d1);
        ringOfs.opAddAssign(centerPos);
    }

    public Vector3 eyePos()
    {
        return _eyePos;
    }

    public Vector size()
    {
        return _size;
    }
}
