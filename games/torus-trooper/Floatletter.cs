// Copyright 2004 Kenta Cho. Some rights reserved.
using Lub;

class FloatLetter
{
    public bool exists = false;
    public static Rand rand = new Rand { };
    public Vector3 pos = new Vector3 { };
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

    public void set(string m, Vector p, float s, int c = 120)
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

    public void draw(List<float> model, List<float>? tint, Blend? blend, GfxCull cull, float lineWidth)
    {
        var tunnel = Game.manager.tunnel;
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
    public ActorPool<FloatLetter> pool = new ActorPool<FloatLetter> { };

    public void init(int n) { pool.fill(n, () => new FloatLetter { }); }
    public FloatLetter getInstanceForced() { return pool.getInstanceForced(); }
    public void move() { foreach (var a in pool.actor) if (a.exists) a.move(); }
    public void draw(List<float> model, List<float>? tint, Blend? blend, GfxCull cull, float lineWidth) { foreach (var a in pool.actor) if (a.exists) a.draw(model, tint, blend, cull, lineWidth); }
    public void clear()
    {
        foreach (var a in pool.actor)
            a.exists = false;
        pool.reset();
    }
}
