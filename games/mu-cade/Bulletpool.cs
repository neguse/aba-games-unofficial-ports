// Copyright 2006 Kenta Cho. Some rights reserved.
using Lub;

class BulletPool
{
    public required ActorPool<BulletActor> pool;
    public required List<BulletActor> actor;
    public int cnt = 0;
    // TODO(tcs): give world a value
    public McdPatternWorld world;
    // TODO(tcs): give simpleBullets a value
    public SimpleBulletPool simpleBullets;
    // TODO(tcs): this is no TinyC#: type object
    public static BulletPool Make(int n, int sn, List<object> args)
    {
        var itsPool = ActorPool<BulletActor>.Make(n, args, () => BulletActor.Make());
        var bulletPool = new BulletPool { pool = itsPool, actor = itsPool.actor };
        Bullet.manager = bulletPool;
        bulletPool.world = new McdPatternWorld { pool = bulletPool };
        bulletPool.simpleBullets = SimpleBulletPool.Make(sn, args);
        bulletPool.simpleBullets.init_1_World((World)args[4]);
        return bulletPool;
    }

    public void addSimpleBullet(float deg, float speed)
    {
        var parent = (BulletImpl)Bullet.now;
        if (parent.rootBullet != null && !(parent.rootBullet.activated))
            return;
        var ba = getInstance();
        if (ba == null)
            return;
        ba.bullet.setParam(parent);
        if (ba.bullet.gotoNextParser())
        {
            ba.set_5__Single_Single_Single_Single(Bullet.createRunner(ba.bullet.getParser()), parent.pos.x, parent.pos.y, deg, speed);
            ba.setMorphSeed();
        }
        else
        {
            var sb = simpleBullets.getInstance();
            if (sb != null)
                sb.set_4_Single_Single_Single_Single(parent.pos.x, parent.pos.y, deg, speed * ba.bullet.getSpeedRank());
        }
    }

    public void addScriptBullet(PatternState state, float deg, float speed)
    {
        var parent = (BulletImpl)Bullet.now;
        if (parent.rootBullet != null && !(parent.rootBullet.activated))
            return;
        var ba = getInstance();
        if (ba == null)
            return;
        ba.bullet.setParam(parent);
        ba.set_5__Single_Single_Single_Single([state], parent.pos.x, parent.pos.y, deg, speed);
    }

    public BulletActor addTopBullet_10(List<ParserParam> parsers, float x, float y, float deg, float speed, float xr, float yr, BulletTarget target, int prevWait, int postWait)
    {
        var ba = getInstance();
        if (ba == null)
            return null;
        ba.bullet.setParamFirst(parsers, xr, yr, target, ba);
        ba.set_5__Single_Single_Single_Single(Bullet.createRunner(ba.bullet.getParser()), x, y, deg, speed);
        ba.setWait(prevWait, postWait);
        ba.setTop();
        return ba;
    }

    public BulletActor getInstance()
    {
        return pool.getInstance();
    }

    public void move_0()
    {
        simpleBullets.move_0();
        pool.move_0();
        cnt++;
    }

    public void draw(List<float> model, List<float> tint, Blend? blend, string key, Mesh target = null)
    {
        simpleBullets.draw(model, tint, blend, $"{key}-draw-1");
    }

    public void drawShadow_0(List<float> model, List<float> tint, Blend? blend, string key)
    {
        blend = GlBlend.SrcAlphaOneMinusSrcAlpha;
        simpleBullets.drawShadow_0(model, tint, blend, $"{key}-drawShadow_0-1");
        blend = GlBlend.SrcAlphaOne;
    }

    public void drawSpectrum(List<float> model, List<float> tint, Blend? blend, string key)
    {
        simpleBullets.drawSpectrum(model, tint, blend, $"{key}-drawSpectrum-1");
    }

    public void clear()
    {
        foreach (var a in actor)
            if (a.exists)
                a.removeForced();
        pool.actorIdx = 0;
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
    public required OdeActorPool<SimpleBullet> pool;
    public required List<SimpleBullet> actor;
    // TODO(tcs): this is no TinyC#: type object
    public static SimpleBulletPool Make(int n, List<object> args)
    {
        var itsPool = OdeActorPool<SimpleBullet>.Make(n, args, () => SimpleBullet.Make());
        return new SimpleBulletPool { pool = itsPool, actor = itsPool.actor };
    }

    public void drawShadow_0(List<float> model, List<float> tint, Blend? blend, string key)
    {
        foreach (var a in actor)
            if (a.exists)
                a.drawShadow_0(model, tint, blend, $"{key}-drawShadow_0-1-{a.meshKey}");
    }

    public void drawSpectrum(List<float> model, List<float> tint, Blend? blend, string key)
    {
        foreach (var a in actor)
            if (a.exists)
                a.drawSpectrum(model, tint, blend, $"{key}-drawSpectrum-1-{a.meshKey}");
    }

    public int collapseIntoParticle()
    {
        int n = 0;
        foreach (var a in actor)
            if (a.exists)
            {
                a.collapseIntoParticle();
                n++;
            }

        return n;
    }

    public void slowdown()
    {
        foreach (var a in actor)
            if (a.exists)
                a.slowdown();
    }

    public SimpleBullet getInstance()
    {
        return pool.getInstance();
    }

    public void move_0()
    {
        pool.move_0();
    }

    public void draw(List<float> model, List<float> tint, Blend? blend, string key, Mesh target = null)
    {
        pool.draw(model, tint, blend, key, target);
    }

    public void clear()
    {
        pool.clear();
    }

    public void init_1_World(World world)
    {
        pool.init_1_World(world);
    }
}
