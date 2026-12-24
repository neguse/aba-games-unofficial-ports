// Copyright 2008 Kenta Cho. Some rights reserved.

class GrenadePool
{
    public required MmFrame Frame;
    public required BallPool Balls;
    public required ParticlePool Particles;
    public required BulletPool Bullets;
    public required Sound Sound;
    public required BlurNormalTextureCubeListShape Shape;
    public required QuadListShape BurstShape;
    Quaternion dirVel = new Quaternion { };
    Vector4 bv = new Vector4 { };
    public required ActorPool<Grenade> pool;
    public required List<Grenade> actors;
    public static GrenadePool Make(int n, MmFrame frame, BallPool balls, ParticlePool particles, BulletPool bullets, Sound sound)
    {
        var itsPool = ActorPool<Grenade>.Make(n, () => new Grenade { }, null);
        var shape = BallShape.CreateShape(frame);
        var burstShape = QuadListShape.Make(frame);
        burstShape.Initializeintbytebytebytebyte(n * 4 * 24, 200, 50, 0, 0);
        return new GrenadePool
        {
            pool = itsPool,
            actors = itsPool.actors,
            Frame = frame,
            Balls = balls,
            Particles = particles,
            Bullets = bullets,
            Sound = sound,
            Shape = shape,
            BurstShape = burstShape,
            dirVel = (Quaternion.CreateFromYawPitchRoll(0.025f, 0.05f, -0.0125f)).Copy(),
        };
    }

    public int Add(Grenade a)
    {
        return pool.Add(a);
    }

    public int Length()
    {
        return pool.Length();
    }

    public void Gc()
    {
        pool.Gc();
    }

    public void Draw()
    {
        // TODO(tcs): a lambda is one expression: a loop, or data that is given back
        pool.ForEach((Grenade a) =>
        {
            DrawT(a);
        });
    }

    public void Update()
    {
        BurstShape.BeginAdd();
        // TODO(tcs): a lambda is one expression: a loop, or data that is given back
        pool.ForEach((Grenade a) =>
        {
            UpdateT(a);
        });
        BurstShape.EndAdd();
    }

    public void UpdateT(Grenade a)
    {
        if (a.BurstCnt > 0)
        {
            a.BurstCnt += SimulationTime.Step;
            if (a.BurstCnt > 20)
            {
                pool.RemoveT(a);
                return;
            }

            if (SimulationTime.Emit) Balls.CheckHitGrenade((a.Pos2).Copy(), 6.0f + a.BurstCnt * 0.5f);
            DrawBurstVector2floatintfloat((a.Pos2).Copy(), 4.0f, 6, a.BurstCnt / 10.0f);
            DrawBurstVector2floatintfloat((a.Pos2).Copy(), 8.0f, 8, (a.BurstCnt - 5) / 10.0f);
            DrawBurstVector2floatintfloat((a.Pos2).Copy(), 12.0f, 10, (a.BurstCnt - 10) / 10.0f);
        }
        else
        {
            a.Pos += a.Vel * SimulationTime.Step;
            a.Vel *= SimulationTime.Decay(0.98f);
            if (a.Pos.Z <= 0)
            {
                a.BurstCnt = 1;
                a.Pos.Z = 0;
                a.Pos2.X = a.Pos.X;
                a.Pos2.Y = a.Pos.Y;
                Bullets.ChangeToBonusInRange((a.Pos).Copy(), 12.5f);
                Sound.PlaySe("Grenade");
                return;
            }

            a.Vel.Z -= 0.05f * SimulationTime.Step;
            a.Dir *= MmTime.Rotation(dirVel);
            a.BlurVel += (a.Vel - a.BlurVel) * SimulationTime.Blend(0.1f);
        }
    }

