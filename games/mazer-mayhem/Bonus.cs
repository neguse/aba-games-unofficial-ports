// Copyright 2008 Kenta Cho. Some rights reserved.

class BonusPool
{
    // TODO(tcs): give Random a value
    public static Random Random;
    // TODO(tcs): give frame a value
    MmFrame frame;
    // TODO(tcs): give player a value
    Player player;
    // TODO(tcs): give shape a value
    BlurNormalTextureCubeListShape shape;
    Quaternion dirVel = new Quaternion { };
    Vector4 bv = new Vector4 { };
    public static void SetRandomSeed(Int32 s)
    {
        Random = Random.Make(s);
    }

    public required ActorPool<Bonus> pool;
    public required List<Bonus> actors;
    public static BonusPool Make(int n, MmFrame frame, Player player)
    {
        var itsPool = ActorPool<Bonus>.Make(n, () => new Bonus { }, null);
        var bonusPool = new BonusPool { pool = itsPool, actors = itsPool.actors };
        if (frame != null)
        {
            bonusPool.frame = frame;
            bonusPool.player = player;
            bonusPool.shape = BlurNormalTextureCubeListShape.Make(frame);
            bonusPool.shape.BeginAdd(4);
            bonusPool.shape.AddVector3Vector3float(new Vector3 { X = -1, Y = -1, Z = -1 }, (Vector3.Zero()).Copy(), 1);
            bonusPool.shape.AddVector3Vector3float(new Vector3 { X = 1, Y = 1, Z = -1 }, (Vector3.Zero()).Copy(), 1);
            bonusPool.shape.AddVector3Vector3float(new Vector3 { X = -1, Y = 1, Z = 1 }, (Vector3.Zero()).Copy(), 1);
            bonusPool.shape.AddVector3Vector3float(new Vector3 { X = 1, Y = -1, Z = 1 }, (Vector3.Zero()).Copy(), 1);
            bonusPool.shape.EndAdd();
        }
        bonusPool.dirVel = (Quaternion.CreateFromYawPitchRoll(-0.0125f, 0.025f, -0.05f)).Copy();
        return bonusPool;
    }

    public int Add(Bonus a)
    {
        return pool.Add(a);
    }

    public void AddTo(BonusPool p)
    {
        pool.AddTo(p.pool);
    }

    public int Length()
    {
        return pool.Length();
    }

    public void Gc()
    {
        pool.Gc();
    }

    public void Update()
    {
        // TODO(tcs): a lambda is one expression: a loop, or data that is given back
        pool.ForEach((Bonus a) =>
        {
            UpdateT(a);
        });
    }

    public void Draw()
    {
        // TODO(tcs): a lambda is one expression: a loop, or data that is given back
        pool.ForEach((Bonus a) =>
        {
            DrawT(a);
        });
    }

    public void RemoveT(Bonus a)
    {
        pool.Removeint(a.GetId());
    }

    public void UpdateT(Bonus a)
    {
        a.Cnt -= SimulationTime.Step;
        if (a.Cnt <= 0)
        {
            RemoveT(a);
            return;
        }

        a.Vel *= SimulationTime.Decay(0.98f);
        a.Vel.Z -= 0.02f * SimulationTime.Step;
        a.Pos += a.Vel * SimulationTime.Step;
        if (a.Pos.Z < 1 && a.Vel.Z < 0)
            a.Vel.Z *= -1;
        float d = Math.Abs(player.Pos().X - a.Pos.X) + Math.Abs(player.Pos().Y - a.Pos.Y) + 1.0f;
        if (a.InhauledCnt > 0 && player.IsStarted())
        {
            a.InhauledCnt += SimulationTime.Step;
            a.Pos += (player.Pos() - a.Pos) * MmTime.Follow(a.InhauledCnt * 0.01f);
            if (d < 5.0f)
            {
                player.GetBonus((a.Pos).Copy());
                RemoveT(a);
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

    public void DrawT(Bonus a)
    {
        float sz = 0.5f;
        if (a.Cnt < 30)
            sz = sz * a.Cnt / 30.0f;
        bv.X = a.BlurVel.X;
        bv.Y = a.BlurVel.Y;
        bv.Z = a.BlurVel.Z;
        // TODO(tcs): Velocity is a method now: set it with a method of its own
        frame.Velocity() = (bv * 20).Copy();
        shape.DrawVector3Quaternionfloat((a.Pos).Copy(), (a.Dir).Copy(), sz);
    }

    public void ClearAll()
    {
        pool.Clear();
        for (int i = 0; i < actors.Count; i++)
            actors[(i)].Clear();
    }
}

class Bonus : Actor<Bonus>
{
    public Vector3 Pos = new Vector3 { };
    public Vector3 Vel = new Vector3 { };
    public Quaternion Dir = new Quaternion { };
    public float Cnt = 0;
    public Vector3 BlurVel = new Vector3 { };
    public float InhauledCnt = 0;
    int storedId = 0;
    public void Clear()
    {
        {
            Pos.Z = 0;
            Pos.Y = Pos.Z;
            Pos.X = Pos.Y;
        }

        {
            Vel.Z = 0;
            Vel.Y = Vel.Z;
            Vel.X = Vel.Y;
        }

        Dir = (Quaternion.Identity()).Copy();
        Cnt = 0;
        {
            BlurVel.Z = 0;
            BlurVel.Y = BlurVel.Z;
            BlurVel.X = BlurVel.Y;
        }

        InhauledCnt = 0;
        storedId = -1;
    }

    public void Set(Vector3 p, Quaternion d, float s, int c)
    {
        Pos = (p).Copy();
        Quaternion pd = (d * Quaternion.CreateFromYawPitchRoll(BonusPool.Random.NextDouble() * 0.2f - 0.1f, BonusPool.Random.NextDouble() * 0.2f - 0.1f, BonusPool.Random.NextDouble() * 0.2f - 0.1f)).Copy();
        Vector3 speedVct = new Vector3 { X = 0, Y = 1, Z = 0 };
        Vel = (Vector3.TransformVector3Quaternion((speedVct).Copy(), (pd).Copy())).Copy();
        Vel *= s;
        Dir = (Quaternion.Identity()).Copy();
        Cnt = c;
        {
            BlurVel.Z = 0;
            BlurVel.Y = BlurVel.Z;
            BlurVel.X = BlurVel.Y;
        }

        InhauledCnt = 0;
    }

    public int GetId(){return storedId;}
public void SetId(int value){storedId=value;}

    public Bonus Copy()
    {
        return new Bonus
        {
            Pos = Pos.Copy(),
            Vel = Vel.Copy(),
            Dir = Dir.Copy(),
            Cnt = Cnt,
            BlurVel = BlurVel.Copy(),
            InhauledCnt = InhauledCnt,
            storedId = storedId
        };
    }

    public Bonus CopyActor()
    {
        return Copy();
    }
}
