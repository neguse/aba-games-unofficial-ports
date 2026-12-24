// Copyright 2003 Kenta Cho. All rights reserved.
using Lub;

class Gold
{
    public bool isExist = false;
    public const float SIZE = 1;
    public static List<Mesh> meshes = [];
    public Rand rand = new Rand { };
    public Vector pos = new Vector { };
    public int cnt = 0;
    public const float ROLL_DEG = 1.0f;
    public void set()
    {
        var ship = Game.manager.ship;
        var field = Game.manager.field;
        for (int i = 0; i < 8; i++)
        {
            pos.x = rand.nextFloat((field.size.x - SIZE) * 2) - field.size.x + SIZE;
            pos.y = rand.nextFloat((field.size.y - SIZE) * 2) - field.size.y + SIZE;
            if (pos.dist(ship.pos) > 8)
                break;
            if (i == 7)
            {
                pos.x = 0;
                pos.y = -field.size.y / 2;
            }
        }

        cnt = 0;
        isExist = true;
    }

    public void move()
    {
        var ship = Game.manager.ship;
        var manager = Game.manager;
        cnt++;
        if (ship.checkHit(pos.x, pos.y - SIZE, pos.x, pos.y + SIZE) || ship.checkHit(pos.x - SIZE, pos.y, pos.x + SIZE, pos.y))
        {
            isExist = false;
            for (int i = 0; i < 16; i++)
            {
                manager.addParticle(pos, rand.nextFloat(Math.PI * 2), 0.5f, 0, 5, 0.8f, 0);
            }

            manager.getGold();
        }
    }

    public void draw(List<float> model, List<float>? tint, Blend? blend)
    {
        List<float> parent1 = model;
        model = Transform.Translate(model, pos.x, pos.y, 0.5f);
        model = Transform.Rotate(model, ROLL_DEG * cnt, 0, 0, 1);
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

    public void drawLuminous(List<float> model, List<float>? tint, Blend? blend)
    {
        List<float> parent1 = model;
        model = Transform.Translate(model, pos.x, pos.y, 0.5f);
        model = Transform.Rotate(model, ROLL_DEG * cnt, 0, 0, 1);
        { Mesh shape2 = meshes[1]; if (shape2.count() > 0) Gfx.Draw(Game.shader, shape2.count(), shape2.Bindings(model, tint, 1, 0, null, 128, 128),
            new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = blend }); }
        model = parent1;
    }

    public static void createMeshes()
    {
        var model = Transform.Identity();
        var mesh = new Mesh { key = "Gold-0" };
        meshes.Add(mesh);
        appendGold(mesh, model, 1);

        mesh = new Mesh { key = "Gold-1" };
        meshes.Add(mesh);
        appendGoldLine(mesh, model, 1);
    }

    public static void deleteMeshes() { meshes.Clear(); }

    public static void appendGold(Mesh mesh, List<float> model, float alpha)
    {
        int part1 = mesh.vertexCount();
        List<float> tint = [1, 1, 0.3f, 0.9f * alpha];
        mesh.Vertex(0, 0, 1, tint, model);
        tint = [0.2f, 0.5f, 0.4f, 0.8f * alpha];
        mesh.Vertex(1, 0, 0, tint, model);
        mesh.Vertex(0, 1, 0, tint, model);
        mesh.Vertex(-1, 0, 0, tint, model);
        mesh.Vertex(0, -1, 0, tint, model);
        mesh.Fan(part1, mesh.vertexCount() - part1);
    }

    public static void appendGoldLine(Mesh mesh, List<float> model, float alpha)
    {
        int part1 = mesh.vertexCount();
        List<float> tint = [1, 1, 0.3f, 0.9f * alpha];
        mesh.Vertex(1, 0, 0, tint, model);
        mesh.Vertex(0, 1, 0, tint, model);
        mesh.Vertex(-1, 0, 0, tint, model);
        mesh.Vertex(0, -1, 0, tint, model);
        mesh.Vertex(1, 0, 0, tint, model);
        mesh.LineStrip(part1, mesh.vertexCount() - part1);
    }
}

class GoldPool
{
    public ActorPool<Gold> pool = new ActorPool<Gold> { };

    public void init(int n) { pool.fill(n, () => new Gold { }); }
    public Gold? getInstance() { return pool.getInstance(a => a.isExist) is { } i ? pool.actor[i] : null; }
    public void move() { foreach (var a in pool.actor) if (a.isExist) a.move(); }
    public void draw(List<float> model, List<float>? tint, Blend? blend) { foreach (var a in pool.actor) if (a.isExist) a.draw(model, tint, blend); }
    public void drawLuminous(List<float> model, List<float>? tint, Blend? blend) { foreach (var a in pool.actor) if (a.isExist) a.drawLuminous(model, tint, blend); }
    public void clear() { foreach (var a in pool.actor) a.isExist = false; }
}
