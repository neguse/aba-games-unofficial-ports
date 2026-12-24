using Lub;
using Lubx;

static class GtgRender
{
    static readonly List<GtgDrawCommand> commands = [];
    static readonly Dictionary<int, string> meshKeys = [];
    static readonly List<float> fullscreen = [0, 0, 0, 0, 0, 0, 0, 0];
    static readonly List<List<float>> eyes = [[], []];
    static readonly List<int> transparent = [0, 0, 0, 0];
    static readonly TextureOptions target = new TextureOptions { Target = true };
    static readonly PassOptions passOpts = new PassOptions { ClearColor = Lists.Repeat(0.0f, 4) };
    static readonly DrawOptions outputOptions = new DrawOptions { Depth = false, Cull = GfxCull.None };
    // 原作 (XNA) の AlphaBlendEnable、SourceAlpha / InverseSourceAlpha。
    // 分けて指定していないので、alpha にも同じ係数を掛ける。
    public static readonly Blend AlphaBlend = new Blend(GfxBlendFactor.SrcAlpha, GfxBlendFactor.OneMinusSrcAlpha, GfxBlendOp.Add, GfxBlendFactor.SrcAlpha, GfxBlendFactor.OneMinusSrcAlpha, GfxBlendOp.Add);
    static readonly PassOptions outputPass = new PassOptions { };
    static readonly List<Binding> outputBindings = [];
    static string outputSource = "";
    // TODO(tcs): give shader a value
    static ShaderRef shader;
    static string vertex = "";
    static string fragment = "";
    // TODO(tcs): give blank a value
    static TextureRef blank;
    static int version = 0;
    static int used = 0;
    static int pass = 0;
    static bool anchored = false;
    static readonly XrAnchor anchor = new XrAnchor { };
    static readonly List<float> matrix = Lists.Repeat(0.0f, 16);
    // TODO(tcs): give projection a value
    static List<float> projection;
    public static bool Immersive = false;

    public static bool Begin()
    {
        foreach (var eye in eyes)
            while (eye.Count < 16) eye.Add(0);
        used = 0;
        version++;
        if (vertex == null)
        {
            var source = Io.LoadText("game.vs.slang").Text ?? throw new Exception("no source");
            // TODO(tcs): nothing shows that source is there
            vertex = source;
        }
        if (fragment == null)
        {
            var source = Io.LoadText("game.fs.slang").Text ?? throw new Exception("no source");
            // TODO(tcs): nothing shows that source is there
            fragment = source;
        }
        if (vertex == null || fragment == null) return false;
        shader = Gfx.UseShader("gtg-xr", vertex, fragment);
        // TODO(tcs): the pixels are a List<byte> now
        blank = Gfx.UseTexture("blank", 1, 1, GfxPixelFormat.Rgba8, transparent, 1, new TextureOptions { });
        if (blank == null) return false;
        return shader != null;
    }
    public static void BeginMain() { pass = 2; }
    public static void BeginEdge() { pass = 0; }
    public static void BeginBloom() { pass = 1; }
    public static void EndPass() { }

