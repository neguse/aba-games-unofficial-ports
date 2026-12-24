// Copyright 2009 Kenta Cho. Some rights reserved.

class BulletPool : IActorUpdater<Bullet>, IActorDrawer<Bullet>
{
    public ActorPool<Bullet> pool = new ActorPool<Bullet> { Capacity = 128 };
    Shape edgeShape = new Shape { };
    Quaternion rollQuaternion = new Quaternion(0, 0, 0, 0);
    public void Init()
    {
        pool.shape = EllipseShape.Create(1, 0.6f);
        edgeShape = EllipseEdgeShape.Create(1, 0.6f, 0.8f, 16);
        rollQuaternion = Quaternion.CreateFromYawPitchRoll(0, 0, 0.1f);
    }

    public void AddVector3Vector3float(Vector3 from, Vector3 to, float speed)
    {
        Bullet a = new Bullet { };
        a.Pos = from;
        a.Vel = to - from;
        a.Vel = a.Vel.Normalize();
        a.Vel *= speed;
        a.Scale = 8.0f;
        a.Orientation = Quaternion.Identity;
        a.Color = new Vector4(0.5f, 1, 1, 0.7f);
        _ = pool.AddT(a);
    }

    public void AddVector3float(Vector3 from, float speed)
    {
        Bullet a = new Bullet { };
        a.Pos = from;
        a.Vel = a.Vel with { Z = speed };
        a.Scale = 8.0f;
        a.Orientation = Quaternion.Identity;
        a.Color = new Vector4(0.5f, 1, 1, 0.7f);
        _ = pool.AddT(a);
    }

    public bool UpdateT(Bullet a)
    {
        var player = Game.frame.actors.player;
        var pillars = Game.frame.actors.pillars;
        var particles = Game.frame.actors.particles;
        a.Orientation *= GameMath.Rotation(rollQuaternion);
        a.Pos += (a.Vel * Stage.GameSpeed) * SimulationTime.Step;
        if (pillars.CheckHit(a.Pos))
        {
            particles.AddintVector3Vector3floatfloatfloatfloatfloatfloat(16, a.Pos, a.Vel, 0.5f, 10, 0.4f, 1.0f, 0.8f, 0.6f);
            return false;
        }

        if (a.Pos.Z > -10 && Vector3.Distance(a.Pos, player.Pos) < a.Scale * 0.5f)
        {
            player.Destroy();
            return false;
        }

        return (a.Pos.Z < Field.FrontDepth);
    }

    public void DrawT(Bullet a)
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

    public int Count()
    {
        return pool.Count();
    }
}

class Bullet
{
    public Vector3 Pos = Vector3.Zero;
    public float Scale = 0;
    public Quaternion Orientation = new Quaternion(0, 0, 0, 0);
    public Vector4 Color = Vector4.Zero;
    public Vector3 Vel = Vector3.Zero;
}
