
static class Bullet
{
    public static Rand random = new Rand { };
    // TODO(tcs): give manager a value
    public static BulletActorPool manager;
    // TODO(tcs): give now a value
    public static BulletImpl now;
    public static Vector target = new Vector { };
    public static void setRandSeed(int value)
    {
        random.setSeed(value);
    }

    public static List<PatternState> createRunner(int pattern)
    {
        List<int> roots = BarrageCode.Roots(pattern);
        // TODO(tcs): fill this list: every item needs a value
        var states = [];
        for (int i = 0; i < roots.Count; i++)
            states[i] = BarrageCode.Create(roots[i], Lists.Repeat(0.0f, 3));
        return states;
    }
}

class TtWorld : PatternWorld
{
    public float Turn = 0;
    public required BulletActorPool pool;

    public float GetTurn()
    {
        return Turn;
    }

    public float RandomValue()
    {
        return Bullet.random.nextFloat(1);
    }

    public void Fire(PatternBody parent, float direction, float speed, int program, List<float> args)
    {
        if (program < 0)
            pool.addSimpleBullet(GameMath.dtor(direction), speed * (10f / 62));
        else
            pool.addScriptBullet(BarrageCode.Create(program, args), GameMath.dtor(direction), speed * (10f / 62));
    }

    public void Vanish(PatternBody body)
    {
        pool.actor[body.id].remove();
    }
}
