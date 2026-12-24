// Copyright 2009 Kenta Cho. Some rights reserved.

class MiddleEnemyPool
{
    // TODO(tcs): give pool a value
    ActorPool<MiddleEnemy> pool;
    // TODO(tcs): give Actors a value
    public List<MiddleEnemy> Actors;
    // TODO(tcs): give random a value
    Random random;
    // TODO(tcs): give frame a value
    GtgFrame frame;
    // TODO(tcs): give gameState a value
    GameState gameState;
    // TODO(tcs): give field a value
    Field field;
    // TODO(tcs): give bullets a value
    BulletPool bullets;
    // TODO(tcs): give turrets a value
    TurretPool turrets;
    // TODO(tcs): give homingLasers a value
    HomingLaserPool homingLasers;
    // TODO(tcs): give player a value
    Player player;
    // TODO(tcs): give particles a value
    ParticlePool particles;
    // TODO(tcs): give sound a value
    Sound sound;
    // TODO(tcs): give playerHomingLasers a value
    PlayerHomingLaserPool playerHomingLasers;
    // TODO(tcs): give edgeShape a value
    Shape edgeShape;
    Quaternion rollQuaternion = new Quaternion { };
    public static MiddleEnemyPool Make(int n, GtgFrame frame, GameState gameState, Field field, TurretPool turrets, HomingLaserPool homingLasers, BulletPool bullets, Player player, ParticlePool particles, Sound sound)
    {
        var middleEnemyPool = new MiddleEnemyPool { };
        middleEnemyPool.pool = ActorPool<MiddleEnemy>.Make(n, () => new MiddleEnemy { }, a => middleEnemyPool.UpdateT(a), a => middleEnemyPool.DrawT(a), i => middleEnemyPool.Remove(i));
        middleEnemyPool.Actors = middleEnemyPool.pool.Actors;
        middleEnemyPool.frame = frame;
        middleEnemyPool.gameState = gameState;
        middleEnemyPool.field = field;
        middleEnemyPool.bullets = bullets;
        middleEnemyPool.turrets = turrets;
        middleEnemyPool.homingLasers = homingLasers;
        middleEnemyPool.player = player;
        middleEnemyPool.particles = particles;
        middleEnemyPool.sound = sound;
        middleEnemyPool.pool.shape = GearShape.Create(frame, 1, 0.25f, 0.75f, new Color { R = 250, G = 100, B = 50, A = 200 }, new Color
        {
            R = 0,
            G = 0,
            B = 0,
            A = 200,
        }, true);
        middleEnemyPool.edgeShape = GearEdgeShape.Create(frame, 1, 0.5f, 0.5f, 0.3f);
        middleEnemyPool.rollQuaternion = (Quaternion.CreateFromYawPitchRoll(0, 0, 0.2f)).Copy();
        return middleEnemyPool;
    }

    public void SetParams(PlayerHomingLaserPool playerHomingLasers)
    {
        this.playerHomingLasers = playerHomingLasers;
    }

    public void SetRandomSeed(int seed)
    {
        random = Random.Make(seed);
    }

    public void Add(float radius, float angle, float angleRate, MiddleEnemyWeaponType weaponType, float fireInterval)
    {
        MiddleEnemy a = new MiddleEnemy { };
        {
            a.Pos.X = Math.Sin(angle) * radius;
            a.BasePos.X = a.Pos.X;
        }

        {
            a.Pos.Y = Math.Cos(angle) * radius;
            a.BasePos.Y = a.Pos.Y;
        }

        {
            a.Pos.Z = Field.BackDepth;
            a.BasePos.Z = a.Pos.Z;
        }

        a.Scale = 10;
        a.Orientation = (Quaternion.Identity()).Copy();
        a.Color.X = 1;
        a.Color.Y = 0.25f;
        if (weaponType == MiddleEnemyWeaponType.Laser)
            a.Color.Z = 0.75f;
        else
            a.Color.Z = 0.25f;
        a.Color.W = 0;
        a.Ticks = 0;
        a.TurretCount = 0;
        a.Shield = 10;
        a.Weapon = weaponType;
        a.Radius = radius;
        a.Angle = angle;
        a.AngleRate = angleRate;
        if (weaponType == MiddleEnemyWeaponType.HomingLaser)
            fireInterval *= 2;
        {
            a.FireTicks = fireInterval;
            a.FireInterval = a.FireTicks;
        }

        a.HasTargetZ = false;
        _ = pool.AddT(a);
    }

