// Copyright 2008 Kenta Cho. Some rights reserved.

class ParticlePool
{
    // TODO(tcs): give Random a value
    public static Random Random;
    public required MmFrame Frame;
    // TODO(tcs): give shape a value
    TriangleListShape shape;
    Matrix vertexRotate = new Matrix { };
    public static void SetRandomSeed(Int32 s)
    {
        Random = Random.Make(s);
    }

    public required ActorPool<Particle> pool;
    public required List<Particle> actors;
    public static ParticlePool Make(int n, MmFrame frame)
    {
        var itsPool = ActorPool<Particle>.Make(n, () => new Particle { }, null);
        var particlePool = new ParticlePool { pool = itsPool, actors = itsPool.actors, Frame = frame };
        if (frame != null)
        {
            particlePool.shape = TriangleListShape.Make(frame);
            particlePool.shape.Initializeint(n * 8);
            particlePool.vertexRotate = (Matrix.CreateFromAxisAngle(new Vector3 { X = 0, Y = 1, Z = 0 }, Math.PI * 2 / 4)).Copy();
        }
        return particlePool;
    }

    public int Add(Particle a)
    {
        return pool.Add(a);
    }

    public int AddForced(Particle a)
    {
        return pool.AddForced(a);
    }

    public void AddToForced(ParticlePool p)
    {
        pool.AddToForced(p.pool);
    }

    public void Gc()
    {
        pool.Gc();
    }

    public Particle Get(int idx)
    {
        return pool.Get(idx);
    }

    public void Removeint(int id)
    {
        pool.Removeint(id);
    }

    public int Length()
    {
        return pool.Length();
    }

    public void Update()
    {
        shape.BeginAdd();
        // TODO(tcs): a lambda is one expression: a loop, or data that is given back
        pool.ForEach((Particle a) =>
        {
            UpdateT(a);
        });
        shape.EndAdd();
    }

    public void UpdateT(Particle a)
    {
        a.Cnt -= SimulationTime.Step;
        if (a.Cnt <= 0)
        {
            pool.RemoveT(a);
            return;
        }

        a.Vel *= SimulationTime.Decay(0.95f);
        a.Vel.Z -= 0.05f * SimulationTime.Step;
        a.Pos += a.Vel * SimulationTime.Step;
        if (a.Pos.Z < 0 && a.Vel.Z < 0)
            a.Vel.Z *= -1;
        AddShape(a);
    }

    void AddShape(Particle a)
    {
        int al = 0;
        float sz = 0;
        if (a.Cnt < 16)
        {
            al = (int)(a.Cnt * 5);
            sz = a.Size * a.Cnt / 16;
        }
        else
        {
            al = 80;
            sz = a.Size;
        }

        Vector3 bv = new Vector3 { X = sz, Y = 0, Z = 0 };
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
        for (int i = 0; i < actors.Count; i++)
            actors[(i)].Clear();
    }
}

class Particle : Actor<Particle>
{
    public Vector3 Pos = new Vector3 { };
    public Vector3 Vel = new Vector3 { };
    public float Cnt = 0;
    public int R = 0;
    public int G = 0;
    public int B = 0;
    public int Er = 0;
    public int Eg = 0;
    public int Eb = 0;
    public Quaternion Dir = new Quaternion { };
    public float Size = 0;
    int storedId = 0;
    public void Clear()
    {
        {
            Pos.Z = 0;
            Pos.Y = Pos.Z;
            Pos.X = Pos.Y;
        }

        {
            Vel.Z = 0;
            Vel.Y = Vel.Z;
            Vel.X = Vel.Y;
        }

        Cnt = 0;
        {
            Eb = 0;
            Eg = Eb;
            Er = Eg;
            B = Er;
            G = B;
            R = G;
        }

        Dir = (Quaternion.Identity()).Copy();
        Size = 1.0f;
        storedId = -1;
    }

    public void Set(Vector3 p, Quaternion d, float s, int c, int r, int g, int b, int er, int eg, int eb, float sz)
    {
        Pos = (p).Copy();
        Dir = (d).Copy();
        Quaternion pd = (d * Quaternion.CreateFromYawPitchRoll(ParticlePool.Random.NextDouble() * 0.2f - 0.1f, ParticlePool.Random.NextDouble() * 0.2f - 0.1f, ParticlePool.Random.NextDouble() * 0.2f - 0.1f)).Copy();
        Vector3 speedVct = new Vector3 { X = 0, Y = 1, Z = 0 };
        Vel = (Vector3.TransformVector3Quaternion((speedVct).Copy(), (pd).Copy())).Copy();
        Vel *= s * (ParticlePool.Random.NextDouble() * 0.8f + 0.2f);
        Cnt = GameMath.integer((c * (ParticlePool.Random.NextDouble() * 1.0f + 0.5f)));
        R = r;
        G = g;
        B = b;
        Er = er;
        Eg = eg;
        Eb = eb;
        Size = sz;
    }

    public void SetFixed(Vector3 p, Quaternion d, float s, int c, int r, int g, int b, int er, int eg, int eb, float sz)
    {
        Pos = (p).Copy();
        Dir = (d).Copy();
        Vector3 speedVct = new Vector3 { X = 0, Y = 1, Z = 0 };
        Vel = (Vector3.TransformVector3Quaternion((speedVct).Copy(), (d).Copy())).Copy();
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

    public int GetId(){return storedId;}
public void SetId(int value){storedId=value;}

    public Particle Copy()
    {
        return new Particle
        {
            Pos = Pos.Copy(),
            Vel = Vel.Copy(),
            Cnt = Cnt,
            R = R,
            G = G,
            B = B,
            Er = Er,
            Eg = Eg,
            Eb = Eb,
            Dir = Dir.Copy(),
            Size = Size,
            storedId = storedId
        };
    }

    public Particle CopyActor()
    {
        return Copy();
    }
}
