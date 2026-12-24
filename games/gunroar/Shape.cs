// Copyright 2005 Kenta Cho. Some rights reserved.
using Lub;

class BaseShape : DrawableShape
{
    public required Mesh mesh;
    public int opaqueCount = 0;
    public const int POINT_NUM = 16;
    public static GunroarRand rand = Gunroarnew Rand { };
    public static Vector wakePos = new Vector { };
    public required float size;
    public required float distRatio;
    public required float spinyRatio;
    public required int type;
    public required float r;
    public required float g;
    public required float b;
    public const int PILLAR_POINT_NUM = 8;
    public List<Vector> pillarPos = [];
    public List<Vector> _pointPos = [];
    public List<float> _pointDeg = [];
    public static void setRandSeed(int seed)
    {
        rand.setSeed(seed);
    }

    public static BaseShape Make(float size, float distRatio, float spinyRatio, int type, float r, float g, float b)
    {
        var made = new BaseShape
        {
            size = size,
            distRatio = distRatio,
            spinyRatio = spinyRatio,
            type = type,
            r = r,
            g = g,
            b = b,
            mesh = ShapeMesh.create(),
        };
        made.createMesh();
        return made;
    }

    public void close()
    {
        mesh = null;
    }

    public void draw(List<float> model, List<float> color, Blend? blend)
    {
        ShapeMesh.draw(mesh, opaqueCount, model, color, blend);
    }

    public void createMesh()
    {
        List<float> color = null;
        float height = size * 0.5f;
        float z = 0;
        float sz = 1;
        if (type == BaseShapeShapeType.BRIDGE)
            z = z + (height);
        if (type != BaseShapeShapeType.SHIP_DESTROYED)
            color = [r, g, b, 1];
        int first1 = mesh.vertexCount();
        if (type != BaseShapeShapeType.BRIDGE)
            createLoop(color, sz, z, false, true);
        else
            createSquareLoop(color, sz, z, false, 1);
        mesh.LineStrip(first1, mesh.vertexCount() - first1, true);
        if ((((type != BaseShapeShapeType.SHIP_SHADOW) && (type != BaseShapeShapeType.SHIP_DESTROYED)) && (type != BaseShapeShapeType.PLATFORM_DESTROYED)) && (type != BaseShapeShapeType.TURRET_DESTROYED))
        {
            color = [r * 0.4f, g * 0.4f, b * 0.4f, 1];
            int first2 = mesh.vertexCount();
            createLoop(color, sz, z, true);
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
                    createLoop(color, sz, z);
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
                        createPillar(color, pp, size * 0.2f, z);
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
                    createSquareLoop(color, sz, z);
                else
                    createSquareLoop(color, sz, z / 2, false, 3);
                mesh.LineStrip(first5, mesh.vertexCount() - first5, true);
                color = [r * 0.25f, g * 0.25f, b * 0.25f, 1];
                int first6 = mesh.vertexCount();
                if (type == BaseShapeShapeType.BRIDGE)
                    createSquareLoop(color, sz, z, true);
                else
                    createSquareLoop(color, sz, z / 2, true, 3);
                mesh.Fan(first6, mesh.vertexCount() - first6);
                break;
            }

            case BaseShapeShapeType.TURRET_DESTROYED:
            {
                break;
            }
        }
    }

    public void createLoop(List<float> color, float s, float z, bool backToFirst = false, bool entry = false)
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
            float cx = GameMath.sin(d) * size * s * (1 - distRatio);
            float cy = GameMath.cos(d) * size * s;
            float sx = 0;
            float sy = 0;
            if ((i == POINT_NUM / 4) || (i == POINT_NUM / 4 * 3))
                sy = 0;
            else
                sy = 1 / (1 + GameMath.fabs(GameMath.tan(d)));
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
                _pointPos.Add(new Vector { x = px, y = py });
                _pointDeg.Add(d);
            }
        }

        if (backToFirst)
            mesh.Vertex(fpx, fpy, z, color);
    }

    public void createSquareLoop(List<float> color, float s, float z, bool backToFirst = false, float yRatio = 1)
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
            float px = GameMath.sin(d) * size * s;
            float py = GameMath.cos(d) * size * s;
            if (py > 0)
                py = py * (yRatio);
            mesh.Vertex(px, py, z, color);
        }
    }

    public void createPillar(List<float> color, Vector p, float s, float z)
    {
        float d = 0;
        for (int i = 0; i < PILLAR_POINT_NUM; i++)
        {
            d = Math.PI * 2 * i / PILLAR_POINT_NUM;
            mesh.Vertex(GameMath.sin(d) * s + p.x, GameMath.cos(d) * s + p.y, z, color);
        }
    }

    public void addWake(WakePool wakes, Vector pos, float deg, float spd, float sr = 1)
    {
        float sp = spd;
        if (sp > 0.1f)
            sp = 0.1f;
        float sz = size;
        if (sz > 10)
            sz = 10;
        wakePos.x = pos.x + GameMath.sin(deg + Math.PI / 2 + 0.7f) * size * 0.5f * sr;
        wakePos.y = pos.y + GameMath.cos(deg + Math.PI / 2 + 0.7f) * size * 0.5f * sr;
        Wake w = wakes.getInstanceForced();
        w.set(wakePos, deg + Math.PI - 0.2f + rand.nextSignedFloat(0.1f), sp, 40, sz * 32 * sr);
        wakePos.x = pos.x + GameMath.sin(deg - Math.PI / 2 - 0.7f) * size * 0.5f * sr;
        wakePos.y = pos.y + GameMath.cos(deg - Math.PI / 2 - 0.7f) * size * 0.5f * sr;
        w = wakes.getInstanceForced();
        w.set(wakePos, deg + Math.PI + 0.2f + rand.nextSignedFloat(0.1f), sp, 40, sz * 32 * sr);
    }

    // TODO(tcs): make this property two methods, or a field
    public List<Vector> pointPos()
    {
        get
        {
            return _pointPos;
        }

        set
        {
            _pointPos = value;
        }
    }

    // TODO(tcs): make this property two methods, or a field
    public List<float> pointDeg()
    {
        get
        {
            return _pointDeg;
        }

        set
        {
            _pointDeg = value;
        }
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
            if ((dist(x, y, GameMath.sin(deg) * ofs, GameMath.cos(deg) * ofs) < cs) || (dist(x, y, -GameMath.sin(deg) * ofs, -GameMath.cos(deg) * ofs) < cs))
                return true;
        }
    }

    public float dist(float x, float y, float px, float py)
    {
        float ax = GameMath.fabs(x - px);
        float ay = GameMath.fabs(y - py);
        if (ax > ay)
            return ax + ay / 2;
        else
            return ay + ax / 2;
    }
}

