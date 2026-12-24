using Lub;
using Lubx;

static class TtRender
{
    public static readonly List<TtDrawCommand> commands = [];
    static readonly List<TtDrawBatch> batches = [];
    static readonly List<float> vertices = [];
    static readonly List<float> faces = [];
    static readonly List<byte> white = [255, 255, 255, 255];
    static readonly TextureOptions textureOptions = new TextureOptions { Filter = GfxFilter.Linear, Wrap = GfxWrap.Repeat };
    static readonly TextureOptions sceneOptions = new TextureOptions { Target = true, Filter = GfxFilter.Nearest };
    static int used = 0;
    public static int batchCount = 0;
    static int version = 0;
    static bool anchored = false;
    public static readonly XrAnchor anchor = new XrAnchor { };
    static readonly List<float> world = Lists.Repeat(0f, 16);
    // 最後に描いた眼の view-projection。
    public static List<float> projection = Lists.Repeat(0f, 16);
    static readonly List<float> modelView = Lists.Repeat(0f, 16);
    static readonly List<float> modelProjection = Lists.Repeat(0f, 16);
    static readonly List<float> from = Lists.Repeat(0f, 3);
    static readonly List<float> to = Lists.Repeat(0f, 3);
    static readonly List<float> surface = Lists.Repeat(0f, 3);
    static readonly List<float> up = Lists.Repeat(0f, 3);
    static readonly List<float> hudMatrix = [1.2f,0,0,0, 0,0.9f,0,0, 0,0,0,0, 0,0,-2,1];
    public static bool FirstPerson = false;
    public static bool Hud = false;
    public static void Begin()
    {
        used = 0; batchCount = 0; Hud = false; version++;
        vertices.Clear(); faces.Clear();
    }

    static void Add(List<float> data, List<float> values)
    {
        foreach (var value in values) data.Add(value);
    }

    public static void Draw(Mesh mesh, List<float> model, List<float>? tint, float width, Blend? blend, GfxCull cull, DrawImage? image = null)
    {
        if (mesh.count() == 0) return;
        if (used == commands.Count) commands.Add(new TtDrawCommand { });
        var command = commands[used];
        for (int i = 0; i < 16; i++) command.Model[i] = model[i];
        command.Hud = Hud;
        for (int i = 0; i < 4; i++) command.Tint[i] = tint is { } color ? color[i] : 1;
        command.Options[0] = width;
        command.Options[3] = image == null ? 0 : 1;
        command.ImageInfo[0] = image is { } w ? w.width : 1;
        command.ImageInfo[1] = image is { } h ? h.height : 1;
        command.ImageInfo[2] = image is { } l ? l.levels - 1 : 0;
        if (batchCount == 0 || !batches[batchCount - 1].Same(image, blend, cull))
        {
            if (batchCount == batches.Count) batches.Add(new TtDrawBatch { });
            var next = batches[batchCount];
            batchCount++;
            next.First = faces.Count / 4; next.Count = 0; next.Image = image;
            next.Blend = blend; next.Cull = cull;
        }

        int offset = vertices.Count / 8;
        foreach (var value in mesh.vertices) vertices.Add(value);
        for (int i = 0; i < mesh.faces.Count; i += 4)
        {
            faces.Add(mesh.faces[i] + offset); faces.Add(mesh.faces[i + 1] + offset);
            faces.Add(mesh.faces[i + 2] + (mesh.faces[i + 3] == 1 ? 0 : offset));
            faces.Add(mesh.faces[i + 3] + used * 2);
        }

        batches[batchCount - 1].Count += mesh.count();
        used++;
    }

    public static List<float> WorldView(Ship ship)
    {
        var tunnel = Game.manager.tunnel;
        float angle = FirstPerson ? ship._relPos.x : ship._eyePos.x;
        float y = FirstPerson ? ship._relPos.y : ship._relPos.y * 0.3f - 3;
        float height = FirstPerson ? 1.5f : 8;
        TrackPosition(from, tunnel, angle, y, height);
        TrackPosition(to, tunnel, angle, y + 6 + (FirstPerson ? 0 : ship._relPos.y * 0.3f), FirstPerson ? height : 5);
        TrackPosition(surface, tunnel, angle, y, 0);
        float length = 0;
        for (int i = 0; i < 3; i++) { up[i] = from[i] - surface[i]; length += up[i] * up[i]; }
        length = Math.Sqrt(length);
        for (int i = 0; i < 3; i++) up[i] /= length;
        FrameMath.LookAt(world, from, to, up, 0.05f);
        return world;
    }

