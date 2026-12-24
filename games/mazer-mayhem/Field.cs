// Copyright 2008 Kenta Cho. Some rights reserved.

class Field
{
    const float baseDepth = 32.0f;
    public Vector2 Offset = Vector2.Zero;
    public float Deg = 0;
    Vector2 screenOffset = Vector2.Zero;
    float viewPitch = 0;
    float viewRoll = 0;

    public void Initiazlize()
    {
        Offset = Vector2.Zero;
        Deg = 0;
        screenOffset = Vector2.Zero;
        viewRoll = 0;
        viewPitch = 0;
    }

    public void UpdateScreenOffset()
    {
        screenOffset = new Vector2(Offset.X + Math.Sin(Deg) * 8.0f, Offset.Y + Math.Cos(Deg) * 8.0f);
    }

    public void SetEyePosition()
    {
        UpdateScreenOffset();
        Vector3 to = new Vector3(screenOffset.X, screenOffset.Y, 0);
        Vector2 rs = Game.frame.pad.ThumbStickRight();
        viewPitch += (rs.Y - viewPitch) * 0.1f;
        float pitch = 0.3f + viewPitch * 0.9f;
        viewRoll += (rs.X - viewRoll) * 0.1f;
        float vd = -Deg - viewRoll * Math.PI / 2;
        Vector3 from = Vector3.TransformVector3Matrix(Vector3.Backward, Matrix.CreateFromYawPitchRoll(0, pitch, 0));
        from = to + Vector3.TransformVector3Matrix(from, Matrix.CreateFromYawPitchRoll(0, 0, vd)) * baseDepth;
        Game.frame.LookAt(from, to, Vector3.TransformVector3Matrix(Vector3.Up, Matrix.CreateFromYawPitchRoll(0, 0, -Deg)));
    }

    public void SetOffset(Vector2 p, float d)
    {
        Vector2 o = p - Offset;
        float r = o.Length() - 5;
        if (r > 0)
        {
            Offset = new Vector2(Offset.X + (p.X - Offset.X) * MmTime.Follow(r * 0.01f), Offset.Y + (p.Y - Offset.Y) * MmTime.Follow(r * 0.01f));
        }

        Deg += MathUtil.NormalizeDeg(d - Deg) * SimulationTime.Blend(0.1f);
        Deg = MathUtil.NormalizeDeg(Deg);
    }

    public bool Contains(Vector2 p)
    {
        p -= screenOffset;
        return (p.Length() < 96.0f);
    }

    public bool ContainsInner(Vector2 p)
    {
        p -= screenOffset;
        return (p.Length() < 80.0f);
    }
}
