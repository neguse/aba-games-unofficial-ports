static class MmTime
{
    public static float Follow(float ratio) => SimulationTime.Step == 1 ? ratio : SimulationTime.Blend(Math.Min(1, ratio));

    public static Quaternion Rotation(Quaternion rotation)
    {
        if (SimulationTime.Step == 1) return rotation;
        float sine = Math.Sqrt(rotation.X * rotation.X + rotation.Y * rotation.Y + rotation.Z * rotation.Z);
        float angle = Math.Atan2(sine, rotation.W);
        if (Math.Abs(sine) < 0.00001f) return Quaternion.Identity();
        float ratio = Math.Sin(angle * SimulationTime.Step) / sine;
        return new Quaternion
        {
            X = rotation.X * ratio,
            Y = rotation.Y * ratio,
            Z = rotation.Z * ratio,
            W = Math.Cos(angle * SimulationTime.Step),
        };
    }
}
