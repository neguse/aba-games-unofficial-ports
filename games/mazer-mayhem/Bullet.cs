// Copyright 2008 Kenta Cho. Some rights reserved.

class BulletPool : IActorIdListener
{
    // TODO(tcs): give frame a value
    MmFrame frame;
    // TODO(tcs): give field a value
    Field field;
    // TODO(tcs): give walls a value
    WallPool walls;
    // TODO(tcs): give particles a value
    ParticlePool particles;
    // TODO(tcs): give bonuses a value
    BonusPool bonuses;
    // TODO(tcs): give turrets a value
    TurretPool turrets;
    // TODO(tcs): give balls a value
    BallPool balls;
    // TODO(tcs): give player a value
    Player player;
    // TODO(tcs): give shape a value
    BlurNormalTextureCubeListShape shape;
    // TODO(tcs): give shadowShape a value
    QuadListShape shadowShape;
    Quaternion dirVel = new Quaternion { };
    Vector4 color = new Vector4 { };
    Vector4 havingCollisionColor = new Vector4 { };
    // TODO(tcs): give pool a value
    public ActorPool<Bullet> pool;
    // TODO(tcs): give actors a value
    public List<Bullet> actors;
    public static BulletPool Make(int n, MmFrame frame, Field field, WallPool walls, ParticlePool particles, BonusPool bonuses, Player player)
    {
        var bulletPool = new BulletPool { };
        bulletPool.pool = ActorPool<Bullet>.Make(n, () => new Bullet { }, bulletPool);
        bulletPool.actors = bulletPool.pool.actors;
        bulletPool.frame = frame;
        bulletPool.field = field;
        bulletPool.walls = walls;
        bulletPool.particles = particles;
        bulletPool.bonuses = bonuses;
        bulletPool.player = player;
        bulletPool.shape = BlurNormalTextureCubeListShape.Make(frame);
        bulletPool.shape.BeginAdd(1);
        bulletPool.shape.AddVector3Vector3float((Vector3.Zero()).Copy(), (Vector3.Zero()).Copy(), 0.5f);
        bulletPool.shape.EndAdd();
        bulletPool.shadowShape = QuadListShape.Make(frame);
        bulletPool.shadowShape.Initializeintbytebytebytebyte(n, 0, 0, 0, 160);
        bulletPool.dirVel = (Quaternion.CreateFromYawPitchRoll(0.1f, 0.05f, 0.025f)).Copy();
        bulletPool.color = new Vector4 { X = 0.15f, Y = 0, Z = 0.5f, W = 0.6f };
        bulletPool.havingCollisionColor = new Vector4 { X = 0.5f, Y = 0, Z = 0.5f, W = 0.1f };
        return bulletPool;
    }

    public int Add(Bullet a)
    {
        return pool.Add(a);
    }

    public Bullet Get(int idx)
    {
        return pool.Get(idx);
    }

    public int Length()
    {
        return pool.Length();
    }

    public int RemainingActorNum()
    {
        return pool.RemainingActorNum();
    }

    public void Gc()
    {
        pool.Gc();
    }

    public void Removeint(int id)
    {
        pool.Removeint(id);
    }

    public void Update()
    {
        // TODO(tcs): a lambda is one expression: a loop, or data that is given back
        pool.ForEach((Bullet a) =>
        {
            UpdateT(a);
        });
    }

    public void Draw()
    {
        // TODO(tcs): a lambda is one expression: a loop, or data that is given back
        pool.ForEach((Bullet a) =>
        {
            DrawT(a);
        });
    }

    public void SetParams(TurretPool turrets, BallPool balls)
    {
        this.turrets = turrets;
        this.balls = balls;
    }

