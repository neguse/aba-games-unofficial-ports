// Copyright 2008 Kenta Cho. Some rights reserved.

class WallPool
{
    public required MmFrame Frame;
    public required Field Field;
    public required BlurNormalTextureCubeListShape Shape;
    Vector3 storedHitPos = new Vector3 { };
    float storedHitDistRatio = 0;
    public required ActorPool<Wall> pool;
    public required List<Wall> actors;
    public static WallPool Make(int n, MmFrame frame, Field field)
    {
        var itsPool = ActorPool<Wall>.Make(n, () => new Wall { }, null);
        return new WallPool
        {
            pool = itsPool,
            actors = itsPool.actors,
            Frame = frame,
            Field = field,
            Shape = BallShape.CreateShape(frame),
        };
    }

    public int Add(Wall a)
    {
        return pool.Add(a);
    }

    public void ForEach(Action<Wall> func)
    {
        pool.ForEach(func);
    }

    public void RemoveT(Wall a)
    {
        pool.Removeint(a.GetId());
    }

    public void Gc()
    {
        pool.Gc();
    }

    public void Update()
    {
        // TODO(tcs): a lambda is one expression: a loop, or data that is given back
        pool.ForEach((Wall a) =>
        {
            UpdateT(a);
        });
    }

    public void Draw()
    {
        // TODO(tcs): a lambda is one expression: a loop, or data that is given back
        pool.ForEach((Wall a) =>
        {
            DrawT(a);
        });
    }

    public void UpdateT(Wall a)
    {
        a.IsActivated = Field.Contains((a.Pos2).Copy());
    }

    public void DrawT(Wall a)
    {
        Shape.DrawVector3Quaternionfloat((a.State.Pos).Copy(), (a.State.Rotation).Copy(), a.State.Radius);
    }

    public void CheckCollisions(BallPool actorBPool)
    {
        // TODO(tcs): a lambda is one expression: a loop, or data that is given back
        pool.ForEach((Wall actorA) =>
        {
            if (actorA.IsActivated)
            {
                CircleParticle cp = (actorA.State).Copy();
                // TODO(tcs): a lambda is one expression: a loop, or data that is given back
                actorBPool.ForEach((Ball actorB) =>
                {
                    if (actorB.IsActivated)
                        cp.CheckCollision(actorB.State);
                });
            }
        });
    }

    public bool CheckHit(Vector3 p)
    {
        bool hf = false;
        // TODO(tcs): a lambda is one expression: a loop, or data that is given back
        pool.ForEach((Wall a) =>
        {
            if (!hf && a.IsActivated && Math.Abs(p.X - a.Pos2.X) < 10 && Math.Abs(p.Y - a.Pos2.Y) < 10)
            {
                float hd = a.State.Radius - Vector3.Distance((a.State.Pos).Copy(), (p).Copy());
                if (hd > 0)
                {
                    hf = true;
                    storedHitPos = (a.State.Pos).Copy();
                    storedHitDistRatio = hd / a.State.Radius;
                }
            }
        });
        return hf;
    }

    public void ClearAll()
    {
        pool.Clear();
        for (int i = 0; i < actors.Count; i++)
            actors[(i)].Clear();
        {
            storedHitPos.Z = 0;
            storedHitPos.Y = storedHitPos.Z;
            storedHitPos.X = storedHitPos.Y;
        }

        storedHitDistRatio = 1.0f;
    }

    public Vector3 HitPos()
    {
        return (storedHitPos).Copy();
    }

    public float HitDistRatio()
    {
        return storedHitDistRatio;
    }
}

class Wall : Actor<Wall>
{
    public CircleParticle State = new CircleParticle { };
    public Vector2 Pos2 = new Vector2 { };
    public bool IsActivated = false;
    int storedId = 0;
    public void Clear()
    {
        State.Clear();
        {
            Pos2.Y = 0;
            Pos2.X = Pos2.Y;
        }

        IsActivated = false;
        storedId = -1;
    }

    public void Set(Vector3 p, float r, Quaternion d)
    {
        State.Set((p).Copy());
        Pos2.X = p.X;
        Pos2.Y = p.Y;
        State.Radius = r;
        // TODO(tcs): Mass is a method now: set it with a method of its own
        State.Mass() = r * r * 10.0f;
        State.Elasticity = 0.75f;
        State.Friction = 0.01f;
        State.IsFixed = true;
        State.Rotation = (d).Copy();
        State.AngleRate = (Quaternion.Identity()).Copy();
        IsActivated = false;
        storedId = -1;
    }

    public int GetId(){return storedId;}
public void SetId(int value){storedId=value;}

    public Wall Copy()
    {
        return new Wall
        {
            State = State.Copy(),
            Pos2 = Pos2.Copy(),
            IsActivated = IsActivated,
            storedId = storedId
        };
    }

    public Wall CopyActor()
    {
        return Copy();
    }
}
