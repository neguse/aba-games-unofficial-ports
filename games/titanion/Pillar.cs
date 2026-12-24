// Copyright 2006 Kenta Cho. Some rights reserved.
using Lub;

class PillarPool
{
    public required ActorPool<Pillar> pool;
    public required List<Pillar> actors;
    public static PillarPool Make(int n)
    {
        var itsPool = ActorPool<Pillar>.Make(n, null, () => new Pillar { });
        return new PillarPool { pool = itsPool, actors = itsPool.actors };
    }

    public Pillar getInstance()
    {
        return pool.getInstance();
    }

    public void move_0()
    {
        pool.move_0();
    }

    public void clear()
    {
        pool.clear();
    }

    public void setEnd()
    {
        foreach (var a in actors)
            if (a.exists)
                a.setEnd();
    }

    public void drawCenter(List<float> model, List<float> color, Blend? blend)
    {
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

        List<Pillar> sas = actors;
        foreach (var a in sas)
            if (((a.exists)) && ((!((a.state.isOutside)))))
                a.draw_0(model, color, blend);
    }

    public void drawOutside(List<float> model, List<float> color, Blend? blend)
    {
        foreach (var a in actors)
            if (((a.exists)) && ((a.state.isOutside)))
                a.draw_0(model, color, blend);
    }
}

class Pillar
{
    public bool exists = false;
    // TODO(tcs): give state a value
    public PillarState state;
    // TODO(tcs): give spec a value
    public PillarSpec spec;
    public bool getExists()
    {
        return exists;
    }

    public void setExists(bool v)
    {
        exists = v;
    }

    // TODO(tcs): this is no TinyC#: type object
    public void init_1(List<object> args)
    {
        state = PillarState.Make();
    }

    public void set_5(PillarSpec spec, float x, float y, float deg, float speed)
    {
        this.spec = spec;
        set_4(x, y, deg, speed);
    }

    public void set_4(float x, float y, float deg, float speed)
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

    public void draw_0(List<float> model, List<float> color, Blend? blend)
    {
        spec.draw_1(model, color, blend, state);
    }

    public Vector pos()
    {
        return state.pos;
    }

    public void set_7(PillarSpec ps, float y, float maxY, Pillar pp, PillarShape s, float vdeg, bool outside = false)
    {
        set_5(ps, 0, y, 0, 0);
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

    // TODO(tcs): this is no TinyC#: type object
    public int opCmp(object o)
    {
        // TODO(tcs): a question about the kind of a class: a union, an enum of kinds or a method of an interface
        Pillar p = (o is Pillar ? (Pillar)o : null);
        if ((!(((p) != null))))
            return 0;
        return GameMath.integer((GameMath.fabs(p.pos().y) - GameMath.fabs(pos().y)));
    }
}

class PillarState
{
    public required string meshKey;
    public bool isInitialized = false;
    public required Vector pos;
    public float deg = 0;
    public float speed = 0;
    // TODO(tcs): give previousPillar a value
    public Pillar previousPillar;
    public float vy = 0;
    public float vdeg = 0;
    public float maxY = 0;
    // TODO(tcs): give pshape a value
    public PillarShape pshape;
    public bool isEnded = false;
    public bool isOutside = false;
    public static PillarState Make() =>
        new PillarState { meshKey = TokenState.nextMeshKey(), pos = new Vector { } };

    public void clear()
    {
        previousPillar = null;
        vy = 0;
        vdeg = 0;
        maxY = 0;
        isEnded = false;
        isOutside = false;
        {
            pos.y = 0;
            pos.x = pos.y;
        }

        deg = 0;
        speed = 0;
        isInitialized = true;
    }
}

class PillarSpec
{
    public required Field field;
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
                    if (((((ps.previousPillar) != null)) && ((ps.previousPillar.exists))))
                        ty = ps.previousPillar.pos().y - PillarShape.TICKNESS;
                    else
                        ty = ps.maxY;
                    ty = ty - (PillarShape.TICKNESS);
                    if (((!((ps.isEnded)))) && ((ps.pos.y > ty)))
                    {
                        ps.vy = ps.vy * (-0.5f);
                        ps.pos.y = ps.pos.y + ((ty - ps.pos.y) * 0.5f);
                        if ((ps.previousPillar) != null)
                            ps.previousPillar.state.vy = ps.previousPillar.state.vy - (ps.vy * 0.5f);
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

    public void draw_1(List<float> model, List<float> color, Blend? blend, PillarState ps)
    {
        ps.pshape.draw_2(model, color, blend, ps.pos.y, ps.deg);
    }
}
