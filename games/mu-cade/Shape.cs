// Copyright 2006 Kenta Cho. Some rights reserved.
using Lub;

interface Shape
{
    public void addMass(OdeMass m, Vector3 sizeScale = null, float massScale = 1);
    public void addGeom_3(OdeActor oa, OdeHandle sid, Vector3 sizeScale = null);
    public void recordLinePoints_1(LinePoint lp);
    public void drawShadow_1(List<float> model, List<float> tint, Blend? blend, string key, LinePoint lp);
}

class ShapeGroup : Shape
{
    // TODO(tcs): give shapes a value
    public List<Shape> shapes;
    public void addShape(Shape s)
    {
        shapes = McdArrays.Append(shapes, s);
    }

    public void setMass_3(OdeActor oa, Vector3 sizeScale = null, float massScale = 1)
    {
        OdeMass m = McdPhysics.Mass();
        addMass(m, sizeScale, massScale);
        oa.getOde().setMass_1(m);
    }

    public void setGeom(OdeActor oa, OdeHandle sid, Vector3 sizeScale = null)
    {
        addGeom_3(oa, sid, sizeScale);
    }

    public void addMass(OdeMass m, Vector3 sizeScale = null, float massScale = 1)
    {
        foreach (var s in shapes)
            s.addMass(m, sizeScale, massScale);
    }

    public void addGeom_3(OdeActor oa, OdeHandle sid, Vector3 sizeScale = null)
    {
        foreach (var s in shapes)
            s.addGeom_3(oa, sid, sizeScale);
    }

    public void recordLinePoints_1(LinePoint lp)
    {
        foreach (var s in shapes)
            s.recordLinePoints_1(lp);
    }

    public void drawShadow_1(List<float> model, List<float> tint, Blend? blend, string key, LinePoint lp)
    {
        foreach (var s in shapes)
            s.drawShadow_1(model, tint, blend, $"{key}-drawShadow_1-1", lp);
    }
}

static class ShapeBase
{
    public static void addMass(Vector3 pos, Vector3 size, float mass, OdeMass m, Vector3 sizeScale, float massScale)
    {
        OdeMass sm = McdPhysics.Mass();
        if ((sizeScale) != null)
        {
            McdPhysics.MassBox(sm, size.x * sizeScale.x, size.y * sizeScale.y, size.z * sizeScale.z);
            McdPhysics.MassTranslate(sm, pos.x * sizeScale.x, pos.y * sizeScale.y, pos.z * sizeScale.z);
        }
        else
        {
            McdPhysics.MassBox(sm, size.x, size.y, size.z);
            McdPhysics.MassTranslate(sm, pos.x, pos.y, pos.z);
        }

        McdPhysics.MassAdjust(sm, mass * massScale);
        McdPhysics.MassAdd(m, sm);
    }

    public static void addGeom_3(Vector3 pos, Vector3 size, float shapeBoxScale, OdeActor oa, OdeHandle sid, Vector3 sizeScale)
    {
        if (pos.x == 0 && pos.y == 0 && pos.z == 0)
        {
            // TODO(tcs): this is no TinyC#: DefaultExpression
            OdeHandle bg_0 = default(OdeHandle);
            if ((sizeScale) != null)
            {
                bg_0 = McdPhysics.Box(sid, size.x * sizeScale.x * shapeBoxScale, size.y * sizeScale.y * shapeBoxScale, size.z * sizeScale.z * shapeBoxScale);
            }
            else
            {
                bg_0 = McdPhysics.Box(sid, size.x * shapeBoxScale, size.y * shapeBoxScale, size.z * shapeBoxScale);
            }

            oa.getOde().addGeom_1(bg_0);
        }
        else
        {
            OdeHandle tg = McdPhysics.Transform(sid);
            // TODO(tcs): this is no TinyC#: DefaultExpression
            OdeHandle bg_1 = default(OdeHandle);
            if ((sizeScale) != null)
            {
                bg_1 = McdPhysics.Box(null, size.x * sizeScale.x * shapeBoxScale, size.y * sizeScale.y * shapeBoxScale, size.z * sizeScale.z * shapeBoxScale);
                McdPhysics.GeomPosition(bg_1, pos.x * sizeScale.x, pos.y * sizeScale.y, pos.z * sizeScale.z);
            }
            else
            {
                bg_1 = McdPhysics.Box(null, size.x * shapeBoxScale, size.y * shapeBoxScale, size.z * shapeBoxScale);
                McdPhysics.GeomPosition(bg_1, pos.x, pos.y, pos.z);
            }

            McdPhysics.TransformGeom(tg, bg_1);
            oa.getOde().addGeom_1(tg);
            oa.getOde().addTransformedGeom(bg_1);
        }
    }
}

