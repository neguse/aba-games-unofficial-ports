// Copyright 2006 Kenta Cho. Some rights reserved.
using Lub;

class Particle
{
    public required string meshKey;
    public bool exists = false;
    public static Rand rand = new Rand { };
    // TODO(tcs): give field a value
    public Field field;
    // TODO(tcs): give pos a value
    public Vector3 pos;
    // TODO(tcs): give vel a value
    public Vector3 vel;
    public float size = 0;
    // TODO(tcs): give size3 a value
    public Vector3 size3;
    public float deg = 0;
    public float md = 0;
    public int cnt = 0;
    public float r = 0;
    public float g = 0;
    public float b = 0;
    public float decayRatio = 0;
    // TODO(tcs): give linePoint a value
    public LinePoint linePoint;
    public static Particle Make() =>
        new Particle { meshKey = ActorMesh.nextKey() };

    public bool getExists()
    {
        return exists;
    }

    public void setExists(bool exists)
    {
        this.exists = exists;
    }

    public string getMeshKey()
    {
        return meshKey;
    }

    public static void init_0()
    {
    }

    public static void setRandSeed(int seed)
    {
        rand.setSeed(seed);
    }

    // TODO(tcs): this is no TinyC#: type object
    public void init_1_(List<object> args)
    {
        field = (Field)args[0];
        pos = new Vector3 { };
        vel = new Vector3 { };
        size = 1;
        size3 = new Vector3 { };
        linePoint = LinePoint.Make(field);
        linePoint.setPos(new Vector3 { x = 0, y = 0, z = 0 });
        md = 0;
        deg = md;
        b = 0;
        g = b;
        r = g;
    }

    public void set_8_Vector_Single_Single_Single_Single_Single_Single_Int32(Vector p, float vx, float vy, float sz, float r, float g, float b, int c = 60)
    {
        set_11_Single_Single_Single_Single_Single_Single_Single_Single_Single_Single_Int32(p.x, p.y, 0, vx, vy, 0, sz, r, g, b, c);
    }

    public void set_8_Vector3_Single_Single_Single_Single_Single_Single_Int32(Vector3 p, float vx, float vy, float sz, float r, float g, float b, int c = 60)
    {
        set_11_Single_Single_Single_Single_Single_Single_Single_Single_Single_Single_Int32(p.x, p.y, p.z, vx, vy, 0, sz, r, g, b, c);
    }

    public void set_9_Single_Single_Single_Single_Single_Single_Single_Single_Int32(float x, float y, float vx, float vy, float sz, float r, float g, float b, int c = 60)
    {
        set_11_Single_Single_Single_Single_Single_Single_Single_Single_Single_Single_Int32(x, y, 0, vx, vy, 0, sz, r, g, b, c);
    }

    public void set_11_Single_Single_Single_Single_Single_Single_Single_Single_Single_Single_Int32(float x, float y, float z, float vx, float vy, float vz, float sz, float r, float g, float b, int c = 60)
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
        pos += vel;
        vel *= 0.98f;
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
        linePoint.record(-1, 0, 0);
        linePoint.record(1, 0, 0);
        linePoint.endRecord();
        model = parent1;
    }

    public void draw(List<float> model, List<float> tint, Blend? blend, string key, Mesh target = null)
    {
        linePoint.drawSpectrum(model, tint, blend, $"{key}-drawSpectrum-1");
        linePoint.drawWithSpectrumColor(model, tint, blend, $"{key}-drawWithSpectrumColor-1");
    }
}

class ParticlePool
{
    public required ActorPool<Particle> pool;
    public required List<Particle> actor;
    // TODO(tcs): this is no TinyC#: type object
    public static ParticlePool Make(int n, List<object> args)
    {
        var itsPool = ActorPool<Particle>.Make(n, args, () => Particle.Make());
        return new ParticlePool { pool = itsPool, actor = itsPool.actor };
    }

    public Particle getInstanceForced()
    {
        return pool.getInstanceForced();
    }

    public void move_0()
    {
        pool.move_0();
    }

    public void draw(List<float> model, List<float> tint, Blend? blend, string key, Mesh target = null)
    {
        pool.draw(model, tint, blend, key, target);
    }

    public void clear()
    {
        pool.clear();
    }
}

