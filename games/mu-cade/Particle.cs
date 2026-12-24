// Copyright 2006 Kenta Cho. Some rights reserved.
using Lub;

class Particle
{
    public required string meshKey;
    public bool exists = false;
    public static Rand rand = new Rand { };
    public Vector3 pos = new Vector3 { };
    public Vector3 vel = new Vector3 { };
    public float size = 0;
    public Vector3 size3 = new Vector3 { };
    public float deg = 0;
    public float md = 0;
    public int cnt = 0;
    public float r = 0;
    public float g = 0;
    public float b = 0;
    public float decayRatio = 0;
    public required LinePoint linePoint;
    public static Particle Make()
    {
        return new Particle { meshKey = ActorMesh.nextKey(), linePoint = LinePoint.Make() };
    }

    public static void setRandSeed(int seed)
    {
        rand.setSeed(seed);
    }

    public void setAt(Vector p, float vx, float vy, float sz, float r, float g, float b, int c = 60)
    {
        setUp(p.x, p.y, 0, vx, vy, 0, sz, r, g, b, c);
    }

    public void setAt3(Vector3 p, float vx, float vy, float sz, float r, float g, float b, int c = 60)
    {
        setUp(p.x, p.y, p.z, vx, vy, 0, sz, r, g, b, c);
    }

    public void setUp(float x, float y, float z, float vx, float vy, float vz, float sz, float r, float g, float b, int c = 60)
    {
        pos.x = x;
        pos.y = y;
        pos.z = z;
        vel.x = vx;
        vel.y = vy;
        vel.z = vz;
        size = sz;
        deg = rand.nextFloat(Math.PI * 2);
        md = rand.nextSignedFloat(0.3f);
        cnt = c + rand.nextInt(c);
        if (cnt < 4)
            cnt = 4;
        decayRatio = 1 - 0.02f * 60 / cnt;
        this.r = r;
        this.g = g;
        this.b = b;
        linePoint.setSpectrumParams(r, g, b, 1);
        linePoint.init_0();
        size3.z = size;
        size3.y = size3.z;
        size3.x = size3.y;
        linePoint.setSize(size3);
        exists = true;
    }

    public void move_0()
    {
        pos.add(vel);
        vel.mul(0.98f);
        r *= decayRatio;
        g *= decayRatio;
        b *= decayRatio;
        linePoint.setSpectrumParams(r, g, b, 1);
        deg += md;
        recordLinePoints_0();
        cnt--;
        if (cnt <= 0)
            exists = false;
    }

    public void recordLinePoints_0()
    {
        List<float> model = Transform.Identity();
        List<float> parent1 = model;
        model = Transform.Translate(model, pos.x, pos.y, pos.z);
        model = Transform.Rotate(model, deg * 180 / Math.PI, 0, 0, 1);
        linePoint.beginRecord(model);
        linePoint.recordPoint(-1, 0, 0);
        linePoint.recordPoint(1, 0, 0);
        linePoint.endRecord();
        model = parent1;
    }

    public void draw(List<float> model, List<float> tint, Blend? blend, string key)
    {
        linePoint.drawSpectrum(model, tint, blend, $"{key}-drawSpectrum-1");
        linePoint.drawWithSpectrumColor(model, tint, blend, $"{key}-drawWithSpectrumColor-1");
    }
}

class ParticlePool
{
    public ActorPool<Particle> pool = new ActorPool<Particle> { };

    public void init_1(int n)
    {
        pool.fill(n, () => Particle.Make());
    }

    public Particle getInstanceForced()
    {
        return pool.getInstanceForced();
    }

    public void move_0()
    {
        foreach (var a in pool.actor)
            if (a.exists)
                a.move_0();
    }

    public void draw(List<float> model, List<float> tint, Blend? blend, string key)
    {
        foreach (var a in pool.actor)
            if (a.exists)
                a.draw(model, tint, blend, $"{key}-{a.meshKey}");
    }

    public void clear()
    {
        foreach (var a in pool.actor)
            a.exists = false;
        pool.rewind();
    }
}

class ConnectedParticle
{
    public required string meshKey;
    public bool exists = false;
    public const float SPRING_CONSTANT = 0.04f;
    public static Rand rand = new Rand { };
    public Vector3 _pos = new Vector3 { };
    public Vector3 _vel = new Vector3 { };
    public List<float> rot = Lists.Repeat(0f, 16);
    public bool enableRotate = false;
    public int cnt = 0;
    public float decayRatio = 0;
    public float r = 0;
    public float g = 0;
    public float b = 0;
    public float baseLength = 0;
    public ConnectedParticle? prevParticle = null;
    public required LinePoint linePoint;
    public static ConnectedParticle Make()
    {
        var particle = new ConnectedParticle { meshKey = ActorMesh.nextKey(), linePoint = LinePoint.Make() };
        particle.linePoint.setSize(new Vector3 { x = 1, y = 1, z = 1 });
        return particle;
    }

