// Copyright 2004-2005 Kenta Cho. Some rights reserved.

interface Actor
{
    public bool getExists();
    public void setExists(bool exists);
    public void setPoolIndex(int poolIndex);
    // TODO(tcs): this is no TinyC#: type object
    public void init(List<object> args);
    public void move();
    public void draw(List<float> model, Mesh particles = null);
}

interface LuminousActor : Actor
{
    public void drawLuminous(List<float> model, Mesh particles = null);
}

// TODO(tcs): this is no TinyC#: where
class ActorPool<T>
    where T : Actor
{
    public required List<T> actor;
    public int actorIdx = 0;
    // TODO(tcs): this is no TinyC#: type object
    public static ActorPool<T> Make(int n, List<object> args, Func<T> create)
    {
        // TODO(tcs): fill this list: every item needs a value
        var itsActor = [];
        for (int i = 0; i < n; i++)
        {
            itsActor[i] = create();
            itsActor[i].setPoolIndex(i);
            itsActor[i].init(args);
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
            if (!actor[actorIdx].getExists())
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

    public void move()
    {
        foreach (var item in actor)
            if (item.getExists())
                item.move();
    }

    public void draw(List<float> model, Mesh particles = null)
    {
        foreach (var item in actor)
            if (item.getExists())
                item.draw(model, particles);
    }

    public void clear()
    {
        foreach (var item in actor)
            item.setExists(false);
        actorIdx = 0;
    }
}

// TODO(tcs): this is no TinyC#: where
class LuminousActorPool<T> where T : LuminousActor
{
    public required ActorPool<T> pool;
    public required List<T> actor;
    // TODO(tcs): this is no TinyC#: type object
    public static LuminousActorPool<T> Make(int n, List<object> args, Func<T> create)
    {
        var itsPool = ActorPool<T>.Make(n, args, create);
        return new LuminousActorPool<T> { pool = itsPool, actor = itsPool.actor };
    }

    public T getInstance()
    {
        return pool.getInstance();
    }

    public T getInstanceForced()
    {
        return pool.getInstanceForced();
    }

    public void move()
    {
        pool.move();
    }

    public void draw(List<float> model, Mesh particles = null)
    {
        pool.draw(model, particles);
    }

    public void clear()
    {
        pool.clear();
    }

    public void drawLuminous(List<float> model, Mesh particles = null)
    {
        foreach (var item in actor)
            if (item.getExists())
                item.drawLuminous(model, particles);
    }
}
