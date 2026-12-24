// Copyright 2008 Kenta Cho. Some rights reserved.

class BulletPool : IActorIdListener
{
    const int capacity = 360;
    BlurNormalTextureCubeListShape shape = new BlurNormalTextureCubeListShape { };
    QuadListShape shadowShape = new QuadListShape { };
    Quaternion dirVel = Quaternion.Identity;
    static readonly Vector4 color = new Vector4(0.15f, 0, 0.5f, 0.6f);
    static readonly Vector4 havingCollisionColor = new Vector4(0.5f, 0, 0.5f, 0.1f);
    public ActorPool<Bullet> pool = new ActorPool<Bullet> { Capacity = capacity };

    public void Init()
    {
        shape.BeginAdd(1);
        shape.AddVector3Vector3float(Vector3.Zero, Vector3.Zero, 0.5f);
        shape.EndAdd();
        shadowShape.Initializeintbytebytebytebyte(capacity, 0, 0, 0, 160);
        dirVel = Quaternion.CreateFromYawPitchRoll(0.1f, 0.05f, 0.025f);
    }

    public int Add(Bullet a)
    {
        return pool.Add(a);
    }

    public Bullet Get(int id)
    {
        return pool.Get(id);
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
        pool.Gc(this);
    }

    public void Remove(int id)
    {
        pool.Remove(id);
    }

    public void Update()
    {
        for (int i = 0; i < pool.actorNum; i++)
            if (!pool.isRemoved[i])
                UpdateT(i);
    }

    public void Draw()
    {
        for (int i = 0; i < pool.actorNum; i++)
            if (!pool.isRemoved[i])
                DrawT(pool.actors[i]);
    }

    void UpdateT(int id)
    {
        var frame = Game.frame;
        var a = pool.actors[id];
        if (!a.IsActivated)
            return;
        a.PPos2 = a.Pos2;
        float sp = a.Speed;
        if (a.Cnt < 30)
            sp = sp * a.Cnt / 30;
        a.Pos += a.Vel * sp * SimulationTime.Step;
        a.Pos2 = new Vector2(a.Pos.X, a.Pos.Y);
        a.Cnt += SimulationTime.Step;
        if (!a.IsTop && (a.Pos.Z <= 0 || a.Pos.Z > 2.0f || a.Cnt >= 300 || !frame.field.Contains(a.Pos2) || frame.walls.CheckHit(a.Pos)))
        {
            AddRemovedParticles(a);
            pool.Remove(id);
            return;
        }

        a.HasCollision = (a.Pos.Z <= 2.0f);
        a.Dir *= MmTime.Rotation(dirVel);
        sp *= 20.0f;
        a.BlurVel = new Vector4(a.Vel.X * sp, a.Vel.Y * sp, a.Vel.Z * sp, 0);
        bool v = a.Firing.IsValid;
        if (v && !a.Firing.IsFiringNear)
        {
            if (Vector2.Distance(a.Pos2, frame.player.Pos2) < 24.0f)
                v = false;
        }

        if (v)
        {
            if (!a.Firing.Update(a.Pos, a.Deg, a.Speed, a.Vel.Z, a.NextFiring, a.SubBallAppearance, a.BallId, id))
                pool.Remove(id);
        }
    }

    public bool CheckHit(Vector2 p, float r)
    {
        for (int i = 0; i < pool.actorNum; i++)
        {
            var a = pool.actors[i];
            if (!pool.isRemoved[i] && a.HasCollision && !a.IsTop && Math.Abs(p.X - a.Pos2.X) < 2.0f && Math.Abs(p.Y - a.Pos2.Y) < 2.0f && MathUtil.CheckHitDist(p, a.Pos2, a.PPos2, r))
                return true;
        }

        return false;
    }

    void AddRemovedParticles(Bullet a)
    {
        Particle p = new Particle { };
        float d = Math.Atan2(a.Vel.X, a.Vel.Y);
        Quaternion qd = Quaternion.CreateFromAxisAngle(new Vector3(0, 0, -1), d);
        p.SetFixed(a.Pos, qd, a.Speed * 2, 60, 50, 0, 50, 200, 50, 200, 0.7f);
        _ = Game.frame.addedParticles.Add(p);
    }

    public void Activate(int id)
    {
        pool.actors[id].IsActivated = true;
    }

    public void Deactivate(int id)
    {
        pool.actors[id].IsActivated = false;
    }

