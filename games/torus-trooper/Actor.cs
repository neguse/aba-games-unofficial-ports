// Copyright 2004 Kenta Cho. Some rights reserved.
using Lub;

interface Actor
{
    bool getExist();
    void setExist(bool value);
    // TODO(tcs): this is no TinyC#: type object
    void init_1(List<object> args);
    void move();
    void draw(List<float> model, List<float> tint, Blend? blend, GfxCull cull, float lineWidth);
}

static class ActorMesh
{
    static int nextMesh = 0;
    public static string nextKey() { string key = $"{nextMesh}"; nextMesh++; return key; }
}

// TODO(tcs): this is no TinyC#: where
class ActorPool<T>
    where T : class, Actor
{
    public required List<T> actor;
    public int actorIdx = 0;
    // TODO(tcs): this is no TinyC#: type object
    public static ActorPool<T> Make(int count, List<object> args, Func<T> create)
    {
        // TODO(tcs): fill this list: every item needs a value
        var itsActor = [];
        for (int i = 0; i < count; i++)
        {
            itsActor[i] = create();
            itsActor[i].init_1(args);
        }
        return new ActorPool<T> { actor = itsActor };
    }

    public T getInstance()
    {
        for (int i = 0; i < actor.Count; i++)
        {
            actorIdx--;
            if (actorIdx < 0)
                actorIdx = actor.Count - 1;
            if (!(actor[actorIdx].isExist))
                return actor[actorIdx];
        }

        return null;
    }

    public T getInstanceForced()
    {
        actorIdx--;
        if (actorIdx < 0)
            actorIdx = actor.Count - 1;
        return actor[actorIdx];
    }

    public List<T> getMultipleInstances(int n)
    {
        // TODO(tcs): fill this list: every item needs a value
        var result = [];
        for (int i = 0; i < n; i++)
        {
            var item = getInstance();
            if (item == null)
            {
                for (int j = 0; j < i; j++)
                    result[j].setExist(false);
                return null;
            }

            item.setExist(true);
            result[i] = item;
        }

        for (int i = 0; i < n; i++)
            result[i].setExist(false);
        return result;
    }

    public void move()
    {
        foreach (var item in actor)
            if (item.isExist)
                item.move();
    }

    public void draw(List<float> model, List<float> tint, Blend? blend, GfxCull cull, float lineWidth)
    {
        foreach (var item in actor)
            if (item.isExist)
                item.draw(model, tint, blend, cull, lineWidth);
    }

    public void clear()
    {
        foreach (var item in actor)
            item.setExist(false);
        actorIdx = 0;
    }
}
