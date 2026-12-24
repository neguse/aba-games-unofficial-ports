// Copyright 2005 Kenta Cho. Some rights reserved.
using Lub;

class Turret
{
    public required string meshKey;
    public static GunroarRand rand = new GunroarRand { };
    public static Vector damagedPos = new Vector { };
    public required TurretSpec spec;
    public Vector pos = new Vector { };
    public float deg = 0;
    public float baseDeg = 0;
    public int cnt = 0;
    public int appCnt = 0;
    public int startCnt = 0;
    public int shield = 0;
    public bool damaged = false;
    public int destroyedCnt = 0;
    public int damagedCnt = 0;
    public float bulletSpeed = 1;
    public int burstCnt = 0;
    // この砲を持つ敵。
    public required EnemyState parent;
    public static void setRandSeed(int seed)
    {
        rand.setSeed(seed);
    }

    public void start(TurretSpec spec)
    {
        this.spec = spec;
        shield = spec.shield;
        startCnt = 0;
        cnt = 0;
        appCnt = 0;

        baseDeg = 0;
        deg = 0;

        damaged = false;
        damagedCnt = 0;
        destroyedCnt = -1;
        bulletSpeed = 1;
        burstCnt = 0;
    }

    public bool move(float x, float y, float d, float bulletFireSpeed = 0, float bulletFireDeg = -99999)
    {
        var field = Game.manager.field;
        var ship = Game.manager.ship;
        var smokes = Game.manager.smokes;
        var bullets = Game.manager.bullets;
        pos.x = x;
        pos.y = y;
        baseDeg = d;
        if (destroyedCnt >= 0)
        {
            destroyedCnt++;
            int itv = 5 + destroyedCnt / 12;
            if ((itv < 60) && (destroyedCnt % itv == 0))
            {
                if (smokes.getInstance() is { } s)
                    s.setUp_7(pos, 0, 0, 0.01f + rand.nextFloat(0.01f), SmokeSmokeType.FIRE, 90 + rand.nextInt(30), spec.size);
            }

            return false;
        }

        float td = baseDeg + deg;
        Vector shipPos = ship.nearPos(pos);
        Vector shipVel = ship.nearVel(pos);
        float ax = shipPos.x - pos.x;
        float ay = shipPos.y - pos.y;
        if (spec.lookAheadRatio != 0)
        {
            float rd = pos.dist_1(shipPos) / spec.speed * 1.2f;
            ax = ax + (shipVel.x * spec.lookAheadRatio * rd);
            ay = ay + (shipVel.y * spec.lookAheadRatio * rd);
        }

        float ad = 0;
        if (Math.Abs(ax) + Math.Abs(ay) < 0.1f)
            ad = 0;
        else
            ad = Math.Atan2(ax, ay);
        float od = td - ad;
        od = GameMath.normalizeDeg(od);
        float ts = 0;
        if (cnt >= 0)
            ts = spec.turnSpeed;
        else
            ts = spec.turnSpeed * spec.burstTurnRatio;
        if (Math.Abs(od) <= ts)
            deg = ad - baseDeg;
        else if (od > 0)
            deg = deg - (ts);
        else
            deg = deg + (ts);
        deg = GameMath.normalizeDeg(deg);
        if (deg > spec.turnRange)
            deg = spec.turnRange;
        else if (deg < -spec.turnRange)
            deg = -spec.turnRange;
        cnt++;
        if (field.checkInField_1(pos) || (parent.spec.isBoss() && (cnt % 4 == 0)))
            appCnt++;
        if (cnt >= spec.interval)
        {
            if (spec.blind || (((Math.Abs(od) <= spec.turnSpeed) && (pos.dist_1(shipPos) < spec.maxRange * 1.1f)) && (pos.dist_1(shipPos) > spec.minRange)))
            {
                cnt = -(spec.burstNum - 1) * spec.burstInterval;
                bulletSpeed = spec.speed;
                burstCnt = 0;
            }
        }

        if ((((cnt <= 0) && (-cnt % spec.burstInterval == 0)) && (((spec.invisible && field.checkInField_1(pos)) || ((spec.invisible && parent.spec.isBoss()) && field.checkInOuterField_1(pos))) || ((!spec.invisible) && field.checkInFieldExceptTop(pos)))) && (pos.dist_1(shipPos) > spec.minRange))
        {
            float bd = baseDeg + deg;
            if (smokes.getInstance() is { } s)
                s.setUp_7(pos, Math.Sin(bd) * bulletSpeed, Math.Cos(bd) * bulletSpeed, 0, SmokeSmokeType.SPARK, 20, spec.size * 2);
            int nw = spec.nway;
            if (spec.nwayChange && (burstCnt % 2 == 1))
                nw--;
            bd = bd - (spec.nwayAngle * (nw - 1) / 2);
            for (int i = 0; i < nw; i++)
            {
                if (bullets.getInstance() is not { } b)
                    break;
                b.set(parent.idx, pos, bd, bulletSpeed, spec.size * 3, spec.bulletShape, spec.maxRange, bulletFireSpeed, bulletFireDeg, spec.bulletDestructive);
                bd = bd + (spec.nwayAngle);
            }

            bulletSpeed = bulletSpeed + (spec.speedAccel);
            burstCnt++;
        }

        damaged = false;
        if (damagedCnt > 0)
            damagedCnt--;
        startCnt++;
        return true;
    }

