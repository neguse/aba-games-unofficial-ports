// Copyright 2003 Kenta Cho. All rights reserved.
using Lub;

class Ship
{
    public const float SIZE = 1;
    // TODO(tcs): give meshes a value
    public static List<Mesh> meshes;
    public Vector pos = new Vector { };
    public bool invincible = false;
    public bool restart = false;
    public float speed = 0;
    public const float DEFAULT_SPEED = 0.2f;
    public const int RESTART_CNT = 300;
    public const int INVINCIBLE_CNT = 180;
    public int cnt = 0;
    // TODO(tcs): give input a value
    public Input input;
    // TODO(tcs): give field a value
    public Field field;
    // TODO(tcs): give manager a value
    public A7xGameManager manager;
    public const float SPEED_UP = 0.005f;
    public const int BOOST_TIME = 72;
    public Vector ppos = new Vector { };
    public float deg = 0;
    public float aimSpeed = 0;
    public int boost = 0;
    public bool btnPrsd = false;
    public bool hitWall = false;
    public bool blow = false;
    public float a1x = 0;
    public float a1y = 0;
    public float a2x = 0;
    public float a2y = 0;
    public float a = 0;
    public float b = 0;
    public float c = 0;
    public Rand rand = new Rand { };
    public const float GAUGE_DEC = 0.2f;
    public const float GAUGE_MAX = 200;
    public float gauge = 0;
    public int enemyDstCnt = 0;
    public void init(Input input, Field field, A7xGameManager manager)
    {
        this.input = input;
        this.field = field;
        this.manager = manager;
    }

    public void start()
    {
        pos.x = 0;
        ppos.x = pos.x;

        pos.y = -field.size.y / 2;
        ppos.y = pos.y;

        deg = 0;
        aimSpeed = DEFAULT_SPEED;
        speed = aimSpeed;

        hitWall = false;
        invincible = false;
        restart = true;
        cnt = -INVINCIBLE_CNT;
        gauge = 0;
        boost = 0;
        btnPrsd = true;
        blow = false;
    }

    public void miss()
    {
        manager.shipDestroyed();
        start();
        cnt = -RESTART_CNT;
    }

    public static List<int> ENEMY_SCORE_TABLE = [100, 200, 400, 800, 1600, 3200, 4850, 5730, 7650, 8560];
    public void destroyEnemy()
    {
        manager.addBonus(ENEMY_SCORE_TABLE[enemyDstCnt], pos, 1 + enemyDstCnt * 0.2f);
        if (enemyDstCnt < ENEMY_SCORE_TABLE.Count - 1)
            enemyDstCnt++;
    }

    public void startRound()
    {
    }

    public void addGauge()
    {
        if (invincible)
            gauge = gauge + ((speed - DEFAULT_SPEED) * 10);
        else
            gauge = gauge + ((speed - DEFAULT_SPEED) * 80);
    }