class CollidableBaseShape : DrawableShape, Collidable
{
    public required BaseShape baseShape;
    public Vector getCollision()
    {
        return collisionBounds();
    }

    public bool checkCollision(float ax, float ay, Collidable shape = null)
    {
        float cx = 0;
        float cy = 0;
        if (shape != null)
        {
            cx = collisionBounds().x + shape.getCollision().x;
            cy = collisionBounds().y + shape.getCollision().y;
        }
        else
        {
            cx = collisionBounds().x;
            cy = collisionBounds().y;
        }

        if ((ax <= cx) && (ay <= cy))
            return true;
        else
            return false;
    }

    public required Vector _collision;
    public static CollidableBaseShape Make(float size, float distRatio, float spinyRatio, int type, float r, float g, float b)
    {
        return new CollidableBaseShape
        {
            baseShape = BaseShape.Make(size, distRatio, spinyRatio, type, r, g, b),
            _collision = new Vector { x = size / 2, y = size / 2 },
        };
    }

    public void close()
    {
        baseShape.close();
    }

    public void draw(List<float> model, List<float> color, Blend? blend)
    {
        baseShape.draw(model, color, blend);
    }

    // TODO(tcs): make this property two methods, or a field
    public Vector collisionBounds()
    {
        get
        {
            return _collision;
        }

        set
        {
            _collision = value;
        }
    }
}

class TurretShape
{
    public static List<DrawableShape> shapes = [];
    public ResizableDrawable resizable = new ResizableDrawable { };
    public static void init()
    {
        shapes.Add(CollidableBaseShape.Make(1, 0, 0, BaseShapeShapeType.TURRET, 1, 0.8f, 0.8f));
        shapes.Add(BaseShape.Make(1, 0, 0, BaseShapeShapeType.TURRET_DAMAGED, 0.9f, 0.9f, 1));
        shapes.Add(BaseShape.Make(1, 0, 0, BaseShapeShapeType.TURRET_DESTROYED, 0.8f, 0.33f, 0.66f));
    }

    public static void close()
    {
        foreach (var s in shapes)
            s.close();
    }

    public static TurretShape Make(int t)
    {
        var turretShape = new TurretShape { };
        // tcs2c は派生 interface から基底 interface への暗黙の変換を通さないので cast する
        // TODO(tcs): shape is a method now: set it with a method of its own
        turretShape.resizable.shape() = (Drawable)shapes[t];
        return turretShape;
    }

