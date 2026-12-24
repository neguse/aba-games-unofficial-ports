// Copyright 2009 Kenta Cho. Some rights reserved.

class Letter
{
    // TODO(tcs): give letters a value
    static List<LetterData> letters;
    // TODO(tcs): give bars a value
    static BarPool bars;
    public static void Initialize(GtgFrame frame)
    {
        letters = GtgData.Letters();
        bars = BarPool.Make(640, frame);
    }

    public static void Draw()
    {
        bars.Draw();
        bars.Clear();
    }

    public static Vector3 AddstringVector3floatQuaternionfloat(string s, Vector3 p, float scale, Quaternion orientation, float alpha)
    {
        Vector3 nl = new Vector3 { X = scale * 2, Y = 0, Z = 0 };
        nl = (Vector3.TransformVector3Quaternion((nl).Copy(), (orientation).Copy())).Copy();
        var sBytes = s;
        for (int index = 0; index < sBytes.ByteCount(); index++)
        {
            string c = AsciiText.At(sBytes, index);
            if (c != " ")
            {
                int ci = ConvertCharToInt(c);
                letters[(ci)].Draw(bars, (p).Copy(), scale, (orientation).Copy(), alpha);
            }

            p += nl;
        }

        return (p).Copy();
    }

    public static Vector3 AddintVector3floatQuaternionfloat(int n, Vector3 p, float scale, Quaternion orientation, float alpha)
    {
        Vector3 nl = new Vector3 { X = -scale * 2, Y = 0, Z = 0 };
        nl = (Vector3.TransformVector3Quaternion((nl).Copy(), (orientation).Copy())).Copy();
        while (true)
        {
            letters[(n % 10)].Draw(bars, (p).Copy(), scale, (orientation).Copy(), alpha);
            p += nl;
            n /= 10;
            if (n <= 0)
                break;
        }

        return (p).Copy();
    }

    public static Vector3 AddintintVector3floatQuaternionfloat(int n, int digit, Vector3 p, float scale, Quaternion orientation, float alpha)
    {
        Vector3 nl = new Vector3 { X = -scale * 2, Y = 0, Z = 0 };
        nl = (Vector3.TransformVector3Quaternion((nl).Copy(), (orientation).Copy())).Copy();
        for (int i = 0; i < digit; i++)
        {
            letters[(n % 10)].Draw(bars, (p).Copy(), scale, (orientation).Copy(), alpha);
            p += nl;
            n /= 10;
        }

        return (p).Copy();
    }

    static int ConvertCharToInt(string c)
    {
        int index = AsciiText.IndexOf("0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ._-+??!/", c);
        if (index < 0)
            index = AsciiText.IndexOf("0123456789abcdefghijklmnopqrstuvwxyz._-+??!/", c);
        return index < 0 ? 0 : index;
    }
}

class LetterData : ActorCopy<LetterData>
{
    public List<BarData> Data = null;

    public void Draw(BarPool bars, Vector3 p, float scale, Quaternion orientation, float alpha)
    {
        foreach (var d in Data)
        {
            bars.Add((p + Vector3.TransformVector3Quaternion((d.Offset).Copy(), (orientation).Copy()) * scale).Copy(), (Quaternion.Concatenate((d.Orientation).Copy(), (orientation).Copy())).Copy(), d.Scale * scale * 0.1f, alpha);
        }
    }

    public LetterData Copy()
    {
        return new LetterData { Data = Data };
    }

    public LetterData CopyActor()
    {
        return Copy();
    }
}

class BarData : ActorCopy<BarData>
{
    public Vector3 Offset = new Vector3 { };
    public required float Scale;
    public Quaternion Orientation = new Quaternion { };
    public BarData Copy()
    {
        return new BarData
        {
            Offset = Offset.Copy(),
            Scale = Scale,
            Orientation = Orientation.Copy()
        };
    }

    public BarData CopyActor()
    {
        return Copy();
    }
}

class BarPool
{
    // TODO(tcs): give pool a value
    ActorPool<Bar> pool;
    // TODO(tcs): give Actors a value
    public List<Bar> Actors;
    public static BarPool Make(int n, GtgFrame frame)
    {
        var barPool = new BarPool { };
        barPool.pool = ActorPool<Bar>.Make(n, () => new Bar { }, a => true, a => barPool.DrawT(a), i => barPool.pool.Remove(i));
        barPool.Actors = barPool.pool.Actors;
        barPool.pool.shape = CubeShape.Create(frame, 6, 1, 1);
        return barPool;
    }

    public void Add(Vector3 p, Quaternion o, float scale, float alpha)
    {
        Bar a = new Bar { };
        a.Pos = (p).Copy();
        a.Scale = scale;
        a.Orientation = (o).Copy();
        a.Color.X = 1;
        a.Color.Y = 1;
        a.Color.Z = 1;
        a.Color.W = alpha;
        _ = pool.AddT(a);
    }

    public void DrawT(Bar a)
    {
        Shape.AddInstance((a.Pos).Copy(), a.Scale, (a.Orientation).Copy(), (a.Color).Copy());
    }

    public void Clear()
    {
        pool.Clear();
    }

    public void Update()
    {
        pool.Update();
    }

    public void Draw()
    {
        pool.Draw();
    }
}

class Bar : ActorCopy<Bar>
{
    public Vector3 Pos = new Vector3 { };
    public float Scale = 0;
    public Quaternion Orientation = new Quaternion { };
    public Vector4 Color = new Vector4 { };
    public Bar Copy()
    {
        return new Bar
        {
            Pos = Pos.Copy(),
            Scale = Scale,
            Orientation = Orientation.Copy(),
            Color = Color.Copy()
        };
    }

    public Bar CopyActor()
    {
        return Copy();
    }
}
