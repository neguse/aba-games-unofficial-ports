using Lub;
using Lubx;

// 描いた画素を読み戻して確かめる。`--readback-fixed-latency` で動かす: frame N に頼んだ読み戻しは、frame N+2 にちょうど届く。
// 1 段を 1 frame に描き、その段が頼んだ読み戻しが届いたところで確かめる。
// 描く target は 16x16 で、真ん中の 1 画素を見る (row で、見る行を変えられる)。
class RenderingReadback
{
    const int Latency = 2;
    const float Tolerance = 1.5f;
    int frame = 0;
    int step = 0;
    List<PendingRead> reads = [];
    List<float> completed = [];

    // 色の期待する値は 0 から 1。r、g、b、a の、書いた分だけを見る。
    public void Read(TextureRef texture, string key, string name, List<float> expected, int row = 8)
    {
        Request(texture, key, name, ReadCheck.Color, expected, row);
    }

    void Request(TextureRef texture, string key, string name, ReadCheck check, List<float> expected, int row)
    {
        Gfx.RequestRead(key, texture, frame);
        reads.Add(new PendingRead { Frame = frame, Key = key, Name = name, Check = check, Expected = expected, Row = row });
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
            color.Add(bytes[read.Row * pixels.Stride + 8 * 4 + c]);
        if (read.Check == ReadCheck.Completed)
        {
            completed = color;
            return;
        }
        var expected = read.Expected;
        if (read.Check == ReadCheck.Eye)
            expected = [completed[0] / 255, completed[1] / 255, completed[2] / 255, 1];
        for (int c = 0; c < expected.Count; c++)
            Verify.Near(color[c], expected[c] * 255, Tolerance, $"{read.Name} channel {c}");
    }

    // 出来上がった絵 scene を、XR の眼に渡すときの shader で描き、眼に渡る色が絵の色と同じかを見る。
    // 続けて何度も呼ぶときは、key を変える。
    public void Output(TextureRef scene, string path = "scene.output.slang", string key = "output")
    {
        if (Assets.Shader("output-test", path, path) is not { } shader)
        {
            Verify.Check(false, "XR output shader must compile");
            return;
        }
        var eye = Gfx.UseTextureEmpty("eye-test", 16, 16, GfxPixelFormat.Rgba8, new TextureOptions { Target = true });
        Gfx.BeginPass(new PassOptions { Target = eye });
        Gfx.Draw(shader, 3, [new Binding("scene", scene)], new DrawOptions { Depth = false, Cull = GfxCull.None });
        Gfx.EndPass();
        Request(scene, $"{key}-completed-read", "Completed image", ReadCheck.Completed, [], 8);
        Request(eye, $"{key}-eye-read", "Completed image to XR eye", ReadCheck.Eye, [], 8);
    }
}

interface IRenderingSteps
{
    int StepCount();
    void Draw(int step, RenderingReadback readback);
}

// Completed は値を覚えるだけで、次の Eye がそれを使う。
enum ReadCheck { Color, Completed, Eye }

class PendingRead
{
    public required int Frame;
    public required string Key;
    public required string Name;
    public required ReadCheck Check;
    public required List<float> Expected;
    public required int Row;
}