    void DrawT(Bullet a)
    {
        if (a.IsTop)
            return;
        var frame = Game.frame;
        frame.BlurColor = a.HasCollision ? havingCollisionColor : color;
        frame.Velocity = a.BlurVel * a.BlurLength;
        frame.BlurThickness = a.BlurThick;
        shape.DrawVector3Quaternionfloat(a.Pos, a.Dir, a.Size);
    }

    public void DrawShadow()
    {
        shadowShape.BeginAdd();
        Vector4 lv = Game.frame.LightVector;
        for (int i = 0; i < pool.actorNum; i++)
        {
            var a = pool.actors[i];
            if (pool.isRemoved[i] || a.IsTop)
                continue;
            float w = 1.0f;
            float lr = a.Pos.Z / lv.Z;
            Vector2 p = new Vector2(a.Pos.X - lv.X * lr, a.Pos.Y - lv.Y * lr);
            w /= (1 + lr * 0.1f);
            shadowShape.Addfloatfloatfloat(p.X - w, p.Y - w, 0);
            shadowShape.Addfloatfloatfloat(p.X - w, p.Y + w, 0);
            shadowShape.Addfloatfloatfloat(p.X + w, p.Y + w, 0);
            shadowShape.Addfloatfloatfloat(p.X + w, p.Y - w, 0);
        }

        shadowShape.EndAdd();
        shadowShape.Draw();
    }

    public void UpdateTopBullet(int id, Vector3 p, float d, float vz)
    {
        var a = pool.actors[id];
        a.Pos = p;
        a.Deg = d;
        a.Vel = a.Vel with { Z = vz };
    }

    public bool IsInFiringInterval(int id)
    {
        return pool.actors[id].Firing.IsInInterval;
    }

    public void ChangeBallId(int before, int after)
    {
        for (int i = 0; i < pool.actorNum; i++)
        {
            var a = pool.actors[i];
            if (!pool.isRemoved[i] && a.BallId == before)
                a.BallId = after;
        }
    }

    public void ChangeToBonus(int ballId)
    {
        for (int i = 0; i < pool.actorNum; i++)
        {
            var a = pool.actors[i];
            if (!pool.isRemoved[i] && a.BallId == ballId && !a.IsTop)
                ChangeToBonusT(i);
        }
    }

    public void ChangeToBonusInRange(Vector3 p, float range)
    {
        for (int i = 0; i < pool.actorNum; i++)
        {
            var a = pool.actors[i];
            if (!pool.isRemoved[i] && !a.IsTop && Vector3.Distance(p, a.Pos) <= range)
                ChangeToBonusT(i);
        }
    }

    public void ChangeToBonusAll()
    {
        for (int i = 0; i < pool.actorNum; i++)
            if (!pool.isRemoved[i] && !pool.actors[i].IsTop)
                ChangeToBonusT(i);
    }

    void ChangeToBonusT(int id)
    {
        var a = pool.actors[id];
        AddRemovedParticles(a);
        float d = Math.Atan2(a.Vel.X, a.Vel.Y);
        Quaternion qd = Quaternion.CreateFromAxisAngle(new Vector3(0, 0, -1), d);
        Bonus b = new Bonus { };
        b.Set(a.Pos, qd, a.Speed, 90);
        _ = Game.frame.addedBonuses.Add(b);
        pool.Remove(id);
    }

    public void RemoveAll()
    {
        for (int i = 0; i < pool.actorNum; i++)
        {
            var a = pool.actors[i];
            if (!pool.isRemoved[i] && !a.IsTop)
            {
                AddRemovedParticles(a);
                pool.Remove(i);
            }
        }
    }

    public void OnIdChanged(int before, int after)
    {
        // Ball.Movement.BulletId は付け替えない (原作のまま)。
        // その番号が見る弾は、移した後に動かないので、所と向きだけを残した弾に替える。
        var moved = pool.actors[after];
        pool.actors[before] = new Bullet { Pos = moved.Pos, Deg = moved.Deg };
        Game.frame.turrets.ChangeBulletId(before, after);
    }

    public void ClearAll()
    {
        pool.Clear();
    }
}

