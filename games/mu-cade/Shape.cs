// Copyright 2006 Kenta Cho. Some rights reserved.
using Lub;

interface Shape
{
    // m に、この形の重さを足したもの。
    OdeMass addMass(OdeMass m, Vector3? sizeScale, float massScale);
    void addGeom_3(OdeActor oa, OdeHandle sid, Vector3? sizeScale);
    void recordLinePoints_1(LinePoint lp);
    void drawShadow_1(List<float> model, Blend? blend, string key, LinePoint lp);
}

class ShapeGroup : Shape
{
    public List<Shape> shapes = [];
    public void addShape(Shape s)
    {
        shapes.Add(s);
    }

    public void setMass_3(OdeActor oa, Vector3? sizeScale = null, float massScale = 1)
    {
        Ode.BodyMass(oa.getOde().bodyId(), addMass(OdeMass.Zero, sizeScale, massScale));
    }

    public void setGeom(OdeActor oa, OdeHandle sid, Vector3? sizeScale = null)
    {
        addGeom_3(oa, sid, sizeScale);
    }

    public OdeMass addMass(OdeMass m, Vector3? sizeScale, float massScale)
    {
        var sum = m;
        foreach (var s in shapes)
            sum = s.addMass(sum, sizeScale, massScale);
        return sum;
    }

    public void addGeom_3(OdeActor oa, OdeHandle sid, Vector3? sizeScale)
    {
        foreach (var s in shapes)
            s.addGeom_3(oa, sid, sizeScale);
    }

    public void recordLinePoints_1(LinePoint lp)
    {
        foreach (var s in shapes)
            s.recordLinePoints_1(lp);
    }

    public void drawShadow_1(List<float> model, Blend? blend, string key, LinePoint lp)
    {
        foreach (var s in shapes)
            s.drawShadow_1(model, blend, $"{key}-drawShadow_1-1", lp);
    }
}

static class ShapeBase
{
    static readonly Vector3 noScale = new Vector3 { x = 1, y = 1, z = 1 };

    public static OdeMass addMass(Vector3 pos, Vector3 size, float mass, OdeMass m, Vector3? sizeScale, float massScale)
    {
        var scale = sizeScale ?? noScale;
        var sm = Ode.MassBox(size.x * scale.x, size.y * scale.y, size.z * scale.z);
        sm = Ode.MassTranslate(sm, pos.x * scale.x, pos.y * scale.y, pos.z * scale.z);
        return Ode.MassAdd(m, Ode.MassAdjust(sm, mass * massScale));
    }

    public static void addBox(Vector3 pos, Vector3 size, float shapeBoxScale, OdeActor oa, OdeHandle sid, Vector3? sizeScale)
    {
        var scale = sizeScale ?? noScale;
        addGeom(pos, scale, oa, sid, space => Ode.Box(space, size.x * scale.x * shapeBoxScale, size.y * scale.y * shapeBoxScale, size.z * scale.z * shapeBoxScale));
    }

    // 真ん中に無い形は、transform の geom に入れて pos へずらす。
    public static void addGeom(Vector3 pos, Vector3 scale, OdeActor oa, OdeHandle sid, Func<OdeHandle, OdeHandle> create)
    {
        if (pos.x == 0 && pos.y == 0 && pos.z == 0)
        {
            oa.getOde().addGeom_1(create(sid));
            return;
        }

        var tg = Ode.Transform(sid);
        var bg = create(OdeHandle.None);
        Ode.GeomPosition(bg, pos.x * scale.x, pos.y * scale.y, pos.z * scale.z);
        Ode.TransformGeom(tg, bg);
        oa.getOde().addGeom_1(tg);
        oa.getOde().addTransformedGeom(bg);
    }

    // 影を描く。色が付いていないときは描かない。
    public static void drawShadow(Mesh shadow, Vector3 pos, Vector3 size, List<float> model, Blend? blend, LinePoint lp)
    {
        lp.setPos(pos);
        lp.setSize(size);
        if (lp.shadowColor() is not { } tint)
            return;
        var m = Transform.Multiply(model, lp.m);
        m = Transform.Translate(m, pos.x, pos.y, pos.z);
        m = Transform.Scale(m, size.x / 2, size.y / 2, size.z / 2);
        Gfx.Draw(Game.shader, shadow.count(), shadow.Bindings(m, tint, 1),
            new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = blend });
    }
}

