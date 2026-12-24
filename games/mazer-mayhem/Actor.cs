// Copyright 2008 Kenta Cho. Some rights reserved.

// TODO(tcs): this is no TinyC#: where
class ActorPool<T>
    where T : class, Actor<T>
{
    public required List<T> actors;
    public int actorNum = 0;
    public int actorIdx = 0;
    public required List<bool> isRemoved;
    public required IActorIdListener IdListener;
    public static ActorPool<T> Make(int n, Func<T> factory, IActorIdListener idListener)
    {
        var actorPool = new ActorPool<T>
        {
            IdListener = idListener,
            actors = MmArrays.Make(n, factory),
            isRemoved = MmArrays.Make(n, () => false),
        };
        actorPool.Clear();
        return actorPool;
    }

    public int Add(T a)
    {
        if (actorNum >= actors.Count)
            return -1;
        actors[(actorNum)] = a.CopyActor();
        actors[(actorNum)].SetId(actorNum);
        isRemoved[(actorNum)] = false;
        actorNum++;
        return actorNum - 1;
    }

    public int AddForced(T a)
    {
        int id = Add(a);
        if (id >= 0)
            return id;
        id = actorIdx;
        actors[(id)] = a.CopyActor();
        actors[(id)].SetId(id);
        isRemoved[(id)] = false;
        actorIdx++;
        if (actorIdx >= actors.Count)
            actorIdx = 0;
        return id;
    }

    public void AddTo(ActorPool<T> p)
    {
        // TODO(tcs): a lambda is one expression: a loop, or data that is given back
        ForEach((T a) =>
        {
            _ = p.Add(a);
        });
        Clear();
    }

    public void AddToForced(ActorPool<T> p)
    {
        // TODO(tcs): a lambda is one expression: a loop, or data that is given back
        ForEach((T a) =>
        {
            _ = p.AddForced(a);
        });
        Clear();
    }

    public void RemoveT(T a)
    {
        Removeint(a.GetId());
    }

    public void Removeint(int id)
    {
        isRemoved[(id)] = true;
    }

    public void Gc()
    {
        for (int i = 0; i < actorNum; i++)
        {
            if (!isRemoved[(i)])
                continue;
            for (int j = actorNum - 1; j > i; j--)
            {
                if (isRemoved[(j)])
                {
                    actorNum--;
                    continue;
                }

                actors[(i)] = actors[(j)].CopyActor();
                actors[(i)].SetId(i);
                isRemoved[(i)] = false;
                if (IdListener != null)
                    IdListener.OnIdChanged(j, i);
                break;
            }

            actorNum--;
        }
    }

    public void Clear()
    {
        actorNum = 0;
        actorIdx = 0;
        for (int i = 0; i < actors.Count; i++)
            isRemoved[(i)] = false;
    }

    public T Get(int idx)
    {
        return actors[(idx)].CopyActor();
    }

    public int Length()
    {
        return actorNum;
    }

    public bool IsAbleToAdd()
    {
        return (actorNum < actors.Count);
    }

    public int RemainingActorNum()
    {
        return actors.Count - actorNum;
    }

    public void ForEach(Action<T> func)
    {
        for (int i = 0; i < actorNum; i++)
            if (!isRemoved[(i)])
                func(actors[(i)]);
    }
}

interface IActorIdListener
{
    void OnIdChanged(int before, int after);
}

interface Actor<T>
{
    T CopyActor();
    int GetId();
    void SetId(int value);
}
