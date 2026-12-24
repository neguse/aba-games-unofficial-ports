// Copyright 2005 Kenta Cho. Some rights reserved.

class Bullet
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

    // TODO(tcs): give gameManager a value
    public GameManager gameManager;
    // TODO(tcs): give field a value
    public Field field;
    // TODO(tcs): give ship a value
    public Ship ship;
    // TODO(tcs): give smokes a value
    public SmokePool smokes;
    // TODO(tcs): give wakes a value
    public WakePool wakes;
    // TODO(tcs): give crystals a value
    public CrystalPool crystals;
    public required Vector pos;
    public required Vector ppos;
    public float deg = 0;
    public float speed = 0;
    public float trgDeg = 0;
    public float trgSpeed = 0;
    public float size = 0;
    public int cnt = 0;
    public float range = 0;
    public bool _destructive = false;
    public required BulletShape shape;
    public int _enemyIdx = 0;
    public static Bullet Make()
    {
        var bullet = new Bullet { pos = new Vector { }, ppos = new Vector { }, shape = new BulletShape { } };
        {
            bullet.trgDeg = 0;
            bullet.deg = bullet.trgDeg;
        }
        {
            bullet.trgSpeed = 1;
            bullet.speed = bullet.trgSpeed;
        }
        bullet.size = 1;
        bullet.range = 1;
        return bullet;
    }

    // TODO(tcs): this is no TinyC#: type object
    public void init(List<object> args)
    {
        gameManager = (GameManager)args[0];
        field = (Field)args[1];
        ship = (Ship)args[2];
        smokes = (SmokePool)args[3];
        wakes = (WakePool)args[4];
        crystals = (CrystalPool)args[5];
    }

    public void set(int enemyIdx, Vector p, float deg, float speed, float size, int shapeType, float range, float startSpeed = 0, float startDeg = -99999, bool destructive = false)
    {
        if (!field.checkInOuterFieldExceptTop(p))
            return;
        _enemyIdx = enemyIdx;
        {
            pos.x = p.x;
            ppos.x = pos.x;
        }

        {
            pos.y = p.y;
            ppos.y = pos.y;
        }

        this.speed = startSpeed;
        if (startDeg == -99999)
            this.deg = deg;
        else
            this.deg = startDeg;
        trgDeg = deg;
        trgSpeed = speed;
        this.size = size;
        this.range = range;
        _destructive = destructive;
        shape.set(shapeType);
        // TODO(tcs): size is a method now: set it with a method of its own
        shape.size() = size;
        cnt = 0;
        exists = true;
    }

    public void move()
    {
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
            gameManager.addSlowdownRatio(speed * 0.24f);
        float mx = GameMath.sin(deg) * speed;
        float my = GameMath.cos(deg) * speed;
        pos.x = pos.x + (mx);
        pos.y = pos.y + (my);
        pos.y = pos.y - (field.lastScrollY());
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
        if (field.getBlock_1(pos) >= 0)
        {
            Smoke s = smokes.getInstanceForced();
            s.set_7(pos, GameMath.sin(deg) * speed * 0.2f, GameMath.cos(deg) * speed * 0.2f, 0, SmokeSmokeType.SAND, 30, size * 0.5f);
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
        Crystal c = crystals.getInstance();
        if (c != null)
            c.set(pos);
        remove();
    }

    public void remove()
    {
        exists = false;
    }

    public void draw(List<float> model, Mesh particles = null)
    {
        if (!field.checkInOuterField_1(pos))
            return;
        model = Transform.Translate(model, pos.x, pos.y, 0);
        if (_destructive)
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
        float ox = GameMath.fabs(pos.x - p.x);
        float oy = GameMath.fabs(pos.y - p.y);
        if (ox + oy < 0.5f)
        {
            shot.removeHitToBullet();
            Smoke smoke = smokes.getInstance();
            if (smoke != null)
                smoke.set_7(pos, GameMath.sin(deg) * speed, GameMath.cos(deg) * speed, 0, SmokeSmokeType.SPARK, 30, size * 0.5f);
            remove();
        }
    }

    // TODO(tcs): make this property two methods, or a field
    public bool destructive()
    {
        get
        {
            return _destructive;
        }

        set
        {
            _destructive = value;
        }
    }

    // TODO(tcs): make this property two methods, or a field
    public int enemyIdx()
    {
        get
        {
            return _enemyIdx;
        }

        set
        {
            _enemyIdx = value;
        }
    }
}

class BulletPool
{
    public required ActorPool<Bullet> pool;
    public required List<Bullet> actor;
    // TODO(tcs): this is no TinyC#: type object
    public static BulletPool Make(int n, List<object> args)
    {
        var itsPool = ActorPool<Bullet>.Make(n, args, () => Bullet.Make());
        return new BulletPool { pool = itsPool, actor = itsPool.actor };
    }

    public Bullet getInstance()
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

    public int removeIndexedBullets(int idx)
    {
        int n = 0;
        foreach (var b in actor)
        {
            if (b.exists && (b.enemyIdx() == idx))
            {
                b.changeToCrystal();
                n++;
            }
        }

        return n;
    }

    public void checkShotHit(Vector pos, Collidable shape, Shot shot)
    {
        foreach (var b in actor)
            if (b.exists && b.destructive())
                b.checkShotHit(pos, shape, shot);
    }
}