class Square : Shape
{
    static readonly Mesh shadow = new Mesh { key = "shadow-Square" };
    public required Vector3 pos;
    public required Vector3 size;
    public float mass = 1;
    public float shapeBoxScale = 1;
    public static Square Make(float mass, float px, float py, float sx, float sy, float pz = 0, float sz = 1)
    {
        return new Square
        {
            mass = mass,
            pos = new Vector3 { x = px, y = py, z = pz },
            size = new Vector3 { x = sx, y = sy, z = sz },
        };
    }

    public OdeMass addMass(OdeMass m, Vector3? sizeScale, float massScale)
    {
        return ShapeBase.addMass(pos, size, mass, m, sizeScale, massScale);
    }

    public void addGeom_3(OdeActor oa, OdeHandle sid, Vector3? sizeScale)
    {
        ShapeBase.addBox(pos, size, shapeBoxScale, oa, sid, sizeScale);
    }

    public void recordLinePoints_1(LinePoint lp)
    {
        lp.setPos(pos);
        lp.setSize(size);
        lp.recordPoint(-1, -1, 0);
        lp.recordPoint(1, -1, 0);
        lp.recordPoint(1, -1, 0);
        lp.recordPoint(1, 1, 0);
        lp.recordPoint(1, 1, 0);
        lp.recordPoint(-1, 1, 0);
        lp.recordPoint(-1, 1, 0);
        lp.recordPoint(-1, -1, 0);
    }

    public void drawShadow_1(List<float> model, Blend? blend, string key, LinePoint lp)
    {
        if (shadow.count() == 0)
        {
            shadow.Vertex(-1, -1, 0, null);
            shadow.Vertex(1, -1, 0, null);
            shadow.Vertex(1, 1, 0, null);
            shadow.Vertex(-1, 1, 0, null);
            shadow.Fan(0, shadow.vertexCount());
        }

        ShapeBase.drawShadow(shadow, pos, size, model, blend, lp);
    }
}

class Sphere : Shape
{
    static readonly Mesh shadow = new Mesh { key = "shadow-Sphere" };
    public required Vector3 pos;
    public required Vector3 size;
    public float mass = 1;
    public float shapeBoxScale = 1;
    public static Sphere Make(float mass, float px, float py, float rad)
    {
        return new Sphere
        {
            mass = mass,
            pos = new Vector3 { x = px, y = py, z = 0 },
            size = new Vector3 { x = rad, y = rad, z = rad },
        };
    }

    public void addGeom_3(OdeActor oa, OdeHandle sid, Vector3? sizeScale)
    {
        var scale = sizeScale ?? new Vector3 { x = 1, y = 1, z = 1 };
        ShapeBase.addGeom(pos, scale, oa, sid, space => Ode.Sphere(space, size.x * scale.x * shapeBoxScale));
    }

    public OdeMass addMass(OdeMass m, Vector3? sizeScale, float massScale)
    {
        return ShapeBase.addMass(pos, size, mass, m, sizeScale, massScale);
    }

    public void recordLinePoints_1(LinePoint lp)
    {
        lp.setPos(pos);
        lp.setSize(size);
        lp.recordPoint(-1, -1, 0);
        lp.recordPoint(1, -1, 0);
        lp.recordPoint(1, -1, 0);
        lp.recordPoint(1, 1, 0);
        lp.recordPoint(1, 1, 0);
        lp.recordPoint(-1, 1, 0);
        lp.recordPoint(-1, 1, 0);
        lp.recordPoint(-1, -1, 0);
    }

    public void drawShadow_1(List<float> model, Blend? blend, string key, LinePoint lp)
    {
        if (shadow.count() == 0)
        {
            shadow.Vertex(-1, -1, 0, null);
            shadow.Vertex(1, -1, 0, null);
            shadow.Vertex(1, 1, 0, null);
            shadow.Vertex(-1, 1, 0, null);
            shadow.Fan(0, shadow.vertexCount());
        }

        ShapeBase.drawShadow(shadow, pos, size, model, blend, lp);
    }
}

