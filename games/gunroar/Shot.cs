// Copyright 2005 Kenta Cho. Some rights reserved.
using Lub;

class Shot
{
    public bool exists = false;
    public int poolIndex = 0;
    public bool getExists()
    {
        return exists;
    }

    public void setExists(bool exists)
    {
        this.exists = exists;
    }

    public void setPoolIndex(int poolIndex)
    {
        this.poolIndex = poolIndex;
    }

    public const float SPEED = 0.6f;
    public const float LANCE_SPEED = 0.5f;
    // TODO(tcs): give shape a value
    public static ShotShape shape;
    // TODO(tcs): give lanceShape a value
    public static LanceShape lanceShape;
    // TODO(tcs): give lanceMesh a value
    public static Mesh lanceMesh;
    // TODO(tcs): give rand a value
    public static GunroarRand rand;
    // TODO(tcs): give field a value
    public Field field;
    // TODO(tcs): give enemies a value
    public EnemyPool enemies;
    // TODO(tcs): give sparks a value
    public SparkPool sparks;
    // TODO(tcs): give smokes a value
    public SmokePool smokes;
    // TODO(tcs): give bullets a value
    public BulletPool bullets;
    public required Vector pos;
    public int cnt = 0;
    public int hitCnt = 0;
    public float _deg = 0;
    public int _damage = 0;
    public bool lance = false;
    public static void init_0()
    {
        shape = ShotShape.Make();
        lanceShape = LanceShape.Make();
        lanceMesh = new Mesh { key = "lance" };
        lanceMesh.Vertex(-1, LANCE_SPEED, 0.5f, null);
        lanceMesh.Vertex(1, LANCE_SPEED, 0.5f, null);
        lanceMesh.Vertex(1, -LANCE_SPEED, 0.5f, null);
        lanceMesh.Vertex(-1, -LANCE_SPEED, 0.5f, null);
        lanceMesh.LineStrip(0, 4, true);
        lanceMesh.Fan(0, 4);
        rand = Gunroarnew Rand { };
    }

    public static void setRandSeed(int seed)
    {
        rand.setSeed(seed);
    }

    public static void close()
    {
        shape.close();
    }

    public static Shot Make()
    {
        var shot = new Shot { pos = new Vector { } };
        {
            shot.hitCnt = 0;
            shot.cnt = shot.hitCnt;
        }
        shot._deg = 0;
        shot._damage = 1;
        shot.lance = false;
        return shot;
    }

    // TODO(tcs): this is no TinyC#: type object
    public void init(List<object> args)
    {
        field = (Field)args[0];
        enemies = (EnemyPool)args[1];
        sparks = (SparkPool)args[2];
        smokes = (SmokePool)args[3];
        bullets = (BulletPool)args[4];
    }

    public void set(Vector p, float d, bool lance = false, int dmg = -1)
    {
        pos.x = p.x;
        pos.y = p.y;
        {
            hitCnt = 0;
            cnt = hitCnt;
        }

        _deg = d;
        this.lance = lance;
        if (lance)
            _damage = 10;
        else
            _damage = 1;
        if (dmg >= 0)
            _damage = dmg;
        exists = true;
    }

    public void move()
    {
        cnt++;
        if (hitCnt > 0)
        {
            hitCnt++;
            if (hitCnt > 30)
                remove();
            return;
        }

        float sp = 0;
        if (!lance)
        {
            sp = SPEED;
        }
        else
        {
            if (cnt < 10)
                sp = LANCE_SPEED * cnt / 10;
            else
                sp = LANCE_SPEED;
        }

        pos.x = pos.x + (GameMath.sin(_deg) * sp);
        pos.y = pos.y + (GameMath.cos(_deg) * sp);
        pos.y = pos.y - (field.lastScrollY());
        if (((field.getBlock_1(pos) >= Field.ON_BLOCK_THRESHOLD) || (!field.checkInOuterField_1(pos))) || (pos.y > field.size().y))
            remove();
        if (lance)
        {
            enemies.checkShotHit(pos, lanceShape, this);
        }
        else
        {
            bullets.checkShotHit(pos, shape, this);
            enemies.checkShotHit(pos, shape, this);
        }
    }

    public void remove()
    {
        if (lance && (hitCnt <= 0))
        {
            hitCnt = 1;
            return;
        }

        exists = false;
    }

    public void removeHitToBullet()
    {
        removeHit();
    }

    public void removeHitToEnemy(bool isSmallEnemy = false)
    {
        if (isSmallEnemy && lance)
            return;
        SoundManager.playSe("hit.wav");
        removeHit();
    }

    public void removeHit()
    {
        remove();
        int sn = 0;
        if (lance)
        {
            for (int i = 0; i < 10; i++)
            {
                Smoke s = smokes.getInstanceForced();
                float d = _deg + rand.nextSignedFloat(0.1f);
                float sp = rand.nextFloat(LANCE_SPEED);
                s.set_7(pos, GameMath.sin(d) * sp, GameMath.cos(d) * sp, 0, SmokeSmokeType.LANCE_SPARK, 30 + rand.nextInt(30), 1);
                s = smokes.getInstanceForced();
                d = _deg + rand.nextSignedFloat(0.1f);
                sp = rand.nextFloat(LANCE_SPEED);
                s.set_7(pos, -GameMath.sin(d) * sp, -GameMath.cos(d) * sp, 0, SmokeSmokeType.LANCE_SPARK, 30 + rand.nextInt(30), 1);
            }
        }
        else
        {
            Spark s = sparks.getInstanceForced();
            float d = _deg + rand.nextSignedFloat(0.5f);
            s.set(pos, GameMath.sin(d) * SPEED, GameMath.cos(d) * SPEED, 0.6f + rand.nextSignedFloat(0.4f), 0.6f + rand.nextSignedFloat(0.4f), 0.1f, 20);
            s = sparks.getInstanceForced();
            d = _deg + rand.nextSignedFloat(0.5f);
            s.set(pos, -GameMath.sin(d) * SPEED, -GameMath.cos(d) * SPEED, 0.6f + rand.nextSignedFloat(0.4f), 0.6f + rand.nextSignedFloat(0.4f), 0.1f, 20);
        }
    }