    public void AddBoss(float radius, float angle, float angleRate, MiddleEnemyWeaponType weaponType, float fireInterval, float targetZ, float fireTicksRatio)
    {
        MiddleEnemy a = new MiddleEnemy { };
        {
            a.Pos.X = Math.Sin(angle) * radius;
            a.BasePos.X = a.Pos.X;
        }

        {
            a.Pos.Y = Math.Cos(angle) * radius;
            a.BasePos.Y = a.Pos.Y;
        }

        {
            a.Pos.Z = Field.FrontDepth;
            a.BasePos.Z = a.Pos.Z;
        }

        a.Scale = 15;
        a.Orientation = (Quaternion.Identity()).Copy();
        a.Color.X = 1;
        a.Color.Y = 0.5f;
        if (weaponType == MiddleEnemyWeaponType.Laser)
            a.Color.Z = 0.3f;
        else
            a.Color.Z = 0.1f;
        a.Color.W = 0;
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
        if (a.AngleRate != 0)
        {
            a.Orientation *= GameMath.Rotation(rollQuaternion);
            a.Angle += (a.AngleRate * Stage.GameSpeedSqrt) * SimulationTime.Step;
            a.BasePos.X = Math.Sin(a.Angle) * a.Radius;
            a.BasePos.Y = Math.Cos(a.Angle) * a.Radius;
        }

        if (!a.HasTargetZ)
        {
            a.BasePos.Z += (Stage.GameSpeedSqrt * 0.5f) * SimulationTime.Step;
        }
        else
        {
            a.BasePos.Z += (a.TargetZ + Math.Sin(a.Ticks * 0.1f) * 50.0f - a.BasePos.Z) * SimulationTime.Blend(0.02f);
        }

        a.Ticks += SimulationTime.Step;
        a.Pos = (a.BasePos + a.ShakeOffset).Copy();
        a.ShakeOffset *= SimulationTime.Decay(0.9f);
        if (a.Pos.Z < Field.FireBoundaryDepth * 2 && a.TurretCount < MiddleEnemy.TurretMaxCount)
            a.FireTicks -= Stage.GameSpeed * SimulationTime.Step;
        if (a.FireTicks <= 0)
        {
            Vector3 tp = new Vector3 { X = a.BasePos.X, Y = a.BasePos.Y, Z = 0 };
            tp.Normalize();
            if (a.Weapon == MiddleEnemyWeaponType.HomingLaser)
            {
                tp = (-tp * Tube.Radius).Copy();
                homingLasers.Add((a.Pos).Copy(), (tp).Copy(), 5.0f);
            }
            else
            {
                tp = (-tp * (Tube.Radius * 10.0f)).Copy();
                Vector3 tv = (player.Pos).Copy();
                tv.Z = 0;
                tv -= tp;
                tv.Normalize();
                int ti = turrets.Add((tp).Copy(), (tv).Copy(), (a.Weapon == MiddleEnemyWeaponType.Laser));
                if (ti >= 0)
                {
                    {
                        List<int> tip = a.TurretIndexes;
                        tip[(a.TurretCount)] = ti;
                    }

                    a.TurretCount++;
                }
            }

            a.FireTicks = SimulationTime.Repeat(a.FireTicks, a.FireInterval * (a.IsFireInvervalAffectedWithCount ? pool.Count() : 1));
        }

        switch (a.Weapon)
        {
            case MiddleEnemyWeaponType.Laser:
                for (int i = 0; i < a.TurretCount; i++)
                {
                    {
                        List<int> tip = a.TurretIndexes;
                        turrets.Actors[(tip[(i)])].SourcePos = (a.Pos).Copy();
                    }
                }

                break;
        }

        return (a.Pos.Z < Field.FrontDepth);
    }

