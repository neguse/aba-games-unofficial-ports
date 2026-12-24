// Copyright 2004 Kenta Cho. Some rights reserved.
using Lub;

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

interface Actor
{
    public bool getExists();
    public void setExists(bool exists);
    public string getMeshKey();
    // TODO(tcs): this is no TinyC#: type object
    public void init_1_(List<object> args);
    public void move_0();
    public void draw(List<float> model, List<float> tint, Blend? blend, string key, Mesh target = null);
}

// TODO(tcs): this is no TinyC#: where
class ActorPool<T>
    where T : Actor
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
            itsActor[i].init_1_(args);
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
            if (!((actor[actorIdx].getExists())))
                return actor[actorIdx];
        }

        // TODO(tcs): this is no TinyC#: DefaultExpression
        return default(T);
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
        for (int i_0 = 0; i_0 < n; i_0++)
        {
            var item = getInstance();
            if (item == null)
            {
                for (int j = 0; j < i_0; j++)
                    result[j].setExists(false);
                return null;
            }

            item.setExists(true);
            result[i_0] = item;
        }

        for (int i_1 = 0; i_1 < n; i_1++)
            result[i_1].setExists(false);
        return result;
    }

    public void move_0()
    {
        foreach (var item in actor)
            if (item.getExists())
                item.move_0();
    }

    public void draw(List<float> model, List<float> tint, Blend? blend, string key, Mesh target = null)
    {
        foreach (var item in actor)
            if (item.getExists())
                item.draw(model, tint, blend, $"{key}-{item.getMeshKey()}", target);
    }

    public void clear()
    {
        foreach (var item in actor)
            item.setExists(false);
        actorIdx = 0;
    }
}