    static void TrackPosition(List<float> result, Tunnel tunnel, float angle, float y, float height)
    {
        var index = tunnel.calcIndex(y);
        var p = tunnel.getPos_4_Single_Single_Int32_Single(angle, index.y, GameMath.integer(index.x),
            1 - height / tunnel.getRadius(y));
        result[0] = p.x; result[1] = p.y; result[2] = p.z;
    }

    public static void Recenter() { anchored = false; }
    public static void UpdateAnchor(XrView left, XrView right, bool focused)
    {
        if (!anchored)
        {
            anchor.Recenter(left, right);
            anchored = focused;
        }
    }

    // XR の間は両眼に、そうでなければ (right が null) window に描く。
    public static void Present(ShaderRef shader, Ship ship, XrView? left, XrView? right)
    {
        if (left is { } l && right is { } r)
        {
            if (Assets.Shader("tt-output", "mesh.output.slang", "mesh.output.slang") is not { } output) return;
            UpdateAnchor(l, r, Xr.Focused());
            _ = WorldView(ship);
            PresentXrEye("left", l, shader, output);
            PresentXrEye("right", r, shader, output);
            return;
        }

        var (width, height) = Gfx.Size();
        List<float> data = [];
        for (int i = 0; i < used; i++) AddDrawData(data, commands[i].Model, commands[i], width);
        PresentEye("left", width, height, data, shader, Scene.Target);
    }

    static void PresentXrEye(string eye, XrView view, ShaderRef shader, ShaderRef output)
    {
        projection = FrameMath.Transposed(anchor.ViewProjection(view));
        List<float> data = [];
        for (int i = 0; i < used; i++)
        {
            var command = commands[i];
            FrameMath.Multiply(modelView, command.Model, command.Hud ? hudMatrix : world);
            FrameMath.Multiply(modelProjection, modelView, projection);
            AddDrawData(data, modelProjection, command, view.Width);
        }

        var scene = Gfx.UseTextureEmpty($"tt-{eye}-scene", view.Width, view.Height, GfxPixelFormat.Rgba8, sceneOptions);
        PresentEye(eye, view.Width, view.Height, data, shader, scene);
        Gfx.BeginPass(new PassOptions { Target = view.Target, ClearColor = new Color(0, 0, 0) });
        Gfx.Draw(output, 3, [new Binding("scene", scene)], new DrawOptions { Depth = false, Cull = GfxCull.None });
        Gfx.EndPass();
    }

    static void AddDrawData(List<float> data, List<float> model, TtDrawCommand command, int width)
    {
        Add(data, model);
        Add(data, command.Tint);
        data.Add(Math.Max(command.Options[0], width / 640f));
        for (int i = 1; i < 4; i++) data.Add(command.Options[i]);
        Add(data, command.ImageInfo);
    }

    static void PresentEye(string eye, int width, int height, List<float> data, ShaderRef shader, TextureRef scene)
    {
        var vertexBuffer = Gfx.UseBuffer("tt-vertices", vertices, version);
        var faceBuffer = Gfx.UseBuffer("tt-faces", faces, version);
        var drawBuffer = Gfx.UseBuffer($"tt-{eye}-draws", data, version);
        var blank = Gfx.UseTexture("tt-white", 1, 1, GfxPixelFormat.Rgba8, white, 1, new TextureOptions { });
        Gfx.BeginPass(new PassOptions { Target = scene, ClearColor = new Color(0, 0, 0) });
        for (int i = 0; i < batchCount; i++)
        {
            var batch = batches[i];
            var texture = batch.Image is { } picture ? picture.Use(textureOptions) : null;
            Gfx.Draw(shader, batch.Count, [
                new Binding("verts", vertexBuffer),
                new Binding("faces", faceBuffer),
                new Binding("draws", drawBuffer),
                new Binding("image", texture ?? blank),
                new Binding("batch", new Vec4(batch.First, 0, 0, 0)),
                new Binding("viewport", new Vec4(width, height, 0, 0)),
            ], new DrawOptions { Blend = batch.Blend, Depth = false, Cull = batch.Cull });
        }

        Gfx.EndPass();
    }
}

class TtDrawCommand
{
    public bool Hud = false;
    public List<float> Model = Lists.Repeat(0f, 16);
    public List<float> Tint = Lists.Repeat(0f, 4);
    public List<float> Options = [0, 0, 0, 0];
    public List<float> ImageInfo = [0, 0, 0, 0];
}

// 続けて描ける、同じ設定の三角形。
class TtDrawBatch
{
    public int First = 0;
    public int Count = 0;
    public DrawImage? Image = null;
    public Blend? Blend = null;
    public GfxCull Cull = GfxCull.None;

    public bool Same(DrawImage? image, Blend? blend, GfxCull cull)
    {
        return Image == image && Blend == blend && Cull == cull;
    }
}
