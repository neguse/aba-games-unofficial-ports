using Lub;
using Lubx;

static class GtgRender
{
    public static readonly List<GtgDrawCommand> commands = [];
    static readonly List<byte> transparent = [0, 0, 0, 0];
    static readonly List<float> fullscreen = [0, 0, 0, 0, 0, 0, 0, 0];
    static readonly TextureOptions target = new TextureOptions { Target = true };
    // 原作 (XNA) の AlphaBlendEnable、SourceAlpha / InverseSourceAlpha。
    // 分けて指定していないので、alpha にも同じ係数を掛ける。
    public static readonly Blend AlphaBlend = new Blend(GfxBlendFactor.SrcAlpha, GfxBlendFactor.OneMinusSrcAlpha, GfxBlendOp.Add, GfxBlendFactor.SrcAlpha, GfxBlendFactor.OneMinusSrcAlpha, GfxBlendOp.Add);
    public static int used = 0;
    static int pass = 0;
    static bool anchored = false;
    static readonly XrAnchor anchor = new XrAnchor { };
    public static bool Immersive = false;

    static ShaderRef? Shader() => Assets.Shader("gtg-xr", "game.vs.slang", "game.fs.slang");
    public static bool Begin()
    {
        used = 0;
        return Shader() != null;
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
        if (used == commands.Count) commands.Add(new GtgDrawCommand { });
        var command = commands[used];
        used++;
        command.Pass = pass;
        command.Mode = mode;
        command.Depth = mode < 6 && frame.DepthEnabled;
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
        }
        Add(data, new Vector4(frame.ShadowDepthOffset, mode, 0, 0));
        foreach (var light in frame.LightColors)
        {
            data.Add(light.X); data.Add(light.Y); data.Add(light.Z); data.Add(0);
        }
        return command;
    }
    public static void Submit(Shape shape, GtgFrame frame, List<VertexPositionColor> verts, List<int> indices, int primitives, List<Vector4> a, List<Vector4> b, List<Vector4> c, int instances)
    {
        if (shape.Geometry.Count == 0)
            for (int i = 0; i < primitives * 3; i++)
            {
                var v = verts[indices[i]];
                Add(shape.Geometry, Vector4.FromVector3(v.Position, 1));
                Add(shape.Geometry, new Vector4(v.Color.R / 255f, v.Color.G / 255f, v.Color.B / 255f, v.Color.A / 255f));
            }
        int mode = frame.Technique == "DepthTech" ? 0 : frame.Technique == "BloomTech" ? 1 : frame.Technique == "EdgeTech" ? 2 : frame.Technique == "ParticleTech" ? 3 : frame.Technique == "ParticleBloomTech" ? 4 : 5;
        var command = Record(frame, mode);
        for (int i = 0; i < instances; i++) { Add(command.Data, a[i]); Add(command.Data, b[i]); Add(command.Data, c[i]); }
        command.MeshKey = $"mesh{shape.Id}";
        command.Geometry = shape.Geometry;
        command.Count = primitives * 3;
        command.Instances = instances;
        if (used < 2) return;
        var previous = commands[used - 2];
        if (previous.Pass != command.Pass || previous.MeshKey != command.MeshKey || previous.Count != command.Count ||
            previous.Depth != command.Depth) return;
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
    // XNA の行列は行ベクトルに右から掛ける。shader は左から掛ける。
    static Mat4 Transposed(List<float> m) => new Mat4(
        m[0], m[4], m[8], m[12],
        m[1], m[5], m[9], m[13],
        m[2], m[6], m[10], m[14],
        m[3], m[7], m[11], m[15]);
    // XR の間は両眼に、そうでなければ (right が null) window に描く。
    public static void Present(XrView? left, XrView? right)
    {
        if (left is { } l && right is { } r)
        {
            if (!anchored) anchor.Recenter(l, r);
            anchored = true;
            if (Assets.Shader("scene-output", "scene.output.slang", "scene.output.slang") is not { } output) return;
            PresentXrEye("L", l, output);
            PresentXrEye("R", r, output);
            return;
        }
        anchored = false;
        var (width, height) = Gfx.Size();
        PresentEye("L", width, height, Transposed(Game.frame.ProjMatrix.M), Scene.Target, false);
    }
    static void PresentXrEye(string name, XrView view, ShaderRef output)
    {
        var scene = Gfx.UseTextureEmpty($"scene{name}", view.Width, view.Height, GfxPixelFormat.Rgba8, target);
        PresentEye(name, view.Width, view.Height, anchor.ViewProjection(view), scene, true);
        // The window is already display-encoded; only an XR eye needs the finished image decoded.
        Gfx.BeginPass(new PassOptions { Target = view.Target });
        Gfx.Draw(output, 3, [new Binding("scene", scene)], new DrawOptions { Depth = false, Cull = GfxCull.None });
        Gfx.EndPass();
    }
    static void PresentEye(string name, int width, int height, Mat4 viewProjection, TextureRef scene, bool ownDepth)
    {
        if (Shader() is not { } shader) return;
        var eye = Gfx.FrameData([viewProjection]);
        var blank = Gfx.UseTexture("blank", 1, 1, GfxPixelFormat.Rgba8, transparent, 1, new TextureOptions { });
        var edge = Gfx.UseTextureEmpty($"edge{name}", width, height, GfxPixelFormat.Rgba8, target);
        var bloom = Gfx.UseTextureEmpty($"bloom{name}", width, height, GfxPixelFormat.Rgba8, target);
        var depth = Gfx.UseTextureEmpty($"depth{name}", width, height, GfxPixelFormat.Depth24Stencil8, target);
        for (int layer = 0; layer < 3; layer++)
        {
            Gfx.BeginPass(new PassOptions
            {
                Target = layer == 0 ? edge : layer == 1 ? bloom : scene,
                DepthTarget = layer < 2 || ownDepth ? depth : null,
                ClearColor = layer == 2 ? new Color(Stage.BackgroundR, Stage.BackgroundG, Stage.BackgroundB, 1) : new Color(0, 0, 0, 0),
            });
            for (int i = 0; i < used; i++)
            {
                var command = commands[i];
                if (command.Pass != layer) continue;
                Gfx.Draw(shader, command.Count, [
                    new Binding("vertices", Gfx.UseBuffer(command.MeshKey, command.Geometry, 1)),
                    new Binding("parameters", Gfx.FrameData(command.Data)),
                    new Binding("eye", eye),
                    new Binding("surface", command.Mode == 6 ? edge : command.Mode == 7 ? bloom : blank),
                ], new DrawOptions { Cull = GfxCull.None, Blend = AlphaBlend, Depth = command.Depth, DepthWrite = command.Depth }, command.Instances);
            }
            Gfx.EndPass();
        }
    }
}

class GtgDrawCommand
{
    public List<float> Data = [];
    public int Instances = 0;
    public bool Depth = false;
    public List<float> Geometry = [];
    public string MeshKey = "";
    public int Count = 0;
    public int Pass = 0;
    public int Mode = 0;
}
