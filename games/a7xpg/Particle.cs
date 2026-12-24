// Copyright 2003 Kenta Cho. All rights reserved.
using Lub;

class Particle
{
    public bool isExist = false;
    public const float GRAVITY = 0.2f;
    public Rand rand = new Rand { };
    public Vector pos = new Vector { };
    public Vector ppos = new Vector { };
    public Vector vel = new Vector { };
    public float z = 0;
    public float mz = 0;
    public float pz = 0;
    public float r = 0;
    public float g = 0;
    public float b = 0;
    public float lumAlp = 0;
    public int cnt = 0;
    public void set(Vector p, float d, float ofs, float speed, float r, float g, float b)
    {
        pos.x = p.x + Math.Sin(d) * ofs;
        pos.y = p.y + Math.Cos(d) * ofs;
        z = 0.5f;
        float sb = rand.nextFloat(0.5f) + 0.75f;
        vel.x = Math.Sin(d) * speed * sb;
        vel.y = Math.Cos(d) * speed * sb;
        mz = rand.nextFloat(1);
        this.r = r;
        this.g = g;
        this.b = b;
        cnt = 12 + rand.nextInt(48);
        lumAlp = 0.8f + rand.nextFloat(0.2f);
        isExist = true;
    }

    public void move()
    {
        var field = Game.manager.field;
        cnt--;
        if (cnt < 0)
        {
            isExist = false;
            return;
        }

        ppos.x = pos.x;
        ppos.y = pos.y;
        pz = z;
        pos.add(vel);
        vel.mul(0.98f);
        if (pos.x < -field.size.x || pos.x > field.size.x)
        {
            vel.x = vel.x * (-0.9f);
            pos.x = pos.x + (vel.x * 2);
        }

        if (pos.y < -field.size.y || pos.y > field.size.y)
        {
            vel.y = vel.y * (-0.9f);
            pos.y = pos.y + (vel.y * 2);
        }

        z = z + (mz);
        mz = mz - (GRAVITY);
        if (z < 0)
        {
            mz = mz * (-0.5f);
            vel.mul(0.8f);
            z = z + (mz * 2);
        }

        lumAlp = lumAlp * (0.98f);
    }

    // mesh に線を足す。
    public void draw(Mesh mesh)
    {
        int first = mesh.vertexCount();
        List<float> tint = [r, g, b, 1];
        mesh.Vertex(ppos.x, ppos.y, pz, tint);
        mesh.Vertex(pos.x, pos.y, z, tint);
        tint = [r, g, b, 0.7f];
        mesh.Vertex(ppos.x, ppos.y, -pz, tint);
        mesh.Vertex(pos.x, pos.y, -z, tint);
        mesh.Line(first, first + 1);
        mesh.Line(first + 2, first + 3);
    }

    public void drawLuminous(Mesh mesh)
    {
        if (lumAlp < 0.2f)
            return;
        int first = mesh.vertexCount();
        List<float> tint = [r, g, b, lumAlp];
        mesh.Vertex(ppos.x, ppos.y, pz, tint);
        mesh.Vertex(pos.x, pos.y, z, tint);
        mesh.Line(first, first + 1);
    }
}

class ParticlePool
{
    public ActorPool<Particle> pool = new ActorPool<Particle> { };

    public void init(int n) { pool.fill(n, () => new Particle { }); }
    public Particle getInstanceForced() { return pool.getInstanceForced(); }
    public void move() { foreach (var a in pool.actor) if (a.isExist) a.move(); }
    public void clear() { foreach (var a in pool.actor) a.isExist = false; }

    // 全部を 1 つの Mesh で描く。
    public void draw(List<float> model, List<float>? tint, Blend? blend)
    {
        var mesh = new Mesh { key = "particles-draw" };
        foreach (var a in pool.actor) if (a.isExist) a.draw(mesh);
        if (mesh.count() > 0) Gfx.Draw(Game.shader, mesh.count(), mesh.Bindings(model, tint, 1, 0, null, 640, 480),
            new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = blend });
    }

    public void drawLuminous(List<float> model, List<float>? tint, Blend? blend, float lineWidth)
    {
        var mesh = new Mesh { key = "particles-drawLuminous" };
        foreach (var a in pool.actor) if (a.isExist) a.drawLuminous(mesh);
        if (mesh.count() > 0) Gfx.Draw(Game.shader, mesh.count(), mesh.Bindings(model, tint, lineWidth, 0, null, 128, 128),
            new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = blend });
    }
}
