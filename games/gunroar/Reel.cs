// Copyright 2005 Kenta Cho. Some rights reserved.

class ScoreReel
{
    public const int MAX_DIGIT = 16;
    public int score = 0;
    public int targetScore = 0;
    public int actualScore = 0;
    public int digit = 1;
    public List<NumReel> numReel = [];

    public void init()
    {
        for (int i = 0; i < MAX_DIGIT; i++)
            numReel.Add(new NumReel { });
    }

    public void clear(int digit = 9)
    {
        actualScore = 0;
        targetScore = 0;
        score = 0;

        this.digit = digit;
        for (int i = 0; i < digit; i++)
            numReel[i].clear();
    }

    public void move()
    {
        for (int i = 0; i < digit; i++)
            numReel[i].move();
    }

    public void draw(List<float> model, float x, float y, float s)
    {
        float lx = x;
        float ly = y;
        for (int i = 0; i < digit; i++)
        {
            numReel[i].draw(model, lx, ly, s);
            lx = lx - (s * 2);
        }
    }

    public void addReelScore(int actual)
    {
        targetScore = targetScore + (actual);
        int ts = targetScore;
        for (int i = 0; i < digit; i++)
        {
            numReel[i].setTargetDeg((float)ts * 360 / 10);
            ts = ts / (10);
            if (ts < 0)
                break;
        }
    }

    public void accelerate()
    {
        for (int i = 0; i < digit; i++)
            numReel[i].accelerate();
    }

    public void addActualScore(int actual)
    {
        actualScore = actualScore + (actual);
    }
}

class NumReel
{
    public const float VEL_MIN = 5;
    public static GunroarRand rand = new GunroarRand { };
    public float deg = 0;
    public float _targetDeg = 0;
    public float ofs = 0;
    public float velRatio = 1;
    public static void setRandSeed(int seed)
    {
        rand.setSeed(seed);
    }

    public void init()
    {
        _targetDeg = 0;
        deg = 0;

        ofs = 0;
        velRatio = 1;
    }

    public void clear()
    {
        init();
    }

    public void move()
    {
        float vd = _targetDeg - deg;
        vd = vd * (0.05f * velRatio);
        if (vd < VEL_MIN * velRatio)
            vd = VEL_MIN * velRatio;
        deg = deg + (vd);
        if (deg > _targetDeg)
            deg = _targetDeg;
    }

    public void draw(List<float> model, float x, float y, float s)
    {
        List<float>? color = null;
        int n = GameMath.integer(((deg * 10 / 360 + 0.99f) + 1)) % 10;
        float d = deg % 360;
        float od = d - n * 360 / 10;
        od = od - (15);
        od = GameMath.normalizeDeg360(od);
        od = od * (1.5f);
        for (int i = 0; i < 3; i++)
        {
            List<float> parent1 = model;
            if (ofs > 0.005f)
                model = Transform.Translate(model, x + rand.nextSignedFloat(1) * ofs, y + rand.nextSignedFloat(1) * ofs, 0);
            else
                model = Transform.Translate(model, x, y, 0);
            model = Transform.Rotate(model, od, 1, 0, 0);
            model = Transform.Translate(model, 0, 0, s * 2.4f);
            model = Transform.Scale(model, s, -s, s);
            float a = 1 - Math.Abs((od + 15) / (360 / 10 * 1.5f)) / 2;
            if (a < 0)
                a = 0;
            color = [a, a, a, 1];
            Letter.drawLetter_2(model, n, 2, color);
            color = [a / 2, a / 2, a / 2, 1];
            Letter.drawLetter_2(model, n, 3, color);
            model = parent1;
            n--;
            if (n < 0)
                n = 9;
            od = od + (360 / 10 * 1.5f);
            od = GameMath.normalizeDeg360(od);
        }

        ofs = ofs * (0.95f);
    }

    public void setTargetDeg(float td)
    {
        if ((td - _targetDeg) > 1)
            ofs = ofs + (0.1f);
        _targetDeg = td;
    }

    public void accelerate()
    {
        velRatio = 4;
    }
}

class NumIndicator
{
    public bool exists = false;
    public static GunroarRand rand = new GunroarRand { };
    public const float TARGET_Y_MIN = -7;
    public const float TARGET_Y_MAX = 7;
    public const float TARGET_Y_INTERVAL = 1;
    public static float targetY = TARGET_Y_MIN;
    public Vector pos = new Vector { };
    public Vector vel = new Vector { };
    public int n = 0;
    public int type = 0;
    public float size = 0;
    public int cnt = 0;
    public float alpha = 1;
    public List<NumIndicatorTarget> target = [new NumIndicatorTarget { }, new NumIndicatorTarget { }, new NumIndicatorTarget { }, new NumIndicatorTarget { }];
    public int targetIdx = 0;
    public int targetNum = 0;
    public static void setRandSeed(int seed)
    {
        rand.setSeed(seed);
    }

    public static void initTargetY()
    {
        targetY = TARGET_Y_MIN;
    }

    public static float getTargetY()
    {
        float ty = targetY;
        targetY = targetY + (TARGET_Y_INTERVAL);
        if (targetY > TARGET_Y_MAX)
            targetY = TARGET_Y_MIN;
        return ty;
    }

    public static void decTargetY()
    {
        targetY = targetY - (TARGET_Y_INTERVAL);
        if (targetY < TARGET_Y_MIN)
            targetY = TARGET_Y_MAX;
    }

    public void setUp_4(int n, int type, float size, Vector p)
    {
        setUp_5(n, type, size, p.x, p.y);
    }