    // TODO(tcs): make this property two methods, or a field
    public float size()
    {
        get
        {
            return resizable.size();
        }

        set
        {
            // TODO(tcs): size is a method now: set it with a method of its own
            resizable.size() = value;
        }
    }

    public void draw(List<float> model, List<float> color, Blend? blend)
    {
        resizable.draw(model, color, blend);
    }

    public bool checkCollision(float ax, float ay, Collidable shape = null)
    {
        return resizable.checkCollision(ax, ay, shape);
    }
}

class EnemyShape
{
    public const float MIDDLE_COLOR_R = 1;
    public const float MIDDLE_COLOR_G = 0.6f;
    public const float MIDDLE_COLOR_B = 0.5f;
    public static List<DrawableShape> shapes = [];
    public ResizableDrawable resizable = new ResizableDrawable { };
    public static void init()
    {
        shapes.Add(BaseShape.Make(1, 0.5f, 0.1f, BaseShapeShapeType.SHIP, 0.9f, 0.7f, 0.5f));
        shapes.Add(BaseShape.Make(1, 0.5f, 0.1f, BaseShapeShapeType.SHIP_DAMAGED, 0.5f, 0.5f, 0.9f));
        shapes.Add(CollidableBaseShape.Make(0.66f, 0, 0, BaseShapeShapeType.BRIDGE, 1, 0.2f, 0.3f));
        shapes.Add(BaseShape.Make(1, 0.7f, 0.33f, BaseShapeShapeType.SHIP, MIDDLE_COLOR_R, MIDDLE_COLOR_G, MIDDLE_COLOR_B));
        shapes.Add(BaseShape.Make(1, 0.7f, 0.33f, BaseShapeShapeType.SHIP_DAMAGED, 0.5f, 0.5f, 0.9f));
        shapes.Add(BaseShape.Make(1, 0.7f, 0.33f, BaseShapeShapeType.SHIP_DESTROYED, 0, 0, 0));
        shapes.Add(CollidableBaseShape.Make(0.66f, 0, 0, BaseShapeShapeType.BRIDGE, 1, 0.2f, 0.3f));
        shapes.Add(BaseShape.Make(1, 0, 0, BaseShapeShapeType.PLATFORM, 1, 0.6f, 0.7f));
        shapes.Add(BaseShape.Make(1, 0, 0, BaseShapeShapeType.PLATFORM_DAMAGED, 0.5f, 0.5f, 0.9f));
        shapes.Add(BaseShape.Make(1, 0, 0, BaseShapeShapeType.PLATFORM_DESTROYED, 1, 0.6f, 0.7f));
        shapes.Add(CollidableBaseShape.Make(0.5f, 0, 0, BaseShapeShapeType.BRIDGE, 1, 0.2f, 0.3f));
    }

    public static void close()
    {
        foreach (var s in shapes)
            s.close();
    }

    public static EnemyShape Make(int t)
    {
        var enemyShape = new EnemyShape { };
        // tcs2c は派生 interface から基底 interface への暗黙の変換を通さないので cast する
        // TODO(tcs): shape is a method now: set it with a method of its own
        enemyShape.resizable.shape() = (Drawable)shapes[t];
        return enemyShape;
    }

    public Drawable shape()
    {
        return resizable.shape();
    }

    // TODO(tcs): make this property two methods, or a field
    public float size()
    {
        get
        {
            return resizable.size();
        }

        set
        {
            // TODO(tcs): size is a method now: set it with a method of its own
            resizable.size() = value;
        }
    }

    public void draw(List<float> model, List<float> color, Blend? blend)
    {
        resizable.draw(model, color, blend);
    }

    public bool checkCollision(float ax, float ay, Collidable shape = null)
    {
        return resizable.checkCollision(ax, ay, shape);
    }

    public void addWake(WakePool wakes, Vector pos, float deg, float sp)
    {
        ((BaseShape)shape()).addWake(wakes, pos, deg, sp, size());
    }

    public bool checkShipCollision(float x, float y, float deg)
    {
        return ((BaseShape)shape()).checkShipCollision(x, y, deg, size());
    }
}

class BulletShape
{
    public static List<DrawableShape> shapes = [];
    public ResizableDrawable resizable = new ResizableDrawable { };
    public static void init()
    {
        shapes.Add(NormalBulletShape.Make());
        shapes.Add(SmallBulletShape.Make());
        shapes.Add(MovingTurretBulletShape.Make());
        shapes.Add(DestructiveBulletShape.Make());
    }