class ConnectedParticle
{
    public required string meshKey;
    public bool exists = false;
    public const float SPRING_CONSTANT = 0.04f;
    public static Rand rand = new Rand { };
    // TODO(tcs): give field a value
    public Field field;
    // TODO(tcs): give _pos a value
    public Vector3 _pos;
    // TODO(tcs): give _vel a value
    public Vector3 _vel;
    public List<float> rot = McdArrays.Make<float>(16, () => 0);
    public bool enableRotate = false;
    public int cnt = 0;
    public float decayRatio = 0;
    public float r = 0;
    public float g = 0;
    public float b = 0;
    public float baseLength = 0;
    // TODO(tcs): give prevParticle a value
    public ConnectedParticle prevParticle;
    // TODO(tcs): give linePoint a value
    public LinePoint linePoint;
    public static ConnectedParticle Make() =>
        new ConnectedParticle { meshKey = ActorMesh.nextKey() };

    public bool getExists()
    {
        return exists;
    }

    public void setExists(bool exists)
    {
        this.exists = exists;
    }

    public string getMeshKey()
    {
        return meshKey;
    }

    public static void init_0()
    {
    }

    public static void setRandSeed(int seed)
    {
        rand.setSeed(seed);
    }

    // TODO(tcs): this is no TinyC#: type object
    public void init_1_(List<object> args)
    {
        field = (Field)args[0];
        _pos = new Vector3 { };
        _vel = new Vector3 { };
        linePoint = LinePoint.Make(field);
        linePoint.setPos(new Vector3 { x = 0, y = 0, z = 0 });
        linePoint.setSize(new Vector3 { x = 1, y = 1, z = 1 });
        b = 0;
        g = b;
        r = g;
        baseLength = 0;
    }

    public void set_11_Single_Single_Single_Single_Single_Single_Single_Int32_Single_ConnectedParticle_Boolean(float x, float y, float d, float s, float r, float g, float b, int c, float bl = 0, ConnectedParticle pp = null, bool decay = true)
    {
        set_12(x, y, 0, d, s, r, g, b, c, bl, pp, decay);
    }

    public void set_12(float x, float y, float z, float d, float s, float r, float g, float b, int c, float bl = 0, ConnectedParticle pp = null, bool decay = true)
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
        _vel *= 0.96f;
        if (_vel.x > 2)
            _vel.x = 2;
        else if (_vel.x < -2)
            _vel.x = -2;
        if (_vel.y > 2)
            _vel.y = 2;
        else if (_vel.y < -2)
            _vel.y = -2;
        _pos += _vel;
        r *= decayRatio;
        g *= decayRatio;
        b *= decayRatio;
        linePoint.setSpectrumParams(r, g, b, 1);
        if ((prevParticle) != null && prevParticle.exists)
        {
            float ds = pos().dist_1_Vector3(prevParticle.pos());
            float lo = ds - baseLength;
            if (lo > 0.01f && ds > 0.01f)
            {
                float d = GameMath.atan2(prevParticle.pos().x - pos().x, prevParticle.pos().y - pos().y);
                float ax = GameMath.sin(d) * lo * SPRING_CONSTANT;
                float ay = GameMath.cos(d) * lo * SPRING_CONSTANT;
                _vel.x += ax;
                _vel.y += ay;
                prevParticle.vel().x -= ax;
                prevParticle.vel().y -= ay;
            }
        }

        cnt--;
        if (cnt <= 0)
            exists = false;
    }

    public void recordLinePoints_0()
    {
        List<float> model = Transform.Identity();
        if (!((prevParticle) != null) || !(prevParticle.exists))
            return;
        List<float> parent1 = model;
        model = Transform.Translate(model, _pos.x, _pos.y, _pos.z);
        if (enableRotate)
            model = Transform.Multiply(model, rot);
        linePoint.beginRecord(model);
        linePoint.record(0, 0, 0);
        linePoint.record((prevParticle.pos().x - _pos.x) * 2, (prevParticle.pos().y - _pos.y) * 2, (prevParticle.pos().z - _pos.z) * 2);
        linePoint.endRecord();
        model = parent1;
    }

    public void draw(List<float> model, List<float> tint, Blend? blend, string key, Mesh target = null)
    {
        if (!((prevParticle) != null) || !(prevParticle.exists))
            return;
        linePoint.drawSpectrum(model, tint, blend, $"{key}-drawSpectrum-1");
        linePoint.drawWithSpectrumColor(model, tint, blend, $"{key}-drawWithSpectrumColor-1");
        List<float> parent1 = model;
        model = Transform.Translate(model, _pos.x, _pos.y, _pos.z);
        tint = [r, g, b, 1];
        var part2 = new Mesh { key = $"{key}-ConnectedParticle-draw-2" };
        part2.Vertex(0, 0, 0, tint);
        part2.Vertex(prevParticle.pos().x - _pos.x, prevParticle.pos().y - _pos.y, prevParticle.pos().z - _pos.z, tint);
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
    public required ActorPool<ConnectedParticle> pool;
    public required List<ConnectedParticle> actor;
    // TODO(tcs): this is no TinyC#: type object
    public static ConnectedParticlePool Make(int n, List<object> args)
    {
        var itsPool = ActorPool<ConnectedParticle>.Make(n, args, () => ConnectedParticle.Make());
        return new ConnectedParticlePool { pool = itsPool, actor = itsPool.actor };
    }

    public void recordLinePoints_0()
    {
        List<float> model = Transform.Identity();
        foreach (var cp in actor)
            if (cp.exists)
                cp.recordLinePoints_0();
    }

    public List<ConnectedParticle> getMultipleInstances(int n)
    {
        return pool.getMultipleInstances(n);
    }

    public void move_0()
    {
        pool.move_0();
    }

    public void draw(List<float> model, List<float> tint, Blend? blend, string key, Mesh target = null)
    {
        pool.draw(model, tint, blend, key, target);
    }

    public void clear()
    {
        pool.clear();
    }
}

