// Copyright 2005 Kenta Cho. Some rights reserved.

class Enemy
{
    public bool exists = false;
    public required EnemySpec spec;
    public required EnemyState state;
    public void set(EnemySpec spec)
    {
        this.spec = spec;
        exists = true;
    }

    public void move()
    {
        if (!spec.move(state))
            remove();
    }

    public void checkShotHit(Vector p, Collidable shape, Shot shot)
    {
        if (state.destroyedCnt >= 0)
            return;
        if (spec.checkCollision(state, p.x, p.y, shape, shot))
        {
            shot.removeHitToEnemy(spec.isSmallEnemy());
        }
    }

    public bool checkHitShip(float x, float y, bool largeOnly = false)
    {
        return spec.checkShipCollision(state, x, y, largeOnly);
    }

    public void remove()
    {
        state.removeTurrets();
        exists = false;
    }

    public void draw(List<float> model)
    {
        spec.draw(model, state);
    }

    public Vector pos()
    {
        return state.pos;
    }

    public float size()
    {
        return spec.size;
    }

    public bool isBoss()
    {
        return spec.isBoss();
    }
}

class EnemyState
{
    public const int TURRET_GROUP_MAX = 10;
    public const int MOVING_TURRET_GROUP_MAX = 4;
    public const float MULTIPLIER_DECREASE_RATIO = 0.005f;
    public int appType = 0;
    public Vector pos = new Vector { };
    public Vector ppos = new Vector { };
    public int shield = 0;
    public float deg = 0;
    public float velDeg = 0;
    public float speed = 0;
    public float turnWay = 1;
    public float trgDeg = 0;
    public int turnCnt = 0;
    public int state = 0;
    public int cnt = 0;
    public Vector vel = new Vector { };
    public List<TurretGroup> turretGroup = [];
    public List<MovingTurretGroup> movingTurretGroup = [];
    public bool damaged = false;
    public int damagedCnt = 0;
    public int destroyedCnt = 0;
    public int explodeCnt = 0;
    public int explodeItv = 1;
    // pool の中の番号。
    public int idx = 0;
    public float multiplier = 1;
    public required EnemySpec spec;
    public static GunroarRand rand = new GunroarRand { };
    public static Vector edgePos = new Vector { };
    public static Vector explodeVel = new Vector { };
    public static Vector damagedPos = new Vector { };
    public static void setRandSeed(int seed)
    {
        rand.setSeed(seed);
    }

    public void init(int idx)
    {
        this.idx = idx;
        for (int i = 0; i < TURRET_GROUP_MAX; i++)
            turretGroup.Add(TurretGroup.Make(this, $"turret-{idx}-{i}"));
        for (int i = 0; i < MOVING_TURRET_GROUP_MAX; i++)
            movingTurretGroup.Add(MovingTurretGroup.Make(this, $"moving-turret-{idx}-{i}"));
    }

    public void setSpec(EnemySpec spec)
    {
        this.spec = spec;
        shield = spec.shield;
        for (int i = 0; i < spec.turretGroupSpec.Count; i++)
            turretGroup[i].set(spec.turretGroupSpec[i]);
        for (int i = 0; i < spec.movingTurretGroupSpec.Count; i++)
            movingTurretGroup[i].set(spec.movingTurretGroupSpec[i]);
        cnt = 0;
        damaged = false;
        damagedCnt = 0;
        destroyedCnt = -1;
        explodeCnt = 0;
        explodeItv = 1;
        multiplier = 1;
    }

    public bool setAppearancePos(GunroarRand rand, int appType = EnemyStateAppearanceType.TOP)
    {
        var field = Game.manager.field;
        this.appType = appType;
        for (int i = 0; i < 8; i++)
        {
            switch (appType)
            {
                case EnemyStateAppearanceType.TOP:
                {
                    pos.x = rand.nextSignedFloat(field.size.x);
                    pos.y = field.outerSize.y * 0.99f + spec.size;
                    if (pos.x < 0)
                    {
                        deg = Math.PI - rand.nextFloat(0.5f);
                        velDeg = deg;
                    }
                    else
                    {
                        deg = Math.PI + rand.nextFloat(0.5f);
                        velDeg = deg;
                    }

                    break;
                }

                case EnemyStateAppearanceType.SIDE:
                {
                    if (rand.nextInt(2) == 0)
                    {
                        pos.x = -field.outerSize.x * 0.99f;
                        deg = Math.PI / 2 + rand.nextFloat(0.66f);
                        velDeg = deg;
                    }
                    else
                    {
                        pos.x = field.outerSize.x * 0.99f;
                        deg = -Math.PI / 2 - rand.nextFloat(0.66f);
                        velDeg = deg;
                    }

                    pos.y = field.size.y + rand.nextFloat(field.size.y) + spec.size;
                    break;
                }

                case EnemyStateAppearanceType.CENTER:
                {
                    pos.x = 0;
                    pos.y = field.outerSize.y * 0.99f + spec.size;
                    deg = 0;
                    velDeg = 0;

                    break;
                }
                default:
                    break;
            }

            ppos.x = pos.x;
            ppos.y = pos.y;
            vel.y = 0;
            vel.x = 0;

            speed = 0;
            if ((appType == EnemyStateAppearanceType.CENTER) || checkFrontClear(true))
                return true;
        }

        return false;
    }

    public bool checkFrontClear(bool checkCurrentPos = false)
    {
        var field = Game.manager.field;
        var enemies = Game.manager.enemies;
        int si = 1;
        if (checkCurrentPos)
            si = 0;
        for (int i = si; i < 5; i++)
        {
            float cx = pos.x + Math.Sin(deg) * i * spec.size;
            float cy = pos.y + Math.Cos(deg) * i * spec.size;
            if (field.getBlock_2(cx, cy) >= 0)
                return false;
            if (enemies.checkHitShip(cx, cy, this, true) != null)
                return false;
        }

        return true;
    }

    public bool move()
    {
        ppos.x = pos.x;
        ppos.y = pos.y;
        multiplier = multiplier - (MULTIPLIER_DECREASE_RATIO);
        if (multiplier < 1)
            multiplier = 1;
        if (destroyedCnt >= 0)
        {
            destroyedCnt++;
            explodeCnt--;
            if (explodeCnt < 0)
            {
                explodeItv = explodeItv + (2);
                explodeItv = GameMath.integer(((float)explodeItv * (1.2f + rand.nextFloat(1))));
                explodeCnt = explodeItv;
                destroyedEdge(GameMath.integer((Math.Sqrt(spec.size) * 27.0f / (explodeItv * 0.1f + 1))));
            }
        }

        damaged = false;
        if (damagedCnt > 0)
            damagedCnt--;
        bool alive = false;
        for (int i = 0; i < spec.turretGroupSpec.Count; i++)
            if (turretGroup[i].move(pos, deg))
                alive = true;
        for (int i = 0; i < spec.movingTurretGroupSpec.Count; i++)
            movingTurretGroup[i].move(pos, deg);
        if ((destroyedCnt < 0) && (!alive))
            return destroyed();
        return true;
    }