    public static void setRandSeed(int seed)
    {
        rand.setSeed(seed);
    }

    public void setUp(float x, float y, float z, float d, float s, float r, float g, float b, int c, float bl = 0, ConnectedParticle? pp = null, bool decay = true)
    {
        _pos.x = x;
        _pos.y = y;
        _pos.z = z;
        _vel.x = -GameMath.sin(d) * s;
        _vel.y = GameMath.cos(d) * s;
        _vel.z = 0;
        enableRotate = false;
        cnt = c;
        if (cnt < 4)
            cnt = 4;
        if (decay)
            decayRatio = 1 - 0.07f * 60 / cnt;
        else
            decayRatio = 1 - 0.01f * 60 / cnt;
        this.r = r;
        this.g = g;
        this.b = b;
        baseLength = bl;
        prevParticle = pp;
        linePoint.setSpectrumParams(r, g, b, 1);
        linePoint.init_0();
        exists = true;
    }

    public void setRot(List<float> r)
    {
        for (int i = 0; i < 16; i++)
            rot[i] = r[i];
        enableRotate = true;
    }

    public void move_0()
    {
        _vel.mul(0.96f);
        if (_vel.x > 2)
            _vel.x = 2;
        else if (_vel.x < -2)
            _vel.x = -2;
        if (_vel.y > 2)
            _vel.y = 2;
        else if (_vel.y < -2)
            _vel.y = -2;
        _pos.add(_vel);
        r *= decayRatio;
        g *= decayRatio;
        b *= decayRatio;
        linePoint.setSpectrumParams(r, g, b, 1);
        if (prevParticle is { } prev && prev.exists)
        {
            float ds = pos().dist_1_Vector3(prev.pos());
            float lo = ds - baseLength;
            if (lo > 0.01f && ds > 0.01f)
            {
                float d = GameMath.atan2(prev.pos().x - pos().x, prev.pos().y - pos().y);
                float ax = GameMath.sin(d) * lo * SPRING_CONSTANT;
                float ay = GameMath.cos(d) * lo * SPRING_CONSTANT;
                _vel.x += ax;
                _vel.y += ay;
                prev.vel().x -= ax;
                prev.vel().y -= ay;
            }
        }

        cnt--;
        if (cnt <= 0)
            exists = false;
    }

    public void recordLinePoints_0()
    {
        List<float> model = Transform.Identity();
        if (prevParticle is not { } prev || !prev.exists)
            return;
        List<float> parent1 = model;
        model = Transform.Translate(model, _pos.x, _pos.y, _pos.z);
        if (enableRotate)
            model = Transform.Multiply(model, rot);
        linePoint.beginRecord(model);
        linePoint.recordPoint(0, 0, 0);
        linePoint.recordPoint((prev.pos().x - _pos.x) * 2, (prev.pos().y - _pos.y) * 2, (prev.pos().z - _pos.z) * 2);
        linePoint.endRecord();
        model = parent1;
    }

    public void draw(List<float> model, List<float> tint, Blend? blend, string key)
    {
        if (prevParticle is not { } prev || !prev.exists)
            return;
        linePoint.drawSpectrum(model, tint, blend, $"{key}-drawSpectrum-1");
        linePoint.drawWithSpectrumColor(model, tint, blend, $"{key}-drawWithSpectrumColor-1");
        List<float> parent1 = model;
        model = Transform.Translate(model, _pos.x, _pos.y, _pos.z);
        tint = [r, g, b, 1];
        var part2 = new Mesh { key = $"{key}-ConnectedParticle-draw-2" };
        part2.Vertex(0, 0, 0, tint);
        part2.Vertex(prev.pos().x - _pos.x, prev.pos().y - _pos.y, prev.pos().z - _pos.z, tint);
        for (int vi = 0; vi + 1 < part2.vertexCount(); vi += 2) part2.Line(vi, vi + 1);
        if (part2.count() > 0) Gfx.Draw(Game.shader, part2.count(), part2.Bindings(model, tint, 1),
            new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = blend });
        model = parent1;
    }

    public Vector3 pos()
    {
        return _pos;
    }

    public Vector3 vel()
    {
        return _vel;
    }
}

class ConnectedParticlePool
{
    public ActorPool<ConnectedParticle> pool = new ActorPool<ConnectedParticle> { };

    public void init_1(int n)
    {
        pool.fill(n, () => ConnectedParticle.Make());
    }

    public List<ConnectedParticle>? getMultipleInstances(int n)
    {
        return pool.getMultipleInstances(n, a => a.exists);
    }

