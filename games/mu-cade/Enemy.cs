// Copyright 2006 Kenta Cho. Some rights reserved.
using Lub;

class Enemy:  OdeActor
{
    public required string meshKey;
    public bool exists = false;
    // TODO(tcs): give ode a value
    public OdeBody ode;
    public static Rand rand = new Rand { };
    // TODO(tcs): give field a value
    public Field field;
    // TODO(tcs): give particles a value
    public ParticlePool particles;
    // TODO(tcs): give connectedParticles a value
    public ConnectedParticlePool connectedParticles;
    // TODO(tcs): give tailParticles a value
    public TailParticlePool tailParticles;
    // TODO(tcs): give numIndicators a value
    public NumIndicatorPool numIndicators;
    // TODO(tcs): give ship a value
    public Ship ship;
    // TODO(tcs): give gameManager a value
    public GameManager gameManager;
    // TODO(tcs): give spec a value
    public EnemySpec spec;
    // TODO(tcs): give state a value
    public EnemyState state;
    // TODO(tcs): give lastForce a value
    public Vector3 lastForce;
    public static Enemy Make()
    {
        var made = new Enemy { meshKey = ActorMesh.nextKey() };
        made.ode = new OdeBody { owner = made };
        return made;
    }

    public OdeBody getOde()
    {
        return ode;
    }

    public bool getExists()
    {
        return exists;
    }

    public void setExists(bool exists)
    {
        this.exists = exists;
    }

    public string getMeshKey()
    {
        return meshKey;
    }

    public static void init_0()
    {
        rand = new Rand { };
    }

    public static void setRandSeed(int seed)
    {
        rand.setSeed(seed);
    }

    // TODO(tcs): this is no TinyC#: type object
    public void init_1_(List<object> args)
    {
        ode.init_1_Boolean(true);
        field = (Field)args[0];
        particles = (ParticlePool)args[1];
        connectedParticles = (ConnectedParticlePool)args[2];
        tailParticles = (TailParticlePool)args[3];
        numIndicators = (NumIndicatorPool)args[4];
        // TODO(tcs): a question about the kind of a class: a union, an enum of kinds or a method of an interface
        ship = ((args[5] is Ship ? (Ship)args[5] : null));
        gameManager = (GameManager)args[6];
        state = EnemyState.Make(args);
        lastForce = new Vector3 { };
    }

    public bool set_8_EnemySpec_Single_Single_Single_Single_Vector3_Single_Int32(EnemySpec spec, float x, float y, float z, float deg, Vector3 sizeScale = null, float massScale = 1, int type = 0)
    {
        if ((sizeScale) != null)
            return set_10(spec, x, y, z, deg, sizeScale.x, sizeScale.y, sizeScale.z, massScale, type);
        else
            return set_10(spec, x, y, z, deg, 1, 1, 1, massScale, type);
    }

    public bool set_10(EnemySpec spec, float x, float y, float z, float deg, float sx, float sy, float sz, float massScale = 1, int type = 0)
    {
        ode.set_1();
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
        McdPhysics.BodyPosition(ode._bodyId, x, y, z);
        if (spec.rotate2d())
            ode.setDeg(deg);
        spec.initState(this, state);
        _ = state.linePoint.alpha(0);
        _ = state.linePoint.alphaTrg(1);
        return true;
    }

    public void setJointedEnemies_1(List<Enemy> enemies)
    {
        state.jointedEnemies = enemies;
    }

