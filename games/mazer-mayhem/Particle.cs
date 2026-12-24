// Copyright 2008 Kenta Cho. Some rights reserved.

class ParticlePool
{
    const int capacity = 512;
    public static readonly Random random = new Random { };
    public TriangleListShape shape = new TriangleListShape { };
    Matrix vertexRotate = new Matrix { };
    public ActorPool<Particle> pool = new ActorPool<Particle> { Capacity = capacity };

    public static void SetRandomSeed(int s)
    {
        random.SetSeed(s);
    }

    public void Init()
    {
        shape.Initializeint(capacity * 8);
        vertexRotate = Matrix.CreateFromAxisAngle(new Vector3(0, 1, 0), Math.PI * 2 / 4);
    }

    public void Gc()
    {
        pool.Gc(null);
    }

    public int Length()
    {
        return pool.Length();
    }

    public void Update()
    {
        shape.BeginAdd();
        for (int i = 0; i < pool.actorNum; i++)
            if (!pool.isRemoved[i])
                UpdateT(i);
        shape.EndAdd();
    }

    void UpdateT(int id)
    {
        var a = pool.actors[id];
        a.Cnt -= SimulationTime.Step;
        if (a.Cnt <= 0)
        {
            pool.Remove(id);
            return;
        }

        a.Vel *= SimulationTime.Decay(0.95f);
        a.Vel = a.Vel with { Z = a.Vel.Z - 0.05f * SimulationTime.Step };
        a.Pos += a.Vel * SimulationTime.Step;
        if (a.Pos.Z < 0 && a.Vel.Z < 0)
            a.Vel = a.Vel with { Z = a.Vel.Z * -1 };
        AddShape(a);
    }

    void AddShape(Particle a)
    {
        int al = 80;
        float sz = a.Size;
        if (a.Cnt < 16)
        {
            al = (int)(a.Cnt * 5);
            sz = a.Size * a.Cnt / 16;
        }

        Vector3 bv = new Vector3(sz, 0, 0);
        Matrix rotation = Matrix.CreateFromQuaternion(a.Dir);
        Vector3 v2 = Vector3.TransformVector3Matrix(bv, rotation);
        Vector3 tp = a.Pos - a.Vel * 10;
        for (int i = 0; i < 4; i++)
        {
            Vector3 v1 = v2;
            bv = Vector3.TransformVector3Matrix(bv, vertexRotate);
            v2 = Vector3.TransformVector3Matrix(bv, rotation);
            shape.AddVector3bytebytebytebyte(a.Pos + v1, a.R, a.G, a.B, al);
            shape.AddVector3bytebytebytebyte(a.Pos + v2, a.R, a.G, a.B, al);
            shape.AddVector3bytebytebytebyte(tp, a.R, a.G, a.B, 0);
            shape.AddVector3bytebytebytebyte(a.Pos + v1 * 2, a.Er, a.Eg, a.Eb, al);
            shape.AddVector3bytebytebytebyte(a.Pos + v2 * 2, a.Er, a.Eg, a.Eb, al);
            shape.AddVector3bytebytebytebyte(tp, a.Er, a.Eg, a.Eb, 0);
        }
    }

    public void Draw()
    {
        shape.Draw();
    }

    public void ClearAll()
    {
        pool.Clear();
    }
}

class Particle
{
    public Vector3 Pos = Vector3.Zero;
    public Vector3 Vel = Vector3.Zero;
    public float Cnt = 0;
    public int R = 0;
    public int G = 0;
    public int B = 0;
    public int Er = 0;
    public int Eg = 0;
    public int Eb = 0;
    public Quaternion Dir = Quaternion.Identity;
    public float Size = 0;

    public void Set(Vector3 p, Quaternion d, float s, int c, int r, int g, int b, int er, int eg, int eb, float sz)
    {
        float yaw = ParticlePool.random.NextDouble() * 0.2f - 0.1f;
        float pitch = ParticlePool.random.NextDouble() * 0.2f - 0.1f;
        float roll = ParticlePool.random.NextDouble() * 0.2f - 0.1f;
        Quaternion pd = d * Quaternion.CreateFromYawPitchRoll(yaw, pitch, roll);
        Vector3 speedVct = new Vector3(0, 1, 0);
        Vector3 vel = Vector3.TransformVector3Quaternion(speedVct, pd);
        vel *= s * (ParticlePool.random.NextDouble() * 0.8f + 0.2f);
        int cnt = GameMath.integer(c * (ParticlePool.random.NextDouble() * 1.0f + 0.5f));
        SetFixed(p, d, 0, cnt, r, g, b, er, eg, eb, sz);
        Vel = vel;
    }

    public void SetFixed(Vector3 p, Quaternion d, float s, int c, int r, int g, int b, int er, int eg, int eb, float sz)
    {
        Pos = p;
        Dir = d;
        Vector3 speedVct = new Vector3(0, 1, 0);
        Vel = Vector3.TransformVector3Quaternion(speedVct, d);
        Vel *= s;
        Cnt = c;
        R = r;
        G = g;
        B = b;
        Er = er;
        Eg = eg;
        Eb = eb;
        Size = sz;
    }

    public Particle Copy()
    {
        return new Particle
        {
            Pos = Pos,
            Vel = Vel,
            Cnt = Cnt,
            R = R,
            G = G,
            B = B,
            Er = Er,
            Eg = Eg,
            Eb = Eb,
            Dir = Dir,
            Size = Size
        };
    }
}