class Square : Shape
{
    // TODO(tcs): give shadow a value
    static Mesh shadow;
    public required World world;
    public required Vector3 pos;
    public required Vector3 size;
    public float mass = 1;
    public float shapeBoxScale = 1;
    public static Square Make(World world, float mass, float px, float py, float sx, float sy, float pz = 0, float sz = 1)
    {
        return new Square
        {
            world = world,
            mass = mass,
            pos = new Vector3 { x = px, y = py, z = pz },
            size = new Vector3 { x = sx, y = sy, z = sz },
        };
    }

    public void addMass(OdeMass m, Vector3 sizeScale = null, float massScale = 1)
    {
        ShapeBase.addMass(pos, size, mass, m, sizeScale, massScale);
    }

    public void addGeom_3(OdeActor oa, OdeHandle sid, Vector3 sizeScale = null)
    {
        ShapeBase.addGeom_3(pos, size, shapeBoxScale, oa, sid, sizeScale);
    }

    public void recordLinePoints_1(LinePoint lp)
    {
        lp.setPos(pos);
        lp.setSize(size);
        lp.record(-1, -1, 0);
        lp.record(1, -1, 0);
        lp.record(1, -1, 0);
        lp.record(1, 1, 0);
        lp.record(1, 1, 0);
        lp.record(-1, 1, 0);
        lp.record(-1, 1, 0);
        lp.record(-1, -1, 0);
    }

    public void drawShadow_1(List<float> model, List<float> tint, Blend? blend, string key, LinePoint lp)
    {
        lp.setPos(pos); lp.setSize(size);
        tint = lp.shadowColor();
        if (tint == null) return;
        if (shadow == null) {
            var mesh = new Mesh { key = "shadow-Square" };        int part1 = mesh.vertexCount();
        mesh.Vertex(-1, -1, 0, null);
        mesh.Vertex(1, -1, 0, null);
        mesh.Vertex(1, 1, 0, null);
        mesh.Vertex(-1, 1, 0, null);
        mesh.Fan(part1, mesh.vertexCount() - part1);

            shadow = mesh;
        }
        model = Transform.Multiply(model, lp.m);
        model = Transform.Translate(model, pos.x, pos.y, pos.z);
        model = Transform.Scale(model, size.x / 2, size.y / 2, size.z / 2);
        if (shadow.count() > 0) Gfx.Draw(Game.shader, shadow.count(), shadow.Bindings(model, tint, 1),
            new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = blend });
    }
}

class Sphere : Shape
{
    // TODO(tcs): give shadow a value
    static Mesh shadow;
    public required World world;
    public required Vector3 pos;
    public required Vector3 size;
    public float mass = 1;
    public float shapeBoxScale = 1;
    public static Sphere Make(World world, float mass, float px, float py, float rad)
    {
        return new Sphere
        {
            world = world,
            mass = mass,
            pos = new Vector3 { x = px, y = py, z = 0 },
            size = new Vector3 { x = rad, y = rad, z = rad },
        };
    }

