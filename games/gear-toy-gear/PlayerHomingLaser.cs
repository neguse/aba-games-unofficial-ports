// Copyright 2009 Kenta Cho. Some rights reserved.

class PlayerHomingLaserPool
{
    // TODO(tcs): give pool a value
    ActorPool<PlayerHomingLaser> pool;
    // TODO(tcs): give Actors a value
    public List<PlayerHomingLaser> Actors;

    public int Count()
    {
        return pool.Count();
    }
    // TODO(tcs): give frame a value
    GtgFrame frame;
    // TODO(tcs): give field a value
    Field field;
    // TODO(tcs): give lasers a value
    LaserPool lasers;
    // TODO(tcs): give player a value
    Player player;
    // TODO(tcs): give enemies a value
    EnemyPool enemies;
    // TODO(tcs): give middleEnemies a value
    MiddleEnemyPool middleEnemies;
    // TODO(tcs): give particles a value
    ParticlePool particles;
    public static PlayerHomingLaserPool Make(int n, GtgFrame frame, Field field, LaserPool lasers, Player player, EnemyPool enemies, MiddleEnemyPool middleEnemies, ParticlePool particles)
    {
        var playerHomingLaserPool = new PlayerHomingLaserPool { };
        // TODO(tcs): a lambda is one expression: a loop, or data that is given back
        playerHomingLaserPool.pool = ActorPool<PlayerHomingLaser>.Make(n, () => new PlayerHomingLaser { }, a => true, a => { }, i => playerHomingLaserPool.pool.Remove(i));
        playerHomingLaserPool.Actors = playerHomingLaserPool.pool.Actors;
        playerHomingLaserPool.frame = frame;
        playerHomingLaserPool.field = field;
        playerHomingLaserPool.lasers = lasers;
        playerHomingLaserPool.player = player;
        playerHomingLaserPool.enemies = enemies;
        playerHomingLaserPool.middleEnemies = middleEnemies;
        playerHomingLaserPool.particles = particles;
        return playerHomingLaserPool;
    }

    public void Add(bool isMiddleEnemy, int index, float speed, float angle)
    {
        PlayerHomingLaser a = new PlayerHomingLaser { };
        a.Pos = (player.Pos).Copy();
        a.Vel.X = Math.Sin(angle) * speed / 2;
        a.Vel.Y = Math.Cos(angle) * speed / 2;
        a.Vel.Z = 0;
        a.IsAimingMiddleEnemy = isMiddleEnemy;
        a.EnemyIndex = index;
        a.Speed = speed;
        _ = pool.AddT(a);
    }

    public void Update()
    {
        int ri = 0;
        int ac = pool.Count();
        int i = 0;
        while (i < pool.Count())
        {
            if (Actors[(i)].IsRemoved)
            {
                pool.Remove(i);
                i--;
            }
            i++;
            ri++;
        }

        for (int i = 0; i < pool.Count(); i++)
        {
            if (!Actors[(i)].IsRemoved)
                UpdatePlayerHomingLaserint(Actors[(i)], i);
        }
    }

    public void UpdatePlayerHomingLaserint(PlayerHomingLaser a, int index)
    {
        a.Pos += (a.Vel) * SimulationTime.Step;
        a.Vel.Z += (-a.Speed - a.Vel.Z) * SimulationTime.Blend(0.05f);
        Vector3 ep = new Vector3 { };
        if (a.IsAimingMiddleEnemy)
            ep = (middleEnemies.Get(a.EnemyIndex).Pos).Copy();
        else
            ep = (enemies.Get(a.EnemyIndex).Pos).Copy();
        float tt = (ep.Z - a.Pos.Z) / a.Vel.Z;
        if (tt < 1)
            tt = 1;
        else if (tt > 100)
            tt = 100;
        float tx = a.Pos.X + a.Vel.X * tt;
        float ty = a.Pos.Y + a.Vel.Y * tt;
        a.Vel.X += ((ep.X - a.Pos.X) * (0.2f / tt)) * SimulationTime.Step;
        a.Vel.Y += ((ep.Y - a.Pos.Y) * (0.2f / tt)) * SimulationTime.Step;
        a.Pos.X += (ep.X - a.Pos.X) * SimulationTime.Blend(1.0f / tt);
        a.Pos.Y += (ep.Y - a.Pos.Y) * SimulationTime.Blend(1.0f / tt);
        if (SimulationTime.Emit) lasers.AddPlayer((a.Pos).Copy(), (a.Vel).Copy(), a.Vel.Length() * 0.8f, 40);
        if (a.Pos.Z <= ep.Z)
        {
            if (a.IsAimingMiddleEnemy)
                _ = middleEnemies.Hit(a.EnemyIndex);
            else
                enemies.Hit(a.EnemyIndex);
            particles.AddintVector3Vector3floatfloatfloatfloatfloatfloat(25, (a.Pos).Copy(), (a.Vel).Copy(), 0.3f, 15, 1, 0.2f, 0.4f, 0.7f);
        }
    }

    public void OnEnemyRemoved(bool isMiddleEnemy, int index)
    {
        for (int i = 0; i < pool.Count(); i++)
        {
            if (Actors[(i)].IsAimingMiddleEnemy == isMiddleEnemy)
            {
                if (Actors[(i)].EnemyIndex == index)
                    Actors[(i)].IsRemoved = true;
                else if (Actors[(i)].EnemyIndex > index)
                    Actors[(i)].EnemyIndex--;
            }
        }
    }

    public void Clear()
    {
        pool.Clear();
    }
}

class PlayerHomingLaser : ActorCopy<PlayerHomingLaser>
{
    public Vector3 Pos = new Vector3 { };
    public Vector4 Color = new Vector4 { };
    public Vector3 Vel = new Vector3 { };
    public bool IsAimingMiddleEnemy = false;
    public int EnemyIndex = 0;
    public float Speed = 0;
    public bool IsRemoved = false;
    public PlayerHomingLaser Copy()
    {
        return new PlayerHomingLaser
        {
            Pos = Pos.Copy(),
            Color = Color.Copy(),
            Vel = Vel.Copy(),
            IsAimingMiddleEnemy = IsAimingMiddleEnemy,
            EnemyIndex = EnemyIndex,
            Speed = Speed,
            IsRemoved = IsRemoved
        };
    }

    public PlayerHomingLaser CopyActor()
    {
        return Copy();
    }
}
