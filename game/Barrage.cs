// Copyright 2004 Kenta Cho. All rights reserved.
using static GameMath;

class Barrage
{
    // TODO(tcs): give parser a value
    public List<int> parser;
    // TODO(tcs): give rank a value
    public List<float> rank;
    // TODO(tcs): give speed a value
    public List<float> speed;
    public int shape = 0;
    public int color = 0;
    public int prevWait = 0;
    public int postWait = 0;
    public float size = 0;
    public float yReverse = 0;

    public BulletActor addTopBullet(BulletActorPool bullets, BulletTarget target, int type)
    {
        if (size <= 0) return null;
        int cl = type == BulletType.SHIP ? 3 : color;
        float reverse = type == BulletType.SHIP ? -1 : 1;
        return bullets.addTopBullet(parser, rank, speed, 0, 0, PI / 2 * 3, 0,
            shape, cl, size, reverse, yReverse * reverse, target, type, prevWait, postWait);
    }
}

class BulletInst : PatternBody
{
    // TODO(tcs): give world a value
    public static BulletWorld world;
    // TODO(tcs): give now a value
    public static BulletInst now;
    // TODO(tcs): a field cannot start with a call: set it in Init(), or let Rand be made with new
    public static Rand random = Rand.Make();
    public required BulletActor owner;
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
    public List<float> ranks = Lists.Repeat(0.0f, 8);
    public List<float> speeds = Lists.Repeat(0.0f, 8);
    public bool deactivated = false;
    // TODO(tcs): give target a value
    public BulletTarget target;
    // TODO(tcs): give stageManager a value
    public StageManager stageManager;
    public List<PatternState> Scripts = [];

    public float GetDirection() { return rtod(deg); }
    public void SetDirection(float value) { deg = dtor(value); }
    public float GetSpeed() { return velocity * 6.2f; }
    public void SetSpeed(float value) { velocity = value * (10f / 62); }
    public float GetAccelX() { return acc.x; }
    public void SetAccelX(float value) { acc.x = value * (10f / 62); }
    public float GetAccelY() { return acc.y; }
    public void SetAccelY(float value) { acc.y = value * (10f / 62); }
    public float GetAim()
    {
        Vector p = target.getTargetPos();
        return rtod((atan2(p.x - pos.x, p.y - pos.y) * xReverse + PI / 2) * yReverse - PI / 2);
    }
    public float GetRank()
    {
        if (type != BulletType.ENEMY) return rankNum;
        float rank = rankNum + (1 - rankNum) * stageManager.rank / (1 + morphNum * 0.33f);
        return rank > 1 ? 1 : rank;
    }
    // TODO(tcs): make this property two methods, or a field
    public float speedRank()
    {
        get { return type == BulletType.ENEMY ? speedRankNum * stageManager.speedRank : speedRankNum; }
        set { speedRankNum = value; }
    }
    public static void setRandSeed(int seed) { random.setSeed(seed); }
    public void setStageManager(StageManager manager) { stageManager = manager; }
    public static List<PatternState> createRunner(int pattern)
    {
        List<int> roots = BarrageCode.Roots(pattern);
        // TODO(tcs): fill this list: every item needs a value
        var states = [];
        for (int i = 0; i < roots.Count; i++) states[i] = BarrageCode.Create(roots[i], Lists.Repeat(0.0f, BarrageCode.ParameterCount));
        return states;
    }
    public void setRunner(List<PatternState> runner)
    {
        Scripts.Clear();
        foreach (var script in runner) Scripts.Add(script);
    }
    public void set(float x, float y, float deg, float speed, float rank)
    {
        pos.x = x; pos.y = y; acc.y = 0; acc.x = acc.y;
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
        xReverse = xr; yReverse = yr; this.target = target; this.type = type; deactivated = false;
    }
    public void resetMorph() { morphIdx = 0; }
    public void move()
    {
        now = this;
        world.Turn = world.pool.getTurn();
        if (!PatternRunner.Ended(Scripts)) PatternRunner.Run(Scripts, this, world);
    }
    public bool isEnd() { return PatternRunner.Ended(Scripts); }
    public void remove() { Scripts.Clear(); }
}

class BulletWorld : PatternWorld
{
    public float Turn = 0;
    public required BulletActorPool pool;
    public float GetTurn() { return Turn; }
    public float RandomValue() { return BulletInst.random.nextFloat(1); }
    public void Fire(PatternBody parent, float direction, float speed, int program, List<float> args)
    {
        if (program < 0) pool.addBullet(dtor(direction), speed * (10f / 62));
        else pool.addScriptBullet(BarrageCode.Create(program, args), dtor(direction), speed * (10f / 62));
    }
    public void Vanish(PatternBody body) { ((BulletInst)body).owner.remove(); }
}
    static class BulletType { public const int ENEMY = 0;
    public const int SHIP = 1;
    public const int MOVE = 2; }
