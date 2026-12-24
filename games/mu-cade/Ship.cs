// Copyright 2006 Kenta Cho. Some rights reserved.
using Lub;

class Ship : BulletTarget
{
    public OdeBody ode = new OdeBody { };
    public const int RESTART_CNT_CONST = 72;
    public const int FIRE_INTERVAL_CONST = 2;
    public const int FIRE_INTERVAL_MAX = 4;
    public const int SHOT_MAX_NUM = 15;
    public const int ENHANCED_SHOT_MAX_NUM = 24;
    public const int TAIL_MAX_NUM = 63;
    public const float SLIDE_FORCE_BASE = 10;
    public const float ANGULAR_FORCE_BASE = 10;
    public const float SIZE = 1.0f;
    public const float MASS = 3;
    public const float TURN_RATIO_BASE = 0.2f;
    public const float TURN_CHANGE_RATIO = 0.5f;
    public const float FIX_CHANGE_RATIO = 0.2f;
    public const float SLOW_VELOCITY_RATIO = 0.01f;
    public const float SLOW_ANGULAR_RATIO = 0.1f;
    public static Rand rand = new Rand { };
    public EnhancedShotPool enhancedShots = new EnhancedShotPool { };
    public Vector3 _pos = new Vector3 { };
    public Vector trgPos = new Vector { };
    public Vector slideVel = new Vector { };
    public ShotPool shots = new ShotPool { };
    public float deg = 0;
    public float trgDeg = 0;
    public List<float> rot = Lists.Repeat(0f, 16);
    public int restartCnt = 0;
    public int fireCnt = 0;
    public float fireInterval = 0;
    public List<ShipTail> tails = [];
    public int tailNum = 0;
    public int enhancedShotCnt = 0;
    public ShapeGroup shape = new ShapeGroup
    {
        shapes = [new Triangle { mass = MASS, pos = new Vector3 { }, size = new Vector3 { x = SIZE * 0.5f, y = SIZE, z = 1 } }],
    };
    public LinePoint linePoint = new LinePoint { };
    public CenterShape subShape = new CenterShape { };
    public bool aPressed = false;
    public bool bPressed = false;
    public bool gsaPressed = false;
    public int bulletDisapCnt = 0;
    public int restartBulletDisapCnt = 0;
    public int titleCnt = 0;
    public bool _replayMode = false;
    public static void setRandSeed(int seed)
    {
        rand.setSeed(seed);
    }

    public void init()
    {
        shots.init_1(SHOT_MAX_NUM);
        enhancedShots.init_1(ENHANCED_SHOT_MAX_NUM);
        linePoint = LinePoint.Make();
        linePoint.setSpectrumParams(0, 1.0f, 0, 1.0f);
        for (int i = 0; i < TAIL_MAX_NUM; i++)
            tails.Add(ShipTail.Make());
    }

    public void initMassAndGeom()
    {
        ode.create(this);
        shape.setMass_3(this);
        shape.setGeom(this, Game.manager.world.space);
    }

    public void start_0()
    {
        initMassAndGeom();
        restart();
        _pos.z = 2;
        Ode.BodyPosition(ode._bodyId, _pos.x, _pos.y, _pos.z);
        restartCnt = 0;
        bulletDisapCnt = 0;
        restartBulletDisapCnt = bulletDisapCnt;
        titleCnt = 0;
        bPressed = true;
        aPressed = bPressed;
    }

    public void restart()
    {
        fireCnt = 99999;
        fireInterval = 99999;
        tailNum = 0;
        enhancedShotCnt = 0;
        bulletDisapCnt = 200;
        restartBulletDisapCnt = bulletDisapCnt + 1;
        trgDeg = 0;
        trgPos.y = 0;
        trgPos.x = trgPos.y;
        slideVel.y = 0;
        slideVel.x = slideVel.y;
        ode.reset();
        _pos.x = 0;
        _pos.y = 0;
        _pos.z = 5;
        deg = 0;
        Ode.BodyPosition(ode._bodyId, _pos.x, _pos.y, _pos.z);
        ode.setDeg(deg);
    }

    public void clear()
    {
        shots.clear();
        enhancedShots.clear();
        removeAllTailsWithoutParticles();
        remove_0();
    }

