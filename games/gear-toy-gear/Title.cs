// Copyright 2009 Kenta Cho. Some rights reserved.

class Title
{
    bool isButtonPressed = false;
    float ticks = 0;
    Shape shape = new Shape { };
    List<GearData> data = [];
    public void Init()
    {
        shape = GearShape.Create(1, 0.8f, 0.2f, new Color32(255, 255, 255, 255), new Color32(255, 255, 255, 255), false);
        data.Add(new GearData { Pos = new Vector3(-12, 11, 0), Color = new Vector4(1, 1, 1, 1), Scale = 2, Orientation = Quaternion.Identity });
    }

    public void Initialize()
    {
        isButtonPressed = true;
        ticks = 0;
    }

    public void Update()
    {
        var frame = Game.frame;
        var pad = Game.frame.pad;
        int si = pad.CheckGameStartPressed();
        if (si >= 0)
        {
            if (!isButtonPressed)
            {
                if (si < 4)
                    pad.SetGamePadPlayerIndex(si);
                frame.StartGame();
            }
        }
        else
        {
            isButtonPressed = false;
        }

        ticks += SimulationTime.Step;
    }

    public void Draw()
    {
        var frame = Game.frame;
        var entry = Game.frame.entry;
        frame.LookAt(new Vector3(0, 0, 25), Vector3.Zero, new Vector3(0, 1, 0));
        _ = Letter.AddstringVector3floatQuaternionfloat("GEAR", new Vector3(-20, 14, 0), 0.8f, Quaternion.Identity, 1);
        _ = Letter.AddstringVector3floatQuaternionfloat("TOY", new Vector3(-20, 12, 0), 0.6f, Quaternion.Identity, 1);
        _ = Letter.AddstringVector3floatQuaternionfloat("GEAR", new Vector3(-20, 10, 0), 0.8f, Quaternion.Identity, 1);
        Shape.BeginAddInstance();
        for (int i = 0; i < 1; i++)
        {
            Shape.AddInstance(data[i].Pos, data[i].Scale, data[i].Orientation, data[i].Color);
        }

        shape.Draw();
        if (ticks % 60 < 30)
            _ = Letter.AddstringVector3floatQuaternionfloat("PRESS BUTTON", new Vector3(-20, -14, 0), 0.7f, Quaternion.Identity, 1);
        int rc = (int)(ticks / 30);
        if (rc > 10)
            rc = 10;
        float y = 14;
        for (int i = 0; i < rc; i++)
        {
            float ls = 0.5f;
            if (entry.LastRank() == i)
                ls = 1.0f;
            _ = Letter.AddintVector3floatQuaternionfloat(i + 1, new Vector3(10, y, 0), ls, Quaternion.Identity, 1);
            _ = Letter.AddintVector3floatQuaternionfloat(entry.Scores()[i], new Vector3(20, y, 0), 0.5f, Quaternion.Identity, 1);
            y -= 2;
        }
    }
}

class GearData
{
    public Vector3 Pos = Vector3.Zero;
    public float Scale = 0;
    public Quaternion Orientation = new Quaternion(0, 0, 0, 0);
    public Vector4 Color = Vector4.Zero;
}
