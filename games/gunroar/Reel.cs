// Copyright 2005 Kenta Cho. Some rights reserved.

class ScoreReel
{
    public const int MAX_DIGIT = 16;
    public int score = 0;
    public int targetScore = 0;
    public int _actualScore = 0;
    public int digit = 0;
    // TODO(tcs): fill this list: every item needs a value
    public List<NumReel> numReel = [];
    public static ScoreReel Make()
    {
        var made = new ScoreReel { };
        for (int index1 = 0; index1 < MAX_DIGIT; index1++)
        {
            made.numReel[index1] = NumReel.Make();
        }
        made.digit = 1;
        return made;
    }

    public void clear(int digit = 9)
    {
        {
            _actualScore = 0;
            targetScore = _actualScore;
            score = targetScore;
        }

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
        _actualScore = _actualScore + (actual);
    }

    // TODO(tcs): make this property two methods, or a field
    public int actualScore()
    {
        get
        {
            return _actualScore;
        }

        set
        {
            _actualScore = value;
        }
    }
}

class NumReel
{
    public const float VEL_MIN = 5;
    public static GunroarRand rand = Gunroarnew Rand { };
    public float deg = 0;
    public float _targetDeg = 0;
    public float ofs = 0;
    public float velRatio = 0;
    public static void setRandSeed(int seed)
    {
        rand.setSeed(seed);
    }

    public static NumReel Make()
    {
        var made = new NumReel { };
        made.init();
        return made;
    }

    public void init()
    {
        {
            _targetDeg = 0;
            deg = _targetDeg;
        }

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
        List<float> color = null;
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
            float a = 1 - GameMath.fabs((od + 15) / (360 / 10 * 1.5f)) / 2;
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

    public static GunroarRand rand = Gunroarnew Rand { };
    public const float TARGET_Y_MIN = -7;
    public const float TARGET_Y_MAX = 7;
    public const float TARGET_Y_INTERVAL = 1;
    public static float targetY = TARGET_Y_MIN;
    // TODO(tcs): give scoreReel a value
    public ScoreReel scoreReel;
    public Vector pos = new Vector { };
    public Vector vel = new Vector { };
    public int n = 0;
    public int type = 0;
    public float size = 0;
    public int cnt = 0;
    public float alpha = 0;
    // TODO(tcs): fill this list: every item needs a value
    public List<NumIndicatorTarget> target = [];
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

    public static NumIndicator Make()
    {
        var numIndicator = new NumIndicator { };
        for (int i = 0; i < 4; i++)
            numIndicator.target[i] = new NumIndicatorTarget { };
        numIndicator.pos = new Vector { };
        numIndicator.vel = new Vector { };
        for (int index0 = 0; index0 < 4; index0++)
        {
            numIndicator.target[index0].pos = new Vector { };
            numIndicator.target[index0].initialVelRatio = 0;
            numIndicator.target[index0].size = 0;
        }
        {
            numIndicator.targetNum = 0;
            numIndicator.targetIdx = numIndicator.targetNum;
        }
        numIndicator.alpha = 1;
        return numIndicator;
    }

    // TODO(tcs): this is no TinyC#: type object
    public void init(List<object> args)
    {
        scoreReel = (ScoreReel)args[0];
    }

    public void set_4(int n, int type, float size, Vector p)
    {
        set_5(n, type, size, p.x, p.y);
    }

    public void set_5(int n, int type, float size, float x, float y)
    {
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
                if (GameMath.fabs(pos.y - tp.y) < 0.5f)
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
        }

        cnt--;
        if (cnt < 0)
            gotoNextTarget();
    }

    public void draw(List<float> model, Mesh particles = null)
    {
        List<float> color = null;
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
        }
    }
}

class NumIndicatorPool
{
    public required ActorPool<NumIndicator> pool;
    // TODO(tcs): this is no TinyC#: type object
    public static NumIndicatorPool Make(int n, List<object> args) =>
        new NumIndicatorPool { pool = ActorPool<NumIndicator>.Make(n, args, () => NumIndicator.Make()) };

    public NumIndicator getInstanceForced()
    {
        return pool.getInstanceForced();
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