class Triangle : Shape
{
    static readonly Mesh shadow = new Mesh { key = "shadow-Triangle" };
    public required Vector3 pos;
    public required Vector3 size;
    public float mass = 1;
    public float shapeBoxScale = 1;
    public static Triangle Make(float mass, float px, float py, float sx, float sy)
    {
        return new Triangle
        {
            mass = mass,
            pos = new Vector3 { x = px, y = py, z = 0 },
            size = new Vector3 { x = sx, y = sy, z = 1 },
        };
    }

    public OdeMass addMass(OdeMass m, Vector3? sizeScale, float massScale)
    {
        return ShapeBase.addMass(pos, size, mass, m, sizeScale, massScale);
    }

    public void addGeom_3(OdeActor oa, OdeHandle sid, Vector3? sizeScale)
    {
        ShapeBase.addBox(pos, size, shapeBoxScale, oa, sid, sizeScale);
    }

    public void recordLinePoints_1(LinePoint lp)
    {
        lp.setPos(pos);
        lp.setSize(size);
        lp.recordPoint(0, 1, 0);
        lp.recordPoint(1, -1, 0);
        lp.recordPoint(1, -1, 0);
        lp.recordPoint(-1, -1, 0);
        lp.recordPoint(-1, -1, 0);
        lp.recordPoint(0, 1, 0);
    }

    public void drawShadow_1(List<float> model, Blend? blend, string key, LinePoint lp)
    {
        if (shadow.count() == 0)
        {
            shadow.Vertex(0, 1, 0, null);
            shadow.Vertex(1, -1, 0, null);
            shadow.Vertex(-0, -1, 0, null);
            shadow.Fan(0, shadow.vertexCount());
        }

        ShapeBase.drawShadow(shadow, pos, size, model, blend, lp);
    }
}

class Box : Shape
{
    static readonly Mesh shadow = new Mesh { key = "shadow-Box" };
    public required Vector3 pos;
    public required Vector3 size;
    public float mass = 1;
    public float shapeBoxScale = 1;
    public static Box Make(float mass, float px, float py, float pz, float sx, float sy, float sz)
    {
        return new Box
        {
            mass = mass,
            pos = new Vector3 { x = px, y = py, z = pz },
            size = new Vector3 { x = sx, y = sy, z = sz },
        };
    }

    public OdeMass addMass(OdeMass m, Vector3? sizeScale, float massScale)
    {
        return ShapeBase.addMass(pos, size, mass, m, sizeScale, massScale);
    }

    public void addGeom_3(OdeActor oa, OdeHandle sid, Vector3? sizeScale)
    {
        ShapeBase.addBox(pos, size, shapeBoxScale, oa, sid, sizeScale);
    }

    public void recordLinePoints_1(LinePoint lp)
    {
        lp.setPos(pos);
        lp.setSize(size);
        lp.recordPoint(-1, -1, -1);
        lp.recordPoint(1, -1, -1);
        lp.recordPoint(1, -1, -1);
        lp.recordPoint(1, 1, -1);
        lp.recordPoint(1, 1, -1);
        lp.recordPoint(-1, 1, -1);
        lp.recordPoint(-1, 1, -1);
        lp.recordPoint(-1, -1, -1);
        lp.recordPoint(-1, -1, 1);
        lp.recordPoint(1, -1, 1);
        lp.recordPoint(1, -1, 1);
        lp.recordPoint(1, 1, 1);
        lp.recordPoint(1, 1, 1);
        lp.recordPoint(-1, 1, 1);
        lp.recordPoint(-1, 1, 1);
        lp.recordPoint(-1, -1, 1);
        lp.recordPoint(-1, -1, 1);
        lp.recordPoint(-1, -1, -1);
        lp.recordPoint(1, -1, 1);
        lp.recordPoint(1, -1, -1);
        lp.recordPoint(1, 1, 1);
        lp.recordPoint(1, 1, -1);
        lp.recordPoint(-1, 1, 1);
        lp.recordPoint(-1, 1, -1);
    }

