// TODO(tcs): this is no TinyC#: where
class ActorPool<T>
    where T : class, ActorCopy<T>
{
    public required List<T> Actors;
    int actorCount = 0;
    // TODO(tcs): give shape a value
    public Shape shape;
    // TODO(tcs): a function cannot be kept: an enum with a switch, or an interface
    public required Func<T, bool> OnUpdate;
    public required Action<T> OnDraw;
    public required Action<int> OnRemove;
    public static ActorPool<T> Make(int n, Func<T> factory, Func<T, bool> updateT, Action<T> drawT, Action<int> remove)
    {
        return new ActorPool<T>
        {
            Actors = GtgArrays.Make(n, factory),
            OnUpdate = updateT,
            OnDraw = drawT,
            OnRemove = remove,
        };
    }

    public void Clear()
    {
        actorCount = 0;
    }

    public int AddT(T a)
    {
        if (actorCount >= Actors.Count)
            return -1;
        Actors[(actorCount)] = a.CopyActor();
        actorCount++;
        return actorCount - 1;
    }

    public void Remove(int index)
    {
        actorCount--;
        Actors[(index)] = Actors[(actorCount)].CopyActor();
    }

    public void Update()
    {
        int i = 0;
        while (i < actorCount)
        {
            if (OnUpdate(Actors[(i)]))
                i++;
            else
                OnRemove(i);
        }
    }

    public void Draw()
    {
        DrawShape(shape);
    }

    public void DrawShape(Shape s)
    {
        if (actorCount <= 0)
            return;
        int i = 0;
        while (i < actorCount)
        {
            Shape.BeginAddInstance();
            int limit = i + Shape.MaxInstanceCount;
            if (limit > actorCount)
                limit = actorCount;
            while (i < limit)
            {
                OnDraw(Actors[(i)]);
                i++;
            }
            s.Draw();
        }
    }

    public T Get(int i)
    {
        return Actors[(i)].CopyActor();
    }

    public int Count()
    {
        return actorCount;
    }

    public bool IsAbleToAdd()
    {
        return actorCount < Actors.Count;
    }

    public int RemainingActorCount()
    {
        return Actors.Count - actorCount;
    }

    public void ForEach(Action<T> action)
    {
        for (int i = 0; i < actorCount; i++)
            action(Actors[(i)]);
    }
}

interface ActorCopy<T>
{
    T CopyActor();
}
