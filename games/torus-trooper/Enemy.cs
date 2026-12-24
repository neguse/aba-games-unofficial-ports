// Copyright 2004 Kenta Cho. Some rights reserved.
using Lub;

class Enemy
{
    public bool exists = false;
    public const float OUT_OF_COURSE_BANK = 1.0f;
    public const float DISAP_DEPTH = -5.0f;
    public static Rand rand = new Rand { };
    public ShipSpec spec = new ShipSpec { };
    public Vector pos = new Vector { };
    public Vector ppos = new Vector { };
    public Vector flipMv = new Vector { };
    public float flipMvCnt = 0;
    public float speed = 0;
    public float d1 = 0;
    public float d2 = 0;
    public float baseBank = 0;
    public float cnt = 0;
    public float bank = 0;
    // 弾幕の元の弾。通り過ぎた敵には無い。
    public BulletActor? topBullet = null;
    public int shield = 0;
    public int firstShield = 0;
    public bool damaged = false;
    public bool highOrder = false;
    public float limitY = 0;
    public List<BulletActor> bitBullet = [];
    public float bitCnt = 0;
    public Vector bitOffset = new Vector { };
    public bool passed = false;
    public static void setRandSeed(int seed)
    {
        rand.setSeed(seed);
    }

    public void set(ShipSpec spec, float x, float y, Rand rand)
    {
        start(spec, x, y, false, spec.createBaseBank(rand));
    }

    // 自機が通り過ぎた敵。baseBank は、その敵のもの。
    public void setPassed(ShipSpec spec, float x, float y, float baseBank)
    {
        start(spec, x, y, true, baseBank);
    }

    void start(ShipSpec spec, float x, float y, bool ps, float baseBank)
    {
        this.spec = spec;
        pos.x = x;
        pos.y = y;
        limitY = pos.y;
        speed = 0;
        {
            d2 = 0;
            d1 = d2;
        }

        cnt = 0;
        bank = 0;
        shield = spec.shield();
        firstShield = shield;
        this.baseBank = baseBank;
        flipMvCnt = 0;
        damaged = false;
        highOrder = true;
        topBullet = null;
        bitBullet.Clear();
        passed = ps;
        exists = true;
    }

