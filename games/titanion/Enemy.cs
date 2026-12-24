// Copyright 2006 Kenta Cho. Some rights reserved.
using Lub;

class EnemyPool
{
    public required ActorPool<Enemy> pool;
    public required List<Enemy> actors;
    public static EnemyPool Make(int n)
    {
        var itsPool = ActorPool<Enemy>.Make(n, null, () => new Enemy { });
        return new EnemyPool { pool = itsPool, actors = itsPool.actors };
    }

    public Enemy getInstance()
    {
        return pool.getInstance();
    }

    public void move_0()
    {
        pool.move_0();
    }

    public void clear()
    {
        pool.clear();
    }

    public static bool trailEffect = false;
    // TODO(tcs): give _field a value
    public Field _field;
    public Enemy getNearestEnemy(Vector p)
    {
        float dst = 99999;
        Enemy ne = null;
        foreach (var e in actors)
        {
            if ((((e.exists)) && (((!((e.isBeingCaptured_0())))))))
                if (_field.calcCircularDist_2(e.pos(), p) < dst)
                {
                    dst = _field.calcCircularDist_2(e.pos(), p);
                    ne = e;
                }
        }

        return ne;
    }

    public Enemy getNearestMiddleEnemy(Vector p)
    {
        float dst = 99999;
        Enemy ne = null;
        foreach (var e in actors)
        {
            // TODO(tcs): a question about the kind of a class: a union, an enum of kinds or a method of an interface
            if ((((e.exists)) && (((!((e.isBeingCaptured_0())))))))
                if (((e.spec.kind is MiddleEnemySpec ? (MiddleEnemySpec)e.spec.kind : null)) != null)
                    if (_field.calcCircularDist_2(e.pos(), p) < dst)
                    {
                        dst = _field.calcCircularDist_2(e.pos(), p);
                        ne = e;
                    }
        }

        return ne;
    }

    public bool checkShotHit(Vector p, float deg, float widthRatio = 1.0f)
    {
        Enemy e = getNearestEnemy(p);
        if ((e) != null)
        {
            float ox = _field.normalizeX(e.pos().x - p.x);
            float oy = e.pos().y - p.y;
            if (((GameMath.fabs(ox) < 1.0f * e.state.size.x)) && ((GameMath.fabs(oy) < 1.0f * e.state.size.y * widthRatio)))
            {
                e.hitShot_1(deg);
                return true;
            }
        }

        return false;
    }

    public bool checkBulletHit(Vector p, Vector pp)
    {
        bool hitf = false;
        foreach (var e in actors)
        {
            if ((((e.exists)) && ((e.isCaptured_0()))))
                if (_field.checkHitDist_4(e.pos(), p, pp, EnemySpec.BULLET_HIT_WIDTH))
                {
                    e.hitCaptured_0();
                    hitf = true;
                }
        }

        return hitf;
    }

    public bool checkEnemyHit_2(Vector p, Vector size)
    {
        bool hitf = false;
        foreach (var e in actors)
        {
            if ((((e.exists)) && ((e.isCaptured_0()))))
            {
                float ox = _field.normalizeX(e.pos().x - p.x);
                float oy = e.pos().y - p.y;
                if (((GameMath.fabs(ox) < 0.5f * (e.state.size.x + size.x))) && ((GameMath.fabs(oy) < 0.5f * (e.state.size.y + size.y))))
                {
                    e.hitCaptured_0();
                    hitf = true;
                }
            }
        }

        return hitf;
    }

    public bool checkMiddleEnemyExists(float x, float px)
    {
        foreach (var e in actors)
        {
            // TODO(tcs): a question about the kind of a class: a union, an enum of kinds or a method of an interface
            if ((((e.exists)) && (((!((e.isBeingCaptured_0())))))))
                if (((e.spec.kind is MiddleEnemySpec ? (MiddleEnemySpec)e.spec.kind : null)) != null)
                    if ((e.pos().x - x) * (e.pos().x - px) < 0)
                        return true;
        }

        return false;
    }

    public int num()
    {
        int n = 0;
        foreach (var e in actors)
            if ((((e.exists)) && (((!((e.isCaptured_0())))))))
                n++;
        return n;
    }

    public int numInAttack()
    {
        int n = 0;
        foreach (var e in actors)
            if ((((e.exists)) && ((e.isInAttack_0()))))
                n++;
        return n;
    }

    public int numInScreen()
    {
        int n = 0;
        foreach (var e in actors)
            if ((((e.exists)) && ((e.isInScreen_0()))))
                n++;
        return n;
    }

    public int numBeforeAlign()
    {
        int n = 0;
        foreach (var e in actors)
            if ((((e.exists)) && ((e.beforeAlign_0()))))
                n++;
        return n;
    }

    public void drawFront(List<float> model, List<float> color, Blend? blend)
    {
        if (trailEffect)
            foreach (var a in actors)
                if (((a.exists)) && ((a.state.pos.y <= _field.size().y * 1.5f)))
                    a.drawTrails_0(model, color, blend);
        foreach (var a in actors)
            if (((a.exists)) && ((a.state.pos.y <= _field.size().y * 1.5f)))
                a.draw_0(model, color, blend);
    }

    public void drawBack(List<float> model, List<float> color, Blend? blend)
    {
        if (trailEffect)
            foreach (var a in actors)
                if (((((a.exists)) && ((a.state.pos.y > _field.size().y * 1.5f)))) && (((((a.state.pos.x <= _field.circularDistance() / 4)) && ((a.state.pos.x >= -_field.circularDistance() / 4))))))
                    a.drawTrails_0(model, color, blend);
        foreach (var a in actors)
            if (((((a.exists)) && ((a.state.pos.y > _field.size().y * 1.5f)))) && (((((a.state.pos.x <= _field.circularDistance() / 4)) && ((a.state.pos.x >= -_field.circularDistance() / 4))))))
                a.draw_0(model, color, blend);
    }

    public void drawPillarBack(List<float> model, List<float> color, Blend? blend)
    {
        if (trailEffect)
            foreach (var a in actors)
                if (((((a.exists)) && ((a.state.pos.y > _field.size().y * 1.5f)))) && (((((a.state.pos.x > _field.circularDistance() / 4)) || ((a.state.pos.x < -_field.circularDistance() / 4))))))
                    a.drawTrails_0(model, color, blend);
        foreach (var a in actors)
            if (((((a.exists)) && ((a.state.pos.y > _field.size().y * 1.5f)))) && (((((a.state.pos.x > _field.circularDistance() / 4)) || ((a.state.pos.x < -_field.circularDistance() / 4))))))
                a.draw_0(model, color, blend);
    }

    public Field field(Field v)
    {
        _field = v;
        return _field;
    }
}

class Enemy
{
    public bool exists = false;
    // TODO(tcs): give state a value
    public EnemyState state;
    // TODO(tcs): give spec a value
    public EnemySpec spec;
    public bool getExists()
    {
        return exists;
    }

    public void setExists(bool v)
    {
        exists = v;
    }

    // TODO(tcs): this is no TinyC#: type object
    public void init_1(List<object> args)
    {
        state = EnemyState.Make();
        state.enemy = this;
    }

    public void set_5(EnemySpec spec, float x, float y, float deg, float speed)
    {
        this.spec = spec;
        set_4(x, y, deg, speed);
    }

    public void set_4(float x, float y, float deg, float speed)
    {
        state.clear();
        state.pos.x = x;
        state.pos.y = y;
        state.deg = deg;
        state.speed = speed;
        spec.set_1(state);
        exists = true;
    }

    public void move_0()
    {
        if (!((spec.move_1(state))))
            remove();
    }

    public void remove()
    {
        exists = false;
    }

    public void draw_0(List<float> model, List<float> color, Blend? blend)
    {
        spec.draw_1(model, color, blend, state);
    }

    public void setSmallEnemyState(float baseSpeed, float angVel, int waitCnt, int appPattern, float er = 0, float ed = 0, bool gd = false, float fireIntervalRatio = 0, Enemy firstEnemy = null)
    {
        {
            state.baseSpeed = baseSpeed;
            state.baseBaseSpeed = state.baseSpeed;
        }

        {
            state.angVel = angVel;
            state.baseAngVel = state.angVel;
        }

        state.waitCnt = waitCnt;
        state.ellipseRatio = er;
        state.ellipseDeg = ed;
        state.isGoingDownBeforeStandBy = gd;
        switch (appPattern)
        {
            case 0:
                state.phase = -200;
                break;
            case 1:
                state.phase = -100;
                break;
        }

        if ((firstEnemy) != null)
        {
            // TODO(tcs): this may not be there: take it out with is { } or is not { }
            // TODO(tcs): a question about the kind of a class: a union, an enum of kinds or a method of an interface
            ((spec.kind is SmallEnemySpec ? (SmallEnemySpec)spec.kind : null)).init_2(state, firstEnemy.state);
            state.isFirstEnemy = false;
        }
        else
        {
            spec.init_1(state);
            state.isFirstEnemy = true;
        }
    }

    public void setMiddleEnemyState(float baseSpeed, float angVel, float er = 0, float ed = 0)
    {
        {
            state.baseSpeed = baseSpeed;
            state.baseBaseSpeed = state.baseSpeed;
        }

        {
            state.angVel = angVel;
            state.baseAngVel = state.angVel;
        }

        state.ellipseRatio = er;
        state.ellipseDeg = ed;
        spec.init_1(state);
    }

    public void setGhostEnemyState(float x, float y, float deg, int cnt)
    {
        state.pos.x = x;
        state.pos.y = y;
        state.deg = deg;
        state.cnt = cnt;
    }

    public void hitShot_1(float deg = 0)
    {
        if (spec.hitShot_2(state, deg))
            remove();
    }

