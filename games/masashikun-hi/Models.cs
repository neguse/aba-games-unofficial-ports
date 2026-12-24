// Copyright (C) 2000 Kenta Cho. SPDX-License-Identifier: GPL-2.0-or-later
// TinyC# browser adaptation (2026-09-24).

static class MasArrays
{
    public static List<T> Make<T>(int count, Func<T> create)
    {
        // TODO(tcs): fill this list: every item needs a value
        List<T> values = [];
        for (int i = 0; i < count; i++)
            values[i] = create();
        return values;
    }
}

class MasPoint
{
    public required int x;
    public required int y;
}

class MasShape
{
    public required List<MasPoint> pd;
}

class Hscdat
{
    public int rec = 0;
    public string name = "---";
    public Hscdat Copy()
    {
        return new Hscdat
        {
            rec = rec,
            name = name
        };
    }
}

static class MasMath
{
    public static int Seed = 1;
    public static int Div(int a, int b)
    {
        int q = Math.Abs(a) / Math.Abs(b);
        return (a < 0) != (b < 0) ? -q : q;
    }

    public static int Round(float value)
    {
        int n = (int)Math.Floor(value);
        float part = value - n;
        return part > 0.5f || (part == 0.5f && (n & 1) != 0) ? n + 1 : n;
    }

    public static float Sqrt(float value)
    {
        return Math.Sqrt(value);
    }

    public static int Random(int limit)
    {
        Seed = Seed * 134775813 + 1;
        int lo = Seed & 65535;
        int hi = (Seed >> 16) & 65535;
        int low = lo * limit;
        int carry = ((low >> 16) & 65535);
        int high = hi * limit + carry;
        return (high >> 16) & 65535;
    }

    public static int Parse(string text)
    {
        bool negative = text.StartsWith("-");
        int start = negative ? 1 : 0;
        var bytes = text;
        if (bytes.ByteCount() <= start || bytes.ByteCount() > 10)
            return 0;
        int value = 0;
        for (int i = start; i < bytes.ByteCount(); i++)
        {
            int d = bytes.ByteAt(i) >= '0' && bytes.ByteAt(i) <= '9' ? bytes.ByteAt(i) - '0' : -1;
            if (d < 0 || value > 214748364 || (value == 214748364 && d > 7))
                return 0;
            value = value * 10 + d;
        }

        return negative ? -value : value;
    }
}

static class MasText
{
    public static List<string> Split(string text, string delimiter)
    {
        return text.SplitBy(delimiter);
    }

    public static List<int> Codes(string text)
    {
        List<int> values = [];
        // UTF-8 の byte を読み、半角カナ (EF で始まる 3 byte) だけを 1 つの code point にまとめる。
        var bytes = text;
        for (int i = 0; i < bytes.ByteCount(); i++)
        {
            int c = bytes.ByteAt(i);
            if (c == 239 && i + 2 < bytes.ByteCount())
            {
                int b = bytes.ByteAt(i + 1);
                int d = bytes.ByteAt(i + 2);
                c = ((c & 15) << 12) | ((b & 63) << 6) | (d & 63);
                i += 2;
            }

            if (c >= 65377 && c <= 65439)
                c = c - 65280 + 64;
            values.Add(c);
        }

        List<int> result = Lists.Repeat(0, values.Count);
        for (int i = 0; i < values.Count; i++)
            result[i] = values[i];
        return result;
    }
}

class DHira
{
    public List<int> mes = MasArrays.Make(0, () => 0);
    public int x = 0;
    public int y = 0;
    public int zoom = 0;
    public int cou = 0;
    public int mx = 0;
}

class DHira2
{
    public List<int> mes = MasArrays.Make(0, () => 0);
    public int x = 0;
    public int y = 0;
    public int zoom = 0;
    public int cou = 0;
}

class Moudat
{
    public int d = 0;
    public int obj = 0;
}