    public void move()
    {
        var tunnel = Game.manager.tunnel;
        var bullets = Game.manager.bullets;
        var particles = Game.manager.particles;
        var ship = Game.manager.ship;
        if (!(passed))
        {
            if (highOrder)
            {
                if (pos.y <= ship.relPos().y)
                {
                    ship.rankUp(spec.isBoss());
                    highOrder = false;
                }
            }
            else
            {
                if (pos.y > ship.relPos().y)
                {
                    ship.rankDown();
                    highOrder = true;
                }
            }
        }

        ppos.x = pos.x;
        ppos.y = pos.y;
        if (ship.isBossModeEnd())
        {
            speed = speed + ((0 - speed) * SimulationTime.Blend(0.05f));
            flipMvCnt = 0;
        }
        else if (!(ship.hasCollision()))
        {
            speed = speed + ((1.5f - speed) * SimulationTime.Blend(0.15f));
        }

        if (spec.hasLimitY())
            speed = spec.setSpeed_2(speed, ship.speed());
        else if ((pos.y > 5) && (pos.y < Ship.IN_SIGHT_DEPTH_DEFAULT * 2))
            speed = spec.setSpeed_2(speed, ship.speed());
        else
            speed = spec.setSpeed_1(speed);
        float my = speed - ship.speed();
        if ((passed) && (my > 0))
            my = 0;
        pos.y = pos.y + (my * SimulationTime.Step);
        if (!(passed))
            if (spec.hasLimitY())
                limitY = spec.handleLimitY(pos, limitY);
        Vector range = new Vector { };
        bool steer = false;
        if (spec.getRangeOfMovement(range, pos, tunnel))
        {
            int cdf = Tunnel.checkDegInside(pos.x, range.x, range.y);
            if (cdf != 0)
            {
                steer = true;
                if (cdf == -1)
                    bank = spec.tryToMove(bank, pos.x, range.x);
                else if (cdf == 1)
                    bank = spec.tryToMove(bank, pos.x, range.y);
            }
        }

        if (!(steer))
        {
            if (spec.aimShip())
            {
                float ox = GameMath.fabs(pos.x - ship.pos().x);
                if (ox > Math.PI)
                    ox = Math.PI * 2 - ox;
                if (ox > Math.PI / 3)
                {
                    steer = true;
                    bank = spec.tryToMove(bank, pos.x, ship.pos().x);
                }
            }
        }

        if (!(steer))
        {
            bank = bank + ((baseBank - bank) * SimulationTime.Blend(0.2f));
        }

        bank = bank * SimulationTime.Decay(0.9f);
        pos.x = pos.x + (bank * 0.08f * (SliceState.DEFAULT_RAD / tunnel.getRadius(pos.y)) * SimulationTime.Step);
        if (flipMvCnt > 0)
        {
            flipMvCnt -= SimulationTime.Step;
            pos.x += flipMv.x * SimulationTime.Step;
            pos.y += flipMv.y * SimulationTime.Step;
            flipMv.opMulAssign(SimulationTime.Decay(0.95f));
        }

        if (pos.x < 0)
            pos.x = pos.x + (Math.PI * 2);
        else if (pos.x >= Math.PI * 2)
            pos.x = pos.x - (Math.PI * 2);
        if (((!(passed)) && (flipMvCnt <= 0)) && (!(ship.isBossModeEnd())))
        {
            float ax = GameMath.fabs(pos.x - ship.relPos().x);
            if (ax > Math.PI)
                ax = Math.PI * 2 - ax;
            ax = ax * ((tunnel.getRadius(0) / SliceState.DEFAULT_RAD));
            ax = ax * (3);
            float ay = GameMath.fabs(pos.y - ship.relPos().y);
            if ((ship.hasCollision()) && (spec.shape().checkCollision(ax, ay, ship.shape(), ship.speed())))
            {
                float ox = ppos.x - ship.pos().x;
                if (ox > Math.PI)
                    ox = ox - (Math.PI * 2);
                else if (ox < -Math.PI)
                    ox = ox + (Math.PI * 2);
                float oy = ppos.y;
                float od = GameMath.atan2(ox, oy);
                flipMvCnt = 48;
                flipMv.x = GameMath.sin(od) * ship.speed() * 0.4f;
                flipMv.y = GameMath.cos(od) * ship.speed() * 7;
            }
        }

        Slice sl = tunnel.getSlice(pos.y);
        float co = tunnel.checkInCourse(pos);
        if (co != 0)
        {
            float bm = (-OUT_OF_COURSE_BANK * co - bank) * 0.075f;
            if (bm > 1)
                bm = 1;
            else if (bm < -1)
                bm = -1;
            speed = speed * SimulationTime.Decay(1 - GameMath.fabs(bm));
            bank = bank + (bm * SimulationTime.Step);
            float lo = GameMath.fabs(pos.x - sl.getLeftEdgeDeg());
            if (lo > Math.PI)
                lo = Math.PI * 2 - lo;
            float ro = GameMath.fabs(pos.x - sl.getRightEdgeDeg());
            if (ro > Math.PI)
                ro = Math.PI * 2 - ro;
            if (lo > ro)
                pos.x = sl.getRightEdgeDeg();
            else
                pos.x = sl.getLeftEdgeDeg();
        }

        d1 = d1 + ((sl.d1() - d1) * SimulationTime.Blend(0.1f));
        d2 = d2 + ((sl.d2() - d2) * SimulationTime.Blend(0.1f));
        if ((!(passed)) && (topBullet == null))
        {
            if (spec.barrage() is { } tbb)
                topBullet = tbb.addTopBullet(bullets, ship);
            for (int i = 0; i < spec.bitNum(); i++)
            {
                if (spec.bitBarrage() is { } bbb && bbb.addTopBullet(bullets, ship) is { } ba)
                {
                    ba.unsetAimTop();
                    bitBullet.Add(ba);
                }
            }
        }

        if (topBullet is { } top)
        {
            top.bullet.pos.x = pos.x;
            top.bullet.pos.y = pos.y;
            checkBulletInRange(top);
            float d = 0;
            int i = 0;
            if (bitBullet.Count > 0)
            {
                foreach (var bb in bitBullet)
                {
                    d = spec.getBitOffset(bitOffset, d, i, bitCnt);
                    bb.bullet.pos.x = bitOffset.x + pos.x;
                    bb.bullet.pos.y = bitOffset.y + pos.y;
                    bb.bullet.deg = d;
                    checkBulletInRange(top);
                    i++;
                }
            }
        }

        if ((!(passed)) && (pos.y <= ship.inSightDepth()))
            spec.shape().addParticles(pos, particles);
        if (!(passed))
        {
            if ((((!(spec.hasLimitY())) && (pos.y > Ship.IN_SIGHT_DEPTH_DEFAULT * 5))) || (pos.y < DISAP_DEPTH))
            {
                if ((Ship.replayMode) && (pos.y < DISAP_DEPTH))
                {
                    if (Game.manager.passedEnemies.getInstance() is { } en)
                        en.setPassed(spec, pos.x, pos.y, baseBank);
                }

                remove();
            }
        }
        else
        {
            if (pos.y < -Ship.IN_SIGHT_DEPTH_DEFAULT * 3)
                remove();
        }

        damaged = false;
        bitCnt += SimulationTime.Step;
    }