    public bool checkCollision(float x, float y, Collidable c, Shot shot)
    {
        float ox = Math.Abs(pos.x - x);
        float oy = Math.Abs(pos.y - y);
        if (ox + oy > spec.size * 2)
            return false;
        for (int i = 0; i < spec.turretGroupSpec.Count; i++)
            if (turretGroup[i].checkCollision(x, y, c, shot))
                return true;
        if (spec.bridgeShape.checkCollision(ox, oy, c))
        {
            addDamage(shot.damage, shot);
            return true;
        }

        return false;
    }

    public void increaseMultiplier(float m)
    {
        multiplier = multiplier + (m);
    }

    public void addScore(int s)
    {
        setScoreIndicator(s, 1);
    }

    public void addDamage(int n, Shot? shot = null)
    {
        shield = shield - (n);
        if (shield <= 0)
        {
            _ = destroyed(shot);
        }
        else
        {
            damaged = true;
            damagedCnt = 7;
        }
    }

    public bool destroyed(Shot? shot = null)
    {
        var sparks = Game.manager.sparks;
        var smokes = Game.manager.smokes;
        var fragments = Game.manager.fragments;
        var screen = Game.manager.screen;
        var bullets = Game.manager.bullets;
        float vz = 0;
        if (shot is { } hit)
        {
            explodeVel.x = Shot.SPEED * Math.Sin(hit.deg) / 2;
            explodeVel.y = Shot.SPEED * Math.Cos(hit.deg) / 2;
            vz = 0;
        }
        else
        {
            explodeVel.y = 0;
            explodeVel.x = 0;

            vz = 0.05f;
        }

        float ss = spec.size * 1.5f;
        if (ss > 2)
            ss = 2;
        float sn = 0;
        if (spec.size < 1)
            sn = spec.size;
        else
            sn = Math.Sqrt(spec.size);
        if (sn > 3)
            sn = 3;
        for (int i = 0; i < sn * 8; i++)
        {
            Smoke s = smokes.getInstanceForced();
            s.setUp_7(pos, rand.nextSignedFloat(0.1f) + explodeVel.x, rand.nextSignedFloat(0.1f) + explodeVel.y, rand.nextFloat(vz), SmokeSmokeType.EXPLOSION, 32 + rand.nextInt(30), ss);
        }

        for (int i = 0; i < sn * 36; i++)
        {
            Spark sp = sparks.getInstanceForced();
            sp.set(pos, rand.nextSignedFloat(0.8f) + explodeVel.x, rand.nextSignedFloat(0.8f) + explodeVel.y, 0.5f + rand.nextFloat(0.5f), 0.5f + rand.nextFloat(0.5f), 0, 30 + rand.nextInt(30));
        }

        for (int i = 0; i < sn * 12; i++)
        {
            Fragment f = fragments.getInstanceForced();
            f.set(pos, rand.nextSignedFloat(0.33f) + explodeVel.x, rand.nextSignedFloat(0.33f) + explodeVel.y, 0.05f + rand.nextFloat(0.1f), 0.2f + rand.nextFloat(0.33f));
        }

        removeTurrets();
        int sc = spec.score();
        bool r = false;
        if (spec.type == EnemySpecEnemyType.SMALL)
        {
            SoundManager.playSe("small_destroyed.wav");
            r = false;
        }
        else
        {
            SoundManager.playSe("destroyed.wav");
            int bn = bullets.removeIndexedBullets(idx);
            destroyedCnt = 0;
            explodeCnt = 1;
            explodeItv = 3;
            sc = sc + (bn * 10);
            r = true;
            if (spec.isBoss())
                screen.setScreenShake(45, 0.04f);
        }

        setScoreIndicator(sc, multiplier);
        return r;
    }

    public void setScoreIndicator(int sc, float mp)
    {
        var stageManager = Game.manager.stageManager;
        var numIndicators = Game.manager.numIndicators;
        var scoreReel = Game.manager.scoreReel;
        float ty = NumIndicator.getTargetY();
        if (mp > 1)
        {
            NumIndicator ni = numIndicators.getInstanceForced();
            ni.setUp_4(sc, NumIndicatorIndicatorType.SCORE, 0.5f, pos);
            ni.addTarget(8, ty, NumIndicatorFlyingToType.RIGHT, 1, 0.5f, sc, 40);
            ni.addTarget(11, ty, NumIndicatorFlyingToType.RIGHT, 0.5f, 0.75f, GameMath.integer((sc * mp)), 30);
            ni.addTarget(13, ty, NumIndicatorFlyingToType.RIGHT, 0.25f, 1, GameMath.integer((sc * mp * stageManager.rankMultiplier())), 20);
            ni.addTarget(12, -8, NumIndicatorFlyingToType.BOTTOM, 0.5f, 0.1f, GameMath.integer((sc * mp * stageManager.rankMultiplier())), 40);
            ni.gotoNextTarget();
            ni = numIndicators.getInstanceForced();
            int mn = GameMath.integer((mp * 1000));
            ni.setUp_4(mn, NumIndicatorIndicatorType.MULTIPLIER, 0.7f, pos);
            ni.addTarget(10.5f, ty, NumIndicatorFlyingToType.RIGHT, 0.5f, 0.2f, mn, 70);
            ni.gotoNextTarget();
            ni = numIndicators.getInstanceForced();
            int rn = GameMath.integer((stageManager.rankMultiplier() * 1000));
            ni.setUp_5(rn, NumIndicatorIndicatorType.MULTIPLIER, 0.4f, 11, 8);
            ni.addTarget(13, ty, NumIndicatorFlyingToType.RIGHT, 0.5f, 0.2f, rn, 40);
            ni.gotoNextTarget();
            scoreReel.addActualScore(GameMath.integer((sc * mp * stageManager.rankMultiplier())));
        }
        else
        {
            NumIndicator ni = numIndicators.getInstanceForced();
            ni.setUp_4(sc, NumIndicatorIndicatorType.SCORE, 0.3f, pos);
            ni.addTarget(11, ty, NumIndicatorFlyingToType.RIGHT, 1.5f, 0.2f, sc, 40);
            ni.addTarget(13, ty, NumIndicatorFlyingToType.RIGHT, 0.25f, 0.25f, GameMath.integer((sc * stageManager.rankMultiplier())), 20);
            ni.addTarget(12, -8, NumIndicatorFlyingToType.BOTTOM, 0.5f, 0.1f, GameMath.integer((sc * stageManager.rankMultiplier())), 40);
            ni.gotoNextTarget();
            ni = numIndicators.getInstanceForced();
            int rn = GameMath.integer((stageManager.rankMultiplier() * 1000));
            ni.setUp_5(rn, NumIndicatorIndicatorType.MULTIPLIER, 0.4f, 11, 8);
            ni.addTarget(13, ty, NumIndicatorFlyingToType.RIGHT, 0.5f, 0.2f, rn, 40);
            ni.gotoNextTarget();
            scoreReel.addActualScore(GameMath.integer((sc * stageManager.rankMultiplier())));
        }
    }

