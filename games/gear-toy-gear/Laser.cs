// Copyright 2009 Kenta Cho. Some rights reserved.

class LaserPool : IActorUpdater<Laser>, IActorDrawer<Laser>
{
    public ActorPool<Laser> pool = new ActorPool<Laser> { Capacity = 256 };
    Shape edgeShape = new Shape { };
    public void Init()
    {
        pool.shape = CubeShape.Create(0.33f, 0.33f, 1);
        edgeShape = CubeEdgeShape.Create(0.33f, 0.33f, 1);
    }

    public void AddVector3Vector3float(Vector3 p, Vector3 v, float length)
    {
        Laser a = new Laser { };
        a.Pos = p;
        a.Scale = length;
        a.Orientation = new Quaternion(-v.Y, v.X, 0, v.Z + v.Length());
        a.Orientation = a.Orientation.Normalize();
        a.Color = new Vector4(0.25f, 1, 0.5f, 0.75f);
        a.Ticks = 1;
        a.SingleStep = true;
        _ = pool.AddT(a);
    }

    public void AddVector3Vector3floatint(Vector3 p, Vector3 v, float length, int ticks)
    {
        Laser a = new Laser { };
        a.Pos = p;
        a.Scale = length;
        a.Orientation = new Quaternion(-v.Y, v.X, 0, v.Z + v.Length());
        a.Orientation = a.Orientation.Normalize();
        a.Color = new Vector4(0.5f, 1, 0.25f, 0.9f);
        a.Ticks = ticks;
        a.Vel = v;
        _ = pool.AddT(a);
    }

    public void AddPlayer(Vector3 p, Vector3 v, float length, int ticks)
    {
        Laser a = new Laser { };
        a.Pos = p;
        a.Scale = length;
        a.Orientation = new Quaternion(-v.Y, v.X, 0, v.Z + v.Length());
        a.Orientation = a.Orientation.Normalize();
        a.Color = new Vector4(0.6f, 0.3f, 0.9f, 0.7f);
        a.Ticks = ticks;
        a.Vel = v;
        _ = pool.AddT(a);
    }

    public bool UpdateT(Laser a)
    {
        if (a.SingleStep) return false;
        a.Pos += (a.Vel) * SimulationTime.Step;
        a.Vel *= SimulationTime.Decay(0.8f);
        a.Color = a.Color with { W = a.Color.W * SimulationTime.Decay(0.95f) };
        a.Ticks -= SimulationTime.Step;
        return a.Ticks > 0;
    }

    public void DrawT(Laser a)
    {
        Shape.AddInstance(a.Pos, a.Scale, a.Orientation, a.Color);
    }

    public void DrawEdge()
    {
        pool.DrawShape(this, edgeShape);
    }

    public void Clear()
    {
        pool.Clear();
    }

    public void Remove(int index)
    {
        pool.Remove(index);
    }

    public void Update()
    {
        pool.Update(this);
    }

    public void Draw()
    {
        pool.Draw(this);
    }
}

class Laser
{
    public Vector3 Pos = Vector3.Zero;
    public float Scale = 0;
    public Quaternion Orientation = new Quaternion(0, 0, 0, 0);
    public Vector4 Color = Vector4.Zero;
    public float Ticks = 0;
    public bool SingleStep = false;
    public Vector3 Vel = Vector3.Zero;
}