    public void checkBulletInRange(BulletActor top)
    {
        var tunnel = Game.manager.tunnel;
        var ship = Game.manager.ship;
        if (!(tunnel.checkInScreen_2(pos, ship)))
        {
            top.rootRank = 0;
        }
        else
        {
            if (((pos.dist(ship.relPos()) > 20 + ship.relPos().y * 10 / Ship.RELPOS_MAX_Y) && (pos.y > ship.relPos().y)) && (flipMvCnt <= 0))
            {
                if (spec.noFireDepthLimit())
                    top.rootRank = 1;
                else if (pos.y <= ship.inSightDepth())
                    top.rootRank = 1;
                else
                    top.rootRank = 0;
            }
            else
            {
                top.rootRank = 0;
            }
        }
    }

    public void checkShotHit(Vector p, Collidable shape, Shot shot)
    {
        var tunnel = Game.manager.tunnel;
        var particles = Game.manager.particles;
        float ox = GameMath.fabs(pos.x - p.x);
        float oy = GameMath.fabs(pos.y - p.y);
        if (ox > Math.PI)
            ox = Math.PI * 2 - ox;
        ox = ox * ((tunnel.getRadius(pos.y) / SliceState.DEFAULT_RAD));
        ox = ox * (3);
        if (spec.shape().checkCollision(ox, oy, shape))
        {
            shield = shield - (shot.damage());
            if (shield <= 0)
            {
                destroyed();
            }
            else
            {
                damaged = true;
                for (int i = 0; i < 4; i++)
                {
                    if (particles.getInstance() is { } pt)
                        pt.set(pos, 1, rand.nextSignedFloat(0.1f), rand.nextSignedFloat(1.6f), 0.75f, 1, 0.4f + rand.nextFloat(0.4f), 0.3f);
                    if (particles.getInstance() is { } back)
                        back.set(pos, 1, rand.nextSignedFloat(0.1f) + Math.PI, rand.nextSignedFloat(1.6f), 0.75f, 1, 0.4f + rand.nextFloat(0.4f), 0.3f);
                }

                SoundManager.playSe("hit");
            }

            shot.addScore(spec.score(), pos);
        }
    }