    public void setUp_5(int n, int type, float size, float x, float y)
    {
        var scoreReel = Game.manager.scoreReel;
        if (exists && (this.type == NumIndicatorIndicatorType.SCORE))
        {
            if (target[targetIdx].flyingTo == NumIndicatorFlyingToType.RIGHT)
                decTargetY();
            scoreReel.addReelScore(target[targetNum - 1].n);
        }

        this.n = n;
        this.type = type;
        this.size = size;
        pos.x = x;
        pos.y = y;
        targetIdx = -1;
        targetNum = 0;
        alpha = 0.1f;
        exists = true;
    }

    public void addTarget(float x, float y, int flyingTo, float initialVelRatio, float size, int n, int cnt)
    {
        target[targetNum].pos.x = x;
        target[targetNum].pos.y = y;
        target[targetNum].flyingTo = flyingTo;
        target[targetNum].initialVelRatio = initialVelRatio;
        target[targetNum].size = size;
        target[targetNum].n = n;
        target[targetNum].cnt = cnt;
        targetNum++;
    }

    public void gotoNextTarget()
    {
        var scoreReel = Game.manager.scoreReel;
        targetIdx++;
        if (targetIdx > 0)
            SoundManager.playSe("score_up.wav");
        if (targetIdx >= targetNum)
        {
            if (target[targetIdx - 1].flyingTo == NumIndicatorFlyingToType.BOTTOM)
                scoreReel.addReelScore(target[targetIdx - 1].n);
            exists = false;
            return;
        }

        switch (target[targetIdx].flyingTo)
        {
            case NumIndicatorFlyingToType.RIGHT:
            {
                vel.x = -0.3f + rand.nextSignedFloat(0.05f);
                vel.y = rand.nextSignedFloat(0.1f);
                break;
            }

            case NumIndicatorFlyingToType.BOTTOM:
            {
                vel.x = rand.nextSignedFloat(0.1f);
                vel.y = 0.3f + rand.nextSignedFloat(0.05f);
                decTargetY();
                break;
            }
            default:
                break;
        }

        vel.opMulAssign(target[targetIdx].initialVelRatio);
        cnt = target[targetIdx].cnt;
    }

    public void move()
    {
        if (targetIdx < 0)
            return;
        Vector tp = target[targetIdx].pos;
        switch (target[targetIdx].flyingTo)
        {
            case NumIndicatorFlyingToType.RIGHT:
            {
                vel.x = vel.x + ((tp.x - pos.x) * 0.0036f);
                pos.y = pos.y + ((tp.y - pos.y) * 0.1f);
                if (Math.Abs(pos.y - tp.y) < 0.5f)
                    pos.y = pos.y + ((tp.y - pos.y) * 0.33f);
                alpha = alpha + ((1 - alpha) * 0.03f);
                break;
            }

            case NumIndicatorFlyingToType.BOTTOM:
            {
                pos.x = pos.x + ((tp.x - pos.x) * 0.1f);
                vel.y = vel.y + ((tp.y - pos.y) * 0.0036f);
                alpha = alpha * (0.97f);
                break;
            }
            default:
                break;
        }

        vel.opMulAssign(0.98f);
        size = size + ((target[targetIdx].size - size) * 0.025f);
        pos.opAddAssign(vel);
        int vn = GameMath.integer(((target[targetIdx].n - n) * 0.2f));
        if ((vn < 10) && (vn > -10))
            n = target[targetIdx].n;
        else
            n = n + (vn);
        switch (target[targetIdx].flyingTo)
        {
            case NumIndicatorFlyingToType.RIGHT:
            {
                if (pos.x > tp.x)
                {
                    pos.x = tp.x;
                    vel.x = vel.x * (-0.05f);
                }

                break;
            }

            case NumIndicatorFlyingToType.BOTTOM:
            {
                if (pos.y < tp.y)
                {
                    pos.y = tp.y;
                    vel.y = vel.y * (-0.05f);
                }

                break;
            }
            default:
                break;
        }

        cnt--;
        if (cnt < 0)
            gotoNextTarget();
    }

    public void draw(List<float> model)
    {
        List<float>? color = null;
        color = [alpha, alpha, alpha, 1];
        switch (type)
        {
            case NumIndicatorIndicatorType.SCORE:
            {
                Letter.drawNumSign(model, n, pos.x, pos.y, size, Letter.LINE_COLOR, -1, -1, color);
                break;
            }

            case NumIndicatorIndicatorType.MULTIPLIER:
            {
                color = [alpha, alpha, alpha, 1];
                Letter.drawNumSign(model, n, pos.x, pos.y, size, Letter.LINE_COLOR, 33, 3, color);
                break;
            }
            default:
                break;
        }
    }
}

class NumIndicatorPool
{
    public ActorPool<NumIndicator> pool = new ActorPool<NumIndicator> { };

    public void init(int n)
    {
        pool.fill(n, () => new NumIndicator { });
    }

    public NumIndicator getInstanceForced()
    {
        return pool.getInstanceForced();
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
}

class NumIndicatorTarget
{
    public Vector pos = new Vector { };
    public int flyingTo = 0;
    public float initialVelRatio = 0;
    public float size = 0;
    public int n = 0;
    public int cnt = 0;
}

static class NumIndicatorFlyingToType
{
    public const int RIGHT = 0;
    public const int BOTTOM = 1;
}

static class NumIndicatorIndicatorType
{
    public const int SCORE = 0;
    public const int MULTIPLIER = 1;
}
