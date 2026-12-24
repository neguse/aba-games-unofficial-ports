// Copyright 2003 Kenta Cho. All rights reserved.
using Lub;

class Enemy
{
    public required string meshKey;
    public bool isExist = false;
    public static Enemy Make() =>
        new Enemy { meshKey = ActorMesh.nextKey(), posHst = Vector.zeros(POSITION_HISTORY_LENGTH) };
    public static List<Mesh> meshes = [];
    public Rand rand = new Rand { };
    public Vector pos = new Vector { };
    public Vector ppos = new Vector { };
    public int type = 0;
    public float size = 0;
    public float speed = 0;
    public float deg = 0;
    public int cnt = 0;
    public float turnDist = 0;
    public bool hitWall = false;
    public int hitWallType = 0;
    public int chaseType = 0;
    public Vector vel = new Vector { };
    public Vector blowedVel = new Vector { };
    public float armDeg = 0;
    public float armDegMv = 0;
    public const int POSITION_HISTORY_LENGTH = 180;
    public required List<Vector> posHst;
    public List<float> degHst = Lists.Repeat(0.0f, POSITION_HISTORY_LENGTH);
    public int posHstIdx = 0;
    public const int APPEAR_CNT = 60;
    public const int DESTROYED_CNT = 120;
    public void set(int type, float size, float speed)
    {
        this.type = type;
        this.size = size;
        this.speed = speed;
        reset();
    }

    public void reset()
    {
        var ship = Game.manager.ship;
        var field = Game.manager.field;
        for (int i = 0; i < 8; i++)
        {
            pos.x = rand.nextFloat((field.size.x - size) * 2) - field.size.x + size;
            pos.y = rand.nextFloat((field.size.y - size) * 2) - field.size.y + size;
            if (pos.dist(ship.pos) > 8)
                break;
            if (i == 7)
            {
                pos.x = 0;
                pos.y = 0;
            }
        }

        ppos.x = pos.x;
        ppos.y = pos.y;
        blowedVel.y = 0;
        blowedVel.x = blowedVel.y;

        cnt = 0;
        turnDist = 0;
        isExist = true;
        switch (type)
        {
            case 0:
                deg = Math.PI / 2 * rand.nextInt(4);
                break;
            case 1:
                deg = Math.PI / 4 * rand.nextInt(8);
                break;
            case 2:
                chaseType = 0;
                deg = Math.PI / 2 * rand.nextInt(4);
                break;
            case 3:
                vel.y = 0;
                vel.x = vel.y;

                deg = rand.nextFloat(Math.PI * 2);
                break;
            case 4:
                deg = rand.nextFloat(Math.PI * 2);
                vel.x = Math.Sin(deg) * speed;
                vel.y = Math.Cos(deg) * speed;
                armDeg = rand.nextFloat(Math.PI * 2);
                if (rand.nextInt(2) == 0)
                    armDegMv = rand.nextFloat(0.01f) + 0.02f;
                else
                    armDegMv = -rand.nextFloat(0.01f) - 0.02f;
                break;
            case 5:
                posHstIdx = POSITION_HISTORY_LENGTH;
                deg = Math.PI / 2 * rand.nextInt(4);
                for (int i = 0; i < POSITION_HISTORY_LENGTH; i++)
                {
                    posHst[i].x = pos.x;
                    posHst[i].y = pos.y;
                    degHst[i] = deg;
                }

                break;
            default:
                break;
        }
    }

    public List<List<float>> enemyColor = [
        [0.9f, 0.2f, 0.2f],
        [0.7f, 0.3f, 0.6f],
        [0.6f, 0.7f, 0.2f],
        [0.8f, 0.2f, 0.4f],
        [0.5f, 0.7f, 0.3f],
        [0.6f, 0.3f, 0.8f],
    ];
    public void hitShip()
    {
        var ship = Game.manager.ship;
        var manager = Game.manager;
        if (ship.invincible)
        {
            manager.playSe(6);
            for (int i = 0; i < 60; i++)
            {
                manager.addParticle(pos, rand.nextFloat(Math.PI * 2), size, rand.nextFloat(0.5f), enemyColor[type][0], enemyColor[type][1], enemyColor[type][2]);
            }

            ship.destroyEnemy();
            reset();
            cnt = -DESTROYED_CNT;
        }
        else if (!ship.restart)
        {
            for (int i = 0; i < 100; i++)
            {
                manager.addParticle(pos, rand.nextFloat(Math.PI * 2), size, rand.nextFloat(1), 0.3f, 1, 0.2f);
            }

            ship.miss();
            manager.restartStage();
        }
    }

