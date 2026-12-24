// 1 フレームの時間を、原作の 1 tick 以下の step に分ける。
// Begin の後、Next が true の間、1 step ずつ動かす: `clock.Begin(dt, 1f / 60); while (clock.Next()) Update();`
// 記録した step の通りに動かすときは、BeginReplay と NextReplay を使う。
class SimulationClock
{
    float phase = 0;
    float remaining = 0;
    float replayTime = 0;
    // 動かしている途中に呼んでも、そのフレームの残りの step は続けて動く。
    public void Reset() { phase = 0; replayTime = 0; }
    public void Begin(float seconds, float tickSeconds)
    {
        remaining = seconds > 0 ? Math.Min(seconds, 0.1f) / tickSeconds : 0;
    }
    public bool Next()
    {
        if (remaining <= 0.000001f) return End();
        float step = Math.Min(remaining, 1);
        remaining -= step;
        SetStep(step);
        return true;
    }
    public void BeginReplay(float seconds, float tickSeconds)
    {
        if (seconds > 0) replayTime += Math.Min(seconds, 0.1f) / tickSeconds;
    }
    // step は、次に動かす分の記録した長さ。
    public bool NextReplay(float step)
    {
        if (replayTime + 0.0001f < step) return End();
        replayTime -= step;
        SetStep(step);
        return true;
    }
    void SetStep(float step)
    {
        SimulationTime.Step = step;
        phase += step;
        SimulationTime.Emit = phase >= 1 - 0.0001f;
        if (SimulationTime.Emit) phase -= 1;
        SimulationTime.Variable = true;
    }
    static bool End()
    {
        SimulationTime.Step = 1;
        SimulationTime.Emit = true;
        SimulationTime.Variable = false;
        return false;
    }
}

static class SimulationTime
{
    // Existing tuning values use one original game tick as their time unit.
    public static float Step = 1;
    public static bool Emit = true;
    public static bool Variable = false;
    public static float Decay(float rate) => Step == 1 ? rate : Math.Pow(rate, Step);
    public static float Blend(float ratio) => Step == 1 ? ratio : 1 - Decay(1 - ratio);
    public static float FollowAndDecay(float value, float target, float ratio, float decay)
    {
        if (Step == 1) return (value + (target - value) * ratio) * decay;
        float retention = (1 - ratio) * decay;
        float equilibrium = target * ratio * decay / (1 - retention);
        return equilibrium + (value - equilibrium) * Decay(retention);
    }
    public static bool Crossed(float remaining, float threshold)
        => remaining <= threshold && remaining + Step > threshold;
    public static bool Period(float time, float period)
        => Math.Floor(time / period) != Math.Floor((time + Step) / period);
    public static float ParseStep(string text)
    {
        int count = text.ByteCount();
        if (count == 0 || count > 24) return -1;
        bool dot = false;
        bool digitSeen = false;
        int i = 0;
        while (i < count)
        {
            byte c = text.ByteAt(i);
            if (c == 'E' || c == 'e') break;
            if (c == '.' && !dot) dot = true;
            else if (c < '0' || c > '9') return -1;
            else digitSeen = true;
            i++;
        }
        if (!digitSeen) return -1;
        if (i < count)
        {
            i++;
            if (i >= count || text.ByteAt(i) != '-') return -1;
            i++;
            if (i >= count || count - i > 2) return -1;
            while (i < count)
            {
                if (text.ByteAt(i) < '0' || text.ByteAt(i) > '9') return -1;
                i++;
            }
        }
        return text.ToFloatOrNull() ?? -1;
    }
    public static float Repeat(float remaining, float interval)
        => Variable ? remaining + interval : interval;
}
