// Copyright 2008 Kenta Cho. Some rights reserved.

class WallPool
{
    BlurNormalTextureCubeListShape shape = new BlurNormalTextureCubeListShape { };
    public Vector3 HitPos = Vector3.Zero;
    public float HitDistRatio = 0;
    public ActorPool<Wall> pool = new ActorPool<Wall> { Capacity = 128 };

    public void Init()
    {
        shape = BallShape.CreateShape();
    }

    public int Add(Wall a)
    {
        return pool.Add(a);
    }

    public void Gc()
    {
        pool.Gc(null);
    }

    public void Update()
    {
        for (int i = 0; i < pool.actorNum; i++)
        {
            var a = pool.actors[i];
            if (!pool.isRemoved[i])
                a.IsActivated = Game.frame.field.Contains(a.Pos2);
        }
    }

    public void Draw()
    {
        for (int i = 0; i < pool.actorNum; i++)
        {
            var a = pool.actors[i];
            if (!pool.isRemoved[i])
                shape.DrawVector3Quaternionfloat(a.State.Pos, a.State.Rotation, a.State.Radius);
        }
    }

    public void CheckCollisions(BallPool balls)
    {
        for (int i = 0; i < pool.actorNum; i++)
        {
            var wall = pool.actors[i];
            if (pool.isRemoved[i] || !wall.IsActivated)
                continue;
            for (int j = 0; j < balls.pool.actorNum; j++)
            {
                var ball = balls.pool.actors[j];
                if (!balls.pool.isRemoved[j] && ball.IsActivated)
                    wall.State.CheckCollision(ball.State);
            }
        }
    }

    // p が当たっている壁があれば、その壁の所と深さを HitPos と HitDistRatio に残す。
    public bool CheckHit(Vector3 p)
    {
        for (int i = 0; i < pool.actorNum; i++)
        {
            var a = pool.actors[i];
            if (!pool.isRemoved[i] && a.IsActivated && Math.Abs(p.X - a.Pos2.X) < 10 && Math.Abs(p.Y - a.Pos2.Y) < 10)
            {
                float hd = a.State.Radius - Vector3.Distance(a.State.Pos, p);
                if (hd > 0)
                {
                    HitPos = a.State.Pos;
                    HitDistRatio = hd / a.State.Radius;
                    return true;
                }
            }
        }

        return false;
    }

    public void ClearAll()
    {
        pool.Clear();
        HitPos = Vector3.Zero;
        HitDistRatio = 1.0f;
    }
}

class Wall
{
    public CircleParticle State = new CircleParticle { };
    public Vector2 Pos2 = Vector2.Zero;
    public bool IsActivated = false;

    public void Set(Vector3 p, float r, Quaternion d)
    {
        State.Set(p);
        Pos2 = new Vector2(p.X, p.Y);
        State.Radius = r;
        State.SetMass(r * r * 10.0f);
        State.Elasticity = 0.75f;
        State.Friction = 0.01f;
        State.IsFixed = true;
        State.Rotation = d;
        State.AngleRate = Quaternion.Identity;
        IsActivated = false;
    }
}
