// Copyright 2009 Kenta Cho. Some rights reserved.

class ShotPool
{
    // TODO(tcs): give pool a value
    ActorPool<Shot> pool;
    // TODO(tcs): give Actors a value
    public List<Shot> Actors;

    public int Count()
    {
        return pool.Count();
    }
    // TODO(tcs): give frame a value
    GtgFrame frame;
    // TODO(tcs): give field a value
    Field field;
    // TODO(tcs): give enemies a value
    EnemyPool enemies;
    // TODO(tcs): give middleEnemies a value
    MiddleEnemyPool middleEnemies;
    // TODO(tcs): give pillars a value
    PillarPool pillars;
    // TODO(tcs): give player a value
    Player player;
    // TODO(tcs): give particles a value
    ParticlePool particles;
    Quaternion rollQuaternion = new Quaternion { };
    public static ShotPool Make(int n, GtgFrame frame, Field field, EnemyPool enemies, MiddleEnemyPool middleEnemies, PillarPool pillars, Player player, ParticlePool particles)
    {
        var shotPool = new ShotPool { };
        shotPool.pool = ActorPool<Shot>.Make(n, () => new Shot { }, a => shotPool.UpdateT(a), a => shotPool.DrawT(a), i => shotPool.pool.Remove(i));
        shotPool.Actors = shotPool.pool.Actors;
        shotPool.frame = frame;
        shotPool.field = field;
        shotPool.enemies = enemies;
        shotPool.middleEnemies = middleEnemies;
        shotPool.pillars = pillars;
        shotPool.player = player;
        shotPool.particles = particles;
        shotPool.pool.shape = CubeShape.Create(frame, 1, 1, 3);
        shotPool.rollQuaternion = (Quaternion.CreateFromYawPitchRoll(0, 0, 0.05f)).Copy();
        return shotPool;
    }

    public void Add(Quaternion o)
    {
        Shot a = new Shot { };
        a.Pos = (player.Pos).Copy();
        Vector3 v = new Vector3 { X = 0, Y = 0, Z = -10 };
        a.Vel = (Vector3.TransformVector3Quaternion((v).Copy(), (o).Copy())).Copy();
        a.Scale = 2;
        a.Orientation = (o).Copy();
        a.Color.X = 0.6f;
        a.Color.Y = 0.3f;
        a.Color.Z = 0.9f;
        a.Color.W = 0.9f;
        _ = pool.AddT(a);
    }

    public bool UpdateT(Shot a)
    {
        a.Orientation *= GameMath.Rotation(rollQuaternion);
        a.Pos += (a.Vel) * SimulationTime.Step;
        if (a.Pos.X * a.Pos.X + a.Pos.Y * a.Pos.Y > Tube.Radius * Tube.Radius)
        {
            particles.AddintVector3Vector3floatfloatfloatfloatfloatfloat(4, (a.Pos).Copy(), (a.Vel).Copy(), 0.75f, 10, 1.0f, 0.5f, 1.0f, 0.8f);
            return false;
        }

        if (enemies.CheckHit((a.Pos).Copy()) || middleEnemies.CheckHit((a.Pos).Copy()) || pillars.CheckHit((a.Pos).Copy()))
        {
            Vector3 pv = (a.Vel).Copy();
            pv *= -1;
            particles.AddintVector3Vector3floatfloatfloatfloatfloatfloat(4, (a.Pos).Copy(), (pv).Copy(), 0.75f, 10, 1.0f, 0.5f, 1.0f, 0.8f);
            return false;
        }

        return (a.Pos.Z > Field.BackDepth);
    }

    public void DrawT(Shot a)
    {
        Shape.AddInstance((a.Pos).Copy(), a.Scale, (a.Orientation).Copy(), (a.Color).Copy());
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

class Shot : ActorCopy<Shot>
{
    public Vector3 Pos = new Vector3 { };
    public float Scale = 0;
    public Quaternion Orientation = new Quaternion { };
    public Vector4 Color = new Vector4 { };
    public Vector3 Vel = new Vector3 { };
    public Shot Copy()
    {
        return new Shot
        {
            Pos = Pos.Copy(),
            Scale = Scale,
            Orientation = Orientation.Copy(),
            Color = Color.Copy(),
            Vel = Vel.Copy()
        };
    }

    public Shot CopyActor()
    {
        return Copy();
    }
}
