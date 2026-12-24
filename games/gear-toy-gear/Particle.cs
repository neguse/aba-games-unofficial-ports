// Copyright 2009 Kenta Cho. Some rights reserved.

class ParticlePool : IActorUpdater<Particle>, IActorDrawer<Particle>
{
    Random random = new Random { };
    public ActorPool<Particle> pool = new ActorPool<Particle> { Capacity = 5120 };
    const float MinimumScale = 1;
    List<Vector3> lightColors = Lists.Repeat(Vector3.Zero, 24);
    public void Init()
    {
        pool.shape = CubeShape.Create(0.2f, 0.2f, 1);
    }

    public void SetRandomSeed(int seed)
    {
        random.SetSeed(seed);
    }

    public void Clear()
    {
        var frame = Game.frame;
        for (int i = 0; i < lightColors.Count; i++)
        {
            lightColors[i] = Vector3.Zero;
        }

        frame.LightColors = lightColors;
        pool.Clear();
    }

    public void AddintVector3Vector3floatfloatfloatfloatfloatfloat(int n, Vector3 p, Vector3 vel, float velFluctuation, float scale, float r, float g, float b, float alpha)
    {
        for (int i = 0; i < n; i++)
        {
            Particle a = new Particle { };
            a.Vel = new Vector3(vel.X * (random.NextDouble() * velFluctuation + (1 - velFluctuation / 2)), vel.Y * (random.NextDouble() * velFluctuation + (1 - velFluctuation / 2)), vel.Z * (random.NextDouble() * velFluctuation + (1 - velFluctuation / 2)));
            a.Pos = new Vector3(p.X + a.Vel.X, p.Y + a.Vel.Y, p.Z + a.Vel.Z);
            a.Orientation = Quaternion.Identity;
            a.TargetScale = scale;
            a.BaseScale = MinimumScale;
            a.Color = new Vector4(r * (random.NextDouble() * 0.5f + 0.75f), g * (random.NextDouble() * 0.5f + 0.75f), b * (random.NextDouble() * 0.5f + 0.75f), alpha);
            _ = pool.AddT(a);
        }
    }

    public void AddintVector3floatfloatfloatfloatfloatfloatfloat(int n, Vector3 p, float velFluctuation, float velFluctuationZ, float scale, float r, float g, float b, float alpha)
    {
        for (int i = 0; i < n; i++)
        {
            Particle a = new Particle { };
            a.Vel = new Vector3((random.NextDouble() - 0.5f) * velFluctuation, (random.NextDouble() - 0.5f) * velFluctuation, (random.NextDouble() - 0.5f) * velFluctuationZ);
            a.Pos = new Vector3(p.X + a.Vel.X, p.Y + a.Vel.Y, p.Z + a.Vel.Z);
            a.Orientation = Quaternion.Identity;
            a.TargetScale = scale;
            a.BaseScale = MinimumScale;
            a.Color = new Vector4(r * (random.NextDouble() * 0.5f + 0.75f), g * (random.NextDouble() * 0.5f + 0.75f), b * (random.NextDouble() * 0.5f + 0.75f), alpha);
            _ = pool.AddT(a);
        }
    }

    public void Remove(int index)
    {
        pool.Remove(index);
    }

    public void Update()
    {
        var frame = Game.frame;
        for (int i = 0; i < lightColors.Count; i++)
        {
            lightColors[i] = Vector3.Zero;
        }

        pool.Update(this);
        frame.LightColors = lightColors;
    }

    public bool UpdateT(Particle a)
    {
        a.PPos = a.Pos;
        a.Pos += a.Vel * SimulationTime.Step;
        if (a.Pos.X * a.Pos.X + a.Pos.Y * a.Pos.Y > Tube.Radius * Tube.Radius)
        {
            Vector3 nv = new Vector3(-a.Pos.X, -a.Pos.Y, 0);
            if (Vector3.Dot(nv, a.Vel) < 0)
            {
                nv = nv.Normalize();
                a.Vel = Vector3.Reflect(a.Vel, nv);
            }
        }

        a.BaseScale += (a.TargetScale - a.BaseScale) * SimulationTime.Blend(0.1f);
        Vector3 v = (a.Pos - a.PPos) / SimulationTime.Step;
        float vl = v.Length();
        a.Orientation = new Quaternion(-v.Y, v.X, 0, v.Z + vl);
        a.Orientation = a.Orientation.Normalize();
        if (vl > 10)
            vl = 10;
        a.Scale = vl * a.BaseScale * 0.1f;
        a.Vel = a.Vel with { Z = a.Vel.Z - 0.1f * SimulationTime.Step };
        a.Vel *= SimulationTime.Decay(0.98f);
        a.TargetScale *= SimulationTime.Decay(0.98f);
        a.Color = a.Color with { W = a.Color.W * SimulationTime.Decay(0.99f) };
        int li = 4 - GameMath.integer(a.Pos.Z / 32);
        if (li >= 0 && li < lightColors.Count)
        {
            float lr = a.Scale * a.Color.W;
            lightColors[li] = new Vector3(lightColors[li].X + a.Color.X * lr, lightColors[li].Y + a.Color.Y * lr, lightColors[li].Z + a.Color.Z * lr);
        }

        return (a.Scale >= MinimumScale);
    }

    public void DrawT(Particle a)
    {
        Shape.AddInstance(a.Pos, a.Scale, a.Orientation, a.Color);
    }

    public void Draw()
    {
        pool.Draw(this);
    }

    public int Count()
    {
        return pool.Count();
    }
}

class Particle
{
    public Vector3 Pos = Vector3.Zero;
    public float Scale = 0;
    public Quaternion Orientation = new Quaternion(0, 0, 0, 0);
    public Vector4 Color = Vector4.Zero;
    public Vector3 Vel = Vector3.Zero;
    public float TargetScale = 0;
    public float BaseScale = 0;
    public Vector3 PPos = Vector3.Zero;
}
