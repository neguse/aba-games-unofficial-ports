// Copyright 2009 Kenta Cho. Some rights reserved.

class EnemyPool
{
    // TODO(tcs): give pool a value
    ActorPool<Enemy> pool;
    // TODO(tcs): give Actors a value
    public List<Enemy> Actors;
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
    // TODO(tcs): give player a value
    Player player;
    // TODO(tcs): give pillars a value
    PillarPool pillars;
    // TODO(tcs): give particles a value
    ParticlePool particles;
    // TODO(tcs): give sound a value
    Sound sound;
    // TODO(tcs): give playerHomingLasers a value
    PlayerHomingLaserPool playerHomingLasers;
    // TODO(tcs): give edgeShape a value
    Shape edgeShape;
    public static EnemyPool Make(int n, GtgFrame frame, GameState gameState, Field field, BulletPool bullets, Player player, PillarPool pillars, ParticlePool particles, Sound sound)
    {
        var enemyPool = new EnemyPool { };
        enemyPool.pool = ActorPool<Enemy>.Make(n, () => new Enemy { }, a => enemyPool.UpdateT(a), a => enemyPool.DrawT(a), i => enemyPool.Remove(i));
        enemyPool.Actors = enemyPool.pool.Actors;
        enemyPool.frame = frame;
        enemyPool.gameState = gameState;
        enemyPool.field = field;
        enemyPool.bullets = bullets;
        enemyPool.player = player;
        enemyPool.pillars = pillars;
        enemyPool.particles = particles;
        enemyPool.sound = sound;
        enemyPool.pool.shape = GearShape.Create(frame, 1, 0.7f, 0.3f, new Color { R = 240, G = 180, B = 180, A = 200 }, new Color
        {
            R = 0,
            G = 0,
            B = 0,
            A = 200,
        }, true);
        enemyPool.edgeShape = GearEdgeShape.Create(frame, 1, 0.7f, 0.3f, 0.2f);
        return enemyPool;
    }

    public void SetParams(PlayerHomingLaserPool playerHomingLasers)
    {
        this.playerHomingLasers = playerHomingLasers;
    }

    public void SetRandomSeed(int seed)
    {
        random = Random.Make(seed);
    }

    public void Add(EnemyType type, EnemyMotionType motionType)
    {
        Enemy a = new Enemy { };
        a.Scale = type.Scale;
        a.Orientation = (Quaternion.Identity()).Copy();
        a.Color = (type.Color).Copy();
        a.Ticks = 0;
        a.Motion.Type = (motionType).Copy();
        a.Motion.Initialize();
        a.Pos = (a.Motion.Pos).Copy();
        a.PPos = (a.Pos).Copy();
        a.Type = (type).Copy();
        {
            a.FireTicks = type.FireInterval;
            a.FireInterval = a.FireTicks;
        }

        a.Roll = 0;
        _ = pool.AddT(a);
    }

    public bool UpdateT(Enemy a)
    {
        a.PPos = (a.Pos).Copy();
        a.Motion.Update();
        a.Pos = (a.Motion.Pos).Copy();
        Vector3 vel = ((a.Pos - a.PPos) / SimulationTime.Step).Copy();
        if (pillars.CheckHit((a.Pos).Copy()))
        {
            particles.AddintVector3Vector3floatfloatfloatfloatfloatfloat(40, (a.Pos).Copy(), (vel * 2).Copy(), 0.75f, a.Scale * 1.5f, 0.8f, 0.4f, 0.2f, 0.7f);
            return false;
        }

        a.Ticks += SimulationTime.Step;
        if (a.Pos.Z < Field.FireBoundaryDepth)
            a.FireTicks -= Stage.GameSpeed * SimulationTime.Step;
        if (a.FireTicks <= 0)
        {
            Fire(a);
            a.FireTicks = SimulationTime.Repeat(a.FireTicks, a.Type.FireInterval);
        }

        a.Roll += 10.0f / Math.Max(a.FireTicks, 0.001f) * SimulationTime.Step;
        a.Orientation = (Quaternion.CreateFromYawPitchRoll(vel.X * 0.3f, vel.Y * 0.3f, a.Roll)).Copy();
        return (a.Pos.Z < Field.FrontDepth && a.Pos.Z > Field.BackDepth);
    }