    void DrawBurstVector2floatintfloat(Vector2 p, float r, int n, float c)
    {
        float h = 0;
        if (c <= 0 || c >= 1)
            return;
        else if (c < 0.5f)
            h = c * 2;
        else
            h = 2 - c * 2;
        float d = 0;
        h *= 3.0f;
        Particle pt = new Particle { };
        Vector3 p3 = new Vector3 { };
        for (int i = 0; i < n; i++)
        {
            p3.X = p.X + Math.Sin(d) * r;
            p3.Y = p.Y + Math.Cos(d) * r;
            DrawPillar(p3.X, p3.Y, h);
            if (SimulationTime.Emit)
            {
                pt.Set((p3).Copy(), (Quaternion.CreateFromYawPitchRoll(0, 0.5f, -d)).Copy(), 2, 20, 50, 0, 0, 250, 150, 50, 0.5f);
                _ = Particles.Add(pt);
            }
            d += Math.PI * 2 / n;
        }
    }

    void DrawPillar(float x, float y, float h)
    {
        DrawSquare(x - h, y - h, x + h, y - h, h * 3);
        DrawSquare(x + h, y - h, x + h, y + h, h * 3);
        DrawSquare(x + h, y + h, x - h, y + h, h * 3);
        DrawSquare(x - h, y + h, x - h, y - h, h * 3);
    }

    void DrawSquare(float x1, float y1, float x2, float y2, float z)
    {
        BurstShape.Addfloatfloatfloatfloat(x1, y1, 0, 1);
        BurstShape.Addfloatfloatfloatfloat(x2, y2, 0, 1);
        BurstShape.Addfloatfloatfloatfloat(x2, y2, z, 0);
        BurstShape.Addfloatfloatfloatfloat(x1, y1, z, 0);
    }

    public void DrawT(Grenade a)
    {
        if (a.BurstCnt > 0)
            return;
        bv.X = a.BlurVel.X;
        bv.Y = a.BlurVel.Y;
        bv.Z = a.BlurVel.Z;
        // TODO(tcs): Velocity is a method now: set it with a method of its own
        Frame.Velocity() = (bv * 3).Copy();
        Shape.DrawVector3Quaternion((a.Pos).Copy(), (a.Dir).Copy());
    }

    public void DrawBurst()
    {
        BurstShape.Draw();
    }

    public void ClearAll()
    {
        pool.Clear();
        for (int i = 0; i < actors.Count; i++)
            actors[(i)].Clear();
    }
}

class Grenade : Actor<Grenade>
{
    public Vector3 Pos = new Vector3 { };
    public Vector2 Pos2 = new Vector2 { };
    public Vector3 Vel = new Vector3 { };
    public Quaternion Dir = new Quaternion { };
    public Vector3 BlurVel = new Vector3 { };
    public float BurstCnt = 0;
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

        Dir = (Quaternion.Identity()).Copy();
        {
            BlurVel.Z = 0;
            BlurVel.Y = BlurVel.Z;
            BlurVel.X = BlurVel.Y;
        }

        BurstCnt = 0;
        storedId = -1;
    }

    public void Set(Vector3 p, Vector2 v, float deg)
    {
        Pos = (p).Copy();
        Vel.X = v.X * 3.5f + Math.Sin(deg) * 1.5f;
        Vel.Y = v.Y * 3.5f + Math.Cos(deg) * 1.5f;
        Vel.Z = 1.0f;
        Dir = (Quaternion.Identity()).Copy();
        {
            BlurVel.Z = 0;
            BlurVel.Y = BlurVel.Z;
            BlurVel.X = BlurVel.Y;
        }

        BurstCnt = 0;
    }

    public int GetId(){return storedId;}
public void SetId(int value){storedId=value;}

    public Grenade Copy()
    {
        return new Grenade
        {
            Pos = Pos.Copy(),
            Pos2 = Pos2.Copy(),
            Vel = Vel.Copy(),
            Dir = Dir.Copy(),
            BlurVel = BlurVel.Copy(),
            BurstCnt = BurstCnt,
            storedId = storedId
        };
    }

    public Grenade CopyActor()
    {
        return Copy();
    }
}
