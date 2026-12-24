// Copyright 2009 Kenta Cho. Some rights reserved.

class PlayerHomingLaserPool
{
    public ActorPool<PlayerHomingLaser> pool = new ActorPool<PlayerHomingLaser> { Capacity = 32 };

    public int Count()
    {
        return pool.Count();
    }

    public void Add(bool isMiddleEnemy, int index, float speed, float angle)
    {
        var player = Game.frame.actors.player;
        PlayerHomingLaser a = new PlayerHomingLaser { };
        a.Pos = player.Pos;
        a.Vel = new Vector3(Math.Sin(angle) * speed / 2, Math.Cos(angle) * speed / 2, 0);
        a.IsAimingMiddleEnemy = isMiddleEnemy;
        a.EnemyIndex = index;
        a.Speed = speed;
        _ = pool.AddT(a);
    }

    public void Update()
    {
        int at = 0;
        while (at < pool.Count())
        {
            if (pool.Actors[at].IsRemoved)
                pool.Remove(at);
            else
                at++;
        }

        for (int i = 0; i < pool.Count(); i++)
        {
            if (!pool.Actors[i].IsRemoved)
                UpdatePlayerHomingLaserint(pool.Actors[i], i);
        }
    }

    public void UpdatePlayerHomingLaserint(PlayerHomingLaser a, int index)
    {
        var enemies = Game.frame.actors.enemies;
        var middleEnemies = Game.frame.actors.middleEnemies;
        var lasers = Game.frame.actors.playerLasers;
        var particles = Game.frame.actors.particles;
        a.Pos += (a.Vel) * SimulationTime.Step;
        a.Vel = a.Vel with { Z = a.Vel.Z + (-a.Speed - a.Vel.Z) * SimulationTime.Blend(0.05f) };
        Vector3 ep = Vector3.Zero;
        if (a.IsAimingMiddleEnemy)
            ep = middleEnemies.Get(a.EnemyIndex).Pos;
        else
            ep = enemies.Get(a.EnemyIndex).Pos;
        float tt = (ep.Z - a.Pos.Z) / a.Vel.Z;
        if (tt < 1)
            tt = 1;
        else if (tt > 100)
            tt = 100;
        float tx = a.Pos.X + a.Vel.X * tt;
        float ty = a.Pos.Y + a.Vel.Y * tt;
        a.Vel = a.Vel with { X = a.Vel.X + ((ep.X - a.Pos.X) * (0.2f / tt)) * SimulationTime.Step, Y = a.Vel.Y + ((ep.Y - a.Pos.Y) * (0.2f / tt)) * SimulationTime.Step };
        a.Pos = a.Pos with { X = a.Pos.X + (ep.X - a.Pos.X) * SimulationTime.Blend(1.0f / tt), Y = a.Pos.Y + (ep.Y - a.Pos.Y) * SimulationTime.Blend(1.0f / tt) };
        if (SimulationTime.Emit) lasers.AddPlayer(a.Pos, a.Vel, a.Vel.Length() * 0.8f, 40);
        if (a.Pos.Z <= ep.Z)
        {
            if (a.IsAimingMiddleEnemy)
                _ = middleEnemies.Hit(a.EnemyIndex);
            else
                enemies.Hit(a.EnemyIndex);
            particles.AddintVector3Vector3floatfloatfloatfloatfloatfloat(25, a.Pos, a.Vel, 0.3f, 15, 1, 0.2f, 0.4f, 0.7f);
        }
    }

    public void OnEnemyRemoved(bool isMiddleEnemy, int index)
    {
        for (int i = 0; i < pool.Count(); i++)
        {
            if (pool.Actors[i].IsAimingMiddleEnemy == isMiddleEnemy)
            {
                if (pool.Actors[i].EnemyIndex == index)
                    pool.Actors[i].IsRemoved = true;
                else if (pool.Actors[i].EnemyIndex > index)
                    pool.Actors[i].EnemyIndex--;
            }
        }
    }

    public void Clear()
    {
        pool.Clear();
    }
}

class PlayerHomingLaser
{
    public Vector3 Pos = Vector3.Zero;
    public Vector4 Color = Vector4.Zero;
    public Vector3 Vel = Vector3.Zero;
    public bool IsAimingMiddleEnemy = false;
    public int EnemyIndex = 0;
    public float Speed = 0;
    public bool IsRemoved = false;
}
