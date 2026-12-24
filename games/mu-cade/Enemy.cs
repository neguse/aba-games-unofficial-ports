// Copyright 2006 Kenta Cho. Some rights reserved.
using Lub;

class Enemy
{
    public required string meshKey;
    public OdeBody ode = new OdeBody { };
    public static Rand rand = new Rand { };
    public EnemySpec spec = new Block { };
    public required EnemyState state;
    public Vector3 lastForce = new Vector3 { };
    public static Enemy Make()
    {
        var enemy = new Enemy
        {
            meshKey = ActorMesh.nextKey(),
            state = new EnemyState { linePoint = LinePoint.Make(EnemyState.MAX_LINE_POINT_NUM) },
        };
        enemy.ode.enableFeedback();
        return enemy;
    }

    public static void setRandSeed(int seed)
    {
        rand.setSeed(seed);
    }

    public bool setScaled(EnemySpec spec, float x, float y, float z, float deg, Vector3? sizeScale = null, float massScale = 1, int type = 0)
    {
        if (sizeScale is { } scale)
            return setUp(spec, x, y, z, deg, scale.x, scale.y, scale.z, massScale, type);
        else
            return setUp(spec, x, y, z, deg, 1, 1, 1, massScale, type);
    }

    public bool setUp(EnemySpec spec, float x, float y, float z, float deg, float sx, float sy, float sz, float massScale = 1, int type = 0)
    {
        ode.create(this);
        this.spec = spec;
        state.clear();
        state.pos.x = x;
        state.pos.y = y;
        state.pos.z = z;
        state.deg = deg;
        state.sizeScale.x = sx;
        state.sizeScale.y = sy;
        state.sizeScale.z = sz;
        state.massScale = massScale;
        state.type = type;
        lastForce.z = 0;
        lastForce.y = lastForce.z;
        lastForce.x = lastForce.y;
        Ode.BodyPosition(ode._bodyId, x, y, z);
        if (spec.rotate2d())
            ode.setDeg(deg);
        spec.initState(this, state);
        _ = state.linePoint.alpha(0);
        _ = state.linePoint.alphaTrg(1);
        return true;
    }

    public void setJointedEnemiesPrevNext(Enemy? pe, Enemy? ne)
    {
        state.prevJointedEnemy = pe;
        state.nextJointedEnemy = ne;
    }

    public void setJoints(List<OdeHandle> joints)
    {
        state.joints = joints;
    }

    public void move_0()
    {
        var field = Game.manager.field;
        if (checkDestroyed())
            return;
        updateState();
        if (!(spec.move_2(this, state)))
        {
            remove_0();
            return;
        }

        Vector3 f = ode.getForce();
        lastForce.x = f.x;
        lastForce.y = f.y;
        lastForce.z = f.z;
        if (spec.rotate2d() && field.checkInField_1_Vector3(state.pos))
            ode.setDeg(state.deg);
        spec.recordLinePoints_2(state, state.linePoint);
    }

    public void remove_0()
    {
        removeCleaning();
        ode.remove_0();
    }

    public void removeAsTail(int idx)
    {
        var tailParticles = Game.manager.tailParticles;
        if (tailParticles.getInstance() is { } tp)
            tp.setUp(state.pos.x, state.pos.y, state.pos.z, state.sizeScale.x, spec.colorR(), spec.colorG(), spec.colorB(), GameMath.integer((30 + 30.0f / (idx + 1))));
        spec.addConnectedParticlesBody(this, state);
        remove_0();
    }

    public void removeCleaning()
    {
        state.removeAllJoints();
        if (state.topBullet is { } top)
        {
            top.removeForced();
            state.topBullet = null;
        }
    }

    public void updateState()
    {
        var ship = Game.manager.ship;
        var p = Ode.GetPosition(ode._bodyId);
        state.pos.x = p.X;
        state.pos.y = p.Y;
        state.pos.z = p.Z;
        state.deg = ode.getDeg();
        ode.getRot(state.rot);
        if (state.topBullet is { } top)
        {
            top.bullet.pos.x = state.pos.x;
            top.bullet.pos.y = state.pos.y;
            if (state.setTopBulletDirection)
                top.bullet.deg = state.deg;
            if (state.setPlumbDirection)
            {
                float td = GameMath.atan2(-ship.pos().x + state.pos.x, ship.pos().y - state.pos.y);
                td = GameMath.normalizeDeg(td);
                if (td < -Math.PI * 3 / 4)
                    td = Math.PI;
                else if (td < -Math.PI / 4)
                    td = -Math.PI / 2;
                else if (td < Math.PI / 4)
                    td = 0;
                else if (td < Math.PI * 3 / 4)
                    td = Math.PI / 2;
                else
                    td = Math.PI;
                top.bullet.deg = td;
            }
        }
    }

