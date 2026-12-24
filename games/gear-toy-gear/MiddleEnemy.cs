// Copyright 2009 Kenta Cho. Some rights reserved.

class MiddleEnemyPool : IActorUpdater<MiddleEnemy>, IActorDrawer<MiddleEnemy>
{
    Random random = new Random { };
    public ActorPool<MiddleEnemy> pool = new ActorPool<MiddleEnemy> { Capacity = 8 };
    Shape edgeShape = new Shape { };
    Quaternion rollQuaternion = new Quaternion(0, 0, 0, 0);
    public void Init()
    {
        pool.shape = GearShape.Create(1, 0.25f, 0.75f, new Color32(250, 100, 50, 200), new Color32(0, 0, 0, 200), true);
        edgeShape = GearEdgeShape.Create(1, 0.5f, 0.5f, 0.3f);
        rollQuaternion = Quaternion.CreateFromYawPitchRoll(0, 0, 0.2f);
    }

    public void SetRandomSeed(int seed)
    {
        random.SetSeed(seed);
    }

    public void Add(float radius, float angle, float angleRate, MiddleEnemyWeaponType weaponType, float fireInterval)
    {
        MiddleEnemy a = new MiddleEnemy { };
        a.Pos = new Vector3(Math.Sin(angle) * radius, Math.Cos(angle) * radius, Field.BackDepth);
        a.BasePos = a.Pos;
        a.Scale = 10;
        a.Orientation = Quaternion.Identity;
        a.Color = new Vector4(1, 0.25f, weaponType == MiddleEnemyWeaponType.Laser ? 0.75f : 0.25f, 0);
        a.Ticks = 0;
        a.TurretCount = 0;
        a.Shield = 10;
        a.Weapon = weaponType;
        a.Radius = radius;
        a.Angle = angle;
        a.AngleRate = angleRate;
        if (weaponType == MiddleEnemyWeaponType.HomingLaser)
            fireInterval *= 2;
        a.FireTicks = fireInterval;
        a.FireInterval = a.FireTicks;
        a.HasTargetZ = false;
        _ = pool.AddT(a);
    }

    public void AddBoss(float radius, float angle, float angleRate, MiddleEnemyWeaponType weaponType, float fireInterval, float targetZ, float fireTicksRatio)
    {
        MiddleEnemy a = new MiddleEnemy { };
        a.Pos = new Vector3(Math.Sin(angle) * radius, Math.Cos(angle) * radius, Field.FrontDepth);
        a.BasePos = a.Pos;
        a.Scale = 15;
        a.Orientation = Quaternion.Identity;
        a.Color = new Vector4(1, 0.5f, weaponType == MiddleEnemyWeaponType.Laser ? 0.3f : 0.1f, 0);
        a.Ticks = 0;
        a.TurretCount = 0;
        a.Shield = 20;
        a.Weapon = weaponType;
        a.Radius = radius;
        a.Angle = angle;
        a.AngleRate = angleRate;
        if (weaponType == MiddleEnemyWeaponType.HomingLaser)
            fireInterval *= 2;
        a.FireInterval = fireInterval;
        a.FireTicks = fireInterval * fireTicksRatio;
        a.HasTargetZ = true;
        a.TargetZ = targetZ;
        a.IsFireInvervalAffectedWithCount = true;
        _ = pool.AddT(a);
    }

    public bool UpdateT(MiddleEnemy a)
    {
        var player = Game.frame.actors.player;
        var turrets = Game.frame.actors.turrets;
        var homingLasers = Game.frame.actors.homingLasers;
        if (a.AngleRate != 0)
        {
            a.Orientation *= GameMath.Rotation(rollQuaternion);
            a.Angle += (a.AngleRate * Stage.GameSpeedSqrt) * SimulationTime.Step;
            a.BasePos = a.BasePos with { X = Math.Sin(a.Angle) * a.Radius, Y = Math.Cos(a.Angle) * a.Radius };
        }

        if (!a.HasTargetZ)
        {
            a.BasePos = a.BasePos with { Z = a.BasePos.Z + (Stage.GameSpeedSqrt * 0.5f) * SimulationTime.Step };
        }
        else
        {
            a.BasePos = a.BasePos with { Z = a.BasePos.Z + (a.TargetZ + Math.Sin(a.Ticks * 0.1f) * 50.0f - a.BasePos.Z) * SimulationTime.Blend(0.02f) };
        }

        a.Ticks += SimulationTime.Step;
        a.Pos = a.BasePos + a.ShakeOffset;
        a.ShakeOffset *= SimulationTime.Decay(0.9f);
        if (a.Pos.Z < Field.FireBoundaryDepth * 2 && a.TurretCount < MiddleEnemy.TurretMaxCount)
            a.FireTicks -= Stage.GameSpeed * SimulationTime.Step;
        if (a.FireTicks <= 0)
        {
            Vector3 tp = new Vector3(a.BasePos.X, a.BasePos.Y, 0);
            tp = tp.Normalize();
            if (a.Weapon == MiddleEnemyWeaponType.HomingLaser)
            {
                tp = -tp * Tube.Radius;
                homingLasers.Add(a.Pos, tp, 5.0f);
            }
            else
            {
                tp = -tp * (Tube.Radius * 10.0f);
                Vector3 tv = player.Pos;
                tv = tv with { Z = 0 };
                tv -= tp;
                tv = tv.Normalize();
                int ti = turrets.Add(tp, tv, (a.Weapon == MiddleEnemyWeaponType.Laser));
                if (ti >= 0)
                {
                    a.TurretIndexes[a.TurretCount] = ti;
                    a.TurretCount++;
                }
            }

            a.FireTicks = SimulationTime.Repeat(a.FireTicks, a.FireInterval * (a.IsFireInvervalAffectedWithCount ? pool.Count() : 1));
        }

        if (a.Weapon == MiddleEnemyWeaponType.Laser)
            for (int i = 0; i < a.TurretCount; i++)
                turrets.pool.Actors[a.TurretIndexes[i]].SourcePos = a.Pos;

        return (a.Pos.Z < Field.FrontDepth);
    }

