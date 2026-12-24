// Copyright 2005 Kenta Cho. Some rights reserved.
using Lub;

interface Drawable
{
    void draw(List<float> model, List<float>? color, Blend? blend);
}

interface Collidable
{
    // 当たりの、幅と高さの半分。
    Vector getCollision();
}

interface MeshBuilder
{
    // 頂点を足し、混ぜずに描く頂点の数を返す。
    int createMesh(Mesh mesh);
}

// 形の頂点。初めて使うときに builder に作らせる。
class ShapeMesh
{
    static int nextMesh = 0;
    Mesh? built = null;
    int opaqueCount = 0;

    public Mesh getMesh(MeshBuilder builder)
    {
        if (built is { } made)
            return made;
        var mesh = new Mesh { key = $"shape-{nextMesh}" };
        nextMesh++;
        opaqueCount = builder.createMesh(mesh);
        built = mesh;
        return mesh;
    }

    public void draw(MeshBuilder builder, List<float> model, List<float>? color, Blend? blend)
    {
        var mesh = getMesh(builder);
        if (opaqueCount > 0)
            Gfx.Draw(Game.shader, opaqueCount, mesh.Bindings(model, color, 1),
                new DrawOptions { Depth = false, Cull = GfxCull.None });
        if (mesh.count() > opaqueCount)
            Gfx.Draw(Game.shader, mesh.count() - opaqueCount, mesh.Bindings(model, color, 1, opaqueCount / 3),
                new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = blend });
    }
}