    void Fire(Enemy a)
    {
        sound.PlaySe3D("Shot", (a.Pos).Copy());
        if (a.Type.IsFiringStraight)
            bullets.AddVector3float((a.Pos).Copy(), a.Type.FireSpeed);
        else
            bullets.AddVector3Vector3float((a.Pos).Copy(), (player.Pos).Copy(), a.Type.FireSpeed);
    }

    public bool CheckHit(Vector3 pos)
    {
        bool isHit = false;
        int i = 0;
        while (i < pool.Count())
        {
            if (Vector3.Distance((Actors[(i)].Pos).Copy(), (pos).Copy()) < Actors[(i)].Scale * 1.5f)
            {
                Hit(i);
                isHit = true;
            }
            else
            {
                i++;
            }
        }

        return isHit;
    }

    public void Hit(int i)
    {
        particles.AddintVector3floatfloatfloatfloatfloatfloatfloat(20, (Actors[(i)].Pos).Copy(), 2, 20, Actors[(i)].Scale * 3, 1, 0.75f, 0.5f, 0.8f);
        Vector3 vel = ((Actors[(i)].Pos - Actors[(i)].PPos) / SimulationTime.Step).Copy();
        vel *= (2 + random.NextDouble() * 2);
        particles.AddintVector3Vector3floatfloatfloatfloatfloatfloat(80, (Actors[(i)].Pos).Copy(), (vel).Copy(), 0.5f, Actors[(i)].Scale * 2, 1, 0.75f, 0.5f, 0.6f);
        gameState.AddScoreint(100);
        sound.PlaySe3D("EnemyDestroyed", (Actors[(i)].Pos).Copy());
        Remove(i);
    }

    public int GetNearest(float x, float y, float distance)
    {
        int ri = -1;
        int i = 0;
        float md = distance;
        // TODO(tcs): a lambda is one expression: a loop, or data that is given back
        pool.ForEach((Enemy a) =>
        {
            float d = Math.Abs(a.Pos.X - x) + Math.Abs(a.Pos.Y - y);
            if (!a.IsLocked && d < md && a.Pos.Z < 0)
            {
                ri = i;
                md = d;
            }

            i++;
        });
        if (ri >= 0)
            Actors[(ri)].IsLocked = true;
        return ri;
    }

    public void DrawT(Enemy a)
    {
        Shape.AddInstance((a.Pos).Copy(), a.Scale, (a.Orientation).Copy(), (a.Color).Copy());
    }

    public void DrawEdge()
    {
        pool.DrawShape(edgeShape);
    }

    public void Remove(int i)
    {
        playerHomingLasers.OnEnemyRemoved(false, i);
        pool.Remove(i);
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

    public Enemy Get(int i)
    {
        return pool.Get(i);
    }
}

class Enemy : ActorCopy<Enemy>
{
    public Vector3 Pos = new Vector3 { };
    public float Scale = 0;
    public Quaternion Orientation = new Quaternion { };
    public Vector4 Color = new Vector4 { };
    public float Ticks = 0;
    public EnemyMotion Motion = new EnemyMotion { };
    public Vector3 PPos = new Vector3 { };
    public float FireInterval = 0;
    public float FireTicks = 0;
    public float Roll = 0;
    public EnemyType Type = new EnemyType { };
    public bool IsLocked = false;
    public Enemy Copy()
    {
        return new Enemy
        {
            Pos = Pos.Copy(),
            Scale = Scale,
            Orientation = Orientation.Copy(),
            Color = Color.Copy(),
            Ticks = Ticks,
            Motion = Motion.Copy(),
            PPos = PPos.Copy(),
            FireInterval = FireInterval,
            FireTicks = FireTicks,
            Roll = Roll,
            Type = Type.Copy(),
            IsLocked = IsLocked
        };
    }

    public Enemy CopyActor()
    {
        return Copy();
    }
}

class EnemyType : ActorCopy<EnemyType>
{
    public bool IsFiringStraight = false;
    public float FireInterval = 0;
    public float FireSpeed = 0;
    public float Scale = 0;
    public Vector4 Color = new Vector4 { };
    public EnemyType Copy()
    {
        return new EnemyType
        {
            IsFiringStraight = IsFiringStraight,
            FireInterval = FireInterval,
            FireSpeed = FireSpeed,
            Scale = Scale,
            Color = Color.Copy()
        };
    }

    public EnemyType CopyActor()
    {
        return Copy();
    }
}