    public void draw(List<float> model)
    {
        List<float>? color = null;
        if (spec.invisible)
            return;
        List<float> parent1 = model;
        if ((destroyedCnt < 0) && (damagedCnt > 0))
        {
            damagedPos.x = pos.x + rand.nextSignedFloat(damagedCnt * 0.015f);
            damagedPos.y = pos.y + rand.nextSignedFloat(damagedCnt * 0.015f);
            model = Transform.Translate(model, damagedPos.x, damagedPos.y, 0);
        }
        else
        {
            model = Transform.Translate(model, pos.x, pos.y, 0);
        }

        model = Transform.Rotate(model, -(baseDeg + deg) * 180 / Math.PI, 0, 0, 1);
        if (destroyedCnt >= 0)
            spec.destroyedShape.draw(model, null, GlBlend.SrcAlphaOne);
        else if (!damaged)
            spec.shape.draw(model, null, GlBlend.SrcAlphaOne);
        else
            spec.damagedShape.draw(model, null, GlBlend.SrcAlphaOne);
        model = parent1;
        if (destroyedCnt >= 0)
            return;
        if (appCnt > 120)
            return;
        float a = 1 - (float)appCnt / 120;
        if (startCnt < 12)
            a = (float)startCnt / 12;
        float td = baseDeg + deg;
        if (spec.nway <= 1)
        {
            var geometry1 = new Mesh { key = $"{meshKey}-1" };
            int first1 = geometry1.vertexCount();
            color = [0.9f, 0.1f, 0.1f, a];
            geometry1.Vertex(pos.x + Math.Sin(td) * spec.minRange, pos.y + Math.Cos(td) * spec.minRange, 0, color);
            color = [0.9f, 0.1f, 0.1f, a * 0.5f];
            geometry1.Vertex(pos.x + Math.Sin(td) * spec.maxRange, pos.y + Math.Cos(td) * spec.maxRange, 0, color);
            geometry1.LineStrip(first1, geometry1.vertexCount() - first1);
            Gfx.Draw(Game.shader, geometry1.count(), geometry1.Bindings(model, null, 1),
                new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = GlBlend.SrcAlphaOne });
        }
        else
        {
            td = td - (spec.nwayAngle * (spec.nway - 1) / 2);
            var geometry2 = new Mesh { key = $"{meshKey}-2" };
            int first2 = geometry2.vertexCount();
            color = [0.9f, 0.1f, 0.1f, a * 0.75f];
            geometry2.Vertex(pos.x + Math.Sin(td) * spec.minRange, pos.y + Math.Cos(td) * spec.minRange, 0, color);
            color = [0.9f, 0.1f, 0.1f, a * 0.25f];
            geometry2.Vertex(pos.x + Math.Sin(td) * spec.maxRange, pos.y + Math.Cos(td) * spec.maxRange, 0, color);
            geometry2.LineStrip(first2, geometry2.vertexCount() - first2);
            Gfx.Draw(Game.shader, geometry2.count(), geometry2.Bindings(model, null, 1),
                new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = GlBlend.SrcAlphaOne });
            var geometry3 = new Mesh { key = $"{meshKey}-3" };
            int first3 = geometry3.vertexCount();
            for (int i = 0; i < spec.nway - 1; i++)
            {
                color = [0.9f, 0.1f, 0.1f, a * 0.3f];
                geometry3.Vertex(pos.x + Math.Sin(td) * spec.minRange, pos.y + Math.Cos(td) * spec.minRange, 0, color);
                color = [0.9f, 0.1f, 0.1f, a * 0.05f];
                geometry3.Vertex(pos.x + Math.Sin(td) * spec.maxRange, pos.y + Math.Cos(td) * spec.maxRange, 0, color);
                td = td + (spec.nwayAngle);
                geometry3.Vertex(pos.x + Math.Sin(td) * spec.maxRange, pos.y + Math.Cos(td) * spec.maxRange, 0, color);
                color = [0.9f, 0.1f, 0.1f, a * 0.3f];
                geometry3.Vertex(pos.x + Math.Sin(td) * spec.minRange, pos.y + Math.Cos(td) * spec.minRange, 0, color);
            }