    public void move()
    {
        blow = false;
        cnt++;
        if (cnt < -INVINCIBLE_CNT)
        {
            field.addSpeed(DEFAULT_SPEED / 2);
            return;
        }

        if (cnt == 0)
            restart = false;
        field.addSpeed(speed);
        int prtNum = 0;
        float pSpeed = speed;
        if (!hitWall)
        {
            ppos.x = pos.x;
            ppos.y = pos.y;
        }
        else
        {
            ppos.x = pos.x - sin(deg) * DEFAULT_SPEED;
            ppos.y = pos.y - cos(deg) * DEFAULT_SPEED;
        }

        int pad = input.getPadState();
        if ((pad & Input.PAD_UP) != 0)
        {
            if ((pad & Input.PAD_RIGHT) != 0)
                deg = PI / 4;
            else if ((pad & Input.PAD_LEFT) != 0)
                deg = PI / 4 * 7;
            else
                deg = 0;
        }
        else if ((pad & Input.PAD_DOWN) != 0)
        {
            if ((pad & Input.PAD_RIGHT) != 0)
                deg = PI / 4 * 3;
            else if ((pad & Input.PAD_LEFT) != 0)
                deg = PI / 4 * 5;
            else
                deg = PI / 4 * 4;
        }
        else
        {
            if ((pad & Input.PAD_RIGHT) != 0)
                deg = PI / 4 * 2;
            else if ((pad & Input.PAD_LEFT) != 0)
                deg = PI / 4 * 6;
        }

        int btn = input.getButtonState();
        if ((btn & (Input.PAD_BUTTON1 | Input.PAD_BUTTON2)) != 0)
        {
            if (!hitWall && boost > 0)
            {
                if (!btnPrsd)
                {
                    manager.playSe(1);
                    manager.playSe(11);
                    blow = true;
                    btnPrsd = true;
                    aimSpeed = DEFAULT_SPEED * 2;
                    prtNum = prtNum + (24);
                }
                else
                {
                    boost--;
                    aimSpeed = aimSpeed + (SPEED_UP);
                    prtNum++;
                }
            }
            else
            {
                aimSpeed = aimSpeed * (0.96f);
                if (aimSpeed < DEFAULT_SPEED)
                    aimSpeed = DEFAULT_SPEED;
            }
        }
        else
        {
            manager.stopSe(11);
            boost = BOOST_TIME;
            btnPrsd = false;
            aimSpeed = aimSpeed * (0.96f);
            if (aimSpeed < DEFAULT_SPEED)
                aimSpeed = DEFAULT_SPEED;
            hitWall = false;
        }

        if (invincible)
            gauge = gauge - (GAUGE_DEC * 3);
        else
            gauge = gauge - (GAUGE_DEC / 5);
        if (gauge < 0)
        {
            gauge = 0;
            invincible = false;
        }
        else if (gauge > GAUGE_MAX)
        {
            gauge = GAUGE_MAX;
            if (!invincible)
            {
                manager.playSe(10);
                invincible = true;
                enemyDstCnt = 0;
                for (int i = 0; i < 50; i++)
                {
                    manager.addParticle(pos, rand.nextFloat(PI * 2), SIZE, rand.nextFloat(4), 0.9f, 0.5f, 0.5f);
                }
            }
        }

        if (rand.nextInt(4) == 0)
            prtNum++;
        speed = speed + ((aimSpeed - speed) * 0.2f);
        pos.x = pos.x + (sin(deg) * speed);
        pos.y = pos.y + (cos(deg) * speed);
        if (pos.x < -field.size.x + SIZE)
        {
            pos.x = -field.size.x + SIZE;
            aimSpeed = DEFAULT_SPEED;
            speed = aimSpeed;

            hitWall = true;
        }
        else if (pos.x > field.size.x - SIZE)
        {
            pos.x = field.size.x - SIZE;
            aimSpeed = DEFAULT_SPEED;
            speed = aimSpeed;

            hitWall = true;
        }

        if (pos.y < -field.size.y + SIZE)
        {
            pos.y = -field.size.y + SIZE;
            aimSpeed = DEFAULT_SPEED;
            speed = aimSpeed;

            hitWall = true;
        }
        else if (pos.y > field.size.y - SIZE)
        {
            pos.y = field.size.y - SIZE;
            aimSpeed = DEFAULT_SPEED;
            speed = aimSpeed;

            hitWall = true;
        }

        if (pos.x < ppos.x)
        {
            a1x = pos.x - SIZE;
            a2x = ppos.x + SIZE;
        }
        else
        {
            a1x = ppos.x - SIZE;
            a2x = pos.x + SIZE;
        }

        if (pos.y < ppos.y)
        {
            a1y = pos.y - SIZE;
            a2y = ppos.y + SIZE;
        }
        else
        {
            a1y = ppos.y - SIZE;
            a2y = pos.y + SIZE;
        }

        a = pos.y - ppos.y;
        b = ppos.x - pos.x;
        c = ppos.x * pos.y - ppos.y * pos.x;
        float ps = speed * 4;
        if (prtNum > 8)
            ps = ps * (2);
        for (int i = 0; i < prtNum; i++)
        {
            float pr = 0;
            float pg = 0;
            float pb = 0;
            if (invincible)
            {
                pr = 0.3f + 0.6f * gauge / GAUGE_MAX;
                pg = 0.4f;
                pb = 0.9f - 0.6f * gauge / GAUGE_MAX;
            }
            else
            {
                pr = 0.3f;
                pg = 0.3f;
                pb = 0.9f;
            }

            manager.addParticle(pos, deg + PI + rand.nextFloat(0.5f) - 0.25f, SIZE, ps, pr, pg, pb);
        }

        if (hitWall && pSpeed > DEFAULT_SPEED * 1.1f)
        {
            int pn = GameMath.integer(pSpeed / (DEFAULT_SPEED / 4));
            for (int i = 0; i < pn; i++)
            {
                manager.addParticle(pos, deg + rand.nextFloat(1.2f) - 0.6f, SIZE, pSpeed * 3, 0.8f, 0.6f, 0.1f);
            }
        }

        if (invincible)
        {
            if (gauge < GAUGE_MAX / 4)
            {
                if ((cnt % 30) == 0)
                    manager.playSe(4);
            }
            else
            {
                if ((cnt % 40) == 0)
                    manager.playSe(3);
            }
        }
    }