    public void UpdateT(Bullet a)
    {
        if (!a.IsActivated)
            return;
        a.PPos2.X = a.Pos2.X;
        a.PPos2.Y = a.Pos2.Y;
        float sp = a.Speed;
        if (a.Cnt < 30)
            sp = sp * a.Cnt / 30;
        a.Pos += a.Vel * sp * SimulationTime.Step;
        a.Pos2.X = a.Pos.X;
        a.Pos2.Y = a.Pos.Y;
        a.Cnt += SimulationTime.Step;
        if (!a.IsTop && (a.Pos.Z <= 0 || a.Pos.Z > 2.0f || a.Cnt >= 300 || !field.Contains((a.Pos2).Copy()) || walls.CheckHit((a.Pos).Copy())))
        {
            AddRemovedParticles(a);
            pool.RemoveT(a);
            return;
        }

        a.HasCollision = (a.Pos.Z <= 2.0f);
        a.Dir *= MmTime.Rotation(dirVel);
        sp *= 20.0f;
        a.BlurVel.X = a.Vel.X * sp;
        a.BlurVel.Y = a.Vel.Y * sp;
        a.BlurVel.Z = a.Vel.Z * sp;
        bool v = a.Firing.IsValid;
        if (v && !a.Firing.IsFiringNear)
        {
            if (Vector2.Distance((a.Pos2).Copy(), (player.Pos2()).Copy()) < 24.0f)
                v = false;
        }

        if (v)
        {
            if (!a.Firing.Update((a.Pos).Copy(), a.Deg, a.Speed, a.Vel.Z, a.NextFiring, a.SubBallAppearance, this, turrets, balls, a.BallId, a.GetId()))
            {
                pool.RemoveT(a);
                return;
            }
        }
    }

    public bool CheckHit(Vector2 p, float r)
    {
        bool v = false;
        // TODO(tcs): a lambda is one expression: a loop, or data that is given back
        pool.ForEach((Bullet a) =>
        {
            if (a.HasCollision && !a.IsTop && !v && Math.Abs(p.X - a.Pos2.X) < 2.0f && Math.Abs(p.Y - a.Pos2.Y) < 2.0f && MathUtil.CheckHitDist((p).Copy(), (a.Pos2).Copy(), (a.PPos2).Copy(), r))
                v = true;
        });
        return v;
    }

    void AddRemovedParticles(Bullet a)
    {
        Particle p = new Particle { };
        float d = Math.Atan2(a.Vel.X, a.Vel.Y);
        Quaternion qd = (Quaternion.CreateFromAxisAngle(new Vector3 { X = 0, Y = 0, Z = -1 }, d)).Copy();
        p.SetFixed((a.Pos).Copy(), (qd).Copy(), a.Speed * 2, 60, 50, 0, 50, 200, 50, 200, 0.7f);
        _ = particles.Add(p);
    }

    public void Activate(int id)
    {
        actors[(id)].IsActivated = true;
    }

    public void Deactivate(int id)
    {
        actors[(id)].IsActivated = false;
    }

    public void DrawT(Bullet a)
    {
        if (a.IsTop)
            return;
        // TODO(tcs): BlurColor is a method now: set it with a method of its own
        if (a.HasCollision)
            frame.BlurColor() = (havingCollisionColor).Copy();
        else
            frame.BlurColor() = (color).Copy();
        // TODO(tcs): Velocity is a method now: set it with a method of its own
        frame.Velocity() = (a.BlurVel * a.BlurLength).Copy();
        // TODO(tcs): BlurThickness is a method now: set it with a method of its own
        frame.BlurThickness() = a.BlurThick;
        shape.DrawVector3Quaternionfloat((a.Pos).Copy(), (a.Dir).Copy(), a.Size);
    }

    public void DrawShadow()
    {
        shadowShape.BeginAdd();
        Vector2 p = new Vector2 { };
        Vector4 lv = (frame.LightVector()).Copy();
        // TODO(tcs): a lambda is one expression: a loop, or data that is given back
        pool.ForEach((Bullet a) =>
        {
            if (!a.IsTop)
            {
                float w = 1.0f;
                float lr = a.Pos.Z / lv.Z;
                p.X = a.Pos.X - lv.X * lr;
                p.Y = a.Pos.Y - lv.Y * lr;
                w /= (1 + lr * 0.1f);
                shadowShape.Addfloatfloatfloat(p.X - w, p.Y - w, 0);
                shadowShape.Addfloatfloatfloat(p.X - w, p.Y + w, 0);
                shadowShape.Addfloatfloatfloat(p.X + w, p.Y + w, 0);
                shadowShape.Addfloatfloatfloat(p.X + w, p.Y - w, 0);
            }
        });
        shadowShape.EndAdd();
        shadowShape.Draw();
    }

