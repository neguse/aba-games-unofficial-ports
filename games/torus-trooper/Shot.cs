// Copyright 2004 Kenta Cho. Some rights reserved.
using Lub;

class Shot
{
    public required string meshKey;
    public bool exists = false;
    public static Shot Make() =>
        new Shot { meshKey = ActorMesh.nextKey() };
    public bool getExist() { return exists; }
    public void setExist(bool value) { exists = value; }
    public const float SPEED = 0.75f;
    public const float RANGE_MIN = 2;
    public const float SIZE_MIN = 0.1f;
    public const int MAX_CHARGE = 90;
    public const float SIZE_RATIO = 0.15f;
    public const float RANGE_RATIO = 0.5f;
    public const float CHARGE_RELEASE_RATIO = 0.25f;
    public const int MAX_MULTIPLIER = 100;
    // TODO(tcs): give shotShape a value
    public static ShotShape shotShape;
    // TODO(tcs): give chargeShotShape a value
    public static ShotShape chargeShotShape;
    public static Rand rand = new Rand { };
    // TODO(tcs): give tunnel a value
    public Tunnel tunnel;
    // TODO(tcs): give enemies a value
    public EnemyPool enemies;
    // TODO(tcs): give bullets a value
    public BulletActorPool bullets;
    // TODO(tcs): give floatLetters a value
    public FloatLetterPool floatLetters;
    // TODO(tcs): give particles a value
    public ParticlePool particles;
    // TODO(tcs): give ship a value
    public Ship ship;
    public Vector pos = new Vector { };
    public float chargeCnt = 0;
    public float chargeSeCnt = 0;
    public float cnt = 0;
    public float range = 0;
    public float size = 0;
    public float trgSize = 0;
    public bool chargeShot = false;
    public bool inCharge = false;
    public bool starShell = false;
    // TODO(tcs): give shape a value
    public ResizableDrawable shape;
    public int multiplier = 0;
    public int _damage = 0;
    public float deg = 0;
    public static void init_0()
    {
        shotShape = new ShotShape { };
        shotShape.create(false);
        chargeShotShape = new ShotShape { };
        chargeShotShape.create(true);
        rand = new Rand { };
    }

    public static void setRandSeed(int seed)
    {
        rand.setSeed(seed);
    }

    public static void close()
    {
        shotShape.close();
    }

    // TODO(tcs): this is no TinyC#: type object
    public void init_1(List<object> args)
    {
        tunnel = (Tunnel)args[0];
        enemies = (EnemyPool)args[1];
        bullets = (BulletActorPool)args[2];
        floatLetters = (FloatLetterPool)args[3];
        particles = (ParticlePool)args[4];
        ship = (Ship)args[5];
        shape = new ResizableDrawable { };
    }

    public void set_3(bool charge = false, bool star = false, float d = 0)
    {
        cnt = 0;
        multiplier = 1;
        if (charge)
        {
            {
                inCharge = true;
                chargeShot = inCharge;
            }

            range = 0;
            {
                chargeSeCnt = 0;
                chargeCnt = chargeSeCnt;
            }

            {
                trgSize = 0;
                size = trgSize;
            }

            _damage = 100;
            starShell = false;
            deg = d;
            // TODO(tcs): shape is a method now: set it with a method of its own
            shape.shape() = chargeShotShape;
        }
        else
        {
            {
                inCharge = false;
                chargeShot = inCharge;
            }

            range = Ship.IN_SIGHT_DEPTH_DEFAULT;
            {
                chargeSeCnt = 0;
                chargeCnt = chargeSeCnt;
            }

            {
                trgSize = 1;
                size = trgSize;
            }

            _damage = 1;
            starShell = star;
            deg = d;
            // TODO(tcs): shape is a method now: set it with a method of its own
            shape.shape() = shotShape;
            SoundManager.playSe("shot.wav");
        }

        exists = true;
    }

    public void update(Vector p)
    {
        pos.x = p.x;
        pos.y = p.y + 0.3f;
    }

    public void release()
    {
        if (chargeCnt < MAX_CHARGE * CHARGE_RELEASE_RATIO)
        {
            remove();
            return;
        }

        inCharge = false;
        range = RANGE_MIN + chargeCnt * RANGE_RATIO;
        trgSize = SIZE_MIN + chargeCnt * SIZE_RATIO;
        SoundManager.playSe("charge_shot.wav");
    }