            geometry3.Quads(first3, geometry3.vertexCount() - first3);
            Gfx.Draw(Game.shader, geometry3.count(), geometry3.Bindings(model, null, 1),
                new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = GlBlend.SrcAlphaOne });
            var geometry4 = new Mesh { key = $"{meshKey}-4" };
            int first4 = geometry4.vertexCount();
            color = [0.9f, 0.1f, 0.1f, a * 0.75f];
            geometry4.Vertex(pos.x + Math.Sin(td) * spec.minRange, pos.y + Math.Cos(td) * spec.minRange, 0, color);
            color = [0.9f, 0.1f, 0.1f, a * 0.25f];
            geometry4.Vertex(pos.x + Math.Sin(td) * spec.maxRange, pos.y + Math.Cos(td) * spec.maxRange, 0, color);
            geometry4.LineStrip(first4, geometry4.vertexCount() - first4);
            Gfx.Draw(Game.shader, geometry4.count(), geometry4.Bindings(model, null, 1),
                new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = GlBlend.SrcAlphaOne });
        }
    }

    public bool checkCollision(float x, float y, Collidable c, Shot shot)
    {
        if ((destroyedCnt >= 0) || spec.invisible)
            return false;
        float ox = Math.Abs(pos.x - x);
        float oy = Math.Abs(pos.y - y);
        if (spec.shape.checkCollision(ox, oy, c))
        {
            addDamage(shot.damage);
            return true;
        }

        return false;
    }

    public void addDamage(int n)
    {
        shield = shield - (n);
        if (shield <= 0)
            destroyed();
        damaged = true;
        damagedCnt = 10;
    }

    public void destroyed()
    {
        var sparks = Game.manager.sparks;
        var smokes = Game.manager.smokes;
        var fragments = Game.manager.fragments;
        SoundManager.playSe("turret_destroyed.wav");
        destroyedCnt = 0;
        for (int i = 0; i < 6; i++)
        {
            Smoke s = smokes.getInstanceForced();
            s.setUp_7(pos, rand.nextSignedFloat(0.1f), rand.nextSignedFloat(0.1f), rand.nextFloat(0.04f), SmokeSmokeType.EXPLOSION, 30 + rand.nextInt(20), spec.size * 1.5f);
        }

        for (int i = 0; i < 32; i++)
        {
            Spark sp = sparks.getInstanceForced();
            sp.set(pos, rand.nextSignedFloat(0.5f), rand.nextSignedFloat(0.5f), 0.5f + rand.nextFloat(0.5f), 0.5f + rand.nextFloat(0.5f), 0, 30 + rand.nextInt(30));
        }

        for (int i = 0; i < 7; i++)
        {
            Fragment f = fragments.getInstanceForced();
            f.set(pos, rand.nextSignedFloat(0.25f), rand.nextSignedFloat(0.25f), 0.05f + rand.nextFloat(0.05f), spec.size * (0.5f + rand.nextFloat(0.5f)));
        }

        switch (spec.type)
        {
            case TurretSpecTurretType.MAIN:
            {
                parent.increaseMultiplier(2);
                parent.addScore(40);
                break;
            }

            case TurretSpecTurretType.SUB or TurretSpecTurretType.SUB_DESTRUCTIVE:
            {
                parent.increaseMultiplier(1);
                parent.addScore(20);
                break;
            }
            default:
                break;
        }
    }

    public void remove()
    {
        if (destroyedCnt < 0)
            destroyedCnt = 999;
    }
}