    public void addGeom_3(OdeActor oa, OdeHandle sid, Vector3 sizeScale = null)
    {
        if (pos.x == 0 && pos.y == 0 && pos.z == 0)
        {
            // TODO(tcs): this is no TinyC#: DefaultExpression
            OdeHandle bg_0 = default(OdeHandle);
            if ((sizeScale) != null)
            {
                bg_0 = McdPhysics.Sphere(sid, size.x * sizeScale.x * shapeBoxScale);
            }
            else
            {
                bg_0 = McdPhysics.Sphere(sid, size.x * shapeBoxScale);
            }

            oa.getOde().addGeom_1(bg_0);
        }
        else
        {
            OdeHandle tg = McdPhysics.Transform(sid);
            // TODO(tcs): this is no TinyC#: DefaultExpression
            OdeHandle bg_1 = default(OdeHandle);
            if ((sizeScale) != null)
            {
                bg_1 = McdPhysics.Sphere(null, size.x * sizeScale.x * shapeBoxScale);
                McdPhysics.GeomPosition(bg_1, pos.x * sizeScale.x, pos.y * sizeScale.y, pos.z * sizeScale.z);
            }
            else
            {
                bg_1 = McdPhysics.Sphere(null, size.x * shapeBoxScale);
                McdPhysics.GeomPosition(bg_1, pos.x, pos.y, pos.z);
            }

            McdPhysics.TransformGeom(tg, bg_1);
            oa.getOde().addGeom_1(tg);
            oa.getOde().addTransformedGeom(bg_1);
        }
    }

    public void addMass(OdeMass m, Vector3 sizeScale = null, float massScale = 1)
    {
        ShapeBase.addMass(pos, size, mass, m, sizeScale, massScale);
    }

    public void recordLinePoints_1(LinePoint lp)
    {
        lp.setPos(pos);
        lp.setSize(size);
        lp.record(-1, -1, 0);
        lp.record(1, -1, 0);
        lp.record(1, -1, 0);
        lp.record(1, 1, 0);
        lp.record(1, 1, 0);
        lp.record(-1, 1, 0);
        lp.record(-1, 1, 0);
        lp.record(-1, -1, 0);
    }

    public void drawShadow_1(List<float> model, List<float> tint, Blend? blend, string key, LinePoint lp)
    {
        lp.setPos(pos); lp.setSize(size);
        tint = lp.shadowColor();
        if (tint == null) return;
        if (shadow == null) {
            var mesh = new Mesh { key = "shadow-Sphere" };        int part1 = mesh.vertexCount();
        mesh.Vertex(-1, -1, 0, null);
        mesh.Vertex(1, -1, 0, null);
        mesh.Vertex(1, 1, 0, null);
        mesh.Vertex(-1, 1, 0, null);
        mesh.Fan(part1, mesh.vertexCount() - part1);

            shadow = mesh;
        }
        model = Transform.Multiply(model, lp.m);
        model = Transform.Translate(model, pos.x, pos.y, pos.z);
        model = Transform.Scale(model, size.x / 2, size.y / 2, size.z / 2);
        if (shadow.count() > 0) Gfx.Draw(Game.shader, shadow.count(), shadow.Bindings(model, tint, 1),
            new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = blend });
    }
}

class Triangle : Shape
{
    // TODO(tcs): give shadow a value
    static Mesh shadow;
    public required World world;
    public required Vector3 pos;
    public required Vector3 size;
    public float mass = 1;
    public float shapeBoxScale = 1;
    public static Triangle Make(World world, float mass, float px, float py, float sx, float sy)
    {
        return new Triangle
        {
            world = world,
            mass = mass,
            pos = new Vector3 { x = px, y = py, z = 0 },
            size = new Vector3 { x = sx, y = sy, z = 1 },
            shapeBoxScale = 1,
        };
    }

    public void addMass(OdeMass m, Vector3 sizeScale = null, float massScale = 1)
    {
        ShapeBase.addMass(pos, size, mass, m, sizeScale, massScale);
    }

    public void addGeom_3(OdeActor oa, OdeHandle sid, Vector3 sizeScale = null)
    {
        ShapeBase.addGeom_3(pos, size, shapeBoxScale, oa, sid, sizeScale);
    }

    public void recordLinePoints_1(LinePoint lp)
    {
        lp.setPos(pos);
        lp.setSize(size);
        lp.record(0, 1, 0);
        lp.record(1, -1, 0);
        lp.record(1, -1, 0);
        lp.record(-1, -1, 0);
        lp.record(-1, -1, 0);
        lp.record(0, 1, 0);
    }

