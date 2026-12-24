// Copyright 2003-2004 Kenta Cho. All rights reserved.

static class GameMath
{
    public static float rtod(float value) { return value * 180 / Math.PI; }
    public static float dtor(float value) { return value * Math.PI / 180; }
    public static int integer(float value) { return value < 0 ? -(int)Math.Floor(-value) : (int)Math.Floor(value); }
    public static int parseNonnegative(string text)
    {
        if (text.ByteCount() == 0 || text.ByteCount() > 10) return -1;
        int value = 0;
        for (int i = 0; i < text.ByteCount(); i++)
        {
            int digit = text.ByteAt(i) >= '0' && text.ByteAt(i) <= '9' ? text.ByteAt(i) - '0' : -1;
            if (digit < 0 || value > 214748364 || (value == 214748364 && digit > 7)) return -1;
            value = value * 10 + digit;
        }
        return value;
    }
}

class Vector
{
    public float x = 0;
    public float y = 0;
    public void add(Vector v) { x += v.x; y += v.y; }
    public void sub(Vector v) { x -= v.x; y -= v.y; }
    public void mul(float a) { x *= a; y *= a; }
    public void div(float a) { x /= a; y /= a; }
    public float size() { return Math.Sqrt(x * x + y * y); }
    public float dist(Vector v)
    {
        float ax = Math.Abs(x - v.x);
        float ay = Math.Abs(y - v.y);
        return ax > ay ? ax + ay / 2 : ay + ax / 2;
    }
    // 0 の Vector を count 個。
    public static List<Vector> zeros(int count)
    {
        List<Vector> list = [];
        for (int i = 0; i < count; i++) list.Add(new Vector { });
        return list;
    }
    public float checkSide(Vector a, Vector b) { return Side(x, y, a, b); }
    public float checkSideOffset(Vector a, Vector b, Vector offset) { return Side(x - offset.x, y - offset.y, a, b); }
    static float Side(float x, float y, Vector a, Vector b)
    {
        float dx = b.x - a.x;
        float dy = b.y - a.y;
        if (dx == 0) return dy == 0 ? 0 : dy > 0 ? x - a.x : a.x - x;
        if (dy == 0) return dx > 0 ? a.y - y : y - a.y;
        float side = (x - a.x) / dx - (y - a.y) / dy;
        return dx * dy > 0 ? side : -side;
    }
}

interface BulletTarget { Vector getTargetPos(); }
class VirtualBulletTarget : BulletTarget
{
    public Vector pos = new Vector { };
    public Vector getTargetPos() { return pos; }
}

// actor ごとの Mesh の key。
static class ActorMesh
{
    static int nextMesh = 0;
    public static string nextKey()
    {
        string key = $"{nextMesh}";
        nextMesh++;
        return key;
    }
}

// 決まった数の actor を始めに作り、使い回す。
// 使っているかどうかは actor が持ち、動かすのと描くのは持ち主がする。
class ActorPool<T>
{
    public List<T> actor = [];
    int actorIdx = 0;

    public void fill(int count, Func<T> create)
    {
        for (int i = 0; i < count; i++) actor.Add(create());
        actorIdx = count;
    }

    // 使っていない actor の番号。前に渡したものの 1 つ前から探す。全部使っていれば null。
    public int? getInstance(Func<T, bool> isUsed)
    {
        for (int i = 0; i < actor.Count; i++)
        {
            actorIdx--;
            if (actorIdx < 0) actorIdx = actor.Count - 1;
            if (!isUsed(actor[actorIdx])) return actorIdx;
        }
        return null;
    }

    // 使っていてもよい、次の actor。
    public T getInstanceForced()
    {
        actorIdx--;
        if (actorIdx < 0) actorIdx = actor.Count - 1;
        return actor[actorIdx];
    }
}