    public void drawShadow_1(List<float> model, Blend? blend, string key, LinePoint lp)
    {
        if (shadow.count() == 0)
        {
            shadow.Vertex(-1, -1, -1, null);
            shadow.Vertex(1, -1, -1, null);
            shadow.Vertex(1, 1, -1, null);
            shadow.Vertex(-1, 1, -1, null);
            shadow.Vertex(-1, -1, 1, null);
            shadow.Vertex(1, -1, 1, null);
            shadow.Vertex(1, 1, 1, null);
            shadow.Vertex(-1, 1, 1, null);
            shadow.Vertex(-1, -1, -1, null);
            shadow.Vertex(1, -1, -1, null);
            shadow.Vertex(1, -1, 1, null);
            shadow.Vertex(-1, -1, 1, null);
            shadow.Vertex(-1, 1, -1, null);
            shadow.Vertex(1, 1, -1, null);
            shadow.Vertex(1, 1, 1, null);
            shadow.Vertex(-1, 1, 1, null);
            shadow.Vertex(-1, -1, -1, null);
            shadow.Vertex(-1, 1, -1, null);
            shadow.Vertex(-1, 1, 1, null);
            shadow.Vertex(-1, -1, 1, null);
            shadow.Vertex(1, -1, -1, null);
            shadow.Vertex(1, 1, -1, null);
            shadow.Vertex(1, 1, 1, null);
            shadow.Vertex(1, -1, 1, null);
            shadow.Quads(0, shadow.vertexCount());
        }

        ShapeBase.drawShadow(shadow, pos, size, model, blend, lp);
    }
}

class LinePoint
{
    Dictionary<string, Mesh> geometry = [];
    // 両端が a、真ん中がその半分の明るさの線。
    public static void appendLine(Mesh mesh, float x1, float y1, float z1, float x2, float y2, float z2, float a)
    {
        List<float> end = [a, a, a, 1];
        List<float> middle = [a * 0.5f, a * 0.5f, a * 0.5f, 1];
        mesh.Vertex(x1, y1, z1, end);
        mesh.Vertex((x1 + x2) / 2, (y1 + y2) / 2, (z1 + z2) / 2, middle);
        mesh.Vertex((x1 + x2) / 2, (y1 + y2) / 2, (z1 + z2) / 2, middle);
        mesh.Vertex(x2, y2, z2, end);
    }

    public const int HISTORY_MAX = 40;
    public List<Vector3> pos = [];
    public List<List<Vector3>> posHist = [];
    public int posIdx = 0;
    public int histIdx = 0;
    public Vector3 basePos = new Vector3 { };
    public Vector3 baseSize = new Vector3 { };
    public List<float> m = Lists.Repeat(0f, 16);
    public bool isFirstRecord = true;
    public float spectrumColorR = 0;
    public float spectrumColorG = 0;
    public float spectrumColorB = 0;
    public float spectrumColorRTrg = 0;
    public float spectrumColorGTrg = 0;
    public float spectrumColorBTrg = 0;
    public float spectrumLength = 0;
    public float _alpha = 1;
    public float _alphaTrg = 1;
    public bool _enableSpectrumColor = true;
    public static LinePoint Make(int pointMax = 8)
    {
        var linePoint = new LinePoint { };
        fill(linePoint.pos, pointMax);
        for (int i = 0; i < HISTORY_MAX; i++)
        {
            List<Vector3> points = [];
            fill(points, pointMax);
            linePoint.posHist.Add(points);
        }

        return linePoint;
    }