    public void DrawReflection()
    {
        Vector3 p = new Vector3 { };
        // TODO(tcs): a lambda is one expression: a loop, or data that is given back
        pool.ForEach((Bullet a) =>
        {
            p.X = a.Pos.X;
            p.Y = a.Pos.Y;
            p.Z = -a.Pos.Z;
            // TODO(tcs): Velocity is a method now: set it with a method of its own
            frame.Velocity() = (a.BlurVel * a.BlurLength).Copy();
            // TODO(tcs): BlurThickness is a method now: set it with a method of its own
            frame.BlurThickness() = a.BlurThick;
            shape.DrawVector3Quaternionfloat((a.Pos).Copy(), (a.Dir).Copy(), a.Size);
        });
    }

    public void UpdateTopBullet(int id, Vector3 p, float d, float vz)
    {
        actors[(id)].Pos = (p).Copy();
        actors[(id)].Deg = d;
        actors[(id)].Vel.Z = vz;
    }

    public bool IsInFiringInterval(int id)
    {
        return actors[(id)].Firing.IsInInterval;
    }

    public void ChangeBallId(int before, int after)
    {
        // TODO(tcs): a lambda is one expression: a loop, or data that is given back
        pool.ForEach((Bullet a) =>
        {
            if (a.BallId == before)
                a.BallId = after;
        });
    }

    public void ChangeToBonus(int id)
    {
        // TODO(tcs): a lambda is one expression: a loop, or data that is given back
        pool.ForEach((Bullet a) =>
        {
            if (a.BallId == id && !a.IsTop)
            {
                AddBonus(a);
            }
        });
    }

    public void ChangeToBonusInRange(Vector3 p, float range)
    {
        // TODO(tcs): a lambda is one expression: a loop, or data that is given back
        pool.ForEach((Bullet a) =>
        {
            if (!a.IsTop && Vector3.Distance((p).Copy(), (a.Pos).Copy()) <= range)
            {
                AddBonus(a);
            }
        });
    }

    public void ChangeToBonusAll()
    {
        // TODO(tcs): a lambda is one expression: a loop, or data that is given back
        pool.ForEach((Bullet a) =>
        {
            if (!a.IsTop)
            {
                AddBonus(a);
            }
        });
    }

    void AddBonus(Bullet a)
    {
        AddRemovedParticles(a);
        float d = Math.Atan2(a.Vel.X, a.Vel.Y);
        Quaternion qd = (Quaternion.CreateFromAxisAngle(new Vector3 { X = 0, Y = 0, Z = -1 }, d)).Copy();
        Bonus b = new Bonus { };
        b.Set((a.Pos).Copy(), (qd).Copy(), a.Speed, 90);
        _ = bonuses.Add(b);
        pool.RemoveT(a);
    }

    public void RemoveAll()
    {
        // TODO(tcs): a lambda is one expression: a loop, or data that is given back
        pool.ForEach((Bullet a) =>
        {
            if (!a.IsTop)
            {
                AddRemovedParticles(a);
                pool.RemoveT(a);
            }
        });
    }

    public void OnIdChanged(int before, int after)
    {
        turrets.ChangeBulletId(before, after);
    }

    public void ClearAll()
    {
        pool.Clear();
        for (int i = 0; i < actors.Count; i++)
            actors[(i)].Clear();
    }
}