    public void move_0()
    {
        var field = Game.manager.field;
        var gameManager = Game.manager;
        var bullets = Game.manager.bullets;
        var pad = Game.manager.pad;
        if ((_replayMode ? pad.replay() : pad.getState_1()) is not { } input)
        {
            gameManager.restartTitle();
            return;
        }

        if (gameManager.isGameOver_0())
        {
            if ((input.button & TwinStickPadStateButton.A) != 0)
            {
                if (!(aPressed))
                    gameManager.backToTitle();
                aPressed = true;
            }
            else
            {
                aPressed = false;
            }

            return;
        }

        restartCnt--;
        if (restartCnt > 0)
            return;
        if (restartCnt == 0)
            restart();
        restartBulletDisapCnt--;
        var p = Ode.GetPosition(ode._bodyId);
        _pos.x = p.X;
        _pos.y = p.Y;
        _pos.z = p.Z;
        if ((input.button & TwinStickPadStateButton.B) != 0)
        {
            if (tailNum > 0 && !(bPressed))
            {
                ode.slowLinearVel(SLOW_VELOCITY_RATIO * 10);
                bulletDisapCnt = getMultiplier() * 5;
                enhancedShotCnt = bulletDisapCnt;
                restartBulletDisapCnt = 0;
                removeAllTails();
                SoundManager.playSe("breaktail.wav");
            }

            bPressed = true;
        }
        else
        {
            bPressed = false;
        }

        if (_pos.z < -1)
            input.clear();
        slideVel.x = input.left.x;
        slideVel.y = input.left.y;
        if (slideVel.vctSize() > 1)
            slideVel.div(slideVel.vctSize());
        slideVel.mul(SLIDE_FORCE_BASE);
        ode.addForce(slideVel.x, slideVel.y);
        deg = ode.getDeg();
        ode.getRot(rot);
        deg = GameMath.normalizeDeg(deg);
        float ad = 0;
        bool adjustDeg = false;
        if (((input.button & TwinStickPadStateButton.A)) != 0 || (input.right.x != 0 || input.right.y != 0))
        {
            fireInterval = FIRE_INTERVAL_CONST;
            if (!(aPressed))
            {
                fireCnt = 0;
                aPressed = true;
                trgDeg = deg;
            }

            if (input.right.x != 0 || input.right.y != 0)
                trgDeg = GameMath.atan2(-input.right.x, input.right.y);
            ad = trgDeg;
            adjustDeg = true;
        }
        else
        {
            aPressed = false;
            fireInterval *= 1.033f;
            if (fireInterval > FIRE_INTERVAL_MAX)
                fireInterval = 99999;
            if (slideVel.x != 0 || slideVel.y != 0)
            {
                ad = GameMath.atan2(-slideVel.x, slideVel.y);
                ad = GameMath.normalizeDeg(ad);
                adjustDeg = true;
            }
        }

        if (adjustDeg)
        {
            ad -= deg;
            ad = GameMath.normalizeDeg(ad);
            float sf = GameMath.fabs(ad) * 2;
            if (sf > 1)
                sf = 1;
            if (ad > 0.001f)
                ode.addRelForceAtRelPos(0, SIZE * 0.5f, 0, ANGULAR_FORCE_BASE * sf, 0, 0);
            else if (ad < -0.001f)
                ode.addRelForceAtRelPos(0, SIZE * 0.5f, 0, -ANGULAR_FORCE_BASE * sf, 0, 0);
            deg += ad * 0.05f;
        }

        if (field.checkInField_1_Vector3(_pos))
        {
            ode.setDeg(deg);
            _ = linePoint.enableSpectrumColor(true);
        }
        else
        {
            _ = linePoint.enableSpectrumColor(false);
        }

        ode.addForce(0, 0, -Field.GRAVITY);
        ode.slowLinearVel(SLOW_VELOCITY_RATIO);
        ode.slowAngularVel(SLOW_ANGULAR_RATIO);
        if (_pos.z < -10)
            destroyed_0();
        if (fireCnt <= 0)
        {
            if (GameMath.fabs(_pos.z) < 1)
                fireShot(deg);
            fireCnt = GameMath.integer(fireInterval);
        }

        fireCnt--;
        shots.move_0();
        enhancedShots.move_0();
        for (int i = 0; i < tailNum; i++)
            tails[i].move_0();
        if (tailNum <= 0)
            TailParticle.setTarget(_pos, deg);
        else
            tails[tailNum - 1].setTailParticleTarget();
        recordLinePoints_0();
        if (bulletDisapCnt > 0)
        {
            bulletDisapCnt--;
            _ = bullets.collapseIntoParticle();
        }

        if (enhancedShotCnt > 0)
            enhancedShotCnt--;
    }