    static void fill(List<Vector3> points, int count)
    {
        for (int i = 0; i < count; i++)
            points.Add(new Vector3 { });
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

    public void recordPoint(float ox, float oy, float oz)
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

    // 暗すぎて描かないときは null。
    public List<float>? shadowColor()
    {
        if (spectrumColorR + spectrumColorG + spectrumColorB < 0.1f) return null;
        return [spectrumColorR * 0.3f, spectrumColorG * 0.3f, spectrumColorB * 0.3f, 1];
    }

    public void draw(List<float> model, List<float> tint, Blend? blend, string key)
    {
        string geometryKey = $"{key}-draw";
        if (!geometry.ContainsKey(geometryKey)) geometry[geometryKey] = new Mesh { key = geometryKey };
        Mesh mesh = geometry[geometryKey];
        mesh.vertices.Clear();
        if (isFirstRecord)
            return;
        int part1 = mesh.vertexCount();
        for (int i = 0; i < posIdx; i += 2)
            LinePoint.appendLine(mesh, pos[i].x, pos[i].y, pos[i].z, pos[i + 1].x, pos[i + 1].y, pos[i + 1].z, _alpha);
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
        float hif = 0;
        float nhif = 0;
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

class EyeShape
{
    static readonly Mesh geometry = new Mesh { key = "EyeShape" };
    public void draw(List<float> model, List<float> tint, Blend? blend)
    {
        if (geometry.count() == 0)
        {
            List<float> color = [1.0f, 0, 0, 1];
            int part1 = geometry.vertexCount();
            geometry.Vertex(-0.5f, 0.5f, 0, color);
            geometry.Vertex(-0.3f, 0.5f, 0, color);
            geometry.Vertex(-0.3f, 0.3f, 0, color);
            geometry.Vertex(-0.5f, 0.3f, 0, color);
            geometry.LineStrip(part1, geometry.vertexCount() - part1, true);
            int part2 = geometry.vertexCount();
            geometry.Vertex(0.5f, 0.5f, 0, color);
            geometry.Vertex(0.3f, 0.5f, 0, color);
            geometry.Vertex(0.3f, 0.3f, 0, color);
            geometry.Vertex(0.5f, 0.3f, 0, color);
            geometry.LineStrip(part2, geometry.vertexCount() - part2, true);
            color = [0.8f, 0.4f, 0.4f, 1];
            int part3 = geometry.vertexCount();
            geometry.Vertex(-0.5f, 0.5f, 0, color);
            geometry.Vertex(-0.3f, 0.5f, 0, color);
            geometry.Vertex(-0.3f, 0.3f, 0, color);
            geometry.Vertex(-0.5f, 0.3f, 0, color);
            geometry.Fan(part3, geometry.vertexCount() - part3);
            int part4 = geometry.vertexCount();
            geometry.Vertex(0.5f, 0.5f, 0, color);
            geometry.Vertex(0.3f, 0.5f, 0, color);
            geometry.Vertex(0.3f, 0.3f, 0, color);
            geometry.Vertex(0.5f, 0.3f, 0, color);
            geometry.Fan(part4, geometry.vertexCount() - part4);
        }

        Gfx.Draw(Game.shader, geometry.count(), geometry.Bindings(model, tint, 1),
            new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = blend });
    }
}

class CenterShape
{
    static readonly Mesh geometry = new Mesh { key = "CenterShape" };
    public void draw(List<float> model, List<float> tint, Blend? blend)
    {
        if (geometry.count() == 0)
        {
            List<float> color = [0.6f, 1.0f, 0.5f, 1];
            int part1 = geometry.vertexCount();
            geometry.Vertex(-0.2f, -0.2f, 0, color);
            geometry.Vertex(0.2f, -0.2f, 0, color);
            geometry.Vertex(0.2f, 0.2f, 0, color);
            geometry.Vertex(-0.2f, 0.2f, 0, color);
            geometry.Fan(part1, geometry.vertexCount() - part1);
            color = [0.4f, 0.8f, 0.2f, 1];
            int part2 = geometry.vertexCount();
            geometry.Vertex(-0.6f, 0.6f, 0, color);
            geometry.Vertex(-0.3f, 0.6f, 0, color);
            geometry.Vertex(-0.3f, 0.3f, 0, color);
            geometry.Vertex(-0.6f, 0.3f, 0, color);
            geometry.Fan(part2, geometry.vertexCount() - part2);
            int part3 = geometry.vertexCount();
            geometry.Vertex(0.6f, 0.6f, 0, color);
            geometry.Vertex(0.3f, 0.6f, 0, color);
            geometry.Vertex(0.3f, 0.3f, 0, color);
            geometry.Vertex(0.6f, 0.3f, 0, color);
            geometry.Fan(part3, geometry.vertexCount() - part3);
        }

        Gfx.Draw(Game.shader, geometry.count(), geometry.Bindings(model, tint, 1),
            new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = blend });
    }
}
