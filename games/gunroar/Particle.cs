// Copyright 2005 Kenta Cho. Some rights reserved.
using Lub;

class Spark : LuminousActor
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

    public static GunroarRand rand = Gunroarnew Rand { };
    public required Vector pos;
    public required Vector ppos;
    public required Vector vel;
    public float r = 0;
    public float g = 0;
    public float b = 0;
    public int cnt = 0;
    public static void setRandSeed(int seed)
    {
        rand.setSeed(seed);
    }

    public static Spark Make()
    {
        var spark = new Spark { pos = new Vector { }, ppos = new Vector { }, vel = new Vector { } };
        {
            spark.b = 0;
            spark.g = spark.b;
            spark.r = spark.g;
        }
        spark.cnt = 0;
        return spark;
    }

    // TODO(tcs): this is no TinyC#: type object
    public void init(List<object> args)
    {
    }

    public void set(Vector p, float vx, float vy, float r, float g, float b, int c)
    {
        {
            pos.x = p.x;
            ppos.x = pos.x;
        }

        {
            pos.y = p.y;
            ppos.y = pos.y;
        }

        vel.x = vx;
        vel.y = vy;
        this.r = r;
        this.g = g;
        this.b = b;
        cnt = c;
        exists = true;
    }

    public void move()
    {
        cnt--;
        if ((cnt <= 0) || (vel.dist_2() < 0.005f))
        {
            exists = false;
            return;
        }

        ppos.x = pos.x;
        ppos.y = pos.y;
        pos.opAddAssign(vel);
        vel.opMulAssign(0.96f);
    }

    public void draw(List<float> model, Mesh particles = null)
    {
        List<float> color = null;
        float ox = vel.x;
        float oy = vel.y;
        color = [r, g, b, 1];
        ox = ox * (2);
        oy = oy * (2);
        particles.Vertex(pos.x - ox, pos.y - oy, 0, color);
        ox = ox * (0.5f);
        oy = oy * (0.5f);
        color = [r * 0.5f, g * 0.5f, b * 0.5f, 0];
        particles.Vertex(pos.x - oy, pos.y + ox, 0, color);
        particles.Vertex(pos.x + oy, pos.y - ox, 0, color);
    }

    public void drawLuminous(List<float> model, Mesh particles = null)
    {
        List<float> color = null;
        float ox = vel.x;
        float oy = vel.y;
        color = [r, g, b, 1];
        ox = ox * (2);
        oy = oy * (2);
        particles.Vertex(pos.x - ox, pos.y - oy, 0, color);
        ox = ox * (0.5f);
        oy = oy * (0.5f);
        color = [r * 0.5f, g * 0.5f, b * 0.5f, 0];
        particles.Vertex(pos.x - oy, pos.y + ox, 0, color);
        particles.Vertex(pos.x + oy, pos.y - ox, 0, color);
    }
}

class SparkPool
{
    public required LuminousActorPool<Spark> pool;
    // TODO(tcs): this is no TinyC#: type object
    public static SparkPool Make(int n, List<object> args) =>
        new SparkPool { pool = LuminousActorPool<Spark>.Make(n, args, () => Spark.Make()) };

    public Spark getInstanceForced()
    {
        return pool.getInstanceForced();
    }

    public void move()
    {
        pool.move();
    }

    public void draw(List<float> model, Mesh particles = null)
    {
        pool.draw(model, particles);
    }

    public void drawLuminous(List<float> model, Mesh particles = null)
    {
        pool.drawLuminous(model, particles);
    }

    public void clear()
    {
        pool.clear();
    }
}

