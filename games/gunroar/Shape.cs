// Copyright 2005 Kenta Cho. Some rights reserved.
using Lub;

class BaseShape : Drawable, MeshBuilder
{
    ShapeMesh mesh = new ShapeMesh { };
    public const int POINT_NUM = 16;
    public static GunroarRand rand = new GunroarRand { };
    public static Vector wakePos = new Vector { };
    public required float size;
    public required float distRatio;
    public required float spinyRatio;
    public required int type;
    public required float r;
    public required float g;
    public required float b;
    // 当たりの、幅と高さの半分。当たらない形は null。
    public Vector? collision = null;
    public const int PILLAR_POINT_NUM = 8;
    public List<Vector> pillarPos = [];
    // 縁の点と、その向き。頂点と一緒に作る。
    List<Vector> pointPos = [];
    List<float> pointDeg = [];
    public static void setRandSeed(int seed)
    {
        rand.setSeed(seed);
    }

    public void draw(List<float> model, List<float>? color, Blend? blend)
    {
        mesh.draw(this, model, color, blend);
    }

    public int createMesh(Mesh mesh)
    {
        List<float>? color = null;
        float height = size * 0.5f;
        float z = 0;
        float sz = 1;
        if (type == BaseShapeShapeType.BRIDGE)
            z = z + (height);
        if (type != BaseShapeShapeType.SHIP_DESTROYED)
            color = [r, g, b, 1];
        int first1 = mesh.vertexCount();
        if (type != BaseShapeShapeType.BRIDGE)
            createLoop(mesh, color, sz, z, false, true);
        else
            createSquareLoop(mesh, color, sz, z, false, 1);
        mesh.LineStrip(first1, mesh.vertexCount() - first1, true);
        if ((((type != BaseShapeShapeType.SHIP_SHADOW) && (type != BaseShapeShapeType.SHIP_DESTROYED)) && (type != BaseShapeShapeType.PLATFORM_DESTROYED)) && (type != BaseShapeShapeType.TURRET_DESTROYED))
        {
            color = [r * 0.4f, g * 0.4f, b * 0.4f, 1];
            int first2 = mesh.vertexCount();
            createLoop(mesh, color, sz, z, true);
            mesh.Fan(first2, mesh.vertexCount() - first2);
        }

        switch (type)
        {
            case BaseShapeShapeType.SHIP or BaseShapeShapeType.SHIP_ROUNDTAIL or BaseShapeShapeType.SHIP_SHADOW or BaseShapeShapeType.SHIP_DAMAGED or BaseShapeShapeType.SHIP_DESTROYED:
            {
                if (type != BaseShapeShapeType.SHIP_DESTROYED)
                    color = [r * 0.4f, g * 0.4f, b * 0.4f, 1];
                for (int i = 0; i < 3; i++)
                {
                    z = z - (height / 4);
                    sz = sz - (0.2f);
                    int first3 = mesh.vertexCount();
                    createLoop(mesh, color, sz, z);
                    mesh.LineStrip(first3, mesh.vertexCount() - first3, true);
                }

                break;
            }

            case BaseShapeShapeType.PLATFORM or BaseShapeShapeType.PLATFORM_DAMAGED or BaseShapeShapeType.PLATFORM_DESTROYED:
            {
                color = [r * 0.4f, g * 0.4f, b * 0.4f, 1];
                for (int i = 0; i < 3; i++)
                {
                    z = z - (height / 3);
                    foreach (var pp in pillarPos)
                    {
                        int first4 = mesh.vertexCount();
                        createPillar(mesh, color, pp, size * 0.2f, z);
                        mesh.LineStrip(first4, mesh.vertexCount() - first4, true);
                    }
                }

                break;
            }

            case BaseShapeShapeType.BRIDGE or BaseShapeShapeType.TURRET or BaseShapeShapeType.TURRET_DAMAGED:
            {
                color = [r * 0.6f, g * 0.6f, b * 0.6f, 1];
                z = z + (height);
                sz = sz - (0.33f);
                int first5 = mesh.vertexCount();
                if (type == BaseShapeShapeType.BRIDGE)
                    createSquareLoop(mesh, color, sz, z);
                else
                    createSquareLoop(mesh, color, sz, z / 2, false, 3);
                mesh.LineStrip(first5, mesh.vertexCount() - first5, true);
                color = [r * 0.25f, g * 0.25f, b * 0.25f, 1];
                int first6 = mesh.vertexCount();
                if (type == BaseShapeShapeType.BRIDGE)
                    createSquareLoop(mesh, color, sz, z, true);
                else
                    createSquareLoop(mesh, color, sz, z / 2, true, 3);
                mesh.Fan(first6, mesh.vertexCount() - first6);
                break;
            }

            case BaseShapeShapeType.TURRET_DESTROYED:
            {
                break;
            }
            default:
                break;
        }
        return 0;
    }

