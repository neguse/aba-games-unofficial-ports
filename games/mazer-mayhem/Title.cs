// Copyright 2008 Kenta Cho. Some rights reserved.

class Title
{
    public required MmFrame Frame;
    public required Pad Pad;
    public required Record Entry;
    float cnt = 0;
    bool sPressed = false;
    public required QuadListShape Shape;
    public required BlurNormalTextureCubeListShape BallShape;
    Vector3 ballPos = new Vector3 { };
    Quaternion ballDir = new Quaternion { };
    Quaternion dirVel = new Quaternion { };
    // TODO(tcs): give scores a value
    List<int> scores;
    public static Title Make(MmFrame frame, Pad pad, Record entry)
    {
        var shape = QuadListShape.Make(frame);
        shape.Initializeintbytebytebytebyte(1024, 10, 10, 10, 255);
        return new Title
        {
            Frame = frame,
            Pad = pad,
            Entry = entry,
            Shape = shape,
            BallShape = BallShape.CreateShape(frame),
            ballPos = new Vector3 { X = 0.95f, Y = 0.5f, Z = 0 },
            ballDir = (Quaternion.Identity()).Copy(),
            dirVel = (Quaternion.CreateFromYawPitchRoll(0.01f, 0.005f, 0.0025f)).Copy(),
        };
    }

    public void Start()
    {
        cnt = 0;
        sPressed = true;
        scores = Entry.Scores();
    }

    public void Update()
    {
        cnt += SimulationTime.Step;
        ballDir *= MmTime.Rotation(dirVel);
        if (Pad.ButtonStart() || Pad.ButtonA() || Pad.ButtonL() || Pad.ButtonR())
        {
            if (!sPressed)
            {
                Frame.StartInGame();
                return;
            }
        }
        else
        {
            sPressed = false;
        }

        Shape.BeginAdd();
        _ = Letter.DrawQuadListShapestringfloatfloatfloat(Shape, "mazer", -1.5f, 1.2f, 0.06f);
        _ = Letter.DrawQuadListShapestringfloatfloatfloat(Shape, "mayhem", -1.4f, 1.0f, 0.06f);
        if (cnt % 60 < 30)
            _ = Letter.DrawQuadListShapestringfloatfloatfloat(Shape, "press fire button to start", -0.19f, -1.79f, 0.04f);
        float y = 0.5f;
        for (int i = 0; i < Record.RankingNum; i++)
        {
            _ = Letter.DrawQuadListShapeintfloatfloatfloat(Shape, i + 1, 0.8f, y, 0.05f);
            _ = Letter.DrawFixedSize(Shape, scores[(i)], 9, 1.8f, y, 0.04f);
            y -= 0.175f;
        }

        y -= 0.175f;
        if (Entry.LastRank() >= 0)
            _ = Letter.DrawQuadListShapeintfloatfloatfloat(Shape, Entry.LastRank() + 1, 0.8f, y, 0.05f);
        if (Entry.LastScore() > 0)
            _ = Letter.DrawFixedSize(Shape, Entry.LastScore(), 9, 1.8f, y, 0.05f);
        Shape.EndAdd();
    }

    public void Draw()
    {
        Frame.ChangeTechnique("BlurAlphaLightingTech");
        Frame.LookAt(new Vector3 { X = 0, Y = 0, Z = -1 }, (Vector3.Zero()).Copy(), (Vector3.Up()).Copy());
        // TODO(tcs): EffectColor is a method now: set it with a method of its own
        Frame.EffectColor() = new Vector4 { X = 1, Y = 1, Z = 1, W = 1.0f };
        // TODO(tcs): BlurColor is a method now: set it with a method of its own
        Frame.BlurColor() = new Vector4 { X = 0.2f, Y = 0.2f, Z = 0.2f, W = 0.5f };
        // TODO(tcs): BlurThickness is a method now: set it with a method of its own
        Frame.BlurThickness() = 0.1f;
        // TODO(tcs): Velocity is a method now: set it with a method of its own
        Frame.Velocity() = (Vector4.Zero()).Copy();
        BallShape.DrawVector3Quaternionfloat((ballPos).Copy(), (ballDir).Copy(), 0.2f);
        Frame.ChangeTechnique("BoardTech");
        Frame.DepthEnabled = false;
        // TODO(tcs): WorldMatrix is a method now: set it with a method of its own
        Frame.WorldMatrix() = (Matrix.Identity()).Copy();
        Shape.Draw();
        Frame.DepthEnabled = true;
    }
}