    public void drawShadow_1(List<float> model, List<float> tint, Blend? blend, string key, LinePoint lp)
    {
        lp.setPos(pos); lp.setSize(size);
        tint = lp.shadowColor();
        if (tint == null) return;
        if (shadow == null) {
            var mesh = new Mesh { key = "shadow-Triangle" };        int part1 = mesh.vertexCount();
        mesh.Vertex(0, 1, 0, null);
        mesh.Vertex(1, -1, 0, null);
        mesh.Vertex(-0, -1, 0, null);
        mesh.Fan(part1, mesh.vertexCount() - part1);

            shadow = mesh;
        }
        model = Transform.Multiply(model, lp.m);
        model = Transform.Translate(model, pos.x, pos.y, pos.z);
        model = Transform.Scale(model, size.x / 2, size.y / 2, size.z / 2);
        if (shadow.count() > 0) Gfx.Draw(Game.shader, shadow.count(), shadow.Bindings(model, tint, 1),
            new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = blend });
    }
}

class Box : Shape
{
    // TODO(tcs): give shadow a value
    static Mesh shadow;
    public required World world;
    public required Vector3 pos;
    public required Vector3 size;
    public float mass = 1;
    public float shapeBoxScale = 1;
    public static Box Make(World world, float mass, float px, float py, float pz, float sx, float sy, float sz)
    {
        return new Box
        {
            world = world,
            mass = mass,
            pos = new Vector3 { x = px, y = py, z = pz },
            size = new Vector3 { x = sx, y = sy, z = sz },
        };
    }

    public void addMass(OdeMass m, Vector3 sizeScale = null, float massScale = 1)
    {
        ShapeBase.addMass(pos, size, mass, m, sizeScale, massScale);
    }

    public void addGeom_3(OdeActor oa, OdeHandle sid, Vector3 sizeScale = null)
    {
        ShapeBase.addGeom_3(pos, size, shapeBoxScale, oa, sid, sizeScale);
    }

    public void recordLinePoints_1(LinePoint lp)
    {
        lp.setPos(pos);
        lp.setSize(size);
        lp.record(-1, -1, -1);
        lp.record(1, -1, -1);
        lp.record(1, -1, -1);
        lp.record(1, 1, -1);
        lp.record(1, 1, -1);
        lp.record(-1, 1, -1);
        lp.record(-1, 1, -1);
        lp.record(-1, -1, -1);
        lp.record(-1, -1, 1);
        lp.record(1, -1, 1);
        lp.record(1, -1, 1);
        lp.record(1, 1, 1);
        lp.record(1, 1, 1);
        lp.record(-1, 1, 1);
        lp.record(-1, 1, 1);
        lp.record(-1, -1, 1);
        lp.record(-1, -1, 1);
        lp.record(-1, -1, -1);
        lp.record(1, -1, 1);
        lp.record(1, -1, -1);
        lp.record(1, 1, 1);
        lp.record(1, 1, -1);
        lp.record(-1, 1, 1);
        lp.record(-1, 1, -1);
    }

    public void drawShadow_1(List<float> model, List<float> tint, Blend? blend, string key, LinePoint lp)
    {
        lp.setPos(pos); lp.setSize(size);
        tint = lp.shadowColor();
        if (tint == null) return;
        if (shadow == null) {
            var mesh = new Mesh { key = "shadow-Box" };        int part1 = mesh.vertexCount();
        mesh.Vertex(-1, -1, -1, null);
        mesh.Vertex(1, -1, -1, null);
        mesh.Vertex(1, 1, -1, null);
        mesh.Vertex(-1, 1, -1, null);
        mesh.Vertex(-1, -1, 1, null);
        mesh.Vertex(1, -1, 1, null);
        mesh.Vertex(1, 1, 1, null);
        mesh.Vertex(-1, 1, 1, null);
        mesh.Vertex(-1, -1, -1, null);
        mesh.Vertex(1, -1, -1, null);
        mesh.Vertex(1, -1, 1, null);
        mesh.Vertex(-1, -1, 1, null);
        mesh.Vertex(-1, 1, -1, null);
        mesh.Vertex(1, 1, -1, null);
        mesh.Vertex(1, 1, 1, null);
        mesh.Vertex(-1, 1, 1, null);
        mesh.Vertex(-1, -1, -1, null);
        mesh.Vertex(-1, 1, -1, null);
        mesh.Vertex(-1, 1, 1, null);
        mesh.Vertex(-1, -1, 1, null);
        mesh.Vertex(1, -1, -1, null);
        mesh.Vertex(1, 1, -1, null);
        mesh.Vertex(1, 1, 1, null);
        mesh.Vertex(1, -1, 1, null);
        mesh.Quads(part1, mesh.vertexCount() - part1);

            shadow = mesh;
        }
        model = Transform.Multiply(model, lp.m);
        model = Transform.Translate(model, pos.x, pos.y, pos.z);
        model = Transform.Scale(model, size.x / 2, size.y / 2, size.z / 2);
        if (shadow.count() > 0) Gfx.Draw(Game.shader, shadow.count(), shadow.Bindings(model, tint, 1),
            new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = blend });
    }
}

