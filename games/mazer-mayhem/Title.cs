// Copyright 2008 Kenta Cho. Some rights reserved.

class Title
{
    float cnt = 0;
    bool sPressed = false;
    QuadListShape shape = new QuadListShape { };
    BlurNormalTextureCubeListShape ballShape = new BlurNormalTextureCubeListShape { };
    static readonly Vector3 ballPos = new Vector3(0.95f, 0.5f, 0);
    Quaternion ballDir = Quaternion.Identity;
    Quaternion dirVel = Quaternion.Identity;

    public void Init()
    {
        shape.Initializeintbytebytebytebyte(1024, 10, 10, 10, 255);
        ballShape = BallShape.CreateShape();
        dirVel = Quaternion.CreateFromYawPitchRoll(0.01f, 0.005f, 0.0025f);
    }

    public void Start()
    {
        cnt = 0;
        sPressed = true;
    }

    public void Update()
    {
        var frame = Game.frame;
        var pad = Game.frame.pad;
        var entry = Game.frame.entry;
        cnt += SimulationTime.Step;
        ballDir *= MmTime.Rotation(dirVel);
        if (pad.ButtonStart() || pad.ButtonA() || pad.ButtonL() || pad.ButtonR())
        {
            if (!sPressed)
            {
                frame.StartInGame();
                return;
            }
        }
        else
        {
            sPressed = false;
        }

        shape.BeginAdd();
        _ = Letter.DrawQuadListShapestringfloatfloatfloat(shape, "mazer", -1.5f, 1.2f, 0.06f);
        _ = Letter.DrawQuadListShapestringfloatfloatfloat(shape, "mayhem", -1.4f, 1.0f, 0.06f);
        if (cnt % 60 < 30)
            _ = Letter.DrawQuadListShapestringfloatfloatfloat(shape, "press fire button to start", -0.19f, -1.79f, 0.04f);
        float y = 0.5f;
        for (int i = 0; i < Record.RankingNum; i++)
        {
            _ = Letter.DrawQuadListShapeintfloatfloatfloat(shape, i + 1, 0.8f, y, 0.05f);
            _ = Letter.DrawFixedSize(shape, entry.Scores()[i], 9, 1.8f, y, 0.04f);
            y -= 0.175f;
        }

        y -= 0.175f;
        if (entry.LastRank() >= 0)
            _ = Letter.DrawQuadListShapeintfloatfloatfloat(shape, entry.LastRank() + 1, 0.8f, y, 0.05f);
        if (entry.LastScore() > 0)
            _ = Letter.DrawFixedSize(shape, entry.LastScore(), 9, 1.8f, y, 0.05f);
        shape.EndAdd();
    }

    public void Draw()
    {
        var frame = Game.frame;
        frame.ChangeTechnique("BlurAlphaLightingTech");
        frame.LookAt(new Vector3(0, 0, -1), Vector3.Zero, Vector3.Up);
        frame.EffectColor = new Vector4(1, 1, 1, 1.0f);
        frame.BlurColor = new Vector4(0.2f, 0.2f, 0.2f, 0.5f);
        frame.BlurThickness = 0.1f;
        frame.Velocity = Vector4.Zero;
        ballShape.DrawVector3Quaternionfloat(ballPos, ballDir, 0.2f);
        frame.ChangeTechnique("BoardTech");
        frame.DepthEnabled = false;
        frame.WorldMatrix = Matrix.Identity();
        shape.Draw();
        frame.DepthEnabled = true;
    }
}