    public void destroyed()
    {
        var particles = Game.manager.particles;
        var ship = Game.manager.ship;
        for (int i = 0; i < 30; i++)
        {
            if (particles.getInstance() is not { } pt)
                break;
            pt.set(pos, 1, rand.nextFloat(Math.PI * 2), rand.nextSignedFloat(1), 0.01f + rand.nextFloat(0.1f), 1, 0.2f + rand.nextFloat(0.8f), 0.4f, 24);
        }

        spec.shape().addFragments(pos, particles);
        ship.rankUp(spec.isBoss());
        if (firstShield == 1)
        {
            SoundManager.playSe("small_dest");
        }
        else if (firstShield < 20)
        {
            SoundManager.playSe("middle_dest");
        }
        else
        {
            SoundManager.playSe("boss_dest");
            ship.setScreenShake(56, 0.064f);
        }

        remove();
    }

    public void remove()
    {
        if (topBullet is { } top)
        {
            top.removeForced();
            topBullet = null;
            if (bitBullet.Count > 0)
            {
                foreach (var bb in bitBullet)
                {
                    bb.removeForced();
                }

                bitBullet.Clear();
            }
        }

        exists = false;
    }

    public void draw(List<float> model, List<float>? tint, Blend? blend, GfxCull cull, float lineWidth)
    {
        var tunnel = Game.manager.tunnel;
        Vector3 sp = tunnel.getPos_1_Vector(pos);
        List<float> parent1 = model;
        model = Transform.Translate(model, sp.x, sp.y, sp.z);
        model = Transform.Rotate(model, (pos.x - bank) * 180 / Math.PI, 0, 0, 1);
        if (sp.z > 200)
        {
            float sz = 1 - (sp.z - 200) * 0.0025f;
            model = Transform.Scale(model, sz, sz, sz);
        }

        model = Transform.Rotate(model, d1 * 180 / Math.PI, 0, 1, 0);
        model = Transform.Rotate(model, d2 * 180 / Math.PI, 1, 0, 0);
        if (!(damaged))
            spec.shape().draw(model, tint, blend, cull, lineWidth);
        else
            spec.damagedShape().draw(model, tint, blend, cull, lineWidth);
        model = parent1;
        if (bitBullet.Count > 0)
        {
            foreach (var bb in bitBullet)
            {
                sp = tunnel.getPos_1_Vector(bb.bullet.pos);
                List<float> parent2 = model;
                model = Transform.Translate(model, sp.x, sp.y, sp.z);
                model = Transform.Rotate(model, bitCnt * 7, 0, 1, 0);
                model = Transform.Rotate(model, pos.x * 180 / Math.PI, 0, 0, 1);
                ShipSpec.bitShape().draw(model, tint, blend, cull, lineWidth);
                model = parent2;
            }
        }
    }
}

class EnemyPool
{
    public ActorPool<Enemy> pool = new ActorPool<Enemy> { };

    public void init(int n) { pool.fill(n, () => new Enemy { }); }
    public Enemy? getInstance() { return pool.getInstance(a => a.exists) is { } i ? pool.actor[i] : null; }
    public void move() { foreach (var e in pool.actor) if (e.exists) e.move(); }
    public void draw(List<float> model, List<float>? tint, Blend? blend, GfxCull cull, float lineWidth) { foreach (var e in pool.actor) if (e.exists) e.draw(model, tint, blend, cull, lineWidth); }

    public void checkShotHit(Vector pos, Collidable shape, Shot shot)
    {
        foreach (var e in pool.actor)
            if (e.exists)
                e.checkShotHit(pos, shape, shot);
    }

    public int getNum()
    {
        int num = 0;
        foreach (var e in pool.actor)
            if (e.exists)
                num++;
        return num;
    }

    public void clear()
    {
        foreach (var e in pool.actor)
            if (e.exists)
                e.remove();
        pool.reset();
    }
}