class LinePoint
{
    Dictionary<string, Mesh> geometry = [];
    public static void appendLine(Mesh mesh, List<float> tint, float x1, float y1, float z1, float x2, float y2, float z2, float a = 1)
    {
        tint = [a, a, a, 1];
        mesh.Vertex(x1, y1, z1, tint);
        tint = [a * 0.5f, a * 0.5f, a * 0.5f, 1];
        mesh.Vertex((x1 + x2) / 2, (y1 + y2) / 2, (z1 + z2) / 2, tint);
        mesh.Vertex((x1 + x2) / 2, (y1 + y2) / 2, (z1 + z2) / 2, tint);
        tint = [a, a, a, 1];
        mesh.Vertex(x2, y2, z2, tint);
    }

    public const int HISTORY_MAX = 40;
    // TODO(tcs): give field a value
    public Field field;
    // TODO(tcs): give pos a value
    public List<Vector3> pos;
    // TODO(tcs): give posHist a value
    public List<List<Vector3>> posHist;
    public int posIdx = 0;
    public int histIdx = 0;
    // TODO(tcs): give basePos a value
    public Vector3 basePos;
    // TODO(tcs): give baseSize a value
    public Vector3 baseSize;
    public List<float> m = McdArrays.Make<float>(16, () => 0);
    public bool isFirstRecord = false;
    public float spectrumColorR = 0;
    public float spectrumColorG = 0;
    public float spectrumColorB = 0;
    public float spectrumColorRTrg = 0;
    public float spectrumColorGTrg = 0;
    public float spectrumColorBTrg = 0;
    public float spectrumLength = 0;
    public float _alpha = 0;
    public float _alphaTrg = 0;
    public bool _enableSpectrumColor = false;
    public static LinePoint Make(Field field, int pointMax = 8)
    {
        var linePoint = new LinePoint { };
        linePoint.init_0();
        // TODO(tcs): fill this list: every item needs a value
        linePoint.pos = [];
        // TODO(tcs): fill this list: every item needs a value
        linePoint.posHist = [];
        linePoint.field = field;
        for (int idx_p_0 = 0; idx_p_0 < pointMax; idx_p_0++)
            linePoint.pos[idx_p_0] = new Vector3 { };
        for (int idx_pp = 0; idx_pp < HISTORY_MAX; idx_pp++)
        {
            // TODO(tcs): fill this list: every item needs a value
            linePoint.posHist[idx_pp] = [];
            for (int idx_p_1 = 0; idx_p_1 < pointMax; idx_p_1++)
                linePoint.posHist[idx_pp][idx_p_1] = new Vector3 { };
        }
        linePoint.spectrumColorBTrg = 0;
        linePoint.spectrumColorGTrg = linePoint.spectrumColorBTrg;
        linePoint.spectrumColorRTrg = linePoint.spectrumColorGTrg;
        linePoint.spectrumLength = 0;
        linePoint._alphaTrg = 1;
        linePoint._alpha = linePoint._alphaTrg;
        return linePoint;
    }

    public void init_0()
    {
        posIdx = 0;
        histIdx = 0;
        isFirstRecord = true;
        spectrumColorB = 0;
        spectrumColorG = spectrumColorB;
        spectrumColorR = spectrumColorG;
        _enableSpectrumColor = true;
    }

    public void setSpectrumParams(float r, float g, float b, float length)
    {
        spectrumColorRTrg = r;
        spectrumColorGTrg = g;
        spectrumColorBTrg = b;
        spectrumLength = length;
    }

    public void beginRecord(List<float> model)
    {
        posIdx = 0;
        for (int i = 0; i < 16; i++)
            m[i] = model[i];
    }

    public void setPos(Vector3 p)
    {
        basePos = p;
    }

    public void setSize(Vector3 s)
    {
        baseSize = s;
    }

