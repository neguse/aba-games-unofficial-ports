// Copyright 2003 Kenta Cho. All rights reserved.
using Lub;

class LuminousActorPool
{
    public required ActorPool Pool;
    public required List<Actor> actor;
    public static LuminousActorPool Make(int n, Actor act, ActorInitializer ini)
    {
        var pool = ActorPool.Make(n, act, ini);
        return new LuminousActorPool { Pool = pool, actor = pool.actor };
    }
    public Actor getInstance() { return Pool.getInstance(); }
    public Actor getInstanceForced() { return Pool.getInstanceForced(); }
    public void move() { Pool.move(); }
    public void draw(List<float> model, List<float> color, Blend? blend, Mesh target = null) { Pool.draw(model, color, blend, target); }
    public void clear() { Pool.clear(); }

    public void drawLuminous(List<float> model, List<float> tint, Blend? blend, Mesh target = null)
    {
        for (int i = 0; i < actor.Count; i++)
        {
            if (actor[i].isExist)
                ((LuminousActor)actor[i]).drawLuminous(model, tint, blend, target);
        }
    }
}
