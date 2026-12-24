// Copyright 2004 Kenta Cho. Some rights reserved.
using Lub;

class BulletActor
{
    public bool exists = false;
    public BulletImpl bullet = new BulletImpl { };
    public float rootRank = 0;
    public const int DISAPPEAR_FRAMES = 45;
    public Vector ppos = new Vector { };
    public float cnt = 0;
    public bool isSimple = false;
    public bool isTop = false;
    public bool isAimTop = false;
    public bool isVisible = false;
    public bool isWait = false;
    public int postWait = 0;
    public float waitCnt = 0;
    public bool isMorphSeed = false;
    public float disapCnt = 0;
    public void setPattern(List<PatternState> runner, float x, float y, float deg, float speed)
    {
        bullet.setPattern(runner, x, y, deg, speed, 0);
        isSimple = false;
        start();
    }

    public void set(float x, float y, float deg, float speed)
    {
        bullet.set(x, y, deg, speed, 0);
        isSimple = true;
        start();
    }

    public void start()
    {
        isAimTop = false;
        isTop = false;
        isWait = false;
        isVisible = true;
        isMorphSeed = false;
        ppos.x = bullet.pos.x;
        ppos.y = bullet.pos.y;
        cnt = 0;
        rootRank = 1;
        bullet.vanished = false;
        disapCnt = 0;
        exists = true;
    }

    public void setInvisible()
    {
        isVisible = false;
    }

    public void setTop()
    {
        isAimTop = true;
        isTop = true;
        setInvisible();
    }

    public void unsetTop()
    {
        isAimTop = false;
        isTop = false;
    }

    public void unsetAimTop()
    {
        isAimTop = false;
    }

    public void setWait(int prvw, int pstw)
    {
        isWait = true;
        waitCnt = prvw;
        postWait = pstw;
    }

    public void setMorphSeed()
    {
        isMorphSeed = true;
    }

    public void rewind()
    {
        bullet.remove();
        bullet.resetParser();
        List<PatternState> runner = Bullet.createRunner(bullet.getParser());
        bullet.setRunner(runner);
    }

    public void removeForced()
    {
        if (!(isSimple))
            bullet.remove();
        exists = false;
    }

    public void startDisappear()
    {
        if ((isVisible) && (disapCnt <= 0))
            disapCnt = 1;
    }

    public void move()
    {
        var tunnel = Game.manager.tunnel;
        var ship = Game.manager.ship;
        Vector tpos = bullet.target.getTargetPos();
        Bullet.target.x = tpos.x;
        Bullet.target.y = tpos.y;
        ppos.x = bullet.pos.x;
        ppos.y = bullet.pos.y;
        if (isAimTop)
        {
            float ox = tpos.x - bullet.pos.x;
            if (ox > Math.PI)
                ox = ox - (Math.PI * 2);
            else if (ox < -Math.PI)
                ox = ox + (Math.PI * 2);
            bullet.deg = (GameMath.atan2(ox, tpos.y - bullet.pos.y) * bullet.xReverse + Math.PI / 2) * bullet.yReverse - Math.PI / 2;
        }

        if ((isWait) && (waitCnt > 0))
        {
            waitCnt -= SimulationTime.Step;
            if (bullet.vanished)
                removeForced();
            return;
        }

        if (!(isSimple))
        {
            bullet.move();
            if (bullet.isEnd())
            {
                if (isTop)
                {
                    rewind();
                    if (isWait)
                    {
                        waitCnt = postWait;
                        return;
                    }
                }
                else if (isMorphSeed)
                {
                    removeForced();
                    return;
                }
            }
        }

        if (bullet.vanished)
        {
            removeForced();
            return;
        }

        float mx = (GameMath.sin(bullet.deg) * bullet.velocity + bullet.acc.x) * bullet.getSpeedRank() * bullet.xReverse;
        float my = (GameMath.cos(bullet.deg) * bullet.velocity - bullet.acc.y) * bullet.getSpeedRank() * bullet.yReverse;
        float d = GameMath.atan2(mx, my);
        float r = 1 - GameMath.fabs(GameMath.sin(d)) * 0.999f;
        r = r * ((ship.speed() * 5));
        bullet.pos.x = bullet.pos.x + (mx * r * SimulationTime.Step);
        bullet.pos.y = bullet.pos.y + (my * r * SimulationTime.Step);
        if (bullet.pos.x >= Math.PI * 2)
            bullet.pos.x = bullet.pos.x - (Math.PI * 2);
        else if (bullet.pos.x < 0)
            bullet.pos.x = bullet.pos.x + (Math.PI * 2);
        if ((isVisible) && (disapCnt <= 0))
        {
            if (ship.checkBulletHit(bullet.pos, ppos))
                removeForced();
            if (((bullet.pos.y < -2) || (((!(bullet.longRange)) && (bullet.pos.y > ship.inSightDepth())))) || (!(tunnel.checkInScreen_2(bullet.pos, ship))))
                startDisappear();
        }

        cnt += SimulationTime.Step;
        if (disapCnt > 0)
        {
            disapCnt += SimulationTime.Step;
            if (disapCnt > DISAPPEAR_FRAMES)
                removeForced();
        }
        else
        {
            if (cnt > 600)
                startDisappear();
        }
    }

    public void checkShotHit(Vector p, Collidable shape, Shot shot)
    {
        var tunnel = Game.manager.tunnel;
        if ((!(isVisible)) || (disapCnt > 0))
            return;
        float ox = GameMath.fabs(bullet.pos.x - p.x);
        float oy = GameMath.fabs(bullet.pos.y - p.y);
        if (ox > Math.PI)
            ox = Math.PI * 2 - ox;
        ox = ox * ((tunnel.getRadius(bullet.pos.y) / SliceState.DEFAULT_RAD));
        ox = ox * (3);
        if (shape.checkCollision(ox, oy, null, 1))
        {
            startDisappear();
            shot.addScore(10, bullet.pos);
        }
    }

    public void draw(List<float> model, List<float>? tint, Blend? blend, GfxCull cull, float lineWidth)
    {
        var tunnel = Game.manager.tunnel;
        if (!(isVisible))
            return;
        float d = (bullet.deg * bullet.xReverse + Math.PI / 2) * bullet.yReverse - Math.PI / 2;
        Vector3 sp = tunnel.getPos_1_Vector(bullet.pos);
        List<float> parent1 = model;
        model = Transform.Translate(model, sp.x, sp.y, sp.z);
        model = Transform.Rotate(model, d * 180 / Math.PI, 0, 1, 0);
        model = Transform.Rotate(model, cnt * 6, 0, 0, 1);
        if (disapCnt <= 0)
        {
            if (bullet.shape is { } shape)
                shape.draw(model, tint, blend, cull, lineWidth);
        }
        else
        {
            float s = 1 - disapCnt / DISAPPEAR_FRAMES;
            model = Transform.Scale(model, s, s, s);
            if (bullet.disapShape is { } shape)
                shape.draw(model, tint, blend, cull, lineWidth);
        }

        model = parent1;
    }
}