    public void createLoop(Mesh mesh, List<float>? color, float s, float z, bool backToFirst = false, bool entry = false)
    {
        float d = 0;
        int pn = 0;
        bool firstPoint = true;
        float fpx = 0;
        float fpy = 0;
        for (int i = 0; i < POINT_NUM; i++)
        {
            if (((((type != BaseShapeShapeType.SHIP) && (type != BaseShapeShapeType.SHIP_DESTROYED)) && (type != BaseShapeShapeType.SHIP_DAMAGED)) && (i > POINT_NUM * 2 / 5)) && (i <= POINT_NUM * 3 / 5))
                continue;
            if ((((type == BaseShapeShapeType.TURRET) || (type == BaseShapeShapeType.TURRET_DAMAGED)) || (type == BaseShapeShapeType.TURRET_DESTROYED)) && ((i <= POINT_NUM / 5) || (i > POINT_NUM * 4 / 5)))
                continue;
            d = Math.PI * 2 * i / POINT_NUM;
            float cx = Math.Sin(d) * size * s * (1 - distRatio);
            float cy = Math.Cos(d) * size * s;
            float sx = 0;
            float sy = 0;
            if ((i == POINT_NUM / 4) || (i == POINT_NUM / 4 * 3))
                sy = 0;
            else
                sy = 1 / (1 + Math.Abs(Math.Tan(d)));
            sx = 1 - sy;
            if (i >= POINT_NUM / 2)
                sx = sx * (-1);
            if ((i >= POINT_NUM / 4) && (i <= POINT_NUM / 4 * 3))
                sy = sy * (-1);
            sx = sx * (size * s * (1 - distRatio));
            sy = sy * (size * s);
            float px = cx * (1 - spinyRatio) + sx * spinyRatio;
            float py = cy * (1 - spinyRatio) + sy * spinyRatio;
            mesh.Vertex(px, py, z, color);
            if (backToFirst && firstPoint)
            {
                fpx = px;
                fpy = py;
                firstPoint = false;
            }

            if (entry)
            {
                if ((((i == POINT_NUM / 8) || (i == POINT_NUM / 8 * 3)) || (i == POINT_NUM / 8 * 5)) || (i == POINT_NUM / 8 * 7))
                    pillarPos.Add(new Vector { x = px * 0.8f, y = py * 0.8f });
                pointPos.Add(new Vector { x = px, y = py });
                pointDeg.Add(d);
            }
        }

        if (backToFirst)
            mesh.Vertex(fpx, fpy, z, color);
    }

    public void createSquareLoop(Mesh mesh, List<float>? color, float s, float z, bool backToFirst = false, float yRatio = 1)
    {
        float d = 0;
        int pn = 0;
        if (backToFirst)
            pn = 4;
        else
            pn = 3;
        for (int i = 0; i <= pn; i++)
        {
            d = Math.PI * 2 * i / 4 + Math.PI / 4;
            float px = Math.Sin(d) * size * s;
            float py = Math.Cos(d) * size * s;
            if (py > 0)
                py = py * (yRatio);
            mesh.Vertex(px, py, z, color);
        }
    }

    public void createPillar(Mesh mesh, List<float>? color, Vector p, float s, float z)
    {
        float d = 0;
        for (int i = 0; i < PILLAR_POINT_NUM; i++)
        {
            d = Math.PI * 2 * i / PILLAR_POINT_NUM;
            mesh.Vertex(Math.Sin(d) * s + p.x, Math.Cos(d) * s + p.y, z, color);
        }
    }

    public List<Vector> getPointPos()
    {
        _ = mesh.getMesh(this);
        return pointPos;
    }

    public List<float> getPointDeg()
    {
        _ = mesh.getMesh(this);
        return pointDeg;
    }