class Bullet : Actor<Bullet>
{
    public Vector3 Pos = new Vector3 { };
    public Vector2 Pos2 = new Vector2 { };
    public Vector2 PPos2 = new Vector2 { };
    public Vector3 Vel = new Vector3 { };
    public float Deg = 0;
    public float Speed = 0;
    public Vector4 BlurVel = new Vector4 { };
    public Firing Firing = new Firing { };
    public Firing NextFiring = new Firing { };
    public BallAppearance SubBallAppearance = new BallAppearance { };
    public bool IsTop = false;
    public Quaternion Dir = new Quaternion { };
    public bool HasCollision = false;
    public float Cnt = 0;
    public int BallId = 0;
    public float Size = 0;
    public float BlurLength = 0;
    public float BlurThick = 0;
    public bool IsActivated = false;
    int storedId = 0;
    public void Clear()
    {
        {
            Pos.Z = 0;
            Pos.Y = Pos.Z;
            Pos.X = Pos.Y;
        }

        {
            Pos2.Y = 0;
            Pos2.X = Pos2.Y;
        }

        {
            PPos2.Y = 0;
            PPos2.X = PPos2.Y;
        }

        {
            Vel.Z = 0;
            Vel.Y = Vel.Z;
            Vel.X = Vel.Y;
        }

        Deg = 0;
        Speed = 1.0f;
        {
            BlurVel.W = 0;
            BlurVel.Z = BlurVel.W;
            BlurVel.Y = BlurVel.Z;
            BlurVel.X = BlurVel.Y;
        }

        Firing.Clear();
        NextFiring.Clear();
        SubBallAppearance.Clear();
        IsTop = false;
        Dir = (Quaternion.Identity()).Copy();
        HasCollision = false;
        Cnt = 0;
        BallId = -1;
        Size = 1.0f;
        BlurLength = 1.0f;
        BlurThick = 0.1f;
        IsActivated = false;
        storedId = -1;
    }

    public void Set(Vector3 p, float d, float s, float vz, int bid, float sz, float bl, float bt)
    {
        Pos = (p).Copy();
        {
            PPos2.X = p.X;
            Pos2.X = PPos2.X;
        }

        {
            PPos2.Y = p.Y;
            Pos2.Y = PPos2.Y;
        }

        Deg = d;
        Speed = s;
        float vr = Math.Sqrt(1 - vz * vz);
        Vel.X = Math.Sin(d) * vr;
        Vel.Y = Math.Cos(d) * vr;
        Vel.Z = vz * vr;
        BallId = bid;
        Size = sz;
        BlurLength = bl;
        BlurThick = bt;
        {
            BlurVel.W = 0;
            BlurVel.Z = BlurVel.W;
            BlurVel.Y = BlurVel.Z;
            BlurVel.X = BlurVel.Y;
        }

        Dir = (Quaternion.Identity()).Copy();
        HasCollision = false;
        Cnt = 0;
        IsActivated = true;
        storedId = -1;
    }

    public int GetId(){return storedId;}
public void SetId(int value){storedId=value;}

    public Bullet Copy()
    {
        return new Bullet
        {
            Pos = Pos.Copy(),
            Pos2 = Pos2.Copy(),
            PPos2 = PPos2.Copy(),
            Vel = Vel.Copy(),
            Deg = Deg,
            Speed = Speed,
            BlurVel = BlurVel.Copy(),
            Firing = Firing.Copy(),
            NextFiring = NextFiring.Copy(),
            SubBallAppearance = SubBallAppearance.Copy(),
            IsTop = IsTop,
            Dir = Dir.Copy(),
            HasCollision = HasCollision,
            Cnt = Cnt,
            BallId = BallId,
            Size = Size,
            BlurLength = BlurLength,
            BlurThick = BlurThick,
            IsActivated = IsActivated,
            storedId = storedId
        };
    }

    public Bullet CopyActor()
    {
        return Copy();
    }
}

class Firing
{
    public bool IsValid = false;
    public bool IsMorphed = false;
    public bool IsInInterval = false;
    public int IntervalCnt = 0;
    public bool IsFiringNear = false;
    int num = 0;
    int interval = 0;
    int delay = 0;
    int cnt = 0;
    float speed = 0;
    float baseSpeed = 0;
    float deg = 0;
    float degVel = 0;
    float baseDegVel = 0;
    FiringSprayPattern storedSprayPattern = FiringSprayPattern.Nway;
    float speedVel = 0;
    float size = 0;
    float blurLength = 0;
    float blurThick = 0;
    bool isFiringBalls = false;
    public void Clear()
    {
        IsValid = false;
        IsMorphed = false;
        IsInInterval = false;
        IntervalCnt = 0;
        IsFiringNear = true;
        num = 1;
        interval = 120;
        delay = 0;
        cnt = 0;
        {
            baseSpeed = 1.0f;
            speed = baseSpeed;
        }

        {
            baseDegVel = 0;
            degVel = baseDegVel;
            deg = degVel;
        }

        storedSprayPattern = FiringSprayPattern.Nway;
        speedVel = 0;
        size = 1.0f;
        blurLength = 1.0f;
        blurThick = 0.1f;
        isFiringBalls = false;
    }