class TurretSpec
{
    public int type = 0;
    public int interval = 99999;
    public float speed = 1;
    public float speedAccel = 0;
    public float minRange = 0;
    public float maxRange = 99999;
    public float turnSpeed = 99999;
    public float turnRange = 99999;
    public int burstNum = 1;
    public int burstInterval = 99999;
    public float burstTurnRatio = 0;
    public bool blind = false;
    public float lookAheadRatio = 0;
    public int nway = 1;
    public float nwayAngle = 0;
    public bool nwayChange = false;
    public int bulletShape = BulletShapeBulletShapeType.NORMAL;
    public bool bulletDestructive = false;
    public int shield = 99999;
    public bool invisible = false;
    public TurretShape shape = new TurretShape { type = TurretShapeTurretShapeType.NORMAL };
    public TurretShape damagedShape = new TurretShape { type = TurretShapeTurretShapeType.DAMAGED };
    public TurretShape destroyedShape = new TurretShape { type = TurretShapeTurretShapeType.DESTROYED };
    public float size = 1;
    public void setParam_1(TurretSpec ts)
    {
        type = ts.type;
        interval = ts.interval;
        speed = ts.speed;
        speedAccel = ts.speedAccel;
        minRange = ts.minRange;
        maxRange = ts.maxRange;
        turnSpeed = ts.turnSpeed;
        turnRange = ts.turnRange;
        burstNum = ts.burstNum;
        burstInterval = ts.burstInterval;
        burstTurnRatio = ts.burstTurnRatio;
        blind = ts.blind;
        lookAheadRatio = ts.lookAheadRatio;
        nway = ts.nway;
        nwayAngle = ts.nwayAngle;
        nwayChange = ts.nwayChange;
        bulletShape = ts.bulletShape;
        bulletDestructive = ts.bulletDestructive;
        shield = ts.shield;
        invisible = ts.invisible;
        setSize(ts.size);
    }