    // sr 倍の当たりが、中心から (ax, ay) 離れた c に重なるか。
    public bool checkCollision(float ax, float ay, float sr, Collidable c)
    {
        if (collision is not { } own)
            return false;
        float ox = own.x * sr;
        float oy = own.y * sr;
        float cx = ox + c.getCollision().x;
        float cy = oy + c.getCollision().y;
        return (ax <= cx) && (ay <= cy);
    }

    public void addWake(WakePool wakes, Vector pos, float deg, float spd, float sr = 1)
    {
        float sp = spd;
        if (sp > 0.1f)
            sp = 0.1f;
        float sz = size;
        if (sz > 10)
            sz = 10;
        wakePos.x = pos.x + Math.Sin(deg + Math.PI / 2 + 0.7f) * size * 0.5f * sr;
        wakePos.y = pos.y + Math.Cos(deg + Math.PI / 2 + 0.7f) * size * 0.5f * sr;
        Wake w = wakes.getInstanceForced();
        w.set(wakePos, deg + Math.PI - 0.2f + rand.nextSignedFloat(0.1f), sp, 40, sz * 32 * sr);
        wakePos.x = pos.x + Math.Sin(deg - Math.PI / 2 - 0.7f) * size * 0.5f * sr;
        wakePos.y = pos.y + Math.Cos(deg - Math.PI / 2 - 0.7f) * size * 0.5f * sr;
        w = wakes.getInstanceForced();
        w.set(wakePos, deg + Math.PI + 0.2f + rand.nextSignedFloat(0.1f), sp, 40, sz * 32 * sr);
    }

    public bool checkShipCollision(float x, float y, float deg, float sr = 1)
    {
        float cs = size * (1 - distRatio) * 1.1f * sr;
        if (dist(x, y, 0, 0) < cs)
            return true;
        float ofs = 0;
        while (true)
        {
            ofs = ofs + (cs);
            cs = cs * (distRatio);
            if (cs < 0.2f)
                return false;
            if ((dist(x, y, Math.Sin(deg) * ofs, Math.Cos(deg) * ofs) < cs) || (dist(x, y, -Math.Sin(deg) * ofs, -Math.Cos(deg) * ofs) < cs))
                return true;
        }
    }

    public float dist(float x, float y, float px, float py)
    {
        float ax = Math.Abs(x - px);
        float ay = Math.Abs(y - py);
        if (ax > ay)
            return ax + ay / 2;
        else
            return ay + ax / 2;
    }
}

// 砲の形を size 倍にしたもの。type は TurretShapeTurretShapeType。
class TurretShape
{
    static List<BaseShape> shapes = [
        new BaseShape { size = 1, distRatio = 0, spinyRatio = 0, type = BaseShapeShapeType.TURRET, r = 1, g = 0.8f, b = 0.8f, collision = new Vector { x = 0.5f, y = 0.5f } },
        new BaseShape { size = 1, distRatio = 0, spinyRatio = 0, type = BaseShapeShapeType.TURRET_DAMAGED, r = 0.9f, g = 0.9f, b = 1 },
        new BaseShape { size = 1, distRatio = 0, spinyRatio = 0, type = BaseShapeShapeType.TURRET_DESTROYED, r = 0.8f, g = 0.33f, b = 0.66f }
    ];
    public required int type;
    public float size = 0;

    public void draw(List<float> model, List<float>? color, Blend? blend)
    {
        shapes[type].draw(Transform.Scale(model, size, size, size), color, blend);
    }

    public bool checkCollision(float ax, float ay, Collidable c)
    {
        return shapes[type].checkCollision(ax, ay, size, c);
    }
}