    public void setJointedEnemiesPrevNext(Enemy pe, Enemy ne)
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
        TailParticle tp = tailParticles.getInstance();
        if ((tp) != null)
            tp.set_8_Single_Single_Single_Single_Single_Single_Single_Int32(state.pos.x, state.pos.y, state.pos.z, state.sizeScale.x, spec.colorR(), spec.colorG(), spec.colorB(), GameMath.integer((30 + 30.0f / (idx + 1))));
        (((ConnectedParticlesBodyAddable)spec)).addConnectedParticlesBody(this, state);
        remove_0();
    }

    public void removeCleaning()
    {
        state.removeAllJoints();
        if ((state.topBullet) != null)
        {
            state.topBullet.removeForced();
            state.topBullet = null;
        }
    }

    public void updateState()
    {
        List<float> p = McdPhysics.BodyVector(ode._bodyId, 0);
        state.pos.x = p[0];
        state.pos.y = p[1];
        state.pos.z = p[2];
        state.deg = ode.getDeg();
        ode.getRot(state.rot);
        List<float> lv = ode.getLinearVel();
        List<float> av = ode.getAngularVel();
        for (int i = 0; i < 3; i++)
        {
            state.linearVel[i] = lv[i];
            state.angularVel[i] = av[i];
        }

        if ((state.topBullet) != null)
        {
            state.topBullet.bullet.pos.x = state.pos.x;
            state.topBullet.bullet.pos.y = state.pos.y;
            if (state.setTopBulletDirection)
                state.topBullet.bullet.deg = state.deg;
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
                state.topBullet.bullet.deg = td;
            }
        }
    }

    public void collide_2(OdeActor actor, Collision flags)
    {
        flags.feedback = false;
        flags.hit = flags.feedback;
        if (!(exists))
            return;
        // TODO(tcs): a question about the kind of a class: a union, an enum of kinds or a method of an interface
        Enemy ce = ((actor is Enemy ? (Enemy)actor : null));
        if ((ce) != null)
            if (ce == state.prevJointedEnemy || ce == state.nextJointedEnemy)
                return;
        // TODO(tcs): a question about the kind of a class: a union, an enum of kinds or a method of an interface
        if ((((actor is SimpleBullet ? (SimpleBullet)actor : null))) != null)
            return;
        flags.hit = true;
        flags.feedback = true;
        spec.collide_3(this, state, actor);
    }

    public void checkFeedbackForce()
    {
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
                p.set_8_Vector3_Single_Single_Single_Single_Single_Single_Int32(cj.pos, -GameMath.sin(d) * v, GameMath.cos(d) * v, 0.3f + rand.nextFloat(0.3f), 0.3f, 0.3f + rand.nextFloat(0.3f), 0.4f + rand.nextFloat(0.4f), 30 + rand.nextInt(10));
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
        gameManager.addScore_1(sc * ship.getMultiplier());
        NumIndicator ni = numIndicators.getInstance();
        if (!((ni) != null))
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

        ni.set_8_Int32_Int32_Single_Single_Single_Single_Single_Int32(sc, ship.getMultiplier(), state.pos.x, state.pos.y, vx * 0.3f, vy * 0.3f, sz);
    }

    public void addConnectedParticles_3_Single_Single_Boolean(float deg, float speed = 1, bool rot = true)
    {
        List<ConnectedParticle> cps = connectedParticles.getMultipleInstances(9);
        if (!((cps) != null))
            return;
        float d = deg - Math.PI / 8;
        ConnectedParticle pcp = null;
        int c = 60 + rand.nextInt(60);
        foreach (var cp in cps)
        {
            cp.set_12(state.pos.x, state.pos.y, state.pos.z, d, (0.2f + rand.nextSignedFloat(0.08f)) * speed, 0.75f + rand.nextFloat(0.25f), 0.25f + rand.nextFloat(0.75f), 0, c, 1, pcp, true);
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

    public void drawShadow_0(List<float> model, List<float> tint, Blend? blend, string key)
    {
        spec.drawShadow_1(model, tint, blend, $"{key}-drawShadow_1-1", state.linePoint);
    }

    public void draw(List<float> model, List<float> tint, Blend? blend, string key, Mesh target = null)
    {
        state.linePoint.draw(model, tint, blend, $"{key}-draw-1");
        spec.drawSubShape(model, tint, blend, $"{key}-drawSubShape-1", state);
    }

    public EnemyState getState_0()
    {
        return state;
    }

    public bool isCentipedeHead()
    {
        // TODO(tcs): a question about the kind of a class: a union, an enum of kinds or a method of an interface
        if ((((spec is CentHead ? (CentHead)spec : null))) != null)
            return true;
        else
            return false;
    }

    public bool isBlock()
    {
        // TODO(tcs): a question about the kind of a class: a union, an enum of kinds or a method of an interface
        if ((((spec is Block ? (Block)spec : null))) != null)
            return true;
        else
            return false;
    }

    public void slowdown()
    {
        state.slowdown();
    }

    public void clearContactJoint()
    {
        ode.clearContactJoint();
    }
}

class EnemyPool
{
    public required OdeActorPool<Enemy> pool;
    public required List<Enemy> actor;
    // TODO(tcs): this is no TinyC#: type object
    public static EnemyPool Make(int n, List<object> args)
    {
        var itsPool = OdeActorPool<Enemy>.Make(n, args, () => Enemy.Make());
        return new EnemyPool { pool = itsPool, actor = itsPool.actor };
    }

    public void drawShadow_0(List<float> model, List<float> tint, Blend? blend, string key)
    {
        blend = GlBlend.SrcAlphaOneMinusSrcAlpha;
        foreach (var e in actor)
            if (e.exists)
                e.drawShadow_0(model, tint, blend, $"{key}-drawShadow_0-1-{e.meshKey}");
        blend = GlBlend.SrcAlphaOne;
    }

    public void drawSpectrum(List<float> model, List<float> tint, Blend? blend, string key)
    {
        foreach (var e in actor)
            if (e.exists)
                e.drawSpectrum(model, tint, blend, $"{key}-drawSpectrum-1-{e.meshKey}");
    }

    public bool exists()
    {
        foreach (var e in actor)
            if (e.exists)
                return true;
        return false;
    }

    public int countCentipedes()
    {
        int c = 0;
        foreach (var e in actor)
            if (e.exists && e.isCentipedeHead())
                c++;
        return c;
    }

    public int countBlocks()
    {
        int c = 0;
        foreach (var e in actor)
            if (e.exists && e.isBlock())
                c++;
        return c;
    }

    public void slowdown()
    {
        foreach (var e in actor)
            if (e.exists)
                e.slowdown();
    }

    public Enemy getInstance()
    {
        return pool.getInstance();
    }

    public List<Enemy> getMultipleInstances(int n)
    {
        return pool.getMultipleInstances(n);
    }

    public void move_0()
    {
        pool.move_0();
    }

    public void draw(List<float> model, List<float> tint, Blend? blend, string key, Mesh target = null)
    {
        pool.draw(model, tint, blend, key, target);
    }

    public void clear()
    {
        pool.clear();
    }

    public void init_1_World(World world)
    {
        pool.init_1_World(world);
    }

    public void clearContactJoint()
    {
        pool.clearContactJoint();
    }

    public void checkFeedbackForce()
    {
        pool.checkFeedbackForce();
    }
}

class EnemyState
{
    public required Vector3 pos;
    public float deg = 0;
    public List<float> rot = McdArrays.Make<float>(16, () => 0);
    public List<float> linearVel = McdArrays.Make<float>(3, () => 0);
    public List<float> angularVel = McdArrays.Make<float>(3, () => 0);
    public required Vector3 sizeScale;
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
    // TODO(tcs): give jointedEnemies a value
    public List<Enemy> jointedEnemies;
    // TODO(tcs): give prevJointedEnemy a value
    public Enemy prevJointedEnemy;
    // TODO(tcs): give nextJointedEnemy a value
    public Enemy nextJointedEnemy;
    // TODO(tcs): give joints a value
    public List<OdeHandle> joints;
    public required Barrage barrage;
    // TODO(tcs): give topBullet a value
    public BulletActor topBullet;
    public bool setTopBulletDirection = false;
    public bool setPlumbDirection = false;
    public required LinePoint linePoint;
    public const int MAX_LINE_POINT_NUM = 24;
    public required Field field;
    // TODO(tcs): this is no TinyC#: type object
    public static EnemyState Make(List<object> args)
    {
        var itsField = (Field)args[0];
        var enemyState = new EnemyState
        {
            field = itsField,
            pos = new Vector3 { },
            sizeScale = new Vector3 { },
            linePoint = LinePoint.Make(itsField, MAX_LINE_POINT_NUM),
            barrage = new Barrage { },
        };
        enemyState.clearState();
        return enemyState;
    }

    public void clearState()
    {
        pos.z = 0;
        pos.y = pos.z;
        pos.x = pos.y;
        deg = 0;
        for (int i_0 = 0; i_0 < 16; i_0++)
            rot[i_0] = 0;
        rot[15] = 1;
        rot[10] = rot[15];
        rot[5] = rot[10];
        rot[0] = rot[5];
        for (int i_1 = 0; i_1 < 3; i_1++)
        {
            angularVel[i_1] = 0;
            linearVel[i_1] = angularVel[i_1];
        }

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
        jointedEnemies = null;
        nextJointedEnemy = null;
        prevJointedEnemy = nextJointedEnemy;
        joints = null;
        barrage.clear();
        topBullet = null;
        setTopBulletDirection = false;
        setPlumbDirection = false;
        linePoint.init_0();
    }

    public void clear()
    {
        clearState();
    }

    public void removeAllJoints()
    {
        if ((joints) != null)
            foreach (var j in joints)
                McdPhysics.JointDestroy(j);
        joints = null;
    }

    public void slowdown()
    {
        forwardForceScale *= 0.5f;
        if ((topBullet) != null)
            topBullet.slowdown();
    }
}

interface EnemySpec
{
    public void initState(Enemy enemy, EnemyState state);
    public bool move_2(Enemy enemy, EnemyState state);
    public void destroyed_2(Enemy enemy, EnemyState state);
    public void collide_3(Enemy enemy, EnemyState state, OdeActor actor);
    public void recordLinePoints_2(EnemyState state, LinePoint lp);
    public void drawShadow_1(List<float> model, List<float> tint, Blend? blend, string key, LinePoint lp);
    public void drawSubShape(List<float> model, List<float> tint, Blend? blend, string key, EnemyState state);
    public bool rotate2d();
    public bool collideBullet();
    public float colorR();
    public float colorG();
    public float colorB();
}

static class EnemySpecBase
{
    public static Rand rand = new Rand { };
    public static void setRandSeed(int seed)
    {
        rand.setSeed(seed);
    }

    public static void initState(ShapeGroup shape, World world, Enemy enemy, EnemyState state)
    {
        shape.setMass_3(enemy, state.sizeScale, state.massScale);
        shape.setGeom(enemy, world.space, state.sizeScale);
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

interface JointedEnemySpec
{
    public Enemy setJointedEnemies_5(EnemyPool enemies, float x, float y, float z, float deg);
}
