// Copyright 2008 Kenta Cho. Some rights reserved.

class ShotPool
{
    const float WIDTH = 0.3f;
    public required MmFrame Frame;
    public required Field Field;
    public required BallPool Balls;
    public required WallPool Walls;
    public required ParticlePool Particles;
    public required BonusPool Bonuses;
    public required Player Player;
    public required Sound Sound;
    public required TriangleListShape Shape;
    Matrix vertexRotate = new Matrix { };
    public required ActorPool<Shot> pool;
    public required List<Shot> actors;
    public static ShotPool Make(int n, MmFrame frame, Field field, BallPool balls, WallPool walls, ParticlePool particles, BonusPool bonuses, Player player, Sound sound)
    {
        var itsPool = ActorPool<Shot>.Make(n, () => new Shot { }, null);
        var shape = TriangleListShape.Make(frame);
        shape.Initializeint(n * 8);
        return new ShotPool
        {
            pool = itsPool,
            actors = itsPool.actors,
            Frame = frame,
            Field = field,
            Balls = balls,
            Walls = walls,
            Particles = particles,
            Bonuses = bonuses,
            Player = player,
            Sound = sound,
            Shape = shape,
            vertexRotate = (Matrix.CreateFromAxisAngle(new Vector3 { X = 0, Y = 1, Z = 0 }, Math.PI * 2 / 4)).Copy(),
        };
    }

    public int Add(Shot a)
    {
        return pool.Add(a);
    }

    public void Gc()
    {
        pool.Gc();
    }

    public int Length()
    {
        return pool.Length();
    }

    public void Update()
    {
        Shape.BeginAdd();
        // TODO(tcs): a lambda is one expression: a loop, or data that is given back
        pool.ForEach((Shot a) =>
        {
            UpdateT(a);
        });
        Shape.EndAdd();
    }

    public void UpdateT(Shot a)
    {
        a.Pos += a.Vel * SimulationTime.Step;
        a.Pos2.X = a.Pos.X;
        a.Pos2.Y = a.Pos.Y;
        if (!Field.ContainsInner((a.Pos2).Copy()))
        {
            pool.RemoveT(a);
            return;
        }

        if (Walls.CheckHit((a.Pos).Copy()))
        {
            Particle p = new Particle { };
            float d = Math.Atan2(a.Pos.X - Walls.HitPos().X, a.Pos.Y - Walls.HitPos().Y);
            d = MathUtil.NormalizeDeg((a.Deg + Math.PI) - d) / 2 + d;
            Quaternion qd = (Quaternion.CreateFromAxisAngle(new Vector3 { X = 0, Y = 0, Z = -1 }, d)).Copy();
            p.Set((a.Pos).Copy(), (qd).Copy(), a.Speed * 0.5f, 30, 0, 0, 50, 50, 50, 200, 0.15f);
            for (int i = 0; i < 3; i++)
                _ = Particles.Add(p);
            pool.RemoveT(a);
            return;
        }

        int bid = Balls.CheckHitShot((a.Pos2).Copy(), 1.0f);
        if (bid >= 0)
        {
            Particle p = new Particle { };
            float d = Math.Atan2(a.Pos.X - Balls.Get(bid).Pos2.X, a.Pos.Y - Balls.Get(bid).Pos2.Y);
            d = MathUtil.NormalizeDeg((a.Deg + Math.PI) - d) / 2 + d;
            Quaternion qd = (Quaternion.CreateFromAxisAngle(new Vector3 { X = 0, Y = 0, Z = -1 }, d)).Copy();
            p.Set((a.Pos).Copy(), (qd).Copy(), a.Speed, 40, 250, 150, 150, 250, 100, 100, 0.3f);
            for (int i = 0; i < 5; i++)
                _ = Particles.Add(p);
            if (Player.IsInHyper())
            {
                Bonus b = new Bonus { };
                b.Set((a.Pos).Copy(), (qd).Copy(), 0.5f, 60);
                _ = Bonuses.Add(b);
            }

            Balls.AddDamageintVector3float(bid, (a.Vel).Copy(), 1.0f);
            Player.AddScoreint(1);
            Sound.PlaySe("Hit");
            pool.RemoveT(a);
            return;
        }

        a.BlurVel += (a.Vel - a.BlurVel) * SimulationTime.Blend(0.1f);
        AddShape(a);
    }

