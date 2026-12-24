// Copyright 2004 Kenta Cho. Some rights reserved.
using Lub;

class BulletActorPool
{
    public ActorPool<BulletActor> pool = new ActorPool<BulletActor> { };
    public float cnt = 0;

    public void init(int count)
    {
        pool.fill(count, () => new BulletActor { });
    }

    // parent が撃つ、まっすぐ飛ぶ弾。
    public void addSimpleBullet(BulletImpl parent, float deg, float speed)
    {
        if (parent.rootBullet is { } root && root.rootRank <= 0)
            return;
        if (getInstance() is not { } actor)
            return;
        actor.bullet.setParam(parent);
        if (actor.bullet.gotoNextParser())
        {
            actor.setPattern(Bullet.createRunner(actor.bullet.getParser()), parent.pos.x, parent.pos.y, deg, speed);
            actor.setMorphSeed();
        }
        else
            actor.set(parent.pos.x, parent.pos.y, deg, speed);
    }

    // parent が撃つ、弾幕で動く弾。
    public void addScriptBullet(BulletImpl parent, PatternState state, float deg, float speed)
    {
        if (parent.rootBullet is { } root && root.rootRank <= 0)
            return;
        if (getInstance() is not { } actor)
            return;
        actor.bullet.setParam(parent);
        actor.setPattern([state], parent.pos.x, parent.pos.y, deg, speed);
    }

    public BulletActor? addTopBullet(List<ParserParam> parsers, float x, float y, float deg, float speed, Drawable shape, Drawable disapShape, float xr, float yr, bool longRange, BulletTarget target, int prevWait, int postWait)
    {
        if (getInstance() is not { } actor)
            return null;
        actor.bullet.setParamFirst(parsers, shape, disapShape, xr, yr, longRange, target, actor);
        actor.setPattern(Bullet.createRunner(actor.bullet.getParser()), x, y, deg, speed);
        actor.setWait(prevWait, postWait);
        actor.setTop();
        return actor;
    }

    public BulletActor? getInstance() { return pool.getInstance(a => a.exists) is { } i ? pool.actor[i] : null; }

    public void draw(List<float> model, List<float>? tint, Blend? blend, GfxCull cull, float lineWidth)
    {
        foreach (var item in pool.actor)
            if (item.exists)
                item.draw(model, tint, blend, cull, lineWidth);
    }

    public void move()
    {
        foreach (var item in pool.actor)
            if (item.exists)
                item.move();
        cnt += SimulationTime.Step;
    }

    public void clear()
    {
        foreach (var item in pool.actor)
            if (item.exists)
                item.removeForced();
        pool.reset();
        cnt = 0;
    }

    public void clearVisible()
    {
        foreach (var item in pool.actor)
            if (item.exists)
                item.startDisappear();
    }

    public void checkShotHit(Vector pos, Collidable shape, Shot shot)
    {
        foreach (var item in pool.actor)
            if (item.exists)
                item.checkShotHit(pos, shape, shot);
    }
}
