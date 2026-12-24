// Copyright 2006 Kenta Cho. Some rights reserved.
using Lub;

class BulletPool
{
    public required ActorPool<Bullet> pool;
    public required List<Bullet> actors;
    public static BulletPool Make(int n)
    {
        var itsPool = ActorPool<Bullet>.Make(n, null, () => new Bullet { });
        return new BulletPool { pool = itsPool, actors = itsPool.actors };
    }

    public Bullet getInstance()
    {
        return pool.getInstance();
    }

    public void draw_0(List<float> model, List<float> color, Blend? blend)
    {
        pool.draw_0(model, color, blend);
    }

    public void clear()
    {
        pool.clear();
    }

    public const float BULLET_REMOVED_RANGE = 2.0f;
    public void move_0()
    {
        pool.move_0();
        BulletState.move_0();
    }

    public int removeAround(int cnt, Vector pos, ParticlePool particles, ParticlePool bonusParticles, Player player)
    {
        foreach (var b in actors)
        {
            if (b.exists)
            {
                if (b.pos().dist_1(pos) < BULLET_REMOVED_RANGE)
                {
                    b.remove();
                    player.addScore_1(cnt);
                    cnt++;
                    int wc = 0;
                    if (cnt <= 50)
                        wc = cnt;
                    else
                        wc = 50 + GameMath.integer(GameMath.sqrt((float)(cnt - 50)));
                    Particle bp = bonusParticles.getInstanceForced();
                    bp.set_13(ParticleShape.BONUS, b.state.pos.x, b.state.pos.y, 0, 0.2f, 0.5f, 1, 1, 1, 60, false, cnt, wc);
                    Particle p = particles.getInstanceForced();
                    p.set_13(ParticleShape.QUAD, b.state.pos.x, b.state.pos.y, b.state.deg, b.state.speed, 1.5f, 0.5f, 0.75f, 1.0f, 60, false);
                    cnt = removeAround(cnt, b.pos(), particles, bonusParticles, player);
                }
            }
        }

        return cnt;
    }
}

class Bullet
{
    public bool exists = false;
    // TODO(tcs): give state a value
    public BulletState state;
    // TODO(tcs): give spec a value
    public BulletSpec spec;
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
        state = BulletState.Make();
    }

    public void setAt(BulletSpec spec, Vector pos, float deg, float speed)
    {
        set_5(spec, pos.x, pos.y, deg, speed);
    }

    public void set_5(BulletSpec spec, float x, float y, float deg, float speed)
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

    public void setWaitCnt(int c)
    {
        state.waitCnt = c;
    }
}

class BulletState
{
    public required string meshKey;
    public bool isInitialized = false;
    public required Vector pos;
    public float deg = 0;
    public float speed = 0;
    public static int colorCnt = 0;
    public static float colorAlpha = 0;
    public required Vector ppos;
    public required Vector tailPos;
    public int cnt = 0;
    public int waitCnt = 0;
    public float speedRatio = 0;
    public static BulletState Make()
    {
        return new BulletState
        {
            meshKey = TokenState.nextMeshKey(),
            pos = new Vector { },
            ppos = new Vector { },
            tailPos = new Vector { },
        };
    }

    public static void move_0()
    {
        colorCnt++;
        int c = colorCnt % 30;
        if (c < 15)
            colorAlpha = (float)c / 15;
        else
            colorAlpha = 1 - (float)(c - 15) / 15;
    }

    public void clear()
    {
        {
            ppos.y = 0;
            ppos.x = ppos.y;
        }

        {
            tailPos.y = 0;
            tailPos.x = tailPos.y;
        }

        cnt = 0;
        waitCnt = 0;
        speedRatio = 0;
        {
            pos.y = 0;
            pos.x = pos.y;
        }

        deg = 0;
        speed = 0;
        isInitialized = true;
    }
}

class BulletSpec
{
    public required Field field;
    public required Shape shape;
    public const float DISAPPEAR_CNT = 300;
    public required Player player;
    public required EnemyPool enemies;
    public required ParticlePool particles;
    public required Shape lineShape;
    public required GameState gameState;

    public void set_1(BulletState bs)
    {
        {
            bs.ppos.x = bs.pos.x;
            bs.ppos.y = bs.pos.y;
            bs.tailPos.x = bs.pos.x;
            bs.tailPos.y = bs.pos.y;
        }
    }

