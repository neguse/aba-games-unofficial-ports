// Copyright 2004 Kenta Cho. All rights reserved.

class Barrage
{
    // どれも空なら、撃たない弾幕。
    public List<int> parser = [];
    public List<float> rank = [];
    public List<float> speed = [];
    public int shape = 0;
    public int color = 0;
    public int prevWait = 0;
    public int postWait = 0;
    public float size = 0;
    public float yReverse = 0;

    public BulletActor? addTopBullet(BulletActorPool bullets, BulletTarget target, int type)
    {
        if (size <= 0) return null;
        int cl = type == BulletType.SHIP ? 3 : color;
        float reverse = type == BulletType.SHIP ? -1 : 1;
        return bullets.addTopBullet(parser, rank, speed, 0, 0, Math.PI / 2 * 3, 0,
            shape, cl, size, reverse, yReverse * reverse, target, type, prevWait, postWait);
    }
}

class BulletInst : PatternBody
{
    public static Rand random = new Rand { };
    public Vector pos = new Vector { };
    public Vector acc = new Vector { };
    public float deg = 0;
    public float velocity = 0;
    public float rankNum = 0;
    public float speedRankNum = 0;
    public float bulletSize = 0;
    public float xReverse = 0;
    public float yReverse = 0;
    public int shape = 0;
    public int color = 0;
    public int type = 0;
    public int morphNum = 0;
    public int morphIdx = 0;
    public List<int> parser = Lists.Repeat(0, 8);
    public List<float> ranks = Lists.Repeat(0f, 8);
    public List<float> speeds = Lists.Repeat(0f, 8);
    public bool deactivated = false;
    // 弾幕のプログラムが、この弾を消した。
    public bool vanished = false;
    public BulletTarget target = new VirtualBulletTarget { };
    public List<PatternState> Scripts = [];

    public float GetDirection() { return GameMath.rtod(deg); }
    public void SetDirection(float value) { deg = GameMath.dtor(value); }
    public float GetSpeed() { return velocity * 6.2f; }
    public void SetSpeed(float value) { velocity = value * (10f / 62); }
    public float GetAccelX() { return acc.x; }
    public void SetAccelX(float value) { acc.x = value * (10f / 62); }
    public float GetAccelY() { return acc.y; }
    public void SetAccelY(float value) { acc.y = value * (10f / 62); }
    public float GetAim()
    {
        Vector p = target.getTargetPos();
        return GameMath.rtod((Math.Atan2(p.x - pos.x, p.y - pos.y) * xReverse + Math.PI / 2) * yReverse - Math.PI / 2);
    }
    public float GetRank()
    {
        if (type != BulletType.ENEMY) return rankNum;
        float rank = rankNum + (1 - rankNum) * Game.manager.stageManager.rank / (1 + morphNum * 0.33f);
        return rank > 1 ? 1 : rank;
    }
    public float speedRank() { return type == BulletType.ENEMY ? speedRankNum * Game.manager.stageManager.speedRank : speedRankNum; }
    public float GetTurn() { return Game.manager.bullets.getTurn(); }
    public float RandomValue() { return random.nextFloat(1); }
    public void Fire(float direction, float speed, int program, List<float> args)
    {
        var bullets = Game.manager.bullets;
        if (program < 0) bullets.addBullet(this, GameMath.dtor(direction), speed * (10f / 62));
        else bullets.addScriptBullet(this, BarrageCode.Create(program, args), GameMath.dtor(direction), speed * (10f / 62));
    }
    public void Vanish() { vanished = true; }
    public static void setRandSeed(int seed) { random.setSeed(seed); }
    public static List<PatternState> createRunner(int pattern)
    {
        List<PatternState> states = [];
        PatternRunner.Start(states, pattern);
        return states;
    }
    public void setRunner(List<PatternState> runner) { Scripts = runner; }
    public void set(float x, float y, float deg, float speed, float rank)
    {
        pos.x = x; pos.y = y; acc.x = 0; acc.y = 0;
        this.deg = deg; velocity = speed; rankNum = rank;
        Scripts.Clear();
    }
    public void setPattern(List<PatternState> runner, float x, float y, float deg, float speed, float rank)
    {
        set(x, y, deg, speed, rank); setRunner(runner);
    }
    public void setMorph(List<int> parsers, List<float> ranks, List<float> speeds, int count, int index)
    {
        morphNum = count; morphIdx = index;
        for (int i = 0; i < count; i++)
        {
            parser[i] = parsers[i]; this.ranks[i] = ranks[i]; this.speeds[i] = speeds[i];
        }
    }
    public void setParam(float sr, int shape, int color, float size, float xr, float yr, BulletTarget target, int type)
    {
        speedRankNum = sr; this.shape = shape; this.color = color; bulletSize = size;
        xReverse = xr; yReverse = yr; this.target = target; this.type = type; deactivated = false; vanished = false;
    }
    public void resetMorph() { morphIdx = 0; }
    public void move()
    {
        if (!PatternRunner.Ended(Scripts)) PatternRunner.Run(Scripts, this);
    }
    public bool isEnd() { return PatternRunner.Ended(Scripts); }
    public void remove() { Scripts.Clear(); }
}

static class BulletType
{
    public const int ENEMY = 0;
    public const int SHIP = 1;
    public const int MOVE = 2;
}
