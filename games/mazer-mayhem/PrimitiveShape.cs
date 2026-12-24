// Copyright 2008 Kenta Cho. Some rights reserved.

interface IShapeDraw
{
    void Draw();
}

class Shape
{
    static int nextId = 0;
    public required int id;
    public int meshVersion = -1;
    public List<float> data = [];
    public required MmFrame Frame;
    public required IShapeDraw Owner;
    Matrix m = new Matrix { };
    public static Shape Make(MmFrame frame, IShapeDraw owner)
    {
        nextId++;
        return new Shape { id = nextId, Frame = frame, Owner = owner };
    }

    public void DrawVector3(Vector3 pos)
    {
        m = Matrix.CreateTranslationVector3(pos);
        // TODO(tcs): WorldMatrix is a method now: set it with a method of its own
        Frame.WorldMatrix() = m;
        Owner.Draw();
    }

    public void DrawVector3Quaternion(Vector3 pos, Quaternion dir)
    {
        m = Matrix.CreateFromQuaternion(dir);
        m *= Matrix.CreateTranslationVector3(pos);
        // TODO(tcs): WorldMatrix is a method now: set it with a method of its own
        Frame.WorldMatrix() = m;
        Owner.Draw();
    }

    public void DrawVector3float(Vector3 pos, float size)
    {
        m = Matrix.CreateScalefloat(size);
        m *= Matrix.CreateTranslationVector3(pos);
        // TODO(tcs): WorldMatrix is a method now: set it with a method of its own
        Frame.WorldMatrix() = m;
        Owner.Draw();
    }

    public void DrawVector3Quaternionfloat(Vector3 pos, Quaternion dir, float size)
    {
        m = Matrix.CreateScalefloat(size);
        m *= Matrix.CreateFromQuaternion(dir);
        m *= Matrix.CreateTranslationVector3(pos);
        // TODO(tcs): WorldMatrix is a method now: set it with a method of its own
        Frame.WorldMatrix() = m;
        Owner.Draw();
    }

    public void DrawVector3Quaternionfloatfloatfloat(Vector3 pos, Quaternion dir, float xs, float ys, float zs)
    {
        m = Matrix.CreateScalefloatfloatfloat(xs, ys, zs);
        m *= Matrix.CreateFromQuaternion(dir);
        m *= Matrix.CreateTranslationVector3(pos);
        // TODO(tcs): WorldMatrix is a method now: set it with a method of its own
        Frame.WorldMatrix() = m;
        Owner.Draw();
    }
}

class PrimitiveListShape
{
    // TODO(tcs): give Verts a value
    public List<VertexPositionColor> Verts;
    public int index = 0;
    public int version = 0;
    // TODO(tcs): give indices a value
    public List<int> indices;
    public void Initializeintbytebytebytebyte(int n, int r, int g, int b, int a)
    {
        Verts = MmArrays.Make(n, () => VertexPositionColor.Make());
        for (int i = 0; i < n; i++)
            Verts[(i)] = VertexPositionColor.Make((Vector3.Zero()).Copy(), new Color { R = r, G = g, B = b, A = a });
        BeginAdd();
    }

    public void Clear()
    {
        index = 0;
    }

    public void BeginAdd()
    {
        index = 0;
    }

    public void AddVector3bytebytebytebyte(Vector3 p, int r, int g, int b, int a)
    {
        Verts[(index)].Position.X = p.X;
        Verts[(index)].Position.Y = p.Y;
        Verts[(index)].Position.Z = p.Z;
        Verts[(index)].Color.R = r;
        Verts[(index)].Color.G = g;
        Verts[(index)].Color.B = b;
        Verts[(index)].Color.A = a;
        index++;
    }

    public void Addfloatfloatfloat(float x, float y, float z)
    {
        Verts[(index)].Position.X = x;
        Verts[(index)].Position.Y = y;
        Verts[(index)].Position.Z = z;
        index++;
    }

