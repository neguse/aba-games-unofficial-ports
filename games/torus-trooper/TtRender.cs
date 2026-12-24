using Lub;
using Lubx;

static class TtRender
{
    static readonly List<TtDrawCommand> commands = [];
    static readonly List<TtDrawBatch> batches = [];
    static readonly List<float> vertices = [];
    static readonly List<float> faces = [];
    static readonly List<List<float>> eyeData = [[], []];
    static readonly List<int> white = [255, 255, 255, 255];
    static readonly TextureOptions textureOptions = new TextureOptions { Filter = GfxFilter.Linear, Wrap = GfxWrap.Repeat };
    static readonly PassOptions pass = new PassOptions { ClearColor = new Color(0, 0, 0) };
    static readonly TextureOptions sceneOptions = new TextureOptions { Target = true, Filter = GfxFilter.Nearest };
    static readonly DrawOptions outputOptions = new DrawOptions { Depth = false, Cull = GfxCull.None };
    static readonly List<Binding> outputBindings = [];
    static string outputSource = "";
    static int used = 0;
    static int batchCount = 0;
    static int version = 0;
    static bool anchored = false;
    static readonly XrAnchor anchor = new XrAnchor { };
    static readonly List<float> world = Lists.Repeat(0.0f, 16);
    static readonly List<float> projection = Lists.Repeat(0.0f, 16);
    static readonly List<float> eyeView = Lists.Repeat(0.0f, 16);
    static readonly List<float> modelView = Lists.Repeat(0.0f, 16);
    static readonly List<float> modelProjection = Lists.Repeat(0.0f, 16);
    static readonly List<float> from = Lists.Repeat(0.0f, 3);
    static readonly List<float> to = Lists.Repeat(0.0f, 3);
    static readonly List<float> surface = Lists.Repeat(0.0f, 3);
    static readonly List<float> up = Lists.Repeat(0.0f, 3);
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
    public static void Draw(Mesh mesh, List<float> model, List<float> tint, float width, Blend? blend, GfxCull cull, DrawImage image = null)
    {
        if (mesh.count() == 0) return;
        if (used == commands.Count) commands.Add(new TtDrawCommand { });
        var command = commands[used];
        for (int i = 0; i < 16; i++) command.Model[i] = model[i];
        command.Hud = Hud;
        for (int i = 0; i < 4; i++) command.Tint[i] = tint == null ? 1 : tint[i];
        command.Options[0] = width;
        command.Options[3] = image == null ? 0 : 1;
        command.ImageInfo[0] = image == null ? 1 : image.width;
        command.ImageInfo[1] = image == null ? 1 : image.height;
        command.ImageInfo[2] = image == null ? 0 : image.levels - 1;
        TtDrawBatch batch = batchCount == 0 ? null : batches[batchCount - 1];
        if (batch == null || batch.Image != image || !GlBlend.Same(batch.Options.Blend, blend) || batch.Options.Cull != cull)
        {
            if (batchCount == batches.Count) batches.Add(new TtDrawBatch { });
            batch = batches[batchCount];
            batchCount++;
            batch.First = faces.Count / 4; batch.Count = 0; batch.Image = image;
            batch.Options.Blend = blend; batch.Options.Cull = cull;
        }
        int offset = vertices.Count / 8;
        foreach (var value in mesh.vertices) vertices.Add(value);
        for (int i = 0; i < mesh.faces.Count; i += 4)
        {
            faces.Add(mesh.faces[i] + offset); faces.Add(mesh.faces[i + 1] + offset);
            faces.Add(mesh.faces[i + 2] + (mesh.faces[i + 3] == 1 ? 0 : offset));
            faces.Add(mesh.faces[i + 3] + used * 2);
        }
        batch.Count += mesh.count();
        used++;
    }
    static List<float> WorldView(Ship ship)
    {
        float angle = FirstPerson ? ship._relPos.x : ship._eyePos.x;
        float y = FirstPerson ? ship._relPos.y : ship._relPos.y * 0.3f - 3;
        float height = FirstPerson ? 1.5f : 8;
        TrackPosition(from, ship.tunnel, angle, y, height);
        TrackPosition(to, ship.tunnel, angle, y + 6 + (FirstPerson ? 0 : ship._relPos.y * 0.3f), FirstPerson ? height : 5);
        TrackPosition(surface, ship.tunnel, angle, y, 0);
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
    static void UpdateAnchor(XrView left, XrView right, bool focused)
    {
        if (!anchored)
        {
            anchor.Recenter(left, right);
            anchored = focused;
        }
    }
    public static void Present(Ship ship, XrView left, XrView right)
    {
        bool immersive = right != null;
        if (immersive)
        {
            if (outputSource == null)
            {
                var source = Io.LoadText("mesh.output.slang").Text ?? throw new Exception("no source");
                // TODO(tcs): nothing shows that source is there
                outputSource = source;
            }
            if (outputSource == null) return;
            // TODO(tcs): Shader of DrawOptions is gone
            outputOptions.Shader = Gfx.UseShader("tt-output", outputSource, outputSource);
            UpdateAnchor(left, right, Xr.Focused());
            _ = WorldView(ship);
        }
        var vertexBuffer = Gfx.UseBuffer("tt-vertices", vertices, version);
        var faceBuffer = Gfx.UseBuffer("tt-faces", faces, version);
        // TODO(tcs): the pixels are a List<byte> now
        var blank = Gfx.UseTexture("tt-white", 1, 1, GfxPixelFormat.Rgba8, white, 1, new TextureOptions { });
        for (int eye = 0; eye < (immersive ? 2 : 1); eye++)
        {
            var view = eye == 0 ? left : right;
            if (immersive)
            {
                // TODO(tcs): var eyeVp = anchor.ViewProjection(view); gives a Mat4
                anchor.ViewProjection(view, eyeView);
                FrameMath.Transpose(projection, eyeView);
            }
            var data = eyeData[eye]; data.Clear();
            for (int i = 0; i < used; i++)
            {
                var command = commands[i];
                if (immersive)
                {
                    FrameMath.Multiply(modelView, command.Model, command.Hud ? hudMatrix : world);
                    FrameMath.Multiply(modelProjection, modelView, projection);
                }
                Add(data, immersive ? modelProjection : command.Model);
                Add(data, command.Tint);
                data.Add(Math.Max(command.Options[0], view.Width / 640f));
                for (int j = 1; j < 4; j++) data.Add(command.Options[j]);
                Add(data, command.ImageInfo);
            }
            var drawBuffer = Gfx.UseBuffer(eye == 0 ? "tt-left-draws" : "tt-right-draws", data, version);
            var scene = immersive ? Gfx.UseTextureEmpty(eye == 0 ? "tt-left-scene" : "tt-right-scene", view.Width, view.Height, GfxPixelFormat.Rgba8, sceneOptions) : Scene.Target;
            pass.Target = scene;
            Gfx.BeginPass(pass);
            for (int i = 0; i < batchCount; i++)
            {
                var batch = batches[i];
                // TODO(tcs): Shader of DrawOptions is gone
                batch.Options.Shader = Game.shader;
                batch.Bindings.Add(new Binding("verts", vertexBuffer)); batch.Bindings.Add(new Binding("faces", faceBuffer)); batch.Bindings.Add(new Binding("draws", drawBuffer));
                var texture = batch.Image;
                var image = texture == null ? null : texture.Use(textureOptions);
                batch.Bindings.Add(new Binding("image", image ?? blank));
                batch.Range[0] = batch.First;
                batch.Viewport[0] = view.Width; batch.Viewport[1] = view.Height;
                batch.Bindings.Add(new Binding("batch", batch.Range)); batch.Bindings.Add(new Binding("viewport", batch.Viewport));
                // TODO(tcs): the shader is an argument of its own now
                // TODO(tcs): Shader of DrawOptions is gone
                Gfx.Draw(batch.Options.Shader, batch.Count, batch.Bindings, batch.Options);
            }
            Gfx.EndPass();
            if (immersive)
            {
                pass.Target = view.Target;
                Gfx.BeginPass(pass);
                outputBindings.Add(new Binding("scene", scene));
                // TODO(tcs): the shader is an argument of its own now
                // TODO(tcs): Shader of DrawOptions is gone
                Gfx.Draw(outputOptions.Shader, 3, outputBindings, outputOptions);
                Gfx.EndPass();
            }
        }
    }
}

class TtDrawCommand
{
    public bool Hud = false;
    public List<float> Model = Lists.Repeat(0.0f, 16);
    public List<float> Tint = Lists.Repeat(0.0f, 4);
    public List<float> Options = [0, 0, 0, 0];
    public List<float> ImageInfo = [0, 0, 0, 0];
}
class TtDrawBatch
{
    public int First = 0;
    public int Count = 0;
    // TODO(tcs): give Image a value
    public DrawImage Image;
    public DrawOptions Options = new DrawOptions { Depth = false };
    public List<float> Range = [0, 0, 0, 0];
    public List<float> Viewport = [0, 0, 0, 0];
    // TODO(tcs): List is gone
    public List<Binding> Bindings = new Lub.List<Binding> { };
}