    public void Setfloatfloatintintfloatfloatfloat(float rank, float speedRatio, int type, int intervalCnt, float sz, float bl, float bt)
    {
        float r = rank;
        if (type == 3)
            r /= 5;
        float nr = r * (0.3f + Stage.Random.NextDouble() * 0.3f);
        r -= nr;
        if (r < 0)
            r = 0;
        float ir = r * (0.5f + Stage.Random.NextDouble() * 0.5f);
        float sr = r - ir;
        num = GameMath.integer(Math.Sqrt(nr * 3 + 1));
        baseSpeed = 0.25f + Math.Sqrt(sr * 0.1f);
        baseSpeed *= speedRatio;
        interval = 10 + GameMath.integer(120.0f / Math.Sqrt(ir + 1));
        delay = GameMath.integer((interval * Stage.Random.NextDouble() / num));
        {
            degVel = 0;
            deg = degVel;
        }

        baseDegVel = Math.PI * Stage.Random.NextDouble() / num;
        float svr = Stage.Random.NextDouble() * 1.2f;
        speed = 0;
        speedVel = baseSpeed * svr / num;
        int tr = Stage.Random.Nextint(6);
        if (type == 4)
            delay = interval / num;
        switch (tr)
        {
            case 0 or 1:
                storedSprayPattern = FiringSprayPattern.Nway;
                break;
            case 2:
                storedSprayPattern = FiringSprayPattern.LRAlt;
                degVel /= 2;
                break;
            case 3:
                storedSprayPattern = FiringSprayPattern.LRAtATime;
                num = num / 2 + 1;
                delay *= 2;
                baseDegVel *= 2;
                speedVel *= 2;
                break;
            case 4:
                storedSprayPattern = FiringSprayPattern.LRAltRev;
                degVel /= 2;
                break;
            case 5:
                storedSprayPattern = FiringSprayPattern.LRAtATimeRev;
                num = num / 2 + 1;
                delay *= 2;
                baseDegVel *= 2;
                speedVel *= 2;
                break;
        }

        switch (type)
        {
            case 0 or 4:
                baseDegVel /= 2;
                break;
            case 1:
                delay /= 4;
                baseDegVel /= 2;
                if (svr < 0.25f)
                    speedVel *= 1.5f;
                break;
            case 2:
                baseDegVel /= 2;
                if (svr < 0.25f)
                    speedVel *= 2.0f;
                break;
            case 3:
                interval /= 5;
                delay = 0;
                baseDegVel /= 4;
                if (svr < 0.25f)
                    speedVel *= 2.0f;
                break;
        }

        cnt = -2;
        IntervalCnt = intervalCnt;
        size = sz;
        blurLength = bl;
        blurThick = bt;
        IsInInterval = false;
        isFiringBalls = false;
        IsFiringNear = true;
    }

    public void Setintfloat(int interval, float sp)
    {
        this.interval = interval;
        speed = 0;
        baseSpeed = sp;
        speedVel = 0;
        {
            baseDegVel = 0;
            degVel = baseDegVel;
            deg = degVel;
        }

        num = 1;
        cnt = -2;
        IntervalCnt = 0;
        storedSprayPattern = FiringSprayPattern.Nway;
        delay = 0;
        IsInInterval = false;
        isFiringBalls = true;
        IsFiringNear = true;
    }

    public void SetIntervalRatio(float intervalRatio)
    {
        cnt = GameMath.integer((interval * intervalRatio)) - 2;
        StartInterval();
    }

