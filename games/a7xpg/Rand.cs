// Adapted for TinyC# from Phobos random.d (DMD 1.076).
// Copyright 2004-2005 Digital Mars; segments copyright 1997 Rick Booth.
// See PHOBOS-LICENSE.txt.
class Rand
{
    public static int seed = 1234;
    public static int index = 0;
    static readonly List<int> mix1 = [-1163302777, 504877868, 62708796, 255054258];
    static readonly List<int> mix2 = [1259289432, -394989373, 1767228838, 1437059654];
    public static void setSeed(int value)
    {
        seed = value;
        index = 0;
    }

    public int nextBits()
    {
        int lo = seed;
        int hi = index;
        index++;
        for (int i = 0; i < 4; i++)
        {
            int old = hi;
            int v = hi ^ mix1[i];
            int a = v & 65535;
            int b = (v >> 16) & 65535;
            int p = a * a + ~(b * b);
            p = ((p >> 16) & 65535) | (p << 16);
            hi = lo ^ ((p ^ mix2[i]) + a * b);
            lo = old;
        }

        return hi;
    }

    public int nextInt(int n)
    {
        int bits = nextBits();
        return (((bits >> 1) & 2147483647) % n * 2 + (bits & 1)) % n;
    }

    public int nextSignedInt(int n)
    {
        return nextInt(n * 2) - n;
    }

    public float nextFloat(float n)
    {
        int bits = nextBits();
        // 原作の % は float の剰余 (fmod) で、0 で割ると NaN になる。
        if (n == 0) return float.NaN;
        var divisor = PatternNumber.Multiply(new PatternNumber { High = n, Low = 0 }, new PatternNumber { High = 10000, Low = 0 });
        var value = new PatternNumber { High = (bits >> 16) & 65535, Low = 0 };
        for (int shift = 16; shift >= 0; shift -= 8) {
            if (shift < 16) value = PatternNumber.Add(PatternNumber.Multiply(value, new PatternNumber { High = 256, Low = 0 }), new PatternNumber
            {
                High = (bits >> shift) & 255,
                Low = 0,
            });
            int quotient = PatternNumber.Integer(PatternNumber.Divide(value, divisor));
            value = PatternNumber.Subtract(value, PatternNumber.Multiply(divisor, new PatternNumber { High = quotient, Low = 0 }));
        }
        return (value.High + value.Low) / 10000;
    }
}
