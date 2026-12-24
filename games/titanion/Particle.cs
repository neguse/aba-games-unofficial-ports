// Copyright 2006 Kenta Cho. Some rights reserved.
using Lub;

class ParticlePool
{
    public required ActorPool<Particle> pool;
    public required List<Particle> actors;
    // TODO(tcs): this is no TinyC#: type object
    public static ParticlePool Make(int n, List<object> args)
    {
        var itsPool = ActorPool<Particle>.Make(n, args, () => new Particle { });
        return new ParticlePool { pool = itsPool, actors = itsPool.actors };
    }

    public Particle getInstanceForced()
    {
        return pool.getInstanceForced();
    }

    public void move_0()
    {
        pool.move_0();
    }

    public void draw_0(List<float> model, List<float> color, Blend? blend)
    {
        pool.draw_0(model, color, blend);
    }

    public void clear()
    {
        pool.clear();
    }
}

class Particle
{
    public bool exists = false;
    // TODO(tcs): give state a value
    public ParticleState state;
    // TODO(tcs): give spec a value
    public ParticleSpec spec;
    public bool getExists()
    {
        return exists;
    }

    public void setExists(bool v)
    {
        exists = v;
    }

    // TODO(tcs): give triangleParticleSpec a value
    public TriangleParticleSpec triangleParticleSpec;
    // TODO(tcs): give lineParticleSpec a value
    public LineParticleSpec lineParticleSpec;
    // TODO(tcs): give quadParticleSpec a value
    public QuadParticleSpec quadParticleSpec;
    // TODO(tcs): give bonusParticleSpec a value
    public BonusParticleSpec bonusParticleSpec;
    // TODO(tcs): this is no TinyC#: type object
    public void init_1(List<object> args)
    {
        state = ParticleState.Make();
        // TODO(tcs): a question about the kind of a class: a union, an enum of kinds or a method of an interface
        triangleParticleSpec = (args[0] is TriangleParticleSpec ? (TriangleParticleSpec)args[0] : null);
        // TODO(tcs): a question about the kind of a class: a union, an enum of kinds or a method of an interface
        lineParticleSpec = (args[1] is LineParticleSpec ? (LineParticleSpec)args[1] : null);
        // TODO(tcs): a question about the kind of a class: a union, an enum of kinds or a method of an interface
        quadParticleSpec = (args[2] is QuadParticleSpec ? (QuadParticleSpec)args[2] : null);
        // TODO(tcs): a question about the kind of a class: a union, an enum of kinds or a method of an interface
        bonusParticleSpec = (args[3] is BonusParticleSpec ? (BonusParticleSpec)args[3] : null);
    }

    public void set_4(float x, float y, float deg, float speed)
    {
        state.clear();
        state.pos.x = x;
        state.pos.y = y;
        state.deg = deg;
        state.speed = speed;
        spec.set_1(state);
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

    public void set_13(int type, float x, float y, float deg, float speed, float sz, float r, float g, float b, int c = 60, bool ebg = true, float num = 0, int waitCnt = 0)
    {
        switch (type)
        {
            case ParticleShape.TRIANGLE:
                spec = triangleParticleSpec;
                break;
            case ParticleShape.LINE:
                spec = lineParticleSpec;
                break;
            case ParticleShape.QUAD:
                spec = quadParticleSpec;
                break;
            case ParticleShape.BONUS:
                spec = bonusParticleSpec;
                break;
        }

        spec = spec;
        set_4(x, y, deg, speed);
        state.size = sz;
        state.vel.x = -GameMath.sin(deg) * speed;
        state.vel.y = GameMath.cos(deg) * speed;
        state.r = r;
        state.g = g;
        state.b = b;
        {
            state.startCnt = c;
            state.cnt = state.startCnt;
        }

        state.effectedByGravity = ebg;
        state.trgNum = num;
        state.waitCnt = waitCnt;
        // TODO(tcs): this may not be there: take it out with is { } or is not { }
        // TODO(tcs): a question about the kind of a class: a union, an enum of kinds or a method of an interface
        if (type == ParticleShape.BONUS)
            ((spec is BonusParticleSpec ? (BonusParticleSpec)spec : null)).setSize(state, sz);
    }

    public void setByVelocity(float x, float y, float vx, float vy, float sz, float r, float g, float b, float a, int c = 60, bool ebg = true)
    {
        spec = triangleParticleSpec;
        set_4(x, y, 0, 0);
        state.vel.x = vx;
        state.vel.y = vy;
        state.size = sz;
        state.r = r;
        state.g = g;
        state.b = b;
        state.a = a;
        {
            state.startCnt = c;
            state.cnt = state.startCnt;
        }

        state.effectedByGravity = ebg;
    }
}

class ParticleState
{
    public required string meshKey;
    public bool isInitialized = false;
    public required Vector pos;
    public float deg = 0;
    public float speed = 0;
    public required Vector vel;
    public required Vector tailPos;
    public float size = 0;
    public int cnt = 0;
    public int startCnt = 0;
    public float r = 0;
    public float g = 0;
    public float b = 0;
    public float a = 0;
    public float d1 = 0;
    public float d2 = 0;
    public float vd1 = 0;
    public float vd2 = 0;
    public bool effectedByGravity = false;
    public float num = 0;
    public float trgNum = 0;
    public float trgSize = 0;
    public int waitCnt = 0;
    public static ParticleState Make()
    {
        return new ParticleState
        {
            meshKey = TokenState.nextMeshKey(),
            pos = new Vector { },
            vel = new Vector { },
            tailPos = new Vector { },
        };
    }

