// Copyright 2006 Kenta Cho. Some rights reserved.
using Lub;

class Shot
{
    public required string meshKey;
    public OdeBody ode = new OdeBody { };
    public Vector pos = new Vector { };
    public int cnt = 0;
    public int removeCnt = 0;
    public float _deg = 0;
    public required ShapeGroup shape;
    public required LinePoint linePoint;
    public static Shot Make()
    {
        var shot = new Shot
        {
            meshKey = ActorMesh.nextKey(),
            shape = new ShapeGroup { shapes = [Square.Make(MASS, 0, 0, SIZE * 0.2f, SIZE)] },
            linePoint = LinePoint.Make(),
        };
        shot.linePoint.setSpectrumParams(0.2f, 0.4f, 0, 0.8f);
        _ = shot.linePoint.alpha(0.5f);
        return shot;
    }

    public void setUp(Vector3 p, float d)
    {
        ode.create(this);
        pos.x = p.x - GameMath.sin(d) * 0.5f;
        pos.y = p.y + GameMath.cos(d) * 0.5f;
        Ode.BodyPosition(ode._bodyId, pos.x, pos.y, 0);
        _deg = d;
        ode.setDeg(d);
        shape.setMass_3(this);
        shape.setGeom(this, OdeHandle.None);
        ode.addForce(-GameMath.sin(d) * FORCE, GameMath.cos(d) * FORCE);
        cnt = 0;
        removeCnt = 0;
        linePoint.init_0();
    }

    public void move_0()
    {
        var field = Game.manager.field;
        cnt++;
        var p = Ode.GetPosition(ode._bodyId);
        pos.x = p.X;
        pos.y = p.Y;
        Ode.BodyPosition(ode._bodyId, pos.x, pos.y, 0);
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
        var particles = Game.manager.particles;
        flags.feedback = false;
        flags.hit = false;
        if (actor is Enemy)
        {
            if (removeCnt <= 0)
            {
                removeCnt = 1;
                for (int i = 0; i < 3; i++)
                {
                    Particle p = particles.getInstanceForced();
                    float d = deg() + Math.PI + rand.nextSignedFloat(0.4f);
                    float v = 0.2f + rand.nextFloat(0.2f);
                    p.setAt(pos, -GameMath.sin(d) * v, GameMath.cos(d) * v, 0.15f + rand.nextFloat(0.15f), 0.5f, 1, 0);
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

    public void draw(List<float> model, List<float> tint, Blend? blend, string key)
    {
        if (removeCnt > 0)
            return;
        linePoint.drawSpectrum(model, tint, blend, $"{key}-drawSpectrum-1");
        shape.drawShadow_1(model, GlBlend.SrcAlphaOneMinusSrcAlpha, $"{key}-drawShadow_1-1", linePoint);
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
    public static void setRandSeed(int seed)
    {
        rand.setSeed(seed);
    }

    public void remove_0()
    {
        ode.remove_0();
    }
}

class ShotPool
{
    public ActorPool<Shot> pool = new ActorPool<Shot> { };

    public void init_1(int n)
    {
        pool.fill(n, () => Shot.Make());
    }

    public Shot? getInstance()
    {
        return pool.getInstance(a => a.ode.exists) is { } i ? pool.actor[i] : null;
    }

    public void move_0()
    {
        foreach (var a in pool.actor)
            if (a.ode.exists)
                a.move_0();
    }

    public void draw(List<float> model, List<float> tint, Blend? blend, string key)
    {
        foreach (var a in pool.actor)
            if (a.ode.exists)
                a.draw(model, tint, blend, $"{key}-{a.meshKey}");
    }

    public void clear()
    {
        foreach (var a in pool.actor)
            if (a.ode.exists)
                a.remove_0();
        pool.rewind();
    }
}

class EnhancedShot
{
    public required string meshKey;
    public OdeBody ode = new OdeBody { };
    public Vector pos = new Vector { };
    public int cnt = 0;
    public int removeCnt = 0;
    public float _deg = 0;
    public required ShapeGroup shape;
    public required LinePoint linePoint;
    public static EnhancedShot Make()
    {
        var shot = new EnhancedShot
        {
            meshKey = ActorMesh.nextKey(),
            shape = new ShapeGroup { shapes = [Triangle.Make(MASS, 0, 0, SIZE * 0.33f, SIZE)] },
            linePoint = LinePoint.Make(),
        };
        shot.linePoint.setSpectrumParams(0.9f, 0.6f, 0.3f, 0.75f);
        return shot;
    }

    public void setUp(Vector3 p, float d)
    {
        ode.create(this);
        pos.x = p.x - GameMath.sin(d) * 0.5f;
        pos.y = p.y + GameMath.cos(d) * 0.5f;
        Ode.BodyPosition(ode._bodyId, pos.x, pos.y, 0);
        _deg = d;
        ode.setDeg(d);
        shape.setMass_3(this);
        shape.setGeom(this, OdeHandle.None);
        ode.addForce(-GameMath.sin(d) * FORCE, GameMath.cos(d) * FORCE);
        cnt = 0;
        removeCnt = 0;
        linePoint.init_0();
    }

    public void move_0()
    {
        var field = Game.manager.field;
        cnt++;
        var p = Ode.GetPosition(ode._bodyId);
        pos.x = p.X;
        pos.y = p.Y;
        Ode.BodyPosition(ode._bodyId, pos.x, pos.y, 0);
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
        var particles = Game.manager.particles;
        flags.feedback = false;
        flags.hit = false;
        if (actor is Enemy)
        {
            if (removeCnt <= 0)
            {
                removeCnt = 1;
                for (int i = 0; i < 3; i++)
                {
                    Particle p = particles.getInstanceForced();
                    float d = deg() + Math.PI + rand.nextSignedFloat(0.4f);
                    float v = 0.2f + rand.nextFloat(0.2f);
                    p.setAt(pos, -GameMath.sin(d) * v, GameMath.cos(d) * v, 0.15f + rand.nextFloat(0.15f), 0.5f, 1, 0);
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

    public void draw(List<float> model, List<float> tint, Blend? blend, string key)
    {
        if (removeCnt > 0)
            return;
        linePoint.drawSpectrum(model, tint, blend, $"{key}-drawSpectrum-1");
        shape.drawShadow_1(model, GlBlend.SrcAlphaOneMinusSrcAlpha, $"{key}-drawShadow_1-1", linePoint);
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
    public static void setRandSeed(int seed)
    {
        rand.setSeed(seed);
    }

    public void remove_0()
    {
        ode.remove_0();
    }
}

class EnhancedShotPool
{
    public ActorPool<EnhancedShot> pool = new ActorPool<EnhancedShot> { };

    public void init_1(int n)
    {
        pool.fill(n, () => EnhancedShot.Make());
    }

    public EnhancedShot? getInstance()
    {
        return pool.getInstance(a => a.ode.exists) is { } i ? pool.actor[i] : null;
    }

    public void move_0()
    {
        foreach (var a in pool.actor)
            if (a.ode.exists)
                a.move_0();
    }

    public void draw(List<float> model, List<float> tint, Blend? blend, string key)
    {
        foreach (var a in pool.actor)
            if (a.ode.exists)
                a.draw(model, tint, blend, $"{key}-{a.meshKey}");
    }

    public void clear()
    {
        foreach (var a in pool.actor)
            if (a.ode.exists)
                a.remove_0();
        pool.rewind();
    }
}
