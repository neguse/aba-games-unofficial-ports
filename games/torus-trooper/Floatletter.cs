// Copyright 2004 Kenta Cho. Some rights reserved.
using Lub;

class FloatLetter
{
    public required string meshKey;
    public bool exists = false;
    public static FloatLetter Make() =>
        new FloatLetter { meshKey = ActorMesh.nextKey() };
    public bool getExist() { return exists; }
    public void setExist(bool value) { exists = value; }
    public static Rand rand = new Rand { };
    // TODO(tcs): give tunnel a value
    public Tunnel tunnel;
    // TODO(tcs): give pos a value
    public Vector3 pos;
    public float mx = 0;
    public float my = 0;
    public float d = 0;
    public float size = 0;
    public string msg = "";
    public float cnt = 0;
    public float alpha = 0;
    public static void setRandSeed(int seed)
    {
        rand.setSeed(seed);
    }

    // TODO(tcs): this is no TinyC#: type object
    public void init_1(List<object> args)
    {
        tunnel = (Tunnel)args[0];
        pos = new Vector3 { };
    }

    public void set_4(string m, Vector p, float s, int c = 120)
    {
        pos.x = p.x;
        pos.y = p.y;
        pos.z = 1;
        mx = rand.nextSignedFloat(0.001f);
        my = -rand.nextFloat(0.2f) + 0.2f;
        d = p.x;
        size = s;
        msg = m;
        cnt = c;
        alpha = 0.8f;
        exists = true;
    }

    public void move()
    {
        pos.x = pos.x + (mx * pos.y * SimulationTime.Step);
        pos.y = pos.y + (my * SimulationTime.Step);
        pos.z = pos.z - (0.03f * pos.y * SimulationTime.Step);
        cnt -= SimulationTime.Step;
        if (cnt < 0)
            exists = false;
        if (alpha >= 0.03f)
            alpha = alpha - (0.03f * SimulationTime.Step);
    }

    public void draw(List<float> model, List<float> tint, Blend? blend, GfxCull cull, float lineWidth)
    {
        List<float> parent1 = model;
        Vector3 sp = tunnel.getPos_1_Vector3(pos);
        model = Transform.Translate(model, 0, 0, sp.z);
        tint = [1, 1, 1, 1];
        Letter.drawString(model, tint, blend, cull, lineWidth, msg, sp.x, sp.y, size, LetterDirection.TO_RIGHT, 2, false, d * 180 / Math.PI);
        tint = [1, 1, 1, alpha];
        Letter.drawString(model, tint, blend, cull, lineWidth, msg, sp.x, sp.y, size, LetterDirection.TO_RIGHT, 3, false, d * 180 / Math.PI);
        model = parent1;
    }
}

class FloatLetterPool
{
    public required ActorPool<FloatLetter> Pool;
    public required List<FloatLetter> actor;
    // TODO(tcs): this is no TinyC#: type object
    public static FloatLetterPool Make(int n, List<object> args)
    {
        var pool = ActorPool<FloatLetter>.Make(n, args, () => FloatLetter.Make());
        return new FloatLetterPool { Pool = pool, actor = pool.actor };
    }
    public FloatLetter getInstanceForced() { return Pool.getInstanceForced(); }
    public void move() { Pool.move(); }
    public void draw(List<float> model, List<float> tint, Blend? blend, GfxCull cull, float lineWidth) { Pool.draw(model, tint, blend, cull, lineWidth); }
    public void clear() { Pool.clear(); }
}