    public void record(float ox, float oy, float oz)
    {
        Vector3 translated = calcTranslatedPos(ox, oy, oz);
        float tx = translated.x;
        float ty = translated.y;
        float tz = translated.z;
        pos[posIdx].x = tx;
        pos[posIdx].y = ty;
        pos[posIdx].z = tz;
        posIdx++;
    }

    public void endRecord()
    {
        histIdx++;
        if (histIdx >= HISTORY_MAX)
            histIdx = 0;
        if (isFirstRecord)
        {
            isFirstRecord = false;
            for (int j = 0; j < HISTORY_MAX; j++)
            {
                for (int i_0 = 0; i_0 < posIdx; i_0++)
                {
                    posHist[j][i_0].x = pos[i_0].x;
                    posHist[j][i_0].y = pos[i_0].y;
                    posHist[j][i_0].z = pos[i_0].z;
                }
            }
        }
        else
        {
            for (int i_1 = 0; i_1 < posIdx; i_1++)
            {
                posHist[histIdx][i_1].x = pos[i_1].x;
                posHist[histIdx][i_1].y = pos[i_1].y;
                posHist[histIdx][i_1].z = pos[i_1].z;
            }
        }

        diffuseSpectrum();
        if (_enableSpectrumColor)
        {
            spectrumColorR += (spectrumColorRTrg - spectrumColorR) * 0.1f;
            spectrumColorG += (spectrumColorGTrg - spectrumColorG) * 0.1f;
            spectrumColorB += (spectrumColorBTrg - spectrumColorB) * 0.1f;
        }
        else
        {
            spectrumColorR *= 0.9f;
            spectrumColorG *= 0.9f;
            spectrumColorB *= 0.9f;
        }

        _alpha += (_alphaTrg - _alpha) * 0.05f;
    }

    public void diffuseSpectrum()
    {
        var dfr = 0.01f;
        for (int j = 0; j < HISTORY_MAX; j++)
        {
            for (int i = 0; i < posIdx; i += 2)
            {
                float ox = posHist[j][i].x - posHist[j][i + 1].x;
                float oy = posHist[j][i].y - posHist[j][i + 1].y;
                float oz = posHist[j][i].z - posHist[j][i + 1].z;
                posHist[j][i].x += ox * dfr;
                posHist[j][i].y += oy * dfr;
                posHist[j][i].z += oz * dfr;
                posHist[j][i + 1].x -= ox * dfr;
                posHist[j][i + 1].y -= oy * dfr;
                posHist[j][i + 1].z -= oz * dfr;
            }
        }
    }

    public Vector3 calcTranslatedPos(float ox, float oy, float oz)
    {
        float x = basePos.x + baseSize.x / 2 * ox;
        float y = basePos.y + baseSize.y / 2 * oy;
        float z = basePos.z + baseSize.z / 2 * oz;
        float tx = m[0] * x + m[4] * y + m[8] * z + m[12];
        float ty = m[1] * x + m[5] * y + m[9] * z + m[13];
        float tz = m[2] * x + m[6] * y + m[10] * z + m[14];
        return new Vector3 { x = tx, y = ty, z = tz };
    }

    public List<float> shadowColor()
    {
        if (spectrumColorR + spectrumColorG + spectrumColorB < 0.1f) return null;
        return [spectrumColorR * 0.3f, spectrumColorG * 0.3f, spectrumColorB * 0.3f, 1];
    }

