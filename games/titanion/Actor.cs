// Copyright 2004-2005 Kenta Cho. Some rights reserved.
using Lub;

interface Actor
{
    public bool getExists();
    public void setExists(bool v);
    // TODO(tcs): this is no TinyC#: type object
    public void init_1(List<object> args);
    public void move_0();
    public void draw_0(List<float> model, List<float> color, Blend? blend);
}

// TODO(tcs): this is no TinyC#: where
class ActorPool<T>
    where T : class, Actor
{
    public required List<T> actors;
    public int actorIdx = 0;
    public bool hasNoActor = false;
    // TODO(tcs): this is no TinyC#: type object
    public static ActorPool<T> Make(int n, List<object> args, Func<T> create)
    {
        // TODO(tcs): fill this list: every item needs a value
        var itsActors = [];
        for (int i = 0; i < n; i++)
        {
            itsActors[i] = create();
            itsActors[i].init_1(args);
        }
        return new ActorPool<T> { actors = itsActors };
    }

    public T getInstance()
    {
        if (hasNoActor)
            return null;
        for (int i = 0; i < actors.Count; i++)
        {
            actorIdx--;
            if (actorIdx < 0)
                actorIdx = actors.Count - 1;
            if (!((actors[actorIdx].getExists())))
                return actors[actorIdx];
        }

        hasNoActor = true;
        return null;
    }

    public T getInstanceForced()
    {
        actorIdx--;
        if (actorIdx < 0)
            actorIdx = actors.Count - 1;
        return actors[actorIdx];
    }

    public List<T> getMultipleInstances(int n)
    {
        // TODO(tcs): fill this list: every item needs a value
        List<T> result = [];
        for (int i = 0; i < n; i++)
        {
            T item = getInstance();
            if (item == null)
            {
                for (int j = 0; j < i; j++)
                    result[j].setExists(false);
                return null;
            }

            item.setExists(true);
            result[i] = item;
        }

        for (int i = 0; i < n; i++)
            result[i].setExists(false);
        return result;
    }

    public void move_0()
    {
        hasNoActor = false;
        foreach (var item in actors)
            if (item.getExists())
                item.move_0();
    }

    public void draw_0(List<float> model, List<float> color, Blend? blend)
    {
        foreach (var item in actors)
            if (item.getExists())
                item.draw_0(model, color, blend);
    }

    public void clear()
    {
        foreach (var item in actors)
            item.setExists(false);
        actorIdx = 0;
    }
}
