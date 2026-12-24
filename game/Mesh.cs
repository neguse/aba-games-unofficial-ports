using Lub;

// PNG の画像。
class DrawImage
{
    public required string key;
    public required string path;
    public required int width;
    public required int height;
    public required int atlasHeight;
    public required int levels;

    // まだ読めていない間は null。
    public TextureRef? Use(TextureOptions options)
    {
        var image = Png.Load(path);
        return image.Pixels is { } pixels ? Gfx.UseTexture(key, width, atlasHeight, GfxPixelFormat.Rgba8, pixels, image.Version, options) : null;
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
}

// 原作の display list の一続きの区間。
// hasBlend の区間は、記録したときの glBlendFunc (blend、null は blend なし) で描く。
// 無い区間は描く側の blend を使う。
// cull は、描く側が cull を決めないときに使う、区間ごとの面の向き。
class MeshRange
{
    public required int first;
    public required int count;
    public required GfxCull cull;
    public bool hasBlend = false;
    public Blend? blend = null;
}

class Mesh
{
    static readonly List<byte> white = [255, 255, 255, 255];
    // どの Mesh の中身にも違う番号を付ける。同じ key で作り直した Mesh が、前の中身と同じ番号にならない。
    static int lastVersion = 0;

    public required string key;
    public List<float> vertices = [];
    public List<float> faces = [];
    public List<MeshRange> ranges = [];
    // 中身の番号。0 なら、前に渡してから中身が変わった。
    int vertexVersion = 0;
    int faceVersion = 0;

    static int NextVersion()
    {
        lastVersion++;
        return lastVersion;
    }

    public void Clear()
    {
        vertices.Clear(); faces.Clear(); ranges.Clear();
        vertexVersion = 0; faceVersion = 0;
    }
    public int vertexCount() { return vertices.Count / 8; }
    public int count() { return faces.Count / 4 * 3; }
    public void Vertex(float x, float y, float z, List<float>? color, List<float>? transform = null, bool inheritColor = false)
    {
        if (transform is { } m)
        {
            float px = x;
            float py = y;
            float pz = z;
            x = m[0] * px + m[4] * py + m[8] * pz + m[12];
            y = m[1] * px + m[5] * py + m[9] * pz + m[13];
            z = m[2] * px + m[6] * py + m[10] * pz + m[14];
        }
        vertices.Add(x); vertices.Add(y); vertices.Add(z); vertices.Add(color == null || inheritColor ? 1 : 0);
        for (int i = 0; i < 4; i++) vertices.Add(color is { } c ? c[i] : 1);
        vertexVersion = 0;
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
            ranges.Add(new MeshRange { first = baseFace + range.first, count = range.count, cull = range.cull, hasBlend = range.hasBlend, blend = range.blend });
        faceVersion = 0;
    }
    public void Triangle(int a, int b, int c)
    {
        faces.Add(a); faces.Add(b); faces.Add(c); faces.Add(0);
        faceVersion = 0;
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
        faceVersion = 0;
    }
    public void LineStrip(int first, int count, bool loop = false)
    {
        for (int i = 0; i < count - 1; i++) Line(first + i, first + i + 1);
        if (loop && count > 1) Line(first + count - 1, first);
    }
    MeshRange? Last() { return ranges.Count > 0 ? ranges[ranges.Count - 1] : null; }
    public void AddRange(int first, GfxCull cull = GfxCull.None)
    {
        if (count() == first) return;
        if (Last() is { } last && last.cull == cull && !last.hasBlend)
            last.count += count() - first;
        else ranges.Add(new MeshRange { first = first, count = count() - first, cull = cull });
    }
    // first からの区間を、記録したときの blend で描く区間にする。
    public void AddBlendRange(int first, Blend? blend)
    {
        if (count() == first) return;
        if (Last() is { } last && last.hasBlend && last.blend == blend)
            last.count += count() - first;
        else ranges.Add(new MeshRange { first = first, count = count() - first, cull = GfxCull.None, hasBlend = true, blend = blend });
    }
    public List<Binding> Bindings(List<float> model, List<float>? color = null, float width = 1, int first = 0, DrawImage? image = null, float viewportWidth = 640, float viewportHeight = 480)
    {
        if (vertexVersion == 0) vertexVersion = NextVersion();
        if (faceVersion == 0) faceVersion = NextVersion();
        var options = new TextureOptions { Filter = GfxFilter.Linear, Wrap = GfxWrap.Repeat };
        var texture = image is { } picture ? picture.Use(options) : null;
        return [
            new Binding("image", texture ?? Gfx.UseTexture("mesh-white", 1, 1, GfxPixelFormat.Rgba8, white, 0, options)),
            new Binding("verts", Gfx.UseBuffer($"{key}-vertices", vertices, vertexVersion)),
            new Binding("faces", Gfx.UseBuffer($"{key}-faces", faces, faceVersion)),
            new Binding("model", model),
            new Binding("tint", color ?? [1, 1, 1, 1]),
            new Binding("options", new Vec4(width, 0, first, image == null ? 0 : 1)),
            new Binding("viewport", new Vec4(viewportWidth, viewportHeight, 0, 0)),
            new Binding("imageInfo", image is { } source ? new Vec4(source.width, source.height, source.levels - 1, 0) : new Vec4(1, 1, 0, 0)),
        ];
    }
}