    public void setParam_3(float rank, int type, GunroarRand rand)
    {
        this.type = type;
        if (type == TurretSpecTurretType.DUMMY)
        {
            invisible = true;
            return;
        }

        float rk = rank;
        switch (type)
        {
            case TurretSpecTurretType.SMALL:
            {
                minRange = 8;
                bulletShape = BulletShapeBulletShapeType.SMALL;
                blind = true;
                invisible = true;
                break;
            }

            case TurretSpecTurretType.MOVING:
            {
                minRange = 6;
                bulletShape = BulletShapeBulletShapeType.MOVING_TURRET;
                blind = true;
                invisible = true;
                turnSpeed = 0;
                maxRange = 9 + rand.nextFloat(12);
                rk = rk * ((10.0f / Math.Sqrt(maxRange)));
                break;
            }

            default:
            {
                maxRange = 9 + rand.nextFloat(16);
                minRange = maxRange / (4 + rand.nextFloat(0.5f));
                if ((type == TurretSpecTurretType.SUB) || (type == TurretSpecTurretType.SUB_DESTRUCTIVE))
                {
                    maxRange = maxRange * (0.72f);
                    minRange = minRange * (0.9f);
                }

                rk = rk * ((10.0f / Math.Sqrt(maxRange)));
                if (rand.nextInt(4) == 0)
                {
                    float lar = rank * 0.1f;
                    if (lar > 1)
                        lar = 1;
                    lookAheadRatio = rand.nextFloat(lar / 2) + lar / 2;
                    rk = rk / ((1 + lookAheadRatio * 0.3f));
                }

                if ((rand.nextInt(3) == 0) && (lookAheadRatio == 0))
                {
                    blind = false;
                    rk = rk * (1.5f);
                }
                else
                {
                    blind = true;
                }

                turnRange = Math.PI / 4 + rand.nextFloat(Math.PI / 4);
                turnSpeed = 0.005f + rand.nextFloat(0.015f);
                if (type == TurretSpecTurretType.MAIN)
                    turnRange = turnRange * (1.2f);
                if (rand.nextInt(4) == 0)
                    burstTurnRatio = rand.nextFloat(0.66f) + 0.33f;
                break;
            }
        }

        burstInterval = 6 + rand.nextInt(8);
        switch (type)
        {
            case TurretSpecTurretType.MAIN:
            {
                setSize(0.42f + rand.nextFloat(0.05f));
                float br = (rk * 0.3f) * (1 + rand.nextSignedFloat(0.2f));
                float nr = (rk * 0.33f) * rand.nextFloat(1);
                float ir = (rk * 0.1f) * (1 + rand.nextSignedFloat(0.2f));
                burstNum = GameMath.integer(br) + 1;
                nway = GameMath.integer((nr * 0.66f + 1));
                interval = GameMath.integer((120.0f / (ir * 2 + 1))) + 1;
                float sr = rk - burstNum + 1 - (nway - 1) / 0.66f - ir;
                if (sr < 0)
                    sr = 0;
                speed = Math.Sqrt(sr * 0.6f);
                speed = speed * (0.12f);
                shield = 20;
                break;
            }

            case TurretSpecTurretType.SUB:
            {
                setSize(0.36f + rand.nextFloat(0.025f));
                float br = (rk * 0.4f) * (1 + rand.nextSignedFloat(0.2f));
                float nr = (rk * 0.2f) * rand.nextFloat(1);
                float ir = (rk * 0.2f) * (1 + rand.nextSignedFloat(0.2f));
                burstNum = GameMath.integer(br) + 1;
                nway = GameMath.integer((nr * 0.66f + 1));
                interval = GameMath.integer((120.0f / (ir * 2 + 1))) + 1;
                float sr = rk - burstNum + 1 - (nway - 1) / 0.66f - ir;
                if (sr < 0)
                    sr = 0;
                speed = Math.Sqrt(sr * 0.7f);
                speed = speed * (0.2f);
                shield = 12;
                break;
            }

            case TurretSpecTurretType.SUB_DESTRUCTIVE:
            {
                setSize(0.36f + rand.nextFloat(0.025f));
                float br = (rk * 0.4f) * (1 + rand.nextSignedFloat(0.2f));
                float nr = (rk * 0.2f) * rand.nextFloat(1);
                float ir = (rk * 0.2f) * (1 + rand.nextSignedFloat(0.2f));
                burstNum = GameMath.integer(br) * 2 + 1;
                nway = GameMath.integer((nr * 0.66f + 1));
                interval = GameMath.integer((60.0f / (ir * 2 + 1))) + 1;
                burstInterval = GameMath.integer(burstInterval * 0.88f);
                bulletShape = BulletShapeBulletShapeType.DESTRUCTIVE;
                bulletDestructive = true;
                float sr = rk - (burstNum - 1) / 2 - (nway - 1) / 0.66f - ir;
                if (sr < 0)
                    sr = 0;
                speed = Math.Sqrt(sr * 0.7f);
                speed = speed * (0.33f);
                shield = 12;
                break;
            }

            case TurretSpecTurretType.SMALL:
            {
                setSize(0.33f);
                float br = (rk * 0.33f) * (1 + rand.nextSignedFloat(0.2f));
                float ir = (rk * 0.2f) * (1 + rand.nextSignedFloat(0.2f));
                burstNum = GameMath.integer(br) + 1;
                nway = 1;
                interval = GameMath.integer((120.0f / (ir * 2 + 1))) + 1;
                float sr = rk - burstNum + 1 - ir;
                if (sr < 0)
                    sr = 0;
                speed = Math.Sqrt(sr);
                speed = speed * (0.24f);
                break;
            }

            case TurretSpecTurretType.MOVING:
            {
                setSize(0.36f);
                float br = (rk * 0.3f) * (1 + rand.nextSignedFloat(0.2f));
                float nr = (rk * 0.1f) * rand.nextFloat(1);
                float ir = (rk * 0.33f) * (1 + rand.nextSignedFloat(0.2f));
                burstNum = GameMath.integer(br) + 1;
                nway = GameMath.integer((nr * 0.66f + 1));
                interval = GameMath.integer((120.0f / (ir * 2 + 1))) + 1;
                float sr = rk - burstNum + 1 - (nway - 1) / 0.66f - ir;
                if (sr < 0)
                    sr = 0;
                speed = Math.Sqrt(sr * 0.7f);
                speed = speed * (0.2f);
                break;
            }
            default:
                break;
        }

        if (speed < 0.1f)
            speed = 0.1f;
        else
            speed = Math.Sqrt(speed * 10) / 10;
        if (burstNum > 2)
        {
            if (rand.nextInt(4) == 0)
            {
                speed = speed * (0.8f);
                burstInterval = GameMath.integer(burstInterval * 0.7f);
                speedAccel = (speed * (0.4f + rand.nextFloat(0.3f))) / burstNum;
                if (rand.nextInt(2) == 0)
                    speedAccel = speedAccel * (-1);
                speed = speed - (speedAccel * burstNum / 2);
            }

            if (rand.nextInt(5) == 0)
            {
                if (nway > 1)
                    nwayChange = true;
            }
        }

        nwayAngle = (0.1f + rand.nextFloat(0.33f)) / (1 + nway * 0.1f);
    }