    public void hitCaptured_0()
    {
        // TODO(tcs): a question about the kind of a class: a union, an enum of kinds or a method of an interface
        SmallEnemySpec ses = (spec.kind is SmallEnemySpec ? (SmallEnemySpec)spec.kind : null);
        if ((ses) != null)
            spec.hitCaptured_1(state);
    }

    public void destroyed_0()
    {
        spec.destroyed_2(state);
        exists = false;
    }

    public bool isInAttack_0()
    {
        if (spec.isBeingCaptured_1(state))
            return false;
        return spec.isInAttack_1(state);
    }

    public bool isInScreen_0()
    {
        if (spec.isBeingCaptured_1(state))
            return false;
        return spec.isInScreen_1(state);
    }

    public bool isBeingCaptured_0()
    {
        return spec.isBeingCaptured_1(state);
    }

    public bool isCaptured_0()
    {
        // TODO(tcs): a question about the kind of a class: a union, an enum of kinds or a method of an interface
        GhostEnemySpec ges = (spec.kind is GhostEnemySpec ? (GhostEnemySpec)spec.kind : null);
        if ((ges) != null)
            return true;
        // TODO(tcs): a question about the kind of a class: a union, an enum of kinds or a method of an interface
        SmallEnemySpec ses = (spec.kind is SmallEnemySpec ? (SmallEnemySpec)spec.kind : null);
        if ((!(((ses) != null))))
            return false;
        return ses.isCaptured_1(state);
    }

    public bool beforeAlign_0()
    {
        if (spec.isBeingCaptured_1(state))
            return false;
        return spec.beforeAlign_1(state);
    }

    public void drawTrails_0(List<float> model, List<float> color, Blend? blend)
    {
        spec.drawTrails_1(model, color, blend, state);
    }

    public Vector pos()
    {
        return state.pos;
    }
}

class EnemyState
{
    public required string meshKey;
    public bool isInitialized = false;
    public required Vector pos;
    public float deg = 0;
    public float speed = 0;
    public const int TRAIL_NUM = 64;
    public const int TRAIL_INTERVAL = 8;
    public const int TURRET_MAX_NUM = 3;
    // TODO(tcs): fill this list: every item needs a value
    public List<TurretState> turretStates = [];
    // TODO(tcs): give enemy a value
    public Enemy enemy;
    public Vector vel = new Vector { };
    public Vector centerPos = new Vector { };
    public Vector centerVel = new Vector { };
    public Vector standByPos = new Vector { };
    public float baseBaseSpeed = 0;
    public float baseSpeed = 0;
    public float baseAngVel = 0;
    public float angVel = 0;
    public int waitCnt = 0;
    public int cnt = 0;
    public float ellipseRatio = 0;
    public float ellipseDeg = 0;
    public float shield = 0;
    public int phase = 0;
    public int phaseCnt = 0;
    public int nextPhaseCnt = 0;
    public int captureState = 0;
    public int captureIdx = 0;
    public bool isGoingDownBeforeStandBy = false;
    public Vector size = new Vector { };
    public Vector targetSize = new Vector { };
    public Vector sizeVel = new Vector { };
    // TODO(tcs): give trails a value
    public List<Trail> trails;
    public int trailIdx = 0;
    public bool trailLooped = false;
    public bool isFirstEnemy = false;
    public float anger = 0;
    public static EnemyState Make()
    {
        var enemyState = new EnemyState { meshKey = TokenState.nextMeshKey(), pos = new Vector { } };
        for (int i = 0; i < TURRET_MAX_NUM; i++)
            enemyState.turretStates[i] = TurretState.Make();
        enemyState.vel = new Vector { };
        enemyState.centerPos = new Vector { };
        enemyState.centerVel = new Vector { };
        enemyState.standByPos = new Vector { };
        enemyState.size = new Vector { };
        enemyState.targetSize = new Vector { };
        enemyState.sizeVel = new Vector { };
        // TODO(tcs): fill this list: every item needs a value
        enemyState.trails = [];
        for (int i = 0; i < TRAIL_NUM; i++)
            enemyState.trails[i] = Trail.Make();
        return enemyState;
    }

    public void clear()
    {
        foreach (var ts in turretStates)
            ts.clear();
        {
            vel.y = 0;
            vel.x = vel.y;
        }

        {
            centerPos.y = 0;
            centerPos.x = centerPos.y;
        }

        {
            centerVel.y = 0;
            centerVel.x = centerVel.y;
        }

        {
            standByPos.y = 0;
            standByPos.x = standByPos.y;
        }

        {
            baseSpeed = 0;
            baseBaseSpeed = baseSpeed;
        }

        {
            angVel = 0;
            baseAngVel = angVel;
        }

        waitCnt = 0;
        cnt = 0;
        ellipseRatio = 0;
        ellipseDeg = 0;
        shield = 0;
        phase = 0;
        {
            nextPhaseCnt = 0;
            phaseCnt = nextPhaseCnt;
        }

        captureState = 0;
        captureIdx = 0;
        isGoingDownBeforeStandBy = false;
        {
            size.y = 1;
            size.x = size.y;
        }

        {
            targetSize.y = 1;
            targetSize.x = targetSize.y;
        }

        {
            sizeVel.y = 0;
            sizeVel.x = sizeVel.y;
        }

        trailIdx = 0;
        trailLooped = false;
        isFirstEnemy = false;
        anger = 0;
        {
            pos.y = 0;
            pos.x = pos.y;
        }

        deg = 0;
        speed = 0;
        isInitialized = true;
    }

    public void move_0()
    {
        cnt++;
        anger = anger * (0.9995f);
    }

    public void recordTrail()
    {
        trails[trailIdx].set_4(pos.x, pos.y, deg, cnt);
        trailIdx++;
        if (trailIdx >= TRAIL_NUM)
        {
            trailIdx = 0;
            trailLooped = true;
        }
    }

    public void drawTrails_6(List<float> model, List<float> color, Blend? blend, EnemyShape s, float r, float g, float b, Vector size, Field field)
    {
        int ti = trailIdx;
        float a = 1.0f;
        for (int i = 0; i < GameMath.integer(TRAIL_NUM / TRAIL_INTERVAL); i++)
        {
            ti = ti - (TRAIL_INTERVAL);
            if (ti < 0)
            {
                if (trailLooped)
                    ti = ti + (TRAIL_NUM);
                else
                    break;
            }

            Trail t = trails[ti];
            color = [r * a, g * a, b * a, a * 0.66f];
            Vector3 p = field.calcCircularPos_1(t.pos);
            float cd = field.calcCircularDeg(t.pos.x);
            s.draw_5(model, color, blend, p, cd, t.deg, t.cnt, size);
            a = a * (0.7f);
        }
    }
}

class EnemySpec
{
    // TODO(tcs): give kind a value
    public EnemyKind kind;
    public Field field = null;
    public Shape shape = null;
    public static TitanionRand rand = Titanionnew Rand { };
    public static void setRandSeed(int seed)
    {
        rand.setSeed(seed);
    }

    public const float BULLET_HIT_WIDTH = 0.8f;
    public const float NEXT_PHASE_DIST = 5;
    public const int TURRET_MAX_NUM = 3;
    public BulletPool bullets = null;
    public Player player = null;
    public ParticlePool particles = null;
    public ParticlePool bonusParticles = null;
    public EnemyPool enemies = null;
    public Stage stage = null;
    public EnemyShape trailShape = null;
    public BulletSpec bulletSpec = null;
    public BulletSpec counterBulletSpec = null;
    // TODO(tcs): fill this list: every item needs a value
    public List<TurretSpec> turretSpecs = [];
    public int turretNum = 0;
    public float turretWidth = 0;
    public GameState gameState = null;
    public float shield = 1;
    public float rank = 0;
    public bool capturable = false;
    public int score = 0;
    public string explosionSeName = "";
    public bool removeBullets = false;

    public void defaultSet_1(EnemyState es)
    {
        es.shield = shield;
        for (int i = 0; i < turretNum; i++)
            turretSpecs[i].set_1(es.turretStates[i]);
    }