// 敵の形を size 倍にしたもの。type は EnemyShapeEnemyShapeType。
class EnemyShape
{
    public const float MIDDLE_COLOR_R = 1;
    public const float MIDDLE_COLOR_G = 0.6f;
    public const float MIDDLE_COLOR_B = 0.5f;
    static List<BaseShape> shapes = [
        new BaseShape { size = 1, distRatio = 0.5f, spinyRatio = 0.1f, type = BaseShapeShapeType.SHIP, r = 0.9f, g = 0.7f, b = 0.5f },
        new BaseShape { size = 1, distRatio = 0.5f, spinyRatio = 0.1f, type = BaseShapeShapeType.SHIP_DAMAGED, r = 0.5f, g = 0.5f, b = 0.9f },
        new BaseShape { size = 0.66f, distRatio = 0, spinyRatio = 0, type = BaseShapeShapeType.BRIDGE, r = 1, g = 0.2f, b = 0.3f, collision = new Vector { x = 0.66f / 2, y = 0.66f / 2 } },
        new BaseShape { size = 1, distRatio = 0.7f, spinyRatio = 0.33f, type = BaseShapeShapeType.SHIP, r = MIDDLE_COLOR_R, g = MIDDLE_COLOR_G, b = MIDDLE_COLOR_B },
        new BaseShape { size = 1, distRatio = 0.7f, spinyRatio = 0.33f, type = BaseShapeShapeType.SHIP_DAMAGED, r = 0.5f, g = 0.5f, b = 0.9f },
        new BaseShape { size = 1, distRatio = 0.7f, spinyRatio = 0.33f, type = BaseShapeShapeType.SHIP_DESTROYED, r = 0, g = 0, b = 0 },
        new BaseShape { size = 0.66f, distRatio = 0, spinyRatio = 0, type = BaseShapeShapeType.BRIDGE, r = 1, g = 0.2f, b = 0.3f, collision = new Vector { x = 0.66f / 2, y = 0.66f / 2 } },
        new BaseShape { size = 1, distRatio = 0, spinyRatio = 0, type = BaseShapeShapeType.PLATFORM, r = 1, g = 0.6f, b = 0.7f },
        new BaseShape { size = 1, distRatio = 0, spinyRatio = 0, type = BaseShapeShapeType.PLATFORM_DAMAGED, r = 0.5f, g = 0.5f, b = 0.9f },
        new BaseShape { size = 1, distRatio = 0, spinyRatio = 0, type = BaseShapeShapeType.PLATFORM_DESTROYED, r = 1, g = 0.6f, b = 0.7f },
        new BaseShape { size = 0.5f, distRatio = 0, spinyRatio = 0, type = BaseShapeShapeType.BRIDGE, r = 1, g = 0.2f, b = 0.3f, collision = new Vector { x = 0.5f / 2, y = 0.5f / 2 } }
    ];
    public required int type;
    public float size = 0;

    public BaseShape shape()
    {
        return shapes[type];
    }

    public void draw(List<float> model, List<float>? color, Blend? blend)
    {
        shape().draw(Transform.Scale(model, size, size, size), color, blend);
    }

    public bool checkCollision(float ax, float ay, Collidable c)
    {
        return shape().checkCollision(ax, ay, size, c);
    }

    public void addWake(WakePool wakes, Vector pos, float deg, float sp)
    {
        shape().addWake(wakes, pos, deg, sp, size);
    }

    public bool checkShipCollision(float x, float y, float deg)
    {
        return shape().checkShipCollision(x, y, deg, size);
    }
}

// 敵の弾の形を size 倍にしたもの。type は BulletShapeBulletShapeType。
class BulletShape
{
    static List<Drawable> shapes = [
        new NormalBulletShape { },
        new SmallBulletShape { },
        new MovingTurretBulletShape { },
        new DestructiveBulletShape { }
    ];
    public int type = BulletShapeBulletShapeType.NORMAL;
    public float size = 0;

    public void draw(List<float> model, List<float>? color, Blend? blend)
    {
        shapes[type].draw(Transform.Scale(model, size, size, size), color, blend);
    }
}

class NormalBulletShape : Drawable, MeshBuilder
{
    ShapeMesh mesh = new ShapeMesh { };
    public void draw(List<float> model, List<float>? color, Blend? blend)
    {
        mesh.draw(this, model, color, blend);
    }

    public int createMesh(Mesh mesh)
    {
        List<float>? color = null;
        color = [1, 1, 0.3f, 1];
        int first1 = mesh.vertexCount();
        mesh.Vertex(0.2f, -0.25f, 0.2f, color);
        mesh.Vertex(0, 0.33f, 0, color);
        mesh.Vertex(-0.2f, -0.25f, -0.2f, color);
        mesh.LineStrip(first1, mesh.vertexCount() - first1);
        int first2 = mesh.vertexCount();
        mesh.Vertex(-0.2f, -0.25f, 0.2f, color);
        mesh.Vertex(0, 0.33f, 0, color);
        mesh.Vertex(0.2f, -0.25f, -0.2f, color);
        mesh.LineStrip(first2, mesh.vertexCount() - first2);
        int opaqueCount = mesh.count();
        color = [0.5f, 0.2f, 0.1f, 1];
        int first3 = mesh.vertexCount();
        mesh.Vertex(0, 0.33f, 0, color);
        mesh.Vertex(0.2f, -0.25f, 0.2f, color);
        mesh.Vertex(-0.2f, -0.25f, 0.2f, color);
        mesh.Vertex(-0.2f, -0.25f, -0.2f, color);
        mesh.Vertex(0.2f, -0.25f, -0.2f, color);
        mesh.Vertex(0.2f, -0.25f, 0.2f, color);
        mesh.Fan(first3, mesh.vertexCount() - first3);
        return opaqueCount;
    }
}