    public void draw(List<float> model, List<float> tint, Blend? blend, string key, Mesh target = null)
    {
        string geometryKey = $"{key}-draw";
        if (!geometry.ContainsKey(geometryKey)) geometry[geometryKey] = new Mesh { key = geometryKey };
        Mesh mesh = geometry[geometryKey];
        mesh.vertices.Clear();
        if (isFirstRecord)
            return;
        int part1 = mesh.vertexCount();
        for (int i = 0; i < posIdx; i += 2)
            LinePoint.appendLine(mesh, tint, pos[i].x, pos[i].y, pos[i].z, pos[i + 1].x, pos[i + 1].y, pos[i + 1].z, _alpha);
        if (mesh.count() != mesh.vertexCount() / 2 * 6) {
            mesh.faces.Clear();
            for (int vi = part1; vi + 1 < mesh.vertexCount(); vi += 2) mesh.Line(vi, vi + 1);
        }

        if (mesh.count() > 0) Gfx.Draw(Game.shader, mesh.count(), mesh.Bindings(model, tint, 1),
            new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = blend });
    }

    public void drawWithSpectrumColor(List<float> model, List<float> tint, Blend? blend, string key)
    {
        string geometryKey = $"{key}-drawWithSpectrumColor";
        if (!geometry.ContainsKey(geometryKey)) geometry[geometryKey] = new Mesh { key = geometryKey };
        Mesh mesh = geometry[geometryKey];
        mesh.vertices.Clear();
        if (isFirstRecord)
            return;
        if (spectrumColorR + spectrumColorG + spectrumColorB < 0.1f)
            return;
        tint = [spectrumColorR, spectrumColorG, spectrumColorB, 1];
        int part1 = mesh.vertexCount();
        for (int i = 0; i < posIdx; i++)
            mesh.Vertex(pos[i].x, pos[i].y, pos[i].z, tint);
        if (mesh.count() != Math.Max(0, mesh.vertexCount() - 1) * 6) {
            mesh.faces.Clear();
            mesh.LineStrip(part1, mesh.vertexCount() - part1);
        }

        if (mesh.count() > 0) Gfx.Draw(Game.shader, mesh.count(), mesh.Bindings(model, tint, 1),
            new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = blend });
    }

    public void drawSpectrum(List<float> model, List<float> tint, Blend? blend, string key)
    {
        string geometryKey = $"{key}-drawSpectrum";
        if (!geometry.ContainsKey(geometryKey)) geometry[geometryKey] = new Mesh { key = geometryKey };
        Mesh mesh = geometry[geometryKey];
        mesh.vertices.Clear();
        if (spectrumLength <= 0 || isFirstRecord)
            return;
        if (spectrumColorR + spectrumColorG + spectrumColorB < 0.1f)
            return;
        int part1 = mesh.vertexCount();
        float al = 0.5f;
        float bl = 0.5f;
        // TODO(tcs): this is no TinyC#: DefaultExpression
        float hif = default(float);
        // TODO(tcs): this is no TinyC#: DefaultExpression
        float nhif = default(float);
        float hio = 5.5f;
        nhif = histIdx;
        for (int j = 0; j < 10 * spectrumLength; j++)
        {
            tint = [(spectrumColorR + (1.0f - spectrumColorR) * bl) * al, (spectrumColorG + (1.0f - spectrumColorG) * bl) * al, (spectrumColorB + (1.0f - spectrumColorB) * bl) * al, al];
            hif = nhif;
            nhif = hif - hio;
            if (nhif < 0)
                nhif += HISTORY_MAX;
            int hi = GameMath.integer(hif);
            int nhi = GameMath.integer(nhif);
            if (posHist[hi][0].dist_1_Vector3(posHist[nhi][0]) < 8)
            {
                for (int i = 0; i < posIdx; i += 2)
                {
                    mesh.Vertex(posHist[hi][i].x, posHist[hi][i].y, posHist[hi][i].z, tint);
                    mesh.Vertex(posHist[hi][i + 1].x, posHist[hi][i + 1].y, posHist[hi][i + 1].z, tint);
                    mesh.Vertex(posHist[nhi][i + 1].x, posHist[nhi][i + 1].y, posHist[nhi][i + 1].z, tint);
                    mesh.Vertex(posHist[nhi][i].x, posHist[nhi][i].y, posHist[nhi][i].z, tint);
                }
            }

            al *= 0.88f * spectrumLength;
            bl *= 0.88f * spectrumLength;
        }

        if (mesh.count() != mesh.vertexCount() / 4 * 6) {
            mesh.faces.Clear();
            mesh.Quads(part1, mesh.vertexCount() - part1);
        }

        if (mesh.count() > 0) Gfx.Draw(Game.shader, mesh.count(), mesh.Bindings(model, tint, 1),
            new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = blend });
    }

    public float alpha(float v)
    {
        _alpha = v;
        return _alpha;
    }

    public float alphaTrg(float v)
    {
        _alphaTrg = v;
        return _alphaTrg;
    }

    public bool enableSpectrumColor(bool v)
    {
        _enableSpectrumColor = v;
        return _enableSpectrumColor;
    }
}