    public void draw(List<float> model, List<float> tint, Blend? blend)
    {
        if (cnt < -INVINCIBLE_CNT || (cnt < 0 && (-cnt % 32) < 16))
            return;
        List<float> parent1 = model;
        model = Transform.Translate(model, pos.x, pos.y, 0.5f);
        model = Transform.Rotate(model, -deg * 180 / PI, 0, 0, 1);
        { Mesh shape2 = meshes[0]; if (shape2.count() > 0) Gfx.Draw(Game.shader, shape2.count(), shape2.Bindings(model, tint, 1, 0, null, 640, 480),
            new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = blend }); }
        { Mesh shape3 = meshes[1]; if (shape3.count() > 0) Gfx.Draw(Game.shader, shape3.count(), shape3.Bindings(model, tint, 1, 0, null, 640, 480),
            new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = blend }); }
        model = Transform.Translate(model, 0, 0, -0.5f);
        model = Transform.Scale(model, 1, 1, -1);
        { Mesh shape4 = meshes[0]; if (shape4.count() > 0) Gfx.Draw(Game.shader, shape4.count(), shape4.Bindings(model, tint, 1, 0, null, 640, 480),
            new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = blend }); }
        model = parent1;
    }

    public void drawLuminous(List<float> model, List<float> tint, Blend? blend)
    {
        if (cnt < -INVINCIBLE_CNT || (cnt < 0 && (-cnt % 32) < 16))
            return;
        List<float> parent1 = model;
        model = Transform.Translate(model, pos.x, pos.y, 0.5f);
        model = Transform.Rotate(model, -deg * 180 / PI, 0, 0, 1);
        if (invincible)
            { Mesh shape2 = meshes[2]; if (shape2.count() > 0) Gfx.Draw(Game.shader, shape2.count(), shape2.Bindings(model, tint, 1, 0, null, 128, 128),
                new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = blend }); }
        else
            { Mesh shape3 = meshes[1]; if (shape3.count() > 0) Gfx.Draw(Game.shader, shape3.count(), shape3.Bindings(model, tint, 1, 0, null, 128, 128),
                new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = blend }); }
        model = parent1;
    }

    public void drawGauge(List<float> model, List<float> tint, Blend? blend)
    {
        var mesh = new Mesh { key = "Ship-drawGauge" };
        if (invincible)
        {
            if ((cnt % 2) == 1)
                tint = [1, 0.5f, 0.5f, 1];
            else
                tint = [1, 1, 0.5f, 1];
        }
        else
        {
            tint = [1, 1, 1, 1];
        }

        LetterRender.appendBoxLine(mesh, Transform.Identity(), tint, 420, 455, GAUGE_MAX, 20);
        LetterRender.appendBoxLine(mesh, Transform.Identity(), tint, 420, 455, gauge, 20);
        if (invincible)
        {
            if ((cnt % 2) == 1)
                tint = [1, 0.5f, 0.5f, 0.5f];
            else
                tint = [1, 1, 0.5f, 0.5f];
        }
        else
        {
            tint = [1, 1, 1, 0.5f];
        }

        LetterRender.appendBoxSolid(mesh, Transform.Identity(), tint, 420, 455, gauge, 20);

        if (mesh.count() > 0) Gfx.Draw(Game.shader, mesh.count(), mesh.Bindings(model, tint, 1, 0, null, 640, 480),
            new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = blend });
    }

    public bool checkHit(float x1, float y1, float x2, float y2)
    {
        float b1x = 0;
        float b1y = 0;
        float b2x = 0;
        float b2y = 0;
        float d = 0;
        float e = 0;
        float f = 0;
        float dnm = 0;
        float x = 0;
        float y = 0;
        if (y2 < y1)
        {
            b1y = y2 - SIZE;
            b2y = y1 + SIZE;
        }
        else
        {
            b1y = y1 - SIZE;
            b2y = y2 + SIZE;
        }

        if (a2y >= b1y && b2y >= a1y)
        {
            if (x2 < x1)
            {
                b1x = x2 - SIZE;
                b2x = x1 + SIZE;
            }
            else
            {
                b1x = x1 - SIZE;
                b2x = x2 + SIZE;
            }

            if (a2x >= b1x && b2x >= a1x)
            {
                d = y2 - y1;
                e = x1 - x2;
                f = x1 * y2 - y1 * x2;
                dnm = b * d - a * e;
                if (dnm != 0)
                {
                    x = (b * f - c * e) / dnm;
                    y = (c * d - a * f) / dnm;
                    if (a1x <= x && x <= a2x && a1y <= y && y <= a2y && b1x <= x && x <= b2x && b1y <= y && y <= b2y)
                    {
                        return true;
                    }
                }
            }
        }

        return false;
    }

    public void addBlowedForce(Vector p, Vector v, float s)
    {
        if (!blow)
            return;
        float d = atan2(pos.x - p.x, pos.y - p.y);
        float wd = d;
        if (d < 0)
            d = d + (PI * 2);
        d = d - (deg);
        if (d < -PI)
            d = d + (PI * 2);
        else if (d > PI)
            d = d - (PI * 2);
        if (d < 0)
            d = -d;
        if (d > PI / 4)
            return;
        d = d * (2);
        d++;
        float ds = pos.dist(p);
        ds = ds + (2);
        v.x = v.x - (sin(wd) * 10 / d / ds);
        v.y = v.y - (cos(wd) * 10 / d / ds);
    }

    public static void createMeshes()
    {
        // TODO(tcs): fill this list: every item needs a value
        meshes = []; Mesh mesh = null; List<float> model = Transform.Identity(); List<float> tint = null;
        mesh = new Mesh { key = $"Ship-{0}" }; meshes[0] = mesh;
        appendShip(mesh, model, tint, 1);

        mesh = new Mesh { key = $"Ship-{1}" }; meshes[1] = mesh;
        appendShipLine(mesh, model, tint, 1);

        mesh = new Mesh { key = $"Ship-{2}" }; meshes[2] = mesh;
        appendShipFireLine(mesh, model, tint, 1);

    }

    public static void deleteMeshes() { meshes = null; }

    public static void appendShip(Mesh mesh, List<float> model, List<float> tint, float alpha)
    {
        int part1 = mesh.vertexCount();
        tint = [0.3f, 1, 0.2f, 0.8f * alpha];
        mesh.Vertex(0, 1, 0, tint, model);
        tint = [0.2f, 0.8f, 0.2f, 0.6f * alpha];
        mesh.Vertex(-0.8f, -1, 0, tint, model);
        tint = [0.2f, 0.8f, 0.2f, 0.4f * alpha];
        mesh.Vertex(0, -0.8f, 0.6f, tint, model);
        tint = [0.2f, 0.8f, 0.2f, 0.6f * alpha];
        mesh.Vertex(0.8f, -1, 0, tint, model);
        mesh.Fan(part1, mesh.vertexCount() - part1);
        int part2 = mesh.vertexCount();
        tint = [0.2f, 0.5f, 0.8f, 0.6f * alpha];
        mesh.Vertex(-0.8f, -1, 0, tint, model);
        tint = [0.2f, 0.5f, 0.8f, 0.9f * alpha];
        mesh.Vertex(-1.2f, 0.2f, 1, tint, model);
        tint = [0.2f, 0.5f, 0.8f, 0.4f * alpha];
        mesh.Vertex(0, -0.9f, 0.2f, tint, model);
        tint = [0.2f, 0.5f, 0.8f, 0.4f * alpha];
        mesh.Vertex(0, -0.9f, 0.2f, tint, model);
        tint = [0.2f, 0.5f, 0.8f, 0.9f * alpha];
        mesh.Vertex(1.2f, 0.2f, 1, tint, model);
        tint = [0.2f, 0.5f, 0.8f, 0.6f * alpha];
        mesh.Vertex(0.8f, -1, 0, tint, model);
        for (int vi = part2; vi + 2 < mesh.vertexCount(); vi += 3) mesh.Triangle(vi, vi + 1, vi + 2);
    }

    public static void appendShipLine(Mesh mesh, List<float> model, List<float> tint, float alpha)
    {
        int part1 = mesh.vertexCount();
        tint = [0.3f, 1, 0.2f, 1 * alpha];
        mesh.Vertex(-0.8f, -1, 0, tint, model);
        mesh.Vertex(0, 1, 0, tint, model);
        mesh.Vertex(0.8f, -1, 0, tint, model);
        mesh.LineStrip(part1, mesh.vertexCount() - part1);
        tint = [0.2f, 0.6f, 0.8f, 1 * alpha];
        int part2 = mesh.vertexCount();
        mesh.Vertex(-0.8f, -1, 0, tint, model);
        mesh.Vertex(-1.2f, 0.2f, 1, tint, model);
        mesh.Vertex(0, -0.9f, 0.2f, tint, model);
        mesh.LineStrip(part2, mesh.vertexCount() - part2);
        int part3 = mesh.vertexCount();
        mesh.Vertex(0, -0.9f, 0.2f, tint, model);
        mesh.Vertex(1.2f, 0.2f, 1, tint, model);
        mesh.Vertex(0.8f, -1, 0, tint, model);
        mesh.LineStrip(part3, mesh.vertexCount() - part3);
    }

    public static void appendShipFireLine(Mesh mesh, List<float> model, List<float> tint, float alpha)
    {
        int part1 = mesh.vertexCount();
        tint = [1, 0, 0, 1 * alpha];
        mesh.Vertex(-0.8f, -1, 0, tint, model);
        mesh.Vertex(0, 1, 0, tint, model);
        mesh.Vertex(0.8f, -1, 0, tint, model);
        mesh.LineStrip(part1, mesh.vertexCount() - part1);
        int part2 = mesh.vertexCount();
        mesh.Vertex(-0.8f, -1, 0, tint, model);
        mesh.Vertex(0, -0.9f, 0.2f, tint, model);
        mesh.Vertex(0, -0.9f, 0.2f, tint, model);
        mesh.Vertex(0.8f, -1, 0, tint, model);
        for (int vi = part2; vi + 1 < mesh.vertexCount(); vi += 2) mesh.Line(vi, vi + 1);
    }
}