    public void remove()
    {
        exists = false;
    }

    public void move()
    {
        if (inCharge)
        {
            if (chargeCnt < MAX_CHARGE)
            {
                chargeCnt = Math.Min(MAX_CHARGE, chargeCnt + SimulationTime.Step);
                trgSize = (SIZE_MIN + chargeCnt * SIZE_RATIO) * 0.33f;
            }

            if (SimulationTime.Period(chargeSeCnt + 51, 52))
                SoundManager.playSe("charge.wav");
            chargeSeCnt += SimulationTime.Step;
        }
        else
        {
            pos.x = pos.x + (GameMath.sin(deg) * SPEED * SimulationTime.Step);
            pos.y = pos.y + (GameMath.cos(deg) * SPEED * SimulationTime.Step);
            range = range - (SPEED * SimulationTime.Step);
            if (range <= 0)
                remove();
            else if (range < 10)
                trgSize = trgSize * SimulationTime.Decay(0.75f);
        }

        size = size + ((trgSize - size) * SimulationTime.Blend(0.1f));
        // TODO(tcs): size is a method now: set it with a method of its own
        shape.size() = size;
        if (!(inCharge))
        {
            if (chargeShot)
                bullets.checkShotHit(pos, shape, this);
            enemies.checkShotHit(pos, shape, this);
        }

        if (SimulationTime.Emit && ((starShell) || (chargeCnt > MAX_CHARGE * CHARGE_RELEASE_RATIO)))
        {
            int pn = 1;
            if (chargeShot)
                pn = 3;
            for (int i = 0; i < pn; i++)
            {
                Particle pt = particles.getInstance();
                if ((pt != null))
                    pt.set_12(pos, 1, rand.nextSignedFloat(Math.PI / 2) + Math.PI, rand.nextSignedFloat(0.5f), 0.05f, 0.6f, 1, 0.8f, GameMath.integer(chargeCnt * 32 / MAX_CHARGE) + 4);
            }
        }

        cnt += SimulationTime.Step;
    }

    public void addScore(int sc, Vector pos)
    {
        ship.addScore(sc * multiplier);
        if (multiplier > 1)
        {
            FloatLetter fl = floatLetters.getInstanceForced();
            float size = 0.07f;
            if (sc >= 100)
                size = 0.2f;
            else if (sc >= 500)
                size = 0.4f;
            else if (sc >= 2000)
                size = 0.7f;
            size = size * ((1 + multiplier * 0.01f));
            fl.set_4($"X{multiplier}", pos, size * pos.y, GameMath.integer((30 + multiplier * 0.3f)));
        }

        if (chargeShot)
        {
            if (multiplier < MAX_MULTIPLIER)
                multiplier++;
        }
        else
        {
            remove();
        }
    }

    public void draw(List<float> model, List<float> tint, Blend? blend, GfxCull cull, float lineWidth)
    {
        Vector3 sp = tunnel.getPos_1_Vector(pos);
        List<float> parent1 = model;
        model = Transform.Translate(model, sp.x, sp.y, sp.z);
        model = Transform.Rotate(model, deg * 180 / Math.PI, 0, 1, 10);
        model = Transform.Rotate(model, cnt * 7, 0, 0, 1);
        shape.draw(model, tint, blend, cull, lineWidth);
        model = parent1;
    }

    public int damage()
    {
        return _damage;
    }
}

class ShotPool
{
    public required ActorPool<Shot> Pool;
    public required List<Shot> actor;
    // TODO(tcs): this is no TinyC#: type object
    public static ShotPool Make(int n, List<object> args)
    {
        var pool = ActorPool<Shot>.Make(n, args, () => Shot.Make());
        return new ShotPool { Pool = pool, actor = pool.actor };
    }
    public Shot getInstance() { return Pool.getInstance(); }
    public Shot getInstanceForced() { return Pool.getInstanceForced(); }
    public void move() { Pool.move(); }
    public void draw(List<float> model, List<float> tint, Blend? blend, GfxCull cull, float lineWidth) { Pool.draw(model, tint, blend, cull, lineWidth); }
    public void clear() { Pool.clear(); }
}