    public bool defaultMove_1(EnemyState es)
    {
        {
            es.move_0();
            if (((isInScreen_1(es))) && ((es.isFirstEnemy)))
            {
                Sound.playSe("flying_down.wav");
                es.isFirstEnemy = false;
            }

            if (es.captureState > 0)
            {
                moveCaptured(es);
                return true;
            }

            if (player.enemiesHasCollision())
            {
                if (enemies.checkEnemyHit_2(es.pos, es.size))
                {
                    destroyed_2(es);
                    return false;
                }
            }

            if (player.checkEnemyHit_3(es.pos, es.vel, es.size))
            {
                destroyed_2(es);
                return false;
            }

            if (capturable)
                checkCaptured(es);
            float er = (1 - es.ellipseRatio) + GameMath.fabs(GameMath.sin(es.deg + es.ellipseDeg)) * es.ellipseRatio * 2;
            float rk = rank;
            es.vel.x = es.vel.x - (GameMath.sin(es.deg) * es.speed * er * 0.1f * rk);
            es.vel.y = es.vel.y + (GameMath.cos(es.deg) * es.speed * er * 0.1f * rk);
            es.vel.opMulAssign(0.9f);
            es.pos.opAddAssign(es.vel);
            if (isInScreen_1(es))
                field.addSlowdownRatio(es.speed * 0.04f * rk);
            es.pos.x = field.normalizeX(es.pos.x);
            es.recordTrail();
            if (((((es.phase >= -50)) && ((es.phase < 0)))) && ((!((field.containsIncludingPit(es.pos))))))
                return false;
            if (es.waitCnt > 0)
            {
                es.waitCnt--;
            }
            else
            {
                Vector cp = es.centerPos;
                es.centerPos.x = field.normalizeX(es.centerPos.x);
                es.phaseCnt++;
                if (field.calcCircularDist_2(es.centerPos, es.pos) < NEXT_PHASE_DIST)
                {
                    es.nextPhaseCnt--;
                    if (es.nextPhaseCnt <= 0)
                    {
                        es.phase++;
                        if (!((gotoNextPhase(es))))
                            return false;
                    }
                }

                cp.x = field.normalizeX(cp.x);
                float dst = field.calcCircularDist_2(cp, es.pos);
                es.speed = es.speed + (((es.baseSpeed * (1 + dst * 0.1f)) - es.speed) * 0.05f);
                float av = es.angVel * rk;
                float td = GameMath.atan2(field.normalizeX(-(cp.x - es.pos.x)), cp.y - es.pos.y);
                float ad = GameMath.normalizeDeg(td - es.deg);
                av = av * ((2.5f - er));
                if (((ad > av)) || ((ad < -Math.PI * 0.8f)))
                    es.deg = es.deg + (av);
                else if (ad < -av)
                    es.deg = es.deg - (av);
                else
                    es.deg = td;
                for (int i = 0; i < turretNum; i++)
                {
                    TurretState ts = es.turretStates[i];
                    float tx = es.pos.x;
                    float ty = es.pos.y;
                    switch (i)
                    {
                        case 0:
                            break;
                        case 1:
                            tx = tx - (turretWidth);
                            break;
                        case 2:
                            tx = tx + (turretWidth);
                            break;
                    }

                    float turretDeg = GameMath.atan2(field.normalizeX(-(player.pos().x - tx)), player.pos().y - ty);
                    switch (gameState.mode_0())
                    {
                        case GameStateMode.CLASSIC:
                            if (((turretDeg >= 0)) && ((turretDeg < Math.PI - Math.PI / 6)))
                                turretDeg = Math.PI - Math.PI / 6;
                            else if (((turretDeg < 0)) && ((turretDeg > -Math.PI + Math.PI / 6)))
                                turretDeg = -Math.PI + Math.PI / 6;
                            turretDeg = GameMath.integer(((turretDeg + Math.PI / 64) / (Math.PI / 32))) * (Math.PI / 32);
                            break;
                        case GameStateMode.BASIC:
                            if (((turretDeg >= 0)) && ((turretDeg < Math.PI - Math.PI / 4)))
                                turretDeg = Math.PI - Math.PI / 4;
                            else if (((turretDeg < 0)) && ((turretDeg > -Math.PI + Math.PI / 4)))
                                turretDeg = -Math.PI + Math.PI / 4;
                            break;
                        case GameStateMode.MODERN:
                            break;
                    }

                    ts.update(tx, ty, turretDeg);
                }

                movePhase(es);
                es.sizeVel.x = es.sizeVel.x + ((es.targetSize.x - es.size.x) * 0.2f);
                es.sizeVel.y = es.sizeVel.y + ((es.targetSize.y - es.size.y) * 0.2f);
                es.size.opAddAssign(es.sizeVel);
                es.sizeVel.opMulAssign(0.95f);
            }

            return true;
        }
    }

    public void moveCaptured(EnemyState es)
    {
        {
            switch (es.captureState)
            {
                case 1:
                    es.vel.x = es.vel.x + ((player.pos().x - es.pos.x) * 0.03f);
                    es.vel.y = es.vel.y + ((player.pos().y - es.pos.y) * 0.03f);
                    es.pos.x = es.pos.x + ((player.pos().x - es.pos.x) * 0.03f);
                    es.pos.y = es.pos.y + ((player.pos().y - es.pos.y) * 0.03f);
                    es.deg = es.deg * (0.95f);
                    if (player.pos().dist_1(es.pos) < 1)
                        es.captureState = 2;
                    break;
                case 2:
                    float cx = calcCapturePosX(es.captureIdx);
                    es.vel.x = es.vel.x + ((player.pos().x + cx - es.pos.x) * 0.03f);
                    es.pos.x = es.pos.x + ((player.pos().x + cx - es.pos.x) * 0.1f);
                    es.pos.y = es.pos.y + ((player.pos().y - es.pos.y) * 0.33f);
                    es.vel.y = es.vel.y * (0.6f);
                    es.deg = es.deg * (0.95f);
                    if (GameMath.fabs(player.pos().x + cx - es.pos.x) < 0.2f)
                        es.captureState = 3;
                    break;
                case 3:
                    float cx3 = calcCapturePosX(es.captureIdx);
                    es.pos.x = player.pos().x + cx3;
                    es.pos.y = player.pos().y;
                    es.deg = player.deg();
                    break;
            }

            es.vel.opMulAssign(0.9f);
            es.pos.opAddAssign(es.vel);
        }
    }

    public float calcCapturePosX(int idx)
    {
        if (idx % 2 == 0)
            return ((GameMath.integer(idx / 2)) + 0.5f) * PlayerSpec.CAPTURED_ENEMIES_INTERVAL_LENGTH * player.capturedEnemyWidth();
        else
            return -((GameMath.integer(idx / 2)) + 0.5f) * PlayerSpec.CAPTURED_ENEMIES_INTERVAL_LENGTH * player.capturedEnemyWidth();
    }

    public void checkCaptured(EnemyState es)
    {
        {
            if (player.isInTractorBeam(es.pos))
            {
                if ((gameState.mode_0() != GameStateMode.MODERN))
                {
                    int idx = player.addCapturedEnemy(es.enemy);
                    if (idx >= 0)
                    {
                        es.captureState = 1;
                        es.captureIdx = idx;
                    }
                }
                else
                {
                    provacated(es);
                }
            }
        }
    }

    public void hitCaptured_1(EnemyState es)
    {
        player.destroyCapturedEnemies(es.captureIdx);
    }

    public bool defaultIsBeingCaptured_1(EnemyState es)
    {
        return (es.captureState > 0);
    }

    public bool defaultIsCaptured_1(EnemyState es)
    {
        return (es.captureState == 3);
    }

    public bool beforeAlign_1(EnemyState es)
    {
        return (es.phase < -10);
    }

    public bool hitShot_2(EnemyState es, float dd = 0)
    {
        {
            es.shield--;
            float r = 0.5f + rand.nextFloat(0.5f);
            float g = 0.1f + rand.nextFloat(0.5f);
            float b = 0.5f + rand.nextFloat(0.5f);
            for (int i = 0; i < 10; i++)
            {
                Particle p = null;
                float d = 0;
                p = particles.getInstanceForced();
                d = dd + rand.nextSignedFloat(Math.PI / 4);
                p.set_13(ParticleShape.LINE, es.pos.x, es.pos.y, d, 0.1f + rand.nextFloat(0.5f), 1, r, g, b, 30 + rand.nextInt(30));
                p = particles.getInstanceForced();
                d = dd + Math.PI + rand.nextSignedFloat(Math.PI / 4);
                p.set_13(ParticleShape.LINE, es.pos.x, es.pos.y, d, 0.1f + rand.nextFloat(0.5f), 1, r, g, b, 30 + rand.nextInt(30));
            }

            if (es.shield <= 0)
            {
                destroyed_2(es, dd);
                return true;
            }

            switch (gameState.mode_0())
            {
                case GameStateMode.CLASSIC:
                    es.targetSize.x = es.targetSize.x * (1.3f);
                    es.targetSize.y = es.targetSize.y * (1.3f);
                    break;
                case GameStateMode.BASIC:
                    es.targetSize.x = es.targetSize.x * (1.2f);
                    es.targetSize.y = es.targetSize.y * (1.2f);
                    break;
                case GameStateMode.MODERN:
                    es.targetSize.x = es.targetSize.x * (1.01f);
                    es.targetSize.y = es.targetSize.y * (1.01f);
                    break;
            }

            es.sizeVel.x = 0.3f;
            es.sizeVel.y = 0.3f;
            return false;
        }
    }

    public void defaultDestroyed_2(EnemyState es, float dd)
    {
        {
            float r = 0.5f + rand.nextFloat(0.5f);
            float g = 0.1f + rand.nextFloat(0.5f);
            float b = 0.5f + rand.nextFloat(0.5f);
            float sz = (es.targetSize.x + es.targetSize.y) / 2;
            sz = (sz - 1) * 2 + 1;
            int n = 3 + rand.nextInt(2);
            n = GameMath.integer(n * (sz));
            for (int i = 0; i < n; i++)
            {
                Particle p = particles.getInstanceForced();
                float d = dd + rand.nextSignedFloat(Math.PI / 5);
                p.set_13(ParticleShape.TRIANGLE, es.pos.x, es.pos.y, d, 0.5f, (2 + rand.nextFloat(0.5f)) * sz, r, g, b, 50 + rand.nextInt(100));
            }

            for (int i = 0; i < n; i++)
            {
                Particle p = particles.getInstanceForced();
                float d = rand.nextFloat(Math.PI * 2);
                p.set_13(ParticleShape.QUAD, es.pos.x, es.pos.y, d, 0.1f + rand.nextFloat(0.1f), (1 + rand.nextFloat(0.5f)) * sz, r, g, b, 50 + rand.nextInt(100));
            }

            if (!((isBeingCaptured_1(es))))
            {
                if (removeBullets)
                {
                    int bonusCount = 1;
                    bonusCount = bullets.removeAround(bonusCount, es.pos, particles, bonusParticles, player);
                    Particle p = bonusParticles.getInstanceForced();
                    int wc = 0;
                    if (bonusCount <= 50)
                        wc = bonusCount;
                    else
                        wc = 50 + GameMath.integer(GameMath.sqrt((float)(bonusCount - 50)));
                    p.set_13(ParticleShape.BONUS, es.pos.x, es.pos.y, 0, 0.1f, 1.0f + (float)wc / 75, 1, 1, 1, 120, false, bonusCount, wc);
                    player.addScore_1(score * bonusCount);
                }
                else
                {
                    if ((gameState.mode_0() == GameStateMode.BASIC))
                    {
                        float oy = es.pos.y - player.pos().y;
                        int pm = GameMath.integer((18 - oy));
                        if (pm > 16)
                            pm = 16;
                        else if (pm < 1)
                            pm = 1;
                        player.addScore_1(score * pm);
                        Particle p = bonusParticles.getInstanceForced();
                        p.set_13(ParticleShape.BONUS, es.pos.x, es.pos.y, 0, 0.1f, 0.5f, 1, 1, 1, 60, false, pm);
                        gameState.setProximityMultiplier(pm);
                    }
                    else
                    {
                        player.addScore_1(score);
                    }
                }

                player.addMultiplier(0.1f);
                if (stage.existsCounterBullet())
                {
                    Bullet blt = bullets.getInstance();
                    if ((blt) != null)
                        blt.setAt(counterBulletSpec, es.pos, es.turretStates[0].deg, turretSpecs[0].speed * TurretSpec.SPEED_RATIO);
                }
            }

            Sound.playSe(explosionSeName);
        }
    }