class Bullet
{
    public Vector3 Pos = Vector3.Zero;
    public Vector2 Pos2 = Vector2.Zero;
    public Vector2 PPos2 = Vector2.Zero;
    public Vector3 Vel = Vector3.Zero;
    public float Deg = 0;
    public float Speed = 0;
    public Vector4 BlurVel = Vector4.Zero;
    public Firing Firing = new Firing { };
    public Firing NextFiring = new Firing { };
    public BallAppearance SubBallAppearance = new BallAppearance { };
    public bool IsTop = false;
    public Quaternion Dir = Quaternion.Identity;
    public bool HasCollision = false;
    public float Cnt = 0;
    public int BallId = 0;
    public float Size = 0;
    public float BlurLength = 0;
    public float BlurThick = 0;
    public bool IsActivated = false;

    public void Set(Vector3 p, float d, float s, float vz, int bid, float sz, float bl, float bt)
    {
        Pos = p;
        Pos2 = new Vector2(p.X, p.Y);
        PPos2 = Pos2;
        Deg = d;
        Speed = s;
        float vr = Math.Sqrt(1 - vz * vz);
        Vel = new Vector3(Math.Sin(d) * vr, Math.Cos(d) * vr, vz * vr);
        BallId = bid;
        Size = sz;
        BlurLength = bl;
        BlurThick = bt;
        BlurVel = Vector4.Zero;
        Dir = Quaternion.Identity;
        HasCollision = false;
        Cnt = 0;
        IsActivated = true;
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

    public void Setfloatfloatintintfloatfloatfloat(float rank, float speedRatio, int type, int intervalCnt, float sz, float bl, float bt)
    {
        float r = rank;
        if (type == 3)
            r /= 5;
        float nr = r * (0.3f + Stage.random.NextDouble() * 0.3f);
        r -= nr;
        if (r < 0)
            r = 0;
        float ir = r * (0.5f + Stage.random.NextDouble() * 0.5f);
        float sr = r - ir;
        num = GameMath.integer(Math.Sqrt(nr * 3 + 1));
        baseSpeed = 0.25f + Math.Sqrt(sr * 0.1f);
        baseSpeed *= speedRatio;
        interval = 10 + GameMath.integer(120.0f / Math.Sqrt(ir + 1));
        delay = GameMath.integer(interval * Stage.random.NextDouble() / num);
        degVel = 0;
        deg = 0;
        baseDegVel = Math.PI * Stage.random.NextDouble() / num;
        float svr = Stage.random.NextDouble() * 1.2f;
        speed = 0;
        speedVel = baseSpeed * svr / num;
        int tr = Stage.random.Nextint(6);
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
            default:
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
            default:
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
        baseDegVel = 0;
        degVel = 0;
        deg = 0;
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
        cnt = GameMath.integer(interval * intervalRatio) - 2;
        StartInterval();
    }

    public bool Update(Vector3 p, float d, float s, float vz, Firing firing, BallAppearance appearance, int bid, int id)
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
            if ((c + delay - 1) / delay >= num)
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
                FireBall(p, d, speed, appearance, bid, id);
            }
            else if (p.Z > 0.0f && p.Z < 2.0f)
            {
                Fire(p, d + deg, s + speed, vz, firing, bid);
                if ((storedSprayPattern == FiringSprayPattern.LRAtATime || storedSprayPattern == FiringSprayPattern.LRAtATimeRev) && deg > 0.01f)
                    Fire(p, d - deg, s + speed, vz, firing, bid);
            }

            deg += degVel;
            speed += speedVel;
        }

        return true;
    }

    void Fire(Vector3 p, float d, float s, float vz, Firing firing, int bid)
    {
        var bullets = Game.frame.bullets;
        if (bullets.RemainingActorNum() < 16)
            return;
        Bullet b = new Bullet { };
        b.Set(p, d, s, vz, bid, size, blurLength, blurThick);
        b.IsTop = false;
        b.Firing = firing.Copy();
        b.Firing.IntervalCnt = IntervalCnt - 1;
        _ = bullets.Add(b);
    }

    void FireBall(Vector3 p, float d, float s, BallAppearance appearance, int bid, int id)
    {
        var balls = Game.frame.balls;
        appearance.Firing.degVel *= -1;
        appearance.NextFiring.degVel *= -1;
        appearance.Firing.IntervalCnt++;
        appearance.NextFiring.IntervalCnt++;
        if (!balls.IsAbleToAdd())
            return;
        Ball b = appearance.CreateBall(p, bid, appearance);
        b.Movement.BulletId = id;
        b.State.AddMasslessForce(new Vector3(Math.Sin(d) * s, Math.Cos(d) * s, 0));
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
