// Copyright 2004 Kenta Cho. Some rights reserved.
using Lub;

class Particle
{
    public required string meshKey;
    public bool exists = false;
    public static Particle Make() =>
        new Particle { meshKey = ActorMesh.nextKey() };
    public bool getExist() { return exists; }
    public void setExist(bool value) { exists = value; }
    // TODO(tcs): give sparkMesh a value
    Mesh sparkMesh;
    // TODO(tcs): give starMesh a value
    Mesh starMesh;
    // TODO(tcs): give fragmentMesh a value
    Mesh fragmentMesh;
    // TODO(tcs): give luminousMesh a value
    Mesh luminousMesh;
    public const float GRAVITY = 0.02f;
    public const float SIZE = 0.3f;
    public static Rand rand = new Rand { };
    static readonly Vector3 previous = new Vector3 { };
    // TODO(tcs): give tunnel a value
    public Tunnel tunnel;
    // TODO(tcs): give ship a value
    public Ship ship;
    // TODO(tcs): give pos a value
    public Vector3 pos;
    // TODO(tcs): give vel a value
    public Vector3 vel;
    // TODO(tcs): give sp a value
    public Vector3 sp;
    // TODO(tcs): give psp a value
    public Vector3 psp;
    // TODO(tcs): give rsp a value
    public Vector3 rsp;
    // TODO(tcs): give rpsp a value
    public Vector3 rpsp;
    public Vector icp = new Vector { };
    public float r = 0;
    public float g = 0;
    public float b = 0;
    public float lumAlp = 0;
    public float cnt = 0;
    public bool inCourse = false;
    public int type = 0;
    public float d1 = 0;
    public float d2 = 0;
    public float md1 = 0;
    public float md2 = 0;
    public float width = 0;
    public float height = 0;
    public static void setRandSeed(int seed)
    {
        rand.setSeed(seed);
    }

    // TODO(tcs): this is no TinyC#: type object
    public void init_1(List<object> args)
    {
        tunnel = (Tunnel)args[0];
        ship = (Ship)args[1];
        pos = new Vector3 { };
        vel = new Vector3 { };
        sp = new Vector3 { };
        psp = new Vector3 { };
        rsp = new Vector3 { };
        rpsp = new Vector3 { };
    }

    public void set_12(Vector p, float z, float d, float mz, float speed, float r, float g, float b, int c = 16, int t = ParticlePType.SPARK, float w = 0, float h = 0)
    {
        pos.x = p.x;
        pos.y = p.y;
        pos.z = z;
        float sb = rand.nextFloat(0.8f) + 0.4f;
        vel.x = GameMath.sin(d) * speed * sb;
        vel.y = GameMath.cos(d) * speed * sb;
        vel.z = mz;
        this.r = r;
        this.g = g;
        this.b = b;
        cnt = c + rand.nextInt(GameMath.integer(c / 2));
        type = t;
        lumAlp = 0.8f + rand.nextFloat(0.2f);
        if (type == ParticlePType.STAR)
            inCourse = false;
        else
            inCourse = true;
        if (type == ParticlePType.FRAGMENT)
        {
            {
                d2 = 0;
                d1 = d2;
            }

            md1 = rand.nextSignedFloat(12);
            md2 = rand.nextSignedFloat(12);
            width = w;
            height = h;
        }

        checkInCourse();
        calcScreenPos();
        exists = true;
    }