    public void destroyedEdge(int n)
    {
        var sparks = Game.manager.sparks;
        var smokes = Game.manager.smokes;
        var sparkFragments = Game.manager.sparkFragments;
        SoundManager.playSe("explode.wav");
        int sn = n;
        if (sn > 48)
            sn = 48;
        List<Vector> spp = spec.shape.shape().getPointPos();
        List<float> spd = spec.shape.shape().getPointDeg();
        int si = rand.nextInt(spp.Count);
        edgePos.x = spp[si].x * spec.size + pos.x;
        edgePos.y = spp[si].y * spec.size + pos.y;
        float ss = spec.size * 0.5f;
        if (ss > 1)
            ss = 1;
        for (int i = 0; i < sn; i++)
        {
            Smoke s = smokes.getInstanceForced();
            float sr = rand.nextFloat(0.5f);
            float sd = spd[si] + rand.nextSignedFloat(0.2f);
            s.setUp_7(edgePos, Math.Sin(sd) * sr, Math.Cos(sd) * sr, -0.004f, SmokeSmokeType.EXPLOSION, 75 + rand.nextInt(25), ss);
            for (int j = 0; j < 2; j++)
            {
                Spark sp = sparks.getInstanceForced();
                sp.set(edgePos, Math.Sin(sd) * sr * 2, Math.Cos(sd) * sr * 2, 0.5f + rand.nextFloat(0.5f), 0.5f + rand.nextFloat(0.5f), 0, 30 + rand.nextInt(30));
            }

            if (i % 2 == 0)
            {
                SparkFragment sf = sparkFragments.getInstanceForced();
                sf.set(edgePos, Math.Sin(sd) * sr * 0.5f, Math.Cos(sd) * sr * 0.5f, 0.06f + rand.nextFloat(0.07f), (0.2f + rand.nextFloat(0.1f)));
            }
        }
    }

    public void removeTurrets()
    {
        for (int i = 0; i < spec.turretGroupSpec.Count; i++)
            turretGroup[i].remove();
        for (int i = 0; i < spec.movingTurretGroupSpec.Count; i++)
            movingTurretGroup[i].remove();
    }

    public void draw(List<float> model, List<float>? color = null)
    {
        List<float> parent1 = model;
        if ((destroyedCnt < 0) && (damagedCnt > 0))
        {
            damagedPos.x = pos.x + rand.nextSignedFloat(damagedCnt * 0.01f);
            damagedPos.y = pos.y + rand.nextSignedFloat(damagedCnt * 0.01f);
            model = Transform.Translate(model, damagedPos.x, damagedPos.y, 0);
        }
        else
        {
            model = Transform.Translate(model, pos.x, pos.y, 0);
        }

        model = Transform.Rotate(model, -deg * 180 / Math.PI, 0, 0, 1);
        if (destroyedCnt >= 0)
        {
            if (spec.destroyedShape is { } destroyedShape)
                destroyedShape.draw(model, color, GlBlend.SrcAlphaOne);
        }
        else if (!damaged)
            spec.shape.draw(model, null, GlBlend.SrcAlphaOne);
        else
            spec.damagedShape.draw(model, null, GlBlend.SrcAlphaOne);
        if (destroyedCnt < 0)
            spec.bridgeShape.draw(Transform.Scale(model, spec.shape.size, spec.shape.size, spec.shape.size), null, GlBlend.SrcAlphaOne);
        model = parent1;
        if (destroyedCnt >= 0)
            return;
        for (int i = 0; i < spec.turretGroupSpec.Count; i++)
            turretGroup[i].draw(model);
        if (multiplier > 1)
        {
            float ox = 0;
            float oy = 0;
            if (multiplier < 10)
                ox = 2.1f;
            else
                ox = 1.4f;
            oy = 1.25f;
            if (spec.isBoss())
            {
                ox = ox + (4);
                oy = oy - (1.25f);
            }

            Letter.drawNumSign(model, GameMath.integer((multiplier * 1000)), pos.x + ox, pos.y + oy, 0.33f, 1, 33, 3);
        }
    }
}

interface EnemySpecKind
{
    // appType の所に出す。出せなければ false。
    bool setFirstState(EnemySpec spec, EnemyState es, int appType);
    bool move(EnemySpec spec, EnemyState es);
    void draw(List<float> model, EnemyState es, List<float>? color);
    int score();
    bool isBoss();
}

class EnemySpec
{
    public required EnemySpecKind kind;
    public static GunroarRand rand = new GunroarRand { };
    public int shield = 1;
    public float size = 1;
    public float distRatio = 0;
    public List<TurretGroupSpec> turretGroupSpec = [];
    public List<MovingTurretGroupSpec> movingTurretGroupSpec = [];
    public required EnemyShape shape;
    public required EnemyShape damagedShape;
    // 壊れるとすぐに消える敵は null。
    public EnemyShape? destroyedShape = null;
    public required EnemyShape bridgeShape;
    public required int type;
    public static void setRandSeed(int seed)
    {
        rand.setSeed(seed);
    }

    public TurretGroupSpec getTurretGroupSpec()
    {
        var added = new TurretGroupSpec { };
        turretGroupSpec.Add(added);
        return added;
    }

    public MovingTurretGroupSpec getMovingTurretGroupSpec()
    {
        var added = new MovingTurretGroupSpec { };
        movingTurretGroupSpec.Add(added);
        return added;
    }