class TailParticle
{
    public required string meshKey;
    public bool exists = false;
    public const int COUNT = 60;
    public const float SIZE_CONST = 1;
    public static Rand rand = new Rand { };
    // TODO(tcs): give trgPos a value
    public static Vector3 trgPos;
    public static float trgDeg = 0;
    // TODO(tcs): give field a value
    public Field field;
    // TODO(tcs): give ship a value
    public Ship ship;
    // TODO(tcs): give pos a value
    public Vector3 pos;
    // TODO(tcs): give vel a value
    public Vector3 vel;
    public float size = 0;
    // TODO(tcs): give size3 a value
    public Vector3 size3;
    public float deg = 0;
    public float md = 0;
    public int cnt = 0;
    public float r = 0;
    public float g = 0;
    public float b = 0;
    // TODO(tcs): give shape a value
    public ShapeGroup shape;
    // TODO(tcs): give linePoint a value
    public LinePoint linePoint;
    public static TailParticle Make() =>
        new TailParticle { meshKey = ActorMesh.nextKey() };

    public bool getExists()
    {
        return exists;
    }

    public void setExists(bool exists)
    {
        this.exists = exists;
    }

    public string getMeshKey()
    {
        return meshKey;
    }

    public static void init_0()
    {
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

    // TODO(tcs): this is no TinyC#: type object
    public void init_1_(List<object> args)
    {
        field = (Field)args[0];
        // TODO(tcs): a question about the kind of a class: a union, an enum of kinds or a method of an interface
        ship = ((args[1] is Ship ? (Ship)args[1] : null));
        pos = new Vector3 { };
        vel = new Vector3 { };
        deg = 0;
        size = 1;
        size3 = new Vector3 { };
        shape = new ShapeGroup { };
        shape.addShape(Square.Make(null, 0, 0, 0, SIZE_CONST * ShipTail.WIDTH, SIZE_CONST));
        linePoint = LinePoint.Make(field);
        b = 0;
        g = b;
        r = g;
    }

    public void set_8_Single_Single_Single_Single_Single_Single_Single_Int32(float x, float y, float z, float sz, float r, float g, float b, int c)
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
        pos += vel;
        float vr = 1.0f - (float)cnt / COUNT;
        vr *= 0.25f;
        vel.x += (trgPos.x - pos.x) * 0.002f;
        vel.y += (trgPos.y - pos.y) * 0.002f;
        vel.z += (trgPos.z - pos.z) * 0.002f;
        vel *= 0.98f;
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
            ship.addTail_1(size);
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

    public void draw(List<float> model, List<float> tint, Blend? blend, string key, Mesh target = null)
    {
        linePoint.drawSpectrum(model, tint, blend, $"{key}-drawSpectrum-1");
        linePoint.drawWithSpectrumColor(model, tint, blend, $"{key}-drawWithSpectrumColor-1");
    }
}

class TailParticlePool
{
    public required ActorPool<TailParticle> pool;
    public required List<TailParticle> actor;
    // TODO(tcs): this is no TinyC#: type object
    public static TailParticlePool Make(int n, List<object> args)
    {
        var itsPool = ActorPool<TailParticle>.Make(n, args, () => TailParticle.Make());
        return new TailParticlePool { pool = itsPool, actor = itsPool.actor };
    }

    public TailParticle getInstance()
    {
        return pool.getInstance();
    }

    public void move_0()
    {
        pool.move_0();
    }

    public void draw(List<float> model, List<float> tint, Blend? blend, string key, Mesh target = null)
    {
        pool.draw(model, tint, blend, key, target);
    }

