// Copyright 2009 Kenta Cho. Some rights reserved.

class Letter
{
    static List<LetterData> letters = [];
    public static BarPool bars = new BarPool { };
    public static void Initialize()
    {
        letters = GtgData.Letters();
        bars.Init();
    }

    public static void Draw()
    {
        bars.Draw();
        bars.Clear();
    }

    public static Vector3 AddstringVector3floatQuaternionfloat(string s, Vector3 p, float scale, Quaternion orientation, float alpha)
    {
        Vector3 nl = new Vector3(scale * 2, 0, 0);
        nl = Vector3.TransformVector3Quaternion(nl, orientation);
        var sBytes = s;
        for (int index = 0; index < sBytes.ByteCount(); index++)
        {
            string c = AsciiText.At(sBytes, index);
            if (c != " ")
            {
                int ci = ConvertCharToInt(c);
                letters[ci].Draw(bars, p, scale, orientation, alpha);
            }

            p += nl;
        }

        return p;
    }

    public static Vector3 AddintVector3floatQuaternionfloat(int n, Vector3 p, float scale, Quaternion orientation, float alpha)
    {
        Vector3 nl = new Vector3(-scale * 2, 0, 0);
        nl = Vector3.TransformVector3Quaternion(nl, orientation);
        while (true)
        {
            letters[n % 10].Draw(bars, p, scale, orientation, alpha);
            p += nl;
            n /= 10;
            if (n <= 0)
                break;
        }

        return p;
    }

    public static Vector3 AddintintVector3floatQuaternionfloat(int n, int digit, Vector3 p, float scale, Quaternion orientation, float alpha)
    {
        Vector3 nl = new Vector3(-scale * 2, 0, 0);
        nl = Vector3.TransformVector3Quaternion(nl, orientation);
        for (int i = 0; i < digit; i++)
        {
            letters[n % 10].Draw(bars, p, scale, orientation, alpha);
            p += nl;
            n /= 10;
        }

        return p;
    }

    static int ConvertCharToInt(string c)
    {
        int index = AsciiText.IndexOf("0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ._-+??!/", c);
        if (index < 0)
            index = AsciiText.IndexOf("0123456789abcdefghijklmnopqrstuvwxyz._-+??!/", c);
        return index < 0 ? 0 : index;
    }
}

class LetterData
{
    public required List<BarData> Data;

    public void Draw(BarPool bars, Vector3 p, float scale, Quaternion orientation, float alpha)
    {
        foreach (var d in Data)
        {
            bars.Add(p + Vector3.TransformVector3Quaternion(d.Offset, orientation) * scale, Quaternion.Concatenate(d.Orientation, orientation), d.Scale * scale * 0.1f, alpha);
        }
    }
}

record struct BarData(Vector3 Offset, float Scale, Quaternion Orientation);

class BarPool : IActorDrawer<Bar>
{
    public ActorPool<Bar> pool = new ActorPool<Bar> { Capacity = 640 };
    public void Init()
    {
        pool.shape = CubeShape.Create(6, 1, 1);
    }

    public void Add(Vector3 p, Quaternion o, float scale, float alpha)
    {
        Bar a = new Bar { };
        a.Pos = p;
        a.Scale = scale;
        a.Orientation = o;
        a.Color = new Vector4(1, 1, 1, alpha);
        _ = pool.AddT(a);
    }

    public void DrawT(Bar a)
    {
        Shape.AddInstance(a.Pos, a.Scale, a.Orientation, a.Color);
    }

    public void Clear()
    {
        pool.Clear();
    }

    public void Draw()
    {
        pool.Draw(this);
    }
}

class Bar
{
    public Vector3 Pos = Vector3.Zero;
    public float Scale = 0;
    public Quaternion Orientation = new Quaternion(0, 0, 0, 0);
    public Vector4 Color = Vector4.Zero;
}