    public void addMovingTurret(float rank, bool bossMode = false)
    {
        int mtn = GameMath.integer((rank * 0.2f));
        if (mtn > EnemyState.MOVING_TURRET_GROUP_MAX)
            mtn = EnemyState.MOVING_TURRET_GROUP_MAX;
        if (mtn >= 2)
            mtn = 1 + rand.nextInt(mtn - 1);
        else
            mtn = 1;
        float br = rank / mtn;
        int type = 0;
        if (!bossMode)
        {
            switch (rand.nextInt(4))
            {
                case 0 or 1:
                {
                    type = MovingTurretGroupSpecMoveType.ROLL;
                    break;
                }

                case 2:
                {
                    type = MovingTurretGroupSpecMoveType.SWING_FIX;
                    break;
                }

                case 3:
                {
                    type = MovingTurretGroupSpecMoveType.SWING_AIM;
                    break;
                }
                default:
                    break;
            }
        }
        else
        {
            type = MovingTurretGroupSpecMoveType.ROLL;
        }

        float rad = 0.9f + rand.nextFloat(0.4f) - mtn * 0.1f;
        float radInc = 0.5f + rand.nextFloat(0.25f);
        float ad = Math.PI * 2;
        float a = 0;
        float av = 0;
        float dv = 0;
        float s = 0;
        float sv = 0;
        switch (type)
        {
            case MovingTurretGroupSpecMoveType.ROLL:
            {
                a = 0.01f + rand.nextFloat(0.04f);
                av = 0.01f + rand.nextFloat(0.03f);
                dv = 0.01f + rand.nextFloat(0.04f);
                break;
            }

            case MovingTurretGroupSpecMoveType.SWING_FIX:
            {
                ad = Math.PI / 10 + rand.nextFloat(Math.PI / 15);
                s = 0.01f + rand.nextFloat(0.02f);
                sv = 0.01f + rand.nextFloat(0.03f);
                break;
            }

            case MovingTurretGroupSpecMoveType.SWING_AIM:
            {
                ad = Math.PI / 10 + rand.nextFloat(Math.PI / 15);
                if (rand.nextInt(5) == 0)
                    s = 0.01f + rand.nextFloat(0.01f);
                else
                    s = 0;
                sv = 0.01f + rand.nextFloat(0.02f);
                break;
            }
            default:
                break;
        }

        for (int i = 0; i < mtn; i++)
        {
            MovingTurretGroupSpec tgs = getMovingTurretGroupSpec();
            tgs.moveType = type;
            tgs.radiusBase = rad;
            float sr = 0;
            switch (type)
            {
                case MovingTurretGroupSpecMoveType.ROLL:
                {
                    tgs.alignDeg = ad;
                    tgs.num = 4 + rand.nextInt(6);
                    if (rand.nextInt(2) == 0)
                    {
                        if (rand.nextInt(2) == 0)
                            tgs.setRoll(dv, 0, 0);
                        else
                            tgs.setRoll(-dv, 0, 0);
                    }
                    else
                    {
                        if (rand.nextInt(2) == 0)
                            tgs.setRoll(0, a, av);
                        else
                            tgs.setRoll(0, -a, av);
                    }

                    if (rand.nextInt(3) == 0)
                        tgs.setRadiusAmp(1 + rand.nextFloat(1), 0.01f + rand.nextFloat(0.03f));
                    if (rand.nextInt(2) == 0)
                        tgs.distRatio = 0.8f + rand.nextSignedFloat(0.3f);
                    sr = br / tgs.num;
                    break;
                }

                case MovingTurretGroupSpecMoveType.SWING_FIX:
                {
                    tgs.num = 3 + rand.nextInt(5);
                    tgs.alignDeg = ad * (tgs.num * 0.1f + 0.3f);
                    if (rand.nextInt(2) == 0)
                        tgs.setSwing(s, sv);
                    else
                        tgs.setSwing(-s, sv);
                    if (rand.nextInt(6) == 0)
                        tgs.setRadiusAmp(1 + rand.nextFloat(1), 0.01f + rand.nextFloat(0.03f));
                    if (rand.nextInt(4) == 0)
                        tgs.setAlignAmp(0.25f + rand.nextFloat(0.25f), 0.01f + rand.nextFloat(0.02f));
                    sr = br / tgs.num;
                    sr = sr * (0.6f);
                    break;
                }

                case MovingTurretGroupSpecMoveType.SWING_AIM:
                {
                    tgs.num = 3 + rand.nextInt(4);
                    tgs.alignDeg = ad * (tgs.num * 0.1f + 0.3f);
                    if (rand.nextInt(2) == 0)
                        tgs.setSwing(s, sv, true);
                    else
                        tgs.setSwing(-s, sv, true);
                    if (rand.nextInt(4) == 0)
                        tgs.setRadiusAmp(1 + rand.nextFloat(1), 0.01f + rand.nextFloat(0.03f));
                    if (rand.nextInt(5) == 0)
                        tgs.setAlignAmp(0.25f + rand.nextFloat(0.25f), 0.01f + rand.nextFloat(0.02f));
                    sr = br / tgs.num;
                    sr = sr * (0.4f);
                    break;
                }
                default:
                    break;
            }

            if (rand.nextInt(4) == 0)
                tgs.setXReverse(-1);
            tgs.turretSpec.setParam_3(sr, TurretSpecTurretType.MOVING, rand);
            if (bossMode)
                tgs.turretSpec.setBossSpec();
            rad = rad + (radInc);
            ad = ad * (1 + rand.nextSignedFloat(0.2f));
        }
    }

    public bool checkCollision(EnemyState es, float x, float y, Collidable c, Shot shot)
    {
        return es.checkCollision(x, y, c, shot);
    }

    public bool checkShipCollision(EnemyState es, float x, float y, bool largeOnly = false)
    {
        if ((es.destroyedCnt >= 0) || (largeOnly && (type != EnemySpecEnemyType.LARGE)))
            return false;
        return shape.checkShipCollision(x - es.pos.x, y - es.pos.y, es.deg);
    }

    public bool setFirstState(EnemyState es, int appType)
    {
        return kind.setFirstState(this, es, appType);
    }

    public bool move(EnemyState es)
    {
        return kind.move(this, es);
    }

    public void draw(List<float> model, EnemyState es, List<float>? color = null)
    {
        kind.draw(model, es, color);
    }

    // 形も同じ大きさにする。distRatio を決めた後に呼ぶ。
    public void setSize(float size)
    {
        this.size = size;
        shape.size = size;
        damagedShape.size = size;
        if (destroyedShape is { } destroyed)
            destroyed.size = size;
        bridgeShape.size = 0.9f * (1 - distRatio);
    }

    public bool isSmallEnemy()
    {
        if (type == EnemySpecEnemyType.SMALL)
            return true;
        else
            return false;
    }

    public int score()
    {
        return kind.score();
    }

    public bool isBoss()
    {
        return kind.isBoss();
    }
}

class SmallShipEnemySpec : EnemySpecKind
{
    public int movementType = 0;
    public float accel = 0;
    public float maxSpeed = 0;
    public float staySpeed = 0;
    public int moveDuration = 1;
    public int stayDuration = 1;
    public float speed = 0;
    public float turnDeg = 0;
    public static EnemySpec Make(float rank, GunroarRand rand)
    {
        var kind = new SmallShipEnemySpec { };
        var spec = new EnemySpec
        {
            kind = kind,
            type = EnemySpecEnemyType.SMALL,
            shape = new EnemyShape { type = EnemyShapeEnemyShapeType.SMALL },
            damagedShape = new EnemyShape { type = EnemyShapeEnemyShapeType.SMALL_DAMAGED },
            bridgeShape = new EnemyShape { type = EnemyShapeEnemyShapeType.SMALL_BRIDGE },
        };
        kind.setParam(spec, rank, rand);
        return spec;
    }

    void setParam(EnemySpec spec, float rank, GunroarRand rand)
    {
        movementType = rand.nextInt(2);
        float sr = rand.nextFloat(rank * 0.8f);
        if (sr > 25)
            sr = 25;
        switch (movementType)
        {
            case SmallShipEnemySpecMoveType.STOPANDGO:
            {
                spec.distRatio = 0.5f;
                spec.setSize(0.47f + rand.nextFloat(0.1f));
                accel = 0.5f - 0.5f / (2.0f + rand.nextFloat(rank));
                maxSpeed = 0.05f * (1.0f + sr);
                staySpeed = 0.03f;
                moveDuration = 32 + rand.nextSignedInt(12);
                stayDuration = 32 + rand.nextSignedInt(12);
                break;
            }

            case SmallShipEnemySpecMoveType.CHASE:
            {
                spec.distRatio = 0.5f;
                spec.setSize(0.5f + rand.nextFloat(0.1f));
                speed = 0.036f * (1.0f + sr);
                turnDeg = 0.02f + rand.nextSignedFloat(0.04f);
                break;
            }
            default:
                break;
        }

        spec.shield = 1;
        TurretGroupSpec tgs = spec.getTurretGroupSpec();
        tgs.turretSpec.setParam_3(rank - sr * 0.5f, TurretSpecTurretType.SMALL, rand);
    }

