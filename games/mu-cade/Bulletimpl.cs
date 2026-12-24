// Copyright 2004 Kenta Cho. Some rights reserved.

class BulletImpl : PatternBody
{
    public List<ParserParam> parserParam = [];
    public int parserIdx = 0;
    public float xReverse = 0;
    public float yReverse = 0;
    public required BulletTarget target;
    // 敵の持つ始めの弾。そこから生まれた弾では null。
    public BulletActor? rootBullet = null;
    public Vector pos = new Vector { };
    public Vector acc = new Vector { };
    public required int id;
    public float deg = 0;
    public float velocity = 0;
    public List<PatternState> Scripts = [];

    public float GetDirection()
    {
        return GameMath.rtod(deg);
    }

    public void SetDirection(float value)
    {
        deg = GameMath.dtor(value);
    }

    public float GetSpeed()
    {
        return velocity * 6.2f;
    }

    public void SetSpeed(float value)
    {
        velocity = value * (10f / 62);
    }

    public float GetAccelX()
    {
        return acc.x;
    }

    public void SetAccelX(float value)
    {
        acc.x = value * (10f / 62);
    }

    public float GetAccelY()
    {
        return acc.y;
    }

    public void SetAccelY(float value)
    {
        acc.y = value * (10f / 62);
    }

    public float GetAim()
    {
        float x = Bullet.target.x - pos.x;
        return GameMath.rtod((GameMath.atan2(-x, Bullet.target.y - pos.y) * xReverse + Math.PI / 2) * yReverse - Math.PI / 2);
    }

    public float GetRank()
    {
        return patternRank();
    }

    public float GetTurn()
    {
        return Game.manager.bullets.cnt;
    }

    public float RandomValue()
    {
        return Bullet.random.nextFloat(1);
    }

    public void Fire(float direction, float speed, int program, List<float> args)
    {
        if (program < 0)
            Game.manager.bullets.addSimpleBullet(this, GameMath.dtor(direction), speed * (10f / 62));
        else
            Game.manager.bullets.addScriptBullet(this, BarrageCode.Create(program, args), GameMath.dtor(direction), speed * (10f / 62));
    }

    public void Vanish()
    {
        Game.manager.bullets.pool.actor[id].remove_0();
    }

    public void reset(float x, float y, float deg, float speed, float rank)
    {
        pos.x = x;
        pos.y = y;
        acc.x = 0;
        acc.y = 0;
        this.deg = deg;
        velocity = speed;
        Scripts.Clear();
    }

    public void start(List<PatternState> runner, float x, float y, float deg, float speed, float rank)
    {
        reset(x, y, deg, speed, rank);
        setRunner(runner);
    }

    public void setRunner(List<PatternState> runner)
    {
        Scripts.Clear();
        foreach (var state in runner)
            Scripts.Add(state);
    }

    public void move_0()
    {
        if (!PatternRunner.Ended(Scripts))
            PatternRunner.Run(Scripts, this);
    }

    public bool isEnd()
    {
        return PatternRunner.Ended(Scripts);
    }

    public void remove_0()
    {
        Scripts.Clear();
    }

    public void setParamFirst(List<ParserParam> parserParam, float xReverse, float yReverse, BulletTarget target, BulletActor? rootBullet)
    {
        this.parserParam = parserParam;
        this.xReverse = xReverse;
        this.yReverse = yReverse;
        this.target = target;
        this.rootBullet = rootBullet;
        parserIdx = 0;
    }

    public void setParam(BulletImpl bi)
    {
        parserParam = bi.parserParam;
        xReverse = bi.xReverse;
        yReverse = bi.yReverse;
        target = bi.target;
        rootBullet = null;
        parserIdx = bi.parserIdx;
    }

    public bool gotoNextParser()
    {
        parserIdx++;
        if (parserIdx >= parserParam.Count)
        {
            parserIdx--;
            return false;
        }
        else
        {
            return true;
        }
    }

    public int getParser()
    {
        return parserParam[parserIdx].parser;
    }

    public void resetParser()
    {
        parserIdx = 0;
    }

    public float patternRank()
    {
        ParserParam pp = parserParam[parserIdx];
        float r = pp.rank;
        if (r > 1)
            r = 1;
        return r;
    }

    public void slowdown()
    {
        foreach (var p in parserParam)
            p.speed *= 0.5f;
    }

    public float getSpeedRank()
    {
        return parserParam[parserIdx].speed;
    }
}

class ParserParam
{
    public required int parser;
    public required float rank;
    public required float speed;
}
