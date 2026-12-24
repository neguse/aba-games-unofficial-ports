using Lub;
using Lubx;

// 一覧を描く画面と、出来上がった絵の映し方。
// window には縦横の比を保って大きく映し、XR では見る人の前に置いた板に映す。
class Canvas
{
    public const int Width = 960;
    public const int Height = 720;
    // 板の幅と、見る人から見た奥行き (メートル)
    const float PanelWidth = 2.4f;
    const float PanelZ = -2.2f;
    static readonly Color Background = new Color(0.025f, 0.04f, 0.075f);
    static readonly Color Surround = new Color(0.012f, 0.02f, 0.04f);
    static readonly List<byte> WhitePixel = [255, 255, 255, 255];

    MeshText font = new MeshText { Key = "collection-font", Path = "font.ttf", LogicalW = Width, LogicalH = Height };
    XrAnchor anchor = new XrAnchor { };

    public static TextureRef Target(string name, int width, int height)
        => Gfx.UseTextureEmpty(name, width, height, GfxPixelFormat.Rgba8, new TextureOptions { Target = true });

    public static void Begin(TextureRef target)
    {
        Gfx.BeginPass(new PassOptions { Target = target, ClearColor = Background });
    }

    public void Text(string value, float x, float y, float size, Color color)
    {
        font.Text(value, x, y + size, size, color);
    }

    public static void Rect(float x, float y, float width, float height, Color color)
    {
        var white = Gfx.UseTexture("collection-white", 1, 1, GfxPixelFormat.Rgba8, WhitePixel, 1, new TextureOptions { });
        var place = new Mat4(
            2f / Width, 0, 0, (x + width / 2) / Width * 2 - 1,
            0, 2f / Height, 0, 1 - (y + height / 2) / Height * 2,
            0, 0, 1, 0,
            0, 0, 0, 1);
        Quad(white, place, width, height, 0, color);
    }

    // 真ん中を (0, 0, z) に置いた width × height の板を、matrix で映す。
    static void Quad(TextureRef texture, Mat4 matrix, float width, float height, float z, Color tint)
    {
        if (Assets.Shader("collection-panel", "collection.slang", "collection.slang") is not { } shader) return;
        Gfx.Draw(shader, 6,
            [
                new Binding("screen", texture),
                new Binding("r0", new Vec4(matrix.M00, matrix.M01, matrix.M02, matrix.M03)),
                new Binding("r1", new Vec4(matrix.M10, matrix.M11, matrix.M12, matrix.M13)),
                new Binding("r2", new Vec4(matrix.M20, matrix.M21, matrix.M22, matrix.M23)),
                new Binding("r3", new Vec4(matrix.M30, matrix.M31, matrix.M32, matrix.M33)),
                new Binding("tint", tint),
                new Binding("place", new Vec4(width, height, z, 0)),
            ],
            new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = Blends.Alpha });
    }

    public void Recenter() { anchor.Reset(); }

    public void Present(TextureRef texture, int width, int height)
    {
        if (Xr.Active())
            PresentPanel(texture, width, height);
        else
            PresentWindow(texture, width, height);
    }

    void PresentPanel(TextureRef texture, int width, int height)
    {
        if (Xr.View(XrEye.Left, 0.05f, 100) is not { } left || Xr.View(XrEye.Right, 0.05f, 100) is not { } right) return;
        if (!anchor.IsSet()) anchor.Recenter(left, right);
        List<XrView> eyes = [left, right];
        foreach (var eye in eyes)
        {
            Gfx.BeginPass(new PassOptions { Target = eye.Target, ClearColor = Surround });
            Quad(texture, anchor.ViewProjection(eye), PanelWidth, PanelWidth * height / width, PanelZ, Color.White);
            Gfx.EndPass();
        }
    }

    static void PresentWindow(TextureRef texture, int width, int height)
    {
        var (w, h) = Gfx.Size();
        float scale = WindowRect.Of(width, height).Scale;
        Gfx.BeginPass(new PassOptions { Target = Gfx.MainTex, ClearColor = Surround });
        Quad(texture, Mat4.Identity, width * scale / w * 2, height * scale / h * 2, 0, Color.White);
        Gfx.EndPass();
    }
}

// 縦横の比を保って window に映した絵の、左上の位置 (window の px) と倍率。
record struct WindowRect(float X, float Y, float Scale)
{
    public static WindowRect Of(int width, int height)
    {
        var (w, h) = Gfx.Size();
        float scale = Math.Min((float)w / width, (float)h / height);
        return new WindowRect((w - width * scale) / 2, (h - height * scale) / 2, scale);
    }

    // window の位置を、絵の位置にする。
    public Vec2 Inside(Vec2 at) => new Vec2((at.X - X) / Scale, (at.Y - Y) / Scale);
}