    public bool setFirstState(EnemySpec spec, EnemyState es, int appType)
    {
        es.setSpec(spec);
        if (!es.setAppearancePos(EnemySpec.rand, appType))
            return false;
        switch (movementType)
        {
            case SmallShipEnemySpecMoveType.STOPANDGO:
            {
                es.speed = 0;
                es.state = SmallShipEnemySpecMoveState.MOVING;
                es.cnt = moveDuration;
                break;
            }

            case SmallShipEnemySpecMoveType.CHASE:
            {
                es.speed = speed;
                break;
            }
            default:
                break;
        }

        return true;
    }

    public bool move(EnemySpec spec, EnemyState es)
    {
        var field = Game.manager.field;
        var ship = Game.manager.ship;
        var wakes = Game.manager.wakes;
        if (!es.move())
            return false;
        switch (movementType)
        {
            case SmallShipEnemySpecMoveType.STOPANDGO:
            {
                es.pos.x = es.pos.x + (Math.Sin(es.velDeg) * es.speed);
                es.pos.y = es.pos.y + (Math.Cos(es.velDeg) * es.speed);
                es.pos.y = es.pos.y - (field.lastScrollY);
                if (es.pos.y <= -field.outerSize.y)
                    return false;
                if ((field.getBlock_1(es.pos) >= 0) || (!field.checkInOuterHeightField(es.pos)))
                {
                    es.velDeg = es.velDeg + (Math.PI);
                    es.pos.x = es.pos.x + (Math.Sin(es.velDeg) * es.speed * 2);
                    es.pos.y = es.pos.y + (Math.Cos(es.velDeg) * es.speed * 2);
                }

                switch (es.state)
                {
                    case SmallShipEnemySpecMoveState.MOVING:
                    {
                        es.speed = es.speed + ((maxSpeed - es.speed) * accel);
                        es.cnt--;
                        if (es.cnt <= 0)
                        {
                            es.velDeg = EnemySpec.rand.nextFloat(Math.PI * 2);
                            es.cnt = stayDuration;
                            es.state = SmallShipEnemySpecMoveState.STAYING;
                        }

                        break;
                    }

                    case SmallShipEnemySpecMoveState.STAYING:
                    {
                        es.speed = es.speed + ((staySpeed - es.speed) * accel);
                        es.cnt--;
                        if (es.cnt <= 0)
                        {
                            es.cnt = moveDuration;
                            es.state = SmallShipEnemySpecMoveState.MOVING;
                        }

                        break;
                    }
                    default:
                        break;
                }

                break;
            }

            case SmallShipEnemySpecMoveType.CHASE:
            {
                es.pos.x = es.pos.x + (Math.Sin(es.velDeg) * speed);
                es.pos.y = es.pos.y + (Math.Cos(es.velDeg) * speed);
                es.pos.y = es.pos.y - (field.lastScrollY);
                if (es.pos.y <= -field.outerSize.y)
                    return false;
                if ((field.getBlock_1(es.pos) >= 0) || (!field.checkInOuterHeightField(es.pos)))
                {
                    es.velDeg = es.velDeg + (Math.PI);
                    es.pos.x = es.pos.x + (Math.Sin(es.velDeg) * es.speed * 2);
                    es.pos.y = es.pos.y + (Math.Cos(es.velDeg) * es.speed * 2);
                }

                float ad = 0;
                Vector shipPos = ship.nearPos(es.pos);
                if (shipPos.dist_1(es.pos) < 0.1f)
                    ad = 0;
                else
                    ad = Math.Atan2(shipPos.x - es.pos.x, shipPos.y - es.pos.y);
                float chaseOffset = ad - es.velDeg;
                chaseOffset = GameMath.normalizeDeg(chaseOffset);
                if ((chaseOffset <= turnDeg) && (chaseOffset >= -turnDeg))
                    es.velDeg = ad;
                else if (chaseOffset < 0)
                    es.velDeg = es.velDeg - (turnDeg);
                else
                    es.velDeg = es.velDeg + (turnDeg);
                es.velDeg = GameMath.normalizeDeg(es.velDeg);
                es.cnt++;
                break;
            }
            default:
                break;
        }

        float od = es.velDeg - es.deg;
        od = GameMath.normalizeDeg(od);
        es.deg = es.deg + (od * 0.05f);
        es.deg = GameMath.normalizeDeg(es.deg);
        if ((es.cnt % 6 == 0) && (es.speed >= 0.03f))
            spec.shape.addWake(wakes, es.pos, es.deg, es.speed);
        return true;
    }

    public void draw(List<float> model, EnemyState es, List<float>? color)
    {
        es.draw(model, color);
    }

    public int score()
    {
        return 50;
    }

    public bool isBoss()
    {
        return false;
    }
}

class ShipEnemySpec : EnemySpecKind
{
    public const int SINK_INTERVAL = 120;
    public float speed = 0;
    public float degVel = 0;
    public required int shipClass;
    public static EnemySpec Make(float rank, int cls, GunroarRand rand)
    {
        var kind = new ShipEnemySpec { shipClass = cls };
        var spec = new EnemySpec
        {
            kind = kind,
            type = EnemySpecEnemyType.LARGE,
            shape = new EnemyShape { type = EnemyShapeEnemyShapeType.MIDDLE },
            damagedShape = new EnemyShape { type = EnemyShapeEnemyShapeType.MIDDLE_DAMAGED },
            destroyedShape = new EnemyShape { type = EnemyShapeEnemyShapeType.MIDDLE_DESTROYED },
            bridgeShape = new EnemyShape { type = EnemyShapeEnemyShapeType.MIDDLE_BRIDGE },
        };
        kind.setParam(spec, rank, cls, rand);
        return spec;
    }

