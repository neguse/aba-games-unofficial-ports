// Copyright 2009 Kenta Cho. Some rights reserved.

class Field
{
    public const float FrontDepth = 16;
    public const float BackDepth = -512;
    public const float FireBoundaryDepth = -120;
    public const int TubeCount = 16;
    public List<Tube> Tubes = [];
    public Shape TubeShape = new Shape { };
    public void Init()
    {
        for (int i = 0; i < TubeCount; i++)
            Tubes.Add(new Tube { });
        TubeShape = GearShape.Create(Tube.Radius * 1.2f, Tube.Radius, Tube.Height, new Color32(100, 200, 255, 200), new Color32(100, 150, 200, 200), false);
    }

    public void Initialize()
    {
        for (int i = 0; i < Tubes.Count; i++)
            Tubes[i].Initialize(i);
    }

    public void Update()
    {
        for (int i = 0; i < TubeCount; i++)
            Tubes[i].Update();
    }

    public void Draw()
    {
        Shape.BeginAddInstance();
        for (int i = 0; i < TubeCount; i++)
            Tubes[i].Draw();
        TubeShape.Draw();
    }
}

class Tube
{
    public const float Radius = 100;
    public const float Height = 15;
    Vector3 pos = Vector3.Zero;
    float scale = 0;
    Quaternion orientation = new Quaternion(0, 0, 0, 0);
    Vector4 color = Vector4.Zero;
    Quaternion roll = new Quaternion(0, 0, 0, 0);
    public void Initialize(int i)
    {
        pos = new Vector3(0, 0, -i * Height * 2 * 1.1f);
        scale = 1.0f;
        orientation = Quaternion.Identity;
        color = new Vector4(0, 0, 0, 0);
        roll = Quaternion.CreateFromYawPitchRoll(0, 0, ((i % 2) * 2 - 1) * 0.002f);
    }

    public void Update()
    {
        orientation *= GameMath.Rotation(roll);
        pos = pos with { Z = pos.Z + (Stage.PlayerDepthSpeed) * SimulationTime.Step };
        if (pos.Z > Field.FrontDepth)
            pos = pos with { Z = pos.Z - Height * 2 * 1.1f * Field.TubeCount };
    }

    public void Draw()
    {
        Shape.AddInstance(pos, scale, orientation, color);
    }
}
