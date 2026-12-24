// Copyright 2009 Kenta Cho. Some rights reserved.

class ParticlePool
{
    // TODO(tcs): give pool a value
    ActorPool<Particle> pool;
    // TODO(tcs): give Actors a value
    public List<Particle> Actors;
    const float MinimumScale = 1;
    List<Vector3> lightColors = GtgArrays.Make(24, () => new Vector3 { });
    // TODO(tcs): give frame a value
    GtgFrame frame;
    // TODO(tcs): give random a value
    Random random;
    public static ParticlePool Make(int n, GtgFrame frame)
    {
        var particlePool = new ParticlePool { };
        particlePool.pool = ActorPool<Particle>.Make(n, () => new Particle { }, a => particlePool.UpdateT(a), a => particlePool.DrawT(a), i => particlePool.pool.Remove(i));
        particlePool.Actors = particlePool.pool.Actors;
        particlePool.pool.shape = CubeShape.Create(frame, 0.2f, 0.2f, 1);
        particlePool.frame = frame;
        return particlePool;
    }

    public void SetRandomSeed(int seed)
    {
        random = Random.Make(seed);
    }

    public void Clear()
    {
        for (int i = 0; i < lightColors.Count; i++)
        {
            lightColors[(i)].X = 0;
            lightColors[(i)].Y = 0;
            lightColors[(i)].Z = 0;
        }

        frame.LightColors = lightColors;
        pool.Clear();
    }

    public void AddintVector3Vector3floatfloatfloatfloatfloatfloat(int n, Vector3 p, Vector3 vel, float velFluctuation, float scale, float r, float g, float b, float alpha)
    {
        Particle a = new Particle { };
        for (int i = 0; i < n; i++)
        {
            a.Vel.X = vel.X * (random.NextDouble() * velFluctuation + (1 - velFluctuation / 2));
            a.Vel.Y = vel.Y * (random.NextDouble() * velFluctuation + (1 - velFluctuation / 2));
            a.Vel.Z = vel.Z * (random.NextDouble() * velFluctuation + (1 - velFluctuation / 2));
            a.Pos.X = p.X + a.Vel.X;
            a.Pos.Y = p.Y + a.Vel.Y;
            a.Pos.Z = p.Z + a.Vel.Z;
            a.Orientation = (Quaternion.Identity()).Copy();
            a.TargetScale = scale;
            a.BaseScale = MinimumScale;
            a.Color.X = r * (random.NextDouble() * 0.5f + 0.75f);
            a.Color.Y = g * (random.NextDouble() * 0.5f + 0.75f);
            a.Color.Z = b * (random.NextDouble() * 0.5f + 0.75f);
            a.Color.W = alpha;
            _ = pool.AddT(a);
        }
    }

    public void AddintVector3floatfloatfloatfloatfloatfloatfloat(int n, Vector3 p, float velFluctuation, float velFluctuationZ, float scale, float r, float g, float b, float alpha)
    {
        Particle a = new Particle { };
        for (int i = 0; i < n; i++)
        {
            a.Vel.X = (random.NextDouble() - 0.5f) * velFluctuation;
            a.Vel.Y = (random.NextDouble() - 0.5f) * velFluctuation;
            a.Vel.Z = (random.NextDouble() - 0.5f) * velFluctuationZ;
            a.Pos.X = p.X + a.Vel.X;
            a.Pos.Y = p.Y + a.Vel.Y;
            a.Pos.Z = p.Z + a.Vel.Z;
            a.Orientation = (Quaternion.Identity()).Copy();
            a.TargetScale = scale;
            a.BaseScale = MinimumScale;
            a.Color.X = r * (random.NextDouble() * 0.5f + 0.75f);
            a.Color.Y = g * (random.NextDouble() * 0.5f + 0.75f);
            a.Color.Z = b * (random.NextDouble() * 0.5f + 0.75f);
            a.Color.W = alpha;
            _ = pool.AddT(a);
        }
    }

    public void Update()
    {
        for (int i = 0; i < lightColors.Count; i++)
        {
            lightColors[(i)].X = 0;
            lightColors[(i)].Y = 0;
            lightColors[(i)].Z = 0;
        }

        pool.Update();
        frame.LightColors = lightColors;
    }

    public bool UpdateT(Particle a)
    {
        a.PPos = (a.Pos).Copy();
        a.Pos += a.Vel * SimulationTime.Step;
        if (a.Pos.X * a.Pos.X + a.Pos.Y * a.Pos.Y > Tube.Radius * Tube.Radius)
        {
            Vector3 nv = new Vector3 { X = -a.Pos.X, Y = -a.Pos.Y, Z = 0 };
            if (Vector3.Dot((nv).Copy(), (a.Vel).Copy()) < 0)
            {
                nv.Normalize();
                a.Vel = (Vector3.Reflect((a.Vel).Copy(), (nv).Copy())).Copy();
            }
        }

        a.BaseScale += (a.TargetScale - a.BaseScale) * SimulationTime.Blend(0.1f);
        Vector3 v = ((a.Pos - a.PPos) / SimulationTime.Step).Copy();
        float vl = v.Length();
        a.Orientation.X = -v.Y;
        a.Orientation.Y = v.X;
        a.Orientation.Z = 0;
        a.Orientation.W = v.Z + vl;
        a.Orientation.Normalize();
        if (vl > 10)
            vl = 10;
        a.Scale = vl * a.BaseScale * 0.1f;
        a.Vel.Z -= 0.1f * SimulationTime.Step;
        a.Vel *= SimulationTime.Decay(0.98f);
        a.TargetScale *= SimulationTime.Decay(0.98f);
        a.Color.W *= SimulationTime.Decay(0.99f);
        int li = 4 - GameMath.integer(a.Pos.Z / 32);
        if (li >= 0 && li < lightColors.Count)
        {
            float lr = a.Scale * a.Color.W;
            lightColors[(li)].X += a.Color.X * lr;
            lightColors[(li)].Y += a.Color.Y * lr;
            lightColors[(li)].Z += a.Color.Z * lr;
        }

        return (a.Scale >= MinimumScale);
    }

    public void DrawT(Particle a)
    {
        Shape.AddInstance(a.Pos, a.Scale, a.Orientation, a.Color);
    }

    public void Draw()
    {
        pool.Draw();
    }

    public int Count()
    {
        return pool.Count();
    }
}

class Particle : ActorCopy<Particle>
{
    public Vector3 Pos = new Vector3 { };
    public float Scale = 0;
    public Quaternion Orientation = new Quaternion { };
    public Vector4 Color = new Vector4 { };
    public Vector3 Vel = new Vector3 { };
    public float TargetScale = 0;
    public float BaseScale = 0;
    public Vector3 PPos = new Vector3 { };
    public Particle Copy()
    {
        return new Particle
        {
            Pos = Pos.Copy(),
            Scale = Scale,
            Orientation = Orientation.Copy(),
            Color = Color.Copy(),
            Vel = Vel.Copy(),
            TargetScale = TargetScale,
            BaseScale = BaseScale,
            PPos = PPos.Copy()
        };
    }

    public Particle CopyActor()
    {
        return Copy();
    }
}