    void setParam(EnemySpec spec, float rank, int cls, GunroarRand rand)
    {
        var ship = Game.manager.ship;
        spec.distRatio = 0.7f;
        int mainTurretNum = 0;
        int subTurretNum = 0;
        float movingTurretRatio = 0;
        float rk = rank;
        switch (cls)
        {
            case ShipEnemySpecShipClass.MIDDLE:
            {
                float sz = 1.5f + rank / 15 + rand.nextFloat(rank / 15);
                float ms = 2 + rand.nextFloat(0.5f);
                if (sz > ms)
                    sz = ms;
                spec.setSize(sz);
                speed = 0.015f + rand.nextSignedFloat(0.005f);
                degVel = 0.005f + rand.nextSignedFloat(0.003f);
                switch (rand.nextInt(3))
                {
                    case 0:
                    {
                        mainTurretNum = GameMath.integer((spec.size * (1 + rand.nextSignedFloat(0.25f)) + 1));
                        break;
                    }

                    case 1:
                    {
                        subTurretNum = GameMath.integer((spec.size * 1.6f * (1 + rand.nextSignedFloat(0.5f)) + 2));
                        break;
                    }

                    case 2:
                    {
                        mainTurretNum = GameMath.integer((spec.size * (0.5f + rand.nextSignedFloat(0.12f)) + 1));
                        movingTurretRatio = 0.5f + rand.nextFloat(0.25f);
                        rk = rank * (1 - movingTurretRatio);
                        movingTurretRatio = movingTurretRatio * (2);
                        break;
                    }
                    default:
                        break;
                }

                break;
            }

            case ShipEnemySpecShipClass.LARGE:
            {
                float sz = 2.5f + rank / 24 + rand.nextFloat(rank / 24);
                float ms = 3 + rand.nextFloat(1);
                if (sz > ms)
                    sz = ms;
                spec.setSize(sz);
                speed = 0.01f + rand.nextSignedFloat(0.005f);
                degVel = 0.003f + rand.nextSignedFloat(0.002f);
                mainTurretNum = GameMath.integer((spec.size * (0.7f + rand.nextSignedFloat(0.2f)) + 1));
                subTurretNum = GameMath.integer((spec.size * 1.6f * (0.7f + rand.nextSignedFloat(0.33f)) + 2));
                movingTurretRatio = 0.25f + rand.nextFloat(0.5f);
                rk = rank * (1 - movingTurretRatio);
                movingTurretRatio = movingTurretRatio * (3);
                break;
            }

            case ShipEnemySpecShipClass.BOSS:
            {
                float sz = 5 + rank / 30 + rand.nextFloat(rank / 30);
                float ms = 9 + rand.nextFloat(3);
                if (sz > ms)
                    sz = ms;
                spec.setSize(sz);
                speed = ship.scrollSpeedBase + 0.0025f + rand.nextSignedFloat(0.001f);
                degVel = 0.003f + rand.nextSignedFloat(0.002f);
                mainTurretNum = GameMath.integer((spec.size * 0.8f * (1.5f + rand.nextSignedFloat(0.4f)) + 2));
                subTurretNum = GameMath.integer((spec.size * 0.8f * (2.4f + rand.nextSignedFloat(0.6f)) + 2));
                movingTurretRatio = 0.2f + rand.nextFloat(0.3f);
                rk = rank * (1 - movingTurretRatio);
                movingTurretRatio = movingTurretRatio * (2.5f);
                break;
            }
            default:
                break;
        }

        spec.shield = GameMath.integer((spec.size * 10));
        if (cls == ShipEnemySpecShipClass.BOSS)
            spec.shield = GameMath.integer(spec.shield * 2.4f);
        if (mainTurretNum + subTurretNum <= 0)
        {
            TurretGroupSpec tgs = spec.getTurretGroupSpec();
            tgs.turretSpec.setParam_3(0, TurretSpecTurretType.DUMMY, rand);
        }
        else
        {
            float subTurretRank = rk / (mainTurretNum * 3 + subTurretNum);
            float mainTurretRank = subTurretRank * 2.5f;
            if (cls != ShipEnemySpecShipClass.BOSS)
            {
                int frontMainTurretNum = GameMath.integer((mainTurretNum / 2 + 0.99f));
                int rearMainTurretNum = mainTurretNum - frontMainTurretNum;
                if (frontMainTurretNum > 0)
                {
                    TurretGroupSpec tgs = spec.getTurretGroupSpec();
                    tgs.turretSpec.setParam_3(mainTurretRank, TurretSpecTurretType.MAIN, rand);
                    tgs.num = frontMainTurretNum;
                    tgs.alignType = TurretGroupSpecAlignType.STRAIGHT;
                    tgs.offset.y = -spec.size * (0.9f + rand.nextSignedFloat(0.05f));
                }

                if (rearMainTurretNum > 0)
                {
                    TurretGroupSpec tgs = spec.getTurretGroupSpec();
                    tgs.turretSpec.setParam_3(mainTurretRank, TurretSpecTurretType.MAIN, rand);
                    tgs.num = rearMainTurretNum;
                    tgs.alignType = TurretGroupSpecAlignType.STRAIGHT;
                    tgs.offset.y = spec.size * (0.9f + rand.nextSignedFloat(0.05f));
                }

                TurretSpec? pts = null;
                if (subTurretNum > 0)
                {
                    int frontSubTurretNum = (subTurretNum + 2) / 4;
                    int rearSubTurretNum = (subTurretNum - frontSubTurretNum * 2) / 2;
                    int tn = frontSubTurretNum;
                    float ad = -Math.PI / 4;
                    for (int i = 0; i < 4; i++)
                    {
                        if (i == 2)
                            tn = rearSubTurretNum;
                        if (tn <= 0)
                            continue;
                        TurretGroupSpec tgs = spec.getTurretGroupSpec();
                        if ((i == 0) || (i == 2))
                        {
                            if (rand.nextInt(2) == 0)
                                tgs.turretSpec.setParam_3(subTurretRank, TurretSpecTurretType.SUB, rand);
                            else
                                tgs.turretSpec.setParam_3(subTurretRank, TurretSpecTurretType.SUB_DESTRUCTIVE, rand);
                            pts = tgs.turretSpec;
                        }
                        else if (pts is { } previous)
                        {
                            tgs.turretSpec.setParam_1(previous);
                        }

                        tgs.num = tn;
                        tgs.alignType = TurretGroupSpecAlignType.ROUND;
                        tgs.alignDeg = ad;
                        ad = ad + (Math.PI / 2);
                        tgs.alignWidth = Math.PI / 6 + rand.nextFloat(Math.PI / 8);
                        tgs.radius = spec.size * 0.75f;
                        tgs.distRatio = spec.distRatio;
                    }
                }
            }
            else
            {
                mainTurretRank = mainTurretRank * (2.5f);
                subTurretRank = subTurretRank * (2);
                TurretSpec? pts = null;
                if (mainTurretNum > 0)
                {
                    int frontMainTurretNum = (mainTurretNum + 2) / 4;
                    int rearMainTurretNum = (mainTurretNum - frontMainTurretNum * 2) / 2;
                    int tn = frontMainTurretNum;
                    float ad = -Math.PI / 4;
                    for (int i = 0; i < 4; i++)
                    {
                        if (i == 2)
                            tn = rearMainTurretNum;
                        if (tn <= 0)
                            continue;
                        TurretGroupSpec tgs = spec.getTurretGroupSpec();
                        if ((i == 0) || (i == 2))
                        {
                            tgs.turretSpec.setParam_3(mainTurretRank, TurretSpecTurretType.MAIN, rand);
                            pts = tgs.turretSpec;
                            tgs.turretSpec.setBossSpec();
                        }
                        else if (pts is { } previous)
                        {
                            tgs.turretSpec.setParam_1(previous);
                        }

                        tgs.num = tn;
                        tgs.alignType = TurretGroupSpecAlignType.ROUND;
                        tgs.alignDeg = ad;
                        ad = ad + (Math.PI / 2);
                        tgs.alignWidth = Math.PI / 6 + rand.nextFloat(Math.PI / 8);
                        tgs.radius = spec.size * 0.45f;
                        tgs.distRatio = spec.distRatio;
                    }
                }

                if (subTurretNum > 0)
                {
                    List<int> tn = Lists.Repeat(0, 3);
                    tn[0] = (subTurretNum + 2) / 6;
                    tn[1] = (subTurretNum - tn[0] * 2) / 4;
                    tn[2] = (subTurretNum - tn[0] * 2 - tn[1] * 2) / 2;
                    List<float> ad = [
                        Math.PI / 4,
                        -Math.PI / 4,
                        Math.PI / 2,
                        -Math.PI / 2,
                        Math.PI / 4 * 3,
                        -Math.PI / 4 * 3
                    ];
                    for (int i = 0; i < 6; i++)
                    {
                        int idx = i / 2;
                        if (tn[idx] <= 0)
                            continue;
                        TurretGroupSpec tgs = spec.getTurretGroupSpec();
                        if (((i == 0) || (i == 2)) || (i == 4))
                        {
                            if (rand.nextInt(2) == 0)
                                tgs.turretSpec.setParam_3(subTurretRank, TurretSpecTurretType.SUB, rand);
                            else
                                tgs.turretSpec.setParam_3(subTurretRank, TurretSpecTurretType.SUB_DESTRUCTIVE, rand);
                            pts = tgs.turretSpec;
                            tgs.turretSpec.setBossSpec();
                        }
                        else if (pts is { } previous)
                        {
                            tgs.turretSpec.setParam_1(previous);
                        }

                        tgs.num = tn[idx];
                        tgs.alignType = TurretGroupSpecAlignType.ROUND;
                        tgs.alignDeg = ad[i];
                        tgs.alignWidth = Math.PI / 7 + rand.nextFloat(Math.PI / 9);
                        tgs.radius = spec.size * 0.75f;
                        tgs.distRatio = spec.distRatio;
                    }
                }
            }
        }

        if (movingTurretRatio > 0)
        {
            if (cls == ShipEnemySpecShipClass.BOSS)
                spec.addMovingTurret(rank * movingTurretRatio, true);
            else
                spec.addMovingTurret(rank * movingTurretRatio);
        }
    }

