// Copyright 2006 Kenta Cho. Some rights reserved.
using Lub;

class BulletPool
{
    public ActorPool<BulletActor> pool = new ActorPool<BulletActor> { };
    public SimpleBulletPool simpleBullets = new SimpleBulletPool { };
    public int cnt = 0;

    public void init_2(int n, int sn)
    {
        for (int i = 0; i < n; i++)
            pool.actor.Add(BulletActor.Make(i));
        simpleBullets.init_1(sn);
    }

    // parent が撃つ、まっすぐ飛ぶ弾。
    public void addSimpleBullet(BulletImpl parent, float deg, float speed)
    {
        if (parent.rootBullet is { } root && !root.activated)
            return;
        if (getInstance() is not { } ba)
            return;
        ba.bullet.setParam(parent);
        if (ba.bullet.gotoNextParser())
        {
            ba.setUp(Bullet.createRunner(ba.bullet.getParser()), parent.pos.x, parent.pos.y, deg, speed);
            ba.setMorphSeed();
        }
        else if (simpleBullets.getInstance() is { } sb)
        {
            sb.setUp(parent.pos.x, parent.pos.y, deg, speed * ba.bullet.getSpeedRank());
        }
    }

    // parent が撃つ、弾幕で動く弾。
    public void addScriptBullet(BulletImpl parent, PatternState state, float deg, float speed)
    {
        if (parent.rootBullet is { } root && !root.activated)
            return;
        if (getInstance() is not { } ba)
            return;
        ba.bullet.setParam(parent);
        ba.setUp([state], parent.pos.x, parent.pos.y, deg, speed);
    }

    public BulletActor? addTopBullet_10(List<ParserParam> parsers, float x, float y, float deg, float speed, float xr, float yr, BulletTarget target, int prevWait, int postWait)
    {
        if (getInstance() is not { } ba)
            return null;
        ba.bullet.setParamFirst(parsers, xr, yr, target, ba);
        ba.setUp(Bullet.createRunner(ba.bullet.getParser()), x, y, deg, speed);
        ba.setWait(prevWait, postWait);
        ba.setTop();
        return ba;
    }

    BulletActor? getInstance()
    {
        return pool.getInstance(a => a.exists) is { } i ? pool.actor[i] : null;
    }

    public void move_0()
    {
        simpleBullets.move_0();
        foreach (var a in pool.actor)
            if (a.exists)
                a.move_0();
        cnt++;
    }

    public void draw(List<float> model, List<float> tint, Blend? blend, string key)
    {
        simpleBullets.draw(model, tint, blend, $"{key}-draw-1");
    }

    public void drawShadow_0(List<float> model, string key)
    {
        simpleBullets.drawShadow_0(model, GlBlend.SrcAlphaOneMinusSrcAlpha, $"{key}-drawShadow_0-1");
    }

    public void drawSpectrum(List<float> model, List<float> tint, Blend? blend, string key)
    {
        simpleBullets.drawSpectrum(model, tint, blend, $"{key}-drawSpectrum-1");
    }

    public void clear()
    {
        foreach (var a in pool.actor)
            if (a.exists)
                a.removeForced();
        pool.rewind();
        cnt = 0;
        simpleBullets.clear();
    }

    public int collapseIntoParticle()
    {
        return simpleBullets.collapseIntoParticle();
    }

    public void slowdown()
    {
        simpleBullets.slowdown();
    }
}

class SimpleBulletPool
{
    public ActorPool<SimpleBullet> pool = new ActorPool<SimpleBullet> { };

    public void init_1(int n)
    {
        pool.fill(n, () => SimpleBullet.Make());
    }

    public void drawShadow_0(List<float> model, Blend? blend, string key)
    {
        foreach (var a in pool.actor)
            if (a.ode.exists)
                a.drawShadow_0(model, blend, $"{key}-drawShadow_0-1-{a.meshKey}");
    }

    public void drawSpectrum(List<float> model, List<float> tint, Blend? blend, string key)
    {
        foreach (var a in pool.actor)
            if (a.ode.exists)
                a.drawSpectrum(model, tint, blend, $"{key}-drawSpectrum-1-{a.meshKey}");
    }

    public int collapseIntoParticle()
    {
        int n = 0;
        foreach (var a in pool.actor)
            if (a.ode.exists)
            {
                a.collapseIntoParticle();
                n++;
            }

        return n;
    }

    public void slowdown()
    {
        foreach (var a in pool.actor)
            if (a.ode.exists)
                a.slowdown();
    }

    public SimpleBullet? getInstance()
    {
        return pool.getInstance(a => a.ode.exists) is { } i ? pool.actor[i] : null;
    }

    public void move_0()
    {
        foreach (var a in pool.actor)
            if (a.ode.exists)
                a.move_0();
    }

    public void draw(List<float> model, List<float> tint, Blend? blend, string key)
    {
        foreach (var a in pool.actor)
            if (a.ode.exists)
                a.draw(model, tint, blend, $"{key}-{a.meshKey}");
    }

    public void clear()
    {
        foreach (var a in pool.actor)
            if (a.ode.exists)
                a.remove_0();
        pool.rewind();
    }
}