class SmallBulletShape : Drawable, MeshBuilder
{
    ShapeMesh mesh = new ShapeMesh { };
    public void draw(List<float> model, List<float>? color, Blend? blend)
    {
        mesh.draw(this, model, color, blend);
    }

    public int createMesh(Mesh mesh)
    {
        List<float>? color = null;
        color = [0.6f, 0.9f, 0.3f, 1];
        int first1 = mesh.vertexCount();
        mesh.Vertex(0.25f, -0.25f, 0.25f, color);
        mesh.Vertex(0, 0.33f, 0, color);
        mesh.Vertex(-0.25f, -0.25f, -0.25f, color);
        mesh.LineStrip(first1, mesh.vertexCount() - first1);
        int first2 = mesh.vertexCount();
        mesh.Vertex(-0.25f, -0.25f, 0.25f, color);
        mesh.Vertex(0, 0.33f, 0, color);
        mesh.Vertex(0.25f, -0.25f, -0.25f, color);
        mesh.LineStrip(first2, mesh.vertexCount() - first2);
        int opaqueCount = mesh.count();
        color = [0.2f, 0.4f, 0.1f, 1];
        int first3 = mesh.vertexCount();
        mesh.Vertex(0, 0.33f, 0, color);
        mesh.Vertex(0.25f, -0.25f, 0.25f, color);
        mesh.Vertex(-0.25f, -0.25f, 0.25f, color);
        mesh.Vertex(-0.25f, -0.25f, -0.25f, color);
        mesh.Vertex(0.25f, -0.25f, -0.25f, color);
        mesh.Vertex(0.25f, -0.25f, 0.25f, color);
        mesh.Fan(first3, mesh.vertexCount() - first3);
        return opaqueCount;
    }
}

class MovingTurretBulletShape : Drawable, MeshBuilder
{
    ShapeMesh mesh = new ShapeMesh { };
    public void draw(List<float> model, List<float>? color, Blend? blend)
    {
        mesh.draw(this, model, color, blend);
    }

    public int createMesh(Mesh mesh)
    {
        List<float>? color = null;
        color = [0.7f, 0.5f, 0.9f, 1];
        int first1 = mesh.vertexCount();
        mesh.Vertex(0.25f, -0.25f, 0.25f, color);
        mesh.Vertex(0, 0.33f, 0, color);
        mesh.Vertex(-0.25f, -0.25f, -0.25f, color);
        mesh.LineStrip(first1, mesh.vertexCount() - first1);
        int first2 = mesh.vertexCount();
        mesh.Vertex(-0.25f, -0.25f, 0.25f, color);
        mesh.Vertex(0, 0.33f, 0, color);
        mesh.Vertex(0.25f, -0.25f, -0.25f, color);
        mesh.LineStrip(first2, mesh.vertexCount() - first2);
        int opaqueCount = mesh.count();
        color = [0.2f, 0.2f, 0.3f, 1];
        int first3 = mesh.vertexCount();
        mesh.Vertex(0, 0.33f, 0, color);
        mesh.Vertex(0.25f, -0.25f, 0.25f, color);
        mesh.Vertex(-0.25f, -0.25f, 0.25f, color);
        mesh.Vertex(-0.25f, -0.25f, -0.25f, color);
        mesh.Vertex(0.25f, -0.25f, -0.25f, color);
        mesh.Vertex(0.25f, -0.25f, 0.25f, color);
        mesh.Fan(first3, mesh.vertexCount() - first3);
        return opaqueCount;
    }
}

class DestructiveBulletShape : Drawable, MeshBuilder
{
    ShapeMesh mesh = new ShapeMesh { };
    public void draw(List<float> model, List<float>? color, Blend? blend)
    {
        mesh.draw(this, model, color, blend);
    }

