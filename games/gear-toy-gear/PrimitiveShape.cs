// Copyright 2009 Kenta Cho. Some rights reserved.

class Shape
{
    static int nextId = 0;
    // 作った順の番号。頂点の buffer の key になる。
    public int Id = 0;
    public List<float> Geometry = [];
    public const int MaxInstanceCount = 72;
    public const int MaxInstanceBytes = 4800;
    static readonly List<Vector4> params0 = Lists.Repeat(Vector4.Zero, MaxInstanceCount);
    static readonly List<Vector4> params1 = Lists.Repeat(Vector4.Zero, MaxInstanceCount);
    static readonly List<Vector4> params2 = Lists.Repeat(Vector4.Zero, MaxInstanceCount);
    static int instanceCount = 0;
    public static void BeginAddInstance()
    {
        instanceCount = 0;
    }

    public static void AddInstance(Vector3 pos, float scale, Quaternion quaternion, Vector4 color)
    {
        params0[instanceCount] = new Vector4(pos.X, pos.Y, pos.Z, scale);
        params1[instanceCount] = new Vector4(quaternion.X, quaternion.Y, quaternion.Z, quaternion.W);
        params2[instanceCount] = new Vector4(color.X, color.Y, color.Z, color.W);
        instanceCount++;
    }

    public List<VertexPositionColor> verts = [];
    public List<int> indices = [];
    public int primitiveCount = 0;
    public static Shape Make(int pc)
    {
        nextId++;
        return new Shape { Id = nextId, primitiveCount = pc };
    }

    public void Add(float x, float y, float z, int r, int g, int b, int a)
    {
        verts.Add(new VertexPositionColor(new Vector3(x, y, z), new Color32(r, g, b, a)));
    }

    public void Draw()
    {
        if (instanceCount > 0)
            GtgRender.Submit(this, Game.frame, verts, indices, primitiveCount, params0, params1, params2, instanceCount);
    }
}

static class CubeShape
{
    static readonly List<int> quadIndices = [
        0,
        1,
        3,
        1,
        2,
        3
    ];
    static readonly List<int> cubeIndices = [
        0,
        1,
        2,
        3,
        1,
        0,
        4,
        5,
        2,
        1,
        5,
        6,
        3,
        2,
        6,
        7,
        0,
        3,
        7,
        4,
        7,
        6,
        5,
        4
    ];
    static readonly List<List<float>> cubeOffsets = [
        [
            -1,
            -1,
            -1
        ],
        [
            1,
            -1,
            -1
        ],
        [
            1,
            1,
            -1
        ],
        [
            -1,
            1,
            -1
        ],
        [
            -1,
            -1,
            1
        ],
        [
            1,
            -1,
            1
        ],
        [
            1,
            1,
            1
        ],
        [
            -1,
            1,
            1
        ]
    ];
    public static Shape Create(float x, float y, float z)
    {
        var s = Shape.Make(12);
        for (int i = 0; i < 8; i++)
        {
            s.Add(cubeOffsets[i][0] * x, cubeOffsets[i][1] * y, cubeOffsets[i][2] * z, 0, 0, 0, 0);
        }

        s.indices = Lists.Repeat(0, 36 * Shape.MaxInstanceCount);
        for (int i = 0; i < Shape.MaxInstanceCount; i++)
        {
            for (int j = 0; j < 6; j++)
            {
                for (int k = 0; k < 6; k++)
                    s.indices[i * 36 + j * 6 + k] = i * 8 + cubeIndices[quadIndices[k] + j * 4];
            }
        }

        return s;
    }
}