    public void provacated(EnemyState es)
    {
        {
            es.anger = es.anger + ((1 - es.anger) * 0.05f);
            if (es.sizeVel.dist_2() < 0.1f)
            {
                es.sizeVel.x = 0.2f;
                es.sizeVel.y = 0.2f;
            }

            Particle p = null;
            p = particles.getInstanceForced();
            p.set_13(ParticleShape.LINE, es.pos.x, es.pos.y, Math.PI / 2 + rand.nextSignedFloat(Math.PI / 4), 0.1f + rand.nextFloat(0.2f), 1, 1, 0.5f, 0.5f, 30 + rand.nextInt(30));
            p = particles.getInstanceForced();
            p.set_13(ParticleShape.LINE, es.pos.x, es.pos.y, -Math.PI / 2 + rand.nextSignedFloat(Math.PI / 4), 0.1f + rand.nextFloat(0.2f), 1, 1, 0.5f, 0.5f, 30 + rand.nextInt(30));
            if (removeBullets)
                player.midEnemyProvacated();
        }
    }

    public bool gotoNextPhaseInAppearing(EnemyState es)
    {
        {
            switch (es.phase)
            {
                case -300:
                    float cpw = 0;
                    switch (gameState.mode_0())
                    {
                        case GameStateMode.CLASSIC or GameStateMode.BASIC:
                            cpw = 0.2f;
                            break;
                        case GameStateMode.MODERN:
                            cpw = 0.4f;
                            break;
                    }

                    es.centerPos.x = rand.nextSignedFloat(field.size().x * cpw);
                    es.centerPos.y = field.size().y * 2.0f;
                    es.standByPos.x = rand.nextSignedFloat(field.size().x * cpw);
                    es.standByPos.y = field.size().y * (0.7f + rand.nextFloat(0.1f));
                    es.nextPhaseCnt = 15;
                    es.baseSpeed = es.baseBaseSpeed * 1.5f;
                    es.angVel = es.baseAngVel * 1.5f;
                    es.phase = -50;
                    break;
                case -200:
                    es.centerPos.x = rand.nextSignedFloat(field.size().x * 0.1f);
                    es.centerPos.y = field.size().y * 1.6f;
                    if (es.centerPos.x < 0)
                        es.standByPos.x = field.size().x * (rand.nextSignedFloat(0.4f) + 0.4f);
                    else
                        es.standByPos.x = field.size().x * (rand.nextSignedFloat(0.4f) - 0.4f);
                    es.standByPos.y = field.size().y * (0.5f + rand.nextFloat(0.3f));
                    es.nextPhaseCnt = 60;
                    es.baseSpeed = es.baseBaseSpeed * 1.0f;
                    es.angVel = es.baseAngVel * 1.0f;
                    break;
                case -199:
                    if (es.standByPos.x < 0)
                        es.centerPos.x = field.size().x * 0.75f;
                    else
                        es.centerPos.x = -field.size().x * 0.75f;
                    es.centerPos.y = 0;
                    if (es.isGoingDownBeforeStandBy)
                        es.nextPhaseCnt = 20;
                    else
                        es.nextPhaseCnt = 60;
                    es.baseSpeed = es.baseBaseSpeed * 2;
                    es.angVel = es.baseAngVel * 2;
                    es.phase = -50;
                    break;
                case -100:
                    es.centerPos.x = field.size().x * 4.0f;
                    if (rand.nextInt(2) == 0)
                        es.centerPos.x = es.centerPos.x * (-1);
                    es.centerPos.y = field.size().y * 1.6f;
                    if (es.centerPos.x < 0)
                        es.standByPos.x = field.size().x * (rand.nextSignedFloat(0.4f) + 0.4f);
                    else
                        es.standByPos.x = field.size().x * (rand.nextSignedFloat(0.4f) - 0.4f);
                    es.standByPos.y = field.size().y * (0.5f + rand.nextFloat(0.3f));
                    es.nextPhaseCnt = 20;
                    es.baseSpeed = es.baseBaseSpeed * 2.0f;
                    es.angVel = es.baseAngVel * 2.0f;
                    break;
                case -99:
                    if (es.centerPos.x > 0)
                        es.centerPos.x = field.size().x * 2.0f;
                    else
                        es.centerPos.x = -field.size().x * 2.0f;
                    es.centerPos.y = -field.size().y * 1.2f;
                    es.nextPhaseCnt = 20;
                    es.baseSpeed = es.baseBaseSpeed * 2;
                    es.angVel = es.baseAngVel * 2;
                    break;
                case -98:
                    if (es.centerPos.x > 0)
                        es.centerPos.x = field.size().x * 0.5f;
                    else
                        es.centerPos.x = -field.size().x * 0.5f;
                    es.centerPos.y = 0;
                    es.nextPhaseCnt = 30;
                    es.phase = -50;
                    break;
                case -49:
                    if (es.isGoingDownBeforeStandBy)
                    {
                        es.centerPos.x = es.centerPos.x / 2;
                        es.centerPos.y = 0;
                        es.phase = -30;
                        es.nextPhaseCnt = 10;
                        break;
                    }

                    es.centerPos.x = es.standByPos.x;
                    es.centerPos.y = es.standByPos.y;
                    es.nextPhaseCnt = calcStandByTime(es);
                    es.baseSpeed = es.baseBaseSpeed;
                    es.angVel = es.baseAngVel;
                    es.phase = -10;
                    break;
                case -29:
                    es.centerPos.x = (es.centerPos.x + player.pos().x * 2) / 3;
                    es.centerPos.y = -field.size().y * 1.2f;
                    es.baseSpeed = es.baseBaseSpeed * 1.2f;
                    es.angVel = es.baseAngVel * 1.2f;
                    es.nextPhaseCnt = 5;
                    break;
                case -28:
                    es.centerPos.y = -field.size().y * 1.5f;
                    es.nextPhaseCnt = 10;
                    break;
                case -9:
                    es.phase = 0;
                    break;
                default:
                    return false;
            }

            es.nextPhaseCnt = GameMath.integer(es.nextPhaseCnt / (rank));
            es.phaseCnt = 0;
        }

        return true;
    }

    public void defaultMovePhase(EnemyState es)
    {
        {
            switch (es.phase)
            {
                case -200 or -100:
                    if (es.pos.y < field.size().y * 1.5f)
                        es.pos.y = field.size().y * 1.5f;
                    break;
                case -99:
                    if (((es.centerPos.x < 0)) && ((es.pos.x > -field.size().x)))
                        es.pos.x = es.pos.x + ((-field.size().x - es.pos.x) * 0.2f);
                    else if (((es.centerPos.x > 0)) && ((es.pos.x < field.size().x)))
                        es.pos.x = es.pos.x + ((field.size().x - es.pos.x) * 0.2f);
                    break;
                case -50 or -49 or -10:
                    if (es.pos.y < -field.size().y * 0.5f)
                        es.pos.y = es.pos.y + ((-field.size().y * 0.5f - es.pos.y) * 0.2f);
                    break;
                default:
                    break;
            }

            if (isInAttack_1(es))
                if ((((((((gameState.mode_0() == GameStateMode.MODERN))) || ((es.phase >= 0))))) || ((rand.nextInt(5) == 0))))
                    for (int i = 0; i < turretNum; i++)
                        _ = turretSpecs[i].move_3(es.turretStates[i], rank, es.anger);
        }
    }

    public bool isInScreen_1(EnemyState es)
    {
        return (field.size().contains_2(es.pos));
    }

    public void set_1(EnemyState es)
    {
        kind.set_1(es);
    }

    public bool move_1(EnemyState es)
    {
        return kind.move_1(es);
    }

    public void destroyed_2(EnemyState es, float dd = 0)
    {
        kind.destroyed_2(es, dd);
    }

    public void draw_1(List<float> model, List<float> color, Blend? blend, EnemyState es)
    {
        kind.draw_1(model, color, blend, es);
    }

    public bool isBeingCaptured_1(EnemyState es)
    {
        return kind.isBeingCaptured_1(es);
    }

    public bool isCaptured_1(EnemyState es)
    {
        return kind.isCaptured_1(es);
    }

    public void movePhase(EnemyState es)
    {
        kind.movePhase(es);
    }

    public void setRank(float rank)
    {
        kind.setRank(rank);
    }

    public void init_1(EnemyState es)
    {
        kind.init_1(es);
    }

    public bool gotoNextPhase(EnemyState es)
    {
        return kind.gotoNextPhase(es);
    }

    public bool isInAttack_1(EnemyState es)
    {
        return kind.isInAttack_1(es);
    }

    public int calcStandByTime(EnemyState es)
    {
        return kind.calcStandByTime(es);
    }

