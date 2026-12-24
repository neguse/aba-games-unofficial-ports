// Copyright 2008 Kenta Cho. Some rights reserved.

// 1 種類の actor の入れ物。加えた actor は、この入れ物のものになる。
// actor は番号 (入れ物の中の位置) で呼び合う。取り除いた actor の番号は、Gc まで空かない。
class ActorPool<T>
{
    public required int Capacity;
    // actorNum から後ろには、もう居ない actor が残っている。
    public List<T> actors = [];
    public List<bool> isRemoved = [];
    public int actorNum = 0;
    int actorIdx = 0;

    // 番号を返す。いっぱいなら加えずに -1。
    public int Add(T a)
    {
        if (actorNum >= Capacity)
            return -1;
        if (actorNum < actors.Count)
        {
            actors[actorNum] = a;
            isRemoved[actorNum] = false;
        }
        else
        {
            actors.Add(a);
            isRemoved.Add(false);
        }

        actorNum++;
        return actorNum - 1;
    }

    // 番号を返す。いっぱいなら、前から順に置き換える。
    public int AddForced(T a)
    {
        int id = Add(a);
        if (id >= 0)
            return id;
        id = actorIdx;
        actors[id] = a;
        isRemoved[id] = false;
        actorIdx++;
        if (actorIdx >= Capacity)
            actorIdx = 0;
        return id;
    }

    // 居る actor を p に移す。p に入らない actor は消える。
    public void AddTo(ActorPool<T> p)
    {
        for (int i = 0; i < actorNum; i++)
            if (!isRemoved[i])
                _ = p.Add(actors[i]);
        Clear();
    }

    public void AddToForced(ActorPool<T> p)
    {
        for (int i = 0; i < actorNum; i++)
            if (!isRemoved[i])
                _ = p.AddForced(actors[i]);
        Clear();
    }

    // 次に AddForced が返す番号
    public int NextId()
    {
        return actorNum < Capacity ? actorNum : actorIdx;
    }

    public void Remove(int id)
    {
        isRemoved[id] = true;
    }

    // 取り除いた actor の所に、後ろの actor を移す。
    public void Gc(IActorIdListener? listener)
    {
        for (int i = 0; i < actorNum; i++)
        {
            if (!isRemoved[i])
                continue;
            for (int j = actorNum - 1; j > i; j--)
            {
                if (isRemoved[j])
                {
                    actorNum--;
                    continue;
                }

                actors[i] = actors[j];
                isRemoved[i] = false;
                if (listener is { } moved)
                    moved.OnIdChanged(j, i);
                break;
            }

            actorNum--;
        }
    }

    public void Clear()
    {
        actorNum = 0;
        actorIdx = 0;
        actors.Clear();
        isRemoved.Clear();
    }

    public T Get(int id)
    {
        return actors[id];
    }

    public int Length()
    {
        return actorNum;
    }

    public bool IsAbleToAdd()
    {
        return (actorNum < Capacity);
    }

    public int RemainingActorNum()
    {
        return Capacity - actorNum;
    }
}

interface IActorIdListener
{
    // Gc が actor を before から after に移した。
    void OnIdChanged(int before, int after);
}
