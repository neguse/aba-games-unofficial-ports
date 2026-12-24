// Copyright 2008 Kenta Cho. Some rights reserved.

class BallPool : IActorIdListener
{
    const float shotHitHeight = 8.0f;
    static readonly Random random = new Random { };
    BlurNormalTextureCubeListShape shape = new BlurNormalTextureCubeListShape { };
    TriangleListShape stateShape = new TriangleListShape { };
    public ActorPool<Ball> pool = new ActorPool<Ball> { Capacity = 64 };

    public static void SetRandomSeed(int s)
    {
        random.SetSeed(s);
    }

    public void Init()
    {
        shape = BallShape.CreateShape();
        stateShape.Initializeintbytebytebytebyte(64, 10, 10, 10, 128);
    }

    public int Add(Ball a)
    {
        return pool.Add(a);
    }

    public Ball Get(int id)
    {
        return pool.Get(id);
    }

    public int Length()
    {
        return pool.Length();
    }

    public bool IsAbleToAdd()
    {
        return pool.IsAbleToAdd();
    }

    public int RemainingActorNum()
    {
        return pool.RemainingActorNum();
    }

    public void Gc()
    {
        pool.Gc(this);
    }

    public void Update()
    {
        for (int i = 0; i < pool.actorNum; i++)
            if (!pool.isRemoved[i])
                UpdateT(i);
    }

    void UpdateT(int id)
    {
        var frame = Game.frame;
        var a = pool.actors[id];
        a.Cnt += SimulationTime.Step;
        if (!frame.field.Contains(a.Pos2))
        {
            if (a.IsSub)
            {
                Remove(id);
                return;
            }

            if (a.Movement.Mode == BallMovementMovementMode.Away)
                a.Movement.Mode = BallMovementMovementMode.Approach;
            a.IsActivated = false;
            return;
        }

        a.IsActivated = true;
        a.State.AddMasslessForce(new Vector3(0, 0, -2.0f));
        float td = 0;
        float tr = 0;
        if (a.Movement.Mode == BallMovementMovementMode.StayBullet)
        {
            Bullet tb = frame.bullets.Get(a.Movement.BulletId);
            Vector2 tp = new Vector2(tb.Pos.X + Math.Sin(tb.Deg) * a.Movement.Range, tb.Pos.Y + Math.Cos(tb.Deg) * a.Movement.Range);
            td = Math.Atan2(tp.X - a.Pos2.X, tp.Y - a.Pos2.Y);
            tr = Math.Sqrt(Vector2.Distance(tp, a.Pos2));
        }
        else
        {
            Vector3 target = frame.player.Pos;
            td = Math.Atan2(target.X - a.State.Pos.X, target.Y - a.State.Pos.Y);
            tr = Vector3.Distance(target, a.State.Pos);
        }

        float fr = 0;
        switch (a.Movement.Mode)
        {
            case BallMovementMovementMode.Approach:
                fr = a.Movement.Speed;
                if (tr < a.Movement.Range)
                {
                    a.Movement.Mode = BallMovementMovementMode.Stay;
                    a.Movement.StayCnt = a.Movement.StayDuration;
                }

                break;
            case BallMovementMovementMode.Stay:
                fr = (tr - a.Movement.Range) * a.Movement.Speed * 0.25f;
                a.Movement.StayCnt -= SimulationTime.Step;
                if (a.Movement.StayCnt <= 0)
                    a.Movement.Mode = BallMovementMovementMode.Away;
                break;
            case BallMovementMovementMode.Away:
                fr = -a.Movement.Speed;
                break;
            case BallMovementMovementMode.StayBullet:
                fr = tr * a.Movement.Speed * 0.25f;
                break;
            case BallMovementMovementMode.None:
                break;
        }

        a.State.AddMasslessForce(new Vector3(Math.Sin(td) * fr, Math.Cos(td) * fr, 0));
        a.State.SetVelocity(a.State.Velocity() * SimulationTime.Decay(0.98f));
        if (a.IsSub)
        {
            a.State.Radius -= a.Hardness * SimulationTime.Step;
            if (a.State.Radius < 0.25f)
            {
                Remove(id);
                return;
            }
        }

        if (a.NextBallId >= 0)
        {
            CircleParticle next = pool.actors[a.NextBallId].State;
            var joined = SpringConstraint.Resolve(a.State.Pos, next.Pos, a.State.InvMass(), next.InvMass(), 0.1f, a.State.Radius + next.Radius);
            a.State.Pos = joined.P1;
            next.Pos = joined.P2;
        }

        a.State.Update();
        Vector3 v = a.State.Velocity();
        if (v.Length() >= 10.0f)
        {
            Remove(id);
            return;
        }

        var hit = frame.stage.CheckWallHit(a.State.Pos, v);
        a.State.Pos = hit.Pos;
        v = hit.Velocity;
        a.State.SetVelocity(v);
        if (a.State.Pos.Z < a.State.Radius && a.State.Velocity().Z < 0)
        {
            a.State.ResolveAngleRate(a.State.Velocity(), Vector3.Up);
            a.State.Pos = a.State.Pos with { Z = a.State.Radius };
            v = v with { Z = v.Z * -0.75f };
            a.State.SetVelocity(v);
        }

        a.Pos2 = new Vector2(a.State.Pos.X, a.State.Pos.Y);
        a.BlurVelocity += (a.State.Velocity() - a.BlurVelocity) * SimulationTime.Blend(0.1f);
    }