    // 3 つの形も同じ大きさにする。
    public void setSize(float size)
    {
        this.size = size;
        destroyedShape.size = size;
        damagedShape.size = size;
        shape.size = size;
    }

    public void setBossSpec()
    {
        minRange = 0;
        maxRange = maxRange * (1.5f);
        shield = GameMath.integer(shield * 2.1f);
    }
}

class TurretGroup
{
    public const int MAX_NUM = 16;
    public required TurretGroupSpec spec;
    public Vector centerPos = new Vector { };
    public List<Turret> turret = [];
    public int cnt = 0;
    public static TurretGroup Make(EnemyState parent, string meshKey)
    {
        // set を呼ぶまでの仮の spec。
        var spec = new TurretGroupSpec { };
        var group = new TurretGroup { spec = spec };
        for (int i = 0; i < MAX_NUM; i++)
            group.turret.Add(new Turret { parent = parent, spec = spec.turretSpec, meshKey = $"{meshKey}-{i}" });
        return group;
    }

    public void set(TurretGroupSpec spec)
    {
        this.spec = spec;
        for (int i = 0; i < spec.num; i++)
            turret[i].start(spec.turretSpec);
        cnt = 0;
    }

    public bool move(Vector p, float deg)
    {
        bool alive = false;
        centerPos.x = p.x;
        centerPos.y = p.y;
        float d = 0;
        float md = 0;
        float y = 0;
        float my = 0;
        switch (spec.alignType)
        {
            case TurretGroupSpecAlignType.ROUND:
            {
                d = spec.alignDeg;
                if (spec.num > 1)
                {
                    md = spec.alignWidth / (spec.num - 1);
                    d = d - (spec.alignWidth / 2);
                }
                else
                {
                    md = 0;
                }

                break;
            }

            case TurretGroupSpecAlignType.STRAIGHT:
            {
                y = 0;
                my = spec.offset.y / (spec.num + 1);
                break;
            }
            default:
                break;
        }

        for (int i = 0; i < spec.num; i++)
        {
            float tbx = 0;
            float tby = 0;
            switch (spec.alignType)
            {
                case TurretGroupSpecAlignType.ROUND:
                {
                    tbx = Math.Sin(d) * spec.radius;
                    tby = Math.Cos(d) * spec.radius;
                    break;
                }

                case TurretGroupSpecAlignType.STRAIGHT:
                {
                    y = y + (my);
                    tbx = spec.offset.x;
                    tby = y;
                    d = Math.Atan2(tbx, tby);
                    break;
                }
                default:
                    break;
            }

            tbx = tbx * ((1 - spec.distRatio));
            float bx = tbx * Math.Cos(-deg) - tby * Math.Sin(-deg);
            float by = tbx * Math.Sin(-deg) + tby * Math.Cos(-deg);
            if (turret[i].move(centerPos.x + bx, centerPos.y + by, d + deg))
                alive = true;
            if (spec.alignType == TurretGroupSpecAlignType.ROUND)
                d = d + (md);
        }

        cnt++;
        return alive;
    }

