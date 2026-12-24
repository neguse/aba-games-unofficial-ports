// Copyright 2008 Kenta Cho. Some rights reserved.

class GrenadePool
{
    const int capacity = 8;
    BlurNormalTextureCubeListShape shape = new BlurNormalTextureCubeListShape { };
    QuadListShape burstShape = new QuadListShape { };
    Quaternion dirVel = Quaternion.Identity;
    ActorPool<Grenade> pool = new ActorPool<Grenade> { Capacity = capacity };

    public void Init()
    {
        shape = BallShape.CreateShape();
        burstShape.Initializeintbytebytebytebyte(capacity * 4 * 24, 200, 50, 0, 0);
        dirVel = Quaternion.CreateFromYawPitchRoll(0.025f, 0.05f, -0.0125f);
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
        pool.Gc(null);
    }

    public void Draw()
    {
        for (int i = 0; i < pool.actorNum; i++)
            if (!pool.isRemoved[i])
                DrawT(pool.actors[i]);
    }

    public void Update()
    {
        burstShape.BeginAdd();
        for (int i = 0; i < pool.actorNum; i++)
            if (!pool.isRemoved[i])
                UpdateT(i);
        burstShape.EndAdd();
    }

    void UpdateT(int id)
    {
        var a = pool.actors[id];
        if (a.BurstCnt > 0)
        {
            a.BurstCnt += SimulationTime.Step;
            if (a.BurstCnt > 20)
            {
                pool.Remove(id);
                return;
            }

            if (SimulationTime.Emit) Game.frame.balls.CheckHitGrenade(a.Pos2, 6.0f + a.BurstCnt * 0.5f);
            AddBurst(a.Pos2, 4.0f, 6, a.BurstCnt / 10.0f);
            AddBurst(a.Pos2, 8.0f, 8, (a.BurstCnt - 5) / 10.0f);
            AddBurst(a.Pos2, 12.0f, 10, (a.BurstCnt - 10) / 10.0f);
        }
        else
        {
            a.Pos += a.Vel * SimulationTime.Step;
            a.Vel *= SimulationTime.Decay(0.98f);
            if (a.Pos.Z <= 0)
            {
                a.BurstCnt = 1;
                a.Pos = a.Pos with { Z = 0 };
                a.Pos2 = new Vector2(a.Pos.X, a.Pos.Y);
                Game.frame.bullets.ChangeToBonusInRange(a.Pos, 12.5f);
                Game.frame.sound.PlaySe("Grenade");
                return;
            }

            a.Vel = a.Vel with { Z = a.Vel.Z - 0.05f * SimulationTime.Step };
            a.Dir *= MmTime.Rotation(dirVel);
            a.BlurVel += (a.Vel - a.BlurVel) * SimulationTime.Blend(0.1f);
        }
    }

    void AddBurst(Vector2 p, float r, int n, float c)
    {
        if (c <= 0 || c >= 1)
            return;
        float h = c < 0.5f ? c * 2 : 2 - c * 2;
        float d = 0;
        h *= 3.0f;
        for (int i = 0; i < n; i++)
        {
            Vector3 p3 = new Vector3(p.X + Math.Sin(d) * r, p.Y + Math.Cos(d) * r, 0);
            DrawPillar(p3.X, p3.Y, h);
            if (SimulationTime.Emit)
            {
                Particle pt = new Particle { };
                pt.Set(p3, Quaternion.CreateFromYawPitchRoll(0, 0.5f, -d), 2, 20, 50, 0, 0, 250, 150, 50, 0.5f);
                _ = Game.frame.addedParticles.Add(pt);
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
        burstShape.Addfloatfloatfloatfloat(x1, y1, 0, 1);
        burstShape.Addfloatfloatfloatfloat(x2, y2, 0, 1);
        burstShape.Addfloatfloatfloatfloat(x2, y2, z, 0);
        burstShape.Addfloatfloatfloatfloat(x1, y1, z, 0);
    }

    void DrawT(Grenade a)
    {
        if (a.BurstCnt > 0)
            return;
        Game.frame.Velocity = Vector4.FromVector3(a.BlurVel, 0) * 3;
        shape.DrawVector3Quaternion(a.Pos, a.Dir);
    }

    public void DrawBurst()
    {
        burstShape.Draw();
    }

    public void ClearAll()
    {
        pool.Clear();
    }
}

class Grenade
{
    public Vector3 Pos = Vector3.Zero;
    public Vector2 Pos2 = Vector2.Zero;
    public Vector3 Vel = Vector3.Zero;
    public Quaternion Dir = Quaternion.Identity;
    public Vector3 BlurVel = Vector3.Zero;
    public float BurstCnt = 0;

    public void Set(Vector3 p, Vector2 v, float deg)
    {
        Pos = p;
        Vel = new Vector3(v.X * 3.5f + Math.Sin(deg) * 1.5f, v.Y * 3.5f + Math.Cos(deg) * 1.5f, 1.0f);
        Dir = Quaternion.Identity;
        BlurVel = Vector3.Zero;
        BurstCnt = 0;
    }
}