    public bool setFirstState(EnemySpec spec, EnemyState es, int appType)
    {
        es.setSpec(spec);
        if (!es.setAppearancePos(EnemySpec.rand, appType))
            return false;
        es.speed = speed;
        if (es.pos.x < 0)
            es.turnWay = -1;
        else
            es.turnWay = 1;
        if (isBoss())
        {
            es.trgDeg = EnemySpec.rand.nextFloat(0.1f) + 0.1f;
            if (EnemySpec.rand.nextInt(2) == 0)
                es.trgDeg = es.trgDeg * (-1);
            es.turnCnt = 250 + EnemySpec.rand.nextInt(150);
        }

        return true;
    }

    public bool move(EnemySpec spec, EnemyState es)
    {
        var field = Game.manager.field;
        var ship = Game.manager.ship;
        var wakes = Game.manager.wakes;
        if (es.destroyedCnt >= SINK_INTERVAL)
            return false;
        if (!es.move())
            return false;
        es.pos.x = es.pos.x + (Math.Sin(es.deg) * es.speed);
        es.pos.y = es.pos.y + (Math.Cos(es.deg) * es.speed);
        es.pos.y = es.pos.y - (field.lastScrollY);
        if (((es.pos.x <= -field.outerSize.x - spec.size) || (es.pos.x >= field.outerSize.x + spec.size)) || (es.pos.y <= -field.outerSize.y - spec.size))
            return false;
        if (es.pos.y > field.outerSize.y * 2.2f + spec.size)
            es.pos.y = field.outerSize.y * 2.2f + spec.size;
        if (isBoss())
        {
            es.turnCnt--;
            if (es.turnCnt <= 0)
            {
                es.turnCnt = 250 + EnemySpec.rand.nextInt(150);
                es.trgDeg = EnemySpec.rand.nextFloat(0.1f) + 0.2f;
                if (es.pos.x > 0)
                    es.trgDeg = es.trgDeg * (-1);
            }

            es.deg = es.deg + ((es.trgDeg - es.deg) * 0.0025f);
            if (ship.higherPos().y > es.pos.y)
                es.speed = es.speed + ((speed * 2 - es.speed) * 0.005f);
            else
                es.speed = es.speed + ((speed - es.speed) * 0.01f);
        }
        else
        {
            if (!es.checkFrontClear())
            {
                es.deg = es.deg + (degVel * es.turnWay);
                es.speed = es.speed * (0.98f);
            }
            else
            {
                if (es.destroyedCnt < 0)
                    es.speed = es.speed + ((speed - es.speed) * 0.01f);
                else
                    es.speed = es.speed * (0.98f);
            }
        }

        es.cnt++;
        if (((es.cnt % 6 == 0) && (es.speed >= 0.01f)) && (es.destroyedCnt < SINK_INTERVAL / 2))
            spec.shape.addWake(wakes, es.pos, es.deg, es.speed);
        return true;
    }

    public void draw(List<float> model, EnemyState es, List<float>? color)
    {
        if (es.destroyedCnt >= 0)
            color = [EnemyShape.MIDDLE_COLOR_R * (1 - (float)es.destroyedCnt / SINK_INTERVAL) * 0.5f, EnemyShape.MIDDLE_COLOR_G * (1 - (float)es.destroyedCnt / SINK_INTERVAL) * 0.5f, EnemyShape.MIDDLE_COLOR_B * (1 - (float)es.destroyedCnt / SINK_INTERVAL) * 0.5f, 1];
        es.draw(model, color);
    }

    public int score()
    {
        switch (shipClass)
        {
            case ShipEnemySpecShipClass.MIDDLE:
            {
                return 100;
            }

            case ShipEnemySpecShipClass.LARGE:
            {
                return 300;
            }

            case ShipEnemySpecShipClass.BOSS:
            {
                return 1000;
            }
            default:
                break;
        }

        return 0;
    }

    public bool isBoss()
    {
        if (shipClass == ShipEnemySpecShipClass.BOSS)
            return true;
        return false;
    }
}

class PlatformEnemySpec : EnemySpecKind
{
    public static EnemySpec Make()
    {
        return new EnemySpec
        {
            kind = new PlatformEnemySpec { },
            type = EnemySpecEnemyType.PLATFORM,
            shape = new EnemyShape { type = EnemyShapeEnemyShapeType.PLATFORM },
            damagedShape = new EnemyShape { type = EnemyShapeEnemyShapeType.PLATFORM_DAMAGED },
            destroyedShape = new EnemyShape { type = EnemyShapeEnemyShapeType.PLATFORM_DESTROYED },
            bridgeShape = new EnemyShape { type = EnemyShapeEnemyShapeType.PLATFORM_BRIDGE },
        };
    }