    public void collide_2(OdeActor actor, Collision flags)
    {
        flags.feedback = false;
        flags.hit = false;
        if (!ode.exists)
            return;
        if (actor is Enemy ce && (ce == state.prevJointedEnemy || ce == state.nextJointedEnemy))
            return;
        if (actor is SimpleBullet)
            return;
        flags.hit = true;
        flags.feedback = true;
    }

    public void checkFeedbackForce()
    {
        var particles = Game.manager.particles;
        if (ode.contactJointNum <= 0)
            return;
        ode.getFeedbackForce();
        for (int i = 0; i < ode.contactJointNum; i++)
        {
            ContactJoint cj = ode.contactJoint[i];
            Vector3 ff = cj.feedbackForce;
            ff.x += lastForce.x * 0.9f;
            ff.y += lastForce.y * 0.9f;
            int pn = GameMath.integer(((GameMath.fabs(ff.x) + GameMath.fabs(ff.y)) * 0.01f));
            float bv = pn * 0.1f;
            if (pn <= 0)
                continue;
            if (pn > 3)
                pn = 3;
            float pd = GameMath.atan2(-ff.x, ff.y) + Math.PI;
            for (int j = 0; j < pn; j++)
            {
                Particle p = particles.getInstanceForced();
                float d = pd + Math.PI + rand.nextSignedFloat(1.0f);
                float v = bv * (1 + rand.nextSignedFloat(0.3f));
                p.setAt3(cj.pos, -GameMath.sin(d) * v, GameMath.cos(d) * v, 0.3f + rand.nextFloat(0.3f), 0.3f, 0.3f + rand.nextFloat(0.3f), 0.4f + rand.nextFloat(0.4f), 30 + rand.nextInt(10));
            }
        }
    }

    public bool checkDestroyed()
    {
        if (state.destroyable && state.pos.z < -10)
        {
            removeCleaning();
            ode.removeBodyAndGeom();
            spec.destroyed_2(this, state);
            ode.removeExistence();
            SoundManager.playSe("destroyed.wav");
            return true;
        }

        return false;
    }

    public void addScore_2(int sc, float sz = 0.5f)
    {
        var ship = Game.manager.ship;
        var field = Game.manager.field;
        var gameManager = Game.manager;
        var numIndicators = Game.manager.numIndicators;
        gameManager.addScore_1(sc * ship.getMultiplier());
        if (numIndicators.getInstance() is not { } ni)
            return;
        float vx = 0;
        float vy = 0;
        if (state.pos.x < -field.size().x)
            vx = 1;
        else if (state.pos.x > field.size().x)
            vx = -1;
        if (state.pos.y < -field.size().y)
            vy = 1;
        else if (state.pos.y > field.size().y)
            vy = -1;
        if (vx != 0 && vy != 0)
        {
            vx *= 0.8f;
            vy *= 0.6f;
        }

        ni.setUp(sc, ship.getMultiplier(), state.pos.x, state.pos.y, vx * 0.3f, vy * 0.3f, sz);
    }

    public void addConnectedParticles_3_Single_Single_Boolean(float deg, float speed = 1, bool rot = true)
    {
        var connectedParticles = Game.manager.connectedParticles;
        if (connectedParticles.getMultipleInstances(9) is not { } cps)
            return;
        float d = deg - Math.PI / 8;
        ConnectedParticle? pcp = null;
        int c = 60 + rand.nextInt(60);
        foreach (var cp in cps)
        {
            cp.setUp(state.pos.x, state.pos.y, state.pos.z, d, (0.2f + rand.nextSignedFloat(0.08f)) * speed, 0.75f + rand.nextFloat(0.25f), 0.25f + rand.nextFloat(0.75f), 0, c, 1, pcp, true);
            if (rot)
                cp.setRot(state.rot);
            d += Math.PI / 4 / 8 + rand.nextSignedFloat(Math.PI / 4 / 8 / 4);
            pcp = cp;
        }
    }

    public Vector3 pos()
    {
        return state.pos;
    }

    public void drawSpectrum(List<float> model, List<float> tint, Blend? blend, string key)
    {
        state.linePoint.drawSpectrum(model, tint, blend, $"{key}-drawSpectrum-1");
    }

    public bool collideBullet()
    {
        return spec.collideBullet();
    }

    public void drawShadow_0(List<float> model, Blend? blend, string key)
    {
        spec.drawShadow_1(model, blend, $"{key}-drawShadow_1-1", state.linePoint);
    }

    public void draw(List<float> model, List<float> tint, Blend? blend, string key)
    {
        state.linePoint.draw(model, tint, blend, $"{key}-draw-1");
        spec.drawSubShape(model, tint, blend, state);
    }

