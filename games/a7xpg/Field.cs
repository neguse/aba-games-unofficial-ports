// Copyright 2003 Kenta Cho. All rights reserved.
using Lub;

class Field
{
    public Vector size = new Vector { };
    public float eyeZ = 0;
    public float eyeZa = 0;
    public float alpha = 0;
    public const float HEIGHT = 1;
    public const float HEIGHT_OFFSET = 8;
    public float z = 0;
    public float r = 0;
    public float g = 0;
    public float b = 0;
    public float lr = 0;
    public float lg = 0;
    public float lb = 0;
    public void init()
    {
        eyeZ = 0;
        alpha = 1;
    }

    public static List<List<float>> COLOR = [
        [0.4f, 0.8f, 1],
        [0.4f, 1, 0.8f],
        [1, 0.8f, 0.4f]
    ];
    public static List<List<float>> LUMINOUS_COLOR = [
        [0.2f, 0.2f, 1],
        [0.2f, 0.6f, 0.7f],
        [0.6f, 0.2f, 0.7f]
    ];
    public void start(int colorType)
    {
        if (size.x > size.y)
            eyeZa = size.x * 1.3f;
        else
            eyeZa = size.y * 1.3f / 480 * 640;
        z = 0;
        r = COLOR[colorType % 3][0];
        g = COLOR[colorType % 3][1];
        b = COLOR[colorType % 3][2];
        lr = LUMINOUS_COLOR[colorType % 3][0];
        lg = LUMINOUS_COLOR[colorType % 3][1];
        lb = LUMINOUS_COLOR[colorType % 3][2];
    }

    public void addSpeed(float s)
    {
        z = z - (s);
        if (z < 0)
            z = z + (HEIGHT_OFFSET);
    }

    public void move()
    {
        eyeZ = eyeZ + ((eyeZa - eyeZ) * 0.06f);
    }

    public void draw(List<float> model, List<float>? tint, Blend? blend)
    {
        var mesh = new Mesh { key = "Field-draw" };
        int part1 = mesh.vertexCount();
        tint = [r, g, b, 0.4f];
        mesh.Vertex(-size.x, -size.y, 0, tint);
        tint = [r, g, b, 0.8f];
        mesh.Vertex(-size.x, -size.y, HEIGHT, tint);
        tint = [r, g, b, 0.4f];
        mesh.Vertex(size.x, -size.y, 0, tint);
        tint = [r, g, b, 0.8f];
        mesh.Vertex(size.x, -size.y, HEIGHT, tint);
        tint = [r, g, b, 0.4f];
        mesh.Vertex(size.x, size.y, 0, tint);
        tint = [r, g, b, 0.8f];
        mesh.Vertex(size.x, size.y, HEIGHT, tint);
        tint = [r, g, b, 0.4f];
        mesh.Vertex(-size.x, size.y, 0, tint);
        tint = [r, g, b, 0.8f];
        mesh.Vertex(-size.x, size.y, HEIGHT, tint);
        tint = [r, g, b, 0.4f];
        mesh.Vertex(-size.x, -size.y, 0, tint);
        tint = [r, g, b, 0.8f];
        mesh.Vertex(-size.x, -size.y, HEIGHT, tint);
        for (int vi = part1; vi + 2 < mesh.vertexCount(); vi++) mesh.Triangle(vi + ((vi - part1) % 2), vi + 1 - ((vi - part1) % 2), vi + 2);

        if (mesh.count() > 0) Gfx.Draw(Game.shader, mesh.count(), mesh.Bindings(model, tint, 1, 0, null, 640, 480),
            new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = blend });
    }

    public void drawLuminous(List<float> model, List<float>? tint, Blend? blend)
    {
        var mesh = new Mesh { key = "Field-drawLuminous" };
        tint = [lr, lg, lb, 0.9f * alpha];
        int part1 = mesh.vertexCount();
        mesh.Vertex(-size.x, -size.y, HEIGHT, tint);
        mesh.Vertex(size.x, -size.y, HEIGHT, tint);
        mesh.Vertex(size.x, size.y, HEIGHT, tint);
        mesh.Vertex(-size.x, size.y, HEIGHT, tint);
        mesh.Vertex(-size.x, -size.y, HEIGHT, tint);
        mesh.LineStrip(part1, mesh.vertexCount() - part1);
        float hz = HEIGHT_OFFSET - z;
        for (int i = 0; i < 8; i++)
        {
            tint = [lr, lg, lb, (0.8f - i * 0.05f) * alpha];
            int part2 = mesh.vertexCount();
            mesh.Vertex(-size.x, -size.y, hz, tint);
            mesh.Vertex(size.x, -size.y, hz, tint);
            mesh.Vertex(size.x, size.y, hz, tint);
            mesh.Vertex(-size.x, size.y, hz, tint);
            mesh.Vertex(-size.x, -size.y, hz, tint);
            mesh.LineStrip(part2, mesh.vertexCount() - part2);
            hz = hz - (HEIGHT_OFFSET);
        }

        if (mesh.count() > 0) Gfx.Draw(Game.shader, mesh.count(), mesh.Bindings(model, tint, 1, 0, null, 128, 128),
            new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = blend });
    }
}
