// Copyright 2009 Kenta Cho. Some rights reserved.

class Title
{
    public required GtgFrame Frame;
    public required Pad Pad;
    public required Record Entry;
    bool isButtonPressed = false;
    float ticks = 0;
    public required Shape Shape;
    public required List<GearData> Data;
    public static Title Make(GtgFrame frame, Pad pad, Record entry)
    {
        var shape = GearShape.Create(frame, 1, 0.8f, 0.2f, new Color { R = 255, G = 255, B = 255, A = 255 }, new Color
        {
            R = 255,
            G = 255,
            B = 255,
            A = 255,
        }, false);
        var data = GtgArrays.Make(1, () => new GearData { });
        data[(0)].Pos.X = -12;
        data[(0)].Pos.Y = 11;
        data[(0)].Pos.Z = 0;
        {
            data[(0)].Color.W = 1;
            data[(0)].Color.Z = data[(0)].Color.W;
            data[(0)].Color.Y = data[(0)].Color.Z;
            data[(0)].Color.X = data[(0)].Color.Y;
        }
        data[(0)].Scale = 2;
        data[(0)].Orientation = (Quaternion.Identity()).Copy();
        return new Title { Frame = frame, Pad = pad, Entry = entry, Shape = shape, Data = data };
    }

    public void Initialize()
    {
        isButtonPressed = true;
        ticks = 0;
    }

    public void Update()
    {
        int si = Pad.CheckGameStartPressed();
        if (si >= 0)
        {
            if (!isButtonPressed)
            {
                if (si < 4)
                    Pad.SetGamePadPlayerIndex(si);
                Frame.StartGame();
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
        Frame.LookAt(new Vector3 { X = 0, Y = 0, Z = 25 }, (Vector3.Zero()).Copy(), new Vector3 { X = 0, Y = 1, Z = 0 });
        _ = Letter.AddstringVector3floatQuaternionfloat("GEAR", new Vector3 { X = -20, Y = 14, Z = 0 }, 0.8f, (Quaternion.Identity()).Copy(), 1);
        _ = Letter.AddstringVector3floatQuaternionfloat("TOY", new Vector3 { X = -20, Y = 12, Z = 0 }, 0.6f, (Quaternion.Identity()).Copy(), 1);
        _ = Letter.AddstringVector3floatQuaternionfloat("GEAR", new Vector3 { X = -20, Y = 10, Z = 0 }, 0.8f, (Quaternion.Identity()).Copy(), 1);
        Shape.BeginAddInstance();
        for (int i = 0; i < 1; i++)
        {
            Shape.AddInstance((Data[(i)].Pos).Copy(), Data[(i)].Scale, (Data[(i)].Orientation).Copy(), (Data[(i)].Color).Copy());
        }

        Shape.Draw();
        if (ticks % 60 < 30)
            _ = Letter.AddstringVector3floatQuaternionfloat("PRESS BUTTON", new Vector3 { X = -20, Y = -14, Z = 0 }, 0.7f, (Quaternion.Identity()).Copy(), 1);
        int rc = (int)(ticks / 30);
        if (rc > 10)
            rc = 10;
        float y = 14;
        for (int i = 0; i < rc; i++)
        {
            float ls = 0.5f;
            if (Entry.LastRank() == i)
                ls = 1.0f;
            _ = Letter.AddintVector3floatQuaternionfloat(i + 1, new Vector3 { X = 10, Y = y, Z = 0 }, ls, (Quaternion.Identity()).Copy(), 1);
            _ = Letter.AddintVector3floatQuaternionfloat(Entry.Scores()[(i)], new Vector3 { X = 20, Y = y, Z = 0 }, 0.5f, (Quaternion.Identity()).Copy(), 1);
            y -= 2;
        }
    }
}

class GearData : ActorCopy<GearData>
{
    public Vector3 Pos = new Vector3 { };
    public float Scale = 0;
    public Quaternion Orientation = new Quaternion { };
    public Vector4 Color = new Vector4 { };
    public GearData Copy()
    {
        return new GearData
        {
            Pos = Pos.Copy(),
            Scale = Scale,
            Orientation = Orientation.Copy(),
            Color = Color.Copy()
        };
    }

    public GearData CopyActor()
    {
        return Copy();
    }
}
