// Copyright 2009 Kenta Cho. Some rights reserved.

class LaserPool
{
    // TODO(tcs): give pool a value
    ActorPool<Laser> pool;
    // TODO(tcs): give Actors a value
    public List<Laser> Actors;
    // TODO(tcs): give frame a value
    GtgFrame frame;
    // TODO(tcs): give field a value
    Field field;
    // TODO(tcs): give edgeShape a value
    Shape edgeShape;
    public static LaserPool Make(int n, GtgFrame frame, Field field)
    {
        var laserPool = new LaserPool { };
        laserPool.pool = ActorPool<Laser>.Make(n, () => new Laser { }, a => laserPool.UpdateT(a), a => laserPool.DrawT(a), i => laserPool.pool.Remove(i));
        laserPool.Actors = laserPool.pool.Actors;
        laserPool.frame = frame;
        laserPool.field = field;
        laserPool.pool.shape = CubeShape.Create(frame, 0.33f, 0.33f, 1);
        laserPool.edgeShape = CubeEdgeShape.Create(frame, 0.33f, 0.33f, 1);
        return laserPool;
    }

    public void AddVector3Vector3float(Vector3 p, Vector3 v, float length)
    {
        Laser a = new Laser { };
        a.Pos = (p).Copy();
        a.Scale = length;
        a.Orientation.X = -v.Y;
        a.Orientation.Y = v.X;
        a.Orientation.Z = 0;
        a.Orientation.W = v.Z + v.Length();
        a.Orientation.Normalize();
        a.Color.X = 0.25f;
        a.Color.Y = 1;
        a.Color.Z = 0.5f;
        a.Color.W = 0.75f;
        a.Ticks = 1;
        a.SingleStep = true;
        _ = pool.AddT(a);
    }

    public void AddVector3Vector3floatint(Vector3 p, Vector3 v, float length, int ticks)
    {
        Laser a = new Laser { };
        a.Pos = (p).Copy();
        a.Scale = length;
        a.Orientation.X = -v.Y;
        a.Orientation.Y = v.X;
        a.Orientation.Z = 0;
        a.Orientation.W = v.Z + v.Length();
        a.Orientation.Normalize();
        a.Color.X = 0.5f;
        a.Color.Y = 1;
        a.Color.Z = 0.25f;
        a.Color.W = 0.9f;
        a.Ticks = ticks;
        a.Vel = (v).Copy();
        _ = pool.AddT(a);
    }

    public void AddPlayer(Vector3 p, Vector3 v, float length, int ticks)
    {
        Laser a = new Laser { };
        a.Pos = (p).Copy();
        a.Scale = length;
        a.Orientation.X = -v.Y;
        a.Orientation.Y = v.X;
        a.Orientation.Z = 0;
        a.Orientation.W = v.Z + v.Length();
        a.Orientation.Normalize();
        a.Color.X = 0.6f;
        a.Color.Y = 0.3f;
        a.Color.Z = 0.9f;
        a.Color.W = 0.7f;
        a.Ticks = ticks;
        a.Vel = (v).Copy();
        _ = pool.AddT(a);
    }

    public bool UpdateT(Laser a)
    {
        if (a.SingleStep) return false;
        a.Pos += (a.Vel) * SimulationTime.Step;
        a.Vel *= SimulationTime.Decay(0.8f);
        a.Color.W *= SimulationTime.Decay(0.95f);
        a.Ticks -= SimulationTime.Step;
        return a.Ticks > 0;
    }

    public void DrawT(Laser a)
    {
        Shape.AddInstance((a.Pos).Copy(), a.Scale, (a.Orientation).Copy(), (a.Color).Copy());
    }

    public void DrawEdge()
    {
        pool.DrawShape(edgeShape);
    }

    public void Clear()
    {
        pool.Clear();
    }

    public void Update()
    {
        pool.Update();
    }

    public void Draw()
    {
        pool.Draw();
    }
}

class Laser : ActorCopy<Laser>
{
    public Vector3 Pos = new Vector3 { };
    public float Scale = 0;
    public Quaternion Orientation = new Quaternion { };
    public Vector4 Color = new Vector4 { };
    public float Ticks = 0;
    public bool SingleStep = false;
    public Vector3 Vel = new Vector3 { };
    public Laser Copy()
    {
        return new Laser
        {
            Pos = Pos.Copy(),
            Scale = Scale,
            Orientation = Orientation.Copy(),
            Color = Color.Copy(),
            Ticks = Ticks,
            SingleStep = SingleStep,
            Vel = Vel.Copy()
        };
    }

    public Laser CopyActor()
    {
        return Copy();
    }
}