    public void stepForward()
    {
        TokenState.stepForward(pos, deg, speed);
    }

    public void clear()
    {
        {
            vel.y = 0;
            vel.x = vel.y;
        }

        size = 1;
        cnt = 0;
        {
            {
                b = 0;
                g = b;
            }

            r = g;
        }

        a = 1;
        {
            d2 = 0;
            d1 = d2;
        }

        {
            vd2 = 0;
            vd1 = vd2;
        }

        effectedByGravity = false;
        {
            trgNum = 1;
            num = trgNum;
        }

        trgSize = 1;
        waitCnt = 0;
        {
            pos.y = 0;
            pos.x = pos.y;
        }

        deg = 0;
        speed = 0;
        isInitialized = true;
    }
}

interface ParticleSpec
{
    public void set_1(ParticleState ps);
    public bool move_1(ParticleState ps);
    public void draw_1(List<float> model, List<float> color, Blend? blend, ParticleState ps);
}

static class ParticleSpecs
{
    public static TitanionRand rand = Titanionnew Rand { };
    public static void setRandSeed(int seed)
    {
        rand.setSeed(seed);
    }

    public static float calcNearPlayerAlpha(Player player, Vector pos)
    {
        if ((!((player.isActive()))))
            return 1;
        float pd = player.pos().dist_1(pos);
        if (pd < 20)
            return pd / 20;
        else
            return 1;
    }
}

class TriangleParticleSpec : ParticleSpec
{
    public required Field field;
    // TODO(tcs): give player a value
    public Player player;
    public const float SLOW_DOWN_RATIO = 0.05f;
    public const float GRAVITY = 0.003f;
    public required Shape particleShape;
    // TODO(tcs): give particles a value
    public ParticlePool particles;
    public static TriangleParticleSpec Make(Field field) =>
        new TriangleParticleSpec { field = field, particleShape = MeshShape.Make(new TriangleParticleShape { }) };

    public void setPlayer(Player player)
    {
        this.player = player;
    }

    public void setParticles(ParticlePool particles)
    {
        this.particles = particles;
    }

    public void set_1(ParticleState ps)
    {
        {
            ps.d1 = ParticleSpecs.rand.nextFloat(Math.PI * 2);
            ps.d2 = ParticleSpecs.rand.nextFloat(Math.PI * 2);
            ps.vd1 = ParticleSpecs.rand.nextSignedFloat(0.1f);
            ps.vd2 = ParticleSpecs.rand.nextSignedFloat(0.1f);
        }
    }

    public bool move_1(ParticleState ps)
    {
        {
            ps.pos.opAddAssign(ps.vel);
            ps.pos.x = field.normalizeX(ps.pos.x);
            if (ps.effectedByGravity)
                ps.vel.y = ps.vel.y - (GRAVITY);
            ps.vel.opMulAssign((1 - SLOW_DOWN_RATIO));
            ps.d1 = ps.d1 + (ps.vd1);
            ps.d2 = ps.d2 + (ps.vd2);
            ps.vd1 = ps.vd1 * ((1 - SLOW_DOWN_RATIO * 0.2f));
            ps.vd2 = ps.vd2 * ((1 - SLOW_DOWN_RATIO * 0.2f));
            float cfr = 1.0f - (1.0f / (float)ps.startCnt);
            if (cfr < 0)
                cfr = 0;
            ps.r = ps.r * (cfr);
            ps.g = ps.g * (cfr);
            ps.b = ps.b * (cfr);
            ps.a = ps.a * (cfr);
            float fs = 0;
            if (((ps.size > 2.0f)) && ((ParticleSpecs.rand.nextInt(45) == 0)))
                fs = 0.5f - ParticleSpecs.rand.nextFloat(0.2f);
            else if (((ps.size > 0.5f)) && ((ParticleSpecs.rand.nextInt(10) == 0)))
                fs = 0.1f + ParticleSpecs.rand.nextSignedFloat(0.05f);
            if (fs > 0)
            {
                float vx = ps.vel.x * ParticleSpecs.rand.nextSignedFloat(0.8f);
                float vy = ps.vel.y * ParticleSpecs.rand.nextSignedFloat(0.8f);
                ps.vel.x = ps.vel.x - (vx * fs);
                ps.vel.y = ps.vel.y - (vy * fs);
                float cr = 1 - fs * 0.2f;
                ps.vel.opDivAssign(cr);
                Particle p = particles.getInstanceForced();
                int nc = GameMath.integer((ps.cnt * (0.8f + fs * 0.2f)));
                if (nc > 0)
                    p.setByVelocity(ps.pos.x, ps.pos.y, vx, vy, ps.size * fs, ps.r, ps.g, ps.b, ps.a, nc, ps.effectedByGravity);
                ps.size = ps.size * ((1 - fs));
                ps.cnt = GameMath.integer(ps.cnt * (cr));
            }

            ps.cnt--;
            if (ps.cnt <= 0)
                return false;
            return true;
        }
    }