    public static void close()
    {
        foreach (var s in shapes)
            s.close();
    }

    public void set(int t)
    {
        // tcs2c は派生 interface から基底 interface への暗黙の変換を通さないので cast する
        // TODO(tcs): shape is a method now: set it with a method of its own
        resizable.shape() = (Drawable)shapes[t];
    }

    // TODO(tcs): make this property two methods, or a field
    public float size()
    {
        get
        {
            return resizable.size();
        }

        set
        {
            // TODO(tcs): size is a method now: set it with a method of its own
            resizable.size() = value;
        }
    }

    public void draw(List<float> model, List<float> color, Blend? blend)
    {
        resizable.draw(model, color, blend);
    }
}

class NormalBulletShape : DrawableShape
{
    public required Mesh mesh;
    public int opaqueCount = 0;
    public static NormalBulletShape Make()
    {
        var normalBulletShape = new NormalBulletShape { mesh = ShapeMesh.create() };
        normalBulletShape.createMesh();
        return normalBulletShape;
    }

    public void close()
    {
        mesh = null;
    }

    public void draw(List<float> model, List<float> color, Blend? blend)
    {
        ShapeMesh.draw(mesh, opaqueCount, model, color, blend);
    }

    public void createMesh()
    {
        List<float> color = null;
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
        opaqueCount = mesh.count();
        color = [0.5f, 0.2f, 0.1f, 1];
        int first3 = mesh.vertexCount();
        mesh.Vertex(0, 0.33f, 0, color);
        mesh.Vertex(0.2f, -0.25f, 0.2f, color);
        mesh.Vertex(-0.2f, -0.25f, 0.2f, color);
        mesh.Vertex(-0.2f, -0.25f, -0.2f, color);
        mesh.Vertex(0.2f, -0.25f, -0.2f, color);
        mesh.Vertex(0.2f, -0.25f, 0.2f, color);
        mesh.Fan(first3, mesh.vertexCount() - first3);
    }
}

class SmallBulletShape : DrawableShape
{
    public required Mesh mesh;
    public int opaqueCount = 0;
    public static SmallBulletShape Make()
    {
        var smallBulletShape = new SmallBulletShape { mesh = ShapeMesh.create() };
        smallBulletShape.createMesh();
        return smallBulletShape;
    }

    public void close()
    {
        mesh = null;
    }

    public void draw(List<float> model, List<float> color, Blend? blend)
    {
        ShapeMesh.draw(mesh, opaqueCount, model, color, blend);
    }

    public void createMesh()
    {
        List<float> color = null;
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
        opaqueCount = mesh.count();
        color = [0.2f, 0.4f, 0.1f, 1];
        int first3 = mesh.vertexCount();
        mesh.Vertex(0, 0.33f, 0, color);
        mesh.Vertex(0.25f, -0.25f, 0.25f, color);
        mesh.Vertex(-0.25f, -0.25f, 0.25f, color);
        mesh.Vertex(-0.25f, -0.25f, -0.25f, color);
        mesh.Vertex(0.25f, -0.25f, -0.25f, color);
        mesh.Vertex(0.25f, -0.25f, 0.25f, color);
        mesh.Fan(first3, mesh.vertexCount() - first3);
    }
}

class MovingTurretBulletShape : DrawableShape
{
    public required Mesh mesh;
    public int opaqueCount = 0;
    public static MovingTurretBulletShape Make()
    {
        var movingTurretBulletShape = new MovingTurretBulletShape { mesh = ShapeMesh.create() };
        movingTurretBulletShape.createMesh();
        return movingTurretBulletShape;
    }

    public void close()
    {
        mesh = null;
    }

    public void draw(List<float> model, List<float> color, Blend? blend)
    {
        ShapeMesh.draw(mesh, opaqueCount, model, color, blend);
    }

    public void createMesh()
    {
        List<float> color = null;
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
        opaqueCount = mesh.count();
        color = [0.2f, 0.2f, 0.3f, 1];
        int first3 = mesh.vertexCount();
        mesh.Vertex(0, 0.33f, 0, color);
        mesh.Vertex(0.25f, -0.25f, 0.25f, color);
        mesh.Vertex(-0.25f, -0.25f, 0.25f, color);
        mesh.Vertex(-0.25f, -0.25f, -0.25f, color);
        mesh.Vertex(0.25f, -0.25f, -0.25f, color);
        mesh.Vertex(0.25f, -0.25f, 0.25f, color);
        mesh.Fan(first3, mesh.vertexCount() - first3);
    }
}

