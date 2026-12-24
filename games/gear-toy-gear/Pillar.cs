// Copyright 2009 Kenta Cho. Some rights reserved.

class PillarPool
{
    // TODO(tcs): give pool a value
    ActorPool<Pillar> pool;
    // TODO(tcs): give Actors a value
    public List<Pillar> Actors;
    const float BASE_THICKNESS = 1.0f;
    // TODO(tcs): give frame a value
    GtgFrame frame;
    // TODO(tcs): give field a value
    Field field;
    // TODO(tcs): give player a value
    Player player;
    // TODO(tcs): give stage a value
    Stage stage;
    // TODO(tcs): give edgeShape a value
    Shape edgeShape;
    public static PillarPool Make(int n, GtgFrame frame, Field field, Player player)
    {
        var pillarPool = new PillarPool { };
        pillarPool.pool = ActorPool<Pillar>.Make(n, () => new Pillar { }, a => pillarPool.UpdateT(a), a => pillarPool.DrawT(a), i => pillarPool.pool.Remove(i));
        pillarPool.Actors = pillarPool.pool.Actors;
        pillarPool.frame = frame;
        pillarPool.field = field;
        pillarPool.player = player;
        pillarPool.pool.shape = GearShape.Create(frame, 1, 0.7f, BASE_THICKNESS, new Color { R = 240, G = 240, B = 240, A = 255 }, new Color
        {
            R = 100,
            G = 100,
            B = 100,
            A = 255,
        }, true);
        pillarPool.edgeShape = GearEdgeShape.Create(frame, 1, 0.7f, BASE_THICKNESS, 0.3f);
        return pillarPool;
    }

    public void SetParams(Stage stage)
    {
        this.stage = stage;
    }

    public void Addfloatfloatfloatfloatfloat(float radius, float angle, float size, float angleRate, float rollRatio)
    {
        Pillar a = (CreateBasePillar()).Copy();
        a.Pos.X = Math.Sin(angle) * radius;
        a.Pos.Y = Math.Cos(angle) * radius;
        a.Scale = size;
        a.Roll = (Quaternion.CreateFromYawPitchRoll(0, 0, angleRate * rollRatio)).Copy();
        a.Radius = radius;
        a.Angle = angle;
        a.AngleRate = angleRate;
        a.AppearanceTicks = -1;
        _ = pool.AddT(a);
    }

    public void Addfloatfloatfloatint(float x, float y, float size, int appearanceTicks)
    {
        Pillar a = (CreateBasePillar()).Copy();
        a.Pos.X = x;
        a.Pos.Y = y;
        a.Scale = size;
        a.AppearanceTicks = appearanceTicks;
        if (appearanceTicks >= 0)
        {
            a.TargetScale = size;
            a.Scale = 0;
        }

        _ = pool.AddT(a);
    }

    Pillar CreateBasePillar()
    {
        Pillar a = new Pillar { };
        a.Pos.Z = Field.BackDepth * 3;
        a.Orientation = (Quaternion.Identity()).Copy();
        a.Color.X = 0.5f;
        a.Color.Y = 1.0f;
        a.Color.Z = 1.0f;
        a.Color.W = 1.0f;
        return (a).Copy();
    }

    public bool UpdateT(Pillar a)
    {
        if (a.AngleRate != 0)
        {
            a.Angle += (a.AngleRate * Stage.GameSpeedSqrt) * SimulationTime.Step;
            a.Pos.X = Math.Sin(a.Angle) * a.Radius;
            a.Pos.Y = Math.Cos(a.Angle) * a.Radius;
            a.Orientation *= GameMath.Rotation(a.Roll);
        }

        a.Pos.Z += (Stage.PlayerDepthSpeed) * SimulationTime.Step;
        if (a.Pos.Z > -BASE_THICKNESS * a.Scale && a.Pos.Z < BASE_THICKNESS * a.Scale + Stage.PlayerDepthSpeed)
        {
            Vector3 pp = (player.Pos).Copy();
            Vector3 po = (-player.Vel).Copy();
            po.Z = Stage.PlayerDepthSpeed;
            po *= SimulationTime.Step / 5;
            for (int i = 0; i < 4; i++)
            {
                float ox = a.Pos.X - pp.X;
                float oy = a.Pos.Y - pp.Y;
                float oz = a.Pos.Z - pp.Z;
                float s = a.Scale;
                if (oz > -BASE_THICKNESS * s && oz < BASE_THICKNESS * s && ox * ox + oy * oy < s * s)
                    player.Destroy();
                pp += po;
            }
        }

        if (a.AppearanceTicks >= 0)
        {
            if (a.AppearanceTicks < 30)
            {
                a.Scale += (a.TargetScale - a.Scale) * SimulationTime.Blend(0.1f);
                if (a.AppearanceTicks < SimulationTime.Step)
                    a.Scale = a.TargetScale;
            }

            a.AppearanceTicks -= SimulationTime.Step;
        }

        return (a.Pos.Z < Field.FrontDepth);
    }

    public bool CheckHit(Vector3 pos)
    {
        for (int i = 0; i < pool.Count(); i++)
        {
            float oz = Actors[(i)].Pos.Z - pos.Z;
            if (oz > -BASE_THICKNESS * Actors[(i)].Scale && oz < BASE_THICKNESS * Actors[(i)].Scale)
            {
                float ox = Actors[(i)].Pos.X - pos.X;
                float oy = Actors[(i)].Pos.Y - pos.Y;
                float s = Actors[(i)].Scale;
                if (ox * ox + oy * oy < s * s)
                    return true;
            }
        }

        return false;
    }

    public void DrawT(Pillar a)
    {
        Shape.AddInstance((a.Pos).Copy(), a.Scale, (a.Orientation).Copy(), (a.Color).Copy());
    }

    public void DrawEdge()
    {
        pool.DrawShape(edgeShape);
    }

    public void Clear()
    {
        pool.Clear();
    }

    public void Update()
    {
        pool.Update();
    }

    public void Draw()
    {
        pool.Draw();
    }
}

class Pillar : ActorCopy<Pillar>
{
    public Vector3 Pos = new Vector3 { };
    public float Scale = 0;
    public Quaternion Orientation = new Quaternion { };
    public Vector4 Color = new Vector4 { };
    public Quaternion Roll = new Quaternion { };
    public float Radius = 0;
    public float Angle = 0;
    public float AngleRate = 0;
    public float TargetScale = 0;
    public float AppearanceTicks = 0;
    public Pillar Copy()
    {
        return new Pillar
        {
            Pos = Pos.Copy(),
            Scale = Scale,
            Orientation = Orientation.Copy(),
            Color = Color.Copy(),
            Roll = Roll.Copy(),
            Radius = Radius,
            Angle = Angle,
            AngleRate = AngleRate,
            TargetScale = TargetScale,
            AppearanceTicks = AppearanceTicks
        };
    }

    public Pillar CopyActor()
    {
        return Copy();
    }
}
