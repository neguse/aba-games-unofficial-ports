// Copyright 2009 Kenta Cho. Some rights reserved.

class EnemyPool : IActorUpdater<Enemy>, IActorDrawer<Enemy>
{
    Random random = new Random { };
    public ActorPool<Enemy> pool = new ActorPool<Enemy> { Capacity = 32 };
    Shape edgeShape = new Shape { };
    public void Init()
    {
        pool.shape = GearShape.Create(1, 0.7f, 0.3f, new Color32(240, 180, 180, 200), new Color32(0, 0, 0, 200), true);
        edgeShape = GearEdgeShape.Create(1, 0.7f, 0.3f, 0.2f);
    }

    public void SetRandomSeed(int seed)
    {
        random.SetSeed(seed);
    }

    public void Add(EnemyType type, EnemyMotionType motionType)
    {
        Enemy a = new Enemy { };
        a.Scale = type.Scale;
        a.Orientation = Quaternion.Identity;
        a.Color = type.Color;
        a.Ticks = 0;
        a.Motion.Type = motionType.Copy();
        a.Motion.Initialize();
        a.Pos = a.Motion.Pos;
        a.PPos = a.Pos;
        a.Type = type.Copy();
        a.FireTicks = type.FireInterval;
        a.FireInterval = a.FireTicks;
        a.Roll = 0;
        _ = pool.AddT(a);
    }

    public bool UpdateT(Enemy a)
    {
        var pillars = Game.frame.actors.pillars;
        var particles = Game.frame.actors.particles;
        a.PPos = a.Pos;
        a.Motion.Update();
        a.Pos = a.Motion.Pos;
        Vector3 vel = (a.Pos - a.PPos) / SimulationTime.Step;
        if (pillars.CheckHit(a.Pos))
        {
            particles.AddintVector3Vector3floatfloatfloatfloatfloatfloat(40, a.Pos, vel * 2, 0.75f, a.Scale * 1.5f, 0.8f, 0.4f, 0.2f, 0.7f);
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
        a.Orientation = Quaternion.CreateFromYawPitchRoll(vel.X * 0.3f, vel.Y * 0.3f, a.Roll);
        return (a.Pos.Z < Field.FrontDepth && a.Pos.Z > Field.BackDepth);
    }

    void Fire(Enemy a)
    {
        var player = Game.frame.actors.player;
        var bullets = Game.frame.actors.bullets;
        var sound = Game.frame.sound;
        sound.PlaySe3D("Shot", a.Pos);
        if (a.Type.IsFiringStraight)
            bullets.AddVector3float(a.Pos, a.Type.FireSpeed);
        else
            bullets.AddVector3Vector3float(a.Pos, player.Pos, a.Type.FireSpeed);
    }

    public bool CheckHit(Vector3 pos)
    {
        bool isHit = false;
        int i = 0;
        while (i < pool.Count())
        {
            if (Vector3.Distance(pool.Actors[i].Pos, pos) < pool.Actors[i].Scale * 1.5f)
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
        var gameState = Game.frame.actors.gameState;
        var particles = Game.frame.actors.particles;
        var sound = Game.frame.sound;
        particles.AddintVector3floatfloatfloatfloatfloatfloatfloat(20, pool.Actors[i].Pos, 2, 20, pool.Actors[i].Scale * 3, 1, 0.75f, 0.5f, 0.8f);
        Vector3 vel = (pool.Actors[i].Pos - pool.Actors[i].PPos) / SimulationTime.Step;
        vel *= (2 + random.NextDouble() * 2);
        particles.AddintVector3Vector3floatfloatfloatfloatfloatfloat(80, pool.Actors[i].Pos, vel, 0.5f, pool.Actors[i].Scale * 2, 1, 0.75f, 0.5f, 0.6f);
        gameState.AddScoreint(100);
        sound.PlaySe3D("EnemyDestroyed", pool.Actors[i].Pos);
        Remove(i);
    }

    public int GetNearest(float x, float y, float distance)
    {
        int ri = -1;
        float md = distance;
        for (int i = 0; i < pool.Count(); i++)
        {
            var a = pool.Actors[i];
            float d = Math.Abs(a.Pos.X - x) + Math.Abs(a.Pos.Y - y);
            if (!a.IsLocked && d < md && a.Pos.Z < 0)
            {
                ri = i;
                md = d;
            }
        }
        if (ri >= 0)
            pool.Actors[ri].IsLocked = true;
        return ri;
    }

    public void DrawT(Enemy a)
    {
        Shape.AddInstance(a.Pos, a.Scale, a.Orientation, a.Color);
    }

    public void DrawEdge()
    {
        pool.DrawShape(this, edgeShape);
    }

    public void Remove(int i)
    {
        var playerHomingLasers = Game.frame.actors.playerHomingLasers;
        playerHomingLasers.OnEnemyRemoved(false, i);
        pool.Remove(i);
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

    public Enemy Get(int i)
    {
        return pool.Get(i);
    }
}

class Enemy
{
    public Vector3 Pos = Vector3.Zero;
    public float Scale = 0;
    public Quaternion Orientation = new Quaternion(0, 0, 0, 0);
    public Vector4 Color = Vector4.Zero;
    public float Ticks = 0;
    public EnemyMotion Motion = new EnemyMotion { };
    public Vector3 PPos = Vector3.Zero;
    public float FireInterval = 0;
    public float FireTicks = 0;
    public float Roll = 0;
    public EnemyType Type = new EnemyType { };
    public bool IsLocked = false;
}

class EnemyType
{
    public bool IsFiringStraight = false;
    public float FireInterval = 0;
    public float FireSpeed = 0;
    public float Scale = 0;
    public Vector4 Color = Vector4.Zero;
    public EnemyType Copy()
    {
        return new EnemyType
        {
            IsFiringStraight = IsFiringStraight,
            FireInterval = FireInterval,
            FireSpeed = FireSpeed,
            Scale = Scale,
            Color = Color
        };
    }
}