    public EnemyState getState_0()
    {
        return state;
    }

    public bool isCentipedeHead()
    {
        return spec is CentHead;
    }

    public bool isBlock()
    {
        return spec is Block;
    }

    public void slowdown()
    {
        state.slowdown();
    }
}

class EnemyPool
{
    public ActorPool<Enemy> pool = new ActorPool<Enemy> { };

    public void init_1(int n)
    {
        pool.fill(n, () => Enemy.Make());
    }

    public void drawShadow_0(List<float> model, string key)
    {
        foreach (var e in pool.actor)
            if (e.ode.exists)
                e.drawShadow_0(model, GlBlend.SrcAlphaOneMinusSrcAlpha, $"{key}-drawShadow_0-1-{e.meshKey}");
    }

    public void drawSpectrum(List<float> model, List<float> tint, Blend? blend, string key)
    {
        foreach (var e in pool.actor)
            if (e.ode.exists)
                e.drawSpectrum(model, tint, blend, $"{key}-drawSpectrum-1-{e.meshKey}");
    }

    public int countCentipedes()
    {
        int c = 0;
        foreach (var e in pool.actor)
            if (e.ode.exists && e.isCentipedeHead())
                c++;
        return c;
    }

    public int countBlocks()
    {
        int c = 0;
        foreach (var e in pool.actor)
            if (e.ode.exists && e.isBlock())
                c++;
        return c;
    }

    public void slowdown()
    {
        foreach (var e in pool.actor)
            if (e.ode.exists)
                e.slowdown();
    }

    public Enemy? getInstance()
    {
        return pool.getInstance(a => a.ode.exists) is { } i ? pool.actor[i] : null;
    }

    public List<Enemy>? getMultipleInstances(int n)
    {
        return pool.getMultipleInstances(n, a => a.ode.exists);
    }

    public void move_0()
    {
        foreach (var e in pool.actor)
            if (e.ode.exists)
                e.move_0();
    }

    public void draw(List<float> model, List<float> tint, Blend? blend, string key)
    {
        foreach (var e in pool.actor)
            if (e.ode.exists)
                e.draw(model, tint, blend, $"{key}-{e.meshKey}");
    }

    public void clear()
    {
        foreach (var e in pool.actor)
            if (e.ode.exists)
                e.remove_0();
        pool.rewind();
    }

    public void clearContactJoint()
    {
        foreach (var e in pool.actor)
            if (e.ode.exists)
                e.ode.clearContactJoint();
    }

    public void checkFeedbackForce()
    {
        foreach (var e in pool.actor)
            if (e.ode.exists)
                e.checkFeedbackForce();
    }
}

class EnemyState
{
    public Vector3 pos = new Vector3 { };
    public float deg = 0;
    public List<float> rot = Lists.Repeat(0f, 16);
    public Vector3 sizeScale = new Vector3 { };
    public float massScale = 0;
    public bool destroyable = false;
    public int cnt = 0;
    public int trgDeg = 0;
    public int turnCnt = 0;
    public int moveFlag = 0;
    public bool isHead = false;
    public int type = 0;
    public float forwardForceScale = 0;
    public float slowVelocityRatio = 0;
    public Enemy? prevJointedEnemy = null;
    public Enemy? nextJointedEnemy = null;
    public List<OdeHandle> joints = [];
    public Barrage barrage = new Barrage { };
    public BulletActor? topBullet = null;
    public bool setTopBulletDirection = false;
    public bool setPlumbDirection = false;
    public required LinePoint linePoint;
    public const int MAX_LINE_POINT_NUM = 24;

    public void clear()
    {
        pos.z = 0;
        pos.y = pos.z;
        pos.x = pos.y;
        deg = 0;
        for (int i = 0; i < 16; i++)
            rot[i] = 0;
        rot[15] = 1;
        rot[10] = rot[15];
        rot[5] = rot[10];
        rot[0] = rot[5];
        sizeScale.z = 1;
        sizeScale.y = sizeScale.z;
        sizeScale.x = sizeScale.y;
        massScale = 1;
        destroyable = true;
        cnt = 0;
        trgDeg = 0;
        turnCnt = 0;
        moveFlag = 0;
        isHead = false;
        type = 0;
        forwardForceScale = 1;
        slowVelocityRatio = 1;
        nextJointedEnemy = null;
        prevJointedEnemy = null;
        joints = [];
        barrage.clear();
        topBullet = null;
        setTopBulletDirection = false;
        setPlumbDirection = false;
        linePoint.init_0();
    }

    public void removeAllJoints()
    {
        foreach (var j in joints)
            Ode.JointDestroy(j);
        joints = [];
    }

