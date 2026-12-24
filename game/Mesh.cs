using Lub;

class DrawImage
{
    public required string key;
    public string path = "";
    public required int width;
    public required int height;
    public required int atlasHeight;
    public required int levels;
    public required List<byte> pixels;
    // TODO(tcs): give texture a value
    public TextureRef texture;

    // A file-backed image stays null until its PNG is available.
    public TextureRef Use(TextureOptions options)
    {
        // TODO(tcs): an assignment gives no value: write it on a line of its own
        if (path == null)
            return texture = Gfx.UseTexture(key, width, atlasHeight, GfxPixelFormat.Rgba8, pixels, texture == null ? (int?)null : texture.Version, options);
        var image = Png.Load(path);
        if (image.Pixels is { } bytes)
            texture = Gfx.UseTexture(key, width, atlasHeight, GfxPixelFormat.Rgba8, bytes, image.Version, options);
        return texture;
    }
}

// 原作の glBlendFunc(src, dst) の式。
// 色 (rgb) は原作の係数で混ぜる。
// alpha は原作では誰も読まないが、作品選択の画面が作品の画面の texture を alpha で重ねるので、不透明に描いた画面が不透明のまま残る式にする。
static class GlBlend
{
    public static readonly Blend SrcAlphaOne = new Blend(GfxBlendFactor.SrcAlpha, GfxBlendFactor.One, GfxBlendOp.Add, GfxBlendFactor.One, GfxBlendFactor.One, GfxBlendOp.Add);
    public static readonly Blend SrcAlphaOneMinusSrcAlpha = new Blend(GfxBlendFactor.SrcAlpha, GfxBlendFactor.OneMinusSrcAlpha, GfxBlendOp.Add, GfxBlendFactor.One, GfxBlendFactor.OneMinusSrcAlpha, GfxBlendOp.Add);
    public static readonly Blend OneOne = new Blend(GfxBlendFactor.One, GfxBlendFactor.One, GfxBlendOp.Add, GfxBlendFactor.One, GfxBlendFactor.One, GfxBlendOp.Add);
    public static readonly Blend DstColorZero = new Blend(GfxBlendFactor.Dst, GfxBlendFactor.Zero, GfxBlendOp.Add, GfxBlendFactor.DstAlpha, GfxBlendFactor.Zero, GfxBlendOp.Add);
    // 同じ式か (null は blend なしで、null どうしだけが同じ)。
    public static bool Same(Blend? aOrNull, Blend? bOrNull)
    {
        if (aOrNull is not { } a || bOrNull is not { } b) return aOrNull == null && bOrNull == null;
        Blend x = a;
        Blend y = b;
        return x.Src == y.Src && x.Dst == y.Dst && x.Op == y.Op
            && x.SrcAlpha == y.SrcAlpha && x.DstAlpha == y.DstAlpha && x.OpAlpha == y.OpAlpha;
    }
}

// 原作の display list の一続きの区間。
// hasBlend の区間は、記録したときの glBlendFunc (blend、null は blend なし) で描く。
// 無い区間は描く側の blend を使う。
// material はゲームが区間ごとに持つ値 (cull など)。
class MeshRange
{
    public required int first;
    public required int count;
    public int material = 0;
    public bool hasBlend = false;
    public Blend? blend = null;
}

