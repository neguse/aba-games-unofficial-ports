// Copyright 2006 Kenta Cho. Some rights reserved.
using Lub;

class Shot:  OdeActor
{
    public required string meshKey;
    public bool exists = false;
    // TODO(tcs): give ode a value
    public OdeBody ode;
    // TODO(tcs): give field a value
    public Field field;
    // TODO(tcs): give particles a value
    public ParticlePool particles;
    public Vector pos = new Vector { };
    public int cnt = 0;
    public int removeCnt = 0;
    public float _deg = 0;
    // TODO(tcs): give shape a value
    public ShapeGroup shape;
    // TODO(tcs): give linePoint a value
    public LinePoint linePoint;
    public static Shot Make()
    {
        var shot = new Shot { meshKey = ActorMesh.nextKey() };
        shot.ode = new OdeBody { owner = shot };
        return shot;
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

    public void set_2(Vector3 p, float d)
    {
        ode.set_1();
        pos.x = p.x - GameMath.sin(d) * 0.5f;
        pos.y = p.y + GameMath.cos(d) * 0.5f;
        McdPhysics.BodyPosition(ode._bodyId, pos.x, pos.y, 0);
        _deg = d;
        ode.setDeg(d);
        shape.setMass_3(this);
        shape.setGeom(this, null);
        ode.addForce(-GameMath.sin(d) * FORCE, GameMath.cos(d) * FORCE);
        cnt = 0;
        removeCnt = 0;
        linePoint.init_0();
    }

    public void move_0()
    {
        cnt++;
        List<float> p = McdPhysics.BodyVector(ode._bodyId, 0);
        pos.x = p[0];
        pos.y = p[1];
        McdPhysics.BodyPosition(ode._bodyId, pos.x, pos.y, 0);
        if (removeCnt > 0)
        {
            removeCnt++;
            if (removeCnt > 5)
            {
                remove_0();
                return;
            }
        }

        if (!(field.checkInField_1_Vector(pos)))
        {
            remove_0();
            return;
        }

        recordLinePoints_0();
        ode.doCollide();
    }

    public void collide_2(OdeActor actor, Collision flags)
    {
        flags.feedback = false;
        flags.hit = flags.feedback;
        // TODO(tcs): a question about the kind of a class: a union, an enum of kinds or a method of an interface
        Enemy e = ((actor is Enemy ? (Enemy)actor : null));
        if ((e) != null)
        {
            if (removeCnt <= 0)
            {
                removeCnt = 1;
                for (int i = 0; i < 3; i++)
                {
                    Particle p = particles.getInstanceForced();
                    float d = deg() + Math.PI + rand.nextSignedFloat(0.4f);
                    float v = 0.2f + rand.nextFloat(0.2f);
                    p.set_8_Vector_Single_Single_Single_Single_Single_Single_Int32(pos, -GameMath.sin(d) * v, GameMath.cos(d) * v, 0.15f + rand.nextFloat(0.15f), 0.5f, 1, 0);
                }

                SoundManager.playSe("hit.wav");
            }

            flags.hit = true;
        }
    }

    public void recordLinePoints_0()
    {
        List<float> model = Transform.Identity();
        List<float> parent1 = model;
        model = Transform.Translate(model, pos.x, pos.y, 0);
        model = Transform.Rotate(model, _deg * 180 / Math.PI, 0, 0, 1);
        linePoint.beginRecord(model);
        shape.recordLinePoints_1(linePoint);
        linePoint.endRecord();
        model = parent1;
    }

    public void draw(List<float> model, List<float> tint, Blend? blend, string key, Mesh target = null)
    {
        if (removeCnt > 0)
            return;
        linePoint.drawSpectrum(model, tint, blend, $"{key}-drawSpectrum-1");
        blend = GlBlend.SrcAlphaOneMinusSrcAlpha;
        shape.drawShadow_1(model, tint, blend, $"{key}-drawShadow_1-1", linePoint);
        blend = GlBlend.SrcAlphaOne;
        linePoint.draw(model, tint, blend, $"{key}-draw-1");
    }

    public float deg()
    {
        return _deg;
    }

    public const float FORCE = 3000;
    public const float SIZE = 1.2f;
    public const float MASS = 20;
    public static Rand rand = new Rand { };
    public static void init_0()
    {
    }

    public static void setRandSeed(int seed)
    {
        rand.setSeed(seed);
    }

    // TODO(tcs): this is no TinyC#: type object
    public void init_1_(List<object> args)
    {
        ode.init_1_Boolean();
        field = (Field)args[0];
        particles = (ParticlePool)args[1];
        _deg = 0;
        cnt = 0;
        shape = new ShapeGroup { };
        shape.addShape(Square.Make(ode.world, MASS, 0, 0, SIZE * 0.2f, SIZE));
        linePoint = LinePoint.Make(field);
        linePoint.setSpectrumParams(0.2f, 0.4f, 0, 0.8f);
        _ = linePoint.alpha(0.5f);
    }

    public void clearContactJoint()
    {
        ode.clearContactJoint();
    }

    public void checkFeedbackForce()
    {
    }

    public void remove_0()
    {
        ode.remove_0();
    }
}

class ShotPool
{
    public required OdeActorPool<Shot> pool;
    public required List<Shot> actor;
    // TODO(tcs): this is no TinyC#: type object
    public static ShotPool Make(int n, List<object> args)
    {
        var itsPool = OdeActorPool<Shot>.Make(n, args, () => Shot.Make());
        return new ShotPool { pool = itsPool, actor = itsPool.actor };
    }