    public void fireShot(float deg)
    {
        if (enhancedShotCnt > 0)
        {
            if (enhancedShots.getInstance() is not { } es)
                return;
            es.setUp(_pos, deg);
            SoundManager.playSe("enhancedshot.wav");
        }
        else
        {
            if (shots.getInstance() is not { } s)
                return;
            s.setUp(_pos, deg);
            SoundManager.playSe("shot.wav");
        }
    }

    public void addTail_1(float size)
    {
        var field = Game.manager.field;
        if (restartCnt > 0 || !(field.checkInField_1_Vector3(_pos)))
            return;
        if (tailNum <= 0)
        {
            float id = (SIZE + size) * ShipTail.TAIL_INTERVAL;
            tails[0].setUp(_pos.x + GameMath.sin(deg) * id, _pos.y - GameMath.cos(deg) * id, _pos.z, deg, size, ode._bodyId);
            tailNum++;
            SoundManager.playSe("addtail.wav");
        }
        else if (tailNum < TAIL_MAX_NUM)
        {
            if (tails[tailNum - 1].addTail_2(tails[tailNum], size))
            {
                tailNum++;
                SoundManager.playSe("addtail.wav");
            }
        }
    }

    public void collide_2(OdeActor actor, Collision flags)
    {
        flags.feedback = false;
        flags.hit = false;
        if (actor is Wall)
            flags.hit = true;
    }

    public void destroyed_0()
    {
        var gameManager = Game.manager;
        var particles = Game.manager.particles;
        if (restartCnt > 0)
            return;
        gameManager.shipDestroyed();
        for (int i_0 = 0; i_0 < 16; i_0++)
            addConnectedParticles_3_Vector3_Single_Single(_pos, rand.nextSignedFloat(Math.PI), 0.25f + rand.nextFloat(3));
        for (int i_1 = 0; i_1 < 64; i_1++)
        {
            Particle p = particles.getInstanceForced();
            float d = rand.nextSignedFloat(Math.PI);
            float v = 0.1f + rand.nextFloat(0.3f);
            p.setAt3(_pos, -GameMath.sin(d) * v, GameMath.cos(d) * v, 0.4f + rand.nextFloat(0.4f), 0.25f + rand.nextFloat(0.25f), 0.75f + rand.nextFloat(0.25f), 0.25f + rand.nextFloat(0.25f));
        }

        removeAllTails();
        restartCnt = RESTART_CNT_CONST;
        SoundManager.playSe("shipdestroyed.wav");
    }

    public void removeAllTails()
    {
        for (int i = 0; i < tailNum; i++)
            tails[i].remove_0();
        tailNum = 0;
    }

    public void removeAllTailsWithoutParticles()
    {
        for (int i = 0; i < tailNum; i++)
            tails[i].removeWithoutParticles();
        tailNum = 0;
    }

    public void moveInTitle()
    {
        var field = Game.manager.field;
        titleCnt++;
        float tcr = (float)(titleCnt % 600) / 600;
        if (tcr < 0.3f)
        {
            _pos.x = (tcr - 0.15f) / 0.15f * field.size().x;
            _pos.y = -field.size().y;
        }
        else if (tcr < 0.5f)
        {
            _pos.x = field.size().x;
            _pos.y = (tcr - 0.4f) / 0.1f * field.size().y;
        }
        else if (tcr < 0.8f)
        {
            _pos.x = -(tcr - 0.65f) / 0.15f * field.size().x;
            _pos.y = field.size().y;
        }
        else
        {
            _pos.x = -field.size().x;
            _pos.y = -(tcr - 0.9f) / 0.1f * field.size().y;
        }

        _pos.z = 5;
        Ode.BodyPosition(ode._bodyId, _pos.x, _pos.y, _pos.z);
        TailParticle.setTarget(_pos, deg);
        restartCnt = RESTART_CNT_CONST;
    }

