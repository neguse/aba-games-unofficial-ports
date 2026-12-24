// Copyright 2005 Kenta Cho. Some rights reserved.

class Enemy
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

    // TODO(tcs): give spec a value
    public EnemySpec spec;
    // TODO(tcs): give _state a value
    public EnemyState _state;
    // TODO(tcs): this is no TinyC#: type object
    public void init(List<object> args)
    {
        _state = EnemyState.Make((Field)args[0], (GrScreen)args[1], (BulletPool)args[2], (Ship)args[3], (SparkPool)args[4], (SmokePool)args[5], (FragmentPool)args[6], (SparkFragmentPool)args[7], (NumIndicatorPool)args[8], (ScoreReel)args[9]);
    }

    public void setEnemyPool(EnemyPool enemies)
    {
        _state.setEnemyAndPool(this, enemies);
    }

    public void setStageManager(StageManager stageManager)
    {
        _state.setStageManager(stageManager);
    }

    public void set(EnemySpec spec)
    {
        this.spec = spec;
        exists = true;
    }

    public void move()
    {
        if (!spec.move(state()))
            remove();
    }

    public void checkShotHit(Vector p, Collidable shape, Shot shot)
    {
        if (_state.destroyedCnt >= 0)
            return;
        if (spec.checkCollision(_state, p.x, p.y, shape, shot))
        {
            if (shot != null)
                shot.removeHitToEnemy(spec.isSmallEnemy());
        }
    }

    public bool checkHitShip(float x, float y, bool largeOnly = false)
    {
        return spec.checkShipCollision(_state, x, y, largeOnly);
    }

    public void addDamage(int n)
    {
        _state.addDamage(n);
    }

    public void increaseMultiplier(float m)
    {
        _state.increaseMultiplier(m);
    }

    public void addScore(int s)
    {
        _state.addScore(s);
    }

    public void remove()
    {
        _state.removeTurrets();
        exists = false;
    }

    public void draw(List<float> model, Mesh particles = null)
    {
        spec.draw(model, _state);
    }

    // TODO(tcs): make this property two methods, or a field
    public EnemyState state()
    {
        get
        {
            return _state;
        }

        set
        {
            _state = value;
        }
    }

    public Vector pos()
    {
        return _state.pos;
    }

    public float size()
    {
        return spec.size();
    }

    public int index()
    {
        return _state.idx;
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
    public required Vector pos;
    public required Vector ppos;
    public int shield = 0;
    public float deg = 0;
    public float velDeg = 0;
    public float speed = 0;
    public float turnWay = 0;
    public float trgDeg = 0;
    public int turnCnt = 0;
    public int state = 0;
    public int cnt = 0;
    public required Vector vel;
    // TODO(tcs): fill this list: every item needs a value
    public List<TurretGroup> turretGroup = [];
    // TODO(tcs): fill this list: every item needs a value
    public List<MovingTurretGroup> movingTurretGroup = [];
    public bool damaged = false;
    public int damagedCnt = 0;
    public int destroyedCnt = 0;
    public int explodeCnt = 0;
    public int explodeItv = 0;
    public required int idx;
    public float multiplier = 0;
    // TODO(tcs): give spec a value
    public EnemySpec spec;
    public static GunroarRand rand = Gunroarnew Rand { };
    public static Vector edgePos = new Vector { };
    public static Vector explodeVel = new Vector { };
    public static Vector damagedPos = new Vector { };
    public static int idxCount = 0;
    public required Field field;
    public required GrScreen screen;
    public required BulletPool bullets;
    public required Ship ship;
    public required SparkPool sparks;
    public required SmokePool smokes;
    public required FragmentPool fragments;
    public required SparkFragmentPool sparkFragments;
    public required NumIndicatorPool numIndicators;
    // TODO(tcs): give enemy a value
    public Enemy enemy;
    // TODO(tcs): give enemies a value
    public EnemyPool enemies;
    // TODO(tcs): give stageManager a value
    public StageManager stageManager;
    public required ScoreReel scoreReel;
    public static void setRandSeed(int seed)
    {
        rand.setSeed(seed);
    }

    public static EnemyState Make(Field field, GrScreen screen, BulletPool bullets, Ship ship, SparkPool sparks, SmokePool smokes, FragmentPool fragments, SparkFragmentPool sparkFragments, NumIndicatorPool numIndicators, ScoreReel scoreReel)
    {
        idxCount++;
        var enemyState = new EnemyState
        {
            idx = idxCount,
            field = field,
            screen = screen,
            bullets = bullets,
            ship = ship,
            sparks = sparks,
            smokes = smokes,
            fragments = fragments,
            sparkFragments = sparkFragments,
            numIndicators = numIndicators,
            scoreReel = scoreReel,
            pos = new Vector { },
            ppos = new Vector { },
            vel = new Vector { },
        };
        {
            enemyState.speed = 0;
            enemyState.velDeg = enemyState.speed;
            enemyState.deg = enemyState.velDeg;
        }
        enemyState.turnWay = 1;
        enemyState.explodeItv = 1;
        enemyState.multiplier = 1;
        enemyState.trgDeg = 0;
        enemyState.turnCnt = 0;
        return enemyState;
    }

    public void setEnemyAndPool(Enemy enemy, EnemyPool enemies)
    {
        this.enemy = enemy;
        this.enemies = enemies;
        for (int index0 = 0; index0 < TURRET_GROUP_MAX; index0++)
        {
            turretGroup[index0] = TurretGroup.Make(field, bullets, ship, sparks, smokes, fragments, enemy, $"turret-{enemy.poolIndex}-{index0}");
        }

        for (int index1 = 0; index1 < MOVING_TURRET_GROUP_MAX; index1++)
        {
            movingTurretGroup[index1] = MovingTurretGroup.Make(field, bullets, ship, sparks, smokes, fragments, enemy, $"moving-turret-{enemy.poolIndex}-{index1}");
        }
    }

    public void setStageManager(StageManager stageManager)
    {
        this.stageManager = stageManager;
    }

    public void setSpec(EnemySpec spec)
    {
        this.spec = spec;
        shield = spec.shield;
        for (int i = 0; i < spec.turretGroupNum; i++)
            turretGroup[i].set(spec.turretGroupSpec[i]);
        for (int i = 0; i < spec.movingTurretGroupNum; i++)
            movingTurretGroup[i].set(spec.movingTurretGroupSpec[i]);
        cnt = 0;
        damaged = false;
        damagedCnt = 0;
        destroyedCnt = -1;
        explodeCnt = 0;
        explodeItv = 1;
        multiplier = 1;
    }

    public bool setAppearancePos(Field field, Ship ship, GunroarRand rand, int appType = EnemyStateAppearanceType.TOP)
    {
        this.appType = appType;
        for (int i = 0; i < 8; i++)
        {
            switch (appType)
            {
                case EnemyStateAppearanceType.TOP:
                {
                    pos.x = rand.nextSignedFloat(field.size().x);
                    pos.y = field.outerSize().y * 0.99f + spec.size();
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
                        pos.x = -field.outerSize().x * 0.99f;
                        {
                            deg = Math.PI / 2 + rand.nextFloat(0.66f);
                            velDeg = deg;
                        }
                    }
                    else
                    {
                        pos.x = field.outerSize().x * 0.99f;
                        {
                            deg = -Math.PI / 2 - rand.nextFloat(0.66f);
                            velDeg = deg;
                        }
                    }

                    pos.y = field.size().y + rand.nextFloat(field.size().y) + spec.size();
                    break;
                }

                case EnemyStateAppearanceType.CENTER:
                {
                    pos.x = 0;
                    pos.y = field.outerSize().y * 0.99f + spec.size();
                    {
                        deg = 0;
                        velDeg = deg;
                    }

                    break;
                }
            }

            ppos.x = pos.x;
            ppos.y = pos.y;
            {
                vel.y = 0;
                vel.x = vel.y;
            }

            speed = 0;
            if ((appType == EnemyStateAppearanceType.CENTER) || checkFrontClear(true))
                return true;
        }

        return false;
    }

    public bool checkFrontClear(bool checkCurrentPos = false)
    {
        int si = 1;
        if (checkCurrentPos)
            si = 0;
        for (int i = si; i < 5; i++)
        {
            float cx = pos.x + GameMath.sin(deg) * i * spec.size();
            float cy = pos.y + GameMath.cos(deg) * i * spec.size();
            if (field.getBlock_2(cx, cy) >= 0)
                return false;
            if (enemies.checkHitShip(cx, cy, enemy, true) != null)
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
                destroyedEdge(GameMath.integer((GameMath.sqrt(spec.size()) * 27.0f / (explodeItv * 0.1f + 1))));
            }
        }

        damaged = false;
        if (damagedCnt > 0)
            damagedCnt--;
        bool alive = false;
        for (int i = 0; i < spec.turretGroupNum; i++)
            if (turretGroup[i].move(pos, deg))
                alive = true;
        for (int i = 0; i < spec.movingTurretGroupNum; i++)
            movingTurretGroup[i].move(pos, deg);
        if ((destroyedCnt < 0) && (!alive))
            return destroyed();
        return true;
    }

    public bool checkCollision(float x, float y, Collidable c, Shot shot)
    {
        float ox = GameMath.fabs(pos.x - x);
        float oy = GameMath.fabs(pos.y - y);
        if (ox + oy > spec.size() * 2)
            return false;
        for (int i = 0; i < spec.turretGroupNum; i++)
            if (turretGroup[i].checkCollision(x, y, c, shot))
                return true;
        if (spec.bridgeShape.checkCollision(ox, oy, c))
        {
            addDamage(shot.damage(), shot);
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

    public void addDamage(int n, Shot shot = null)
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

    public bool destroyed(Shot shot = null)
    {
        float vz = 0;
        if (shot != null)
        {
            explodeVel.x = Shot.SPEED * GameMath.sin(shot.deg()) / 2;
            explodeVel.y = Shot.SPEED * GameMath.cos(shot.deg()) / 2;
            vz = 0;
        }
        else
        {
            {
                explodeVel.y = 0;
                explodeVel.x = explodeVel.y;
            }

            vz = 0.05f;
        }

        float ss = spec.size() * 1.5f;
        if (ss > 2)
            ss = 2;
        float sn = 0;
        if (spec.size() < 1)
            sn = spec.size();
        else
            sn = GameMath.sqrt(spec.size());
        if (sn > 3)
            sn = 3;
        for (int i = 0; i < sn * 8; i++)
        {
            Smoke s = smokes.getInstanceForced();
            s.set_7(pos, rand.nextSignedFloat(0.1f) + explodeVel.x, rand.nextSignedFloat(0.1f) + explodeVel.y, rand.nextFloat(vz), SmokeSmokeType.EXPLOSION, 32 + rand.nextInt(30), ss);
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
        float ty = NumIndicator.getTargetY();
        if (mp > 1)
        {
            NumIndicator ni = numIndicators.getInstanceForced();
            ni.set_4(sc, NumIndicatorIndicatorType.SCORE, 0.5f, pos);
            ni.addTarget(8, ty, NumIndicatorFlyingToType.RIGHT, 1, 0.5f, sc, 40);
            ni.addTarget(11, ty, NumIndicatorFlyingToType.RIGHT, 0.5f, 0.75f, GameMath.integer((sc * mp)), 30);
            ni.addTarget(13, ty, NumIndicatorFlyingToType.RIGHT, 0.25f, 1, GameMath.integer((sc * mp * stageManager.rankMultiplier())), 20);
            ni.addTarget(12, -8, NumIndicatorFlyingToType.BOTTOM, 0.5f, 0.1f, GameMath.integer((sc * mp * stageManager.rankMultiplier())), 40);
            ni.gotoNextTarget();
            ni = numIndicators.getInstanceForced();
            int mn = GameMath.integer((mp * 1000));
            ni.set_4(mn, NumIndicatorIndicatorType.MULTIPLIER, 0.7f, pos);
            ni.addTarget(10.5f, ty, NumIndicatorFlyingToType.RIGHT, 0.5f, 0.2f, mn, 70);
            ni.gotoNextTarget();
            ni = numIndicators.getInstanceForced();
            int rn = GameMath.integer((stageManager.rankMultiplier() * 1000));
            ni.set_5(rn, NumIndicatorIndicatorType.MULTIPLIER, 0.4f, 11, 8);
            ni.addTarget(13, ty, NumIndicatorFlyingToType.RIGHT, 0.5f, 0.2f, rn, 40);
            ni.gotoNextTarget();
            scoreReel.addActualScore(GameMath.integer((sc * mp * stageManager.rankMultiplier())));
        }
        else
        {
            NumIndicator ni = numIndicators.getInstanceForced();
            ni.set_4(sc, NumIndicatorIndicatorType.SCORE, 0.3f, pos);
            ni.addTarget(11, ty, NumIndicatorFlyingToType.RIGHT, 1.5f, 0.2f, sc, 40);
            ni.addTarget(13, ty, NumIndicatorFlyingToType.RIGHT, 0.25f, 0.25f, GameMath.integer((sc * stageManager.rankMultiplier())), 20);
            ni.addTarget(12, -8, NumIndicatorFlyingToType.BOTTOM, 0.5f, 0.1f, GameMath.integer((sc * stageManager.rankMultiplier())), 40);
            ni.gotoNextTarget();
            ni = numIndicators.getInstanceForced();
            int rn = GameMath.integer((stageManager.rankMultiplier() * 1000));
            ni.set_5(rn, NumIndicatorIndicatorType.MULTIPLIER, 0.4f, 11, 8);
            ni.addTarget(13, ty, NumIndicatorFlyingToType.RIGHT, 0.5f, 0.2f, rn, 40);
            ni.gotoNextTarget();
            scoreReel.addActualScore(GameMath.integer((sc * stageManager.rankMultiplier())));
        }
    }

    public void destroyedEdge(int n)
    {
        SoundManager.playSe("explode.wav");
        int sn = n;
        if (sn > 48)
            sn = 48;
        List<Vector> spp = ((BaseShape)spec.shape.shape()).pointPos();
        List<float> spd = ((BaseShape)spec.shape.shape()).pointDeg();
        int si = rand.nextInt(spp.Count);
        edgePos.x = spp[si].x * spec.size() + pos.x;
        edgePos.y = spp[si].y * spec.size() + pos.y;
        float ss = spec.size() * 0.5f;
        if (ss > 1)
            ss = 1;
        for (int i = 0; i < sn; i++)
        {
            Smoke s = smokes.getInstanceForced();
            float sr = rand.nextFloat(0.5f);
            float sd = spd[si] + rand.nextSignedFloat(0.2f);
            s.set_7(edgePos, GameMath.sin(sd) * sr, GameMath.cos(sd) * sr, -0.004f, SmokeSmokeType.EXPLOSION, 75 + rand.nextInt(25), ss);
            for (int j = 0; j < 2; j++)
            {
                Spark sp = sparks.getInstanceForced();
                sp.set(edgePos, GameMath.sin(sd) * sr * 2, GameMath.cos(sd) * sr * 2, 0.5f + rand.nextFloat(0.5f), 0.5f + rand.nextFloat(0.5f), 0, 30 + rand.nextInt(30));
            }

            if (i % 2 == 0)
            {
                SparkFragment sf = sparkFragments.getInstanceForced();
                sf.set(edgePos, GameMath.sin(sd) * sr * 0.5f, GameMath.cos(sd) * sr * 0.5f, 0.06f + rand.nextFloat(0.07f), (0.2f + rand.nextFloat(0.1f)));
            }
        }
    }

    public void removeTurrets()
    {
        for (int i = 0; i < spec.turretGroupNum; i++)
            turretGroup[i].remove();
        for (int i = 0; i < spec.movingTurretGroupNum; i++)
            movingTurretGroup[i].remove();
    }

    public void draw(List<float> model, List<float> color = null)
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
            spec.destroyedShape.draw(model, color, GlBlend.SrcAlphaOne);
        else if (!damaged)
            spec.shape.draw(model, null, GlBlend.SrcAlphaOne);
        else
            spec.damagedShape.draw(model, null, GlBlend.SrcAlphaOne);
        if (destroyedCnt < 0)
            spec.bridgeShape.draw(Transform.Scale(model, spec.shape.size(), spec.shape.size(), spec.shape.size()), null, GlBlend.SrcAlphaOne);
        model = parent1;
        if (destroyedCnt >= 0)
            return;
        for (int i = 0; i < spec.turretGroupNum; i++)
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
    public bool move(EnemyState es);
    public void draw(List<float> model, EnemyState es, List<float> color = null);
    public int score();
    public bool isBoss();
}

class EnemySpec
{
    // TODO(tcs): give kind a value
    public EnemySpecKind kind;
    public static GunroarRand rand = Gunroarnew Rand { };
    public required Field field;
    public required Ship ship;
    public required SparkPool sparks;
    public required SmokePool smokes;
    public required FragmentPool fragments;
    public required WakePool wakes;
    public int shield = 0;
    public float _size = 0;
    public float distRatio = 0;
    // TODO(tcs): fill this list: every item needs a value
    public List<TurretGroupSpec> turretGroupSpec = [];
    public int turretGroupNum = 0;
    // TODO(tcs): fill this list: every item needs a value
    public List<MovingTurretGroupSpec> movingTurretGroupSpec = [];
    public int movingTurretGroupNum = 0;
    // TODO(tcs): give shape a value
    public EnemyShape shape;
    // TODO(tcs): give damagedShape a value
    public EnemyShape damagedShape;
    // TODO(tcs): give destroyedShape a value
    public EnemyShape destroyedShape;
    // TODO(tcs): give bridgeShape a value
    public EnemyShape bridgeShape;
    public int type = 0;
    public static void setRandSeed(int seed)
    {
        rand.setSeed(seed);
    }

    public static EnemySpec Make(Field field, Ship ship, SparkPool sparks, SmokePool smokes, FragmentPool fragments, WakePool wakes)
    {
        var enemySpec = new EnemySpec
        {
            field = field,
            ship = ship,
            sparks = sparks,
            smokes = smokes,
            fragments = fragments,
            wakes = wakes,
        };
        for (int index2 = 0; index2 < EnemyState.TURRET_GROUP_MAX; index2++)
        {
            enemySpec.turretGroupSpec[index2] = TurretGroupSpec.Make();
        }
        for (int index3 = 0; index3 < EnemyState.MOVING_TURRET_GROUP_MAX; index3++)
        {
            enemySpec.movingTurretGroupSpec[index3] = MovingTurretGroupSpec.Make();
        }
        enemySpec.distRatio = 0;
        enemySpec.shield = 1;
        enemySpec._size = 1;
        return enemySpec;
    }

    public void set(int type)
    {
        this.type = type;
        _size = 1;
        distRatio = 0;
        {
            movingTurretGroupNum = 0;
            turretGroupNum = movingTurretGroupNum;
        }
    }

    public TurretGroupSpec getTurretGroupSpec()
    {
        turretGroupNum++;
        turretGroupSpec[turretGroupNum - 1].init();
        return turretGroupSpec[turretGroupNum - 1];
    }

    public MovingTurretGroupSpec getMovingTurretGroupSpec()
    {
        movingTurretGroupNum++;
        movingTurretGroupSpec[movingTurretGroupNum - 1].init();
        return movingTurretGroupSpec[movingTurretGroupNum - 1];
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

    public bool move(EnemyState es)
    {
        return kind.move(es);
    }

    public void draw(List<float> model, EnemyState es, List<float> color = null)
    {
        kind.draw(model, es, color);
    }

    // TODO(tcs): make this property two methods, or a field
    public float size()
    {
        get
        {
            return _size;
        }

        set
        {
            _size = value;
            // TODO(tcs): size is a method now: set it with a method of its own
            if (shape != null)
                shape.size() = _size;
            // TODO(tcs): size is a method now: set it with a method of its own
            if (damagedShape != null)
                damagedShape.size() = _size;
            // TODO(tcs): size is a method now: set it with a method of its own
            if (destroyedShape != null)
                destroyedShape.size() = _size;
            if (bridgeShape != null)
            {
                float s = 0.9f;
                // TODO(tcs): size is a method now: set it with a method of its own
                bridgeShape.size() = s * (1 - distRatio);
            }
        }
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

interface HasAppearType
{
    public bool setFirstState(EnemyState es, int appType);
}

class SmallShipEnemySpec : EnemySpecKind, HasAppearType
{
    public required EnemySpec spec;
    public int movementType = 0;
    public float accel = 0;
    public float maxSpeed = 0;
    public float staySpeed = 0;
    public int moveDuration = 0;
    public int stayDuration = 0;
    public float speed = 0;
    public float turnDeg = 0;
    public static SmallShipEnemySpec Make(Field field, Ship ship, SparkPool sparks, SmokePool smokes, FragmentPool fragments, WakePool wakes)
    {
        var smallShipEnemySpec = new SmallShipEnemySpec { spec = EnemySpec.Make(field, ship, sparks, smokes, fragments, wakes) };
        smallShipEnemySpec.spec.kind = smallShipEnemySpec;
        smallShipEnemySpec.movementType = 0;
        {
            smallShipEnemySpec.staySpeed = 0;
            smallShipEnemySpec.maxSpeed = smallShipEnemySpec.staySpeed;
            smallShipEnemySpec.accel = smallShipEnemySpec.maxSpeed;
        }
        {
            smallShipEnemySpec.stayDuration = 1;
            smallShipEnemySpec.moveDuration = smallShipEnemySpec.stayDuration;
        }
        {
            smallShipEnemySpec.turnDeg = 0;
            smallShipEnemySpec.speed = smallShipEnemySpec.turnDeg;
        }
        return smallShipEnemySpec;
    }

    public void setParam(float rank, GunroarRand rand)
    {
        spec.set(EnemySpecEnemyType.SMALL);
        spec.shape = EnemyShape.Make(EnemyShapeEnemyShapeType.SMALL);
        spec.damagedShape = EnemyShape.Make(EnemyShapeEnemyShapeType.SMALL_DAMAGED);
        spec.bridgeShape = EnemyShape.Make(EnemyShapeEnemyShapeType.SMALL_BRIDGE);
        movementType = rand.nextInt(2);
        float sr = rand.nextFloat(rank * 0.8f);
        if (sr > 25)
            sr = 25;
        switch (movementType)
        {
            case SmallShipEnemySpecMoveType.STOPANDGO:
            {
                spec.distRatio = 0.5f;
                // TODO(tcs): size is a method now: set it with a method of its own
                spec.size() = 0.47f + rand.nextFloat(0.1f);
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
                // TODO(tcs): size is a method now: set it with a method of its own
                spec.size() = 0.5f + rand.nextFloat(0.1f);
                speed = 0.036f * (1.0f + sr);
                turnDeg = 0.02f + rand.nextSignedFloat(0.04f);
                break;
            }
        }

        spec.shield = 1;
        TurretGroupSpec tgs = spec.getTurretGroupSpec();
        tgs.turretSpec.setParam_3(rank - sr * 0.5f, TurretSpecTurretType.SMALL, rand);
    }

    public bool setFirstState(EnemyState es, int appType)
    {
        es.setSpec(spec);
        if (!es.setAppearancePos(spec.field, spec.ship, EnemySpec.rand, appType))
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
        }

        return true;
    }

    public bool move(EnemyState es)
    {
        if (!es.move())
            return false;
        switch (movementType)
        {
            case SmallShipEnemySpecMoveType.STOPANDGO:
            {
                es.pos.x = es.pos.x + (GameMath.sin(es.velDeg) * es.speed);
                es.pos.y = es.pos.y + (GameMath.cos(es.velDeg) * es.speed);
                es.pos.y = es.pos.y - (spec.field.lastScrollY());
                if (es.pos.y <= -spec.field.outerSize().y)
                    return false;
                if ((spec.field.getBlock_1(es.pos) >= 0) || (!spec.field.checkInOuterHeightField(es.pos)))
                {
                    es.velDeg = es.velDeg + (Math.PI);
                    es.pos.x = es.pos.x + (GameMath.sin(es.velDeg) * es.speed * 2);
                    es.pos.y = es.pos.y + (GameMath.cos(es.velDeg) * es.speed * 2);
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
                }

                break;
            }

            case SmallShipEnemySpecMoveType.CHASE:
            {
                es.pos.x = es.pos.x + (GameMath.sin(es.velDeg) * speed);
                es.pos.y = es.pos.y + (GameMath.cos(es.velDeg) * speed);
                es.pos.y = es.pos.y - (spec.field.lastScrollY());
                if (es.pos.y <= -spec.field.outerSize().y)
                    return false;
                if ((spec.field.getBlock_1(es.pos) >= 0) || (!spec.field.checkInOuterHeightField(es.pos)))
                {
                    es.velDeg = es.velDeg + (Math.PI);
                    es.pos.x = es.pos.x + (GameMath.sin(es.velDeg) * es.speed * 2);
                    es.pos.y = es.pos.y + (GameMath.cos(es.velDeg) * es.speed * 2);
                }

                float ad = 0;
                Vector shipPos = spec.ship.nearPos(es.pos);
                if (shipPos.dist_1(es.pos) < 0.1f)
                    ad = 0;
                else
                    ad = GameMath.atan2(shipPos.x - es.pos.x, shipPos.y - es.pos.y);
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
        }

        float od = es.velDeg - es.deg;
        od = GameMath.normalizeDeg(od);
        es.deg = es.deg + (od * 0.05f);
        es.deg = GameMath.normalizeDeg(es.deg);
        if ((es.cnt % 6 == 0) && (es.speed >= 0.03f))
            spec.shape.addWake(spec.wakes, es.pos, es.deg, es.speed);
        return true;
    }

    public void draw(List<float> model, EnemyState es, List<float> color = null)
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

class ShipEnemySpec : EnemySpecKind, HasAppearType
{
    public required EnemySpec spec;
    public const int SINK_INTERVAL = 120;
    public float speed = 0;
    public float degVel = 0;
    public int shipClass = 0;
    public static ShipEnemySpec Make(Field field, Ship ship, SparkPool sparks, SmokePool smokes, FragmentPool fragments, WakePool wakes)
    {
        var shipEnemySpec = new ShipEnemySpec { spec = EnemySpec.Make(field, ship, sparks, smokes, fragments, wakes) };
        shipEnemySpec.spec.kind = shipEnemySpec;
        {
            shipEnemySpec.degVel = 0;
            shipEnemySpec.speed = shipEnemySpec.degVel;
        }
        return shipEnemySpec;
    }

    public void setParam(float rank, int cls, GunroarRand rand)
    {
        shipClass = cls;
        spec.set(EnemySpecEnemyType.LARGE);
        spec.shape = EnemyShape.Make(EnemyShapeEnemyShapeType.MIDDLE);
        spec.damagedShape = EnemyShape.Make(EnemyShapeEnemyShapeType.MIDDLE_DAMAGED);
        spec.destroyedShape = EnemyShape.Make(EnemyShapeEnemyShapeType.MIDDLE_DESTROYED);
        spec.bridgeShape = EnemyShape.Make(EnemyShapeEnemyShapeType.MIDDLE_BRIDGE);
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
                // TODO(tcs): size is a method now: set it with a method of its own
                spec.size() = sz;
                speed = 0.015f + rand.nextSignedFloat(0.005f);
                degVel = 0.005f + rand.nextSignedFloat(0.003f);
                switch (rand.nextInt(3))
                {
                    case 0:
                    {
                        mainTurretNum = GameMath.integer((spec.size() * (1 + rand.nextSignedFloat(0.25f)) + 1));
                        break;
                    }

                    case 1:
                    {
                        subTurretNum = GameMath.integer((spec.size() * 1.6f * (1 + rand.nextSignedFloat(0.5f)) + 2));
                        break;
                    }

                    case 2:
                    {
                        mainTurretNum = GameMath.integer((spec.size() * (0.5f + rand.nextSignedFloat(0.12f)) + 1));
                        movingTurretRatio = 0.5f + rand.nextFloat(0.25f);
                        rk = rank * (1 - movingTurretRatio);
                        movingTurretRatio = movingTurretRatio * (2);
                        break;
                    }
                }

                break;
            }

            case ShipEnemySpecShipClass.LARGE:
            {
                float sz = 2.5f + rank / 24 + rand.nextFloat(rank / 24);
                float ms = 3 + rand.nextFloat(1);
                if (sz > ms)
                    sz = ms;
                // TODO(tcs): size is a method now: set it with a method of its own
                spec.size() = sz;
                speed = 0.01f + rand.nextSignedFloat(0.005f);
                degVel = 0.003f + rand.nextSignedFloat(0.002f);
                mainTurretNum = GameMath.integer((spec.size() * (0.7f + rand.nextSignedFloat(0.2f)) + 1));
                subTurretNum = GameMath.integer((spec.size() * 1.6f * (0.7f + rand.nextSignedFloat(0.33f)) + 2));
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
                // TODO(tcs): size is a method now: set it with a method of its own
                spec.size() = sz;
                speed = spec.ship.scrollSpeedBase() + 0.0025f + rand.nextSignedFloat(0.001f);
                degVel = 0.003f + rand.nextSignedFloat(0.002f);
                mainTurretNum = GameMath.integer((spec.size() * 0.8f * (1.5f + rand.nextSignedFloat(0.4f)) + 2));
                subTurretNum = GameMath.integer((spec.size() * 0.8f * (2.4f + rand.nextSignedFloat(0.6f)) + 2));
                movingTurretRatio = 0.2f + rand.nextFloat(0.3f);
                rk = rank * (1 - movingTurretRatio);
                movingTurretRatio = movingTurretRatio * (2.5f);
                break;
            }
        }

        spec.shield = GameMath.integer((spec.size() * 10));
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
                    tgs.offset.y = -spec.size() * (0.9f + rand.nextSignedFloat(0.05f));
                }

                if (rearMainTurretNum > 0)
                {
                    TurretGroupSpec tgs = spec.getTurretGroupSpec();
                    tgs.turretSpec.setParam_3(mainTurretRank, TurretSpecTurretType.MAIN, rand);
                    tgs.num = rearMainTurretNum;
                    tgs.alignType = TurretGroupSpecAlignType.STRAIGHT;
                    tgs.offset.y = spec.size() * (0.9f + rand.nextSignedFloat(0.05f));
                }

                TurretSpec pts = null;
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
                        else
                        {
                            tgs.turretSpec.setParam_1(pts);
                        }

                        tgs.num = tn;
                        tgs.alignType = TurretGroupSpecAlignType.ROUND;
                        tgs.alignDeg = ad;
                        ad = ad + (Math.PI / 2);
                        tgs.alignWidth = Math.PI / 6 + rand.nextFloat(Math.PI / 8);
                        tgs.radius = spec.size() * 0.75f;
                        tgs.distRatio = spec.distRatio;
                    }
                }
            }
            else
            {
                mainTurretRank = mainTurretRank * (2.5f);
                subTurretRank = subTurretRank * (2);
                TurretSpec pts = null;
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
                            pts.setBossSpec();
                        }
                        else
                        {
                            tgs.turretSpec.setParam_1(pts);
                        }

                        tgs.num = tn;
                        tgs.alignType = TurretGroupSpecAlignType.ROUND;
                        tgs.alignDeg = ad;
                        ad = ad + (Math.PI / 2);
                        tgs.alignWidth = Math.PI / 6 + rand.nextFloat(Math.PI / 8);
                        tgs.radius = spec.size() * 0.45f;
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
                            pts.setBossSpec();
                        }
                        else
                        {
                            tgs.turretSpec.setParam_1(pts);
                        }

                        tgs.num = tn[idx];
                        tgs.alignType = TurretGroupSpecAlignType.ROUND;
                        tgs.alignDeg = ad[i];
                        tgs.alignWidth = Math.PI / 7 + rand.nextFloat(Math.PI / 9);
                        tgs.radius = spec.size() * 0.75f;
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

    public bool setFirstState(EnemyState es, int appType)
    {
        es.setSpec(spec);
        if (!es.setAppearancePos(spec.field, spec.ship, EnemySpec.rand, appType))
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

    public bool move(EnemyState es)
    {
        if (es.destroyedCnt >= SINK_INTERVAL)
            return false;
        if (!es.move())
            return false;
        es.pos.x = es.pos.x + (GameMath.sin(es.deg) * es.speed);
        es.pos.y = es.pos.y + (GameMath.cos(es.deg) * es.speed);
        es.pos.y = es.pos.y - (spec.field.lastScrollY());
        if (((es.pos.x <= -spec.field.outerSize().x - spec.size()) || (es.pos.x >= spec.field.outerSize().x + spec.size())) || (es.pos.y <= -spec.field.outerSize().y - spec.size()))
            return false;
        if (es.pos.y > spec.field.outerSize().y * 2.2f + spec.size())
            es.pos.y = spec.field.outerSize().y * 2.2f + spec.size();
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
            if (spec.ship.higherPos().y > es.pos.y)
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
            spec.shape.addWake(spec.wakes, es.pos, es.deg, es.speed);
        return true;
    }

    public void draw(List<float> model, EnemyState es, List<float> color = null)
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
    public required EnemySpec spec;
    public static PlatformEnemySpec Make(Field field, Ship ship, SparkPool sparks, SmokePool smokes, FragmentPool fragments, WakePool wakes)
    {
        var platformEnemySpec = new PlatformEnemySpec { spec = EnemySpec.Make(field, ship, sparks, smokes, fragments, wakes) };
        platformEnemySpec.spec.kind = platformEnemySpec;
        return platformEnemySpec;
    }

    public void setParam(float rank, GunroarRand rand)
    {
        spec.set(EnemySpecEnemyType.PLATFORM);
        spec.shape = EnemyShape.Make(EnemyShapeEnemyShapeType.PLATFORM);
        spec.damagedShape = EnemyShape.Make(EnemyShapeEnemyShapeType.PLATFORM_DAMAGED);
        spec.destroyedShape = EnemyShape.Make(EnemyShapeEnemyShapeType.PLATFORM_DESTROYED);
        spec.bridgeShape = EnemyShape.Make(EnemyShapeEnemyShapeType.PLATFORM_BRIDGE);
        spec.distRatio = 0;
        // TODO(tcs): size is a method now: set it with a method of its own
        spec.size() = 1 + rank / 30 + rand.nextFloat(rank / 30);
        float ms = 1 + rand.nextFloat(0.25f);
        // TODO(tcs): size is a method now: set it with a method of its own
        if (spec.size() > ms)
            spec.size() = ms;
        int mainTurretNum = 0;
        int frontTurretNum = 0;
        int sideTurretNum = 0;
        float rk = rank;
        float movingTurretRatio = 0;
        switch (rand.nextInt(3))
        {
            case 0:
            {
                frontTurretNum = GameMath.integer((spec.size() * (2 + rand.nextSignedFloat(0.5f)) + 1));
                movingTurretRatio = 0.33f + rand.nextFloat(0.46f);
                rk = rk * ((1 - movingTurretRatio));
                movingTurretRatio = movingTurretRatio * (2.5f);
                break;
            }

            case 1:
            {
                frontTurretNum = GameMath.integer((spec.size() * (0.5f + rand.nextSignedFloat(0.2f)) + 1));
                sideTurretNum = GameMath.integer((spec.size() * (0.5f + rand.nextSignedFloat(0.2f)) + 1)) * 2;
                break;
            }

            case 2:
            {
                mainTurretNum = GameMath.integer((spec.size() * (1 + rand.nextSignedFloat(0.33f)) + 1));
                break;
            }
        }

        spec.shield = GameMath.integer((spec.size() * 20));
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
            tgs.radius = spec.size() * 0.7f;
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
            tgs.radius = spec.size() * 0.8f;
            tgs.distRatio = spec.distRatio;
        }

        sideTurretNum = sideTurretNum / (2);
        if (sideTurretNum > 0)
        {
            TurretSpec pts = null;
            for (int i = 0; i < 2; i++)
            {
                TurretGroupSpec tgs = spec.getTurretGroupSpec();
                if (i == 0)
                {
                    tgs.turretSpec.setParam_3(subTurretRank, TurretSpecTurretType.SUB, rand);
                    pts = tgs.turretSpec;
                }
                else
                {
                    tgs.turretSpec.setParam_1(pts);
                }

                tgs.num = sideTurretNum;
                tgs.alignType = TurretGroupSpecAlignType.ROUND;
                tgs.alignDeg = Math.PI / 2 - Math.PI * i;
                tgs.alignWidth = Math.PI / 5 + rand.nextFloat(Math.PI / 6);
                tgs.radius = spec.size() * 0.75f;
                tgs.distRatio = spec.distRatio;
            }
        }

        if (movingTurretRatio > 0)
        {
            spec.addMovingTurret(rank * movingTurretRatio);
        }
    }

    public bool setFirstState(EnemyState es, float x, float y, float d)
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

    public bool move(EnemyState es)
    {
        if (!es.move())
            return false;
        es.pos.y = es.pos.y - (spec.field.lastScrollY());
        if (es.pos.y <= -spec.field.outerSize().y)
            return false;
        return true;
    }

    public void draw(List<float> model, EnemyState es, List<float> color = null)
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
    public required ActorPool<Enemy> pool;
    public required List<Enemy> actor;
    // TODO(tcs): this is no TinyC#: type object
    public static EnemyPool Make(int n, List<object> args)
    {
        var itsPool = ActorPool<Enemy>.Make(n, args, () => new Enemy { });
        var enemyPool = new EnemyPool { pool = itsPool, actor = itsPool.actor };
        foreach (var e in enemyPool.actor)
            e.setEnemyPool(enemyPool);
        return enemyPool;
    }

    public Enemy getInstance()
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

    public void setStageManager(StageManager stageManager)
    {
        foreach (var e in actor)
            e.setStageManager(stageManager);
    }

    public void checkShotHit(Vector pos, Collidable shape, Shot shot = null)
    {
        foreach (var e in actor)
            if (e.exists)
                e.checkShotHit(pos, shape, shot);
    }

    public Enemy checkHitShip(float x, float y, Enemy deselection = null, bool largeOnly = false)
    {
        foreach (var e in actor)
            if (e.exists && (e != deselection))
                if (e.checkHitShip(x, y, largeOnly))
                    return e;
        return null;
    }

    public bool hasBoss()
    {
        foreach (var e in actor)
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
