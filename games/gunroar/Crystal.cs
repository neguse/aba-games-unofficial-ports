// Copyright 2005 Kenta Cho. Some rights reserved.
using Lub;

class Crystal
{
    public bool exists = false;
    public const int COUNT = 60;
    public static int PULLIN_COUNT = (int)Math.Floor(COUNT * 0.8f);
    public static CrystalShape shape = new CrystalShape { };
    public Vector pos = new Vector { };
    public Vector vel = new Vector { };
    public int cnt = 0;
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
        var ship = Game.manager.ship;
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

    public void draw(List<float> model)
    {
        float r = 0.25f;
        float d = cnt * 0.1f;
        if (cnt > PULLIN_COUNT)
            r = r * (((float)(COUNT - cnt)) / (COUNT - PULLIN_COUNT));
        for (int i = 0; i < 4; i++)
        {
            List<float> parent1 = model;
            model = Transform.Translate(model, pos.x + Math.Sin(d) * r, pos.y + Math.Cos(d) * r, 0);
            shape.draw(model, null, GlBlend.SrcAlphaOneMinusSrcAlpha);
            model = parent1;
            d = d + (Math.PI / 2);
        }
    }
}

class CrystalPool
{
    public ActorPool<Crystal> pool = new ActorPool<Crystal> { };

    public void init(int n)
    {
        pool.fill(n, () => new Crystal { });
    }

    // 空きが無ければ null。
    public Crystal? getInstance()
    {
        return pool.getInstance(a => a.exists) is { } i ? pool.actor[i] : null;
    }

    public void move()
    {
        foreach (var a in pool.actor)
            if (a.exists)
                a.move();
    }

    public void draw(List<float> model)
    {
        foreach (var a in pool.actor)
            if (a.exists)
                a.draw(model);
    }

    public void clear()
    {
        foreach (var a in pool.actor)
            a.exists = false;
        pool.rewind();
    }
}