    public void move()
    {
        cnt -= SimulationTime.Step;
        if ((cnt < 0) || (pos.y < -2))
        {
            exists = false;
            return;
        }

        psp.x = sp.x;
        psp.y = sp.y;
        psp.z = sp.z;
        if (inCourse)
        {
            rpsp.x = rsp.x;
            rpsp.y = rsp.y;
            rpsp.z = rsp.z;
        }

        pos.x += vel.x * SimulationTime.Step;
        pos.y += vel.y * SimulationTime.Step;
        pos.z += vel.z * SimulationTime.Step;
        float approach = ship.speed();
        if (type == ParticlePType.FRAGMENT)
            approach = ship.speed() / 2;
        else if (type == ParticlePType.SPARK)
            approach = ship.speed() * 0.33f;
        pos.y = pos.y - (approach * SimulationTime.Step);
        if (type != ParticlePType.STAR)
        {
            if (type == ParticlePType.FRAGMENT)
                vel.z = vel.z - (GRAVITY / 2 * SimulationTime.Step);
            else
                vel.z = vel.z - (GRAVITY * SimulationTime.Step);
            if ((inCourse) && (pos.z < 0))
            {
                if (type == ParticlePType.FRAGMENT)
                    vel.z = vel.z * (-0.6f);
                else
                    vel.z = vel.z * (-0.8f);
                vel.opMulAssign(0.9f);
                pos.z = pos.z + (vel.z * 2);
                checkInCourse();
            }
        }

        if (type == ParticlePType.FRAGMENT)
        {
            d1 = d1 + (md1 * SimulationTime.Step);
            d2 = d2 + (md2 * SimulationTime.Step);
            md1 = md1 * SimulationTime.Decay(0.98f);
            md2 = md2 * SimulationTime.Decay(0.98f);
            width = width * SimulationTime.Decay(0.98f);
            height = height * SimulationTime.Decay(0.98f);
        }

        lumAlp = lumAlp * SimulationTime.Decay(0.98f);
        calcScreenPos();
        if (SimulationTime.Step != 1)
        {
            // A trail runs from where the particle was drawn one tick ago. The tunnel is laid out again from each
            // slice the ship enters, so that place is the particle's position of a tick ago, measured from the
            // slice the ship was in then.
            float shipY = ship.pos().y;
            previous.x = pos.x - vel.x;
            previous.y = pos.y - vel.y + approach - ship.speed() + (Math.Floor(shipY) - Math.Floor(shipY - ship.speed()));
            previous.z = pos.z - vel.z;
            Vector3 p = tunnel.getPos_1_Vector3(previous);
            psp.x = p.x;
            psp.y = p.y;
            psp.z = p.z;
            if (inCourse)
            {
                previous.z = -previous.z;
                p = tunnel.getPos_1_Vector3(previous);
                rpsp.x = p.x;
                rpsp.y = p.y;
                rpsp.z = p.z;
            }
        }
    }

    public void calcScreenPos()
    {
        Vector3 p = tunnel.getPos_1_Vector3(pos);
        sp.x = p.x;
        sp.y = p.y;
        sp.z = p.z;
        if (inCourse)
        {
            pos.z = -pos.z;
            p = tunnel.getPos_1_Vector3(pos);
            rsp.x = p.x;
            rsp.y = p.y;
            rsp.z = p.z;
            pos.z = -pos.z;
        }
    }

    public void checkInCourse()
    {
        icp.x = pos.x;
        icp.y = pos.y;
        if (tunnel.checkInCourse(icp) != 0)
            inCourse = false;
    }

    public void draw(List<float> model, List<float> tint, Blend? blend, GfxCull cull, float lineWidth)
    {
        switch (type)
        {
            case ParticlePType.SPARK or ParticlePType.JET:
                drawSpark(model, tint, blend, cull, lineWidth);
                break;
            case ParticlePType.STAR:
                drawStar(model, tint, blend, cull, lineWidth);
                break;
            case ParticlePType.FRAGMENT:
                drawFragment(model, tint, blend, cull, lineWidth);
                break;
        }
    }

    public void drawSpark(List<float> model, List<float> tint, Blend? blend, GfxCull cull, float lineWidth)
    {
        if (sparkMesh == null) sparkMesh = new Mesh { key = $"Particle-drawSpark-{meshKey}" };
        var mesh = sparkMesh;
        mesh.Clear();
        int part1 = mesh.vertexCount();
        tint = [r, g, b, 0.5f];
        mesh.Vertex(psp.x, psp.y, psp.z, tint);
        tint = [r, g, b, 0];
        mesh.Vertex(sp.x - SIZE, sp.y - SIZE, sp.z, tint);
        mesh.Vertex(sp.x + SIZE, sp.y - SIZE, sp.z, tint);
        mesh.Vertex(sp.x + SIZE, sp.y + SIZE, sp.z, tint);
        mesh.Vertex(sp.x - SIZE, sp.y + SIZE, sp.z, tint);
        mesh.Vertex(sp.x - SIZE, sp.y - SIZE, sp.z, tint);
        mesh.Fan(part1, mesh.vertexCount() - part1);
        if (inCourse)
        {
            int part2 = mesh.vertexCount();
            tint = [r, g, b, 0.2f];
            mesh.Vertex(rpsp.x, rpsp.y, rpsp.z, tint);
            tint = [r, g, b, 0];
            mesh.Vertex(rsp.x - SIZE, rsp.y - SIZE, sp.z, tint);
            mesh.Vertex(rsp.x + SIZE, rsp.y - SIZE, sp.z, tint);
            mesh.Vertex(rsp.x + SIZE, rsp.y + SIZE, sp.z, tint);
            mesh.Vertex(rsp.x - SIZE, rsp.y + SIZE, sp.z, tint);
            mesh.Vertex(rsp.x - SIZE, rsp.y - SIZE, sp.z, tint);
            mesh.Fan(part2, mesh.vertexCount() - part2);
        }

        if (mesh.count() > 0) TtRender.Draw(mesh, model, tint, lineWidth, blend, cull);
    }

