// Copyright 2009 Kenta Cho. Some rights reserved.

class EnemyMotion : ActorCopy<EnemyMotion>
{
    public float Angle = 0;
    public Vector3 TargetPos = new Vector3 { };
    public Vector3 Pos = new Vector3 { };
    public float VelZ = 0;
    public float Ticks = 0;
    public EnemyMotionType Type = new EnemyMotionType { };
    public void Initialize()
    {
        if (Type.IsAppearingFromFront)
            Pos.Z = Field.FrontDepth;
        else
            Pos.Z = Field.BackDepth;
        Angle = Type.AppearingAngle;
        VelZ = 0;
        Ticks = 0;
        float step = SimulationTime.Step;
        SimulationTime.Step = 1;
        Update();
        SimulationTime.Step = step;
        Pos.X = TargetPos.X;
        Pos.Y = TargetPos.Y;
    }

    public void Update()
    {
        Angle += Type.AngleSpeed.GetValue(Ticks) * SimulationTime.Step;
        float r = Type.Radius.GetValue(Ticks);
        TargetPos.X = Math.Sin(Angle) * r;
        TargetPos.Y = Math.Cos(Angle) * r;
        Pos.X += (TargetPos.X - Pos.X) * SimulationTime.Blend(Type.TargetVelRatio);
        Pos.Y += (TargetPos.Y - Pos.Y) * SimulationTime.Blend(Type.TargetVelRatio);
        if (Type.TargetZ > Pos.Z)
            VelZ += Type.VelZSpeed * SimulationTime.Step;
        else
            VelZ -= Type.VelZSpeed * SimulationTime.Step;
        VelZ *= SimulationTime.Decay(Type.VelZSpeedDecayRate);
        Pos.Z += VelZ * SimulationTime.Step;
        Ticks += Stage.GameSpeedSqrt * SimulationTime.Step;
    }

    public EnemyMotion Copy()
    {
        return new EnemyMotion
        {
            Angle = Angle,
            TargetPos = TargetPos.Copy(),
            Pos = Pos.Copy(),
            VelZ = VelZ,
            Ticks = Ticks,
            Type = Type.Copy()
        };
    }

    public EnemyMotion CopyActor()
    {
        return Copy();
    }
}

class EnemyMotionType : ActorCopy<EnemyMotionType>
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
        {
            AngleSpeed.CycleSpeed = 0;
            AngleSpeed.Amplitude = AngleSpeed.CycleSpeed;
            AngleSpeed.Center = AngleSpeed.Amplitude;
        }

        Radius.Center = (Stage.Random.NextDouble() * 0.9f) * Tube.Radius;
        {
            Radius.CycleSpeed = 0;
            Radius.Amplitude = Radius.CycleSpeed;
        }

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
        {
            AngleSpeed.CycleSpeed = 0;
            AngleSpeed.Amplitude = AngleSpeed.CycleSpeed;
        }

        Radius.Center = (Stage.Random.NextDouble() * 0.3f + 0.6f) * Tube.Radius;
        {
            Radius.CycleSpeed = 0;
            Radius.Amplitude = Radius.CycleSpeed;
        }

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
        {
            AngleSpeed.CycleSpeed = 0;
            AngleSpeed.Amplitude = AngleSpeed.CycleSpeed;
            AngleSpeed.Center = AngleSpeed.Amplitude;
        }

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

    public EnemyMotionType CopyActor()
    {
        return Copy();
    }
}

class SinValue : ActorCopy<SinValue>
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

    public SinValue CopyActor()
    {
        return Copy();
    }
}
