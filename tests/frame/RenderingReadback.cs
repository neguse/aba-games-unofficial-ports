using Lub;
using Lubx;

// 描いた画素を読み戻して確かめる。`--readback-fixed-latency` で動かす: frame N に頼んだ読み戻しは、frame N+2 にちょうど届く。
// 1 段を 1 frame に描き、その段が頼んだ読み戻しが届いたところで確かめる。
// 描く target は 16x16 で、真ん中の 1 画素を見る。
class RenderingReadback
{
    const int Latency = 2;
    const float Tolerance = 1.5f;
    int frame = 0;
    int step = 0;
    List<PendingRead> reads = [];
    List<float> encoded = [];

    // 色の期待する値は 0 から 1。r、g、b、a の、書いた分だけを見る。
    public void Read(TextureRef texture, string key, string name, List<float> expected)
    {
        Request(texture, key, name, ReadCheck.Color, expected);
    }

    void Request(TextureRef texture, string key, string name, ReadCheck check, List<float> expected)
    {
        Gfx.RequestRead(key, texture, frame);
        reads.Add(new PendingRead { Frame = frame, Key = key, Name = name, Check = check, Expected = expected });
    }

    // 毎 frame 1 回呼ぶ。全部の段を描き、読み戻しを確かめ終えたら true。
    public bool Frame(IRenderingSteps steps)
    {
        while (reads.Count > 0 && reads[0].Frame + Latency <= frame)
        {
            var read = reads[0];
            reads.RemoveAt(0);
            if (Gfx.TakeRead(read.Key) is { } pixels && pixels.Id == read.Frame)
                Compare(read, pixels);
            else
                Verify.Check(false, $"{read.Name}: the readback of frame {read.Frame} is not there in frame {frame}");
        }
        if (step < steps.StepCount())
        {
            steps.Draw(step, this);
            step++;
        }
        frame++;
        return step >= steps.StepCount() && reads.Count == 0;
    }

    void Compare(PendingRead read, TextureRead pixels)
    {
        var bytes = pixels.Pixels.ToList();
        List<float> color = [];
        for (int c = 0; c < 4; c++)
            color.Add(bytes[8 * pixels.Stride + 8 * 4 + c]);
        if (read.Check == ReadCheck.Encoded)
        {
            encoded = color;
            return;
        }
        var expected = read.Expected;
        if (read.Check == ReadCheck.Decoded)
        {
            expected = [0, 0, 0, 1];
            for (int c = 0; c < 3; c++)
            {
                float value = encoded[c] / 255;
                expected[c] = value <= 0.04045f ? value / 12.92f : Math.Pow((value + 0.055f) / 1.055f, 2.4f);
            }
        }
        for (int c = 0; c < expected.Count; c++)
            Verify.Near(color[c], expected[c] * 255, Tolerance, $"{read.Name} channel {c}");
    }

    // 出来上がった絵 scene を、XR の眼に渡すときの shader で描き、sRGB を解いた値になるかを見る。
    public void Output(TextureRef scene)
    {
        if (Assets.Shader("output-test", "scene.output.slang", "scene.output.slang") is not { } shader)
        {
            Verify.Check(false, "XR output shader must compile");
            return;
        }
        var linear = Gfx.UseTextureEmpty("linear-test", 16, 16, GfxPixelFormat.Rgba8, new TextureOptions { Target = true });
        Gfx.BeginPass(new PassOptions { Target = linear });
        Gfx.Draw(shader, 3, [new Binding("scene", scene)], new DrawOptions { Depth = false, Cull = GfxCull.None });
        Gfx.EndPass();
        Request(scene, "encoded-test", "Completed image", ReadCheck.Encoded, []);
        Request(linear, "linear-read", "Completed image to XR linear output", ReadCheck.Decoded, []);
    }
}

interface IRenderingSteps
{
    int StepCount();
    void Draw(int step, RenderingReadback readback);
}

// Encoded は値を覚えるだけで、次の Decoded がそれを使う。
enum ReadCheck { Color, Encoded, Decoded }

class PendingRead
{
    public required int Frame;
    public required string Key;
    public required string Name;
    public required ReadCheck Check;
    public required List<float> Expected;
}
