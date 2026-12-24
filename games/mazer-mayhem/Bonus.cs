// Copyright 2008 Kenta Cho. Some rights reserved.

class BonusPool
{
    public static readonly Random random = new Random { };
    BlurNormalTextureCubeListShape shape = new BlurNormalTextureCubeListShape { };
    Quaternion dirVel = Quaternion.Identity;
    public ActorPool<Bonus> pool = new ActorPool<Bonus> { Capacity = 360 };

    public static void SetRandomSeed(int s)
    {
        random.SetSeed(s);
    }

    public void Init()
    {
        shape.BeginAdd(4);
        shape.AddVector3Vector3float(new Vector3(-1, -1, -1), Vector3.Zero, 1);
        shape.AddVector3Vector3float(new Vector3(1, 1, -1), Vector3.Zero, 1);
        shape.AddVector3Vector3float(new Vector3(-1, 1, 1), Vector3.Zero, 1);
        shape.AddVector3Vector3float(new Vector3(1, -1, 1), Vector3.Zero, 1);
        shape.EndAdd();
        dirVel = Quaternion.CreateFromYawPitchRoll(-0.0125f, 0.025f, -0.05f);
    }

    public int Length()
    {
        return pool.Length();
    }

    public void Gc()
    {
        pool.Gc(null);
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
        var player = Game.frame.player;
        var a = pool.actors[id];
        a.Cnt -= SimulationTime.Step;
        if (a.Cnt <= 0)
        {
            pool.Remove(id);
            return;
        }

        a.Vel *= SimulationTime.Decay(0.98f);
        a.Vel = a.Vel with { Z = a.Vel.Z - 0.02f * SimulationTime.Step };
        a.Pos += a.Vel * SimulationTime.Step;
        if (a.Pos.Z < 1 && a.Vel.Z < 0)
            a.Vel = a.Vel with { Z = a.Vel.Z * -1 };
        float d = Math.Abs(player.Pos.X - a.Pos.X) + Math.Abs(player.Pos.Y - a.Pos.Y) + 1.0f;
        if (a.InhauledCnt > 0 && player.IsStarted())
        {
            a.InhauledCnt += SimulationTime.Step;
            a.Pos += (player.Pos - a.Pos) * MmTime.Follow(a.InhauledCnt * 0.01f);
            if (d < 5.0f)
            {
                player.GetBonus(a.Pos);
                pool.Remove(id);
                return;
            }
        }
        else if (d < 25.0f)
        {
            a.InhauledCnt = 1;
        }

        a.Dir *= MmTime.Rotation(dirVel);
        a.BlurVel += (a.Vel - a.BlurVel) * SimulationTime.Blend(0.1f);
    }

    void DrawT(Bonus a)
    {
        float sz = 0.5f;
        if (a.Cnt < 30)
            sz = sz * a.Cnt / 30.0f;
        Game.frame.Velocity = Vector4.FromVector3(a.BlurVel, 0) * 20;
        shape.DrawVector3Quaternionfloat(a.Pos, a.Dir, sz);
    }

    public void ClearAll()
    {
        pool.Clear();
    }
}

class Bonus
{
    public Vector3 Pos = Vector3.Zero;
    public Vector3 Vel = Vector3.Zero;
    public Quaternion Dir = Quaternion.Identity;
    public float Cnt = 0;
    public Vector3 BlurVel = Vector3.Zero;
    public float InhauledCnt = 0;

    public void Set(Vector3 p, Quaternion d, float s, int c)
    {
        Pos = p;
        float yaw = BonusPool.random.NextDouble() * 0.2f - 0.1f;
        float pitch = BonusPool.random.NextDouble() * 0.2f - 0.1f;
        float roll = BonusPool.random.NextDouble() * 0.2f - 0.1f;
        Quaternion pd = d * Quaternion.CreateFromYawPitchRoll(yaw, pitch, roll);
        Vector3 speedVct = new Vector3(0, 1, 0);
        Vel = Vector3.TransformVector3Quaternion(speedVct, pd);
        Vel *= s;
        Dir = Quaternion.Identity;
        Cnt = c;
        BlurVel = Vector3.Zero;
        InhauledCnt = 0;
    }
}