    public void UpdateTurrets()
    {
        for (int i = 0; i < pool.actorNum; i++)
            if (!pool.isRemoved[i])
                UpdateTurret(pool.actors[i]);
    }

    void UpdateTurret(Ball a)
    {
        var player = Game.frame.player;
        var turrets = Game.frame.turrets;
        if (a.TurretActivateCnt >= 0)
        {
            a.TurretActivateCnt -= SimulationTime.Step;
            if (a.TurretActivateCnt < 0)
            {
                turrets.Deactivate(a.TurretId);
                int nid = a.NextBallId;
                if (nid < 0)
                    nid = a.RootBallId;
                ActivateTurret(nid);
            }
        }

        if (a.IsActivated && a.TurretId >= 0)
        {
            Vector3 tp = a.State.Pos with { Z = a.State.Pos.Z - a.State.Radius * 0.75f };
            float td = Math.Atan2(player.Pos.X - tp.X, player.Pos.Y - tp.Y);
            float vz = (player.Pos.Z - tp.Z) / (Vector2.Distance(player.Pos2, a.Pos2) + 0.0001f);
            if (vz >= 0.25f)
                vz = 0.25f;
            else if (vz <= -0.25f)
                vz = -0.25f;
            turrets.Update(a.TurretId, tp, td, vz, a.State.Radius);
        }
    }

    void ActivateTurret(int id)
    {
        var a = pool.actors[id];
        a.TurretActivateCnt = a.TurretActivateInterval;
        Game.frame.turrets.Activate(a.TurretId);
    }

    public void SetNextBallId(int id, int nid)
    {
        pool.actors[id].NextBallId = nid;
    }

    public void SetRootBallId(int id, int rid)
    {
        pool.actors[id].RootBallId = rid;
    }

    public void AddDamageintVector3float(int id, Vector3 vel, float dmg)
    {
        var a = pool.actors[id];
        a.State.AddForce(vel * 100.0f);
        if (a.RootBallId >= 0)
            AddDamageintfloat(a.RootBallId, dmg);
        else
            AddDamageintfloat(id, dmg);
    }

    public void AddDamageintfloat(int id, float dmg)
    {
        var a = pool.actors[id];
        if (a.NextBallId >= 0)
            AddDamageintfloat(a.NextBallId, dmg);
        float ar = a.State.Radius * 0.02f * (4 / a.Hardness) * dmg;
        a.State.Radius += ar;
        a.State.Pos = a.State.Pos with { Z = a.State.Pos.Z + ar };
        a.State.PrevPos = a.State.PrevPos with { Z = a.State.PrevPos.Z + ar };
        if (a.State.Radius >= a.BurstRadius)
        {
            Remove(id);
            Destroy(id);
            return;
        }

        float dr = a.State.Radius / a.BaseRadius;
        a.DamageFlashInterval = GameMath.integer(30.0f / dr / dr / dr) + 1;
    }

    void Destroy(int id)
    {
        var frame = Game.frame;
        var a = pool.actors[id];
        float ps = a.State.Radius * 0.2f;
        for (int i = 0; i < a.State.Radius * 2.0f; i++)
        {
            float yaw = random.NextDouble() * Math.PI * 2;
            float pitch = random.NextDouble() * Math.PI * 2;
            float roll = random.NextDouble() * Math.PI * 2;
            Quaternion qd = Quaternion.CreateFromYawPitchRoll(yaw, pitch, roll);
            Vector3 pp = a.State.Pos + Vector3.TransformVector3Quaternion(new Vector3(1, 0, 0), qd);
            for (int j = 0; j < 2; j++)
            {
                Particle p = new Particle { };
                p.Set(pp, qd, 1 * ((j % 2) * 2 - 1), 30, 200, 150, 50, 0, 0, 0, ps);
                _ = frame.addedParticles.Add(p);
            }

            for (int j = 0; j < 6; j++)
            {
                Particle p = new Particle { };
                p.Set(pp, qd, 3 * ((j % 2) * 2 - 1), 60, 250, 100, 50, 250, 200, 150, 0.25f);
                _ = frame.addedParticles.Add(p);
            }

            Bonus b = new Bonus { };
            b.Set(pp, qd, 0.5f, 120);
            _ = frame.addedBonuses.Add(b);
        }

        if (frame.player.IsInHyper)
            frame.bullets.ChangeToBonus(id);
        ChangeToBonus(id);
        frame.player.AddScoreintVector3(a.Score, a.State.Pos);
        if (a.Score > 0)
        {
            if (a.BaseRadius < 1.25f)
                frame.sound.PlaySe("BurstSmall");
            else
                frame.sound.PlaySe("BurstBig");
        }

        if (a.BaseRadius > 5.0f)
        {
            frame.stage.GoToNextStage();
        }
    }

