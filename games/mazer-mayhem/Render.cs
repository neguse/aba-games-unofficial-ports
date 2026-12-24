using Lub;
using Lubx;

static class MmRender
{
    static readonly List<MmDrawCommand> commands = [];
    static readonly Color32 white = new Color32(255, 255, 255, 255);
    static readonly TextureOptions target = new TextureOptions { Target = true };
    static readonly XrAnchor anchor = new XrAnchor { };
    // 原作 (XNA) の AlphaBlendEnable、SourceAlpha / InverseSourceAlpha、SeparateAlphaBlendEnabled = false。
    // alpha にも同じ係数を掛ける。
    public static readonly Blend AlphaBlend = new Blend(GfxBlendFactor.SrcAlpha, GfxBlendFactor.OneMinusSrcAlpha, GfxBlendOp.Add, GfxBlendFactor.SrcAlpha, GfxBlendFactor.OneMinusSrcAlpha, GfxBlendOp.Add);
    static int used = 0;
    static int lastShapeId = 0;
    static bool anchored = false;
    public static bool Immersive = false;

    static ShaderRef? Shader() => Assets.Shader("mm-xr", "game.vs.slang", "game.fs.slang");
    public static void Begin()
    {
        used = 0;
    }

    static void Vertex(List<float> data, Vector3 p, Vector3 n, Color32 c, Vector2 uv)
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

    // 先頭から count 個の番号の頂点を、三角形として描く。
    public static void DrawPrimitives(Shape shape, PrimitiveListShape list, int count)
    {
        if (shape.meshVersion != list.version)
        {
            shape.data.Clear();
            for (int i = 0; i < count; i++)
            {
                var v = list.Verts[list.indices[i]];
                Vertex(shape.data, v.Position, Vector3.Zero, v.Color, Vector2.Zero);
            }

            shape.meshVersion = list.version;
        }

        Submit(shape, count);
    }

    public static void DrawCubes(Shape shape, List<VertexPositionNormalTexture> vertices, List<int> indices, int count, int meshVersion)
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

        Submit(shape, count);
    }

    static void AddVector(List<float> data, Vector4 v)
    {
        data.Add(v.X);
        data.Add(v.Y);
        data.Add(v.Z);
        data.Add(v.W);
    }

    static void Submit(Shape shape, int count)
    {
        if (count <= 0 || Shader() == null)
            return;
        if (shape.id == 0)
        {
            lastShapeId++;
            shape.id = lastShapeId;
        }

        var frame = Game.frame;
        if (used == commands.Count) commands.Add(new MmDrawCommand { });
        var command = commands[used];
        used++;
        var paramsData = command.Data;
        paramsData.Clear();
        foreach (var x in frame.WorldMatrix.M)
            paramsData.Add(x);
        foreach (var x in frame.ViewMatrix.M)
            paramsData.Add(x);
        foreach (var x in frame.ProjMatrix.M)
            paramsData.Add(x);
        List<float> m = frame.WorldMatrix.M;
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
        AddVector(paramsData, frame.LightVector);
        AddVector(paramsData, frame.EffectColor);
        AddVector(paramsData, frame.BlurColor);
        AddVector(paramsData, new Vector4(210 / 255f, 210 / 255f, 210 / 255f, 1));
        AddVector(paramsData, frame.Velocity);
        int mode = frame.Technique == "SimpleTech" ? 0 : frame.Technique == "SimpleFogTech" ? 1 : frame.Technique == "BoardTech" ? 2 : frame.Technique == "BlurLightingTech" ? 3 : frame.Technique == "BlurAlphaLightingTech" ? 4 : 5;
        AddVector(paramsData, new Vector4(frame.BlurThickness, mode, frame.Hud ? 1 : 0, Immersive ? 1 : 0));
        command.MeshKey = $"mesh{shape.id}";
        command.Geometry = shape.data;
        command.MeshVersion = shape.meshVersion;
        command.Count = count;
        command.Depth = frame.DepthEnabled;
        command.Instances = 1;
        if (used < 2) return;
        var previous = commands[used - 2];
        if (previous.MeshKey != command.MeshKey || previous.MeshVersion != command.MeshVersion ||
            previous.Count != count || previous.Depth != command.Depth) return;
        foreach (var value in paramsData) previous.Data.Add(value);
        previous.Instances++;
        used--;
    }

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
        PresentEye(Mat4.Identity, Scene.Target, null);
    }

    static void PresentXrEye(string name, XrView view, ShaderRef output)
    {
        var scene = Gfx.UseTextureEmpty($"scene{name}", view.Width, view.Height, GfxPixelFormat.Rgba8, target);
        var depth = Gfx.UseTextureEmpty($"depth{name}", view.Width, view.Height, GfxPixelFormat.Depth24Stencil8, target);
        PresentEye(anchor.ViewProjection(view), scene, depth);
        // 眼の描き先は別の depth と組めないので、texture に描き終えた絵を写す。
        Gfx.BeginPass(new PassOptions { Target = view.Target });
        Gfx.Draw(output, 3, [new Binding("scene", scene)], new DrawOptions { Depth = false, Cull = GfxCull.None });
        Gfx.EndPass();
    }

    static void PresentEye(Mat4 viewProjection, TextureRef scene, TextureRef? depth)
    {
        var eye = Gfx.FrameData([viewProjection]);
        Gfx.BeginPass(new PassOptions { Target = scene, DepthTarget = depth, ClearColor = new Color(210 / 255f, 210 / 255f, 210 / 255f), ClearDepth = 1 });
        if (Shader() is { } shader)
        {
            for (int i = 0; i < used; i++)
            {
                var command = commands[i];
                Gfx.Draw(shader, command.Count, [
                    new Binding("vertices", Gfx.UseBuffer(command.MeshKey, command.Geometry, command.MeshVersion)),
                    new Binding("parameters", Gfx.FrameData(command.Data)),
                    new Binding("eye", eye),
                ], new DrawOptions { Cull = GfxCull.None, Blend = AlphaBlend, Depth = command.Depth, DepthWrite = command.Depth }, command.Instances);
            }
        }

        Gfx.EndPass();
    }
}

class MmDrawCommand
{
    public List<float> Data = [];
    public int Instances = 0;
    public bool Depth = false;
    public List<float> Geometry = [];
    public string MeshKey = "";
    public int Count = 0;
    public int MeshVersion = 0;
}