class Smoke : LuminousActor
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

    public static GunroarRand rand = Gunroarnew Rand { };
    public static Vector3 windVel = new Vector3 { x = 0.04f, y = 0.04f, z = 0.02f };
    public static Vector wakePos = new Vector { };
    // TODO(tcs): give field a value
    public Field field;
    // TODO(tcs): give wakes a value
    public WakePool wakes;
    public required Vector3 pos;
    public required Vector3 vel;
    public required int type;
    public required int cnt;
    public required int startCnt;
    public required float size;
    public float r = 0;
    public float g = 0;
    public float b = 0;
    public float a = 0;
    public static void setRandSeed(int seed)
    {
        rand.setSeed(seed);
    }

    public static Smoke Make()
    {
        var smoke = new Smoke { pos = new Vector3 { }, vel = new Vector3 { }, type = 0, cnt = 0, startCnt = 1, size = 1 };
        {
            smoke.a = 0;
            smoke.b = smoke.a;
            smoke.g = smoke.b;
            smoke.r = smoke.g;
        }
        return smoke;
    }

    // TODO(tcs): this is no TinyC#: type object
    public void init(List<object> args)
    {
        field = (Field)args[0];
        wakes = (WakePool)args[1];
    }

    public void set_7(Vector p, float mx, float my, float mz, int t, int c = 60, float sz = 2)
    {
        set_8(p.x, p.y, mx, my, mz, t, c, sz);
    }

    public void set3(Vector3 p, float mx, float my, float mz, int t, int c = 60, float sz = 2)
    {
        set_8(p.x, p.y, mx, my, mz, t, c, sz);
        pos.z = p.z;
    }

    public void set_8(float x, float y, float mx, float my, float mz, int t, int c = 60, float sz = 2)
    {
        if (!field.checkInOuterField_2(x, y))
            return;
        pos.x = x;
        pos.y = y;
        pos.z = 0;
        vel.x = mx;
        vel.y = my;
        vel.z = mz;
        type = t;
        {
            cnt = c;
            startCnt = cnt;
        }

        size = sz;
        switch (type)
        {
            case SmokeSmokeType.FIRE:
            {
                r = rand.nextFloat(0.1f) + 0.9f;
                g = rand.nextFloat(0.2f) + 0.2f;
                b = 0;
                a = 1;
                break;
            }

            case SmokeSmokeType.EXPLOSION:
            {
                r = rand.nextFloat(0.3f) + 0.7f;
                g = rand.nextFloat(0.3f) + 0.3f;
                b = 0;
                a = 1;
                break;
            }

            case SmokeSmokeType.SAND:
            {
                r = 0.8f;
                g = 0.8f;
                b = 0.6f;
                a = 0.6f;
                break;
            }

            case SmokeSmokeType.SPARK:
            {
                r = rand.nextFloat(0.3f) + 0.7f;
                g = rand.nextFloat(0.5f) + 0.5f;
                b = 0;
                a = 1;
                break;
            }

            case SmokeSmokeType.WAKE:
            {
                r = 0.6f;
                g = 0.6f;
                b = 0.8f;
                a = 0.6f;
                break;
            }

            case SmokeSmokeType.SMOKE:
            {
                r = rand.nextFloat(0.1f) + 0.1f;
                g = rand.nextFloat(0.1f) + 0.1f;
                b = 0.1f;
                a = 0.5f;
                break;
            }

            case SmokeSmokeType.LANCE_SPARK:
            {
                r = 0.4f;
                g = rand.nextFloat(0.2f) + 0.7f;
                b = rand.nextFloat(0.2f) + 0.7f;
                a = 1;
                break;
            }
        }

        exists = true;
    }

    public void move()
    {
        cnt--;
        if ((cnt <= 0) || (!field.checkInOuterField_2(pos.x, pos.y)))
        {
            exists = false;
            return;
        }

        if (type != SmokeSmokeType.WAKE)
        {
            vel.x = vel.x + ((windVel.x - vel.x) * 0.01f);
            vel.y = vel.y + ((windVel.y - vel.y) * 0.01f);
            vel.z = vel.z + ((windVel.z - vel.z) * 0.01f);
        }

        pos.opAddAssign(vel);
        pos.y = pos.y - (field.lastScrollY());
        switch (type)
        {
            case SmokeSmokeType.FIRE or SmokeSmokeType.EXPLOSION or SmokeSmokeType.SMOKE:
            {
                if (cnt < startCnt / 2)
                {
                    r = r * (0.95f);
                    g = g * (0.95f);
                    b = b * (0.95f);
                }
                else
                {
                    a = a * (0.97f);
                }

                size = size * (1.01f);
                break;
            }

            case SmokeSmokeType.SAND:
            {
                r = r * (0.98f);
                g = g * (0.98f);
                b = b * (0.98f);
                a = a * (0.98f);
                break;
            }

            case SmokeSmokeType.SPARK:
            {
                r = r * (0.92f);
                g = g * (0.92f);
                a = a * (0.95f);
                vel.opMulAssign(0.9f);
                break;
            }

            case SmokeSmokeType.WAKE:
            {
                a = a * (0.98f);
                size = size * (1.005f);
                break;
            }

            case SmokeSmokeType.LANCE_SPARK:
            {
                a = a * (0.95f);
                size = size * (0.97f);
                break;
            }
        }

        if (size > 5)
            size = 5;
        if ((type == SmokeSmokeType.EXPLOSION) && (pos.z < 0.01f))
        {
            int bl = field.getBlock_2(pos.x, pos.y);
            if (bl >= 1)
                vel.opMulAssign(0.8f);
            if ((cnt % 3 == 0) && (bl < -1))
            {
                float sp = GameMath.sqrt(vel.x * vel.x + vel.y * vel.y);
                if (sp > 0.3f)
                {
                    float d = GameMath.atan2(vel.x, vel.y);
                    wakePos.x = pos.x + GameMath.sin(d + Math.PI / 2) * size * 0.25f;
                    wakePos.y = pos.y + GameMath.cos(d + Math.PI / 2) * size * 0.25f;
                    Wake w = wakes.getInstanceForced();
                    w.set(wakePos, d + Math.PI - 0.2f + rand.nextSignedFloat(0.1f), sp * 0.33f, 20 + rand.nextInt(12), size * (7.0f + rand.nextFloat(3)));
                    wakePos.x = pos.x + GameMath.sin(d - Math.PI / 2) * size * 0.25f;
                    wakePos.y = pos.y + GameMath.cos(d - Math.PI / 2) * size * 0.25f;
                    w = wakes.getInstanceForced();
                    w.set(wakePos, d + Math.PI + 0.2f + rand.nextSignedFloat(0.1f), sp * 0.33f, 20 + rand.nextInt(12), size * (7.0f + rand.nextFloat(3)));
                }
            }
        }
    }

    public void draw(List<float> model, Mesh particles = null)
    {
        List<float> color = null;
        float quadSize = size / 2;
        color = [r, g, b, a];
        particles.Vertex(pos.x - quadSize, pos.y - quadSize, pos.z, color);
        particles.Vertex(pos.x + quadSize, pos.y - quadSize, pos.z, color);
        particles.Vertex(pos.x + quadSize, pos.y + quadSize, pos.z, color);
        particles.Vertex(pos.x - quadSize, pos.y + quadSize, pos.z, color);
    }

    public void drawLuminous(List<float> model, Mesh particles = null)
    {
        List<float> color = null;
        if ((r + g > 0.8f) && (b < 0.5f))
        {
            float quadSize = size / 2;
            color = [r, g, b, a];
            particles.Vertex(pos.x - quadSize, pos.y - quadSize, pos.z, color);
            particles.Vertex(pos.x + quadSize, pos.y - quadSize, pos.z, color);
            particles.Vertex(pos.x + quadSize, pos.y + quadSize, pos.z, color);
            particles.Vertex(pos.x - quadSize, pos.y + quadSize, pos.z, color);
        }
    }
}