    public void moveType0()
    {
        var ship = Game.manager.ship;
        var manager = Game.manager;
        turnDist = turnDist - (speed);
        if (hitWall)
        {
            turnDist = (rand.nextInt(60) + 60) * 0.2f;
            if (deg < Math.PI / 4 * 1 || (deg > Math.PI / 4 * 3 && deg < Math.PI / 4 * 5))
            {
                if (ship.pos.x < pos.x)
                    deg = Math.PI / 4 * 6;
                else
                    deg = Math.PI / 4 * 2;
            }
            else
            {
                if (ship.pos.y < pos.y)
                    deg = Math.PI / 4 * 4;
                else
                    deg = Math.PI / 4 * 0;
            }
        }

        if (cnt < APPEAR_CNT)
            return;
        if (turnDist <= 0)
        {
            turnDist = (rand.nextInt(90) + 60) * 0.2f;
            float od = Math.Atan2(ship.pos.x - pos.x, ship.pos.y - pos.y);
            if (od < -Math.PI / 4 * 3)
                deg = Math.PI / 4 * 4;
            else if (od < -Math.PI / 4 * 1)
                deg = Math.PI / 4 * 6;
            else if (od < Math.PI / 4 * 1)
                deg = Math.PI / 4 * 0;
            else
                deg = Math.PI / 4 * 2;
        }

        if (rand.nextInt(9) == 0)
        {
            manager.addParticle(pos, deg + Math.PI + Math.PI / 7 + rand.nextFloat(0.2f) - 0.1f, size, speed * 2, 0.9f, 0.3f, 0.3f);
        }

        if (rand.nextInt(9) == 0)
        {
            manager.addParticle(pos, deg + Math.PI - Math.PI / 7 + rand.nextFloat(0.2f) - 0.1f, size, speed * 2, 0.9f, 0.3f, 0.3f);
        }

        if (ship.checkHit(pos.x, pos.y - size * 0.8f, pos.x, pos.y + size * 0.8f) || ship.checkHit(pos.x - size * 0.8f, pos.y, pos.x + size * 0.8f, pos.y))
        {
            hitShip();
        }
    }

    public void moveType1()
    {
        var ship = Game.manager.ship;
        var manager = Game.manager;
        turnDist = turnDist - (speed);
        if (hitWall)
        {
            deg = deg + (Math.PI);
            if (deg >= Math.PI * 2)
                deg = deg - (Math.PI * 2);
        }

        if (cnt < APPEAR_CNT)
            return;
        if (!hitWall && turnDist <= 0)
        {
            turnDist = (rand.nextInt(40) + 8) * 0.2f;
            float od = Math.Atan2(ship.pos.x - pos.x, ship.pos.y - pos.y);
            if (od < 0)
                od = od + (Math.PI * 2);
            od = od - (deg);
            if (od > -Math.PI / 8 && od < Math.PI / 8)
            {
            }
            else if (od < -Math.PI / 8 * 15 || od > Math.PI / 8 * 15)
            {
            }
            else if ((od > -Math.PI && od < 0) || od > Math.PI)
            {
                deg = deg - (Math.PI / 4);
                if (deg < 0)
                    deg = deg + (Math.PI * 2);
            }
            else
            {
                deg = deg + (Math.PI / 4);
                if (deg >= Math.PI * 2)
                    deg = deg - (Math.PI * 2);
            }
        }

        if (rand.nextInt(4) == 0)
        {
            manager.addParticle(pos, deg + Math.PI + rand.nextFloat(0.2f) - 0.1f, size, speed * 2.5f, 0.8f, 0.4f, 0.5f);
        }

        if (ship.checkHit(pos.x, pos.y - size * 0.8f, pos.x, pos.y + size * 0.8f) || ship.checkHit(pos.x - size * 0.8f, pos.y, pos.x + size * 0.8f, pos.y))
        {
            hitShip();
        }
    }

    public void moveType2()
    {
        var ship = Game.manager.ship;
        var manager = Game.manager;
        if (hitWall)
        {
            if ((hitWallType & 1) == 1)
            {
                float od = Math.Atan2(ship.pos.x - pos.x, ship.pos.y - pos.y);
                if (od > -Math.PI / 2 && od <= Math.PI / 2)
                {
                    if (chaseType > 0)
                        deg = 0;
                    else
                        deg = Math.PI / 2 * 2;
                    chaseType++;
                }
                else
                {
                    if (chaseType > 0)
                        deg = Math.PI / 2 * 2;
                    else
                        deg = 0;
                    chaseType++;
                }
            }

            if ((hitWallType & 2) == 2)
            {
                float od = Math.Atan2(ship.pos.x - pos.x, ship.pos.y - pos.y);
                if (od < 0)
                {
                    if (chaseType > 0)
                        deg = Math.PI / 2 * 3;
                    else
                        deg = Math.PI / 2;
                    chaseType++;
                }
                else
                {
                    if (chaseType > 0)
                        deg = Math.PI / 2;
                    else
                        deg = Math.PI / 2 * 3;
                    chaseType++;
                }
            }
        }
        else if (chaseType > 1)
        {
            if (deg < 0.1f)
            {
                if (ship.pos.y <= pos.y)
                {
                    if (ship.pos.x < pos.x)
                        deg = Math.PI / 2 * 3;
                    else
                        deg = Math.PI / 2;
                    chaseType = 0;
                }
            }
            else if (deg > Math.PI / 2 - 0.1f && deg < Math.PI / 2 + 0.1f)
            {
                if (ship.pos.x <= pos.x)
                {
                    if (ship.pos.y < pos.y)
                        deg = Math.PI / 2 * 2;
                    else
                        deg = 0;
                    chaseType = 0;
                }
            }
            else if (deg > Math.PI / 2 * 2 - 0.1f && deg < Math.PI / 2 * 2 + 0.1f)
            {
                if (ship.pos.y >= pos.y)
                {
                    if (ship.pos.x < pos.x)
                        deg = Math.PI / 2 * 3;
                    else
                        deg = Math.PI / 2;
                    chaseType = 0;
                }
            }
            else if (deg > Math.PI / 2 * 3 - 0.1f && deg < Math.PI / 2 * 3 + 0.1f)
            {
                if (ship.pos.x >= pos.x)
                {
                    if (ship.pos.y < pos.y)
                        deg = Math.PI / 2 * 2;
                    else
                        deg = 0;
                    chaseType = 0;
                }
            }
        }

        if (cnt < APPEAR_CNT)
            return;
        if (rand.nextInt(9) == 0)
        {
            manager.addParticle(pos, deg + Math.PI + Math.PI / 12 + rand.nextFloat(0.2f) - 0.1f, size, speed * 2, 0.3f, 0.9f, 0.3f);
        }

        if (rand.nextInt(9) == 0)
        {
            manager.addParticle(pos, deg + Math.PI - Math.PI / 12 + rand.nextFloat(0.2f) - 0.1f, size, speed * 2, 0.3f, 0.9f, 0.3f);
        }

        if (ship.checkHit(pos.x, pos.y - size * 0.8f, pos.x, pos.y + size * 0.8f) || ship.checkHit(pos.x - size * 0.8f, pos.y, pos.x + size * 0.8f, pos.y))
        {
            hitShip();
        }
    }

