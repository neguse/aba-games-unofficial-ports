// Copyright 2009 Kenta Cho. Some rights reserved.

class PillarPool : IActorUpdater<Pillar>, IActorDrawer<Pillar>
{
    public ActorPool<Pillar> pool = new ActorPool<Pillar> { Capacity = 128 };
    Shape edgeShape = new Shape { };
    const float BASE_THICKNESS = 1.0f;
    public void Init()
    {
        pool.shape = GearShape.Create(1, 0.7f, BASE_THICKNESS, new Color32(240, 240, 240, 255), new Color32(100, 100, 100, 255), true);
        edgeShape = GearEdgeShape.Create(1, 0.7f, BASE_THICKNESS, 0.3f);
    }

    public void Addfloatfloatfloatfloatfloat(float radius, float angle, float size, float angleRate, float rollRatio)
    {
        Pillar a = CreateBasePillar();
        a.Pos = a.Pos with { X = Math.Sin(angle) * radius, Y = Math.Cos(angle) * radius };
        a.Scale = size;
        a.Roll = Quaternion.CreateFromYawPitchRoll(0, 0, angleRate * rollRatio);
        a.Radius = radius;
        a.Angle = angle;
        a.AngleRate = angleRate;
        a.AppearanceTicks = -1;
        _ = pool.AddT(a);
    }

    public void Addfloatfloatfloatint(float x, float y, float size, int appearanceTicks)
    {
        Pillar a = CreateBasePillar();
        a.Pos = a.Pos with { X = x, Y = y };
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
        a.Pos = a.Pos with { Z = Field.BackDepth * 3 };
        a.Orientation = Quaternion.Identity;
        a.Color = new Vector4(0.5f, 1.0f, 1.0f, 1.0f);
        return a;
    }

    public bool UpdateT(Pillar a)
    {
        var player = Game.frame.actors.player;
        if (a.AngleRate != 0)
        {
            a.Angle += (a.AngleRate * Stage.GameSpeedSqrt) * SimulationTime.Step;
            a.Pos = a.Pos with { X = Math.Sin(a.Angle) * a.Radius, Y = Math.Cos(a.Angle) * a.Radius };
            a.Orientation *= GameMath.Rotation(a.Roll);
        }

        a.Pos = a.Pos with { Z = a.Pos.Z + (Stage.PlayerDepthSpeed) * SimulationTime.Step };
        if (a.Pos.Z > -BASE_THICKNESS * a.Scale && a.Pos.Z < BASE_THICKNESS * a.Scale + Stage.PlayerDepthSpeed)
        {
            Vector3 pp = player.Pos;
            Vector3 po = -player.Vel;
            po = po with { Z = Stage.PlayerDepthSpeed };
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
            float oz = pool.Actors[i].Pos.Z - pos.Z;
            if (oz > -BASE_THICKNESS * pool.Actors[i].Scale && oz < BASE_THICKNESS * pool.Actors[i].Scale)
            {
                float ox = pool.Actors[i].Pos.X - pos.X;
                float oy = pool.Actors[i].Pos.Y - pos.Y;
                float s = pool.Actors[i].Scale;
                if (ox * ox + oy * oy < s * s)
                    return true;
            }
        }

        return false;
    }

    public void DrawT(Pillar a)
    {
        Shape.AddInstance(a.Pos, a.Scale, a.Orientation, a.Color);
    }

    public void DrawEdge()
    {
        pool.DrawShape(this, edgeShape);
    }

    public void Clear()
    {
        pool.Clear();
    }

    public void Remove(int index)
    {
        pool.Remove(index);
    }

    public void Update()
    {
        pool.Update(this);
    }

    public void Draw()
    {
        pool.Draw(this);
    }
}

class Pillar
{
    public Vector3 Pos = Vector3.Zero;
    public float Scale = 0;
    public Quaternion Orientation = new Quaternion(0, 0, 0, 0);
    public Vector4 Color = Vector4.Zero;
    public Quaternion Roll = new Quaternion(0, 0, 0, 0);
    public float Radius = 0;
    public float Angle = 0;
    public float AngleRate = 0;
    public float TargetScale = 0;
    public float AppearanceTicks = 0;
}