class SmokePool
{
    public required LuminousActorPool<Smoke> pool;
    // TODO(tcs): this is no TinyC#: type object
    public static SmokePool Make(int n, List<object> args) =>
        new SmokePool { pool = LuminousActorPool<Smoke>.Make(n, args, () => Smoke.Make()) };

    public Smoke getInstance()
    {
        return pool.getInstance();
    }

    public Smoke getInstanceForced()
    {
        return pool.getInstanceForced();
    }

    public void move()
    {
        pool.move();
    }

    public void draw(List<float> model, Mesh particles = null)
    {
        pool.draw(model, particles);
    }

    public void drawLuminous(List<float> model, Mesh particles = null)
    {
        pool.drawLuminous(model, particles);
    }

    public void clear()
    {
        pool.clear();
    }
}

class Fragment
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

    // TODO(tcs): give mesh a value
    public static Mesh mesh;
    // TODO(tcs): give rand a value
    public static GunroarRand rand;
    // TODO(tcs): give field a value
    public Field field;
    // TODO(tcs): give smokes a value
    public SmokePool smokes;
    public required Vector3 pos;
    public required Vector3 vel;
    public required float size;
    public float d2 = 0;
    public float md2 = 0;
    public static void init_0()
    {
        List<float> color = null;
        rand = Gunroarnew Rand { };
        mesh = new Mesh { key = "fragment" };
        color = [0.7f, 0.5f, 0.5f, 0.5f];
        int first1 = mesh.vertexCount();
        mesh.Vertex(-0.5f, -0.25f, 0, color);
        mesh.Vertex(0.5f, -0.25f, 0, color);
        mesh.Vertex(0.5f, 0.25f, 0, color);
        mesh.Vertex(-0.5f, 0.25f, 0, color);
        mesh.Fan(first1, mesh.vertexCount() - first1);
        color = [0.7f, 0.5f, 0.5f, 0.9f];
        int first2 = mesh.vertexCount();
        mesh.Vertex(-0.5f, -0.25f, 0, color);
        mesh.Vertex(0.5f, -0.25f, 0, color);
        mesh.Vertex(0.5f, 0.25f, 0, color);
        mesh.Vertex(-0.5f, 0.25f, 0, color);
        mesh.LineStrip(first2, mesh.vertexCount() - first2, true);
    }

    public static void setRandSeed(int seed)
    {
        rand.setSeed(seed);
    }

    public static void close()
    {
        mesh = null;
    }

    public static Fragment Make()
    {
        var fragment = new Fragment { pos = new Vector3 { }, vel = new Vector3 { }, size = 1 };
        {
            fragment.md2 = 0;
            fragment.d2 = fragment.md2;
        }
        return fragment;
    }

    // TODO(tcs): this is no TinyC#: type object
    public void init(List<object> args)
    {
        field = (Field)args[0];
        smokes = (SmokePool)args[1];
    }

    public void set(Vector p, float mx, float my, float mz, float sz = 1)
    {
        if (!field.checkInOuterField_2(p.x, p.y))
            return;
        pos.x = p.x;
        pos.y = p.y;
        pos.z = 0;
        vel.x = mx;
        vel.y = my;
        vel.z = mz;
        size = sz;
        if (size > 5)
            size = 5;
        d2 = rand.nextFloat(360);
        md2 = rand.nextSignedFloat(20);
        exists = true;
    }

    public void move()
    {
        if (!field.checkInOuterField_2(pos.x, pos.y))
        {
            exists = false;
            return;
        }

        vel.x = vel.x * (0.96f);
        vel.y = vel.y * (0.96f);
        vel.z = vel.z + ((-0.04f - vel.z) * 0.01f);
        pos.opAddAssign(vel);
        if (pos.z < 0)
        {
            Smoke s = smokes.getInstanceForced();
            if (field.getBlock_2(pos.x, pos.y) < 0)
                s.set_8(pos.x, pos.y, 0, 0, 0, SmokeSmokeType.WAKE, 60, size * 0.66f);
            else
                s.set_8(pos.x, pos.y, 0, 0, 0, SmokeSmokeType.SAND, 60, size * 0.75f);
            exists = false;
            return;
        }

        pos.y = pos.y - (field.lastScrollY());
        d2 = d2 + (md2);
    }

    public void draw(List<float> model, Mesh particles = null)
    {
        List<float> color = null;
        model = Transform.Translate(model, pos.x, pos.y, pos.z);
        model = Transform.Rotate(model, d2, 1, 0, 0);
        model = Transform.Scale(model, size, size, 1);
        Gfx.Draw(Game.shader, mesh.count(), mesh.Bindings(model, color, 1),
            new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = GlBlend.SrcAlphaOneMinusSrcAlpha });
    }
}