    public void moveType3()
    {
        var ship = Game.manager.ship;
        var manager = Game.manager;
        if (hitWall)
        {
            if ((hitWallType & 1) == 1)
            {
                vel.x = vel.x * (-0.8f);
            }

            if ((hitWallType & 2) == 2)
            {
                vel.y = vel.y * (-0.8f);
            }
        }
        else
        {
            if (ship.pos.x < pos.x)
            {
                vel.x = vel.x - (0.01f);
            }
            else
            {
                vel.x = vel.x + (0.01f);
            }

            if (ship.pos.y < pos.y)
            {
                vel.y = vel.y - (0.01f);
            }
            else
            {
                vel.y = vel.y + (0.01f);
            }
        }

        vel.mul(0.99f);
        deg = deg + (0.1f);
        if (cnt < APPEAR_CNT)
            return;
        if (rand.nextInt(4) == 0)
        {
            manager.addParticle(pos, rand.nextFloat(Math.PI * 2), size, speed, 0.9f, 0.3f, 0.6f);
        }

        if (ship.checkHit(pos.x, pos.y - size * 0.8f, pos.x, pos.y + size * 0.8f) || ship.checkHit(pos.x - size * 0.8f, pos.y, pos.x + size * 0.8f, pos.y))
        {
            hitShip();
        }
    }

    public void moveType4()
    {
        var ship = Game.manager.ship;
        var field = Game.manager.field;
        var manager = Game.manager;
        float width = size * Math.Sin(armDeg);
        float height = size * Math.Cos(armDeg);
        if (width < 0)
            width = width * (-1);
        if (height < 0)
            height = height * (-1);
        if (pos.x < -field.size.x + width && vel.x < 0)
        {
            vel.x = vel.x * (-1);
            pos.x = ppos.x;
            pos.y = ppos.y;
        }
        else if (pos.x > field.size.x - width && vel.x > 0)
        {
            vel.x = vel.x * (-1);
            pos.x = ppos.x;
            pos.y = ppos.y;
        }

        if (pos.y < -field.size.y + height && vel.y < 0)
        {
            vel.y = vel.y * (-1);
            pos.x = ppos.x;
            pos.y = ppos.y;
        }
        else if (pos.y > field.size.y - height && vel.y > 0)
        {
            vel.y = vel.y * (-1);
            pos.x = ppos.x;
            pos.y = ppos.y;
        }

        armDeg = armDeg + (armDegMv);
        if (cnt < APPEAR_CNT)
            return;
        if (rand.nextInt(7) == 0)
        {
            manager.addParticle(pos, armDeg + rand.nextFloat(0.2f) - 0.1f, 1, speed * 2, 0.5f, 0.9f, 0.3f);
        }

        if (rand.nextInt(7) == 0)
        {
            manager.addParticle(pos, armDeg + Math.PI + rand.nextFloat(0.2f) - 0.1f, 1, speed * 2, 0.5f, 0.9f, 0.3f);
        }

        float ax = size * Math.Sin(armDeg) * 0.9f;
        float ay = size * Math.Cos(armDeg) * 0.9f;
        if (ship.checkHit(pos.x - ax, pos.y - ay, pos.x + ax, pos.y + ay))
        {
            hitShip();
        }
    }

    public void moveType5()
    {
        var ship = Game.manager.ship;
        var manager = Game.manager;
        turnDist = turnDist - (speed);
        if (hitWall)
        {
            deg = deg + (Math.PI);
            if (deg >= Math.PI * 2)
                deg = deg - (Math.PI * 2);
        }

        if (cnt < APPEAR_CNT)
            return;
        if (!hitWall && turnDist <= 0)
        {
            turnDist = (rand.nextInt(24) + 16) * 0.2f;
            float od = Math.Atan2(ship.pos.x - pos.x, ship.pos.y - pos.y);
            if (od < 0)
                od = od + (Math.PI * 2);
            od = od - (deg);
            if (od > -Math.PI / 8 && od < Math.PI / 8)
            {
            }
            else if (od < -Math.PI / 8 * 15 || od > Math.PI / 8 * 15)
            {
            }
            else if ((od > -Math.PI && od < 0) || od > Math.PI)
            {
                deg = deg - (Math.PI / 2);
                if (deg < 0)
                    deg = deg + (Math.PI * 2);
            }
            else
            {
                deg = deg + (Math.PI / 2);
                if (deg >= Math.PI * 2)
                    deg = deg - (Math.PI * 2);
            }
        }

        if (rand.nextInt(4) == 0)
        {
            manager.addParticle(pos, deg + Math.PI + rand.nextFloat(0.2f) - 0.1f, 0, speed * 5, 0.5f, 0.3f, 0.9f);
        }

        int hi = posHstIdx;
        for (int i = 0; i < 5; i++)
        {
            float cx = posHst[hi].x;
            float cy = posHst[hi].y;
            float cd = degHst[hi];
            float ax = size * Math.Sin(cd);
            float ay = size * Math.Cos(cd);
            if (ship.checkHit(cx - ax, cy - ay, cx + ax, cy + ay))
            {
                hitShip();
            }

            hi = GameMath.integer(hi + (size * 2 / speed));
            if (hi >= POSITION_HISTORY_LENGTH)
                hi = hi - (POSITION_HISTORY_LENGTH);
        }
    }