    public void drawStar(List<float> model, List<float> tint, Blend? blend, GfxCull cull, float lineWidth)
    {
        if (starMesh == null) starMesh = new Mesh { key = $"Particle-drawStar-{meshKey}" };
        var mesh = starMesh;
        mesh.Clear();
        int part1 = mesh.vertexCount();
        tint = [r, g, b, 1];
        mesh.Vertex(psp.x, psp.y, psp.z, tint);
        tint = [r, g, b, 0.2f];
        mesh.Vertex(sp.x, sp.y, sp.z, tint);
        for (int vi = part1; vi + 1 < mesh.vertexCount(); vi += 2) mesh.Line(vi, vi + 1);

        if (mesh.count() > 0) TtRender.Draw(mesh, model, tint, lineWidth, blend, cull);
    }

    public void drawFragment(List<float> model, List<float> tint, Blend? blend, GfxCull cull, float lineWidth)
    {
        if (fragmentMesh == null) fragmentMesh = new Mesh { key = $"Particle-drawFragment-{meshKey}" };
        var mesh = fragmentMesh;
        mesh.Clear();
        List<float> parent1 = model;
        model = Transform.Translate(model, sp.x, sp.y, sp.z);
        model = Transform.Rotate(model, d1, 0, 0, 1);
        model = Transform.Rotate(model, d2, 0, 1, 0);
        int part2 = mesh.vertexCount();
        tint = [r, g, b, 0.5f];
        mesh.Vertex(width, 0, height, tint);
        mesh.Vertex(-width, 0, height, tint);
        mesh.Vertex(-width, 0, -height, tint);
        mesh.Vertex(width, 0, -height, tint);
        mesh.LineStrip(part2, mesh.vertexCount() - part2, true);
        int part3 = mesh.vertexCount();
        tint = [r, g, b, 0.2f];
        mesh.Vertex(width, 0, height, tint);
        mesh.Vertex(-width, 0, height, tint);
        mesh.Vertex(-width, 0, -height, tint);
        mesh.Vertex(width, 0, -height, tint);
        mesh.Fan(part3, mesh.vertexCount() - part3);
        if (mesh.count() > 0) TtRender.Draw(mesh, model, tint, lineWidth, blend, cull);
        model = parent1;
    }

    public void drawLuminous(List<float> model, List<float> tint, Blend? blend, GfxCull cull, float lineWidth)
    {
        if (luminousMesh == null) luminousMesh = new Mesh { key = $"Particle-drawLuminous-{meshKey}" };
        var mesh = luminousMesh;
        mesh.Clear();
        if ((lumAlp < 0.2f) || (type != ParticlePType.SPARK))
            return;
        int part1 = mesh.vertexCount();
        tint = [r, g, b, lumAlp * 0.6f];
        mesh.Vertex(psp.x, psp.y, psp.z, tint);
        tint = [r, g, b, 0];
        mesh.Vertex(sp.x - SIZE, sp.y - SIZE, sp.z, tint);
        mesh.Vertex(sp.x + SIZE, sp.y - SIZE, sp.z, tint);
        mesh.Vertex(sp.x + SIZE, sp.y + SIZE, sp.z, tint);
        mesh.Vertex(sp.x - SIZE, sp.y + SIZE, sp.z, tint);
        mesh.Vertex(sp.x - SIZE, sp.y - SIZE, sp.z, tint);
        mesh.Fan(part1, mesh.vertexCount() - part1);

        if (mesh.count() > 0) TtRender.Draw(mesh, model, tint, lineWidth, blend, cull);
    }
}

class ParticlePool
{
    public required ActorPool<Particle> Pool;
    public required List<Particle> actor;
    // TODO(tcs): this is no TinyC#: type object
    public static ParticlePool Make(int n, List<object> args)
    {
        var pool = ActorPool<Particle>.Make(n, args, () => Particle.Make());
        return new ParticlePool { Pool = pool, actor = pool.actor };
    }
    public Particle getInstance() { return Pool.getInstance(); }
    public Particle getInstanceForced() { return Pool.getInstanceForced(); }
    public void move() { Pool.move(); }
    public void draw(List<float> model, List<float> tint, Blend? blend, GfxCull cull, float lineWidth) { Pool.draw(model, tint, blend, cull, lineWidth); }
    public void clear() { Pool.clear(); }

    public void drawLuminous(List<float> model, List<float> tint, Blend? blend, GfxCull cull, float lineWidth)
    {
        foreach (var a in actor)
            if (a.exists)
                a.drawLuminous(model, tint, blend, cull, lineWidth);
    }
}

static class ParticlePType
{
    public const int SPARK = 0;
    public const int STAR = 1;
    public const int FRAGMENT = 2;
    public const int JET = 3;
}
