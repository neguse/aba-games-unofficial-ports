// Copyright 2008 Kenta Cho. Some rights reserved.

class TurretPool : IActorIdListener
{
    const int maxTurretLinkedNum = 10;
    // TODO(tcs): give bullets a value
    BulletPool bullets;
    // TODO(tcs): give balls a value
    BallPool balls;
    // TODO(tcs): give pool a value
    public ActorPool<Turret> pool;
    // TODO(tcs): give actors a value
    public List<Turret> actors;
    public static TurretPool Make(int n, BulletPool bullets)
    {
        var turretPool = new TurretPool { };
        turretPool.pool = ActorPool<Turret>.Make(n, () => new Turret { }, turretPool);
        turretPool.actors = turretPool.pool.actors;
        turretPool.bullets = bullets;
        return turretPool;
    }

    public int Add(Turret a)
    {
        return pool.Add(a);
    }

    public bool IsAbleToAdd()
    {
        return pool.IsAbleToAdd();
    }

    public void Gc()
    {
        pool.Gc();
    }

    public void SetParams(BallPool balls)
    {
        this.balls = balls;
    }

    public void Update(int id, Vector3 p, float d, float vz, float r)
    {
        int i = id;
        int c = 0;
        while (i >= 0)
        {
            actors[(i)].Update((p).Copy(), d, vz, r, bullets, balls);
            i = actors[(i)].NextId;
            c++;
            if (c >= maxTurretLinkedNum)
                break;
        }
    }

    public void Removeint(int id)
    {
        Turret a = (actors[(id)]).Copy();
        if (a.BulletId >= 0)
            bullets.Removeint(a.BulletId);
        pool.Removeint(id);
        if (a.NextId >= 0)
            Removeint(a.NextId);
    }

    public void Activate(int id)
    {
        int i = id;
        int c = 0;
        while (i >= 0)
        {
            if (actors[(i)].BulletId >= 0)
                bullets.Activate(actors[(i)].BulletId);
            i = actors[(i)].NextId;
            c++;
            if (c >= maxTurretLinkedNum)
                break;
        }
    }

    public void Deactivate(int id)
    {
        int i = id;
        int c = 0;
        while (i >= 0)
        {
            if (actors[(i)].BulletId >= 0)
                bullets.Deactivate(actors[(i)].BulletId);
            i = actors[(i)].NextId;
            c++;
            if (c >= maxTurretLinkedNum)
                break;
        }
    }

    public void SetNextBallId(int id, int tc, int nid)
    {
        if (tc > 0)
            SetNextBallId(actors[(id)].NextId, tc - 1, nid);
        else
            actors[(id)].NextBallId = nid;
    }

    public void OnIdChanged(int before, int after)
    {
        balls.ChangeTurretId(before, after);
        ChangeTurretId(before, after);
    }

    public void ChangeBulletId(int before, int after)
    {
        // TODO(tcs): a lambda is one expression: a loop, or data that is given back
        pool.ForEach((Turret a) =>
        {
            if (a.BulletId == before)
            {
                a.BulletId = after;
                return;
            }
        });
    }

    void ChangeTurretId(int before, int after)
    {
        // TODO(tcs): a lambda is one expression: a loop, or data that is given back
        pool.ForEach((Turret a) =>
        {
            if (a.NextId == before)
            {
                a.NextId = after;
                return;
            }
        });
    }

    public void ClearAll()
    {
        pool.Clear();
        for (int i = 0; i < actors.Count; i++)
            actors[(i)].Clear();
    }
}

class Turret : Actor<Turret>
{
    public TurretTurretType Type = TurretTurretType.Aim;
    public int BulletId = 0;
    public int NextId = 0;
    public float Deg = 0;
    public float DegVel = 0;
    public float FiringDeg = 0;
    public float DegOfs = 0;
    public int NextBallId = 0;
    int storedId = 0;
    public void Clear()
    {
        Type = TurretTurretType.Aim;
        BulletId = -1;
        NextId = -1;
        {
            DegOfs = 0;
            FiringDeg = DegOfs;
            DegVel = FiringDeg;
            Deg = DegVel;
        }

        NextBallId = -1;
        storedId = -1;
    }

    public void Update(Vector3 p, float d, float vz, float r, BulletPool bullets, BallPool balls)
    {
        switch (Type)
        {
            case TurretTurretType.Aim:
                if (BulletId >= 0 && !bullets.IsInFiringInterval(BulletId))
                    Deg = d;
                p.X += Math.Sin(Deg + DegOfs) * r;
                p.Y += Math.Cos(Deg + DegOfs) * r;
                if (BulletId >= 0)
                    bullets.UpdateTopBullet(BulletId, (p).Copy(), Deg + FiringDeg, vz);
                break;
            case TurretTurretType.Roll:
                p.X += Math.Sin(Deg) * r;
                p.Y += Math.Cos(Deg) * r;
                if (BulletId >= 0)
                    bullets.UpdateTopBullet(BulletId, (p).Copy(), Deg + FiringDeg, vz);
                Deg += DegVel * SimulationTime.Step;
                break;
            case TurretTurretType.AimRoll:
                Deg = d + DegOfs;
                p.X += Math.Sin(Deg) * r;
                p.Y += Math.Cos(Deg) * r;
                if (BulletId >= 0)
                    bullets.UpdateTopBullet(BulletId, (p).Copy(), Deg + FiringDeg, vz);
                break;
        }

        if (NextBallId >= 0)
            balls.ResolveSpringConstraint(NextBallId, (p).Copy(), r);
    }

    public int GetId(){return storedId;}
public void SetId(int value){storedId=value;}

    public Turret Copy()
    {
        return new Turret
        {
            Type = Type,
            BulletId = BulletId,
            NextId = NextId,
            Deg = Deg,
            DegVel = DegVel,
            FiringDeg = FiringDeg,
            DegOfs = DegOfs,
            NextBallId = NextBallId,
            storedId = storedId
        };
    }

    public Turret CopyActor()
    {
        return Copy();
    }
}

enum TurretTurretType
{
    Aim,
    Roll,
    AimRoll,
}