    void AddShape(Shot a)
    {
        int r = 0;
        int g = 0;
        int b = 0;
        Vector3 bv = new Vector3 { X = WIDTH, Y = 0, Z = 0 };
        if (Player.IsInHyper())
        {
            r = 255;
            g = 50;
            b = 50;
            bv.X *= 2.0f;
        }
        else
        {
            {
                b = 50;
                g = b;
                r = g;
            }
        }

        Vector3 v1 = new Vector3 { };
        Vector3 v2 = new Vector3 { };
        Quaternion qd = (Quaternion.CreateFromAxisAngle(new Vector3 { X = 0, Y = 0, Z = 1 }, -a.Deg)).Copy();
        v2 = (Vector3.TransformVector3Quaternion((bv).Copy(), (qd).Copy())).Copy();
        Vector3 tp = (a.Pos - a.BlurVel * 10).Copy();
        for (int i = 0; i < 4; i++)
        {
            v1 = (v2).Copy();
            bv = (Vector3.TransformVector3Matrix((bv).Copy(), (vertexRotate).Copy())).Copy();
            v2 = (Vector3.TransformVector3Quaternion((bv).Copy(), (qd).Copy())).Copy();
            Shape.AddVector3bytebytebytebyte((a.Pos + v1).Copy(), 200, 200, 200, 150);
            Shape.AddVector3bytebytebytebyte((a.Pos + v2).Copy(), 200, 200, 200, 150);
            Shape.AddVector3bytebytebytebyte((tp).Copy(), 200, 200, 200, 0);
            Shape.AddVector3bytebytebytebyte((a.Pos + v1 * 2).Copy(), r, g, b, 100);
            Shape.AddVector3bytebytebytebyte((a.Pos + v2 * 2).Copy(), r, g, b, 100);
            Shape.AddVector3bytebytebytebyte((tp).Copy(), r, g, b, 0);
        }
    }

    public void Draw()
    {
        Shape.Draw();
    }

    public void ClearAll()
    {
        pool.Clear();
        for (int i = 0; i < actors.Count; i++)
            actors[(i)].Clear();
    }
}

class Shot : Actor<Shot>
{
    public Vector3 Pos = new Vector3 { };
    public Vector2 Pos2 = new Vector2 { };
    public Vector3 Vel = new Vector3 { };
    public float Deg = 0;
    public float Speed = 0;
    public Vector3 BlurVel = new Vector3 { };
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
            Vel.Z = 0;
            Vel.Y = Vel.Z;
            Vel.X = Vel.Y;
        }

        Deg = 0;
        Speed = 1.0f;
        {
            BlurVel.Z = 0;
            BlurVel.Y = BlurVel.Z;
            BlurVel.X = BlurVel.Y;
        }

        storedId = -1;
    }

    public void Set(Vector3 p, float d, float s)
    {
        Pos = (p).Copy();
        Pos2.X = p.X;
        Pos2.Y = p.Y;
        Deg = d;
        Speed = s;
        Vel.X = Math.Sin(d) * s;
        Vel.Y = Math.Cos(d) * s;
        {
            BlurVel.Z = 0;
            BlurVel.Y = BlurVel.Z;
            BlurVel.X = BlurVel.Y;
        }
    }

    public int GetId(){return storedId;}
public void SetId(int value){storedId=value;}

    public Shot Copy()
    {
        return new Shot
        {
            Pos = Pos.Copy(),
            Pos2 = Pos2.Copy(),
            Vel = Vel.Copy(),
            Deg = Deg,
            Speed = Speed,
            BlurVel = BlurVel.Copy(),
            storedId = storedId
        };
    }

    public Shot CopyActor()
    {
        return Copy();
    }
}
