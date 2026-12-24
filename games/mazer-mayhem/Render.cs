using Lub;
using Lubx;

static class MmRender
{
    static readonly List<MmDrawCommand> commands = [];
    static readonly List<List<float>> eyes = [[], []];
    static readonly Vector3 zeroNormal = new Vector3 { };
    static readonly Vector2 zeroUv = new Vector2 { };
    static readonly Color white = new Color { R = 255, G = 255, B = 255, A = 255 };
    static readonly TextureOptions target = new TextureOptions { Target = true };
    static readonly PassOptions pass = new PassOptions { ClearColor = new Color(210 / 255f, 210 / 255f, 210 / 255f) };
    static readonly XrAnchor anchor = new XrAnchor { };
    static readonly List<float> matrix = Lists.Repeat(0.0f, 16);
    static readonly DrawOptions outputOptions = new DrawOptions { Depth = false, Cull = GfxCull.None };
    // 原作 (XNA) の AlphaBlendEnable、SourceAlpha / InverseSourceAlpha、SeparateAlphaBlendEnabled = false。
    // alpha にも同じ係数を掛ける。
    public static readonly Blend AlphaBlend = new Blend(GfxBlendFactor.SrcAlpha, GfxBlendFactor.OneMinusSrcAlpha, GfxBlendOp.Add, GfxBlendFactor.SrcAlpha, GfxBlendFactor.OneMinusSrcAlpha, GfxBlendOp.Add);
    static readonly PassOptions outputPass = new PassOptions { };
    static readonly List<Binding> outputBindings = [];
    static string outputSource = "";
    // TODO(tcs): give shader a value
    static ShaderRef shader;
    static string vertexSource = "";
    static string fragment = "";
    static int version = 0;
    static int used = 0;
    static bool anchored = false;
    public static bool Immersive = false;
    public static void Begin()
    {
        version++;
        used = 0;
        foreach (var eye in eyes) while (eye.Count < 16) eye.Add(0);
        if (vertexSource == null) { var source = Io.LoadText("game.vs.slang").Text ?? throw new Exception("no source"); // TODO(tcs): nothing shows that source is there
        vertexSource = source; }
        if (fragment == null) { var source = Io.LoadText("game.fs.slang").Text ?? throw new Exception("no source"); // TODO(tcs): nothing shows that source is there
        fragment = source; }
        if (vertexSource != null && fragment != null) shader = Gfx.UseShader("mm-xr", vertexSource, fragment);
    }

    static void Vertex(List<float> data, Vector3 p, Vector3 n, Color c, Vector2 uv)
    {
        data.Add(p.X);
        data.Add(p.Y);
        data.Add(p.Z);
        data.Add(1);
        data.Add(n.X);
        data.Add(n.Y);
        data.Add(n.Z);
        // Direct3D 9 supplies w = 1 when FLOAT3 is read as float4.
        data.Add(1);
        data.Add(c.R / 255f);
        data.Add(c.G / 255f);
        data.Add(c.B / 255f);
        data.Add(c.A / 255f);
        data.Add(uv.X);
        data.Add(uv.Y);
        data.Add(0);
        data.Add(0);
    }

    public static void DrawShapeMmFrameVertexPositionColorArrayintArrayintint(Shape shape, MmFrame frame, List<VertexPositionColor> vertices, List<int> indices, int count, int meshVersion)
    {
        if (shape.meshVersion != meshVersion)
        {
            shape.data.Clear();
            for (int i = 0; i < count; i++)
            {
                var v = vertices[indices[i]];
                Vertex(shape.data, v.Position, zeroNormal, v.Color, zeroUv);
            }

            shape.meshVersion = meshVersion;
        }

        Submit(shape, frame, count, meshVersion);
    }

    public static void DrawShapeMmFrameVertexPositionNormalTextureArrayintArrayintint(Shape shape, MmFrame frame, List<VertexPositionNormalTexture> vertices, List<int> indices, int count, int meshVersion)
    {
        if (shape.meshVersion != meshVersion)
        {
            shape.data.Clear();
            for (int i = 0; i < count; i++)
            {
                var v = vertices[indices[i]];
                Vertex(shape.data, v.Position, v.Normal, white, v.TextureCoordinate);
            }

            shape.meshVersion = meshVersion;
        }

        Submit(shape, frame, count, meshVersion);
    }

    static void AddVector(List<float> data, Vector4 v)
    {
        data.Add(v.X);
        data.Add(v.Y);
        data.Add(v.Z);
        data.Add(v.W);
    }