class Mesh
{
    static DrawImage white = new DrawImage { key = "mesh-white", width = 1, height = 1, atlasHeight = 1, levels = 1, pixels = [255, 255, 255, 255] };
    public List<float> vertices = [];
    public List<float> faces = [];
    public List<MeshRange> ranges = [];
    public required string key;
    // TODO(tcs): give vertexBuffer a value
    BufferRef vertexBuffer;
    // TODO(tcs): give faceBuffer a value
    BufferRef faceBuffer;
    public void Clear()
    {
        vertices.Clear(); faces.Clear(); ranges.Clear();
        vertexBuffer = null; faceBuffer = null;
    }
    public int vertexCount() { return vertices.Count / 8; }
    public int count() { return faces.Count / 4 * 3; }
    public void Vertex(float x, float y, float z, List<float> color, List<float> transform = null, bool inheritColor = false)
    {
        if (transform != null)
        {
            float px = x;
            float py = y;
            float pz = z;
            x = transform[0] * px + transform[4] * py + transform[8] * pz + transform[12];
            y = transform[1] * px + transform[5] * py + transform[9] * pz + transform[13];
            z = transform[2] * px + transform[6] * py + transform[10] * pz + transform[14];
        }
        vertices.Add(x); vertices.Add(y); vertices.Add(z); vertices.Add(color == null || inheritColor ? 1 : 0);
        for (int i = 0; i < 4; i++) vertices.Add(color == null ? 1 : color[i]);
        vertexBuffer = null;
    }
    public void Append(Mesh source, List<float> model)
    {
        int baseVertex = vertexCount();
        int baseFace = count();
        for (int i = 0; i < source.vertices.Count; i += 8)
            Vertex(source.vertices[i], source.vertices[i + 1], source.vertices[i + 2],
                [source.vertices[i + 4], source.vertices[i + 5], source.vertices[i + 6], source.vertices[i + 7]], model, source.vertices[i + 3] > 0);
        for (int i = 0; i < source.faces.Count; i += 4)
        {
            faces.Add(source.faces[i] + baseVertex); faces.Add(source.faces[i + 1] + baseVertex);
            faces.Add(source.faces[i + 2] + (source.faces[i + 3] == 1 ? 0 : baseVertex)); faces.Add(source.faces[i + 3]);
        }
        foreach (var range in source.ranges)
            ranges.Add(new MeshRange { first = baseFace + range.first, count = range.count, material = range.material, hasBlend = range.hasBlend, blend = range.blend });
        faceBuffer = null;
    }
    public void Triangle(int a, int b, int c)
    {
        faces.Add(a); faces.Add(b); faces.Add(c); faces.Add(0);
        faceBuffer = null;
    }
    public void Fan(int first, int count)
    {
        for (int i = 1; i < count - 1; i++) Triangle(first, first + i, first + i + 1);
    }
    public void Quads(int first, int count)
    {
        for (int i = first; i + 3 < first + count; i += 4)
        {
            Triangle(i, i + 1, i + 2); Triangle(i, i + 2, i + 3);
        }
    }
    public void Line(int a, int b)
    {
        faces.Add(a); faces.Add(b); faces.Add(0); faces.Add(1);
        faces.Add(a); faces.Add(b); faces.Add(3); faces.Add(1);
        faceBuffer = null;
    }
    public void LineStrip(int first, int count, bool loop = false)
    {
        for (int i = 0; i < count - 1; i++) Line(first + i, first + i + 1);
        if (loop && count > 1) Line(first + count - 1, first);
    }
    public void AddRange(int first, int material)
    {
        if (count() == first) return;
        var lastOrNull = ranges.Count > 0 ? ranges[ranges.Count - 1] : null;
        if (lastOrNull is { } last && last.material == material && !last.hasBlend)
            last.count += count() - first;
        else ranges.Add(new MeshRange { first = first, count = count() - first, material = material });
    }
    // first からの区間を、記録したときの blend で描く区間にする。
    public void AddBlendRange(int first, Blend? blend)
    {
        if (count() == first) return;
        var lastOrNull = ranges.Count > 0 ? ranges[ranges.Count - 1] : null;
        if (lastOrNull is { } last && last.hasBlend && GlBlend.Same(last.blend, blend))
            last.count += count() - first;
        else ranges.Add(new MeshRange { first = first, count = count() - first, hasBlend = true, blend = blend });
    }
    public List<Binding> Bindings(List<float> model, List<float> color = null, float width = 1, int first = 0, DrawImage image = null, float viewportWidth = 640, float viewportHeight = 480)
    {
        vertexBuffer = Gfx.UseBuffer($"{key}-vertices", vertices, vertexBuffer == null ? (int?)null : vertexBuffer.Version);
        faceBuffer = Gfx.UseBuffer($"{key}-faces", faces, faceBuffer == null ? (int?)null : faceBuffer.Version);
        var options = new TextureOptions { Filter = GfxFilter.Linear, Wrap = GfxWrap.Repeat };
        var source = image == null ? white : image;
        var texture = source.Use(options);
        if (texture == null) texture = white.Use(options);
        // TODO(tcs): List is gone
        List<Binding> bindings = new Lub.List<Binding> { };
        bindings.Add(new Binding("image", texture));
        bindings.Add(new Binding("verts", vertexBuffer));
        bindings.Add(new Binding("faces", faceBuffer));
        bindings.Add(new Binding("model", model));
        bindings.Add(new Binding("tint", color == null ? [1, 1, 1, 1] : color));
        bindings.Add(new Binding("options", new Vec4(width, 0, first, image == null ? 0 : 1)));
        bindings.Add(new Binding("viewport", new Vec4(viewportWidth, viewportHeight, 0, 0)));
        bindings.Add(new Binding("imageInfo", new Vec4(source.width, source.height, source.levels - 1, 0)));
        return bindings;
    }
}
