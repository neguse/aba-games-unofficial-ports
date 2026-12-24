// Copyright 2004-2005 Kenta Cho. Some rights reserved.

// 決まった数の actor を始めに作り、使い回す。
// 使っているかどうかは actor が持ち、動かすのと描くのは持ち主がする。
class ActorPool<T>
{
    public List<T> actors = [];
    int actorIdx = 0;
    // 空きが無いと分かったら、次に beginMove を呼ぶまで探さない。
    bool hasNoActor = false;

    public void fill(int n, Func<T> create)
    {
        for (int i = 0; i < n; i++)
            actors.Add(create());
    }

    // 使っていない actor の番号。前に渡したものの 1 つ前から探す。全部使っていれば null。
    public int? getInstance(Func<T, bool> isUsed)
    {
        if (hasNoActor)
            return null;
        for (int i = 0; i < actors.Count; i++)
        {
            actorIdx--;
            if (actorIdx < 0)
                actorIdx = actors.Count - 1;
            if (!isUsed(actors[actorIdx]))
                return actorIdx;
        }

        hasNoActor = true;
        return null;
    }

    // 使っていてもよい、次の actor。
    public T getInstanceForced()
    {
        actorIdx--;
        if (actorIdx < 0)
            actorIdx = actors.Count - 1;
        return actors[actorIdx];
    }

    public void beginMove()
    {
        hasNoActor = false;
    }

    // actor を全部空けた後に呼ぶ。
    public void rewind()
    {
        actorIdx = 0;
    }
}
