// Copyright 2003 Kenta Cho. All rights reserved.

class P47Bullet : PatternBody
{
    public const int MORPH_MAX = 8;
    // TODO(tcs): give world a value
    public static P47World world;
    // TODO(tcs): give now a value
    public static P47Bullet now;
    public static Vector target = new Vector { };
    public static P47Rand random = new P47Rand { };
    public required BulletActor owner;
    public Vector pos = new Vector { };
    public Vector acc = new Vector { };
    public float deg = 0;
    public float velocity = 0;
    public float rankNum = 0;
    public float speedRank = 0;
    public float bulletSize = 0;
    public float xReverse = 0;
    public int shape = 0;
    public int color = 0;
    public int morphNum = 0;
    public int morphIdx = 0;
    public int morphCnt = 0;
    public int baseMorphIdx = 0;
    public int baseMorphCnt = 0;
    public List<int> morphParser = Lists.Repeat(0, 8);
    public bool isMorph = false;
    public List<PatternState> Scripts = [];
    public float GetDirection() { return GameMath.rtod(deg); }
    public void SetDirection(float value) { deg = GameMath.dtor(value); }
    public float GetSpeed() { return velocity * 6.2f; }
    public void SetSpeed(float value) { velocity = value * (10f / 62); }
    public float GetAccelX() { return acc.x; }
    public void SetAccelX(float value) { acc.x = value * (10f / 62); }
    public float GetAccelY() { return acc.y; }
    public void SetAccelY(float value) { acc.y = value * (10f / 62); }
    public float GetAim() { return GameMath.rtod(atan2(target.x - pos.x, target.y - pos.y) * xReverse); }
    public float GetRank() { return rankNum; }
    public static void setRandSeed(int seed) { random.setSeed(seed); }
    public static List<PatternState> createRunner(int pattern)
    {
        List<int> roots = BarrageCode.Roots(pattern);
        // TODO(tcs): fill this list: every item needs a value
        var states = [];
        for (int index0 = 0; index0 < roots.Count; index0++) states[index0] = BarrageCode.Create(roots[index0], [0, 0, 0]);
        return states;
    }
    public void setRunner(List<PatternState> runner)
    {
        Scripts.Clear(); foreach (var script in runner) Scripts.Add(script);
    }
    public void set(float x, float y, float deg, float velocity, float rankNum)
    {
        pos.x = x; pos.y = y; acc.x = 0; acc.y = 0;
        this.deg = deg; this.velocity = velocity; this.rankNum = rankNum; Scripts.Clear();
    }
    public void setPattern(List<PatternState> runner, float x, float y, float deg, float velocity, float rankNum)
    {
        set(x, y, deg, velocity, rankNum); setRunner(runner);
    }
    public void setMorph(List<int> parsers, int num, int idx, int count)
    {
        if (count <= 0) { isMorph = false; return; }
        isMorph = true; morphCnt = count; baseMorphCnt = count; morphNum = num;
        for (int index1 = 0; index1 < num; index1++) morphParser[index1] = parsers[index1];
        morphIdx = idx >= num ? 0 : idx; baseMorphIdx = morphIdx;
    }
    public void resetMorph() { morphIdx = baseMorphIdx; morphCnt = baseMorphCnt; }
    public void setParam(float sr, int sh, int cl, float sz, float xr)
    { speedRank = sr; shape = sh; color = cl; bulletSize = sz; xReverse = xr; }
    public void move()
    {
        now = this; world.Turn = world.pool.getTurn();
        if (!PatternRunner.Ended(Scripts)) PatternRunner.Run(Scripts, this, world);
    }
    public bool isEnd() { return PatternRunner.Ended(Scripts); }
    public void remove() { Scripts.Clear(); }
}
class P47World : PatternWorld
{
    public float Turn = 0;
    public required BulletActorPool pool;
    public float GetTurn() { return Turn; }
    public float RandomValue() { return P47Bullet.random.nextFloat(1); }
    public void Fire(PatternBody parent, float direction, float velocity, int program, List<float> args)
    {
        if (program < 0) pool.addBullet_2(GameMath.dtor(direction), velocity * (10f / 62));
        else pool.addScriptBullet(BarrageCode.Create(program, args), GameMath.dtor(direction), velocity * (10f / 62));
    }
    public void Vanish(PatternBody body) { body.owner.remove(); }
}