    public bool CheckHit(Vector3 pos)
    {
        bool isHit = false;
        for (int i = 0; i < pool.Count(); i++)
        {
            if (Vector3.Distance(pool.Actors[i].Pos, pos) < pool.Actors[i].Scale * 1.5f)
            {
                isHit = true;
                if (Hit(i))
                    i--;
            }
        }

        return isHit;
    }

    public bool Hit(int i)
    {
        var gameState = Game.frame.actors.gameState;
        var particles = Game.frame.actors.particles;
        var sound = Game.frame.sound;
        pool.Actors[i].Shield--;
        if (pool.Actors[i].Shield <= 0)
        {
            particles.AddintVector3floatfloatfloatfloatfloatfloatfloat(40, pool.Actors[i].Pos, 2, 20, pool.Actors[i].Scale * 4, 1, 0.8f, 0.2f, 0.8f);
            particles.AddintVector3floatfloatfloatfloatfloatfloatfloat(160, pool.Actors[i].Pos, 20, 30, pool.Actors[i].Scale * 3, 1, 0.8f, 0.2f, 0.6f);
            gameState.AddScoreintVector3float(1000, pool.Actors[i].Pos, 10);
            sound.PlaySe3D("MiddleEnemyDestroyed", pool.Actors[i].Pos);
            Remove(i);
            return true;
        }
        else
        {
            particles.AddintVector3Vector3floatfloatfloatfloatfloatfloat(5, pool.Actors[i].Pos, new Vector3(0, 0, 10), 0.75f, pool.Actors[i].Scale, 1, 1, 0, 0.5f);
            pool.Actors[i].ShakeOffset = pool.Actors[i].ShakeOffset with { X = random.NextDouble() * 5 - 2.5f, Y = random.NextDouble() * 5 - 2.5f };
            return false;
        }
    }

    public int GetNearest(float x, float y, float distance)
    {
        int ri = -1;
        float md = distance;
        for (int i = 0; i < pool.Count(); i++)
        {
            var a = pool.Actors[i];
            float d = Math.Abs(a.Pos.X - x) + Math.Abs(a.Pos.Y - y);
            if (d < md && a.Pos.Z < 0)
            {
                ri = i;
                md = d;
            }
        }
        return ri;
    }

    public void FinishBossStage()
    {
        for (int i = 0; i < pool.Count(); i++)
        {
            pool.Actors[i].TargetZ = Field.FrontDepth * 5;
        }
    }

    public void DrawT(MiddleEnemy a)
    {
        Shape.AddInstance(a.Pos, a.Scale, a.Orientation, a.Color);
    }

    public void DrawEdge()
    {
        pool.DrawShape(this, edgeShape);
    }

    public void Remove(int ri)
    {
        var turrets = Game.frame.actors.turrets;
        var playerHomingLasers = Game.frame.actors.playerHomingLasers;
        while (pool.Actors[ri].TurretCount > 0)
        {
            turrets.Remove(pool.Actors[ri].TurretIndexes[0]);
        }

        playerHomingLasers.OnEnemyRemoved(true, ri);
        pool.Remove(ri);
    }

    public void OnTurretRemovedint(int rti)
    {
        for (int i = 0; i < pool.Count(); i++)
            OnTurretRemovedMiddleEnemyint(pool.Actors[i], rti);
    }

    void OnTurretRemovedMiddleEnemyint(MiddleEnemy a, int rti)
    {
        {
            List<int> tip = a.TurretIndexes;
            for (int i = 0; i < a.TurretCount; i++)
            {
                int ti = tip[i];
                if (ti > rti)
                {
                    tip[i]--;
                }
                else if (ti == rti)
                {
                    a.TurretCount--;
                    tip[i] = tip[a.TurretCount];
                    i--;
                }
            }
        }
    }

    public void Clear()
    {
        pool.Clear();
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

    public MiddleEnemy Get(int i)
    {
        return pool.Get(i);
    }
}

class MiddleEnemy
{
    public const int TurretMaxCount = 8;
    public Vector3 Pos = Vector3.Zero;
    public float Scale = 0;
    public Quaternion Orientation = new Quaternion(0, 0, 0, 0);
    public Vector4 Color = Vector4.Zero;
    public float Ticks = 0;
    public List<int> TurretIndexes = Lists.Repeat(0, TurretMaxCount);
    public int TurretCount = 0;
    public int Shield = 0;
    public MiddleEnemyWeaponType Weapon = MiddleEnemyWeaponType.Laser;
    public Quaternion Roll = new Quaternion(0, 0, 0, 0);
    public float Radius = 0;
    public float Angle = 0;
    public float AngleRate = 0;
    public float FireInterval = 0;
    public float FireTicks = 0;
    public bool HasTargetZ = false;
    public float TargetZ = 0;
    public float VelZ = 0;
    public Vector3 BasePos = Vector3.Zero;
    public Vector3 ShakeOffset = Vector3.Zero;
    public bool IsFireInvervalAffectedWithCount = false;
}

enum MiddleEnemyWeaponType
{
    Laser,
    HomingLaser
}

static class MiddleEnemyWeaponTypeNumbers
{
    public static MiddleEnemyWeaponType Of(int number) => number switch
    {
        0 => MiddleEnemyWeaponType.Laser,
        1 => MiddleEnemyWeaponType.HomingLaser,
        _ => throw new Exception($"no MiddleEnemyWeaponType has the number {number}"),
    };
}