    public void addConnectedParticles_3_Vector3_Single_Single(Vector3 p, float deg, float speed = 1)
    {
        var connectedParticles = Game.manager.connectedParticles;
        if (connectedParticles.getMultipleInstances(9) is not { } cps)
            return;
        float d = deg - Math.PI / 8;
        ConnectedParticle? pcp = null;
        int c = 60 + rand.nextInt(120);
        foreach (var cp in cps)
        {
            cp.setUp(p.x, p.y, p.z, d, (0.2f + rand.nextSignedFloat(0.08f)) * speed, 0.25f + rand.nextFloat(0.25f), 0.75f + rand.nextFloat(0.25f), 0.25f + rand.nextFloat(0.25f), c, rand.nextFloat(2), pcp, true);
            d += Math.PI / 4 / 8 + rand.nextSignedFloat(Math.PI / 4 / 8 / 4);
            pcp = cp;
        }
    }

    public int getMultiplier()
    {
        return tailNum + 1;
    }

    public bool inRestartBulletDisap()
    {
        return (restartBulletDisapCnt > 0);
    }

    public void recordLinePoints_0()
    {
        List<float> model = Transform.Identity();
        List<float> parent1 = model;
        model = Transform.Translate(model, _pos.x, _pos.y, _pos.z);
        model = Transform.Multiply(model, rot);
        linePoint.beginRecord(model);
        shape.recordLinePoints_1(linePoint);
        linePoint.endRecord();
        model = parent1;
    }

    public void draw(List<float> model, List<float> tint, Blend? blend, string key)
    {
        shots.draw(model, tint, blend, $"{key}-draw-1");
        enhancedShots.draw(model, tint, blend, $"{key}-draw-2");
        if (restartCnt > 0)
            return;
        for (int i = 0; i < tailNum; i++)
            tails[i].draw(model, tint, blend, $"{key}-draw-3-{i}");
        linePoint.drawSpectrum(model, tint, blend, $"{key}-drawSpectrum-1");
        shape.drawShadow_1(model, GlBlend.SrcAlphaOneMinusSrcAlpha, $"{key}-drawShadow_1-1", linePoint);
        linePoint.draw(model, tint, blend, $"{key}-draw-4");
        List<float> parent1 = model;
        model = Transform.Translate(model, _pos.x, _pos.y, _pos.z);
        model = Transform.Multiply(model, rot);
        subShape.draw(model, tint, blend);
        model = parent1;
    }

    public void drawLeft(List<float> model, List<float> tint, Blend? blend, string key, float x, float y)
    {
        List<float> view = model;
        model = Transform.Identity();
        List<float> parent1 = model;
        model = Transform.Translate(model, x, y, 0);
        model = Transform.Scale(model, 15, 15, 15);
        model = Transform.Rotate(model, 180, 0, 0, 1);
        linePoint.beginRecord(model);
        shape.recordLinePoints_1(linePoint);
        linePoint.endRecord();
        model = parent1;
        model = view;
        shape.drawShadow_1(model, GlBlend.SrcAlphaOneMinusSrcAlpha, $"{key}-drawShadow_1-1", linePoint);
        linePoint.draw(model, tint, blend, $"{key}-draw-1");
        List<float> parent2 = model;
        model = Transform.Translate(model, x, y, 0);
        model = Transform.Scale(model, 15, 15, 15);
        model = Transform.Rotate(model, 180, 0, 0, 1);
        subShape.draw(model, tint, blend);
        model = parent2;
    }

    public Vector3 pos()
    {
        return _pos;
    }

    public Vector getTargetPos()
    {
        trgPos.x = _pos.x;
        trgPos.y = _pos.y;
        return trgPos;
    }

    public bool replayMode_1(bool v)
    {
        _replayMode = v;
        return _replayMode;
    }

    public bool replayMode_0()
    {
        return _replayMode;
    }

    public void remove_0()
    {
        ode.remove_0();
    }
}

class ShipTail
{
    public OdeBody ode = new OdeBody { };
    public const float WIDTH = 0.25f;
    public const float COLOR_R = 0.1f;
    public const float COLOR_G = 0.4f;
    public const float COLOR_B = 0.2f;
    public const float TAIL_INTERVAL = 0.57f;
    public const float SIZE_CONST = 1.0f;
    public const float MASS = 0.1f;
    public static Rand rand = new Rand { };
    public Vector3 _pos = new Vector3 { };
    public float deg = 0;
    public List<float> rot = Lists.Repeat(0f, 16);
    public Vector3 size = new Vector3 { };
    public required Square shape;
    public required LinePoint linePoint;
    public OdeHandle joint = OdeHandle.None;
    public static void setRandSeed(int seed)
    {
        rand.setSeed(seed);
    }