    public void draw_1(List<float> model, List<float> color, Blend? blend, ParticleState ps)
    {
        {
            Vector3 p = field.calcCircularPos_1(ps.pos);
            float aa = ps.a * ParticleSpecs.calcNearPlayerAlpha(player, ps.pos);
            color = [ps.r, ps.g, ps.b, aa];
            particleShape.draw_3(model, color, blend, p, ps.d1, ps.d2);
        }
    }
}

class LineParticleSpec : ParticleSpec
{
    public required Field field;
    // TODO(tcs): give player a value
    public Player player;
    public const float SLOW_DOWN_RATIO = 0.03f;

    public void setPlayer(Player player)
    {
        this.player = player;
    }

    public void set_1(ParticleState ps)
    {
        {
            ps.tailPos.x = ps.pos.x;
            ps.tailPos.y = ps.pos.y;
        }
    }

    public bool move_1(ParticleState ps)
    {
        {
            ps.stepForward();
            ps.tailPos.x = ps.tailPos.x + ((ps.pos.x - ps.tailPos.x) * 0.05f);
            ps.tailPos.y = ps.tailPos.y + ((ps.pos.y - ps.tailPos.y) * 0.05f);
            ps.speed = ps.speed * ((1 - SLOW_DOWN_RATIO));
            ps.pos.x = field.normalizeX(ps.pos.x);
            float cfr = 1.0f - (1.0f / (float)ps.startCnt);
            if (cfr < 0)
                cfr = 0;
            ps.r = ps.r * (cfr);
            ps.g = ps.g * (cfr);
            ps.b = ps.b * (cfr);
            ps.a = ps.a * (cfr);
            ps.cnt--;
            if (ps.cnt <= 0)
                return false;
            return true;
        }
    }

    public void draw_1(List<float> model, List<float> color, Blend? blend, ParticleState ps)
    {
        {
            Vector3 p = null;
            var part1 = new Mesh { key = $"Particle-draw_1-1-{ps.meshKey}" };
            float aa = ps.a;
            color = [ps.r, ps.g, ps.b, aa];
            p = field.calcCircularPos_1(ps.pos);
            part1.Vertex(p.x, p.y, p.z, color);
            p = field.calcCircularPos_1(ps.tailPos);
            part1.Vertex(p.x, p.y, p.z, color);
            for (int vi = 0; vi + 1 < part1.vertexCount(); vi += 2) part1.Line(vi, vi + 1);
            Gfx.Draw(Game.shader, part1.count(), part1.Bindings(model, null, 1),
                new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = blend });
        }
    }
}

class QuadParticleSpec : ParticleSpec
{
    public required Field field;
    // TODO(tcs): give player a value
    public Player player;
    public const float SLOW_DOWN_RATIO = 0.07f;
    public const float GRAVITY = 0.002f;

    public void setPlayer(Player player)
    {
        this.player = player;
    }

    public void set_1(ParticleState ps)
    {
    }

    public bool move_1(ParticleState ps)
    {
        {
            ps.pos.opAddAssign(ps.vel);
            ps.pos.x = field.normalizeX(ps.pos.x);
            if (ps.effectedByGravity)
                ps.vel.y = ps.vel.y - (GRAVITY);
            ps.vel.opMulAssign((1 - SLOW_DOWN_RATIO));
            float cfr = 1.0f - (1.0f / (float)ps.startCnt);
            if (cfr < 0)
                cfr = 0;
            ps.r = ps.r * (cfr);
            ps.g = ps.g * (cfr);
            ps.b = ps.b * (cfr);
            ps.a = ps.a * (cfr);
            ps.size = ps.size * ((1 - (1 - cfr) * 0.5f));
            ps.cnt--;
            if (ps.cnt <= 0)
                return false;
            return true;
        }
    }

