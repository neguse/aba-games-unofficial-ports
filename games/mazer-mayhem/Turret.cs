// Copyright 2008 Kenta Cho. Some rights reserved.

class TurretPool : IActorIdListener
{
    const int maxTurretLinkedNum = 10;
    public ActorPool<Turret> pool = new ActorPool<Turret> { Capacity = 128 };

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
        pool.Gc(this);
    }

    public void Update(int id, Vector3 p, float d, float vz, float r)
    {
        int i = id;
        int c = 0;
        while (i >= 0)
        {
            var a = pool.actors[i];
            a.Update(p, d, vz, r);
            i = a.NextId;
            c++;
            if (c >= maxTurretLinkedNum)
                break;
        }
    }

    public void Remove(int id)
    {
        Turret a = pool.actors[id];
        if (a.BulletId >= 0)
            Game.frame.bullets.Remove(a.BulletId);
        pool.Remove(id);
        if (a.NextId >= 0)
            Remove(a.NextId);
    }

    public void Activate(int id)
    {
        int i = id;
        int c = 0;
        while (i >= 0)
        {
            var a = pool.actors[i];
            if (a.BulletId >= 0)
                Game.frame.bullets.Activate(a.BulletId);
            i = a.NextId;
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
            var a = pool.actors[i];
            if (a.BulletId >= 0)
                Game.frame.bullets.Deactivate(a.BulletId);
            i = a.NextId;
            c++;
            if (c >= maxTurretLinkedNum)
                break;
        }
    }

    public void OnIdChanged(int before, int after)
    {
        Game.frame.balls.ChangeTurretId(before, after);
        for (int i = 0; i < pool.actorNum; i++)
        {
            var a = pool.actors[i];
            if (!pool.isRemoved[i] && a.NextId == before)
                a.NextId = after;
        }
    }

    public void ChangeBulletId(int before, int after)
    {
        for (int i = 0; i < pool.actorNum; i++)
        {
            var a = pool.actors[i];
            if (!pool.isRemoved[i] && a.BulletId == before)
                a.BulletId = after;
        }
    }

    public void ClearAll()
    {
        pool.Clear();
    }
}

class Turret
{
    public TurretTurretType Type = TurretTurretType.Aim;
    public int BulletId = 0;
    public int NextId = 0;
    public float Deg = 0;
    public float DegVel = 0;
    public float FiringDeg = 0;
    public float DegOfs = 0;

    public void Update(Vector3 p, float d, float vz, float r)
    {
        var bullets = Game.frame.bullets;
        switch (Type)
        {
            case TurretTurretType.Aim:
                if (BulletId >= 0 && !bullets.IsInFiringInterval(BulletId))
                    Deg = d;
                p = p with { X = p.X + Math.Sin(Deg + DegOfs) * r, Y = p.Y + Math.Cos(Deg + DegOfs) * r };
                if (BulletId >= 0)
                    bullets.UpdateTopBullet(BulletId, p, Deg + FiringDeg, vz);
                break;
            case TurretTurretType.Roll:
                p = p with { X = p.X + Math.Sin(Deg) * r, Y = p.Y + Math.Cos(Deg) * r };
                if (BulletId >= 0)
                    bullets.UpdateTopBullet(BulletId, p, Deg + FiringDeg, vz);
                Deg += DegVel * SimulationTime.Step;
                break;
            case TurretTurretType.AimRoll:
                Deg = d + DegOfs;
                p = p with { X = p.X + Math.Sin(Deg) * r, Y = p.Y + Math.Cos(Deg) * r };
                if (BulletId >= 0)
                    bullets.UpdateTopBullet(BulletId, p, Deg + FiringDeg, vz);
                break;
        }
    }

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
            DegOfs = DegOfs
        };
    }
}

enum TurretTurretType
{
    Aim,
    Roll,
    AimRoll,
}