    public void defaultDraw_1(List<float> model, List<float> color, Blend? blend, EnemyState es)
    {
        Vector3 p = field.calcCircularPos_1(es.pos);
        float cd = field.calcCircularDeg(es.pos.x);
        // TODO(tcs): this may not be there: take it out with is { } or is not { }
        // TODO(tcs): a question about the kind of a class: a union, an enum of kinds or a method of an interface
        ((shape is EnemyShape ? (EnemyShape)shape : null)).draw_5(model, color, blend, p, cd, es.deg, es.cnt, es.size);
        for (int i = 1; i < turretNum; i++)
        {
            float x = es.pos.x;
            switch (i)
            {
                case 1:
                    x = x - (turretWidth);
                    break;
                case 2:
                    x = x + (turretWidth);
                    break;
            }

            p = field.calcCircularPos_2(x, es.pos.y);
            cd = field.calcCircularDeg(x);
            color = [0.5f, 0.5f, 1, 1];
            trailShape.draw_6(model, color, blend, p, cd, es.deg, es.cnt, es.size.x * 0.5f, es.size.y * 0.5f);
        }
    }

    public void drawTrails_1(List<float> model, List<float> color, Blend? blend, EnemyState es)
    {
        if (es.captureState > 0)
            return;
        es.drawTrails_6(model, color, blend, trailShape, 0.2f, 0.2f, 0.8f, es.size, field);
    }
}

class Trail
{
    public required Vector pos;
    public required float deg;
    public int cnt = 0;
    public static Trail Make() =>
        new Trail { pos = new Vector { }, deg = 0 };

    public void set_4(float x, float y, float d, int c)
    {
        pos.x = x;
        pos.y = y;
        deg = d;
        cnt = c;
    }
}

interface EnemyKind
{
    public void set_1(EnemyState es);
    public bool move_1(EnemyState es);
    public void destroyed_2(EnemyState es, float dd);
    public void draw_1(List<float> model, List<float> color, Blend? blend, EnemyState es);
    public bool isBeingCaptured_1(EnemyState es);
    public bool isCaptured_1(EnemyState es);
    public void movePhase(EnemyState es);
    public void setRank(float rank);
    public void init_1(EnemyState es);
    public bool gotoNextPhase(EnemyState es);
    public bool isInAttack_1(EnemyState es);
    public int calcStandByTime(EnemyState es);
}

interface SmallEnemyKind
{
    public void movePhase(EnemyState es);
    public bool gotoNextPhase(EnemyState es);
    public bool isInAttack_1(EnemyState es);
}

class GhostEnemySpec : EnemyKind
{
    public required EnemySpec spec;
    public static GhostEnemySpec Make(Field field, Shape shape)
    {
        var ghostEnemySpec = new GhostEnemySpec { spec = new EnemySpec { } };
        ghostEnemySpec.spec.kind = ghostEnemySpec;
        ghostEnemySpec.spec.field = field;
        ghostEnemySpec.spec.shape = shape;
        return ghostEnemySpec;
    }

    public void draw_1(List<float> model, List<float> color, Blend? blend, EnemyState es)
    {
        {
            Vector3 p = spec.field.calcCircularPos_1(es.pos);
            float cd = spec.field.calcCircularDeg(es.pos.x);
            color = [0.5f, 0.5f, 1, 0.8f];
            // TODO(tcs): this may not be there: take it out with is { } or is not { }
            // TODO(tcs): a question about the kind of a class: a union, an enum of kinds or a method of an interface
            ((spec.shape is EnemyShape ? (EnemyShape)spec.shape : null)).draw_5(model, color, blend, p, cd, es.deg, es.cnt, es.size);
        }
    }

    public void set_1(EnemyState es)
    {
    }

    public bool move_1(EnemyState es)
    {
        return true;
    }

    public void destroyed_2(EnemyState es, float dd)
    {
    }

    public void setRank(float rank)
    {
    }

    public void init_1(EnemyState es)
    {
    }

    public bool gotoNextPhase(EnemyState es)
    {
        return false;
    }

    public bool isInAttack_1(EnemyState es)
    {
        return false;
    }

    public int calcStandByTime(EnemyState es)
    {
        return 0;
    }

    public bool isBeingCaptured_1(EnemyState es)
    {
        return true;
    }

    public bool isCaptured_1(EnemyState es)
    {
        return true;
    }

    public void movePhase(EnemyState es)
    {
        spec.defaultMovePhase(es);
    }
}

class MiddleEnemySpec : EnemyKind
{
    public required EnemySpec spec;
    public static MiddleEnemySpec Make(Field field, BulletPool bullets, Player player, ParticlePool particles, ParticlePool bonusParticles, EnemyPool enemies, Stage stage, Shape shape, EnemyShape trailShape, BulletSpec bulletSpec, BulletSpec counterBulletSpec, GameState gameState)
    {
        var middleEnemySpec = new MiddleEnemySpec
        {
            spec = new EnemySpec
        {
            field = field,
            bullets = bullets,
            player = player,
            particles = particles,
            bonusParticles = bonusParticles,
            enemies = enemies,
            stage = stage,
            shape = shape,
            trailShape = trailShape,
            bulletSpec = bulletSpec,
            counterBulletSpec = counterBulletSpec,
            gameState = gameState,
        },
        };
        middleEnemySpec.spec.kind = middleEnemySpec;
        for (int i = 0; i < EnemySpec.TURRET_MAX_NUM; i++)
            middleEnemySpec.spec.turretSpecs[i] = TurretSpec.Make(field, bullets, player, enemies, particles, stage, bulletSpec, gameState);
        switch (gameState.mode_0())
        {
            case GameStateMode.CLASSIC:
                middleEnemySpec.spec.shield = 2;
                middleEnemySpec.spec.capturable = false;
                middleEnemySpec.spec.removeBullets = false;
                break;
            case GameStateMode.BASIC:
                middleEnemySpec.spec.shield = 3;
                middleEnemySpec.spec.capturable = false;
                middleEnemySpec.spec.removeBullets = false;
                break;
            case GameStateMode.MODERN:
                middleEnemySpec.spec.shield = 32;
                middleEnemySpec.spec.capturable = true;
                middleEnemySpec.spec.removeBullets = true;
                break;
        }
        middleEnemySpec.spec.score = 100;
        middleEnemySpec.spec.explosionSeName = "explosion3.wav";
        return middleEnemySpec;
    }

    public void init_1(EnemyState es)
    {
        {
            {
                es.size.y = 1.33f;
                es.size.x = es.size.y;
            }

            es.phase = -300;
            _ = spec.gotoNextPhaseInAppearing(es);
        }
    }

    public void setRank(float r)
    {
        spec.rank = GameMath.sqrt(r);
        float tr = 0;
        switch (spec.gameState.mode_0())
        {
            case GameStateMode.CLASSIC:
                spec.rank = GameMath.sqrt(spec.rank);
                tr = r * 2;
                break;
            case GameStateMode.BASIC:
                tr = r * 3;
                break;
            case GameStateMode.MODERN:
                spec.rank = 1;
                tr = r * 15;
                break;
        }

        if (spec.rank < 1.5f)
            spec.rank = 1.5f;
        spec.turretSpecs[0].setRankMiddle(tr);
        spec.turretNum = 1;
        if ((spec.gameState.mode_0() == GameStateMode.MODERN))
        {
            TurretSpec ts = spec.turretSpecs[0];
            int ptn = EnemySpec.rand.nextInt(6);
            switch (ptn)
            {
                case 0:
                    break;
                case 1 or 2 or 4:
                    spec.turretSpecs[1].copy(spec.turretSpecs[0]);
                    spec.turretSpecs[2].copy(spec.turretSpecs[0]);
                    if (((ts.nway > 1)) && ((EnemySpec.rand.nextInt(2) == 0)))
                    {
                        float nsa = (ts.speed * (0.2f + ts.nway * 0.05f + EnemySpec.rand.nextFloat(0.1f))) / (ts.nway - 1);
                        if (EnemySpec.rand.nextInt(2) == 0)
                            nsa = nsa * (-1);
                        spec.turretSpecs[1].nwaySpeedAccel = nsa;
                        spec.turretSpecs[2].nwaySpeedAccel = -nsa;
                    }

                    spec.turretWidth = 1.0f + EnemySpec.rand.nextFloat(1.0f);
                    spec.turretNum = 3;
                    if (ptn == 4)
                    {
                        spec.turretSpecs[0].setRankMiddle(tr * 2);
                        spec.turretSpecs[1].interval = spec.turretSpecs[1].interval * (4);
                        spec.turretSpecs[2].interval = spec.turretSpecs[2].interval * (4);
                        spec.turretSpecs[0].interval = spec.turretSpecs[1].interval;
                        spec.turretSpecs[2].fireIntervalRatio = 0.25f;
                        spec.turretSpecs[0].fireIntervalRatio = 0.5f;
                    }
                    else
                    {
                        _ = spec.turretSpecs[0].disabled(true);
                        spec.turretSpecs[1].interval = spec.turretSpecs[1].interval * (2);
                        spec.turretSpecs[2].interval = spec.turretSpecs[2].interval * (2);
                        if (EnemySpec.rand.nextInt(2) == 0)
                            spec.turretSpecs[2].fireIntervalRatio = 0.5f;
                    }

                    break;
                case 3 or 5:
                    spec.turretSpecs[0].interval = spec.turretSpecs[0].interval * (2);
                    if (EnemySpec.rand.nextInt(3) == 0)
                        spec.turretSpecs[0].nwayAngle = spec.turretSpecs[0].nwayAngle * (0.1f);
                    spec.turretSpecs[1].setRankMiddle(tr);
                    spec.turretSpecs[1].interval = spec.turretSpecs[1].interval * (2);
                    spec.turretSpecs[2].copy(spec.turretSpecs[1]);
                    if (((ts.nway > 1)) && ((EnemySpec.rand.nextInt(2) == 0)))
                    {
                        float nsa = (ts.speed * (0.2f + ts.nway * 0.05f + EnemySpec.rand.nextFloat(0.1f))) / (ts.nway - 1);
                        if (EnemySpec.rand.nextInt(2) == 0)
                            nsa = nsa * (-1);
                        spec.turretSpecs[1].nwaySpeedAccel = nsa;
                        spec.turretSpecs[2].nwaySpeedAccel = -nsa;
                    }

                    spec.turretSpecs[1].nwayBaseDeg = -Math.PI / 8 - EnemySpec.rand.nextFloat(Math.PI / 12);
                    if (spec.turretSpecs[1].nway > 1)
                        spec.turretSpecs[1].nwayBaseDeg = spec.turretSpecs[1].nwayBaseDeg - (spec.turretSpecs[1].nwayAngle * (spec.turretSpecs[1].nway - 1) / 2);
                    spec.turretSpecs[2].nwayBaseDeg = -spec.turretSpecs[1].nwayBaseDeg;
                    spec.turretWidth = 1.5f + EnemySpec.rand.nextFloat(0.5f);
                    spec.turretNum = 3;
                    break;
            }
        }
    }