class FragmentPool
{
    public required ActorPool<Fragment> pool;
    // TODO(tcs): this is no TinyC#: type object
    public static FragmentPool Make(int n, List<object> args) =>
        new FragmentPool { pool = ActorPool<Fragment>.Make(n, args, () => Fragment.Make()) };

    public Fragment getInstanceForced()
    {
        return pool.getInstanceForced();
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
}

class SparkFragment : LuminousActor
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

    // TODO(tcs): give mesh a value
    public static Mesh mesh;
    // TODO(tcs): give rand a value
    public static GunroarRand rand;
    // TODO(tcs): give field a value
    public Field field;
    // TODO(tcs): give smokes a value
    public SmokePool smokes;
    public required Vector3 pos;
    public required Vector3 vel;
    public required float size;
    public float d2 = 0;
    public float md2 = 0;
    public int cnt = 0;
    public bool hasSmoke = false;
    public static void init_0()
    {
        List<float> color = null;
        rand = Gunroarnew Rand { };
        mesh = new Mesh { key = "spark-fragment" };
        int first1 = mesh.vertexCount();
        mesh.Vertex(-0.25f, -0.25f, 0, color);
        mesh.Vertex(0.25f, -0.25f, 0, color);
        mesh.Vertex(0.25f, 0.25f, 0, color);
        mesh.Vertex(-0.25f, 0.25f, 0, color);
        mesh.Fan(first1, mesh.vertexCount() - first1);
    }