class DestructiveBulletShape : DrawableShape, Collidable
{
    public required Mesh mesh;
    public int opaqueCount = 0;
    public static DestructiveBulletShape Make()
    {
        var destructiveBulletShape = new DestructiveBulletShape { mesh = ShapeMesh.create() };
        destructiveBulletShape.createMesh();
        return destructiveBulletShape;
    }

    public Vector getCollision()
    {
        return collisionBounds();
    }

    public bool checkCollision(float ax, float ay, Collidable shape = null)
    {
        float cx = 0;
        float cy = 0;
        if (shape != null)
        {
            cx = collisionBounds().x + shape.getCollision().x;
            cy = collisionBounds().y + shape.getCollision().y;
        }
        else
        {
            cx = collisionBounds().x;
            cy = collisionBounds().y;
        }

        if ((ax <= cx) && (ay <= cy))
            return true;
        else
            return false;
    }

    public Vector _collision = new Vector { };
    public void close()
    {
        mesh = null;
    }

    public void draw(List<float> model, List<float> color, Blend? blend)
    {
        ShapeMesh.draw(mesh, opaqueCount, model, color, blend);
    }

    public void createMesh()
    {
        List<float> color = null;
        color = [0.9f, 0.9f, 0.6f, 1];
        int first1 = mesh.vertexCount();
        mesh.Vertex(0.2f, 0, 0, color);
        mesh.Vertex(0, 0.4f, 0, color);
        mesh.Vertex(-0.2f, 0, 0, color);
        mesh.Vertex(0, -0.4f, 0, color);
        mesh.LineStrip(first1, mesh.vertexCount() - first1, true);
        opaqueCount = mesh.count();
        color = [0.7f, 0.5f, 0.4f, 1];
        int first2 = mesh.vertexCount();
        mesh.Vertex(0.2f, 0, 0, color);
        mesh.Vertex(0, 0.4f, 0, color);
        mesh.Vertex(-0.2f, 0, 0, color);
        mesh.Vertex(0, -0.4f, 0, color);
        mesh.Fan(first2, mesh.vertexCount() - first2);
        _collision = new Vector { x = 0.4f, y = 0.4f };
    }

    // TODO(tcs): make this property two methods, or a field
    public Vector collisionBounds()
    {
        get
        {
            return _collision;
        }

        set
        {
            _collision = value;
        }
    }
}

class CrystalShape : DrawableShape
{
    public required Mesh mesh;
    public int opaqueCount = 0;
    public static CrystalShape Make()
    {
        var crystalShape = new CrystalShape { mesh = ShapeMesh.create() };
        crystalShape.createMesh();
        return crystalShape;
    }

    public void close()
    {
        mesh = null;
    }

    public void draw(List<float> model, List<float> color, Blend? blend)
    {
        ShapeMesh.draw(mesh, opaqueCount, model, color, blend);
    }

    public void createMesh()
    {
        List<float> color = null;
        color = [0.6f, 1, 0.7f, 1];
        int first1 = mesh.vertexCount();
        mesh.Vertex(-0.2f, 0.2f, 0, color);
        mesh.Vertex(0.2f, 0.2f, 0, color);
        mesh.Vertex(0.2f, -0.2f, 0, color);
        mesh.Vertex(-0.2f, -0.2f, 0, color);
        mesh.LineStrip(first1, mesh.vertexCount() - first1, true);
    }
}

class ShieldShape : DrawableShape
{
    public required Mesh mesh;
    public int opaqueCount = 0;
    public static ShieldShape Make()
    {
        var shieldShape = new ShieldShape { mesh = ShapeMesh.create() };
        shieldShape.createMesh();
        return shieldShape;
    }

    public void close()
    {
        mesh = null;
    }

    public void draw(List<float> model, List<float> color, Blend? blend)
    {
        ShapeMesh.draw(mesh, opaqueCount, model, color, blend);
    }

    public void createMesh()
    {
        List<float> color = null;
        color = [0.5f, 0.5f, 0.7f, 1];
        int first1 = mesh.vertexCount();
        float d = 0;
        for (int i = 0; i < 8; i++)
        {
            mesh.Vertex(GameMath.sin(d), GameMath.cos(d), 0, color);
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
            mesh.Vertex(GameMath.sin(d), GameMath.cos(d), 0, color);
            d = d + (Math.PI / 4);
        }

        mesh.Fan(first2, mesh.vertexCount() - first2);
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
