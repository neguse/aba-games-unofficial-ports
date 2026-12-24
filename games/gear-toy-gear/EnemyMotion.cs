// Copyright 2009 Kenta Cho. Some rights reserved.

class EnemyMotion
{
    public float Angle = 0;
    public Vector3 TargetPos = Vector3.Zero;
    public Vector3 Pos = Vector3.Zero;
    public float VelZ = 0;
    public float Ticks = 0;
    public EnemyMotionType Type = new EnemyMotionType { };
    public void Initialize()
    {
        if (Type.IsAppearingFromFront)
            Pos = Pos with { Z = Field.FrontDepth };
        else
            Pos = Pos with { Z = Field.BackDepth };
        Angle = Type.AppearingAngle;
        VelZ = 0;
        Ticks = 0;
        float step = SimulationTime.Step;
        SimulationTime.Step = 1;
        Update();
        SimulationTime.Step = step;
        Pos = Pos with { X = TargetPos.X, Y = TargetPos.Y };
    }

    public void Update()
    {
        Angle += Type.AngleSpeed.GetValue(Ticks) * SimulationTime.Step;
        float r = Type.Radius.GetValue(Ticks);
        TargetPos = TargetPos with { X = Math.Sin(Angle) * r, Y = Math.Cos(Angle) * r };
        Pos = Pos with { X = Pos.X + (TargetPos.X - Pos.X) * SimulationTime.Blend(Type.TargetVelRatio), Y = Pos.Y + (TargetPos.Y - Pos.Y) * SimulationTime.Blend(Type.TargetVelRatio) };
        if (Type.TargetZ > Pos.Z)
            VelZ += Type.VelZSpeed * SimulationTime.Step;
        else
            VelZ -= Type.VelZSpeed * SimulationTime.Step;
        VelZ *= SimulationTime.Decay(Type.VelZSpeedDecayRate);
        Pos = Pos with { Z = Pos.Z + VelZ * SimulationTime.Step };
        Ticks += Stage.GameSpeedSqrt * SimulationTime.Step;
    }
}

class EnemyMotionType
{
    public SinValue AngleSpeed = new SinValue { };
    public SinValue Radius = new SinValue { };
    public float TargetVelRatio = 0;
    public float TargetZ = 0;
    public float VelZSpeed = 0;
    public float VelZSpeedDecayRate = 0;
    public float AppearingAngle = 0;
    public bool IsAppearingFromFront = false;
    public void InitializeForEnemy1()
    {
        float asr = (Stage.Random.NextDouble() * 0.5f + 0.5f) * (Stage.Random.Nextint(2) * 2 - 1);
        AngleSpeed.Center = 0.05f * asr;
        AngleSpeed.Amplitude = 0.025f * asr;
        AngleSpeed.CycleSpeed = 0.1f;
        Radius.Center = 0.6f * Tube.Radius;
        Radius.Amplitude = 0.3f * Tube.Radius;
        Radius.CycleSpeed = 0.1f;
        AppearingAngle = Stage.Random.NextDouble() * Math.PI * 2;
        IsAppearingFromFront = false;
        TargetVelRatio = 0.2f;
        TargetZ = Field.FireBoundaryDepth * 2;
        VelZSpeed = 1.0f;
        VelZSpeedDecayRate = 0.9f;
    }

    public void InitializeForEnemy2()
    {
        AngleSpeed.CycleSpeed = 0;
        AngleSpeed.Amplitude = 0;
        AngleSpeed.Center = 0;
        Radius.Center = (Stage.Random.NextDouble() * 0.9f) * Tube.Radius;
        Radius.CycleSpeed = 0;
        Radius.Amplitude = 0;
        AppearingAngle = Stage.Random.NextDouble() * Math.PI * 2;
        IsAppearingFromFront = false;
        TargetVelRatio = 1;
        TargetZ = Field.FrontDepth;
        VelZSpeed = 0.6f;
        VelZSpeedDecayRate = 0.9f;
    }

    public void InitializeForEnemy3()
    {
        float asr = (Stage.Random.Nextint(2) * 2 - 1);
        AngleSpeed.Center = 0.025f * asr;
        AngleSpeed.CycleSpeed = 0;
        AngleSpeed.Amplitude = 0;
        Radius.Center = (Stage.Random.NextDouble() * 0.3f + 0.6f) * Tube.Radius;
        Radius.CycleSpeed = 0;
        Radius.Amplitude = 0;
        AppearingAngle = Stage.Random.NextDouble() * Math.PI * 2;
        IsAppearingFromFront = false;
        TargetVelRatio = 0.1f;
        TargetZ = Field.FrontDepth;
        VelZSpeed = 0.2f;
        VelZSpeedDecayRate = 0.9f;
    }

    public void InitializeForEnemy4()
    {
        float rr = (Stage.Random.Nextint(2) * 2 - 1);
        AngleSpeed.CycleSpeed = 0;
        AngleSpeed.Amplitude = 0;
        AngleSpeed.Center = 0;
        Radius.Center = 0.5f * Tube.Radius;
        Radius.Amplitude = 0.4f * rr * Tube.Radius;
        Radius.CycleSpeed = Stage.Random.NextDouble() * 0.5f;
        AppearingAngle = Stage.Random.NextDouble() * Math.PI * 2;
        IsAppearingFromFront = false;
        TargetVelRatio = 0.04f;
        TargetZ = Field.BackDepth;
        VelZSpeed = 0.3f + Stage.Random.NextDouble() * 0.4f;
        VelZSpeedDecayRate = 0.9f;
    }

    public EnemyMotionType Copy()
    {
        return new EnemyMotionType
        {
            AngleSpeed = AngleSpeed.Copy(),
            Radius = Radius.Copy(),
            TargetVelRatio = TargetVelRatio,
            TargetZ = TargetZ,
            VelZSpeed = VelZSpeed,
            VelZSpeedDecayRate = VelZSpeedDecayRate,
            AppearingAngle = AppearingAngle,
            IsAppearingFromFront = IsAppearingFromFront
        };
    }
}

class SinValue
{
    public float Center = 0;
    public float Amplitude = 0;
    public float CycleSpeed = 0;
    public float GetValue(float t)
    {
        return Center + Math.Sin(t * CycleSpeed) * Amplitude;
    }

    public SinValue Copy()
    {
        return new SinValue
        {
            Center = Center,
            Amplitude = Amplitude,
            CycleSpeed = CycleSpeed
        };
    }
}