    public bool gotoNextPhase(EnemyState es)
    {
        {
            if (es.phase < 0)
                return spec.gotoNextPhaseInAppearing(es);
            switch (es.phase)
            {
                case 1:
                    if (((((spec.gameState.mode_0() != GameStateMode.MODERN))) && (((!((spec.player.hasCollision())))))))
                    {
                        es.phase = 0;
                        es.nextPhaseCnt = calcStandByTime(es);
                        break;
                    }

                    Sound.playSe("flying_down.wav");
                    if ((spec.gameState.mode_0() != GameStateMode.MODERN))
                    {
                        es.centerPos.x = spec.field.size().x * (0.6f + EnemySpec.rand.nextSignedFloat(0.1f));
                        if (EnemySpec.rand.nextInt(2) == 0)
                            es.centerPos.x = es.centerPos.x * (-1);
                        es.centerPos.y = spec.field.size().y * (0.2f + EnemySpec.rand.nextFloat(0.2f));
                        es.nextPhaseCnt = 60;
                    }
                    else
                    {
                        es.centerPos.x = es.standByPos.x;
                        es.centerPos.y = spec.field.size().y * 0.95f;
                        es.baseSpeed = es.baseBaseSpeed * 0.3f;
                        es.nextPhaseCnt = 60;
                    }

                    break;
                case 2:
                    if ((spec.gameState.mode_0() != GameStateMode.MODERN))
                    {
                        es.centerPos.x = es.centerPos.x * (-0.9f);
                        es.centerPos.y = spec.field.size().y * (0.2f + EnemySpec.rand.nextFloat(0.2f));
                        es.nextPhaseCnt = 60;
                    }
                    else
                    {
                        es.centerPos.x = es.standByPos.x;
                        es.centerPos.y = 0;
                        es.baseSpeed = es.baseBaseSpeed * 0.1f;
                        es.nextPhaseCnt = 10;
                    }

                    break;
                case 3:
                    if ((spec.gameState.mode_0() != GameStateMode.MODERN))
                    {
                        es.centerPos.x = es.standByPos.x;
                        es.centerPos.y = es.standByPos.y;
                        es.phase = 0;
                        es.nextPhaseCnt = calcStandByTime(es);
                    }
                    else
                    {
                        es.centerPos.x = es.standByPos.x;
                        es.centerPos.y = -spec.field.size().y * 1.5f;
                        es.baseSpeed = es.baseBaseSpeed * 0.5f;
                        es.nextPhaseCnt = 10;
                    }

                    break;
                default:
                    return false;
            }

            es.nextPhaseCnt = GameMath.integer(es.nextPhaseCnt / (spec.rank));
            es.phaseCnt = 0;
        }

        return true;
    }

    public bool isInAttack_1(EnemyState es)
    {
        return (((es.phase == 1)) || ((es.phase == 2)));
    }

    public int calcStandByTime(EnemyState es)
    {
        if ((((es.phase < 0)) || (((spec.gameState.mode_0() == GameStateMode.MODERN)))))
            return 30 + EnemySpec.rand.nextInt(30);
        else
            return 200 + EnemySpec.rand.nextInt(150);
    }

    public void set_1(EnemyState es)
    {
        spec.defaultSet_1(es);
    }

    public bool move_1(EnemyState es)
    {
        return spec.defaultMove_1(es);
    }

    public void destroyed_2(EnemyState es, float dd)
    {
        spec.defaultDestroyed_2(es, dd);
    }

    public void draw_1(List<float> model, List<float> color, Blend? blend, EnemyState es)
    {
        spec.defaultDraw_1(model, color, blend, es);
    }

    public bool isBeingCaptured_1(EnemyState es)
    {
        return spec.defaultIsBeingCaptured_1(es);
    }

    public bool isCaptured_1(EnemyState es)
    {
        return spec.defaultIsCaptured_1(es);
    }

    public void movePhase(EnemyState es)
    {
        spec.defaultMovePhase(es);
    }
}

class SmallEnemySpec : EnemyKind
{
    public required EnemySpec spec;
    // TODO(tcs): give kind a value
    public SmallEnemyKind kind;
    public static SmallEnemySpec Make(Field field, BulletPool bullets, Player player, ParticlePool particles, ParticlePool bonusParticles, EnemyPool enemies, Stage stage, Shape shape, EnemyShape trailShape, BulletSpec bulletSpec, BulletSpec counterBulletSpec, GameState gameState)
    {
        var smallEnemySpec = new SmallEnemySpec
        {
            spec = new EnemySpec
        {
            field = field,
            bullets = bullets,
            player = player,
            particles = particles,
            bonusParticles = bonusParticles,
            enemies = enemies,
            stage = stage,
            shape = shape,
            trailShape = trailShape,
            bulletSpec = bulletSpec,
            counterBulletSpec = counterBulletSpec,
            gameState = gameState,
        },
        };
        smallEnemySpec.spec.kind = smallEnemySpec;
        smallEnemySpec.spec.turretSpecs[0] = TurretSpec.Make(field, bullets, player, enemies, particles, stage, bulletSpec, gameState);
        switch (gameState.mode_0())
        {
            case GameStateMode.CLASSIC or GameStateMode.BASIC:
                smallEnemySpec.spec.shield = 1;
                break;
            case GameStateMode.MODERN:
                smallEnemySpec.spec.shield = 2;
                break;
        }
        smallEnemySpec.spec.capturable = true;
        smallEnemySpec.spec.score = 10;
        smallEnemySpec.spec.removeBullets = false;
        return smallEnemySpec;
    }

    public void init_1(EnemyState es)
    {
        _ = spec.gotoNextPhaseInAppearing(es);
    }

    public void init_2(EnemyState es, EnemyState fes)
    {
        {
            es.centerPos.x = fes.centerPos.x;
            es.centerPos.y = fes.centerPos.y;
            es.standByPos.x = fes.standByPos.x;
            es.standByPos.y = fes.standByPos.y;
            es.nextPhaseCnt = fes.nextPhaseCnt;
            es.baseSpeed = fes.baseSpeed;
            es.angVel = fes.angVel;
            es.phase = fes.phase;
            {
                es.size.y = 1.25f;
                es.size.x = es.size.y;
            }
        }
    }

    public void setRank(float r)
    {
        spec.rank = GameMath.sqrt(r * 0.5f);
        float tr = 0;
        switch (spec.gameState.mode_0())
        {
            case GameStateMode.CLASSIC:
                spec.rank = GameMath.sqrt(spec.rank);
                tr = r;
                break;
            case GameStateMode.BASIC:
                tr = r * 2;
                break;
            case GameStateMode.MODERN:
                spec.rank = 1;
                tr = r;
                break;
        }

        if (spec.rank < 1)
            spec.rank = 1;
        spec.turretSpecs[0].setRankNormal(tr);
        spec.turretNum = 1;
    }

    public int calcStandByTime(EnemyState es)
    {
        return 60 + EnemySpec.rand.nextInt(120);
    }

    public void set_1(EnemyState es)
    {
        spec.defaultSet_1(es);
    }

    public bool move_1(EnemyState es)
    {
        return spec.defaultMove_1(es);
    }

    public void destroyed_2(EnemyState es, float dd)
    {
        spec.defaultDestroyed_2(es, dd);
    }

    public void draw_1(List<float> model, List<float> color, Blend? blend, EnemyState es)
    {
        spec.defaultDraw_1(model, color, blend, es);
    }

    public bool isBeingCaptured_1(EnemyState es)
    {
        return spec.defaultIsBeingCaptured_1(es);
    }

    public bool isCaptured_1(EnemyState es)
    {
        return spec.defaultIsCaptured_1(es);
    }

    public void movePhase(EnemyState es)
    {
        kind.movePhase(es);
    }

    public bool gotoNextPhase(EnemyState es)
    {
        return kind.gotoNextPhase(es);
    }

    public bool isInAttack_1(EnemyState es)
    {
        return kind.isInAttack_1(es);
    }
}

class SE1Spec : SmallEnemyKind
{
    // TODO(tcs): give spec a value
    public EnemySpec spec;
    public static SE1Spec Make(Field field, BulletPool bullets, Player player, ParticlePool particles, ParticlePool bonusParticles, EnemyPool enemies, Stage stage, Shape shape, EnemyShape trailShape, BulletSpec bulletSpec, BulletSpec counterBulletSpec, GameState gameState)
    {
        SmallEnemySpec small = SmallEnemySpec.Make(field, bullets, player, particles, bonusParticles, enemies, stage, shape, trailShape, bulletSpec, counterBulletSpec, gameState);
        var sE1Spec = new SE1Spec { };
        small.kind = sE1Spec;
        sE1Spec.spec = small.spec;
        sE1Spec.spec.explosionSeName = "explosion1.wav";
        return sE1Spec;
    }