    // 親の ball の番号が parentId の ball を bonus に替える。
    void ChangeToBonus(int parentId)
    {
        for (int i = 0; i < pool.actorNum; i++)
        {
            var a = pool.actors[i];
            if (!pool.isRemoved[i] && a.ParentBallId == parentId)
            {
                Vector3 velocity = a.State.Velocity();
                float d = Math.Atan2(velocity.X, velocity.Y);
                Quaternion qd = Quaternion.CreateFromAxisAngle(new Vector3(0, 0, -1), d);
                Bonus b = new Bonus { };
                b.Set(a.State.Pos, qd, velocity.Length(), 90);
                _ = Game.frame.addedBonuses.Add(b);
                Remove(i);
            }
        }
    }

    public void Remove(int id)
    {
        var a = pool.actors[id];
        if (a.TurretId >= 0)
            Game.frame.turrets.Remove(a.TurretId);
        pool.Remove(id);
    }

    public void Draw()
    {
        stateShape.BeginAdd();
        for (int i = 0; i < pool.actorNum; i++)
            if (!pool.isRemoved[i])
                DrawT(pool.actors[i]);
        stateShape.EndAdd();
    }

    public void DrawState()
    {
        stateShape.DrawVector3(Vector3.Zero);
    }

    void DrawT(Ball a)
    {
        var frame = Game.frame;
        if (a.BaseRadius >= 2.0f && a.NextBallId < 0 && !a.IsSub)
            DrawMarker(a.State.Pos);
        frame.Velocity = Vector4.FromVector3(a.BlurVelocity, 0) * 25;
        if (a.IsSub)
            frame.EffectColor = new Vector4(0.5f, 0, 1, 0.25f);
        else if (a.Cnt % a.DamageFlashInterval < 1)
            frame.EffectColor = new Vector4(1, 0, 0, 0.75f);
        else
            frame.EffectColor = new Vector4(1, 0.5f, 0.25f, 1.0f);
        shape.DrawVector3Quaternionfloat(a.State.Pos, a.State.Rotation, a.State.Radius);
    }

    void DrawMarker(Vector3 p)
    {
        Vector4 sp = Vector4.TransformVector3Matrix(p, Matrix.Multiply(Game.frame.ViewMatrix, Game.frame.ProjMatrix));
        if (sp.X < -80.0f || sp.X > 80.0f || sp.Y < -70.0f || sp.Y > 70.0f)
        {
            float x = sp.X;
            float y = sp.Y;
            float d = Math.Atan2(x, y);
            float size = 1000.0f / (x * x + y * y + 1.0f);
            if (y < -1.5f)
            {
                x = x * -1.5f / y;
                y = -1.5f;
            }
            else if (y > 1.5f)
            {
                x = x * 1.5f / y;
                y = 1.5f;
            }

            if (x < -1.6f)
            {
                y = y * -1.6f / x;
                x = -1.6f;
            }
            else if (x > 1.6f)
            {
                y = y * 1.6f / x;
                x = 1.6f;
            }

            stateShape.Addfloatfloatfloat(x + Math.Sin(d) * size * 3, y + Math.Cos(d) * size * 3, 0);
            d += Math.PI * 0.66f;
            stateShape.Addfloatfloatfloat(x + Math.Sin(d) * size, y + Math.Cos(d) * size, 0);
            d += Math.PI * 0.66f;
            stateShape.Addfloatfloatfloat(x + Math.Sin(d) * size, y + Math.Cos(d) * size, 0);
        }
    }

    public void DrawReflection()
    {
        for (int i = 0; i < pool.actorNum; i++)
        {
            var a = pool.actors[i];
            if (pool.isRemoved[i])
                continue;
            Game.frame.Velocity = Vector4.FromVector3(a.BlurVelocity, 0) * 32;
            shape.DrawVector3Quaternionfloat(a.State.Pos with { Z = -a.State.Pos.Z }, a.State.Rotation, a.State.Radius);
        }
    }