    public static void setRandSeed(int seed)
    {
        rand.setSeed(seed);
    }

    public static void close()
    {
        mesh = null;
    }

    public static SparkFragment Make()
    {
        var sparkFragment = new SparkFragment { pos = new Vector3 { }, vel = new Vector3 { }, size = 1 };
        {
            sparkFragment.md2 = 0;
            sparkFragment.d2 = sparkFragment.md2;
        }
        sparkFragment.cnt = 0;
        return sparkFragment;
    }

    // TODO(tcs): this is no TinyC#: type object
    public void init(List<object> args)
    {
        field = (Field)args[0];
        smokes = (SmokePool)args[1];
    }

    public void set(Vector p, float mx, float my, float mz, float sz = 1)
    {
        if (!field.checkInOuterField_2(p.x, p.y))
            return;
        pos.x = p.x;
        pos.y = p.y;
        pos.z = 0;
        vel.x = mx;
        vel.y = my;
        vel.z = mz;
        size = sz;
        if (size > 5)
            size = 5;
        d2 = rand.nextFloat(360);
        md2 = rand.nextSignedFloat(15);
        if (rand.nextInt(4) == 0)
            hasSmoke = true;
        else
            hasSmoke = false;
        cnt = 0;
        exists = true;
    }

    public void move()
    {
        if (!field.checkInOuterField_2(pos.x, pos.y))
        {
            exists = false;
            return;
        }

        vel.x = vel.x * (0.99f);
        vel.y = vel.y * (0.99f);
        vel.z = vel.z + ((-0.08f - vel.z) * 0.01f);
        pos.opAddAssign(vel);
        if (pos.z < 0)
        {
            Smoke s = smokes.getInstanceForced();
            if (field.getBlock_2(pos.x, pos.y) < 0)
                s.set_8(pos.x, pos.y, 0, 0, 0, SmokeSmokeType.WAKE, 60, size * 0.66f);
            else
                s.set_8(pos.x, pos.y, 0, 0, 0, SmokeSmokeType.SAND, 60, size * 0.75f);
            exists = false;
            return;
        }

        pos.y = pos.y - (field.lastScrollY());
        d2 = d2 + (md2);
        cnt++;
        if (hasSmoke && (cnt % 5 == 0))
        {
            Smoke s = smokes.getInstance();
            if (s != null)
                s.set3(pos, 0, 0, 0, SmokeSmokeType.SMOKE, 90 + rand.nextInt(60), size * 0.5f);
        }
    }