    public bool CheckHit(Vector3 pos)
    {
        bool isHit = false;
        for (int i = 0; i < pool.Count(); i++)
        {
            if (Vector3.Distance((Actors[(i)].Pos).Copy(), (pos).Copy()) < Actors[(i)].Scale * 1.5f)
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
        Actors[(i)].Shield--;
        if (Actors[(i)].Shield <= 0)
        {
            particles.AddintVector3floatfloatfloatfloatfloatfloatfloat(40, (Actors[(i)].Pos).Copy(), 2, 20, Actors[(i)].Scale * 4, 1, 0.8f, 0.2f, 0.8f);
            particles.AddintVector3floatfloatfloatfloatfloatfloatfloat(160, (Actors[(i)].Pos).Copy(), 20, 30, Actors[(i)].Scale * 3, 1, 0.8f, 0.2f, 0.6f);
            gameState.AddScoreintVector3float(1000, (Actors[(i)].Pos).Copy(), 10);
            sound.PlaySe3D("MiddleEnemyDestroyed", (Actors[(i)].Pos).Copy());
            Remove(i);
            return true;
        }
        else
        {
            particles.AddintVector3Vector3floatfloatfloatfloatfloatfloat(5, (Actors[(i)].Pos).Copy(), new Vector3
            {
                X = 0,
                Y = 0,
                Z = 10,
            }, 0.75f, Actors[(i)].Scale, 1, 1, 0, 0.5f);
            Actors[(i)].ShakeOffset.X = random.NextDouble() * 5 - 2.5f;
            Actors[(i)].ShakeOffset.Y = random.NextDouble() * 5 - 2.5f;
            return false;
        }
    }

    public int GetNearest(float x, float y, float distance)
    {
        int ri = -1;
        int i = 0;
        float md = distance;
        // TODO(tcs): a lambda is one expression: a loop, or data that is given back
        pool.ForEach((MiddleEnemy a) =>
        {
            float d = Math.Abs(a.Pos.X - x) + Math.Abs(a.Pos.Y - y);
            if (d < md && a.Pos.Z < 0)
            {
                ri = i;
                md = d;
            }

            i++;
        });
        return ri;
    }

    public void FinishBossStage()
    {
        for (int i = 0; i < pool.Count(); i++)
        {
            Actors[(i)].TargetZ = Field.FrontDepth * 5;
        }
    }

    public void DrawT(MiddleEnemy a)
    {
        Shape.AddInstance((a.Pos).Copy(), a.Scale, (a.Orientation).Copy(), (a.Color).Copy());
    }

    public void DrawEdge()
    {
        pool.DrawShape(edgeShape);
    }

    public void Remove(int ri)
    {
        while (Actors[(ri)].TurretCount > 0)
        {
            {
                List<int> tip = Actors[(ri)].TurretIndexes;
                turrets.Remove(tip[(0)]);
            }
        }

        playerHomingLasers.OnEnemyRemoved(true, ri);
        pool.Remove(ri);
    }

    public void OnTurretRemovedint(int rti)
    {
        // TODO(tcs): a lambda is one expression: a loop, or data that is given back
        pool.ForEach((MiddleEnemy a) =>
        {
            OnTurretRemovedMiddleEnemyint(a, rti);
        });
    }

    void OnTurretRemovedMiddleEnemyint(MiddleEnemy a, int rti)
    {
        {
            List<int> tip = a.TurretIndexes;
            for (int i = 0; i < a.TurretCount; i++)
            {
                int ti = tip[(i)];
                if (ti > rti)
                {
                    tip[(i)]--;
                }
                else if (ti == rti)
                {
                    a.TurretCount--;
                    tip[(i)] = tip[(a.TurretCount)];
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

    public MiddleEnemy Get(int i)
    {
        return pool.Get(i);
    }
}

class MiddleEnemy : ActorCopy<MiddleEnemy>
{
    public const int TurretMaxCount = 8;
    public Vector3 Pos = new Vector3 { };
    public float Scale = 0;
    public Quaternion Orientation = new Quaternion { };
    public Vector4 Color = new Vector4 { };
    public float Ticks = 0;
    public List<int> TurretIndexes = GtgArrays.Make(TurretMaxCount, () => 0);
    public int TurretCount = 0;
    public int Shield = 0;
    public MiddleEnemyWeaponType Weapon = MiddleEnemyWeaponType.Laser;
    public Quaternion Roll = new Quaternion { };
    public float Radius = 0;
    public float Angle = 0;
    public float AngleRate = 0;
    public float FireInterval = 0;
    public float FireTicks = 0;
    public bool HasTargetZ = false;
    public float TargetZ = 0;
    public float VelZ = 0;
    public Vector3 BasePos = new Vector3 { };
    public Vector3 ShakeOffset = new Vector3 { };
    public bool IsFireInvervalAffectedWithCount = false;
    public MiddleEnemy Copy()
    {
        return new MiddleEnemy
        {
            Pos = Pos.Copy(),
            Scale = Scale,
            Orientation = Orientation.Copy(),
            Color = Color.Copy(),
            Ticks = Ticks,
            TurretIndexes = GtgArrays.CopyInts(TurretIndexes),
            TurretCount = TurretCount,
            Shield = Shield,
            Weapon = Weapon,
            Roll = Roll.Copy(),
            Radius = Radius,
            Angle = Angle,
            AngleRate = AngleRate,
            FireInterval = FireInterval,
            FireTicks = FireTicks,
            HasTargetZ = HasTargetZ,
            TargetZ = TargetZ,
            VelZ = VelZ,
            BasePos = BasePos.Copy(),
            ShakeOffset = ShakeOffset.Copy(),
            IsFireInvervalAffectedWithCount = IsFireInvervalAffectedWithCount,
        };
    }

    public MiddleEnemy CopyActor()
    {
        return Copy();
    }
}

enum MiddleEnemyWeaponType
{
    Laser,
    HomingLaser
};

static class MiddleEnemyWeaponTypeNumbers
{
    public static MiddleEnemyWeaponType Of(int number) => number switch
    {
        0 => MiddleEnemyWeaponType.Laser,
        1 => MiddleEnemyWeaponType.HomingLaser,
        _ => throw new Exception($"no MiddleEnemyWeaponType has the number {number}"),
    };
}
