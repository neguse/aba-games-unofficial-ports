// Copyright 2008 Kenta Cho. Some rights reserved.

static class MathUtil
{
    public static float NormalizeDeg(float d)
    {
        float rd = d;
        if (rd < -Math.PI)
            rd = Math.PI * 2 - (-rd % (Math.PI * 2));
        return (rd + Math.PI) % (Math.PI * 2) - Math.PI;
    }

    public static bool ContainsVector2Vector2float(Vector2 p, Vector2 o, float size)
    {
        return ((p.X - o.X) <= size && (p.X - o.X) >= -size && (p.Y - o.Y) <= size && (p.Y - o.Y) >= -size);
    }

    public static bool CheckHitDist(Vector2 pos, Vector2 p, Vector2 pp, float dist)
    {
        float bmvx = pp.X - p.X;
        float bmvy = pp.Y - p.Y;
        float inaa = bmvx * bmvx + bmvy * bmvy;
        if (inaa > 0.00001f)
        {
            float sofsx = pos.X - p.X;
            float sofsy = pos.Y - p.Y;
            float inab = bmvx * sofsx + bmvy * sofsy;
            if (inab >= 0 && inab <= inaa)
            {
                float hd = sofsx * sofsx + sofsy * sofsy - inab * inab / inaa;
                if (hd >= 0 && hd <= dist)
                    return true;
            }
        }

        return false;
    }
}
