// Copyright 2008 Kenta Cho. Some rights reserved.

class ShotPool
{
    const float WIDTH = 0.3f;
    const int capacity = 64;
    TriangleListShape shape = new TriangleListShape { };
    Matrix vertexRotate = new Matrix { };
    public ActorPool<Shot> pool = new ActorPool<Shot> { Capacity = capacity };

    public void Init()
    {
        shape.Initializeint(capacity * 8);
        vertexRotate = Matrix.CreateFromAxisAngle(new Vector3(0, 1, 0), Math.PI * 2 / 4);
    }

    public int Add(Shot a)
    {
        return pool.Add(a);
    }

    public void Gc()
    {
        pool.Gc(null);
    }

    public int Length()
    {
        return pool.Length();
    }

    public void Update()
    {
        shape.BeginAdd();
        for (int i = 0; i < pool.actorNum; i++)
            if (!pool.isRemoved[i])
                UpdateT(i);
        shape.EndAdd();
    }

    void UpdateT(int id)
    {
        var frame = Game.frame;
        var walls = frame.walls;
        var balls = frame.balls;
        var a = pool.actors[id];
        a.Pos += a.Vel * SimulationTime.Step;
        a.Pos2 = new Vector2(a.Pos.X, a.Pos.Y);
        if (!frame.field.ContainsInner(a.Pos2))
        {
            pool.Remove(id);
            return;
        }

        if (walls.CheckHit(a.Pos))
        {
            Particle p = new Particle { };
            p.Set(a.Pos, ReboundDir(a, walls.HitPos.X, walls.HitPos.Y), a.Speed * 0.5f, 30, 0, 0, 50, 50, 50, 200, 0.15f);
            AddParticles(p, 3);
            pool.Remove(id);
            return;
        }

        int bid = balls.CheckHitShot(a.Pos2, 1.0f);
        if (bid >= 0)
        {
            Particle p = new Particle { };
            Vector2 hit = balls.Get(bid).Pos2;
            Quaternion qd = ReboundDir(a, hit.X, hit.Y);
            p.Set(a.Pos, qd, a.Speed, 40, 250, 150, 150, 250, 100, 100, 0.3f);
            AddParticles(p, 5);
            if (frame.player.IsInHyper)
            {
                Bonus b = new Bonus { };
                b.Set(a.Pos, qd, 0.5f, 60);
                _ = frame.addedBonuses.Add(b);
            }

            balls.AddDamageintVector3float(bid, a.Vel, 1.0f);
            frame.player.AddScoreint(1);
            frame.sound.PlaySe("Hit");
            pool.Remove(id);
            return;
        }

        a.BlurVel += (a.Vel - a.BlurVel) * SimulationTime.Blend(0.1f);
        AddShape(a);
    }

    // (x, y) にある物に当たった弾が跳ね返る向き
    static Quaternion ReboundDir(Shot a, float x, float y)
    {
        float d = Math.Atan2(a.Pos.X - x, a.Pos.Y - y);
        d = MathUtil.NormalizeDeg((a.Deg + Math.PI) - d) / 2 + d;
        return Quaternion.CreateFromAxisAngle(new Vector3(0, 0, -1), d);
    }

    // 同じ動きの粒を n 個、重ねて出す。
    static void AddParticles(Particle p, int n)
    {
        for (int i = 0; i < n; i++)
            _ = Game.frame.addedParticles.Add(p.Copy());
    }

    void AddShape(Shot a)
    {
        int r = 50;
        int g = 50;
        int b = 50;
        Vector3 bv = new Vector3(WIDTH, 0, 0);
        if (Game.frame.player.IsInHyper)
        {
            r = 255;
            bv = bv with { X = bv.X * 2.0f };
        }

        Quaternion qd = Quaternion.CreateFromAxisAngle(new Vector3(0, 0, 1), -a.Deg);
        Vector3 v2 = Vector3.TransformVector3Quaternion(bv, qd);
        Vector3 tp = a.Pos - a.BlurVel * 10;
        for (int i = 0; i < 4; i++)
        {
            Vector3 v1 = v2;
            bv = Vector3.TransformVector3Matrix(bv, vertexRotate);
            v2 = Vector3.TransformVector3Quaternion(bv, qd);
            shape.AddVector3bytebytebytebyte(a.Pos + v1, 200, 200, 200, 150);
            shape.AddVector3bytebytebytebyte(a.Pos + v2, 200, 200, 200, 150);
            shape.AddVector3bytebytebytebyte(tp, 200, 200, 200, 0);
            shape.AddVector3bytebytebytebyte(a.Pos + v1 * 2, r, g, b, 100);
            shape.AddVector3bytebytebytebyte(a.Pos + v2 * 2, r, g, b, 100);
            shape.AddVector3bytebytebytebyte(tp, r, g, b, 0);
        }
    }

    public void Draw()
    {
        shape.Draw();
    }

    public void ClearAll()
    {
        pool.Clear();
    }
}

class Shot
{
    public Vector3 Pos = Vector3.Zero;
    public Vector2 Pos2 = Vector2.Zero;
    public Vector3 Vel = Vector3.Zero;
    public float Deg = 0;
    public float Speed = 0;
    public Vector3 BlurVel = Vector3.Zero;

    public void Set(Vector3 p, float d, float s)
    {
        Pos = p;
        Pos2 = new Vector2(p.X, p.Y);
        Deg = d;
        Speed = s;
        Vel = new Vector3(Math.Sin(d) * s, Math.Cos(d) * s, 0);
        BlurVel = Vector3.Zero;
    }
}
