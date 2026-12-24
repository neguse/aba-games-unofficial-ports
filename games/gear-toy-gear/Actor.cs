// Copyright 2009 Kenta Cho. Some rights reserved.

// 1 種類の actor の入れ物。加えた actor は、この入れ物のものになる。
class ActorPool<T>
{
    public required int Capacity;
    public List<T> Actors = [];
    public Shape shape = new Shape { };

    public void Clear()
    {
        Actors.Clear();
    }

    public int AddT(T a)
    {
        if (Actors.Count >= Capacity)
            return -1;
        Actors.Add(a);
        return Actors.Count - 1;
    }

    // 最後の actor を、取り除いた所に移す。
    public void Remove(int index)
    {
        int last = Actors.Count - 1;
        Actors[index] = Actors[last];
        Actors.RemoveAt(last);
    }

    public void Update(IActorUpdater<T> owner)
    {
        int i = 0;
        while (i < Actors.Count)
        {
            if (owner.UpdateT(Actors[i]))
                i++;
            else
                owner.Remove(i);
        }
    }

    public void Draw(IActorDrawer<T> owner)
    {
        DrawShape(owner, shape);
    }

    public void DrawShape(IActorDrawer<T> owner, Shape s)
    {
        if (Actors.Count <= 0)
            return;
        int i = 0;
        while (i < Actors.Count)
        {
            Shape.BeginAddInstance();
            int limit = Math.Min(i + Shape.MaxInstanceCount, Actors.Count);
            while (i < limit)
            {
                owner.DrawT(Actors[i]);
                i++;
            }
            s.Draw();
        }
    }

    public T Get(int i)
    {
        return Actors[i];
    }

    public int Count()
    {
        return Actors.Count;
    }
}

interface IActorUpdater<T>
{
    // actor が残るなら true。false なら Remove が呼ばれる。
    bool UpdateT(T a);
    void Remove(int index);
}

interface IActorDrawer<T>
{
    void DrawT(T a);
}
