// Copyright 2005 Kenta Cho. Some rights reserved.

class Bullet
{
    public bool exists = false;
    public Vector pos = new Vector { };
    public Vector ppos = new Vector { };
    public float deg = 0;
    public float speed = 1;
    public float trgDeg = 0;
    public float trgSpeed = 1;
    public float size = 1;
    public int cnt = 0;
    public float range = 1;
    public bool destructive = false;
    public BulletShape shape = new BulletShape { };
    public int enemyIdx = 0;
    public void set(int enemyIdx, Vector p, float deg, float speed, float size, int shapeType, float range, float startSpeed = 0, float startDeg = -99999, bool destructive = false)
    {
        var field = Game.manager.field;
        if (!field.checkInOuterFieldExceptTop(p))
            return;
        this.enemyIdx = enemyIdx;
        pos.x = p.x;
        ppos.x = pos.x;

        pos.y = p.y;
        ppos.y = pos.y;

        this.speed = startSpeed;
        if (startDeg == -99999)
            this.deg = deg;
        else
            this.deg = startDeg;
        trgDeg = deg;
        trgSpeed = speed;
        this.size = size;
        this.range = range;
        this.destructive = destructive;
        shape.type = shapeType;
        shape.size = size;
        cnt = 0;
        exists = true;
    }

    public void move()
    {
        var field = Game.manager.field;
        var ship = Game.manager.ship;
        ppos.x = pos.x;
        ppos.y = pos.y;
        if (cnt < 30)
        {
            speed = speed + ((trgSpeed - speed) * 0.066f);
            float md = trgDeg - deg;
            md = GameMath.normalizeDeg(md);
            deg = deg + (md * 0.066f);
            if (cnt == 29)
            {
                speed = trgSpeed;
                deg = trgDeg;
            }
        }

        if (field.checkInOuterField_1(pos))
            Game.manager.addSlowdownRatio(speed * 0.24f);
        float mx = Math.Sin(deg) * speed;
        float my = Math.Cos(deg) * speed;
        pos.x = pos.x + (mx);
        pos.y = pos.y + (my);
        pos.y = pos.y - (field.lastScrollY);
        if (ship.checkBulletHit(pos, ppos) || (!field.checkInOuterFieldExceptTop(pos)))
        {
            remove();
            return;
        }

        cnt++;
        range = range - (speed);
        if (range <= 0)
            startDisappear();
        if (field.getBlock_1(pos) >= Field.ON_BLOCK_THRESHOLD)
            startDisappear();
    }

    public void startDisappear()
    {
        var field = Game.manager.field;
        var smokes = Game.manager.smokes;
        var wakes = Game.manager.wakes;
        if (field.getBlock_1(pos) >= 0)
        {
            Smoke s = smokes.getInstanceForced();
            s.setUp_7(pos, Math.Sin(deg) * speed * 0.2f, Math.Cos(deg) * speed * 0.2f, 0, SmokeSmokeType.SAND, 30, size * 0.5f);
        }
        else
        {
            Wake w = wakes.getInstanceForced();
            w.set(pos, deg, speed, 60, size * 3, true);
        }

        remove();
    }

    public void changeToCrystal()
    {
        var crystals = Game.manager.crystals;
        if (crystals.getInstance() is { } c)
            c.set(pos);
        remove();
    }

    public void remove()
    {
        exists = false;
    }

    public void draw(List<float> model)
    {
        var field = Game.manager.field;
        if (!field.checkInOuterField_1(pos))
            return;
        model = Transform.Translate(model, pos.x, pos.y, 0);
        if (destructive)
        {
            model = Transform.Rotate(model, cnt * 13, 0, 0, 1);
        }
        else
        {
            model = Transform.Rotate(model, -deg * 180 / Math.PI, 0, 0, 1);
            model = Transform.Rotate(model, cnt * 13, 0, 1, 0);
        }

        shape.draw(model, null, GlBlend.SrcAlphaOne);
    }

    public void checkShotHit(Vector p, Collidable s, Shot shot)
    {
        var smokes = Game.manager.smokes;
        float ox = Math.Abs(pos.x - p.x);
        float oy = Math.Abs(pos.y - p.y);
        if (ox + oy < 0.5f)
        {
            shot.removeHitToBullet();
            if (smokes.getInstance() is { } smoke)
                smoke.setUp_7(pos, Math.Sin(deg) * speed, Math.Cos(deg) * speed, 0, SmokeSmokeType.SPARK, 30, size * 0.5f);
            remove();
        }
    }
}

class BulletPool
{
    public ActorPool<Bullet> pool = new ActorPool<Bullet> { };

    public void init(int n)
    {
        pool.fill(n, () => new Bullet { });
    }

    // 空きが無ければ null。
    public Bullet? getInstance()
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

    public int removeIndexedBullets(int idx)
    {
        int n = 0;
        foreach (var b in pool.actor)
        {
            if (b.exists && (b.enemyIdx == idx))
            {
                b.changeToCrystal();
                n++;
            }
        }

        return n;
    }

    public void checkShotHit(Vector pos, Collidable shape, Shot shot)
    {
        foreach (var b in pool.actor)
            if (b.exists && b.destructive)
                b.checkShotHit(pos, shape, shot);
    }
}
