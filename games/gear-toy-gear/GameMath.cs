static class GameMath
{
    public static Quaternion Rotation(Quaternion rotation)
    {
        if (SimulationTime.Step == 1) return rotation;
        float w = Math.Max(-1, Math.Min(1, rotation.W));
        float angle = Math.Atan2(Math.Sqrt(rotation.X * rotation.X + rotation.Y * rotation.Y + rotation.Z * rotation.Z), w);
        float sine = Math.Sin(angle);
        if (Math.Abs(sine) < 0.000001f) return rotation;
        float scale = Math.Sin(angle * SimulationTime.Step) / sine;
        return new Quaternion
        {
            X = rotation.X * scale,
            Y = rotation.Y * scale,
            Z = rotation.Z * scale,
            W = Math.Cos(angle * SimulationTime.Step),
        };
    }

    public static int integer(float value)
    {
        return (int)(value < 0 ? Math.Ceiling(value) : Math.Floor(value));
    }

    public static float sin(float value)
    {
        return Math.Sin(value);
    }

    public static float cos(float value)
    {
        return Math.Cos(value);
    }

    public static float sqrt(float value)
    {
        return Math.Sqrt(value);
    }

    public static int parseNonnegative(string text)
    {
        var bytes = text;
        if (bytes.ByteCount() == 0 || bytes.ByteCount() > 10)
            return -1;
        int value = 0;
        for (int i = 0; i < bytes.ByteCount(); i++)
        {
            int digit = bytes.ByteAt(i) >= 48 && bytes.ByteAt(i) <= 57 ? bytes.ByteAt(i) - 48 : -1;
            if (digit < 0 || value > 214748364 || (value == 214748364 && digit > 7))
                return -1;
            value = value * 10 + digit;
        }

        return value;
    }
}