    // p から r の内にある ball の番号。無ければ -1。
    public int CheckHitShot(Vector2 p, float r)
    {
        for (int i = 0; i < pool.actorNum; i++)
        {
            var a = pool.actors[i];
            if (!pool.isRemoved[i] && a.IsActivated && !a.IsSub && Math.Abs(p.X - a.Pos2.X) < 15 && Math.Abs(p.Y - a.Pos2.Y) < 15 && Vector2.Distance(a.Pos2, p) <= r + a.State.Radius && a.State.Pos.Z - a.State.Radius < shotHitHeight)
                return i;
        }

        return -1;
    }

    public void CheckHitGrenade(Vector2 p, float r)
    {
        for (int i = 0; i < pool.actorNum; i++)
        {
            var b = pool.actors[i];
            if (!pool.isRemoved[i] && b.IsActivated && !b.IsSub && Vector2.Distance(b.Pos2, p) <= r + b.State.Radius && b.State.Pos.Z - b.State.Radius < shotHitHeight)
                AddDamageintVector3float(i, Vector3.Zero, 1.0f);
        }
    }

    public void CheckCollisions()
    {
        for (int i = 0; i < pool.actorNum; i++)
        {
            var a = pool.actors[i];
            if (!a.IsActivated || a.IsSub)
                continue;
            for (int j = i + 1; j < pool.actorNum; j++)
            {
                var b = pool.actors[j];
                if (b.IsActivated && !b.IsSub)
                    a.State.CheckCollision(b.State);
            }
        }
    }

    public void OnIdChanged(int before, int after)
    {
        Game.frame.bullets.ChangeBallId(before, after);
        for (int i = 0; i < pool.actorNum; i++)
        {
            var a = pool.actors[i];
            if (pool.isRemoved[i])
                continue;
            if (a.ParentBallId == before)
                a.ParentBallId = after;
            if (a.RootBallId == before)
                a.RootBallId = after;
            if (a.NextBallId == before)
                a.NextBallId = after;
        }
    }

    public void ChangeTurretId(int before, int after)
    {
        for (int i = 0; i < pool.actorNum; i++)
        {
            var a = pool.actors[i];
            if (!pool.isRemoved[i] && a.TurretId == before)
                a.TurretId = after;
        }
    }

    public void ClearAll()
    {
        pool.Clear();
    }

    public void DestroyAll()
    {
        for (int i = 0; i < pool.actorNum; i++)
        {
            if (!pool.isRemoved[i])
            {
                Remove(i);
                Destroy(i);
            }
        }
    }

    // 次に加える ball の番号
    public int NextId()
    {
        return pool.actorNum;
    }
}

class Ball
{
    public CircleParticle State = new CircleParticle { };
    public float BaseRadius = 0;
    public float BurstRadius = 0;
    public float Hardness = 0;
    public int TurretId = 0;
    public Vector3 BlurVelocity = Vector3.Zero;
    public Vector2 Pos2 = Vector2.Zero;
    public bool IsActivated = false;
    public BallMovement Movement = new BallMovement { };
    public float Cnt = 0;
    public int DamageFlashInterval = 0;
    public int Score = 0;
    public int ParentBallId = 0;
    public bool IsSub = false;
    public int RootBallId = 0;
    public int NextBallId = 0;
    public float TurretActivateCnt = 0;
    public int TurretActivateInterval = 0;

    public void Set(Vector3 p, float r, float br, float h, int bid)
    {
        State.Set(p);
        Pos2 = new Vector2(p.X, p.Y);
        BaseRadius = r;
        State.Radius = r;
        BurstRadius = br;
        Hardness = h;
        State.SetMass(r * r * 10.0f);
        State.Elasticity = 0.75f;
        State.Friction = 0.01f;
        State.IsFixed = false;
        State.AngleRate = Quaternion.Identity;
        State.Rotation = Quaternion.Identity;
        BlurVelocity = Vector3.Zero;
        IsActivated = false;
        Cnt = 0;
        DamageFlashInterval = 99999;
        ParentBallId = bid;
        IsSub = (bid >= 0);
        RootBallId = -1;
        NextBallId = -1;
        TurretActivateCnt = -1;
        TurretActivateInterval = -1;
    }
}

class BallMovement
{
    public float Range = 0;
    public float Speed = 0;
    public int StayDuration = 0;
    public BallMovementMovementMode Mode = BallMovementMovementMode.Approach;
    public float StayCnt = 0;
    public int BulletId = 0;

    public BallMovement Copy()
    {
        return new BallMovement
        {
            Range = Range,
            Speed = Speed,
            StayDuration = StayDuration,
            Mode = Mode,
            StayCnt = StayCnt,
            BulletId = BulletId
        };
    }
}

enum BallMovementMovementMode
{
    Approach,
    Stay,
    Away,
    StayBullet,
    None,
}