interface Drawable
{
    public void draw(List<float> model, List<float> tint, Blend? blend, string key, Mesh target = null);
}

class EyeShape : Drawable
{
    // TODO(tcs): give geometry a value
    static Mesh geometry;
    public void draw(List<float> model, List<float> tint, Blend? blend, string key, Mesh target = null)
    {
        if (geometry == null) {
            var mesh = new Mesh { key = "EyeShape" };
        tint = [1.0f, 0, 0, 1];
        int part1 = mesh.vertexCount();
        mesh.Vertex(-0.5f, 0.5f, 0, tint);
        mesh.Vertex(-0.3f, 0.5f, 0, tint);
        mesh.Vertex(-0.3f, 0.3f, 0, tint);
        mesh.Vertex(-0.5f, 0.3f, 0, tint);
        mesh.LineStrip(part1, mesh.vertexCount() - part1, true);
        int part2 = mesh.vertexCount();
        mesh.Vertex(0.5f, 0.5f, 0, tint);
        mesh.Vertex(0.3f, 0.5f, 0, tint);
        mesh.Vertex(0.3f, 0.3f, 0, tint);
        mesh.Vertex(0.5f, 0.3f, 0, tint);
        mesh.LineStrip(part2, mesh.vertexCount() - part2, true);
        tint = [0.8f, 0.4f, 0.4f, 1];
        int part3 = mesh.vertexCount();
        mesh.Vertex(-0.5f, 0.5f, 0, tint);
        mesh.Vertex(-0.3f, 0.5f, 0, tint);
        mesh.Vertex(-0.3f, 0.3f, 0, tint);
        mesh.Vertex(-0.5f, 0.3f, 0, tint);
        mesh.Fan(part3, mesh.vertexCount() - part3);
        int part4 = mesh.vertexCount();
        mesh.Vertex(0.5f, 0.5f, 0, tint);
        mesh.Vertex(0.3f, 0.5f, 0, tint);
        mesh.Vertex(0.3f, 0.3f, 0, tint);
        mesh.Vertex(0.5f, 0.3f, 0, tint);
        mesh.Fan(part4, mesh.vertexCount() - part4);

            geometry = mesh;
        }
        if (geometry.count() > 0) Gfx.Draw(Game.shader, geometry.count(), geometry.Bindings(model, tint, 1),
            new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = blend });
    }
}

class CenterShape : Drawable
{
    // TODO(tcs): give geometry a value
    static Mesh geometry;
    public void draw(List<float> model, List<float> tint, Blend? blend, string key, Mesh target = null)
    {
        if (geometry == null) {
            var mesh = new Mesh { key = "CenterShape" };
        tint = [0.6f, 1.0f, 0.5f, 1];
        int part1 = mesh.vertexCount();
        mesh.Vertex(-0.2f, -0.2f, 0, tint);
        mesh.Vertex(0.2f, -0.2f, 0, tint);
        mesh.Vertex(0.2f, 0.2f, 0, tint);
        mesh.Vertex(-0.2f, 0.2f, 0, tint);
        mesh.Fan(part1, mesh.vertexCount() - part1);
        tint = [0.4f, 0.8f, 0.2f, 1];
        int part2 = mesh.vertexCount();
        mesh.Vertex(-0.6f, 0.6f, 0, tint);
        mesh.Vertex(-0.3f, 0.6f, 0, tint);
        mesh.Vertex(-0.3f, 0.3f, 0, tint);
        mesh.Vertex(-0.6f, 0.3f, 0, tint);
        mesh.Fan(part2, mesh.vertexCount() - part2);
        int part3 = mesh.vertexCount();
        mesh.Vertex(0.6f, 0.6f, 0, tint);
        mesh.Vertex(0.3f, 0.6f, 0, tint);
        mesh.Vertex(0.3f, 0.3f, 0, tint);
        mesh.Vertex(0.6f, 0.3f, 0, tint);
        mesh.Fan(part3, mesh.vertexCount() - part3);

            geometry = mesh;
        }
        if (geometry.count() > 0) Gfx.Draw(Game.shader, geometry.count(), geometry.Bindings(model, tint, 1),
            new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = blend });
    }
}