    public void move_0()
    {
        foreach (var a in pool.actor)
            if (a.exists)
                a.move_0();
    }

    public void recordLinePoints_0()
    {
        foreach (var a in pool.actor)
            if (a.exists)
                a.recordLinePoints_0();
    }

    public void draw(List<float> model, List<float> tint, Blend? blend, string key)
    {
        foreach (var a in pool.actor)
            if (a.exists)
                a.draw(model, tint, blend, $"{key}-{a.meshKey}");
    }

    public void clear()
    {
        foreach (var a in pool.actor)
            a.exists = false;
        pool.rewind();
    }
}

class TailParticle
{
    public required string meshKey;
    public bool exists = false;
    public const int COUNT = 60;
    public const float SIZE_CONST = 1;
    public static Rand rand = new Rand { };
    // 吸い込まれる先。持ち主が動かす。
    public static Vector3 trgPos = new Vector3 { };
    public static float trgDeg = 0;
    public Vector3 pos = new Vector3 { };
    public Vector3 vel = new Vector3 { };
    public float size = 0;
    public Vector3 size3 = new Vector3 { };
    public float deg = 0;
    public float md = 0;
    public int cnt = 0;
    public float r = 0;
    public float g = 0;
    public float b = 0;
    public required ShapeGroup shape;
    public required LinePoint linePoint;
    public static TailParticle Make()
    {
        return new TailParticle
        {
            meshKey = ActorMesh.nextKey(),
            linePoint = LinePoint.Make(),
            shape = new ShapeGroup { shapes = [Square.Make(0, 0, 0, SIZE_CONST * ShipTail.WIDTH, SIZE_CONST)] },
        };
    }

    public static void setRandSeed(int seed)
    {
        rand.setSeed(seed);
    }

    public static void setTarget(Vector3 p, float d)
    {
        trgPos = p;
        trgDeg = d;
    }

    public void setUp(float x, float y, float z, float sz, float r, float g, float b, int c)
    {
        pos.x = x;
        pos.y = y;
        pos.z = z;
        vel.x = rand.nextSignedFloat(0.3f);
        vel.y = 0.3f;
        vel.z = 0;
        size = sz;
        deg = rand.nextFloat(Math.PI * 2);
        md = rand.nextSignedFloat(0.3f);
        cnt = c;
        this.r = r;
        this.g = g;
        this.b = b;
        linePoint.setSpectrumParams(r, g, b, 0.5f);
        linePoint.init_0();
        size3.z = size;
        size3.y = size3.z;
        size3.x = size3.y;
        linePoint.setSize(size3);
        exists = true;
    }

    public void move_0()
    {
        pos.add(vel);
        float vr = 1.0f - (float)cnt / COUNT;
        vr *= 0.25f;
        vel.x += (trgPos.x - pos.x) * 0.002f;
        vel.y += (trgPos.y - pos.y) * 0.002f;
        vel.z += (trgPos.z - pos.z) * 0.002f;
        vel.mul(0.98f);
        pos.x += (trgPos.x - pos.x) * vr;
        pos.y += (trgPos.y - pos.y) * vr;
        pos.z += (trgPos.z - pos.z) * vr;
        r += (ShipTail.COLOR_R - r) * 0.03f;
        g += (ShipTail.COLOR_G - g) * 0.03f;
        b += (ShipTail.COLOR_B - b) * 0.03f;
        linePoint.setSpectrumParams(r, g, b, 0.5f);
        deg += md;
        md *= 0.9f;
        float od = trgDeg - deg;
        od = GameMath.normalizeDeg(od);
        deg += od * vr;
        recordLinePoints_0();
        cnt--;
        if (cnt <= 0)
        {
            Game.manager.ship.addTail_1(size);
            exists = false;
        }
    }

    public void recordLinePoints_0()
    {
        List<float> model = Transform.Identity();
        List<float> parent1 = model;
        model = Transform.Translate(model, pos.x, pos.y, pos.z);
        model = Transform.Rotate(model, deg * 180 / Math.PI, 0, 0, 1);
        linePoint.beginRecord(model);
        shape.recordLinePoints_1(linePoint);
        linePoint.endRecord();
        model = parent1;
    }

    public void draw(List<float> model, List<float> tint, Blend? blend, string key)
    {
        linePoint.drawSpectrum(model, tint, blend, $"{key}-drawSpectrum-1");
        linePoint.drawWithSpectrumColor(model, tint, blend, $"{key}-drawWithSpectrumColor-1");
    }
}

class TailParticlePool
{
    public ActorPool<TailParticle> pool = new ActorPool<TailParticle> { };

    public void init_1(int n)
    {
        pool.fill(n, () => TailParticle.Make());
    }

