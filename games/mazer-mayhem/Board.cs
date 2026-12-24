// Copyright 2008 Kenta Cho. Some rights reserved.

class BoardPool
{
    const int capacity = 4;
    ActorPool<Board> pool = new ActorPool<Board> { Capacity = capacity };
    // 番号ごとの形。その番号に加える board の絵を描いておく。
    List<QuadListShape> shapes = [];

    public void Init()
    {
        for (int i = 0; i < capacity; i++)
        {
            var shape = new QuadListShape { };
            shape.Initializeintbytebytebytebyte(48, 10, 10, 10, 150);
            shapes.Add(shape);
        }
    }

    public int AddForced(Board a)
    {
        return pool.AddForced(a);
    }

    public void Update()
    {
        for (int i = 0; i < pool.actorNum; i++)
            if (!pool.isRemoved[i])
                UpdateT(i);
    }

    void UpdateT(int id)
    {
        var a = pool.actors[id];
        a.Cnt -= SimulationTime.Step;
        if (a.Cnt <= 0)
        {
            pool.Remove(id);
            return;
        }

        a.Pos += a.Vel * SimulationTime.Step;
        a.Vel *= SimulationTime.Decay(0.95f);
    }

    public void Draw()
    {
        for (int i = 0; i < pool.actorNum; i++)
            if (!pool.isRemoved[i])
                shapes[i].DrawVector3(pool.actors[i].Pos);
    }

    // 次に AddForced する board の形
    public QuadListShape NextShape()
    {
        return shapes[pool.NextId()];
    }

    // 原作は、後ろの board を空いた所に移さず、数だけを減らす。
    public void Gc()
    {
        for (int i = 0; i < pool.actorNum; i++)
            if (pool.isRemoved[i])
                pool.actorNum--;
    }

    public void ClearAll()
    {
        pool.Clear();
    }
}

class Board
{
    public Vector3 Pos = Vector3.Zero;
    public Vector3 Vel = Vector3.Zero;
    public float Cnt = 0;

    public void Set(Vector3 p, float vx, float vy, float vz)
    {
        Pos = p;
        Vel = new Vector3(vx, vy, vz);
        Cnt = 60;
    }
}