    public void draw(List<float> model, Mesh particles = null)
    {
        if (lance)
        {
            float x = pos.x;
            float y = pos.y;
            float size = 0.25f;
            float a = 0.6f;
            int hc = hitCnt;
            for (int i = 0; i < cnt / 4 + 1; i++)
            {
                size = size * (0.9f);
                a = a * (0.8f);
                if (hc > 0)
                {
                    hc--;
                    continue;
                }

                float d = i * 13 + cnt * 3;
                for (int j = 0; j < 6; j++)
                {
                    List<float> parent1 = model;
                    model = Transform.Translate(model, x, y, 0);
                    model = Transform.Rotate(model, -_deg * 180 / Math.PI, 0, 0, 1);
                    model = Transform.Rotate(model, d, 0, 1, 0);
                    model = Transform.Scale(model, size, 1, size);
                    Gfx.Draw(Game.shader, 24, lanceMesh.Bindings(model, [0.4f, 0.8f, 0.8f, a]),
                        new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = GlBlend.SrcAlphaOne });
                    Gfx.Draw(Game.shader, 6, lanceMesh.Bindings(model, [0.2f, 0.5f, 0.5f, a / 2], 1, 8),
                        new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = GlBlend.SrcAlphaOne });
                    model = parent1;
                    d = d + (60);
                }

                x = x - (GameMath.sin(deg()) * LANCE_SPEED * 2);
                y = y - (GameMath.cos(deg()) * LANCE_SPEED * 2);
            }
        }
        else
        {
            model = Transform.Translate(model, pos.x, pos.y, 0);
            model = Transform.Rotate(model, -_deg * 180 / Math.PI, 0, 0, 1);
            model = Transform.Rotate(model, cnt * 31, 0, 1, 0);
            shape.draw(model, null, GlBlend.SrcAlphaOne);
        }
    }

    // TODO(tcs): make this property two methods, or a field
    public float deg()
    {
        get
        {
            return _deg;
        }

        set
        {
            _deg = value;
        }
    }

    // TODO(tcs): make this property two methods, or a field
    public int damage()
    {
        get
        {
            return _damage;
        }

        set
        {
            _damage = value;
        }
    }

    public bool removed()
    {
        if (hitCnt > 0)
            return true;
        else
            return false;
    }
}

class ShotPool
{
    public required ActorPool<Shot> pool;
    public required List<Shot> actor;
    // TODO(tcs): this is no TinyC#: type object
    public static ShotPool Make(int n, List<object> args)
    {
        var itsPool = ActorPool<Shot>.Make(n, args, () => Shot.Make());
        return new ShotPool { pool = itsPool, actor = itsPool.actor };
    }

    public Shot getInstance()
    {
        return pool.getInstance();
    }

    public void move()
    {
        pool.move();
    }

    public void draw(List<float> model, Mesh particles = null)
    {
        pool.draw(model, particles);
    }

    public void clear()
    {
        pool.clear();
    }

    public bool existsLance()
    {
        foreach (var s in actor)
            if (s.exists)
                if (s.lance && (!s.removed()))
                    return true;
        return false;
    }
}

class ShotShape : DrawableShape, Collidable
{
    public required Mesh mesh;
    public int opaqueCount = 0;
    public static ShotShape Make()
    {
        var shotShape = new ShotShape { mesh = ShapeMesh.create() };
        shotShape.createMesh();
        shotShape.setCollision();
        return shotShape;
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
        color = [0.1f, 0.33f, 0.1f, 1];
        int first1 = mesh.vertexCount();
        mesh.Vertex(0, 0.3f, 0.1f, color);
        mesh.Vertex(0.066f, 0.3f, -0.033f, color);
        mesh.Vertex(0.1f, -0.3f, -0.05f, color);
        mesh.Vertex(0, -0.3f, 0.15f, color);
        mesh.Vertex(0.066f, 0.3f, -0.033f, color);
        mesh.Vertex(-0.066f, 0.3f, -0.033f, color);
        mesh.Vertex(-0.1f, -0.3f, -0.05f, color);
        mesh.Vertex(0.1f, -0.3f, -0.05f, color);
        mesh.Vertex(-0.066f, 0.3f, -0.033f, color);
        mesh.Vertex(0, 0.3f, 0.1f, color);
        mesh.Vertex(0, -0.3f, 0.15f, color);
        mesh.Vertex(-0.1f, -0.3f, -0.05f, color);
        mesh.Quads(first1, mesh.vertexCount() - first1);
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
    public void setCollision()
    {
        _collision = new Vector { x = 0.33f, y = 0.33f };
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

class LanceShape : Collidable
{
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
    public static LanceShape Make() =>
        new LanceShape { _collision = new Vector { x = 0.66f, y = 0.66f } };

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
