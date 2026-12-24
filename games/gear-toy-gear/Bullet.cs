// Copyright 2009 Kenta Cho. Some rights reserved.

class BulletPool
{
    // TODO(tcs): give pool a value
    ActorPool<Bullet> pool;
    // TODO(tcs): give Actors a value
    public List<Bullet> Actors;
    // TODO(tcs): give frame a value
    GtgFrame frame;
    // TODO(tcs): give field a value
    Field field;
    // TODO(tcs): give player a value
    Player player;
    // TODO(tcs): give pillars a value
    PillarPool pillars;
    // TODO(tcs): give particles a value
    ParticlePool particles;
    // TODO(tcs): give edgeShape a value
    Shape edgeShape;
    Quaternion rollQuaternion = new Quaternion { };
    public static BulletPool Make(int n, GtgFrame frame, Field field, Player player, PillarPool pillars, ParticlePool particles)
    {
        var bulletPool = new BulletPool { };
        bulletPool.pool = ActorPool<Bullet>.Make(n, () => new Bullet { }, a => bulletPool.UpdateT(a), a => bulletPool.DrawT(a), i => bulletPool.pool.Remove(i));
        bulletPool.Actors = bulletPool.pool.Actors;
        bulletPool.frame = frame;
        bulletPool.field = field;
        bulletPool.player = player;
        bulletPool.pillars = pillars;
        bulletPool.particles = particles;
        bulletPool.pool.shape = EllipseShape.Create(frame, 1, 0.6f);
        bulletPool.edgeShape = EllipseEdgeShape.Create(frame, 1, 0.6f, 0.8f, 16);
        bulletPool.rollQuaternion = (Quaternion.CreateFromYawPitchRoll(0, 0, 0.1f)).Copy();
        return bulletPool;
    }

    public void AddVector3Vector3float(Vector3 from, Vector3 to, float speed)
    {
        Bullet a = new Bullet { };
        a.Pos = (from).Copy();
        a.Vel = (to - from).Copy();
        a.Vel.Normalize();
        a.Vel *= speed;
        a.Scale = 8.0f;
        a.Orientation = (Quaternion.Identity()).Copy();
        a.Color.X = 0.5f;
        a.Color.Y = 1;
        a.Color.Z = 1;
        a.Color.W = 0.7f;
        _ = pool.AddT(a);
    }

    public void AddVector3float(Vector3 from, float speed)
    {
        Bullet a = new Bullet { };
        a.Pos = (from).Copy();
        a.Vel.Z = speed;
        a.Scale = 8.0f;
        a.Orientation = (Quaternion.Identity()).Copy();
        a.Color.X = 0.5f;
        a.Color.Y = 1;
        a.Color.Z = 1;
        a.Color.W = 0.7f;
        _ = pool.AddT(a);
    }

    public bool UpdateT(Bullet a)
    {
        a.Orientation *= GameMath.Rotation(rollQuaternion);
        a.Pos += (a.Vel * Stage.GameSpeed) * SimulationTime.Step;
        if (pillars.CheckHit((a.Pos).Copy()))
        {
            particles.AddintVector3Vector3floatfloatfloatfloatfloatfloat(16, (a.Pos).Copy(), (a.Vel).Copy(), 0.5f, 10, 0.4f, 1.0f, 0.8f, 0.6f);
            return false;
        }

        if (a.Pos.Z > -10 && Vector3.Distance((a.Pos).Copy(), (player.Pos).Copy()) < a.Scale * 0.5f)
        {
            player.Destroy();
            return false;
        }

        return (a.Pos.Z < Field.FrontDepth);
    }

    public void DrawT(Bullet a)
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

    public int Count()
    {
        return pool.Count();
    }
}

class Bullet : ActorCopy<Bullet>
{
    public Vector3 Pos = new Vector3 { };
    public float Scale = 0;
    public Quaternion Orientation = new Quaternion { };
    public Vector4 Color = new Vector4 { };
    public Vector3 Vel = new Vector3 { };
    public Bullet Copy()
    {
        return new Bullet
        {
            Pos = Pos.Copy(),
            Scale = Scale,
            Orientation = Orientation.Copy(),
            Color = Color.Copy(),
            Vel = Vel.Copy()
        };
    }

    public Bullet CopyActor()
    {
        return Copy();
    }
}