    public bool Update(Vector3 p, float d, float s, float vz, Firing firing, BallAppearance appearance, BulletPool bullets, TurretPool turrets, BallPool balls, int bid, int id)
    {
        if (!SimulationTime.Emit) return true;
        cnt++;
        if (cnt < 0)
            return true;
        int c = cnt % interval;
        int n = 0;
        if (delay == 0)
        {
            if (c > 0)
            {
                IsInInterval = false;
                return !IsMorphed;
            }

            IsInInterval = true;
            n = num;
            StartInterval();
        }
        else
        {
            if (GameMath.integer(((c + delay - 1) / delay)) >= num)
            {
                IsInInterval = false;
                return !IsMorphed;
            }

            IsInInterval = true;
            if (c % delay > 0)
                return true;
            if (c == 0)
                StartInterval();
            n = 1;
        }

        for (int i = 0; i < n; i++)
        {
            if (isFiringBalls)
            {
                FireBall((p).Copy(), d, speed, appearance, balls, turrets, bullets, bid, id);
            }
            else if (p.Z > 0.0f && p.Z < 2.0f)
            {
                Fire((p).Copy(), d + deg, s + speed, vz, firing, bullets, bid);
                if ((storedSprayPattern == FiringSprayPattern.LRAtATime || storedSprayPattern == FiringSprayPattern.LRAtATimeRev) && deg > 0.01f)
                    Fire((p).Copy(), d - deg, s + speed, vz, firing, bullets, bid);
            }

            deg += degVel;
            speed += speedVel;
        }

        return true;
    }

    void Fire(Vector3 p, float d, float s, float vz, Firing firing, BulletPool bullets, int bid)
    {
        if (bullets.RemainingActorNum() < 16)
            return;
        Bullet b = new Bullet { };
        b.Set((p).Copy(), d, s, vz, bid, size, blurLength, blurThick);
        b.IsTop = false;
        b.Firing = (firing).Copy();
        b.Firing.IntervalCnt = IntervalCnt - 1;
        b.NextFiring.IsValid = false;
        _ = bullets.Add(b);
    }

    void FireBall(Vector3 p, float d, float s, BallAppearance appearance, BallPool balls, TurretPool turrets, BulletPool bullets, int bid, int id)
    {
        appearance.Firing.degVel *= -1;
        appearance.NextFiring.degVel *= -1;
        appearance.Firing.IntervalCnt++;
        appearance.NextFiring.IntervalCnt++;
        if (!balls.IsAbleToAdd())
            return;
        Ball b = (appearance.CreateBall((p).Copy(), balls, turrets, bullets, bid, appearance)).Copy();
        b.Movement.BulletId = id;
        b.State.AddMasslessForce(new Vector3 { X = Math.Sin(d) * s, Y = Math.Cos(d) * s, Z = 0 });
        _ = balls.Add(b);
    }

    void StartInterval()
    {
        IntervalCnt++;
        int ic = (IntervalCnt % 2) * 2 - 1;
        speed = baseSpeed - (speedVel * (num - 1) / 2);
        switch (storedSprayPattern)
        {
            case FiringSprayPattern.Nway:
                deg = ic * (baseDegVel * (num - 1)) / 2;
                degVel = -ic * baseDegVel;
                break;
            case FiringSprayPattern.LRAlt:
                degVel = ic * baseDegVel;
                deg = 0;
                break;
            case FiringSprayPattern.LRAltRev:
                degVel = ic * baseDegVel;
                deg = -degVel * (num - 1);
                break;
            case FiringSprayPattern.LRAtATime:
                degVel = baseDegVel;
                deg = 0;
                break;
            case FiringSprayPattern.LRAtATimeRev:
                degVel = -baseDegVel;
                deg = 0;
                deg += -degVel * (num - 1);
                break;
        }
    }

    public Firing Copy()
    {
        return new Firing
        {
            IsValid = IsValid,
            IsMorphed = IsMorphed,
            IsInInterval = IsInInterval,
            IntervalCnt = IntervalCnt,
            IsFiringNear = IsFiringNear,
            num = num,
            interval = interval,
            delay = delay,
            cnt = cnt,
            speed = speed,
            baseSpeed = baseSpeed,
            deg = deg,
            degVel = degVel,
            baseDegVel = baseDegVel,
            storedSprayPattern = storedSprayPattern,
            speedVel = speedVel,
            size = size,
            blurLength = blurLength,
            blurThick = blurThick,
            isFiringBalls = isFiringBalls
        };
    }
}

enum FiringSprayPattern
{
    Nway,
    LRAlt,
    LRAtATime,
    LRAltRev,
    LRAtATimeRev,
}