    public bool move_1(BulletState bs)
    {
        {
            if (bs.waitCnt > 0)
            {
                bs.waitCnt--;
                return true;
            }

            bs.ppos.x = bs.pos.x;
            bs.ppos.y = bs.pos.y;
            float sp = bs.speed;
            if (((((gameState.mode_0() != GameStateMode.CLASSIC))) && ((bs.cnt < 40))))
                sp = sp * (((float)(bs.cnt + 10) / 50));
            bs.tailPos.x = bs.tailPos.x - (GameMath.sin(bs.deg) * sp * 0.7f);
            bs.tailPos.y = bs.tailPos.y + (GameMath.cos(bs.deg) * sp * 0.7f);
            bs.pos.x = bs.pos.x - (GameMath.sin(bs.deg) * sp);
            bs.pos.y = bs.pos.y + (GameMath.cos(bs.deg) * sp);
            field.addSlowdownRatio(bs.speed * 0.04f);
            bs.pos.x = field.normalizeX(bs.pos.x);
            if (!((field.containsOuter_1(bs.pos))))
                return false;
            if (((!((field.contains_1(bs.pos))))) || ((bs.cnt >= DISAPPEAR_CNT * 0.9f)))
            {
                bs.tailPos.x = bs.tailPos.x + ((bs.pos.x - bs.tailPos.x) * 0.1f);
                bs.tailPos.y = bs.tailPos.y + ((bs.pos.y - bs.tailPos.y) * 0.1f);
            }

            bs.tailPos.x = field.normalizeX(bs.tailPos.x);
            if (player.enemiesHasCollision())
                if (enemies.checkBulletHit(bs.pos, bs.ppos))
                    return false;
            if (player.checkBulletHit(bs.pos, bs.ppos))
                return false;
            bs.cnt++;
            if (bs.cnt >= DISAPPEAR_CNT)
                return false;
            return true;
        }
    }

    public void draw_1(List<float> model, List<float> color, Blend? blend, BulletState bs)
    {
        {
            if (bs.waitCnt > 0)
                return;
            Vector3 p = null;
            var part1 = new Mesh { key = $"Bullet-draw_1-1-{bs.meshKey}" };
            color = [0.1f, 0.4f, 0.4f, 0.5f];
            p = field.calcCircularPos_1(bs.tailPos);
            part1.Vertex(p.x, p.y, p.z, color);
            color = [0.2f * BulletState.colorAlpha, 0.8f * BulletState.colorAlpha, 0.8f * BulletState.colorAlpha, 1];
            p = field.calcCircularPos_1(bs.pos);
            part1.Vertex(p.x, p.y, p.z, color);
            for (int vi = 0; vi + 1 < part1.vertexCount(); vi += 2) part1.Line(vi, vi + 1);
            Gfx.Draw(Game.shader, part1.count(), part1.Bindings(model, null, 1),
                new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = blend });
            p = field.calcCircularPos_1(bs.pos);
            float d = 0;
            switch (gameState.mode_0())
            {
                case GameStateMode.CLASSIC:
                    d = Math.PI;
                    break;
                case GameStateMode.BASIC or GameStateMode.MODERN:
                    d = bs.deg;
                    break;
            }

            float cd = field.calcCircularDeg(bs.pos.x);
            // TODO(tcs): this may not be there: take it out with is { } or is not { }
            // TODO(tcs): a question about the kind of a class: a union, an enum of kinds or a method of an interface
            ((shape is BulletShapeBase ? (BulletShapeBase)shape : null)).draw_4(model, color, blend, p, cd, d, bs.cnt * 3.0f);
            color = [0.6f * BulletState.colorAlpha, 0.9f * BulletState.colorAlpha, 0.9f * BulletState.colorAlpha, 1];
            // TODO(tcs): this may not be there: take it out with is { } or is not { }
            // TODO(tcs): a question about the kind of a class: a union, an enum of kinds or a method of an interface
            ((lineShape is BulletShapeBase ? (BulletShapeBase)lineShape : null)).draw_4(model, color, blend, p, cd, d, bs.cnt * 3.0f);
        }
    }
}
