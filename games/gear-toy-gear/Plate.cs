// Copyright 2009 Kenta Cho. Some rights reserved.

class PlatePool
{
    // TODO(tcs): give pool a value
    ActorPool<Plate> pool;
    // TODO(tcs): give Actors a value
    public List<Plate> Actors;
    // TODO(tcs): give frame a value
    GtgFrame frame;
    // TODO(tcs): give field a value
    Field field;
    int count = 0;
    public static PlatePool Make(int n, GtgFrame frame, Field field)
    {
        var platePool = new PlatePool { };
        platePool.pool = ActorPool<Plate>.Make(n, () => new Plate { }, a => platePool.UpdateT(a), a => platePool.DrawT(a), i => platePool.pool.Remove(i));
        platePool.Actors = platePool.pool.Actors;
        platePool.frame = frame;
        platePool.field = field;
        return platePool;
    }

    public void Clear()
    {
        count = 0;
        pool.Clear();
    }

    public void Add(float radius, float angle, float z, int number, float scale)
    {
        Plate a = new Plate { };
        a.Radius = radius;
        a.TargetRadius = Tube.Radius * (0.9f + (count * 13 % 7) * 0.02f);
        a.Angle = angle;
        a.Z = z;
        a.TargetZ = -160 + (count * 7 % 13) * 3;
        a.Ticks = 120;
        a.Number = 0;
        a.TargetNumber = number;
        a.Alpha = 0;
        a.Scale = scale;
        _ = pool.AddT(a);
        count++;
    }

    public bool UpdateT(Plate a)
    {
        a.Z += (a.TargetZ - a.Z) * SimulationTime.Blend(0.05f);
        a.Radius += (a.TargetRadius - a.Radius) * SimulationTime.Blend(0.05f);
        a.Angle += 0.01f * SimulationTime.Step;
        if (a.Ticks >= 100)
        {
            a.Alpha += (1 - a.Alpha) * SimulationTime.Blend(0.1f);
            if (SimulationTime.Emit) a.Number += GameMath.integer((a.TargetNumber - a.Number) * 0.1f);
            if (a.Ticks - SimulationTime.Step < 100)
                a.Number = a.TargetNumber;
        }

        if (a.Ticks <= 20)
        {
            a.Alpha += (0 - a.Alpha) * SimulationTime.Blend(0.1f);
            a.Angle += (0.05f + 0.1f / Math.Max(a.Ticks, 1)) * SimulationTime.Step;
        }

        a.Ticks -= SimulationTime.Step;
        return a.Ticks > 0;
    }

    public void Draw()
    {
        // TODO(tcs): a lambda is one expression: a loop, or data that is given back
        pool.ForEach((Plate a) =>
        {
            DrawT(a);
        });
    }

    public void DrawT(Plate a)
    {
        int n = a.Number;
        float ang = a.Angle;
        Vector3 p = new Vector3 { };
        p.Z = a.Z;
        while (true)
        {
            p.X = Math.Sin(ang) * a.Radius;
            p.Y = Math.Cos(ang) * a.Radius;
            _ = Letter.AddintVector3floatQuaternionfloat(n % 10, (p).Copy(), a.Scale, (Quaternion.CreateFromYawPitchRoll(0, 0, Math.PI - ang)).Copy(), a.Alpha);
            n /= 10;
            if (n <= 0)
                break;
            ang += 0.02f * a.Scale;
        }
    }

    public void Update()
    {
        pool.Update();
    }
}

class Plate : ActorCopy<Plate>
{
    public float Radius = 0;
    public float TargetRadius = 0;
    public float Angle = 0;
    public float Z = 0;
    public float TargetZ = 0;
    public float Ticks = 0;
    public int Number = 0;
    public int TargetNumber = 0;
    public float Alpha = 0;
    public float Scale = 0;
    public Plate Copy()
    {
        return new Plate
        {
            Radius = Radius,
            TargetRadius = TargetRadius,
            Angle = Angle,
            Z = Z,
            TargetZ = TargetZ,
            Ticks = Ticks,
            Number = Number,
            TargetNumber = TargetNumber,
            Alpha = Alpha,
            Scale = Scale
        };
    }

    public Plate CopyActor()
    {
        return Copy();
    }
}