    public bool gotoNextPhase(EnemyState es)
    {
        {
            if (es.phase < 0)
                return spec.gotoNextPhaseInAppearing(es);
            switch (es.phase)
            {
                case 1:
                    if (((((!((spec.player.hasCollision()))))) || (((spec.enemies.numInAttack() > spec.stage.attackSmallEnemyNum())))))
                    {
                        es.phase = 0;
                        es.nextPhaseCnt = spec.calcStandByTime(es);
                        break;
                    }

                    Sound.playSe("flying_down.wav");
                    es.centerPos.y = 0;
                    es.centerPos.x = (es.standByPos.x + spec.player.pos().x) / 2;
                    es.nextPhaseCnt = 60;
                    break;
                case 2:
                    es.centerPos.y = -spec.field.size().y * 0.7f;
                    es.centerPos.x = spec.player.pos().x;
                    es.nextPhaseCnt = 30;
                    break;
                case 3:
                    es.centerPos.x = es.standByPos.x;
                    es.centerPos.y = es.standByPos.y;
                    es.phase = 0;
                    es.nextPhaseCnt = spec.calcStandByTime(es);
                    break;
            }

            es.nextPhaseCnt = GameMath.integer(es.nextPhaseCnt / (spec.rank));
            es.phaseCnt = 0;
        }

        return true;
    }

    public bool isInAttack_1(EnemyState es)
    {
        return (((((es.phase < -10)) || ((es.phase == 1)))) || ((es.phase == 2)));
    }

    public void movePhase(EnemyState es)
    {
        spec.defaultMovePhase(es);
    }
}

class SE2Spec : SmallEnemyKind
{
    // TODO(tcs): give spec a value
    public EnemySpec spec;
    public static SE2Spec Make(Field field, BulletPool bullets, Player player, ParticlePool particles, ParticlePool bonusParticles, EnemyPool enemies, Stage stage, Shape shape, EnemyShape trailShape, BulletSpec bulletSpec, BulletSpec counterBulletSpec, GameState gameState)
    {
        SmallEnemySpec small = SmallEnemySpec.Make(field, bullets, player, particles, bonusParticles, enemies, stage, shape, trailShape, bulletSpec, counterBulletSpec, gameState);
        var sE2Spec = new SE2Spec { };
        small.kind = sE2Spec;
        sE2Spec.spec = small.spec;
        sE2Spec.spec.explosionSeName = "explosion2.wav";
        return sE2Spec;
    }

    public bool gotoNextPhase(EnemyState es)
    {
        {
            if (es.phase < 0)
                return spec.gotoNextPhaseInAppearing(es);
            switch (es.phase)
            {
                case 1:
                    if (((((!((spec.player.hasCollision()))))) || (((spec.enemies.numInAttack() > spec.stage.attackSmallEnemyNum())))))
                    {
                        es.phase = 0;
                        es.nextPhaseCnt = spec.calcStandByTime(es);
                        break;
                    }

                    Sound.playSe("flying_down.wav");
                    es.centerPos.y = -spec.field.size().y * 0.3f;
                    es.centerPos.x = (es.standByPos.x + spec.player.pos().x) / 2;
                    es.baseSpeed = es.baseBaseSpeed;
                    es.angVel = es.baseAngVel;
                    es.nextPhaseCnt = 30 + EnemySpec.rand.nextInt(60);
                    break;
                case 2:
                    es.centerPos.y = -spec.field.size().y * 1.3f;
                    es.centerPos.x = es.centerPos.x * (-1);
                    es.nextPhaseCnt = 30;
                    break;
                case 3:
                    es.centerPos.y = -spec.field.size().y * 1.0f;
                    if (es.centerPos.x < 0)
                        es.centerPos.x = -spec.field.size().x * 1.5f;
                    else
                        es.centerPos.x = spec.field.size().x * 1.5f;
                    es.baseSpeed = es.baseBaseSpeed * 1.5f;
                    es.angVel = es.baseAngVel * 1.5f;
                    es.nextPhaseCnt = 30;
                    break;
                case 4:
                    es.centerPos.x = es.standByPos.x;
                    es.centerPos.y = es.standByPos.y;
                    es.phase = 0;
                    es.nextPhaseCnt = spec.calcStandByTime(es);
                    break;
            }

            es.nextPhaseCnt = GameMath.integer(es.nextPhaseCnt / (spec.rank));
            es.phaseCnt = 0;
        }

        return true;
    }

    public void movePhase(EnemyState es)
    {
        spec.defaultMovePhase(es);
        {
            if (es.phase == 3)
            {
                if (es.centerPos.x < 0)
                {
                    if (es.pos.x > -spec.field.size().x * 1.2f)
                        es.pos.x = es.pos.x + ((es.centerPos.x - es.pos.x) * 0.2f);
                }
                else
                {
                    if (es.pos.x < spec.field.size().x * 1.2f)
                        es.pos.x = es.pos.x + ((es.centerPos.x - es.pos.x) * 0.2f);
                }
            }
        }
    }

    public bool isInAttack_1(EnemyState es)
    {
        return (((((((es.phase < -10)) || ((es.phase == 1)))) || ((es.phase == 2)))) || ((es.phase == 3)));
    }
}

class TurretState
{
    public required string meshKey;
    public bool isInitialized = false;
    public required Vector pos;
    public float deg = 0;
    public float speed = 0;
    public float fireCnt = 0;
    public float burstCnt = 0;
    public int burstNum = 0;
    public int nwaySpeedAccelDir = 0;
    public static TurretState Make() =>
        new TurretState { meshKey = TokenState.nextMeshKey(), pos = new Vector { } };

    public void clear()
    {
        {
            burstCnt = 0;
            fireCnt = burstCnt;
        }

        burstNum = 0;
        nwaySpeedAccelDir = 1;
        {
            pos.y = 0;
            pos.x = pos.y;
        }

        deg = 0;
        speed = 0;
        isInitialized = true;
    }

    public void update(float x, float y, float d)
    {
        pos.x = x;
        pos.y = y;
        if (burstNum <= 0)
            deg = d;
    }
}

class TurretSpec
{
    public required Field field;
    public static TitanionRand rand = Titanionnew Rand { };
    public static void setRandSeed(int seed)
    {
        rand.setSeed(seed);
    }

    public const float SPEED_RATIO = 5.0f;
    public const float INTERVAL_MAX = 90.0f;
    public required BulletSpec bulletSpec;
    public required BulletPool bullets;
    public required Player player;
    public required Stage stage;
    public required GameState gameState;
    public int interval = 0;
    public float speed = 0;
    public float speedAccel = 0;
    public int burstNum = 0;
    public int burstInterval = 0;
    public int nway = 0;
    public float nwayAngle = 0;
    public float nwayBaseDeg = 0;
    public float nwaySpeedAccel = 0;
    public bool fireingAtATime = false;
    public float fireIntervalRatio = 0;
    public bool _disabled = false;
    public float minimumFireDist = 0;
    public static TurretSpec Make(Field field, BulletPool bullets, Player player, EnemyPool enemies, ParticlePool particles, Stage stage, BulletSpec bulletSpec, GameState gameState)
    {
        var turretSpec = new TurretSpec
        {
            bulletSpec = bulletSpec,
            field = field,
            bullets = bullets,
            player = player,
            stage = stage,
            gameState = gameState,
        };
        turretSpec.initParam();
        return turretSpec;
    }

    public void initParam()
    {
        interval = 99999;
        speed = 1;
        speedAccel = 0;
        burstNum = 1;
        burstInterval = 99999;
        nway = 1;
        nwayAngle = 0;
        nwayBaseDeg = 0;
        nwaySpeedAccel = 0;
        fireingAtATime = false;
        fireIntervalRatio = 0;
        _disabled = false;
        minimumFireDist = 0;
    }

    public void copy(TurretSpec ts)
    {
        interval = ts.interval;
        speed = ts.speed;
        speedAccel = ts.speedAccel;
        burstNum = ts.burstNum;
        burstInterval = ts.burstInterval;
        nway = ts.nway;
        nwayAngle = ts.nwayAngle;
        nwayBaseDeg = ts.nwayBaseDeg;
        nwaySpeedAccel = ts.nwaySpeedAccel;
        fireingAtATime = ts.fireingAtATime;
    }

    public void set_1(TurretState ts)
    {
        setFireIntervalRatio(ts, fireIntervalRatio);
    }

    public void setFireIntervalRatio(TurretState ts, float fir)
    {
        ts.fireCnt = fir * interval;
    }

