// Copyright 2003 Kenta Cho. All rights reserved.
using Lub;

class Gold : LuminousActor
{
    public required string meshKey;
    public bool isExist = false;
    public static Gold Make() =>
        new Gold { meshKey = ActorMesh.nextKey() };
    public const float SIZE = 1;
    // TODO(tcs): give meshes a value
    public static List<Mesh> meshes;
    // TODO(tcs): give ship a value
    public Ship ship;
    // TODO(tcs): give field a value
    public Field field;
    public Rand rand = new Rand { };
    // TODO(tcs): give manager a value
    public A7xGameManager manager;
    public Vector pos = new Vector { };
    public int cnt = 0;
    public const float ROLL_DEG = 1.0f;
    public Actor newActor()
    {
        return Gold.Make();
    }

    public void init(ActorInitializer ini)
    {
        GoldInitializer gi = (GoldInitializer)ini;
        ship = gi.ship;
        field = gi.field;
        rand = gi.rand;
        manager = gi.manager;
    }

    public void set()
    {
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
        cnt++;
        if (ship.checkHit(pos.x, pos.y - SIZE, pos.x, pos.y + SIZE) || ship.checkHit(pos.x - SIZE, pos.y, pos.x + SIZE, pos.y))
        {
            isExist = false;
            for (int i = 0; i < 16; i++)
            {
                manager.addParticle(pos, rand.nextFloat(PI * 2), 0.5f, 0, 5, 0.8f, 0);
            }

            manager.getGold();
        }
    }

    public void draw(List<float> model, List<float> tint, Blend? blend, Mesh target = null)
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

    public void drawLuminous(List<float> model, List<float> tint, Blend? blend, Mesh target = null)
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
        // TODO(tcs): fill this list: every item needs a value
        meshes = []; Mesh mesh = null; List<float> model = Transform.Identity(); List<float> tint = null;
        mesh = new Mesh { key = $"Gold-{0}" }; meshes[0] = mesh;
        appendGold(mesh, model, tint, 1);

        mesh = new Mesh { key = $"Gold-{1}" }; meshes[1] = mesh;
        appendGoldLine(mesh, model, tint, 1);

    }

    public static void deleteMeshes() { meshes = null; }

    public static void appendGold(Mesh mesh, List<float> model, List<float> tint, float alpha)
    {
        int part1 = mesh.vertexCount();
        tint = [1, 1, 0.3f, 0.9f * alpha];
        mesh.Vertex(0, 0, 1, tint, model);
        tint = [0.2f, 0.5f, 0.4f, 0.8f * alpha];
        mesh.Vertex(1, 0, 0, tint, model);
        mesh.Vertex(0, 1, 0, tint, model);
        mesh.Vertex(-1, 0, 0, tint, model);
        mesh.Vertex(0, -1, 0, tint, model);
        mesh.Fan(part1, mesh.vertexCount() - part1);
    }

    public static void appendGoldLine(Mesh mesh, List<float> model, List<float> tint, float alpha)
    {
        int part1 = mesh.vertexCount();
        tint = [1, 1, 0.3f, 0.9f * alpha];
        mesh.Vertex(1, 0, 0, tint, model);
        mesh.Vertex(0, 1, 0, tint, model);
        mesh.Vertex(-1, 0, 0, tint, model);
        mesh.Vertex(0, -1, 0, tint, model);
        mesh.Vertex(1, 0, 0, tint, model);
        mesh.LineStrip(part1, mesh.vertexCount() - part1);
    }
}