    public void draw(List<float> model)
    {
        for (int i = 0; i < spec.num; i++)
            turret[i].draw(model);
    }

    public void remove()
    {
        for (int i = 0; i < spec.num; i++)
            turret[i].remove();
    }

    public bool checkCollision(float x, float y, Collidable c, Shot shot)
    {
        bool col = false;
        for (int i = 0; i < spec.num; i++)
            if (turret[i].checkCollision(x, y, c, shot))
                col = true;
        return col;
    }
}

class TurretGroupSpec
{
    public TurretSpec turretSpec = new TurretSpec { };
    public int num = 1;
    public int alignType = TurretGroupSpecAlignType.ROUND;
    public float alignDeg = 0;
    public float alignWidth = 0;
    public float radius = 0;
    public float distRatio = 0;
    public Vector offset = new Vector { };
}

class MovingTurretGroup
{
    public const int MAX_NUM = 16;
    public required MovingTurretGroupSpec spec;
    public float radius = 0;
    public float radiusAmpCnt = 0;
    public float deg = 0;
    public float rollAmpCnt = 0;
    public float swingAmpCnt = 0;
    public float swingAmpDeg = 0;
    public float swingFixDeg = 0;
    public float alignAmpCnt = 0;
    public float distDeg = 0;
    public float distAmpCnt = 0;
    public int cnt = 0;
    public Vector centerPos = new Vector { };
    public List<Turret> turret = [];
    public static MovingTurretGroup Make(EnemyState parent, string meshKey)
    {
        // set を呼ぶまでの仮の spec。
        var spec = new MovingTurretGroupSpec { };
        var group = new MovingTurretGroup { spec = spec };
        for (int i = 0; i < MAX_NUM; i++)
            group.turret.Add(new Turret { parent = parent, spec = spec.turretSpec, meshKey = $"{meshKey}-{i}" });
        return group;
    }

    public void set(MovingTurretGroupSpec spec)
    {
        this.spec = spec;
        radius = spec.radiusBase;
        radiusAmpCnt = 0;
        deg = 0;
        alignAmpCnt = 0;
        swingAmpDeg = 0;
        swingAmpCnt = 0;
        rollAmpCnt = 0;

        distAmpCnt = 0;
        distDeg = 0;

        swingFixDeg = Math.PI;
        for (int i = 0; i < spec.num; i++)
            turret[i].start(spec.turretSpec);
        cnt = 0;
    }