    public static ShipTail Make()
    {
        var tail = new ShipTail
        {
            shape = Square.Make(MASS, 0, 0, SIZE_CONST * WIDTH, SIZE_CONST),
            linePoint = LinePoint.Make(),
        };
        tail.linePoint.setSpectrumParams(COLOR_R, COLOR_G, COLOR_B, 0.6f);
        _ = tail.linePoint.alpha(0.5f);
        return tail;
    }

    public void initMassAndGeom()
    {
        ode.create(this);
        Ode.BodyMass(ode._bodyId, shape.addMass(OdeMass.Zero, size, 1));
        shape.addGeom_3(this, Game.manager.world.space, size);
    }

    public void setUp(float x, float y, float z, float deg, float sz, OdeHandle jointedBodyId)
    {
        size.y = sz;
        size.x = size.y;
        size.z = 1;
        initMassAndGeom();
        _pos.x = x;
        _pos.y = y;
        _pos.z = z;
        Ode.BodyPosition(ode._bodyId, _pos.x, _pos.y, _pos.z);
        this.deg = deg;
        ode.setDeg(deg);
        joint = Ode.Hinge(World.world);
        Ode.HingeLimit(joint, 0, -1);
        Ode.HingeLimit(joint, 1, 1);
        Ode.JointAttach(joint, ode._bodyId, jointedBodyId);
        Ode.HingeAnchor(joint, x - GameMath.sin(deg) * SIZE_CONST / 2, y + GameMath.cos(deg) * SIZE_CONST / 2, 0);
        Ode.HingeAxis(joint, 0, 0, 1);
        linePoint.init_0();
    }

    public void move_0()
    {
        var field = Game.manager.field;
        var p = Ode.GetPosition(ode._bodyId);
        _pos.x = p.X;
        _pos.y = p.Y;
        _pos.z = p.Z;
        deg = ode.getDeg();
        ode.getRot(rot);
        ode.addForce(0, 0, -Field.GRAVITY * 0.1f);
        if (field.checkInField_1_Vector3(_pos))
        {
            ode.setDeg(deg);
            _ = linePoint.enableSpectrumColor(true);
        }
        else
        {
            _ = linePoint.enableSpectrumColor(false);
        }

        recordLinePoints_0();
    }

    public void remove_0()
    {
        var ship = Game.manager.ship;
        Ode.JointDestroy(joint);
        ode.remove_0();
        ship.addConnectedParticles_3_Vector3_Single_Single(_pos, deg + Math.PI / 2);
        ship.addConnectedParticles_3_Vector3_Single_Single(_pos, deg - Math.PI / 2);
    }

    public void removeWithoutParticles()
    {
        Ode.JointDestroy(joint);
        ode.remove_0();
    }

    public void collide_2(OdeActor actor, Collision flags)
    {
        flags.feedback = false;
        flags.hit = false;
        if (actor is Wall or ShipTail or Ship)
            flags.hit = true;
    }

    public void setTailParticleTarget()
    {
        TailParticle.setTarget(_pos, deg);
    }

    public bool addTail_2(ShipTail tail, float sz)
    {
        if (GameMath.fabs(_pos.z) >= 1)
            return false;
        float id = (size.x + sz) * TAIL_INTERVAL;
        tail.setUp(_pos.x + GameMath.sin(deg) * id, _pos.y - GameMath.cos(deg) * id, _pos.z, deg, sz, ode._bodyId);
        return true;
    }

    public void recordLinePoints_0()
    {
        List<float> model = Transform.Identity();
        List<float> parent1 = model;
        model = Transform.Translate(model, _pos.x, _pos.y, _pos.z);
        model = Transform.Multiply(model, rot);
        model = Transform.Scale(model, size.x, size.y, size.z);
        linePoint.beginRecord(model);
        shape.recordLinePoints_1(linePoint);
        linePoint.endRecord();
        model = parent1;
    }

    public void draw(List<float> model, List<float> tint, Blend? blend, string key)
    {
        linePoint.drawSpectrum(model, tint, blend, $"{key}-drawSpectrum-1");
        shape.drawShadow_1(model, GlBlend.SrcAlphaOneMinusSrcAlpha, $"{key}-drawShadow_1-1", linePoint);
        linePoint.draw(model, tint, blend, $"{key}-draw-1");
    }

    public Vector3 pos()
    {
        return _pos;
    }
}
