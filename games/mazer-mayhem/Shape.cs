// Copyright 2008 Kenta Cho. Some rights reserved.

class BlurNormalTextureCubeListShape
{
    Shape shape = new Shape { };
    public List<VertexPositionNormalTexture> Verts = [];
    int index = 0;
    public int version = 0;
    int primitiveCnt = 0;
    List<int> indices = [];

    public void DrawVector3Quaternion(Vector3 pos, Quaternion dir)
    {
        ShapePlace.SetVector3Quaternion(pos, dir);
        Draw();
    }

    public void DrawVector3Quaternionfloat(Vector3 pos, Quaternion dir, float size)
    {
        DrawVector3Quaternionfloatfloatfloat(pos, dir, size, size, size);
    }

    public void DrawVector3Quaternionfloatfloatfloat(Vector3 pos, Quaternion dir, float xs, float ys, float zs)
    {
        ShapePlace.SetVector3Quaternionfloatfloatfloat(pos, dir, xs, ys, zs);
        Draw();
    }

    public void BeginAdd(int nn)
    {
        int n = nn * 24;
        Verts = Lists.Repeat(new VertexPositionNormalTexture(Vector3.Zero, Vector3.Up, Vector2.Zero), n);
        // 1 個の cube は 180 個の番号を使う。
        indices = Lists.Repeat(0, nn * 180);
        Clear();
    }

    public void Clear()
    {
        index = 0;
        primitiveCnt = 0;
    }

    static readonly List<int> quadIndices = [0, 1, 3, 1, 2, 3];
    static readonly List<int> cubeIndices = [
        0, 1, 2, 3,
        1, 0, 4, 5,
        2, 1, 5, 6,
        3, 2, 6, 7,
        0, 3, 7, 4,
        7, 6, 5, 4
    ];
    static readonly List<Vector3> cubeOffsets = [
        new Vector3(-1, -1, -1),
        new Vector3(1, -1, -1),
        new Vector3(1, 1, -1),
        new Vector3(-1, 1, -1),
        new Vector3(-1, -1, 1),
        new Vector3(1, -1, 1),
        new Vector3(1, 1, 1),
        new Vector3(-1, 1, 1)
    ];
    public void AddVector3Vector3float(Vector3 p, Vector3 cp, float size)
    {
        AddVector3Vector3floatQuaternion(p, cp, size, Quaternion.Identity);
    }

    public void AddVector3Vector3floatQuaternion(Vector3 p, Vector3 cp, float size, Quaternion dir)
    {
        for (int i = 0; i < 8; i++)
            AddVertex(p, cp, cubeOffsets[i] * size, dir);
        int ci = index - 24;
        int ii = ci / 24 * 180;
        for (int i = 0; i < 6; i++)
        {
            for (int j = 0; j < 6; j++)
            {
                indices[ii] = ci + cubeIndices[i * 4 + quadIndices[j]] * 3;
                ii++;
            }

            primitiveCnt += 2;
            for (int k = 0; k < 4; k++)
            {
                List<int> sideCubeIndices = [
                    cubeIndices[i * 4 + k] * 3 + 1,
                    cubeIndices[i * 4 + (k + 1) % 4] * 3 + 1,
                    cubeIndices[i * 4 + (k + 1) % 4] * 3 + 2,
                    cubeIndices[i * 4 + k] * 3 + 2
                ];
                for (int j = 0; j < 6; j++)
                {
                    indices[ii] = ci + sideCubeIndices[quadIndices[j]];
                    ii++;
                }

                primitiveCnt += 2;
            }
        }
    }

    void AddVertex(Vector3 p, Vector3 cp, Vector3 offset, Quaternion dir)
    {
        Vector3 n = cp - p;
        p += Vector3.TransformVector3Quaternion(offset, dir);
        Verts[index] = new VertexPositionNormalTexture(p, n, new Vector2(0, 0));
        index++;
        Verts[index] = new VertexPositionNormalTexture(p, n, new Vector2(0, 1));
        index++;
        Verts[index] = new VertexPositionNormalTexture(p, n, new Vector2(1, 1));
        index++;
    }

    public void EndAdd()
    {
        version++;
    }

    public void Draw()
    {
        MmRender.DrawCubes(shape, Verts, indices, primitiveCnt * 3, version);
    }

    public void DrawDeg(Vector3 pos, float d)
    {
        DrawVector3Quaternion(pos, Quaternion.CreateFromYawPitchRoll(0, 0, -d));
    }
}

// 18 個の cube を並べた球
static class BallShape
{
    public const int DotNum = 18;

    static List<Quaternion> DotDirs()
    {
        List<Quaternion> dirs = [Quaternion.Identity];
        for (int i = 0; i < 4; i++)
            dirs.Add(Quaternion.CreateFromYawPitchRoll(i * Math.PI / 2, Math.PI / 4, 0));
        for (int i = 0; i < 8; i++)
            dirs.Add(Quaternion.CreateFromYawPitchRoll(i * Math.PI / 4, Math.PI / 2, 0));
        for (int i = 0; i < 4; i++)
            dirs.Add(Quaternion.CreateFromYawPitchRoll(i * Math.PI / 2, Math.PI / 4 * 3, 0));
        dirs.Add(Quaternion.CreateFromYawPitchRoll(0, Math.PI, 0));
        return dirs;
    }

    public static BlurNormalTextureCubeListShape CreateShape()
    {
        var shape = new BlurNormalTextureCubeListShape { };
        shape.BeginAdd(DotNum);
        foreach (var dir in DotDirs())
            shape.AddVector3Vector3floatQuaternion(Vector3.TransformVector3Quaternion(new Vector3(0, 0.8f, 0), dir), Vector3.Zero, 0.3f, dir);
        shape.EndAdd();
        return shape;
    }
}