    public void move(Vector p, float ed)
    {
        var ship = Game.manager.ship;
        if (spec.moveType == MovingTurretGroupSpecMoveType.SWING_FIX)
            swingFixDeg = ed;
        centerPos.x = p.x;
        centerPos.y = p.y;
        if (spec.radiusAmp > 0)
        {
            radiusAmpCnt = radiusAmpCnt + (spec.radiusAmpVel);
            float av = Math.Sin(radiusAmpCnt);
            radius = spec.radiusBase + spec.radiusAmp * av;
        }

        if (spec.moveType == MovingTurretGroupSpecMoveType.ROLL)
        {
            if (spec.rollAmp != 0)
            {
                rollAmpCnt = rollAmpCnt + (spec.rollAmpVel);
                float av = Math.Sin(rollAmpCnt);
                deg = deg + (spec.rollDegVel + spec.rollAmp * av);
            }
            else
            {
                deg = deg + (spec.rollDegVel);
            }
        }
        else
        {
            swingAmpCnt = swingAmpCnt + (spec.swingAmpVel);
            if (Math.Cos(swingAmpCnt) > 0)
            {
                swingAmpDeg = swingAmpDeg + (spec.swingDegVel);
            }
            else
            {
                swingAmpDeg = swingAmpDeg - (spec.swingDegVel);
            }

            if (spec.moveType == MovingTurretGroupSpecMoveType.SWING_AIM)
            {
                float od = 0;
                Vector shipPos = ship.nearPos(centerPos);
                if (shipPos.dist_1(centerPos) < 0.1f)
                    od = 0;
                else
                    od = Math.Atan2(shipPos.x - centerPos.x, shipPos.y - centerPos.y);
                od = od + (swingAmpDeg - deg);
                od = GameMath.normalizeDeg(od);
                deg = deg + (od * 0.1f);
            }
            else
            {
                float od = swingFixDeg + swingAmpDeg - deg;
                od = GameMath.normalizeDeg(od);
                deg = deg + (od * 0.1f);
            }
        }

        float d = 0;
        float ad = 0;
        float md = 0;
        alignAmpCnt = alignAmpCnt + (spec.alignAmpVel);
        ad = spec.alignDeg * (1 + Math.Sin(alignAmpCnt) * spec.alignAmp);
        if (spec.num > 1)
        {
            if (spec.moveType == MovingTurretGroupSpecMoveType.ROLL)
                md = ad / spec.num;
            else
                md = ad / (spec.num - 1);
        }
        else
        {
            md = 0;
        }

        d = deg - md - ad / 2;
        for (int i = 0; i < spec.num; i++)
        {
            d = d + (md);
            float bx = Math.Sin(d) * radius * spec.xReverse;
            float by = Math.Cos(d) * radius * (1 - spec.distRatio);
            float fs = 0;
            float fd = 0;
            if (Math.Abs(bx) + Math.Abs(by) < 0.1f)
            {
                fs = radius;
                fd = d;
            }
            else
            {
                fs = Math.Sqrt(bx * bx + by * by);
                fd = Math.Atan2(bx, by);
            }

            fs = fs * (0.06f);
            _ = turret[i].move(centerPos.x, centerPos.y, d, fs, fd);
        }

        cnt++;
    }

    public void draw(List<float> model)
    {
        for (int i = 0; i < spec.num; i++)
            turret[i].draw(model);
    }

    public void remove()
    {
        for (int i = 0; i < spec.num; i++)
            turret[i].remove();
    }
}

class MovingTurretGroupSpec
{
    public TurretSpec turretSpec = new TurretSpec { };
    public int num = 1;
    public float alignDeg = Math.PI * 2;
    public float alignAmp = 0;
    public float alignAmpVel = 0;
    public float radiusBase = 1;
    public float radiusAmp = 0;
    public float radiusAmpVel = 0;
    public int moveType = MovingTurretGroupSpecMoveType.SWING_FIX;
    public float rollDegVel = 0;
    public float rollAmp = 0;
    public float rollAmpVel = 0;
    public float swingDegVel = 0;
    public float swingAmpVel = 0;
    public float distRatio = 0;
    public float xReverse = 1;
    public void setAlignAmp(float a, float v)
    {
        alignAmp = a;
        alignAmpVel = v;
    }

    public void setRadiusAmp(float a, float v)
    {
        radiusAmp = a;
        radiusAmpVel = v;
    }

    public void setRoll(float dv, float a, float v)
    {
        moveType = MovingTurretGroupSpecMoveType.ROLL;
        rollDegVel = dv;
        rollAmp = a;
        rollAmpVel = v;
    }

    public void setSwing(float dv, float a, bool aim = false)
    {
        if (aim)
            moveType = MovingTurretGroupSpecMoveType.SWING_AIM;
        else
            moveType = MovingTurretGroupSpecMoveType.SWING_FIX;
        swingDegVel = dv;
        swingAmpVel = a;
    }

    public void setXReverse(float xr)
    {
        xReverse = xr;
    }
}

static class MovingTurretGroupSpecMoveType
{
    public const int ROLL = 0;
    public const int SWING_FIX = 1;
    public const int SWING_AIM = 2;
}

static class TurretGroupSpecAlignType
{
    public const int ROUND = 0;
    public const int STRAIGHT = 1;
}

static class TurretSpecTurretType
{
    public const int MAIN = 0;
    public const int SUB = 1;
    public const int SUB_DESTRUCTIVE = 2;
    public const int SMALL = 3;
    public const int MOVING = 4;
    public const int DUMMY = 5;
}
