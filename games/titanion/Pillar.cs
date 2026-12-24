// Copyright 2006 Kenta Cho. Some rights reserved.
using Lub;

class PillarPool
{
    public ActorPool<Pillar> pool = new ActorPool<Pillar> { };

    public void init(int n, PillarShape shape)
    {
        pool.fill(n, () => new Pillar { state = PillarState.Make(shape) });
    }

    // 空きが無ければ null。
    public Pillar? getInstance()
    {
        return pool.getInstance(a => a.exists) is { } i ? pool.actors[i] : null;
    }

    public void move_0()
    {
        pool.beginMove();
        foreach (var a in pool.actors)
            if (a.exists)
                a.move_0();
    }

    public void clear()
    {
        foreach (var a in pool.actors)
            a.exists = false;
        pool.rewind();
    }

    public void setEnd()
    {
        foreach (var a in pool.actors)
            if (a.exists)
                a.setEnd();
    }

    public void drawCenter(List<float> model, List<float>? color, Blend? blend)
    {
        var actors = pool.actors;
        for (int i = 1; i < actors.Count; i++)
        {
            Pillar value = actors[i];
            int j = i - 1;
            while ((j >= 0) && (actors[j].opCmp(value) > 0))
            {
                actors[j + 1] = actors[j];
                j--;
            }

            actors[j + 1] = value;
        }

        foreach (var a in actors)
            if (((a.exists)) && ((!((a.state.isOutside)))))
                a.draw_0(model, color, blend);
    }

    public void drawOutside(List<float> model, List<float>? color, Blend? blend)
    {
        foreach (var a in pool.actors)
            if (((a.exists)) && ((a.state.isOutside)))
                a.draw_0(model, color, blend);
    }
}

class Pillar
{
    public bool exists = false;
    public required PillarState state;
    public PillarSpec spec = new PillarSpec { };
    public void setUp_5(PillarSpec spec, float x, float y, float deg, float speed)
    {
        this.spec = spec;
        setUp_4(x, y, deg, speed);
    }

    public void setUp_4(float x, float y, float deg, float speed)
    {
        state.clear();
        state.pos.x = x;
        state.pos.y = y;
        state.deg = deg;
        state.speed = speed;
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

    public void draw_0(List<float> model, List<float>? color, Blend? blend)
    {
        spec.draw_1(model, color, blend, state);
    }

    public Vector pos()
    {
        return state.pos;
    }

    public void setUp_7(PillarSpec ps, float y, float maxY, Pillar? pp, PillarShape s, float vdeg, bool outside = false)
    {
        setUp_5(ps, 0, y, 0, 0);
        state.maxY = maxY;
        state.previousPillar = pp;
        state.pshape = s;
        state.vdeg = vdeg;
        state.isOutside = outside;
    }

    public void setEnd()
    {
        state.isEnded = true;
    }

    public int opCmp(Pillar p)
    {
        return GameMath.integer((Math.Abs(p.pos().y) - Math.Abs(pos().y)));
    }
}

class PillarState
{
    public required string meshKey;
    public bool isInitialized = false;
    public required Vector pos;
    public float deg = 0;
    public float speed = 0;
    public Pillar? previousPillar = null;
    public float vy = 0;
    public float vdeg = 0;
    public float maxY = 0;
    public required PillarShape pshape;
    public bool isEnded = false;
    public bool isOutside = false;
    public static PillarState Make(PillarShape shape) =>
        new PillarState { meshKey = TokenState.nextMeshKey(), pos = new Vector { }, pshape = shape };

    public void clear()
    {
        previousPillar = null;
        vy = 0;
        vdeg = 0;
        maxY = 0;
        isEnded = false;
        isOutside = false;
        pos.y = 0;
        pos.x = 0;

        deg = 0;
        speed = 0;
        isInitialized = true;
    }
}

class PillarSpec
{
    public const float VELOCITY_Y = 0.025f;

    public bool move_1(PillarState ps)
    {
        {
            if (!((ps.isOutside)))
            {
                ps.vy = ps.vy + (VELOCITY_Y);
                ps.vy = ps.vy * (0.98f);
                ps.pos.y = ps.pos.y + (ps.vy);
                if (ps.vy > 0)
                {
                    float ty = 0;
                    if (ps.previousPillar is { } standing && standing.exists)
                        ty = standing.pos().y - PillarShape.TICKNESS;
                    else
                        ty = ps.maxY;
                    ty = ty - (PillarShape.TICKNESS);
                    if (((!((ps.isEnded)))) && ((ps.pos.y > ty)))
                    {
                        ps.vy = ps.vy * (-0.5f);
                        ps.pos.y = ps.pos.y + ((ty - ps.pos.y) * 0.5f);
                        if (ps.previousPillar is { } pushed)
                            pushed.state.vy = pushed.state.vy - (ps.vy * 0.5f);
                    }

                    if (ps.pos.y > 100)
                        return false;
                }
            }
            else
            {
                ps.pos.y = ps.pos.y - (0.2f);
                if (ps.pos.y < -50)
                    return false;
            }

            ps.deg = ps.deg + (ps.vdeg);
            return true;
        }
    }

    public void draw_1(List<float> model, List<float>? color, Blend? blend, PillarState ps)
    {
        ps.pshape.draw_2(model, color, blend, ps.pos.y, ps.deg);
    }
}