    public void slowdown()
    {
        forwardForceScale *= 0.5f;
        if (topBullet is { } top)
            top.slowdown();
    }
}

// 敵の種類。1 つを何匹もの敵が使う。
union EnemySpec(CentHead, CentBody, Block)
{
    public void initState(Enemy enemy, EnemyState state)
    {
        switch (this)
        {
            case CentHead spec:
                spec.initState(enemy, state);
                break;
            case CentBody spec:
                spec.initState(enemy, state);
                break;
            case Block spec:
                spec.initState(enemy, state);
                break;
        }
    }

    public bool move_2(Enemy enemy, EnemyState state)
    {
        return this switch
        {
            CentHead spec => spec.move_2(enemy, state),
            CentBody spec => spec.move_2(enemy, state),
            Block spec => spec.move_2(enemy, state),
        };
    }

    public void destroyed_2(Enemy enemy, EnemyState state)
    {
        switch (this)
        {
            case CentHead spec:
                spec.destroyed_2(enemy, state);
                break;
            case CentBody spec:
                spec.destroyed_2(enemy, state);
                break;
            case Block spec:
                spec.destroyed_2(enemy, state);
                break;
        }
    }

    public void recordLinePoints_2(EnemyState state, LinePoint lp)
    {
        switch (this)
        {
            case CentHead spec:
                spec.recordLinePoints_2(state, lp);
                break;
            case CentBody spec:
                spec.recordLinePoints_2(state, lp);
                break;
            case Block spec:
                spec.recordLinePoints_2(state, lp);
                break;
        }
    }

    public void drawShadow_1(List<float> model, Blend? blend, string key, LinePoint lp)
    {
        switch (this)
        {
            case CentHead spec:
                spec.drawShadow_1(model, blend, key, lp);
                break;
            case CentBody spec:
                spec.drawShadow_1(model, blend, key, lp);
                break;
            case Block spec:
                spec.drawShadow_1(model, blend, key, lp);
                break;
        }
    }

    public void drawSubShape(List<float> model, List<float> tint, Blend? blend, EnemyState state)
    {
        switch (this)
        {
            case CentHead spec:
                spec.drawSubShape(model, tint, blend, state);
                break;
            case CentBody spec:
                spec.drawSubShape(model, tint, blend, state);
                break;
            case Block:
                break;
        }
    }

    public void addConnectedParticlesBody(Enemy enemy, EnemyState state)
    {
        switch (this)
        {
            case CentHead spec:
                spec.addConnectedParticlesBody(enemy, state);
                break;
            case CentBody spec:
                spec.addConnectedParticlesBody(enemy, state);
                break;
            case Block:
                break;
        }
    }

    public bool rotate2d()
    {
        return this switch
        {
            CentHead spec => spec.rotate2d(),
            CentBody spec => spec.rotate2d(),
            Block spec => spec.rotate2d(),
        };
    }

    public bool collideBullet()
    {
        return this switch
        {
            CentHead spec => spec.collideBullet(),
            CentBody spec => spec.collideBullet(),
            Block spec => spec.collideBullet(),
        };
    }

    public float colorR()
    {
        return this switch
        {
            CentHead spec => spec.colorR(),
            CentBody spec => spec.colorR(),
            Block spec => spec.colorR(),
        };
    }

    public float colorG()
    {
        return this switch
        {
            CentHead spec => spec.colorG(),
            CentBody spec => spec.colorG(),
            Block spec => spec.colorG(),
        };
    }

    public float colorB()
    {
        return this switch
        {
            CentHead spec => spec.colorB(),
            CentBody spec => spec.colorB(),
            Block spec => spec.colorB(),
        };
    }
}

static class EnemySpecBase
{
    public static Rand rand = new Rand { };
    public static void setRandSeed(int seed)
    {
        rand.setSeed(seed);
    }

    public static void initState(ShapeGroup shape, Enemy enemy, EnemyState state)
    {
        shape.setMass_3(enemy, state.sizeScale, state.massScale);
        shape.setGeom(enemy, Game.manager.world.space, state.sizeScale);
    }

    public static void recordLinePoints_2(ShapeGroup shape, EnemyState state, LinePoint lp)
    {
        List<float> model = Transform.Identity();
        List<float> parent1 = model;
        model = Transform.Translate(model, state.pos.x, state.pos.y, state.pos.z);
        model = Transform.Multiply(model, state.rot);
        model = Transform.Scale(model, state.sizeScale.x, state.sizeScale.y, state.sizeScale.z);
        lp.beginRecord(model);
        shape.recordLinePoints_1(lp);
        lp.endRecord();
        model = parent1;
    }
}
