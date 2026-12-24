// Copyright 2004 Kenta Cho. Some rights reserved.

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
        for (int i = 0; i < count; i++)
            actor.Add(create());
    }

    // 使っていない actor の番号。前に渡したものの 1 つ前から探す。全部使っていれば null。
    public int? getInstance(Func<T, bool> isUsed)
    {
        return find(isUsed, []);
    }

    int? find(Func<T, bool> isUsed, List<int> taken)
    {
        for (int i = 0; i < actor.Count; i++)
        {
            actorIdx--;
            if (actorIdx < 0)
                actorIdx = actor.Count - 1;
            if (!isUsed(actor[actorIdx]) && !taken.Contains(actorIdx))
                return actorIdx;
        }

        return null;
    }

    // 使っていてもよい、次の actor。
    public T getInstanceForced()
    {
        actorIdx--;
        if (actorIdx < 0)
            actorIdx = actor.Count - 1;
        return actor[actorIdx];
    }

    // 使っていない actor を n 個。足りなければ null。
    public List<T>? getMultipleInstances(int n, Func<T, bool> isUsed)
    {
        List<T> result = [];
        List<int> taken = [];
        for (int i = 0; i < n; i++)
        {
            if (find(isUsed, taken) is not { } index)
                return null;
            taken.Add(index);
            result.Add(actor[index]);
        }

        return result;
    }

    public void rewind()
    {
        actorIdx = 0;
    }
}