    static void Add(List<float> data, Vector4 v)
    {
        data.Add(v.X); data.Add(v.Y); data.Add(v.Z); data.Add(v.W);
    }
    static GtgDrawCommand Record(GtgFrame frame, int mode)
    {
        if (used == commands.Count) commands.Add(GtgDrawCommand.Make(used));
        var command = commands[used];
        used++;
        command.Pass = pass;
        command.Mode = mode;
        // TODO(tcs): Shader of DrawOptions is gone
        command.Options.Shader = shader;
        command.Options.Depth = mode < 6 && frame.DepthEnabled;
        command.Options.DepthWrite = mode < 6 && frame.DepthEnabled;
        var data = command.Data;
        data.Clear();
        foreach (var value in frame.ViewMatrix.M) data.Add(value);
        var m = frame.ViewMatrix.M;
        if (Immersive)
        {
            // The room keeps the world's axes and follows only the camera position, at 5 cm per unit.
            var scale = 0.05f;
            for (int i = 0; i < 12; i++) data.Add(i == 0 || i == 5 || i == 10 ? scale : 0);
            data.Add((m[12]*m[0]+m[13]*m[1]+m[14]*m[2])*scale);
            data.Add((m[12]*m[4]+m[13]*m[5]+m[14]*m[6])*scale);
            data.Add((m[12]*m[8]+m[13]*m[9]+m[14]*m[10])*scale);
            data.Add(1);
        }
        else
        {
            foreach (var value in m) data.Add(value);
            projection = frame.ProjMatrix.M;
        }
        Add(data, new Vector4 { X = frame.ShadowDepthOffset, Y = mode, Z = 0, W = 0 });
        foreach (var light in frame.LightColors)
        {
            data.Add(light.X); data.Add(light.Y); data.Add(light.Z); data.Add(0);
        }
        return command;
    }
    public static void Submit(Shape shape, GtgFrame frame, List<VertexPositionColor> verts, List<int> indices, int count, int primitives, List<Vector4> a, List<Vector4> b, List<Vector4> c, int instances)
    {
        if (shape.Geometry.Count == 0)
            for (int i = 0; i < primitives * 3; i++)
            {
                var v = verts[indices[i]];
                Add(shape.Geometry, Vector4.FromVector3(v.Position, 1));
                Add(shape.Geometry, new Vector4
                {
                    X = v.Color.R / 255f,
                    Y = v.Color.G / 255f,
                    Z = v.Color.B / 255f,
                    W = v.Color.A / 255f,
                });
            }
        int mode = frame.Technique == "DepthTech" ? 0 : frame.Technique == "BloomTech" ? 1 : frame.Technique == "EdgeTech" ? 2 : frame.Technique == "ParticleTech" ? 3 : frame.Technique == "ParticleBloomTech" ? 4 : 5;
        var command = Record(frame, mode);
        for (int i = 0; i < instances; i++) { Add(command.Data, a[i]); Add(command.Data, b[i]); Add(command.Data, c[i]); }
        var keyOrNull = meshKeys.GetOrNull(shape.Id);
        if (keyOrNull == null)
        {
            var k = $"mesh{shape.Id}";
            keyOrNull = k;
            meshKeys[shape.Id] = k;
        }
        var key = keyOrNull ?? throw new Exception("no key");
        command.MeshKey = key;
        command.Geometry = shape.Geometry;
        command.Count = primitives * 3;
        command.Instances = instances;
        if (used < 2) return;
        var previous = commands[used - 2];
        if (previous.Pass != command.Pass || previous.Geometry != command.Geometry || previous.Count != command.Count ||
            previous.Options.Depth != command.Options.Depth) return;
        for (int i = 0; i < 132; i++) if (previous.Data[i] != command.Data[i]) return;
        for (int i = 132; i < command.Data.Count; i++) previous.Data.Add(command.Data[i]);
        previous.Instances += instances;
        used--;
    }
    public static void Composite(GtgFrame frame)
    {
        for (int mode = 6; mode <= 7; mode++)
        {
            var command = Record(frame, mode);
            command.MeshKey = "fullscreen";
            command.Geometry = fullscreen;
            command.Count = 3;
            command.Instances = 1;
        }
    }
    public static void Present(XrView left, XrView right)
    {
        bool immersive = right != null;
        if (immersive)
        {
            if (outputSource == null) { var source = Io.LoadText("scene.output.slang").Text ?? throw new Exception("no source"); // TODO(tcs): nothing shows that source is there
            outputSource = source; }
            if (outputSource == null) return;
            // TODO(tcs): Shader of DrawOptions is gone
            outputOptions.Shader = Gfx.UseShader("scene-output", outputSource, outputSource);
            if (!anchored) anchor.Recenter(left, right);
        }
        else if (projection == null) return;
        anchored = immersive;
        for (int i = 0; i < used; i++)
        {
            var command = commands[i];
            command.Bindings.Add(new Binding("vertices", Gfx.UseBuffer(command.MeshKey, command.Geometry, 1)));
            command.Bindings.Add(new Binding("parameters", Gfx.UseBuffer(command.Key, command.Data, version)));
        }
        for (int eye = 0; eye < (immersive ? 2 : 1); eye++)
        {
            var view = eye == 0 ? left : right;
            var values = eyes[eye];
            if (immersive)
            {
                // TODO(tcs): var eyeVp = anchor.ViewProjection(view); gives a Mat4
                anchor.ViewProjection(view, matrix);
                for (int i = 0; i < 16; i++) values[i] = matrix[i];
            }
            else
                for (int i = 0; i < 16; i++) values[i] = projection[i % 4 * 4 + i / 4];
            var eyeBuffer = Gfx.UseBuffer(eye == 0 ? "left" : "right", values, version);
            // A texture keeps its size until its version changes, and the window and the XR eyes differ in size.
            int size = view.Width * 16384 + view.Height;
            var edge = Gfx.UseTextureEmpty(eye == 0 ? "edgeL" : "edgeR", view.Width, view.Height, GfxPixelFormat.Rgba8, target);
            var bloom = Gfx.UseTextureEmpty(eye == 0 ? "bloomL" : "bloomR", view.Width, view.Height, GfxPixelFormat.Rgba8, target);
            var depth = Gfx.UseTextureEmpty(eye == 0 ? "depthL" : "depthR", view.Width, view.Height, GfxPixelFormat.Depth24Stencil8, target);
            // The window is already display-encoded; only an XR eye needs the finished image decoded.
            var scene = immersive ? Gfx.UseTextureEmpty(eye == 0 ? "sceneL" : "sceneR", view.Width, view.Height, GfxPixelFormat.Rgba8, target) : Scene.Target;
            for (int layer = 0; layer < 3; layer++)
            {
                passOpts.Target = layer == 0 ? edge : layer == 1 ? bloom : scene;
                passOpts.DepthTarget = layer == 2 && !immersive ? null : depth;
                passOpts.ClearDepth = 1;
                // TODO(tcs): nothing shows that passOpts.ClearColor is there
                var clearColor = passOpts.ClearColor;
                clearColor[0] = layer == 2 ? Stage.BackgroundR : 0;
                clearColor[1] = layer == 2 ? Stage.BackgroundG : 0;
                clearColor[2] = layer == 2 ? Stage.BackgroundB : 0;
                clearColor[3] = layer == 2 ? 1 : 0;
                Gfx.BeginPass(passOpts);
                for (int i = 0; i < used; i++)
                {
                    var command = commands[i];
                    if (command.Pass != layer) continue;
                    command.Bindings.Add(new Binding("eye", eyeBuffer));
                    command.Bindings.Add(new Binding("surface", command.Mode == 6 ? edge : command.Mode == 7 ? bloom : blank));
                    // TODO(tcs): the shader is an argument of its own now
                    // TODO(tcs): Shader of DrawOptions is gone
                    Gfx.Draw(command.Options.Shader, command.Count, command.Bindings, command.Options, command.Instances);
                }
                Gfx.EndPass();
            }
            if (!immersive) continue;
            outputPass.Target = view.Target;
            Gfx.BeginPass(outputPass);
            outputBindings.Add(new Binding("scene", scene));
            // TODO(tcs): the shader is an argument of its own now
            // TODO(tcs): Shader of DrawOptions is gone
            Gfx.Draw(outputOptions.Shader, 3, outputBindings, outputOptions);
            Gfx.EndPass();
        }
    }
}

class GtgDrawCommand
{
    public required string Key;
    public List<float> Data = [];
    // TODO(tcs): List is gone
    public List<Binding> Bindings = new Lub.List<Binding> { };
    public int Instances = 0;
    public DrawOptions Options = new DrawOptions { Cull = GfxCull.None, Blend = GtgRender.AlphaBlend };
    public List<float> Geometry = [];
    public string MeshKey = "";
    public int Count = 0;
    public int Pass = 0;
    public int Mode = 0;
    public static GtgDrawCommand Make(int index) =>
        new GtgDrawCommand { Key = $"draw{index}" };
}
