// Copyright 2008 Kenta Cho. Some rights reserved.

// GPU に送る頂点。MmRender が、版が変わったときだけ作り直す。
class Shape
{
    public int id = 0;
    public int meshVersion = -1;
    public List<float> data = [];
}

// 次に描く形を置く所
static class ShapePlace
{
    public static void SetVector3(Vector3 pos)
    {
        Game.frame.WorldMatrix = Matrix.CreateTranslationVector3(pos);
    }

    public static void SetVector3Quaternion(Vector3 pos, Quaternion dir)
    {
        Matrix m = Matrix.CreateFromQuaternion(dir);
        Game.frame.WorldMatrix = Matrix.Multiply(m, Matrix.CreateTranslationVector3(pos));
    }

    public static void SetVector3Quaternionfloatfloatfloat(Vector3 pos, Quaternion dir, float xs, float ys, float zs)
    {
        Matrix m = Matrix.CreateScalefloatfloatfloat(xs, ys, zs);
        m = Matrix.Multiply(m, Matrix.CreateFromQuaternion(dir));
        Game.frame.WorldMatrix = Matrix.Multiply(m, Matrix.CreateTranslationVector3(pos));
    }
}

class PrimitiveListShape
{
    public List<VertexPositionColor> Verts = [];
    public int index = 0;
    public int version = 0;
    public List<int> indices = [];
    public void Initializeintbytebytebytebyte(int n, int r, int g, int b, int a)
    {
        Verts = Lists.Repeat(new VertexPositionColor(Vector3.Zero, new Color32(r, g, b, a)), n);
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
        Verts[index] = new VertexPositionColor(p, new Color32(r, g, b, a));
        index++;
    }

    public void Addfloatfloatfloat(float x, float y, float z)
    {
        Verts[index] = Verts[index] with { Position = new Vector3(x, y, z) };
        index++;
    }

    public void Addfloatfloatfloatfloat(float x, float y, float z, float a)
    {
        Color32 color = Verts[index].Color;
        Verts[index] = new VertexPositionColor(new Vector3(x, y, z), color with { A = (int)(a * 255) });
        index++;
    }

    public void EndAdd()
    {
        if (index <= 0)
            return;
        version++;
    }
}

class TriangleListShape
{
    Shape shape = new Shape { };
    public PrimitiveListShape list = new PrimitiveListShape { };

    public void Initializeint(int n)
    {
        Initializeintbytebytebytebyte(n, 255, 255, 255, 255);
    }

    public void Initializeintbytebytebytebyte(int n, int r, int g, int b, int a)
    {
        list.indices = Lists.Repeat(0, n * 3);
        for (int i = 0; i < n * 3; i++)
            list.indices[i] = i;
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
        ShapePlace.SetVector3(pos);
        Draw();
    }

    public void Draw()
    {
        if (list.index <= 0)
            return;
        MmRender.DrawPrimitives(shape, list, list.index);
    }
}

class QuadListShape
{
    Shape shape = new Shape { };
    PrimitiveListShape list = new PrimitiveListShape { };
    static readonly List<int> QuadIndices = [0, 1, 3, 1, 2, 3];

    public void Initializeintbytebytebytebyte(int n, int r, int g, int b, int a)
    {
        list.indices = Lists.Repeat(0, n * 6);
        for (int i = 0; i < n; i++)
            for (int j = 0; j < 6; j++)
                list.indices[i * 6 + j] = i * 4 + QuadIndices[j];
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
        ShapePlace.SetVector3(pos);
        Draw();
    }

    public void Draw()
    {
        if (list.index <= 0)
            return;
        MmRender.DrawPrimitives(shape, list, list.index / 4 * 6);
    }
}