    public int createMesh(Mesh mesh)
    {
        List<float>? color = null;
        color = [0.9f, 0.9f, 0.6f, 1];
        int first1 = mesh.vertexCount();
        mesh.Vertex(0.2f, 0, 0, color);
        mesh.Vertex(0, 0.4f, 0, color);
        mesh.Vertex(-0.2f, 0, 0, color);
        mesh.Vertex(0, -0.4f, 0, color);
        mesh.LineStrip(first1, mesh.vertexCount() - first1, true);
        int opaqueCount = mesh.count();
        color = [0.7f, 0.5f, 0.4f, 1];
        int first2 = mesh.vertexCount();
        mesh.Vertex(0.2f, 0, 0, color);
        mesh.Vertex(0, 0.4f, 0, color);
        mesh.Vertex(-0.2f, 0, 0, color);
        mesh.Vertex(0, -0.4f, 0, color);
        mesh.Fan(first2, mesh.vertexCount() - first2);
        return opaqueCount;
    }
}

class CrystalShape : Drawable, MeshBuilder
{
    ShapeMesh mesh = new ShapeMesh { };
    public void draw(List<float> model, List<float>? color, Blend? blend)
    {
        mesh.draw(this, model, color, blend);
    }

    public int createMesh(Mesh mesh)
    {
        List<float>? color = null;
        color = [0.6f, 1, 0.7f, 1];
        int first1 = mesh.vertexCount();
        mesh.Vertex(-0.2f, 0.2f, 0, color);
        mesh.Vertex(0.2f, 0.2f, 0, color);
        mesh.Vertex(0.2f, -0.2f, 0, color);
        mesh.Vertex(-0.2f, -0.2f, 0, color);
        mesh.LineStrip(first1, mesh.vertexCount() - first1, true);
        return 0;
    }
}

class ShieldShape : Drawable, MeshBuilder
{
    ShapeMesh mesh = new ShapeMesh { };
    public void draw(List<float> model, List<float>? color, Blend? blend)
    {
        mesh.draw(this, model, color, blend);
    }

    public int createMesh(Mesh mesh)
    {
        List<float>? color = null;
        color = [0.5f, 0.5f, 0.7f, 1];
        int first1 = mesh.vertexCount();
        float d = 0;
        for (int i = 0; i < 8; i++)
        {
            mesh.Vertex(Math.Sin(d), Math.Cos(d), 0, color);
            d = d + (Math.PI / 4);
        }

        mesh.LineStrip(first1, mesh.vertexCount() - first1, true);
        int first2 = mesh.vertexCount();
        color = [0, 0, 0, 1];
        mesh.Vertex(0, 0, 0, color);
        d = 0;
        color = [0.3f, 0.3f, 0.5f, 1];
        for (int i = 0; i < 9; i++)
        {
            mesh.Vertex(Math.Sin(d), Math.Cos(d), 0, color);
            d = d + (Math.PI / 4);
        }

        mesh.Fan(first2, mesh.vertexCount() - first2);
        return 0;
    }
}

static class BulletShapeBulletShapeType
{
    public const int NORMAL = 0;
    public const int SMALL = 1;
    public const int MOVING_TURRET = 2;
    public const int DESTRUCTIVE = 3;
}

static class EnemyShapeEnemyShapeType
{
    public const int SMALL = 0;
    public const int SMALL_DAMAGED = 1;
    public const int SMALL_BRIDGE = 2;
    public const int MIDDLE = 3;
    public const int MIDDLE_DAMAGED = 4;
    public const int MIDDLE_DESTROYED = 5;
    public const int MIDDLE_BRIDGE = 6;
    public const int PLATFORM = 7;
    public const int PLATFORM_DAMAGED = 8;
    public const int PLATFORM_DESTROYED = 9;
    public const int PLATFORM_BRIDGE = 10;
}

static class TurretShapeTurretShapeType
{
    public const int NORMAL = 0;
    public const int DAMAGED = 1;
    public const int DESTROYED = 2;
}

static class BaseShapeShapeType
{
    public const int SHIP = 0;
    public const int SHIP_ROUNDTAIL = 1;
    public const int SHIP_SHADOW = 2;
    public const int PLATFORM = 3;
    public const int TURRET = 4;
    public const int BRIDGE = 5;
    public const int SHIP_DAMAGED = 6;
    public const int SHIP_DESTROYED = 7;
    public const int PLATFORM_DAMAGED = 8;
    public const int PLATFORM_DESTROYED = 9;
    public const int TURRET_DAMAGED = 10;
    public const int TURRET_DESTROYED = 11;
}