    public void clear()
    {
        pool.clear();
    }
}

class StarParticle
{
    public required string meshKey;
    public bool exists = false;
    // TODO(tcs): give field a value
    public Field field;
    // TODO(tcs): give pos a value
    public Vector3 pos;
    // TODO(tcs): give vel a value
    public Vector3 vel;
    public float size = 0;
    public int cnt = 0;
    public static StarParticle Make() =>
        new StarParticle { meshKey = ActorMesh.nextKey() };

    public bool getExists()
    {
        return exists;
    }

    public void setExists(bool exists)
    {
        this.exists = exists;
    }

    public string getMeshKey()
    {
        return meshKey;
    }

    // TODO(tcs): this is no TinyC#: type object
    public void init_1_(List<object> args)
    {
        field = (Field)args[0];
        pos = new Vector3 { };
        vel = new Vector3 { };
        size = 1;
    }

    public void set_5_Single_Single_Single_Single_Single(float x, float y, float z, float speed, float sz)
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
        pos += vel;
        if (pos.z < -100)
            exists = false;
    }

    public void draw(List<float> model, List<float> tint, Blend? blend, string key, Mesh target = null)
    {
        Mesh mesh = target;
        mesh.Vertex(pos.x, pos.y, pos.z, tint);
        mesh.Vertex(pos.x, pos.y, pos.z + size, tint);
    }
}

class StarParticlePool
{
    public required ActorPool<StarParticle> pool;
    public required List<StarParticle> actor;
    // TODO(tcs): this is no TinyC#: type object
    public static StarParticlePool Make(int n, List<object> args)
    {
        var itsPool = ActorPool<StarParticle>.Make(n, args, () => StarParticle.Make());
        return new StarParticlePool { pool = itsPool, actor = itsPool.actor };
    }

    public StarParticle getInstance()
    {
        return pool.getInstance();
    }

    public void move_0()
    {
        pool.move_0();
    }

    public void draw(List<float> model, List<float> tint, Blend? blend, string key, Mesh target = null)
    {
        pool.draw(model, tint, blend, key, target);
    }

    public void clear()
    {
        pool.clear();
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
    public static NumIndicator Make() =>
        new NumIndicator { meshKey = ActorMesh.nextKey() };

    public bool getExists()
    {
        return exists;
    }

    public void setExists(bool exists)
    {
        this.exists = exists;
    }

    public string getMeshKey()
    {
        return meshKey;
    }

    // TODO(tcs): this is no TinyC#: type object
    public void init_1_(List<object> args)
    {
        size = 1;
        num1 = 0;
        num2 = -1;
    }

    public void set_8_Int32_Int32_Single_Single_Single_Single_Single_Int32(int n1, int n2, float x, float y, float vx, float vy, float sz = 0.5f, int c = 300)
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
        pos += vel;
        size += (trgSize - size) * 0.05f;
        cnt--;
        if (cnt <= 0)
            exists = false;
    }

    public void draw(List<float> model, List<float> tint, Blend? blend, string key, Mesh target = null)
    {
        if (num2 <= 1)
        {
            Letter.drawNumSign(model, tint, blend, $"{key}-drawNumSign-1", num1, pos.x + Letter.getWidthNum(num1, size) / 2, pos.y, size);
        }
        else
        {
            float wd = Letter.getWidthNum(num1, size) + Letter.getWidth(1, size) + Letter.getWidthNum(num2, size);
            // TODO(tcs): this is no TinyC#: DefaultExpression
            float x = default(float);
            x = pos.x - wd / 2 + Letter.getWidthNum(num1, size);
            Letter.drawNumSign(model, tint, blend, $"{key}-drawNumSign-2", num1, x, pos.y, size);
            x = pos.x + wd / 2;
            Letter.drawNumSign(model, tint, blend, $"{key}-drawNumSign-3", num2, x, pos.y, size, 33);
        }
    }
}

class NumIndicatorPool
{
    public required ActorPool<NumIndicator> pool;
    public required List<NumIndicator> actor;
    // TODO(tcs): this is no TinyC#: type object
    public static NumIndicatorPool Make(int n, List<object> args)
    {
        var itsPool = ActorPool<NumIndicator>.Make(n, args, () => NumIndicator.Make());
        return new NumIndicatorPool { pool = itsPool, actor = itsPool.actor };
    }

    public NumIndicator getInstance()
    {
        return pool.getInstance();
    }

    public void move_0()
    {
        pool.move_0();
    }

    public void draw(List<float> model, List<float> tint, Blend? blend, string key, Mesh target = null)
    {
        pool.draw(model, tint, blend, key, target);
    }

    public void clear()
    {
        pool.clear();
    }
}