    public void setRankNormal(float rank, bool isWide = false)
    {
        initParam();
        float rr = rand.nextFloat(0.5f);
        float nsr = 0.5f + rand.nextSignedFloat(0.3f);
        float nr = 0;
        float br = 0;
        float ir = 0;
        float intervalMax = INTERVAL_MAX;
        switch (gameState.mode_0())
        {
            case GameStateMode.CLASSIC:
            {
                br = 0;
                nr = br;
            }

                ir = GameMath.sqrt(rank * nsr) * 2;
                burstInterval = 3 + rand.nextInt(2);
                break;
            case GameStateMode.BASIC:
                if (isWide)
                {
                    nr = (rank * nsr * rr);
                    br = 0;
                    ir = (rank * nsr * (1 - rr));
                }
                else
                {
                    nr = 0;
                    br = (rank * nsr * rr);
                    ir = (rank * nsr * (1 - rr));
                }

                burstInterval = 3 + rand.nextInt(2);
                break;
            case GameStateMode.MODERN:
                if (isWide)
                {
                    nr = (rank * nsr * rr);
                    br = 0;
                    ir = (rank * nsr * (1 - rr));
                }
                else
                {
                    nr = 0;
                    br = (rank * nsr * rr);
                    ir = (rank * nsr * (1 - rr));
                }

                intervalMax = 120;
                burstInterval = 4 + rand.nextInt(4);
                break;
        }

        burstNum = GameMath.integer(GameMath.sqrt(br)) + 1;
        nway = GameMath.integer(GameMath.sqrt(nr)) + 1;
        interval = GameMath.integer((intervalMax / (ir + 1))) + 1;
        float sr = rank - nway + 1 - burstNum + 1 - ir;
        if (sr < 0.01f)
            sr = 0.01f;
        speed = GameMath.sqrt(sr * 0.66f);
        speed = speed * (0.2f);
        if (speed < 0.1f)
            speed = 0.1f;
        else
            speed = GameMath.sqrt(speed * 10) / 10;
        switch (gameState.mode_0())
        {
            case GameStateMode.CLASSIC:
                speed = speed * (0.36f);
                if (speed < 0.05f)
                    speed = 0.05f;
                else
                    speed = GameMath.sqrt(speed * 20) / 20;
                break;
            case GameStateMode.BASIC:
                speed = speed * (0.33f);
                break;
            case GameStateMode.MODERN:
                speed = speed * (0.25f);
                if (speed < 0.04f)
                    speed = 0.04f;
                if (speed > 0.04f)
                    speed = GameMath.sqrt(speed * 25) / 25;
                break;
        }

        nwayAngle = (1.66f + rand.nextFloat(0.33f)) / (1 + nway * 0.7f) * 0.06f;
        fireingAtATime = true;
        minimumFireDist = 10;
    }

    public void setRankMiddle(float rank)
    {
        initParam();
        float nr = 0;
        float br = 0;
        float ir = 0;
        float nwayDegRatio = 0;
        float intervalMax = INTERVAL_MAX;
        switch (gameState.mode_0())
        {
            case GameStateMode.CLASSIC:
            {
                br = 0;
                nr = br;
            }

                ir = GameMath.sqrt(rank * (0.5f + rand.nextSignedFloat(0.3f))) * 2;
                nwayDegRatio = 0;
                burstInterval = 3 + rand.nextInt(2);
                break;
            case GameStateMode.BASIC:
                if (rand.nextInt(3) == 0)
                {
                    nr = 0;
                    br = (rank * 0.4f) * (1.0f + rand.nextSignedFloat(0.2f));
                    ir = (rank * 0.5f) * (1.0f + rand.nextSignedFloat(0.2f));
                }
                else
                {
                    rank = rank * (0.5f);
                    nr = (rank * 0.3f) * (1.0f + rand.nextSignedFloat(0.2f));
                    br = (rank * 0.3f) * (1.0f + rand.nextSignedFloat(0.2f));
                    ir = (rank * 0.3f) * (1.0f + rand.nextSignedFloat(0.2f));
                }

                ir = ir * (1.5f);
                nwayDegRatio = 0.06f;
                burstInterval = 3 + rand.nextInt(2);
                break;
            case GameStateMode.MODERN:
                switch (rand.nextInt(5))
                {
                    case 0:
                        rank = rank * (1.2f);
                        nr = 0;
                        br = (rank * 0.7f) * (1.0f + rand.nextSignedFloat(0.2f));
                        ir = (rank * 0.2f) * (1.0f + rand.nextSignedFloat(0.2f));
                        break;
                    case 1 or 2:
                        nr = (rank * 0.7f) * (1.0f + rand.nextSignedFloat(0.2f));
                        br = 0;
                        ir = (rank * 0.2f) * (1.0f + rand.nextSignedFloat(0.2f));
                        break;
                    case 3 or 4:
                        rank = rank * (0.75f);
                        nr = (rank * 0.3f) * (1.0f + rand.nextSignedFloat(0.2f));
                        br = (rank * 0.3f) * (1.0f + rand.nextSignedFloat(0.2f));
                        ir = (rank * 0.3f) * (1.0f + rand.nextSignedFloat(0.2f));
                        break;
                }

                nwayDegRatio = 1;
                intervalMax = 120;
                burstInterval = 4 + rand.nextInt(8);
                break;
        }

        bool acf = false;
        burstNum = GameMath.integer(GameMath.sqrt(br)) + 1;
        if (((burstNum > 1)) && ((rand.nextInt(3) > 0)))
        {
            acf = true;
            nr = nr * (0.9f);
            ir = ir * (0.9f);
            rank = rank * (0.9f);
        }

        nway = GameMath.integer(GameMath.sqrt(nr)) + 1;
        interval = GameMath.integer((intervalMax / (GameMath.sqrt(ir + 1)))) + 1;
        float sr = rank - burstNum + 1 - nway + 1 - ir;
        if (sr < 0.01f)
            sr = 0.01f;
        speed = GameMath.sqrt(sr * 0.66f);
        speed = speed * (0.2f);
        if (speed < 0.1f)
            speed = 0.1f;
        else
            speed = GameMath.sqrt(speed * 10) / 10;
        switch (gameState.mode_0())
        {
            case GameStateMode.CLASSIC:
                speed = speed * (0.36f);
                if (speed < 0.05f)
                    speed = 0.05f;
                else
                    speed = GameMath.sqrt(speed * 20) / 20;
                break;
            case GameStateMode.BASIC:
                speed = speed * (0.4f);
                break;
            case GameStateMode.MODERN:
                speed = speed * (0.22f);
                if (speed < 0.04f)
                    speed = 0.04f;
                if (speed > 0.04f)
                    speed = GameMath.sqrt(speed * 25) / 25;
                break;
        }

        if (acf)
        {
            speedAccel = (speed * (0.2f + burstNum * 0.05f + rand.nextFloat(0.1f))) / (burstNum - 1);
            if (rand.nextInt(2) == 0)
                speedAccel = speedAccel * (-1);
        }

        if ((((((((gameState.mode_0() == GameStateMode.BASIC))) && ((nway > 1))))) && ((rand.nextInt(3) == 0))))
        {
            speed = speed * (0.9f);
            nwaySpeedAccel = (speed * (0.2f + nway * 0.05f + rand.nextFloat(0.1f))) / (nway - 1);
            if (rand.nextInt(2) == 0)
                nwaySpeedAccel = nwaySpeedAccel * (-1);
        }

        if (nway > 1)
            nwayAngle = (1.66f + rand.nextFloat(0.33f)) / (1 + nway * 0.7f) * nwayDegRatio;
        if (rand.nextInt(3) == 0)
            fireingAtATime = true;
        minimumFireDist = 5;
    }

    public bool move_3(TurretState ts, float time = 1, float anger = 0)
    {
        if (_disabled)
            return true;
        float itv = interval * ((1 - anger) * 0.99f + 0.01f);
        if (itv < 3)
            itv = 3;
        if (ts.fireCnt > itv)
            ts.fireCnt = itv;
        float spd = speed * (1 + anger * 0.2f);
        if (fireingAtATime)
        {
            ts.fireCnt = ts.fireCnt - (time);
            if (ts.fireCnt <= 0)
            {
                ts.fireCnt = itv;
                if (ts.fireCnt < 3)
                    ts.fireCnt = 3;
                if (isAbleToFire(ts.pos))
                {
                    float sp = spd - speedAccel * (burstNum - 1) / 2;
                    for (int i = 0; i < burstNum; i++)
                    {
                        float d = ts.deg - nwayAngle * (nway - 1) / 2 + nwayBaseDeg;
                        float nsp = sp - nwaySpeedAccel * ts.nwaySpeedAccelDir * (nway - 1) / 2;
                        for (int j = 0; j < nway; j++)
                        {
                            Bullet b = bullets.getInstance();
                            if ((!(((b) != null))))
                                break;
                            b.setAt(bulletSpec, ts.pos, d, nsp * SPEED_RATIO);
                            b.setWaitCnt(i * burstInterval);
                            d = d + (nwayAngle);
                            nsp = nsp + (nwaySpeedAccel * ts.nwaySpeedAccelDir);
                        }

                        sp = sp + (speedAccel);
                    }

                    ts.nwaySpeedAccelDir = ts.nwaySpeedAccelDir * (-1);
                }
            }
        }
        else
        {
            if (ts.burstNum <= 0)
            {
                ts.fireCnt = ts.fireCnt - (time);
                if (ts.fireCnt <= 0)
                {
                    ts.fireCnt = itv;
                    if (ts.fireCnt < 3)
                        ts.fireCnt = 3;
                    ts.burstNum = burstNum;
                    ts.burstCnt = 0;
                    ts.speed = spd - speedAccel * (ts.burstNum - 1) / 2;
                }
            }

            if (ts.burstNum > 0)
            {
                ts.burstCnt = ts.burstCnt - (time);
                if (ts.burstCnt <= 0)
                {
                    ts.burstCnt = burstInterval;
                    ts.burstNum--;
                    if (isAbleToFire(ts.pos))
                    {
                        float d = ts.deg - nwayAngle * (nway - 1) / 2 + nwayBaseDeg;
                        float nsp = ts.speed - nwaySpeedAccel * ts.nwaySpeedAccelDir * (nway - 1) / 2;
                        for (int i = 0; i < nway; i++)
                        {
                            Bullet b = bullets.getInstance();
                            if ((!(((b) != null))))
                                break;
                            b.setAt(bulletSpec, ts.pos, d, nsp * SPEED_RATIO);
                            d = d + (nwayAngle);
                            nsp = nsp + (nwaySpeedAccel * ts.nwaySpeedAccelDir);
                        }
                    }

                    ts.speed = ts.speed + (speedAccel);
                }
            }
        }

        return true;
    }

    public bool isAbleToFire(Vector p)
    {
        if ((gameState.mode_0() != GameStateMode.MODERN))
            return (p.y > 0);
        else
            return (((p.y > 0)) && ((p.dist_1(player.pos()) > minimumFireDist)));
    }

    public bool disabled(bool v)
    {
        _disabled = v;
        return _disabled;
    }
}
