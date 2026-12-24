using Lub;

// Frame の試験が使う、合っているかの数え方と時間の刻み。
static class Verify
{
    static int failures = 0;
    static int reported = 0;

    public static void Check(bool condition, string message)
    {
        if (condition)
            return;
        failures++;
        Console.WriteLine($"FAIL {message}");
    }

    public static void Near(float actual, float expected, float tolerance, string name)
    {
        Check(Math.Abs(actual - expected) <= tolerance, $"{name}: {actual} != {expected} ±{tolerance}");
    }

    public static void Section(string name)
    {
        Console.WriteLine($"{(failures == reported ? "PASS" : "FAILED")} {name}");
        reported = failures;
    }

    // 最後に 1 回呼ぶ。失敗があれば、終わる code も 0 でなくなる。
    public static void End()
    {
        Console.WriteLine($"RESULT {failures}");
        if (failures > 0)
            throw new Exception($"{failures} checks failed");
        App.Quit();
    }

    // seconds を hz の刻みに分ける。0 は、長さの違う刻みを繰り返す。
    public static List<float> Schedule(int hz, float seconds)
    {
        if (hz > 0)
        {
            int count = (int)(hz * seconds + 0.001f);
            var regular = Lists.Repeat(1f / hz, count);
            float rest = seconds - count / (float)hz;
            if (rest > 0.0001f)
                regular.Add(rest);
            return regular;
        }
        List<float> jitter = [1f / 144, 1f / 90, 0.045f, 1f / 120, 0.004f];
        List<float> steps = [];
        float left = seconds;
        while (left > 0.000001f)
        {
            float dt = Math.Min(jitter[steps.Count % jitter.Count], left);
            steps.Add(dt);
            left -= dt;
        }
        return steps;
    }
}