    public TailParticle? getInstance()
    {
        return pool.getInstance(a => a.exists) is { } i ? pool.actor[i] : null;
    }

    public void move_0()
    {
        foreach (var a in pool.actor)
            if (a.exists)
                a.move_0();
    }

    public void draw(List<float> model, List<float> tint, Blend? blend, string key)
    {
        foreach (var a in pool.actor)
            if (a.exists)
                a.draw(model, tint, blend, $"{key}-{a.meshKey}");
    }

    public void clear()
    {
        foreach (var a in pool.actor)
            a.exists = false;
        pool.rewind();
    }
}

class StarParticle
{
    public bool exists = false;
    public Vector3 pos = new Vector3 { };
    public Vector3 vel = new Vector3 { };
    public float size = 0;
    public int cnt = 0;

    public void setUp(float x, float y, float z, float speed, float sz)
    {
        pos.x = x;
        pos.y = y;
        pos.z = z;
        vel.x = 0;
        vel.y = 0;
        vel.z = -speed;
        size = sz;
        exists = true;
    }

    public void move_0()
    {
        pos.add(vel);
        if (pos.z < -100)
            exists = false;
    }

    public void draw(Mesh mesh, List<float> tint)
    {
        mesh.Vertex(pos.x, pos.y, pos.z, tint);
        mesh.Vertex(pos.x, pos.y, pos.z + size, tint);
    }
}

class StarParticlePool
{
    public ActorPool<StarParticle> pool = new ActorPool<StarParticle> { };

    public void init_1(int n)
    {
        pool.fill(n, () => new StarParticle { });
    }

    public StarParticle? getInstance()
    {
        return pool.getInstance(a => a.exists) is { } i ? pool.actor[i] : null;
    }

    public void move_0()
    {
        foreach (var a in pool.actor)
            if (a.exists)
                a.move_0();
    }

    public void draw(Mesh mesh, List<float> tint)
    {
        foreach (var a in pool.actor)
            if (a.exists)
                a.draw(mesh, tint);
    }

    public void clear()
    {
        foreach (var a in pool.actor)
            a.exists = false;
        pool.rewind();
    }
}

class NumIndicator
{
    public required string meshKey;
    public bool exists = false;
    public Vector pos = new Vector { };
    public Vector vel = new Vector { };
    public float size = 0;
    public float trgSize = 0;
    public int cnt = 0;
    public int num1 = 0;
    public int num2 = 0;
    public static NumIndicator Make()
    {
        return new NumIndicator { meshKey = ActorMesh.nextKey() };
    }

    public void setUp(int n1, int n2, float x, float y, float vx, float vy, float sz = 0.5f, int c = 300)
    {
        num1 = n1;
        num2 = n2;
        pos.x = x;
        pos.y = y;
        vel.x = vx;
        vel.y = vy;
        size = 0.1f;
        trgSize = sz;
        cnt = c;
        exists = true;
    }

    public void move_0()
    {
        pos.add(vel);
        size += (trgSize - size) * 0.05f;
        cnt--;
        if (cnt <= 0)
            exists = false;
    }

    public void draw(List<float> model, List<float> tint, Blend? blend, string key)
    {
        if (num2 <= 1)
        {
            Letter.drawNumSign(model, tint, blend, $"{key}-drawNumSign-1", num1, pos.x + Letter.getWidthNum(num1, size) / 2, pos.y, size);
        }
        else
        {
            float wd = Letter.getWidthNum(num1, size) + Letter.getWidth(1, size) + Letter.getWidthNum(num2, size);
            float x = 0;
            x = pos.x - wd / 2 + Letter.getWidthNum(num1, size);
            Letter.drawNumSign(model, tint, blend, $"{key}-drawNumSign-2", num1, x, pos.y, size);
            x = pos.x + wd / 2;
            Letter.drawNumSign(model, tint, blend, $"{key}-drawNumSign-3", num2, x, pos.y, size, 33);
        }
    }
}

class NumIndicatorPool
{
    public ActorPool<NumIndicator> pool = new ActorPool<NumIndicator> { };

    public void init_1(int n)
    {
        pool.fill(n, () => NumIndicator.Make());
    }

    public NumIndicator? getInstance()
    {
        return pool.getInstance(a => a.exists) is { } i ? pool.actor[i] : null;
    }

    public void move_0()
    {
        foreach (var a in pool.actor)
            if (a.exists)
                a.move_0();
    }

    public void draw(List<float> model, List<float> tint, Blend? blend, string key)
    {
        foreach (var a in pool.actor)
            if (a.exists)
                a.draw(model, tint, blend, $"{key}-{a.meshKey}");
    }

    public void clear()
    {
        foreach (var a in pool.actor)
            a.exists = false;
        pool.rewind();
    }
}