    public void move()
    {
        var ship = Game.manager.ship;
        var field = Game.manager.field;
        cnt++;
        if (cnt < 0)
            return;
        ppos.x = pos.x;
        ppos.y = pos.y;
        switch (type)
        {
            case 3 or 4:
                pos.x = pos.x + (vel.x * speed);
                pos.y = pos.y + (vel.y * speed);
                break;
            default:
                pos.x = pos.x + (Math.Sin(deg) * speed);
                pos.y = pos.y + (Math.Cos(deg) * speed);
                break;
        }

        if (type < 4)
        {
            ship.addBlowedForce(pos, blowedVel, size);
            pos.x = pos.x + (blowedVel.x);
            pos.y = pos.y + (blowedVel.y);
            blowedVel.mul(0.94f);
        }

        if (type == 5)
        {
            posHstIdx--;
            if (posHstIdx < 0)
                posHstIdx = POSITION_HISTORY_LENGTH - 1;
            posHst[posHstIdx].x = pos.x;
            posHst[posHstIdx].y = pos.y;
            degHst[posHstIdx] = deg;
        }

        hitWallType = 0;
        if (pos.x < -field.size.x + size || pos.x > field.size.x - size)
        {
            hitWall = true;
            hitWallType = hitWallType | (1);
        }

        if (pos.y < -field.size.y + size || pos.y > field.size.y - size)
        {
            hitWall = true;
            hitWallType = hitWallType | (2);
        }

        if (hitWall)
        {
            if (type < 4)
            {
                blowedVel.mul(-0.7f);
            }

            if (type != 4)
            {
                pos.x = ppos.x;
                pos.y = ppos.y;
            }
        }

        switch (type)
        {
            case 0:
                moveType0();
                break;
            case 1:
                moveType1();
                break;
            case 2:
                moveType2();
                break;
            case 3:
                moveType3();
                break;
            case 4:
                moveType4();
                break;
            case 5:
                moveType5();
                break;
            default:
                break;
        }

        hitWall = false;
    }

