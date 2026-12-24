// Copyright 2005 Kenta Cho. Some rights reserved.
using Lub;

class Shot
{
    public bool exists = false;
    public const float SPEED = 0.6f;
    public const float LANCE_SPEED = 0.5f;
    public static ShotShape shape = new ShotShape { };
    public static LanceShape lanceShape = new LanceShape { };
    public static Mesh lanceMesh = new Mesh { key = "lance" };
    public static GunroarRand rand = new GunroarRand { };
    public Vector pos = new Vector { };
    public int cnt = 0;
    public int hitCnt = 0;
    public float deg = 0;
    public int damage = 1;
    public bool lance = false;
    public static void init()
    {
        lanceMesh.Vertex(-1, LANCE_SPEED, 0.5f, null);
        lanceMesh.Vertex(1, LANCE_SPEED, 0.5f, null);
        lanceMesh.Vertex(1, -LANCE_SPEED, 0.5f, null);
        lanceMesh.Vertex(-1, -LANCE_SPEED, 0.5f, null);
        lanceMesh.LineStrip(0, 4, true);
        lanceMesh.Fan(0, 4);
    }

    public static void setRandSeed(int seed)
    {
        rand.setSeed(seed);
    }

    public void set(Vector p, float d, bool lance = false, int dmg = -1)
    {
        pos.x = p.x;
        pos.y = p.y;
        hitCnt = 0;
        cnt = 0;

        deg = d;
        this.lance = lance;
        if (lance)
            damage = 10;
        else
            damage = 1;
        if (dmg >= 0)
            damage = dmg;
        exists = true;
    }

    public void move()
    {
        var field = Game.manager.field;
        var enemies = Game.manager.enemies;
        var bullets = Game.manager.bullets;
        cnt++;
        if (hitCnt > 0)
        {
            hitCnt++;
            if (hitCnt > 30)
                remove();
            return;
        }

        float sp = 0;
        if (!lance)
        {
            sp = SPEED;
        }
        else
        {
            if (cnt < 10)
                sp = LANCE_SPEED * cnt / 10;
            else
                sp = LANCE_SPEED;
        }

        pos.x = pos.x + (Math.Sin(deg) * sp);
        pos.y = pos.y + (Math.Cos(deg) * sp);
        pos.y = pos.y - (field.lastScrollY);
        if (((field.getBlock_1(pos) >= Field.ON_BLOCK_THRESHOLD) || (!field.checkInOuterField_1(pos))) || (pos.y > field.size.y))
            remove();
        if (lance)
        {
            enemies.checkShotHit(pos, lanceShape, this);
        }
        else
        {
            bullets.checkShotHit(pos, shape, this);
            enemies.checkShotHit(pos, shape, this);
        }
    }

    public void remove()
    {
        if (lance && (hitCnt <= 0))
        {
            hitCnt = 1;
            return;
        }

        exists = false;
    }

    public void removeHitToBullet()
    {
        removeHit();
    }

    public void removeHitToEnemy(bool isSmallEnemy = false)
    {
        if (isSmallEnemy && lance)
            return;
        SoundManager.playSe("hit.wav");
        removeHit();
    }

    public void removeHit()
    {
        var sparks = Game.manager.sparks;
        var smokes = Game.manager.smokes;
        remove();
        int sn = 0;
        if (lance)
        {
            for (int i = 0; i < 10; i++)
            {
                Smoke s = smokes.getInstanceForced();
                float d = deg + rand.nextSignedFloat(0.1f);
                float sp = rand.nextFloat(LANCE_SPEED);
                s.setUp_7(pos, Math.Sin(d) * sp, Math.Cos(d) * sp, 0, SmokeSmokeType.LANCE_SPARK, 30 + rand.nextInt(30), 1);
                s = smokes.getInstanceForced();
                d = deg + rand.nextSignedFloat(0.1f);
                sp = rand.nextFloat(LANCE_SPEED);
                s.setUp_7(pos, -Math.Sin(d) * sp, -Math.Cos(d) * sp, 0, SmokeSmokeType.LANCE_SPARK, 30 + rand.nextInt(30), 1);
            }
        }
        else
        {
            Spark s = sparks.getInstanceForced();
            float d = deg + rand.nextSignedFloat(0.5f);
            s.set(pos, Math.Sin(d) * SPEED, Math.Cos(d) * SPEED, 0.6f + rand.nextSignedFloat(0.4f), 0.6f + rand.nextSignedFloat(0.4f), 0.1f, 20);
            s = sparks.getInstanceForced();
            d = deg + rand.nextSignedFloat(0.5f);
            s.set(pos, -Math.Sin(d) * SPEED, -Math.Cos(d) * SPEED, 0.6f + rand.nextSignedFloat(0.4f), 0.6f + rand.nextSignedFloat(0.4f), 0.1f, 20);
        }
    }