    static void Submit(Shape shape, MmFrame frame, int count, int meshVersion)
    {
        if (count <= 0 || shader == null)
            return;
        if (used == commands.Count) commands.Add(MmDrawCommand.Make(used));
        var command = commands[used];
        used++;
        var paramsData = command.Data;
        paramsData.Clear();
        foreach (var x in frame.storedWorldMatrix.M)
            paramsData.Add(x);
        foreach (var x in frame.storedViewMatrix.M)
            paramsData.Add(x);
        foreach (var x in frame.storedProjMatrix.M)
            paramsData.Add(x);
        List<float> m = frame.storedWorldMatrix.M;
        float a = m[0];
        float b = m[1];
        float c = m[2];
        float d = m[4];
        float e = m[5];
        float f = m[6];
        float g = m[8];
        float h = m[9];
        float i = m[10];
        float determinant = a * (e * i - f * h) - b * (d * i - f * g) + c * (d * h - e * g);
        List<float> normal = [
            (e * i - f * h) / determinant,
            (f * g - d * i) / determinant,
            (d * h - e * g) / determinant,
            0,
            (c * h - b * i) / determinant,
            (a * i - c * g) / determinant,
            (b * g - a * h) / determinant,
            0,
            (b * f - c * e) / determinant,
            (c * d - a * f) / determinant,
            (a * e - b * d) / determinant,
            0,
            0,
            0,
            0,
            1
        ];
        foreach (var x in normal)
            paramsData.Add(x);
        AddVector(paramsData, frame.LightVector());
        AddVector(paramsData, frame.storedEffectColor);
        AddVector(paramsData, frame.storedBlurColor);
        AddVector(paramsData, new Vector4 { X = 210 / 255f, Y = 210 / 255f, Z = 210 / 255f, W = 1 });
        AddVector(paramsData, frame.storedVelocity);
        int mode = frame.Technique == "SimpleTech" ? 0 : frame.Technique == "SimpleFogTech" ? 1 : frame.Technique == "BoardTech" ? 2 : frame.Technique == "BlurLightingTech" ? 3 : frame.Technique == "BlurAlphaLightingTech" ? 4 : 5;
        AddVector(paramsData, new Vector4
        {
            X = frame.storedBlurThickness,
            Y = mode,
            Z = frame.Hud ? 1 : 0,
            W = Immersive ? 1 : 0,
        });
        command.MeshKey = $"mesh{shape.id}";
        command.Geometry = shape.data;
        command.MeshVersion = meshVersion;
        command.Count = count;
        // TODO(tcs): Shader of DrawOptions is gone
        command.Options.Shader = shader;
        command.Options.Depth = frame.DepthEnabled;
        command.Options.DepthWrite = frame.DepthEnabled;
        command.Instances = 1;
        if (used < 2) return;
        var previous = commands[used - 2];
        if (previous.Geometry != command.Geometry || previous.MeshVersion != meshVersion ||
            previous.Count != count || previous.Options.Depth != command.Options.Depth) return;
        foreach (var value in paramsData) previous.Data.Add(value);
        previous.Instances++;
        used--;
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
        anchored = immersive;
        for (int i = 0; i < used; i++)
        {
            var command = commands[i];
            command.Bindings.Add(new Binding("vertices", Gfx.UseBuffer(command.MeshKey, command.Geometry, command.MeshVersion)));
            command.Bindings.Add(new Binding("parameters", Gfx.UseBuffer(command.Key, command.Data, version)));
        }
        for (int eye = 0; eye < (immersive ? 2 : 1); eye++)
        {
            var view = eye == 0 ? left : right;
            if (immersive)
            {
                // TODO(tcs): var eyeVp = anchor.ViewProjection(view); gives a Mat4
                anchor.ViewProjection(view, matrix);
                for (int i = 0; i < 16; i++) eyes[eye][i] = matrix[i];
            }
            var eyeBuffer = Gfx.UseBuffer(eye == 0 ? "left" : "right", eyes[eye], version);
            // A texture keeps its size until its version changes, and an XR eye can change size between sessions.
            int size = view.Width * 16384 + view.Height;
            // The window is already display-encoded; only an XR eye needs the finished image decoded.
            var scene = immersive ? Gfx.UseTextureEmpty(eye == 0 ? "sceneL" : "sceneR", view.Width, view.Height, GfxPixelFormat.Rgba8, target) : Scene.Target;
            pass.Target = scene;
            pass.DepthTarget = immersive ? Gfx.UseTextureEmpty(eye == 0 ? "depthL" : "depthR", view.Width, view.Height, GfxPixelFormat.Depth24Stencil8, target) : null;
            pass.ClearDepth = 1;
            Gfx.BeginPass(pass);
            for (int i = 0; i < used; i++)
            {
                var command = commands[i];
                command.Bindings.Add(new Binding("eye", eyeBuffer));
                // TODO(tcs): the shader is an argument of its own now
                // TODO(tcs): Shader of DrawOptions is gone
                Gfx.Draw(command.Options.Shader, command.Count, command.Bindings, command.Options, command.Instances);
            }
            Gfx.EndPass();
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

class MmDrawCommand
{
    public required string Key;
    public List<float> Data = [];
    // TODO(tcs): List is gone
    public List<Binding> Bindings = new Lub.List<Binding> { };
    public int Instances = 0;
    public DrawOptions Options = new DrawOptions { Cull = GfxCull.None, Blend = MmRender.AlphaBlend };
    public List<float> Geometry = [];
    public string MeshKey = "";
    public int Count = 0;
    public int MeshVersion = 0;
    public static MmDrawCommand Make(int index) =>
        new MmDrawCommand { Key = $"draw{index}" };
}