    public void draw_1(List<float> model, List<float> color, Blend? blend, ParticleState ps)
    {
        {
            Vector3 p = null;
            float sz = ps.size * 0.5f;
            float aa = ps.a * ParticleSpecs.calcNearPlayerAlpha(player, ps.pos);
            color = [ps.r, ps.g, ps.b, aa];
            var part1 = new Mesh { key = $"Particle-draw_1-1-{ps.meshKey}" };
            p = field.calcCircularPos_2(ps.pos.x - sz, ps.pos.y - sz);
            part1.Vertex(p.x, p.y, p.z, color);
            p = field.calcCircularPos_2(ps.pos.x + sz, ps.pos.y - sz);
            part1.Vertex(p.x, p.y, p.z, color);
            p = field.calcCircularPos_2(ps.pos.x + sz, ps.pos.y + sz);
            part1.Vertex(p.x, p.y, p.z, color);
            p = field.calcCircularPos_2(ps.pos.x - sz, ps.pos.y + sz);
            part1.Vertex(p.x, p.y, p.z, color);
            part1.Quads(0, part1.vertexCount());
            Gfx.Draw(Game.shader, part1.count(), part1.Bindings(model, null, 1),
                new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = blend });
            blend = GlBlend.SrcAlphaOneMinusSrcAlpha;
            color = [0, 0, 0, aa * 0.66f];
            var part2 = new Mesh { key = $"Particle-draw_1-2-{ps.meshKey}" };
            p = field.calcCircularPos_2(ps.pos.x - sz, ps.pos.y - sz);
            part2.Vertex(p.x, p.y, p.z, color);
            p = field.calcCircularPos_2(ps.pos.x + sz, ps.pos.y - sz);
            part2.Vertex(p.x, p.y, p.z, color);
            p = field.calcCircularPos_2(ps.pos.x + sz, ps.pos.y + sz);
            part2.Vertex(p.x, p.y, p.z, color);
            p = field.calcCircularPos_2(ps.pos.x - sz, ps.pos.y + sz);
            part2.Vertex(p.x, p.y, p.z, color);
            part2.LineStrip(0, part2.vertexCount(), true);
            Gfx.Draw(Game.shader, part2.count(), part2.Bindings(model, null, 1),
                new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = blend });
            blend = GlBlend.SrcAlphaOne;
        }
    }
}

class BonusParticleSpec : ParticleSpec
{
    public required Field field;
    // TODO(tcs): give player a value
    public Player player;
    public const float SLOW_DOWN_RATIO = 0.04f;

    public void setPlayer(Player player)
    {
        this.player = player;
    }

    public void set_1(ParticleState ps)
    {
    }

    public void setSize(ParticleState ps, float sz)
    {
        {
            ps.trgSize = sz;
            ps.size = 0.1f;
        }
    }

    public bool move_1(ParticleState ps)
    {
        {
            if (ps.waitCnt > 0)
            {
                ps.waitCnt--;
                return true;
            }

            ps.stepForward();
            ps.speed = ps.speed * ((1 - SLOW_DOWN_RATIO));
            field.addSlowdownRatio(0.01f);
            ps.pos.x = field.normalizeX(ps.pos.x);
            float cfr = 1.0f - (1.0f / (float)ps.startCnt);
            if (cfr < 0)
                cfr = 0;
            ps.a = ps.a * (cfr);
            ps.num = ps.num + ((ps.trgNum - ps.num) * 0.2f);
            if (GameMath.fabs(ps.trgNum - ps.num) < 0.5f)
                ps.num = ps.trgNum;
            ps.size = ps.size + ((ps.trgSize - ps.size) * 0.1f);
            ps.cnt--;
            if (ps.cnt <= 0)
                return false;
            return true;
        }
    }

    public void draw_1(List<float> model, List<float> color, Blend? blend, ParticleState ps)
    {
        {
            if (ps.waitCnt > 0)
                return;
            List<float> parent1 = model;
            Vector3 p = field.calcCircularPos_1(ps.pos);
            float aa = ps.a * ParticleSpecs.calcNearPlayerAlpha(player, ps.pos);
            blend = GlBlend.SrcAlphaOneMinusSrcAlpha;
            color = [1, 1, 1, aa * 0.5f];
            model = Transform.Translate(model, p.x, p.y, p.z);
            Letter.drawNumSign(model, color, blend, GameMath.integer(ps.num), 0, 0, ps.size, 33, 0, 1);
            color = [1, 1, 1, aa];
            Letter.drawNumSign(model, color, blend, GameMath.integer(ps.num), 0, 0, ps.size, 33, 0, 2);
            blend = GlBlend.SrcAlphaOne;
            model = parent1;
        }
    }
}

static class ParticleShape
{
    public const int TRIANGLE = 0;
    public const int LINE = 1;
    public const int QUAD = 2;
    public const int BONUS = 3;
}