    public Shot getInstance()
    {
        return pool.getInstance();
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
}

class EnhancedShot:  OdeActor
{
    public required string meshKey;
    public bool exists = false;
    // TODO(tcs): give ode a value
    public OdeBody ode;
    // TODO(tcs): give field a value
    public Field field;
    // TODO(tcs): give particles a value
    public ParticlePool particles;
    public Vector pos = new Vector { };
    public int cnt = 0;
    public int removeCnt = 0;
    public float _deg = 0;
    // TODO(tcs): give shape a value
    public ShapeGroup shape;
    // TODO(tcs): give linePoint a value
    public LinePoint linePoint;
    public static EnhancedShot Make()
    {
        var enhancedShot = new EnhancedShot { meshKey = ActorMesh.nextKey() };
        enhancedShot.ode = new OdeBody { owner = enhancedShot };
        return enhancedShot;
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

    public void set_2(Vector3 p, float d)
    {
        ode.set_1();
        pos.x = p.x - GameMath.sin(d) * 0.5f;
        pos.y = p.y + GameMath.cos(d) * 0.5f;
        McdPhysics.BodyPosition(ode._bodyId, pos.x, pos.y, 0);
        _deg = d;
        ode.setDeg(d);
        shape.setMass_3(this);
        shape.setGeom(this, null);
        ode.addForce(-GameMath.sin(d) * FORCE, GameMath.cos(d) * FORCE);
        cnt = 0;
        removeCnt = 0;
        linePoint.init_0();
    }

    public void move_0()
    {
        cnt++;
        List<float> p = McdPhysics.BodyVector(ode._bodyId, 0);
        pos.x = p[0];
        pos.y = p[1];
        McdPhysics.BodyPosition(ode._bodyId, pos.x, pos.y, 0);
        if (removeCnt > 0)
        {
            removeCnt++;
            if (removeCnt > 5)
            {
                remove_0();
                return;
            }
        }

        if (!(field.checkInField_1_Vector(pos)))
        {
            remove_0();
            return;
        }

        recordLinePoints_0();
        ode.doCollide();
    }

    public void collide_2(OdeActor actor, Collision flags)
    {
        flags.feedback = false;
        flags.hit = flags.feedback;
        // TODO(tcs): a question about the kind of a class: a union, an enum of kinds or a method of an interface
        Enemy e = ((actor is Enemy ? (Enemy)actor : null));
        if ((e) != null)
        {
            if (removeCnt <= 0)
            {
                removeCnt = 1;
                for (int i = 0; i < 3; i++)
                {
                    Particle p = particles.getInstanceForced();
                    float d = deg() + Math.PI + rand.nextSignedFloat(0.4f);
                    float v = 0.2f + rand.nextFloat(0.2f);
                    p.set_8_Vector_Single_Single_Single_Single_Single_Single_Int32(pos, -GameMath.sin(d) * v, GameMath.cos(d) * v, 0.15f + rand.nextFloat(0.15f), 0.5f, 1, 0);
                }

                SoundManager.playSe("hit.wav");
            }

            flags.hit = true;
        }
    }

    public void recordLinePoints_0()
    {
        List<float> model = Transform.Identity();
        List<float> parent1 = model;
        model = Transform.Translate(model, pos.x, pos.y, 0);
        model = Transform.Rotate(model, _deg * 180 / Math.PI, 0, 0, 1);
        linePoint.beginRecord(model);
        shape.recordLinePoints_1(linePoint);
        linePoint.endRecord();
        model = parent1;
    }

    public void draw(List<float> model, List<float> tint, Blend? blend, string key, Mesh target = null)
    {
        if (removeCnt > 0)
            return;
        linePoint.drawSpectrum(model, tint, blend, $"{key}-drawSpectrum-1");
        blend = GlBlend.SrcAlphaOneMinusSrcAlpha;
        shape.drawShadow_1(model, tint, blend, $"{key}-drawShadow_1-1", linePoint);
        blend = GlBlend.SrcAlphaOne;
        linePoint.draw(model, tint, blend, $"{key}-draw-1");
    }

    public float deg()
    {
        return _deg;
    }

    public const float FORCE = 10000;
    public const float SIZE = 2;
    public const float MASS = 50;
    public static Rand rand = new Rand { };
    public static void init_0()
    {
    }

    public static void setRandSeed(int seed)
    {
        rand.setSeed(seed);
    }

    // TODO(tcs): this is no TinyC#: type object
    public void init_1_(List<object> args)
    {
        ode.init_1_Boolean();
        field = (Field)args[0];
        particles = (ParticlePool)args[1];
        _deg = 0;
        cnt = 0;
        shape = new ShapeGroup { };
        shape.addShape(Triangle.Make(ode.world, MASS, 0, 0, SIZE * 0.33f, SIZE));
        linePoint = LinePoint.Make(field);
        linePoint.setSpectrumParams(0.9f, 0.6f, 0.3f, 0.75f);
    }

    public void clearContactJoint()
    {
        ode.clearContactJoint();
    }

    public void checkFeedbackForce()
    {
    }

    public void remove_0()
    {
        ode.remove_0();
    }
}

class EnhancedShotPool
{
    public required OdeActorPool<EnhancedShot> pool;
    public required List<EnhancedShot> actor;
    // TODO(tcs): this is no TinyC#: type object
    public static EnhancedShotPool Make(int n, List<object> args)
    {
        var itsPool = OdeActorPool<EnhancedShot>.Make(n, args, () => EnhancedShot.Make());
        return new EnhancedShotPool { pool = itsPool, actor = itsPool.actor };
    }

    public EnhancedShot getInstance()
    {
        return pool.getInstance();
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
}