    public void draw(List<float> model)
    {
        if (lance)
        {
            float x = pos.x;
            float y = pos.y;
            float size = 0.25f;
            float a = 0.6f;
            int hc = hitCnt;
            for (int i = 0; i < cnt / 4 + 1; i++)
            {
                size = size * (0.9f);
                a = a * (0.8f);
                if (hc > 0)
                {
                    hc--;
                    continue;
                }

                float d = i * 13 + cnt * 3;
                for (int j = 0; j < 6; j++)
                {
                    List<float> parent1 = model;
                    model = Transform.Translate(model, x, y, 0);
                    model = Transform.Rotate(model, -deg * 180 / Math.PI, 0, 0, 1);
                    model = Transform.Rotate(model, d, 0, 1, 0);
                    model = Transform.Scale(model, size, 1, size);
                    Gfx.Draw(Game.shader, 24, lanceMesh.Bindings(model, [0.4f, 0.8f, 0.8f, a]),
                        new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = GlBlend.SrcAlphaOne });
                    Gfx.Draw(Game.shader, 6, lanceMesh.Bindings(model, [0.2f, 0.5f, 0.5f, a / 2], 1, 8),
                        new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = GlBlend.SrcAlphaOne });
                    model = parent1;
                    d = d + (60);
                }

                x = x - (Math.Sin(deg) * LANCE_SPEED * 2);
                y = y - (Math.Cos(deg) * LANCE_SPEED * 2);
            }
        }
        else
        {
            model = Transform.Translate(model, pos.x, pos.y, 0);
            model = Transform.Rotate(model, -deg * 180 / Math.PI, 0, 0, 1);
            model = Transform.Rotate(model, cnt * 31, 0, 1, 0);
            shape.draw(model, null, GlBlend.SrcAlphaOne);
        }
    }

    public bool removed()
    {
        if (hitCnt > 0)
            return true;
        else
            return false;
    }
}

class ShotPool
{
    public ActorPool<Shot> pool = new ActorPool<Shot> { };

    public void init(int n)
    {
        pool.fill(n, () => new Shot { });
    }

    // 空きが無ければ null。
    public Shot? getInstance()
    {
        return pool.getInstance(a => a.exists) is { } i ? pool.actor[i] : null;
    }

    public void move()
    {
        foreach (var a in pool.actor)
            if (a.exists)
                a.move();
    }

    public void draw(List<float> model)
    {
        foreach (var a in pool.actor)
            if (a.exists)
                a.draw(model);
    }

    public void clear()
    {
        foreach (var a in pool.actor)
            a.exists = false;
        pool.rewind();
    }

    public bool existsLance()
    {
        foreach (var s in pool.actor)
            if (s.exists)
                if (s.lance && (!s.removed()))
                    return true;
        return false;
    }
}

class ShotShape : Drawable, MeshBuilder, Collidable
{
    ShapeMesh mesh = new ShapeMesh { };
    public void draw(List<float> model, List<float>? color, Blend? blend)
    {
        mesh.draw(this, model, color, blend);
    }

    public int createMesh(Mesh mesh)
    {
        List<float>? color = null;
        color = [0.1f, 0.33f, 0.1f, 1];
        int first1 = mesh.vertexCount();
        mesh.Vertex(0, 0.3f, 0.1f, color);
        mesh.Vertex(0.066f, 0.3f, -0.033f, color);
        mesh.Vertex(0.1f, -0.3f, -0.05f, color);
        mesh.Vertex(0, -0.3f, 0.15f, color);
        mesh.Vertex(0.066f, 0.3f, -0.033f, color);
        mesh.Vertex(-0.066f, 0.3f, -0.033f, color);
        mesh.Vertex(-0.1f, -0.3f, -0.05f, color);
        mesh.Vertex(0.1f, -0.3f, -0.05f, color);
        mesh.Vertex(-0.066f, 0.3f, -0.033f, color);
        mesh.Vertex(0, 0.3f, 0.1f, color);
        mesh.Vertex(0, -0.3f, 0.15f, color);
        mesh.Vertex(-0.1f, -0.3f, -0.05f, color);
        mesh.Quads(first1, mesh.vertexCount() - first1);
        return 0;
    }

    Vector collision = new Vector { x = 0.33f, y = 0.33f };
    public Vector getCollision()
    {
        return collision;
    }
}

class LanceShape : Collidable
{
    Vector collision = new Vector { x = 0.66f, y = 0.66f };
    public Vector getCollision()
    {
        return collision;
    }
}