    public void drawType0(List<float> model, List<float>? tint, Blend? blend)
    {
        float sz = 0;
        if (cnt < 0)
            return;
        else if (cnt < APPEAR_CNT)
            sz = size * cnt / APPEAR_CNT;
        else
            sz = size;
        List<float> parent1 = model;
        model = Transform.Translate(model, pos.x, pos.y, 0.5f);
        model = Transform.Rotate(model, -deg * 180 / Math.PI, 0, 0, 1);
        model = Transform.Scale(model, sz, sz, sz);
        { Mesh shape2 = meshes[type * 3]; if (shape2.count() > 0) Gfx.Draw(Game.shader, shape2.count(), shape2.Bindings(model, tint, 1, 0, null, 640, 480),
            new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = blend }); }
        { Mesh shape3 = meshes[type * 3 + 1]; if (shape3.count() > 0) Gfx.Draw(Game.shader, shape3.count(), shape3.Bindings(model, tint, 1, 0, null, 640, 480),
            new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = blend }); }
        model = Transform.Translate(model, 0, 0, -0.5f);
        model = Transform.Scale(model, 1, 1, -1);
        { Mesh shape4 = meshes[type * 3 + 2]; if (shape4.count() > 0) Gfx.Draw(Game.shader, shape4.count(), shape4.Bindings(model, tint, 1, 0, null, 640, 480),
            new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = blend }); }
        model = parent1;
    }

    public void drawType4(List<float> model, List<float>? tint, Blend? blend)
    {
        if (cnt < 0)
            return;
        List<float> parent1 = model;
        model = Transform.Translate(model, pos.x, pos.y, 0.5f);
        { Mesh shape2 = meshes[type * 3]; if (shape2.count() > 0) Gfx.Draw(Game.shader, shape2.count(), shape2.Bindings(model, tint, 1, 0, null, 640, 480),
            new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = blend }); }
        { Mesh shape3 = meshes[type * 3 + 1]; if (shape3.count() > 0) Gfx.Draw(Game.shader, shape3.count(), shape3.Bindings(model, tint, 1, 0, null, 640, 480),
            new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = blend }); }
        model = Transform.Translate(model, 0, 0, -0.5f);
        model = Transform.Scale(model, 1, 1, -1);
        { Mesh shape4 = meshes[type * 3 + 2]; if (shape4.count() > 0) Gfx.Draw(Game.shader, shape4.count(), shape4.Bindings(model, tint, 1, 0, null, 640, 480),
            new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = blend }); }
        model = parent1;
    }

    public void drawArm(List<float> model, List<float>? tint, Blend? blend)
    {
        float sz = 0;
        if (cnt < 0)
            return;
        else if (cnt < APPEAR_CNT)
            sz = size * cnt / APPEAR_CNT;
        else
            sz = size;
        List<float> parent1 = model;
        model = Transform.Translate(model, pos.x, pos.y, 0.5f);
        model = Transform.Rotate(model, -armDeg * 180 / Math.PI, 0, 0, 1);
        var part2 = new Mesh { key = $"Enemy-drawArm-2-{meshKey}" };
        tint = [0.7f, 0.9f, 0.3f, 0.3f];
        part2.Vertex(0, 0, 0.5f, tint);
        tint = [0.7f, 0.9f, 0.3f, 0.9f];
        part2.Vertex(-0.5f, 0, 0.5f, tint);
        part2.Vertex(0, sz, 0.5f, tint);
        part2.Vertex(0.5f, 0, 0.5f, tint);
        part2.Vertex(0, -sz, 0.5f, tint);
        part2.Fan(0, part2.vertexCount());
        if (part2.count() > 0) Gfx.Draw(Game.shader, part2.count(), part2.Bindings(model, tint, 1, 0, null, 640, 480),
            new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = blend });
        model = Transform.Translate(model, 0, 0, -0.5f);
        model = Transform.Scale(model, 1, 1, -1);
        var part3 = new Mesh { key = $"Enemy-drawArm-3-{meshKey}" };
        tint = [0.7f, 0.9f, 0.3f, 0.1f];
        part3.Vertex(0, 0, 0.5f, tint);
        tint = [0.7f, 0.9f, 0.3f, 0.5f];
        part3.Vertex(-0.5f, 0, 0.5f, tint);
        part3.Vertex(0, sz, 0.5f, tint);
        part3.Vertex(0.5f, 0, 0.5f, tint);
        part3.Vertex(0, -sz, 0.5f, tint);
        part3.Fan(0, part3.vertexCount());
        if (part3.count() > 0) Gfx.Draw(Game.shader, part3.count(), part3.Bindings(model, tint, 1, 0, null, 640, 480),
            new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = blend });
        model = parent1;
    }

    public void drawType5(List<float> model, List<float>? tint, Blend? blend)
    {
        float sz = 0;
        if (cnt < 0)
            return;
        else if (cnt < APPEAR_CNT)
            sz = size * cnt / APPEAR_CNT;
        else
            sz = size;
        int hi = posHstIdx;
        for (int i = 0; i < 5; i++)
        {
            List<float> parent1 = model;
            model = Transform.Translate(model, posHst[hi].x, posHst[hi].y, 0.5f);
            model = Transform.Rotate(model, -degHst[hi] * 180 / Math.PI, 0, 0, 1);
            model = Transform.Scale(model, sz, sz, sz);
            { Mesh shape2 = meshes[5 * 3]; if (shape2.count() > 0) Gfx.Draw(Game.shader, shape2.count(), shape2.Bindings(model, tint, 1, 0, null, 640, 480),
                new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = blend }); }
            { Mesh shape3 = meshes[5 * 3 + 1]; if (shape3.count() > 0) Gfx.Draw(Game.shader, shape3.count(), shape3.Bindings(model, tint, 1, 0, null, 640, 480),
                new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = blend }); }
            model = Transform.Translate(model, 0, 0, -0.5f);
            model = Transform.Scale(model, 1, 1, -1);
            { Mesh shape4 = meshes[5 * 3 + 2]; if (shape4.count() > 0) Gfx.Draw(Game.shader, shape4.count(), shape4.Bindings(model, tint, 1, 0, null, 640, 480),
                new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = blend }); }
            model = parent1;
            hi = GameMath.integer(hi + (size * 2 / speed));
            if (hi >= POSITION_HISTORY_LENGTH)
                hi = hi - (POSITION_HISTORY_LENGTH);
        }
    }

    public void draw(List<float> model, List<float>? tint, Blend? blend)
    {
        switch (type)
        {
            case 4:
                drawType4(model, tint, blend);
                drawArm(model, tint, blend);
                break;
            case 5:
                drawType5(model, tint, blend);
                break;
            default:
                drawType0(model, tint, blend);
                break;
        }
    }

    public void drawType0Luminous(List<float> model, List<float>? tint, Blend? blend)
    {
        List<float> parent1 = model;
        model = Transform.Translate(model, pos.x, pos.y, 0.5f);
        model = Transform.Rotate(model, -deg * 180 / Math.PI, 0, 0, 1);
        model = Transform.Scale(model, size, size, size);
        { Mesh shape2 = meshes[type * 3 + 1]; if (shape2.count() > 0) Gfx.Draw(Game.shader, shape2.count(), shape2.Bindings(model, tint, 1, 0, null, 128, 128),
            new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = blend }); }
        model = parent1;
    }

    public void drawType4Luminous(List<float> model, List<float>? tint, Blend? blend)
    {
        List<float> parent1 = model;
        model = Transform.Translate(model, pos.x, pos.y, 0.5f);
        { Mesh shape2 = meshes[type * 3 + 1]; if (shape2.count() > 0) Gfx.Draw(Game.shader, shape2.count(), shape2.Bindings(model, tint, 1, 0, null, 128, 128),
            new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = blend }); }
        model = parent1;
    }

    public void drawArmLuminous(List<float> model, List<float>? tint, Blend? blend)
    {
        List<float> parent1 = model;
        model = Transform.Translate(model, pos.x, pos.y, 0.5f);
        model = Transform.Rotate(model, -armDeg * 180 / Math.PI, 0, 0, 1);
        var part2 = new Mesh { key = $"Enemy-drawArmLuminous-2-{meshKey}" };
        tint = [0.5f, 0.9f, 0.3f, 0.9f];
        part2.Vertex(-0.5f, 0, 0.5f, tint);
        part2.Vertex(0, size, 0.5f, tint);
        part2.Vertex(0.5f, 0, 0.5f, tint);
        part2.Vertex(0, -size, 0.5f, tint);
        part2.Vertex(-0.5f, 0, 0.5f, tint);
        part2.LineStrip(0, part2.vertexCount());
        if (part2.count() > 0) Gfx.Draw(Game.shader, part2.count(), part2.Bindings(model, tint, 1, 0, null, 128, 128),
            new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = blend });
        model = parent1;
    }

    public void drawType5Luminous(List<float> model, List<float>? tint, Blend? blend)
    {
    }

    public void drawLuminous(List<float> model, List<float>? tint, Blend? blend)
    {
        if (cnt < APPEAR_CNT)
            return;
        switch (type)
        {
            case 4:
                drawType4Luminous(model, tint, blend);
                drawArmLuminous(model, tint, blend);
                break;
            case 5:
                drawType5Luminous(model, tint, blend);
                break;
            default:
                drawType0Luminous(model, tint, blend);
                break;
        }
    }

    public static void createMeshes()
    {
        var model = Transform.Identity();
        var mesh = new Mesh { key = "Enemy-0" };
        meshes.Add(mesh);
        appendEnemyType0(mesh, model, 1);

        mesh = new Mesh { key = "Enemy-1" };
        meshes.Add(mesh);
        appendEnemyType0Line(mesh, model, 1);

        mesh = new Mesh { key = "Enemy-2" };
        meshes.Add(mesh);
        appendEnemyType0(mesh, model, 0.6f);

        mesh = new Mesh { key = "Enemy-3" };
        meshes.Add(mesh);
        appendEnemyType1(mesh, model, 1);

        mesh = new Mesh { key = "Enemy-4" };
        meshes.Add(mesh);
        appendEnemyType1Line(mesh, model, 1);

        mesh = new Mesh { key = "Enemy-5" };
        meshes.Add(mesh);
        appendEnemyType1(mesh, model, 0.6f);

        mesh = new Mesh { key = "Enemy-6" };
        meshes.Add(mesh);
        appendEnemyType2(mesh, model, 1);

        mesh = new Mesh { key = "Enemy-7" };
        meshes.Add(mesh);
        appendEnemyType2Line(mesh, model, 1);

        mesh = new Mesh { key = "Enemy-8" };
        meshes.Add(mesh);
        appendEnemyType2(mesh, model, 0.6f);

        mesh = new Mesh { key = "Enemy-9" };
        meshes.Add(mesh);
        appendEnemyType3(mesh, model, 1);

        mesh = new Mesh { key = "Enemy-10" };
        meshes.Add(mesh);
        appendEnemyType3Line(mesh, model, 1);

        mesh = new Mesh { key = "Enemy-11" };
        meshes.Add(mesh);
        appendEnemyType3(mesh, model, 0.6f);

        mesh = new Mesh { key = "Enemy-12" };
        meshes.Add(mesh);
        appendEnemyType4(mesh, model, 1);

        mesh = new Mesh { key = "Enemy-13" };
        meshes.Add(mesh);
        appendEnemyType4Line(mesh, model, 1);

        mesh = new Mesh { key = "Enemy-14" };
        meshes.Add(mesh);
        appendEnemyType4(mesh, model, 0.6f);

        mesh = new Mesh { key = "Enemy-15" };
        meshes.Add(mesh);
        appendEnemyType5(mesh, model, 1);

        mesh = new Mesh { key = "Enemy-16" };
        meshes.Add(mesh);
        appendEnemyType5Line(mesh, model, 1);

        mesh = new Mesh { key = "Enemy-17" };
        meshes.Add(mesh);
        appendEnemyType5(mesh, model, 0.6f);
    }

    public static void deleteMeshes() { meshes.Clear(); }

    public static void appendEnemyType0(Mesh mesh, List<float> model, float alpha)
    {
        int part1 = mesh.vertexCount();
        List<float> tint = [0.9f, 0.7f, 0.4f, 0.9f * alpha];
        mesh.Vertex(0.8f, 1, 0.2f, tint, model);
        tint = [1, 0.2f, 0.4f, 0.9f * alpha];
        mesh.Vertex(1, -1, 0, tint, model);
        mesh.Vertex(0.7f, -0.8f, 0.8f, tint, model);
        mesh.Vertex(0, 1, 0.2f, tint, model);
        mesh.Fan(part1, mesh.vertexCount() - part1);
        int part2 = mesh.vertexCount();
        tint = [0.9f, 0.7f, 0.4f, 0.9f * alpha];
        mesh.Vertex(-0.8f, 1, 0.2f, tint, model);
        tint = [1, 0.2f, 0.4f, 0.9f * alpha];
        mesh.Vertex(-1, -1, 0, tint, model);
        mesh.Vertex(-0.7f, -0.8f, 0.8f, tint, model);
        mesh.Vertex(0, 1, 0.2f, tint, model);
        mesh.Fan(part2, mesh.vertexCount() - part2);
    }

    public static void appendEnemyType0Line(Mesh mesh, List<float> model, float alpha)
    {
        int part1 = mesh.vertexCount();
        List<float> tint = [0.9f, 0.2f, 0.2f, 1 * alpha];
        mesh.Vertex(0.7f, -0.8f, 0.8f, tint, model);
        mesh.Vertex(0.8f, 1, 0.2f, tint, model);
        mesh.Vertex(-0.8f, 1, 0.2f, tint, model);
        mesh.Vertex(-0.7f, -0.8f, 0.8f, tint, model);
        mesh.LineStrip(part1, mesh.vertexCount() - part1);
    }

    public static void appendEnemyType1(Mesh mesh, List<float> model, float alpha)
    {
        int part1 = mesh.vertexCount();
        List<float> tint = [0.7f, 0.3f, 0.6f, 1.0f * alpha];
        mesh.Vertex(0, 1, 0.5f, tint, model);
        tint = [0.5f, 0.2f, 0.7f, 0.8f * alpha];
        mesh.Vertex(-0.5f, -1, 0.2f, tint, model);
        mesh.Vertex(-0.8f, -0.6f, 0.6f, tint, model);
        mesh.Vertex(0, -0.3f, 1, tint, model);
        mesh.Vertex(0.8f, -0.6f, 0.6f, tint, model);
        mesh.Vertex(0.5f, -1, 0.2f, tint, model);
        mesh.Fan(part1, mesh.vertexCount() - part1);
    }

    public static void appendEnemyType1Line(Mesh mesh, List<float> model, float alpha)
    {
        int part1 = mesh.vertexCount();
        List<float> tint = [0.4f, 0.2f, 0.7f, 1.0f * alpha];
        mesh.Vertex(-0.5f, -1, 0.2f, tint, model);
        mesh.Vertex(-0.8f, -0.6f, 0.6f, tint, model);
        mesh.Vertex(0, -0.3f, 1, tint, model);
        mesh.Vertex(0.8f, -0.6f, 0.6f, tint, model);
        mesh.Vertex(0.5f, -1, 0.2f, tint, model);
        mesh.LineStrip(part1, mesh.vertexCount() - part1);
    }

    public static void appendEnemyType2(Mesh mesh, List<float> model, float alpha)
    {
        int part1 = mesh.vertexCount();
        List<float> tint = [0.6f, 0.8f, 0.2f, 1.0f * alpha];
        mesh.Vertex(-0.3f, -0.6f, 1, tint, model);
        tint = [0.5f, 0.8f, 0.2f, 0.5f * alpha];
        mesh.Vertex(0, 0.6f, 0.7f, tint, model);
        mesh.Vertex(-0.9f, 0.8f, 0.4f, tint, model);
        tint = [0.6f, 0.8f, 0.5f, 1.0f * alpha];
        mesh.Vertex(-0.2f, 0, 0, tint, model);
        for (int vi = part1; vi + 2 < mesh.vertexCount(); vi++) mesh.Triangle(vi + ((vi - part1) % 2), vi + 1 - ((vi - part1) % 2), vi + 2);
        int part2 = mesh.vertexCount();
        tint = [0.6f, 0.8f, 0.2f, 1.0f * alpha];
        mesh.Vertex(0.3f, -0.6f, 1, tint, model);
        tint = [0.5f, 0.8f, 0.2f, 0.5f * alpha];
        mesh.Vertex(0, 0.6f, 0.7f, tint, model);
        mesh.Vertex(0.9f, 0.8f, 0.4f, tint, model);
        tint = [0.6f, 0.8f, 0.5f, 1.0f * alpha];
        mesh.Vertex(0.2f, 0, 0, tint, model);
        for (int vi = part2; vi + 2 < mesh.vertexCount(); vi++) mesh.Triangle(vi + ((vi - part2) % 2), vi + 1 - ((vi - part2) % 2), vi + 2);
    }

    public static void appendEnemyType2Line(Mesh mesh, List<float> model, float alpha)
    {
        List<float> tint = [0.5f, 1, 0.2f, 1.0f * alpha];
        int part1 = mesh.vertexCount();
        mesh.Vertex(-0.9f, 0.8f, 0.4f, tint, model);
        mesh.Vertex(0, 0.6f, 0.7f, tint, model);
        mesh.Vertex(0.9f, 0.8f, 0.4f, tint, model);
        mesh.LineStrip(part1, mesh.vertexCount() - part1);
    }

    public static void appendEnemyType3(Mesh mesh, List<float> model, float alpha)
    {
        int part1 = mesh.vertexCount();
        List<float> tint = [0.8f, 0.2f, 0.4f, 0.9f * alpha];
        mesh.Vertex(0, 1, 0.7f, tint, model);
        mesh.Vertex(0.8f, 0.4f, 0.7f, tint, model);
        tint = [0.8f, 0.1f, 0.6f, 0.6f * alpha];
        mesh.Vertex(0.6f, 0.3f, 0, tint, model);
        tint = [0.8f, 0.2f, 0.4f, 0.9f * alpha];
        mesh.Vertex(0.8f, -0.4f, 0.7f, tint, model);
        for (int vi = part1; vi + 2 < mesh.vertexCount(); vi++) mesh.Triangle(vi + ((vi - part1) % 2), vi + 1 - ((vi - part1) % 2), vi + 2);
        int part2 = mesh.vertexCount();
        tint = [0.8f, 0.2f, 0.4f, 0.9f * alpha];
        mesh.Vertex(0.8f, -0.4f, 0.7f, tint, model);
        mesh.Vertex(0, -1, 0.7f, tint, model);
        tint = [0.8f, 0.1f, 0.6f, 0.6f * alpha];
        mesh.Vertex(0, -0.7f, 0, tint, model);
        tint = [0.8f, 0.2f, 0.4f, 0.9f * alpha];
        mesh.Vertex(-0.8f, -0.4f, 0.7f, tint, model);
        for (int vi = part2; vi + 2 < mesh.vertexCount(); vi++) mesh.Triangle(vi + ((vi - part2) % 2), vi + 1 - ((vi - part2) % 2), vi + 2);
        int part3 = mesh.vertexCount();
        tint = [0.8f, 0.2f, 0.4f, 0.9f * alpha];
        mesh.Vertex(-0.8f, -0.4f, 0.7f, tint, model);
        mesh.Vertex(-0.8f, 0.4f, 0.7f, tint, model);
        tint = [0.8f, 0.1f, 0.6f, 0.6f * alpha];
        mesh.Vertex(-0.6f, 0.3f, 0, tint, model);
        tint = [0.8f, 0.2f, 0.4f, 0.9f * alpha];
        mesh.Vertex(0, 1, 0.7f, tint, model);
        for (int vi = part3; vi + 2 < mesh.vertexCount(); vi++) mesh.Triangle(vi + ((vi - part3) % 2), vi + 1 - ((vi - part3) % 2), vi + 2);
    }

    public static void appendEnemyType3Line(Mesh mesh, List<float> model, float alpha)
    {
        List<float> tint = [0.8f, 0.2f, 0.6f, 0.9f * alpha];
        int part1 = mesh.vertexCount();
        mesh.Vertex(0, 1, 0.7f, tint, model);
        mesh.Vertex(0.6f, 0.3f, 0, tint, model);
        mesh.Vertex(0.8f, -0.4f, 0.7f, tint, model);
        mesh.Vertex(0, -0.7f, 0, tint, model);
        mesh.Vertex(-0.8f, -0.4f, 0.7f, tint, model);
        mesh.Vertex(-0.6f, 0.3f, 0, tint, model);
        mesh.Vertex(0, 1, 0.7f, tint, model);
        mesh.LineStrip(part1, mesh.vertexCount() - part1);
    }

    public static void appendEnemyType4(Mesh mesh, List<float> model, float alpha)
    {
        int part1 = mesh.vertexCount();
        List<float> tint = [0.5f, 0.7f, 0.3f, 0.9f * alpha];
        mesh.Vertex(0, 0, 1, tint, model);
        tint = [0.5f, 0.9f, 0.3f, 0.5f * alpha];
        mesh.Vertex(1, 0, 0.2f, tint, model);
        mesh.Vertex(0, 1, 0.2f, tint, model);
        mesh.Vertex(-1, 0, 0.2f, tint, model);
        mesh.Vertex(0, -1, 0.2f, tint, model);
        mesh.Vertex(1, 0, 0.2f, tint, model);
        mesh.Fan(part1, mesh.vertexCount() - part1);
    }

    public static void appendEnemyType4Line(Mesh mesh, List<float> model, float alpha)
    {
        List<float> tint = [0.3f, 0.8f, 0.3f, 0.9f * alpha];
        int part1 = mesh.vertexCount();
        mesh.Vertex(1, 0, 0.2f, tint, model);
        mesh.Vertex(0, 1, 0.2f, tint, model);
        mesh.Vertex(-1, 0, 0.2f, tint, model);
        mesh.Vertex(0, -1, 0.2f, tint, model);
        mesh.Vertex(1, 0, 0.2f, tint, model);
        mesh.LineStrip(part1, mesh.vertexCount() - part1);
    }

    public static void appendEnemyType5(Mesh mesh, List<float> model, float alpha)
    {
        int part1 = mesh.vertexCount();
        List<float> tint = [0.6f, 0.3f, 0.8f, 0.9f * alpha];
        mesh.Vertex(0, 0.5f, 1, tint, model);
        tint = [0.4f, 0.3f, 0.9f, 0.6f * alpha];
        mesh.Vertex(-0.3f, 1, 0.3f, tint, model);
        mesh.Vertex(0.3f, 1, 0.3f, tint, model);
        mesh.Vertex(0.5f, -1, 0.4f, tint, model);
        mesh.Vertex(-0.5f, -1, 0.4f, tint, model);
        mesh.Vertex(-0.3f, 1, 0.3f, tint, model);
        mesh.Fan(part1, mesh.vertexCount() - part1);
    }

    public static void appendEnemyType5Line(Mesh mesh, List<float> model, float alpha)
    {
        List<float> tint = [0.4f, 0.3f, 0.9f, 0.9f * alpha];
        int part1 = mesh.vertexCount();
        mesh.Vertex(-0.3f, 1, 0.3f, tint, model);
        mesh.Vertex(0.3f, 1, 0.3f, tint, model);
        mesh.Vertex(0.5f, -1, 0.4f, tint, model);
        mesh.Vertex(-0.5f, -1, 0.4f, tint, model);
        mesh.Vertex(-0.3f, 1, 0.3f, tint, model);
        mesh.LineStrip(part1, mesh.vertexCount() - part1);
    }
}

class EnemyPool
{
    public ActorPool<Enemy> pool = new ActorPool<Enemy> { };

    public void init(int n) { pool.fill(n, () => Enemy.Make()); }
    public Enemy? getInstance() { return pool.getInstance(a => a.isExist) is { } i ? pool.actor[i] : null; }
    public void move() { foreach (var a in pool.actor) if (a.isExist) a.move(); }
    public void draw(List<float> model, List<float>? tint, Blend? blend) { foreach (var a in pool.actor) if (a.isExist) a.draw(model, tint, blend); }
    public void drawLuminous(List<float> model, List<float>? tint, Blend? blend) { foreach (var a in pool.actor) if (a.isExist) a.drawLuminous(model, tint, blend); }
    public void clear() { foreach (var a in pool.actor) a.isExist = false; }
}