    public void draw(List<float> model, Mesh particles = null)
    {
        List<float> color = null;
        color = [1, rand.nextFloat(1), 0, 0.8f];
        model = Transform.Translate(model, pos.x, pos.y, pos.z);
        model = Transform.Rotate(model, d2, 1, 0, 0);
        model = Transform.Scale(model, size, size, 1);
        Gfx.Draw(Game.shader, mesh.count(), mesh.Bindings(model, color, 1),
            new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = GlBlend.SrcAlphaOneMinusSrcAlpha });
    }

    public void drawLuminous(List<float> model, Mesh particles = null)
    {
        List<float> color = null;
        color = [1, rand.nextFloat(1), 0, 0.8f];
        model = Transform.Translate(model, pos.x, pos.y, pos.z);
        model = Transform.Rotate(model, d2, 1, 0, 0);
        model = Transform.Scale(model, size, size, 1);
        Gfx.Draw(Game.shader, mesh.count(), mesh.Bindings(model, color, 1),
            new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = GlBlend.SrcAlphaOneMinusSrcAlpha });
    }
}

class SparkFragmentPool
{
    public required LuminousActorPool<SparkFragment> pool;
    // TODO(tcs): this is no TinyC#: type object
    public static SparkFragmentPool Make(int n, List<object> args) =>
        new SparkFragmentPool { pool = LuminousActorPool<SparkFragment>.Make(n, args, () => SparkFragment.Make()) };

    public SparkFragment getInstanceForced()
    {
        return pool.getInstanceForced();
    }

    public void move()
    {
        pool.move();
    }

    public void draw(List<float> model, Mesh particles = null)
    {
        pool.draw(model, particles);
    }

    public void drawLuminous(List<float> model, Mesh particles = null)
    {
        pool.drawLuminous(model, particles);
    }

    public void clear()
    {
        pool.clear();
    }
}

class Wake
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

    // TODO(tcs): give field a value
    public Field field;
    public required Vector pos;
    public required Vector vel;
    public required float deg;
    public required float speed;
    public required float size;
    public required int cnt;
    public bool revShape = false;
    public static Wake Make() =>
        new Wake { pos = new Vector { }, vel = new Vector { }, size = 1, deg = 0, speed = 0, cnt = 0 };

    // TODO(tcs): this is no TinyC#: type object
    public void init(List<object> args)
    {
        field = (Field)args[0];
    }

    public void set(Vector p, float deg, float speed, int c = 60, float sz = 1, bool rs = false)
    {
        if (!field.checkInOuterField_2(p.x, p.y))
            return;
        pos.x = p.x;
        pos.y = p.y;
        this.deg = deg;
        this.speed = speed;
        vel.x = GameMath.sin(deg) * speed;
        vel.y = GameMath.cos(deg) * speed;
        cnt = c;
        size = sz;
        revShape = rs;
        exists = true;
    }

    public void move()
    {
        cnt--;
        if (((cnt <= 0) || (vel.dist_2() < 0.005f)) || (!field.checkInOuterField_2(pos.x, pos.y)))
        {
            exists = false;
            return;
        }

        pos.opAddAssign(vel);
        pos.y = pos.y - (field.lastScrollY());
        vel.opMulAssign(0.96f);
        size = size * (1.02f);
    }

    public void draw(List<float> model, Mesh particles = null)
    {
        List<float> color = null;
        float ox = vel.x;
        float oy = vel.y;
        color = [0.33f, 0.33f, 1, 1];
        ox = ox * (size);
        oy = oy * (size);
        if (revShape)
            particles.Vertex(pos.x + ox, pos.y + oy, 0, color);
        else
            particles.Vertex(pos.x - ox, pos.y - oy, 0, color);
        ox = ox * (0.2f);
        oy = oy * (0.2f);
        color = [0.2f, 0.2f, 0.6f, 0.5f];
        particles.Vertex(pos.x - oy, pos.y + ox, 0, color);
        particles.Vertex(pos.x + oy, pos.y - ox, 0, color);
    }
}

class WakePool
{
    public required ActorPool<Wake> pool;
    // TODO(tcs): this is no TinyC#: type object
    public static WakePool Make(int n, List<object> args) =>
        new WakePool { pool = ActorPool<Wake>.Make(n, args, () => Wake.Make()) };

    public Wake getInstanceForced()
    {
        return pool.getInstanceForced();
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
}

static class SmokeSmokeType
{
    public const int FIRE = 0;
    public const int EXPLOSION = 1;
    public const int SAND = 2;
    public const int SPARK = 3;
    public const int WAKE = 4;
    public const int SMOKE = 5;
    public const int LANCE_SPARK = 6;
}
