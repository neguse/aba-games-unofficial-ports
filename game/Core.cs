// Copyright 2003-2004 Kenta Cho. All rights reserved.
using Lub;

static class GameMath
{
    public const float PI = 3.1415927f;
    public static float sin(float value) { return Math.Sin(value); }
    public static float cos(float value) { return Math.Cos(value); }
    public static float sqrt(float value) { return Math.Sqrt(value); }
    public static float fabs(float value) { return Math.Abs(value); }
    public static float atan2(float y, float x) { return Math.Atan2(y, x); }
    public static float rtod(float value) { return value * 180 / PI; }
    public static float dtor(float value) { return value * PI / 180; }
    public static int integer(float value) { return value < 0 ? -(int)Math.Floor(-value) : (int)Math.Floor(value); }
    public static int parseNonnegative(string text)
    {
        var bytes = text;
        if (bytes.ByteCount() == 0 || bytes.ByteCount() > 10) return -1;
        int value = 0;
        for (int i = 0; i < bytes.ByteCount(); i++)
        {
            int digit = bytes.ByteAt(i) >= 48 && bytes.ByteAt(i) <= 57 ? bytes.ByteAt(i) - 48 : -1;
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

interface ActorInitializer { }
interface Actor
{
    bool getExist();
    void setExist(bool value);
    Actor newActor();
    void init(ActorInitializer initializer);
    void move();
    void draw(List<float> model, List<float> color, Blend? blend, Mesh target = null);
}

static class ActorMesh
{
    static int nextMesh = 0;
    public static string nextKey() { string key = $"{nextMesh}"; nextMesh++; return key; }
}

class ActorPool
{
    public required List<Actor> actor;
    public required int actorIdx;
    public static ActorPool Make(int count, Actor prototype, ActorInitializer initializer)
    {
        // TODO(tcs): fill this list: every item needs a value
        var itsActor = [];
        for (int i = 0; i < count; i++)
        {
            itsActor[i] = prototype.newActor();
            itsActor[i].init(initializer);
        }
        return new ActorPool { actor = itsActor, actorIdx = count };
    }
    public Actor getInstance()
    {
        for (int i = 0; i < actor.Count; i++)
        {
            actorIdx--;
            if (actorIdx < 0) actorIdx = actor.Count - 1;
            if (!actor[actorIdx].getExist()) return actor[actorIdx];
        }
        return null;
    }
    public Actor getInstanceForced()
    {
        actorIdx--;
        if (actorIdx < 0) actorIdx = actor.Count - 1;
        return actor[actorIdx];
    }
    public void move() { foreach (var a in actor) if (a.getExist()) a.move(); }
    public void draw(List<float> model, List<float> color, Blend? blend, Mesh target = null) { foreach (var a in actor) if (a.getExist()) a.draw(model, color, blend, target); }
    public void clear() { foreach (var a in actor) a.setExist(false); }
}
