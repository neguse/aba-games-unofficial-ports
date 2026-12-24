// Copyright 2009 Kenta Cho. Some rights reserved.

class ShotPool : IActorUpdater<Shot>, IActorDrawer<Shot>
{
    public ActorPool<Shot> pool = new ActorPool<Shot> { Capacity = 128 };

    public int Count()
    {
        return pool.Count();
    }
    Quaternion rollQuaternion = new Quaternion(0, 0, 0, 0);
    public void Init()
    {
        pool.shape = CubeShape.Create(1, 1, 3);
        rollQuaternion = Quaternion.CreateFromYawPitchRoll(0, 0, 0.05f);
    }

    public void Add(Quaternion o)
    {
        var player = Game.frame.actors.player;
        Shot a = new Shot { };
        a.Pos = player.Pos;
        Vector3 v = new Vector3(0, 0, -10);
        a.Vel = Vector3.TransformVector3Quaternion(v, o);
        a.Scale = 2;
        a.Orientation = o;
        a.Color = new Vector4(0.6f, 0.3f, 0.9f, 0.9f);
        _ = pool.AddT(a);
    }

    public bool UpdateT(Shot a)
    {
        var enemies = Game.frame.actors.enemies;
        var middleEnemies = Game.frame.actors.middleEnemies;
        var pillars = Game.frame.actors.pillars;
        var particles = Game.frame.actors.particles;
        a.Orientation *= GameMath.Rotation(rollQuaternion);
        a.Pos += (a.Vel) * SimulationTime.Step;
        if (a.Pos.X * a.Pos.X + a.Pos.Y * a.Pos.Y > Tube.Radius * Tube.Radius)
        {
            particles.AddintVector3Vector3floatfloatfloatfloatfloatfloat(4, a.Pos, a.Vel, 0.75f, 10, 1.0f, 0.5f, 1.0f, 0.8f);
            return false;
        }

        if (enemies.CheckHit(a.Pos) || middleEnemies.CheckHit(a.Pos) || pillars.CheckHit(a.Pos))
        {
            Vector3 pv = a.Vel;
            pv *= -1;
            particles.AddintVector3Vector3floatfloatfloatfloatfloatfloat(4, a.Pos, pv, 0.75f, 10, 1.0f, 0.5f, 1.0f, 0.8f);
            return false;
        }

        return (a.Pos.Z > Field.BackDepth);
    }

    public void DrawT(Shot a)
    {
        Shape.AddInstance(a.Pos, a.Scale, a.Orientation, a.Color);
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

class Shot
{
    public Vector3 Pos = Vector3.Zero;
    public float Scale = 0;
    public Quaternion Orientation = new Quaternion(0, 0, 0, 0);
    public Vector4 Color = Vector4.Zero;
    public Vector3 Vel = Vector3.Zero;
}
