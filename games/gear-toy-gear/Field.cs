// Copyright 2009 Kenta Cho. Some rights reserved.

class Field
{
    public const float FrontDepth = 16;
    public const float BackDepth = -512;
    public const float FireBoundaryDepth = -120;
    public const int TubeCount = 16;
    public required GtgFrame Frame;
    public required List<Tube> Tubes;
    public required Shape TubeShape;
    public static Field Make(GtgFrame frame)
    {
        return new Field
        {
            Frame = frame,
            Tubes = GtgArrays.Make(TubeCount, () => new Tube { }),
            TubeShape = GearShape.Create(frame, Tube.Radius * 1.2f, Tube.Radius, Tube.Height, new Color
        {
            R = 100,
            G = 200,
            B = 255,
            A = 200,
        }, new Color
        {
            R = 100,
            G = 150,
            B = 200,
            A = 200,
        }, false),
        };
    }

    public void Initialize()
    {
        for (int i = 0; i < Tubes.Count; i++)
            Tubes[(i)].Initialize(i);
    }

    public void Update()
    {
        for (int i = 0; i < TubeCount; i++)
            Tubes[(i)].Update();
    }

    public void Draw()
    {
        Shape.BeginAddInstance();
        for (int i = 0; i < TubeCount; i++)
            Tubes[(i)].Draw();
        TubeShape.Draw();
    }
}

class Tube : ActorCopy<Tube>
{
    public const float Radius = 100;
    public const float Height = 15;
    Vector3 pos = new Vector3 { };
    float scale = 0;
    Quaternion orientation = new Quaternion { };
    Vector4 color = new Vector4 { };
    Quaternion roll = new Quaternion { };
    public void Initialize(int i)
    {
        {
            pos.Y = 0;
            pos.X = pos.Y;
        }

        pos.Z = -i * Height * 2 * 1.1f;
        scale = 1.0f;
        orientation = (Quaternion.Identity()).Copy();
        {
            color.W = 0;
            color.Z = color.W;
            color.Y = color.Z;
            color.X = color.Y;
        }

        roll = (Quaternion.CreateFromYawPitchRoll(0, 0, ((i % 2) * 2 - 1) * 0.002f)).Copy();
    }

    public void Update()
    {
        orientation *= GameMath.Rotation(roll);
        pos.Z += (Stage.PlayerDepthSpeed) * SimulationTime.Step;
        if (pos.Z > Field.FrontDepth)
            pos.Z -= Height * 2 * 1.1f * Field.TubeCount;
    }

    public void Draw()
    {
        Shape.AddInstance((pos).Copy(), scale, (orientation).Copy(), (color).Copy());
    }

    public Tube Copy()
    {
        return new Tube
        {
            pos = pos.Copy(),
            scale = scale,
            orientation = orientation.Copy(),
            color = color.Copy(),
            roll = roll.Copy()
        };
    }

    public Tube CopyActor()
    {
        return Copy();
    }
}