    public void Addfloatfloatfloatfloat(float x, float y, float z, float a)
    {
        Verts[(index)].Position.X = x;
        Verts[(index)].Position.Y = y;
        Verts[(index)].Position.Z = z;
        Verts[(index)].Color = new Color
        {
            R = Verts[(index)].Color.R,
            G = Verts[(index)].Color.G,
            B = Verts[(index)].Color.B,
            A = (int)(a * 255),
        };
        index++;
    }

    public void EndAdd()
    {
        if (index <= 0)
            return;
        version++;
    }
}

class TriangleListShape : IShapeDraw
{
    public required MmFrame Frame;
    // TODO(tcs): give shape a value
    Shape shape;
    PrimitiveListShape list = new PrimitiveListShape { };
    public static TriangleListShape Make(MmFrame frame)
    {
        var triangleListShape = new TriangleListShape { Frame = frame };
        triangleListShape.shape = Shape.Make(frame, triangleListShape);
        return triangleListShape;
    }

    public void Initializeint(int n)
    {
        Initializeintbytebytebytebyte(n, 255, 255, 255, 255);
    }

    public void Initializeintbytebytebytebyte(int n, int r, int g, int b, int a)
    {
        list.indices = MmArrays.Make(n * 3, () => 0);
        for (int i = 0; i < n * 3; i++)
            list.indices[(i)] = (int)i;
        list.Initializeintbytebytebytebyte(n * 3, r, g, b, a);
    }

    public void BeginAdd()
    {
        list.BeginAdd();
    }

    public void AddVector3bytebytebytebyte(Vector3 p, int r, int g, int b, int a)
    {
        list.AddVector3bytebytebytebyte(p, r, g, b, a);
    }

    public void Addfloatfloatfloat(float x, float y, float z)
    {
        list.Addfloatfloatfloat(x, y, z);
    }

    public void EndAdd()
    {
        list.EndAdd();
    }

    public void DrawVector3(Vector3 pos)
    {
        shape.DrawVector3(pos);
    }

    public void Draw()
    {
        if (list.index <= 0)
            return;
        MmRender.DrawShapeMmFrameVertexPositionColorArrayintArrayintint(shape, Frame, list.Verts, list.indices, list.index, list.version);
    }
}

class QuadListShape : IShapeDraw
{
    public required MmFrame Frame;
    // TODO(tcs): give shape a value
    Shape shape;
    PrimitiveListShape list = new PrimitiveListShape { };
    static readonly List<int> QuadIndices = [
        0,
        1,
        3,
        1,
        2,
        3
    ];
    public static QuadListShape Make(MmFrame frame)
    {
        var quadListShape = new QuadListShape { Frame = frame };
        quadListShape.shape = Shape.Make(frame, quadListShape);
        return quadListShape;
    }

    public void Initializeintbytebytebytebyte(int n, int r, int g, int b, int a)
    {
        list.indices = MmArrays.Make(n * 6, () => 0);
        for (int i = 0; i < n; i++)
            for (int j = 0; j < 6; j++)
                list.indices[(i * 6 + j)] = (int)(i * 4 + QuadIndices[(j)]);
        list.Initializeintbytebytebytebyte(n * 4, r, g, b, a);
    }

    public void Clear()
    {
        list.Clear();
    }

    public void BeginAdd()
    {
        list.BeginAdd();
    }

    public void Addfloatfloatfloat(float x, float y, float z)
    {
        list.Addfloatfloatfloat(x, y, z);
    }

    public void Addfloatfloatfloatfloat(float x, float y, float z, float a)
    {
        list.Addfloatfloatfloatfloat(x, y, z, a);
    }

    public void EndAdd()
    {
        list.EndAdd();
    }

    public void DrawVector3(Vector3 pos)
    {
        shape.DrawVector3(pos);
    }

    public void Draw()
    {
        if (list.index <= 0)
            return;
        MmRender.DrawShapeMmFrameVertexPositionColorArrayintArrayintint(shape, Frame, list.Verts, list.indices, list.index / 4 * 6, list.version);
    }
}