    public static void setParam(EnemySpec spec, float rank, GunroarRand rand)
    {
        spec.distRatio = 0;
        spec.setSize(1 + rank / 30 + rand.nextFloat(rank / 30));
        float ms = 1 + rand.nextFloat(0.25f);
        if (spec.size > ms)
            spec.setSize(ms);
        int mainTurretNum = 0;
        int frontTurretNum = 0;
        int sideTurretNum = 0;
        float rk = rank;
        float movingTurretRatio = 0;
        switch (rand.nextInt(3))
        {
            case 0:
            {
                frontTurretNum = GameMath.integer((spec.size * (2 + rand.nextSignedFloat(0.5f)) + 1));
                movingTurretRatio = 0.33f + rand.nextFloat(0.46f);
                rk = rk * ((1 - movingTurretRatio));
                movingTurretRatio = movingTurretRatio * (2.5f);
                break;
            }

            case 1:
            {
                frontTurretNum = GameMath.integer((spec.size * (0.5f + rand.nextSignedFloat(0.2f)) + 1));
                sideTurretNum = GameMath.integer((spec.size * (0.5f + rand.nextSignedFloat(0.2f)) + 1)) * 2;
                break;
            }

            case 2:
            {
                mainTurretNum = GameMath.integer((spec.size * (1 + rand.nextSignedFloat(0.33f)) + 1));
                break;
            }
            default:
                break;
        }

        spec.shield = GameMath.integer((spec.size * 20));
        int subTurretNum = frontTurretNum + sideTurretNum;
        float subTurretRank = rk / (mainTurretNum * 3 + subTurretNum);
        float mainTurretRank = subTurretRank * 2.5f;
        if (mainTurretNum > 0)
        {
            TurretGroupSpec tgs = spec.getTurretGroupSpec();
            tgs.turretSpec.setParam_3(mainTurretRank, TurretSpecTurretType.MAIN, rand);
            tgs.num = mainTurretNum;
            tgs.alignType = TurretGroupSpecAlignType.ROUND;
            tgs.alignDeg = 0;
            tgs.alignWidth = Math.PI * 0.66f + rand.nextFloat(Math.PI / 2);
            tgs.radius = spec.size * 0.7f;
            tgs.distRatio = spec.distRatio;
        }

        if (frontTurretNum > 0)
        {
            TurretGroupSpec tgs = spec.getTurretGroupSpec();
            tgs.turretSpec.setParam_3(subTurretRank, TurretSpecTurretType.SUB, rand);
            tgs.num = frontTurretNum;
            tgs.alignType = TurretGroupSpecAlignType.ROUND;
            tgs.alignDeg = 0;
            tgs.alignWidth = Math.PI / 5 + rand.nextFloat(Math.PI / 6);
            tgs.radius = spec.size * 0.8f;
            tgs.distRatio = spec.distRatio;
        }

        sideTurretNum = sideTurretNum / (2);
        if (sideTurretNum > 0)
        {
            TurretSpec? pts = null;
            for (int i = 0; i < 2; i++)
            {
                TurretGroupSpec tgs = spec.getTurretGroupSpec();
                if (i == 0)
                {
                    tgs.turretSpec.setParam_3(subTurretRank, TurretSpecTurretType.SUB, rand);
                    pts = tgs.turretSpec;
                }
                else if (pts is { } previous)
                {
                    tgs.turretSpec.setParam_1(previous);
                }

                tgs.num = sideTurretNum;
                tgs.alignType = TurretGroupSpecAlignType.ROUND;
                tgs.alignDeg = Math.PI / 2 - Math.PI * i;
                tgs.alignWidth = Math.PI / 5 + rand.nextFloat(Math.PI / 6);
                tgs.radius = spec.size * 0.75f;
                tgs.distRatio = spec.distRatio;
            }
        }

        if (movingTurretRatio > 0)
        {
            spec.addMovingTurret(rank * movingTurretRatio);
        }
    }

    // 地形の上にだけ、setOnGround で出る。
    public bool setFirstState(EnemySpec spec, EnemyState es, int appType)
    {
        return false;
    }

    // (x, y) に置く。前が空いていなければ false。
    public static bool setOnGround(EnemySpec spec, EnemyState es, float x, float y, float d)
    {
        es.setSpec(spec);
        es.pos.x = x;
        es.pos.y = y;
        es.deg = d;
        es.speed = 0;
        if (!es.checkFrontClear(true))
            return false;
        return true;
    }

    public bool move(EnemySpec spec, EnemyState es)
    {
        var field = Game.manager.field;
        if (!es.move())
            return false;
        es.pos.y = es.pos.y - (field.lastScrollY);
        if (es.pos.y <= -field.outerSize.y)
            return false;
        return true;
    }

    public void draw(List<float> model, EnemyState es, List<float>? color)
    {
        es.draw(model, color);
    }

    public int score()
    {
        return 100;
    }

    public bool isBoss()
    {
        return false;
    }
}

class EnemyPool
{
    public ActorPool<Enemy> pool = new ActorPool<Enemy> { };

    public void init(int n)
    {
        // 出るまでの仮の spec。
        var spec = PlatformEnemySpec.Make();
        pool.fill(n, () => new Enemy { spec = spec, state = new EnemyState { spec = spec } });
        for (int i = 0; i < n; i++)
            pool.actor[i].state.init(i);
    }

    // 空きが無ければ null。
    public Enemy? getInstance()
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

    public void checkShotHit(Vector pos, Collidable shape, Shot shot)
    {
        foreach (var e in pool.actor)
            if (e.exists)
                e.checkShotHit(pos, shape, shot);
    }

    // (x, y) に当たる、deselection でない敵。
    public Enemy? checkHitShip(float x, float y, EnemyState? deselection = null, bool largeOnly = false)
    {
        foreach (var e in pool.actor)
            if (e.exists && (e.state != deselection))
                if (e.checkHitShip(x, y, largeOnly))
                    return e;
        return null;
    }

    public bool hasBoss()
    {
        foreach (var e in pool.actor)
            if (e.exists && e.isBoss())
                return true;
        return false;
    }
}

static class ShipEnemySpecShipClass
{
    public const int MIDDLE = 0;
    public const int LARGE = 1;
    public const int BOSS = 2;
}

static class SmallShipEnemySpecMoveState
{
    public const int STAYING = 0;
    public const int MOVING = 1;
}

static class SmallShipEnemySpecMoveType
{
    public const int STOPANDGO = 0;
    public const int CHASE = 1;
}

static class EnemySpecEnemyType
{
    public const int SMALL = 0;
    public const int LARGE = 1;
    public const int PLATFORM = 2;
}

static class EnemyStateAppearanceType
{
    public const int TOP = 0;
    public const int SIDE = 1;
    public const int CENTER = 2;
}
