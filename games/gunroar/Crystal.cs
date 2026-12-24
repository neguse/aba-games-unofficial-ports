// Copyright 2005 Kenta Cho. Some rights reserved.
using Lub;

class Crystal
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

    public const int COUNT = 60;
    public static int PULLIN_COUNT = GameMath.integer((COUNT * 0.8f));
    // TODO(tcs): give _shape a value
    public static CrystalShape _shape;
    // TODO(tcs): give ship a value
    public Ship ship;
    public required Vector pos;
    public required Vector vel;
    public int cnt = 0;
    public static void init_0()
    {
        _shape = CrystalShape.Make();
    }

    public static void close()
    {
        _shape.close();
    }

    public static Crystal Make() =>
        new Crystal { pos = new Vector { }, vel = new Vector { } };

    // TODO(tcs): this is no TinyC#: type object
    public void init(List<object> args)
    {
        ship = (Ship)args[0];
    }

    public void set(Vector p)
    {
        pos.x = p.x;
        pos.y = p.y;
        cnt = COUNT;
        vel.x = 0;
        vel.y = 0.1f;
        exists = true;
    }

    public void move()
    {
        cnt--;
        float dist = pos.dist_1(ship.midstPos());
        if (dist < 0.1f)
            dist = 0.1f;
        if (cnt < PULLIN_COUNT)
        {
            vel.x = vel.x + ((ship.midstPos().x - pos.x) / dist * 0.07f);
            vel.y = vel.y + ((ship.midstPos().y - pos.y) / dist * 0.07f);
            if ((cnt < 0) || (dist < 2))
            {
                exists = false;
                return;
            }
        }

        vel.opMulAssign(0.95f);
        pos.opAddAssign(vel);
    }

    public void draw(List<float> model, Mesh particles = null)
    {
        float r = 0.25f;
        float d = cnt * 0.1f;
        if (cnt > PULLIN_COUNT)
            r = r * (((float)(COUNT - cnt)) / (COUNT - PULLIN_COUNT));
        for (int i = 0; i < 4; i++)
        {
            List<float> parent1 = model;
            model = Transform.Translate(model, pos.x + GameMath.sin(d) * r, pos.y + GameMath.cos(d) * r, 0);
            _shape.draw(model, null, GlBlend.SrcAlphaOneMinusSrcAlpha);
            model = parent1;
            d = d + (Math.PI / 2);
        }
    }
}

class CrystalPool
{
    public required ActorPool<Crystal> pool;
    // TODO(tcs): this is no TinyC#: type object
    public static CrystalPool Make(int n, List<object> args) =>
        new CrystalPool { pool = ActorPool<Crystal>.Make(n, args, () => Crystal.Make()) };

    public Crystal getInstance()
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
}
