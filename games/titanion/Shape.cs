// Copyright 2006 Kenta Cho. Some rights reserved.
using Lub;

interface Shape
{
    public void draw_3(List<float> model, List<float> color, Blend? blend, Vector3 pos, float cd, float deg);
}

interface MeshBuilder
{
    public void createMesh(Mesh mesh);
}

class MeshShape : Shape
{
    static int nextMesh = 0;
    public required Mesh mesh;
    public static MeshShape Make(MeshBuilder builder)
    {
        var itsMesh = new Mesh { key = $"shape-{nextMesh}" };
        nextMesh++;
        builder.createMesh(itsMesh);
        return new MeshShape { mesh = itsMesh };
    }
    public void draw_0(List<float> model, List<float> color, Blend? blend)
    {
        foreach (var range in mesh.ranges)
        {
            Blend? rangeBlend = range.hasBlend ? range.blend : blend;
            Gfx.Draw(Game.shader, range.count, mesh.Bindings(model, color, 1, range.first / 3),
                new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = rangeBlend });
        }
    }
    public void draw_3(List<float> model, List<float> color, Blend? blend, Vector3 pos, float cd, float deg)
    {
        List<float> parent1 = model; model = Transform.Translate(model, pos.x, pos.y, pos.z);
        model = Transform.Rotate(model, cd * 180 / Math.PI, 0, 1, 0); model = Transform.Rotate(model, deg * 180 / Math.PI, 0, 0, 1);
        draw_0(model, color, blend); model = parent1;
    }
    public void close() { mesh = null; }
}

class PyramidShape
{
    public static void append(Mesh mesh, List<float> model, List<float> color, Blend? blend)
    {
        int part1 = mesh.vertexCount(); int face1 = mesh.count();
        mesh.Vertex(0, 0, 0, color, model);
        mesh.Vertex(1, 1, 1, color, model);
        mesh.Vertex(1, 1, -1, color, model);
        mesh.Vertex(-1, 1, -1, color, model);
        mesh.Vertex(-1, 1, 1, color, model);
        mesh.Vertex(1, 1, 1, color, model);
        mesh.Fan(part1, mesh.vertexCount() - part1); mesh.AddBlendRange(face1, blend);
        color = [0.1f, 0.1f, 0.1f, 0.5f];
        int part2 = mesh.vertexCount(); int face2 = mesh.count();
        mesh.Vertex(0, 0, 0, color, model);
        mesh.Vertex(1, 1, 1, color, model);
        mesh.Vertex(1, 1, -1, color, model);
        mesh.Vertex(0, 0, 0, color, model);
        mesh.Vertex(-1, 1, -1, color, model);
        mesh.Vertex(-1, 1, 1, color, model);
        mesh.Vertex(0, 0, 0, color, model);
        mesh.LineStrip(part2, mesh.vertexCount() - part2); mesh.AddBlendRange(face2, blend);
        int part3 = mesh.vertexCount(); int face3 = mesh.count();
        mesh.Vertex(1, 1, 1, color, model);
        mesh.Vertex(-1, 1, 1, color, model);
        mesh.Vertex(1, 1, -1, color, model);
        mesh.Vertex(-1, 1, -1, color, model);
        for (int vi = part3; vi + 1 < mesh.vertexCount(); vi += 2) mesh.Line(vi, vi + 1); mesh.AddBlendRange(face3, blend);
    }

    public static void appendShadow(Mesh mesh, List<float> model, List<float> color, Blend? blend, float r, float g, float b, bool noAlpha = false)
    {
        int part1 = mesh.vertexCount(); int face1 = mesh.count();
        color = [r, g, b, 1];
        mesh.Vertex(0, 0, 0, color, model);
        if (!((noAlpha)))
            color = [r * 0.75f, g * 0.75f, b * 0.75f, 0.33f];
        else
            color = [r * 0.75f, g * 0.75f, b * 0.75f, 0.75f];
        mesh.Vertex(1, 1, 1, color, model);
        mesh.Vertex(1, 1, -1, color, model);
        mesh.Vertex(-1, 1, -1, color, model);
        mesh.Vertex(-1, 1, 1, color, model);
        mesh.Vertex(1, 1, 1, color, model);
        mesh.Fan(part1, mesh.vertexCount() - part1); mesh.AddBlendRange(face1, blend);
    }

    public static void appendPolygonShape(Mesh mesh, List<float> model, List<float> color, Blend? blend)
    {
        int part1 = mesh.vertexCount(); int face1 = mesh.count();
        mesh.Vertex(0, 0, 0, color, model);
        mesh.Vertex(1, 1, 1, color, model);
        mesh.Vertex(1, 1, -1, color, model);
        mesh.Vertex(-1, 1, -1, color, model);
        mesh.Vertex(-1, 1, 1, color, model);
        mesh.Vertex(1, 1, 1, color, model);
        mesh.Fan(part1, mesh.vertexCount() - part1); mesh.AddBlendRange(face1, blend);
    }

    public static void appendLineShape(Mesh mesh, List<float> model, List<float> color, bool hasBlend, Blend? blend)
    {
        int part1 = mesh.vertexCount(); int face1 = mesh.count();
        mesh.Vertex(0, 0, 0, color, model);
        mesh.Vertex(1, 1, 1, color, model);
        mesh.Vertex(1, 1, -1, color, model);
        mesh.Vertex(0, 0, 0, color, model);
        mesh.Vertex(-1, 1, -1, color, model);
        mesh.Vertex(-1, 1, 1, color, model);
        mesh.Vertex(0, 0, 0, color, model);
        mesh.LineStrip(part1, mesh.vertexCount() - part1); if (hasBlend) mesh.AddBlendRange(face1, blend); else mesh.AddRange(face1, 0);
        int part2 = mesh.vertexCount(); int face2 = mesh.count();
        mesh.Vertex(1, 1, 1, color, model);
        mesh.Vertex(-1, 1, 1, color, model);
        mesh.Vertex(1, 1, -1, color, model);
        mesh.Vertex(-1, 1, -1, color, model);
        for (int vi = part2; vi + 1 < mesh.vertexCount(); vi += 2) mesh.Line(vi, vi + 1); if (hasBlend) mesh.AddBlendRange(face2, blend); else mesh.AddRange(face2, 0);
    }
}

class PlayerShape : MeshBuilder
{
    public void createMesh(Mesh mesh)
    {
        List<float> model = Transform.Identity(); List<float> color = null; Blend? blend = null;
        blend = GlBlend.SrcAlphaOneMinusSrcAlpha;
        List<float> parent1 = model;
        model = Transform.Rotate(model, 180, 0, 0, 1);
        model = Transform.Translate(model, 0, -0.6f, 0);
        model = Transform.Scale(model, 0.4f, 1.3f, 0.4f);
        PyramidShape.appendShadow(mesh, model, color, blend, 1, 0.5f, 0.5f, true);
        model = parent1;
        List<float> parent2 = model;
        model = Transform.Rotate(model, 180, 0, 0, 1);
        model = Transform.Translate(model, 0.5f, -0.2f, 0);
        model = Transform.Scale(model, 0.3f, 0.9f, 0.3f);
        PyramidShape.appendShadow(mesh, model, color, blend, 1, 1, 1, true);
        model = parent2;
        List<float> parent3 = model;
        model = Transform.Rotate(model, 180, 0, 0, 1);
        model = Transform.Translate(model, -0.5f, -0.2f, 0);
        model = Transform.Scale(model, 0.3f, 0.9f, 0.3f);
        PyramidShape.appendShadow(mesh, model, color, blend, 1, 1, 1, true);
        model = parent3;
        color = [1, 0.5f, 0.5f, 1];
        List<float> parent4 = model;
        model = Transform.Rotate(model, 180, 0, 0, 1);
        model = Transform.Translate(model, 0, -0.6f, 0);
        model = Transform.Scale(model, 0.3f, 1.2f, 0.3f);
        PyramidShape.appendPolygonShape(mesh, model, color, blend);
        model = parent4;
        color = [1, 1, 1, 1];
        List<float> parent5 = model;
        model = Transform.Rotate(model, 180, 0, 0, 1);
        model = Transform.Translate(model, 0.5f, -0.2f, 0);
        model = Transform.Scale(model, 0.2f, 0.8f, 0.2f);
        PyramidShape.appendPolygonShape(mesh, model, color, blend);
        model = parent5;
        color = [1, 1, 1, 1];
        List<float> parent6 = model;
        model = Transform.Rotate(model, 180, 0, 0, 1);
        model = Transform.Translate(model, -0.5f, -0.2f, 0);
        model = Transform.Scale(model, 0.2f, 0.8f, 0.2f);
        PyramidShape.appendPolygonShape(mesh, model, color, blend);
        model = parent6;
        blend = GlBlend.SrcAlphaOne;
    }
}

class PlayerLineShape : MeshBuilder
{
    public void createMesh(Mesh mesh)
    {
        List<float> model = Transform.Identity(); List<float> color = null; Blend? blend = null;
        blend = GlBlend.SrcAlphaOneMinusSrcAlpha;
        List<float> parent1 = model;
        model = Transform.Rotate(model, 180, 0, 0, 1);
        model = Transform.Translate(model, 0, -0.6f, 0);
        model = Transform.Scale(model, 0.3f, 1.2f, 0.3f);
        PyramidShape.appendLineShape(mesh, model, color, true, blend);
        model = parent1;
        List<float> parent2 = model;
        model = Transform.Rotate(model, 180, 0, 0, 1);
        model = Transform.Translate(model, 0.5f, -0.2f, 0);
        model = Transform.Scale(model, 0.2f, 0.8f, 0.2f);
        PyramidShape.appendLineShape(mesh, model, color, true, blend);
        model = parent2;
        List<float> parent3 = model;
        model = Transform.Rotate(model, 180, 0, 0, 1);
        model = Transform.Translate(model, -0.5f, -0.2f, 0);
        model = Transform.Scale(model, 0.2f, 0.8f, 0.2f);
        PyramidShape.appendLineShape(mesh, model, color, true, blend);
        model = parent3;
        blend = GlBlend.SrcAlphaOne;
    }
}

class ShotShape : MeshBuilder
{
    public void createMesh(Mesh mesh)
    {
        List<float> model = Transform.Identity(); List<float> color = null;
        List<float> parent1 = model;
        model = Transform.Rotate(model, 180, 0, 0, 1);
        model = Transform.Translate(model, 0.5f, -0.5f, 0);
        model = Transform.Scale(model, 0.1f, 1.0f, 0.1f);
        color = [0.4f, 0.2f, 0.8f, 1];
        PyramidShape.appendLineShape(mesh, model, color, false, null);
        model = parent1;
        List<float> parent2 = model;
        model = Transform.Rotate(model, 180, 0, 0, 1);
        model = Transform.Translate(model, -0.5f, -0.5f, 0);
        model = Transform.Scale(model, 0.1f, 1.0f, 0.1f);
        color = [0.4f, 0.2f, 0.8f, 1];
        PyramidShape.appendLineShape(mesh, model, color, false, null);
        model = parent2;
    }
}

static class TractorBeamShape
{
    public static void appendTractorBeam(Mesh mesh, List<float> model, List<float> color, int material, float r, float g, float b)
    {
        color = [r, g, b, 0.5f];
        int part1 = mesh.vertexCount(); int face1 = mesh.count();
        mesh.Vertex(-1, 0, -1, color, model);
        mesh.Vertex(1, 0, -1, color, model);
        mesh.Vertex(1, 0, 1, color, model);
        mesh.Vertex(-1, 0, 1, color, model);
        mesh.Quads(part1, mesh.vertexCount() - part1); mesh.AddRange(face1, material);
        color = [r, g, b, 1];
        int part2 = mesh.vertexCount(); int face2 = mesh.count();
        mesh.Vertex(-1, 0, -1, color, model);
        mesh.Vertex(1, 0, -1, color, model);
        mesh.Vertex(1, 0, 1, color, model);
        mesh.Vertex(-1, 0, 1, color, model);
        mesh.LineStrip(part2, mesh.vertexCount() - part2, true); mesh.AddRange(face2, material);
    }

    public static void appendTractorBeamLine(Mesh mesh, List<float> model, List<float> color, int material, float r, float g, float b)
    {
        color = [r, g, b, 1];
        int part1 = mesh.vertexCount(); int face1 = mesh.count();
        mesh.Vertex(-1, 0, -1, color, model);
        mesh.Vertex(1, 0, -1, color, model);
        mesh.Vertex(1, 0, 1, color, model);
        mesh.Vertex(-1, 0, 1, color, model);
        mesh.LineStrip(part1, mesh.vertexCount() - part1, true); mesh.AddRange(face1, material);
    }
}

class TractorBeamShapeRed : MeshBuilder
{
    public void createMesh(Mesh mesh)
    {
        List<float> model = Transform.Identity(); List<float> color = null; int material = 0;
        TractorBeamShape.appendTractorBeam(mesh, model, color, material, 0.5f, 0.2f, 0.2f);
    }
}

class TractorBeamShapeBlue : MeshBuilder
{
    public void createMesh(Mesh mesh)
    {
        List<float> model = Transform.Identity(); List<float> color = null; int material = 0;
        TractorBeamShape.appendTractorBeam(mesh, model, color, material, 0.2f, 0.2f, 0.5f);
    }
}

class TractorBeamShapePurple : MeshBuilder
{
    public void createMesh(Mesh mesh)
    {
        List<float> model = Transform.Identity(); List<float> color = null; int material = 0;
        TractorBeamShape.appendTractorBeam(mesh, model, color, material, 0.5f, 0.2f, 0.5f);
    }
}

class TractorBeamShapeDarkRed : MeshBuilder
{
    public void createMesh(Mesh mesh)
    {
        List<float> model = Transform.Identity(); List<float> color = null; int material = 0;
        TractorBeamShape.appendTractorBeamLine(mesh, model, color, material, 0.4f, 0.1f, 0.1f);
    }
}

class TractorBeamShapeDarkBlue : MeshBuilder
{
    public void createMesh(Mesh mesh)
    {
        List<float> model = Transform.Identity(); List<float> color = null; int material = 0;
        TractorBeamShape.appendTractorBeamLine(mesh, model, color, material, 0.1f, 0.1f, 0.4f);
    }
}

class TractorBeamShapeDarkPurple : MeshBuilder
{
    public void createMesh(Mesh mesh)
    {
        List<float> model = Transform.Identity(); List<float> color = null; int material = 0;
        TractorBeamShape.appendTractorBeamLine(mesh, model, color, material, 0.4f, 0.1f, 0.4f);
    }
}

class BulletShapeBase : Shape
{
    public required MeshShape meshShape;
    public required bool roll;
    public static BulletShapeBase Make(MeshBuilder builder, bool roll) =>
        new BulletShapeBase { meshShape = MeshShape.Make(builder), roll = roll };

    public void draw_3(List<float> model, List<float> color, Blend? blend, Vector3 pos, float cd, float deg)
    {
        meshShape.draw_3(model, color, blend, pos, cd, deg);
    }

    public void draw_4(List<float> model, List<float> color, Blend? blend, Vector3 pos, float cd, float deg, float rd)
    {
        if (roll)
        {
            List<float> parent1 = model;
            model = Transform.Translate(model, pos.x, pos.y, pos.z);
            model = Transform.Rotate(model, cd * 180 / Math.PI, 0, 1, 0);
            model = Transform.Rotate(model, rd, 0, 0, 1);
            meshShape.draw_0(model, color, blend);
            model = parent1;
        }
        else
        {
            List<float> parent1 = model;
            model = Transform.Translate(model, pos.x, pos.y, pos.z);
            model = Transform.Rotate(model, cd * 180 / Math.PI, 0, 1, 0);
            model = Transform.Rotate(model, deg * 180 / Math.PI, 0, 0, 1);
            model = Transform.Rotate(model, rd, 0, 1, 0);
            meshShape.draw_0(model, color, blend);
            model = parent1;
        }
    }

    public void close()
    {
        meshShape.close();
    }
}

class BulletShape : MeshBuilder
{
    public void createMesh(Mesh mesh)
    {
        List<float> model = Transform.Identity(); List<float> color = null; Blend? blend = null;
        blend = GlBlend.SrcAlphaOneMinusSrcAlpha;
        color = [0, 0, 0, 1];
        int part1 = mesh.vertexCount(); int face1 = mesh.count();
        mesh.Vertex(0, 0.5f, 0, color, model);
        mesh.Vertex(-0.34f, -0.3f, -0.2f, color, model);
        mesh.Vertex(0.34f, -0.3f, -0.2f, color, model);
        mesh.Vertex(0, -0.3f, 0.4f, color, model);
        mesh.Vertex(-0.34f, -0.3f, -0.2f, color, model);
        mesh.Fan(part1, mesh.vertexCount() - part1); mesh.AddBlendRange(face1, blend);
        int part2 = mesh.vertexCount(); int face2 = mesh.count();
        mesh.Vertex(-0.34f, -0.3f, -0.2f, color, model);
        mesh.Vertex(0.34f, -0.3f, -0.2f, color, model);
        mesh.Vertex(0, -0.3f, 0.4f, color, model);
        mesh.Fan(part2, mesh.vertexCount() - part2); mesh.AddBlendRange(face2, blend);
        blend = GlBlend.SrcAlphaOne;
        model = Transform.Scale(model, 1.2f, 1.2f, 1.2f);
        color = [0.1f, 0.3f, 0.3f, 1];
        int part3 = mesh.vertexCount(); int face3 = mesh.count();
        mesh.Vertex(0, 0.5f, 0, color, model);
        mesh.Vertex(-0.34f, -0.3f, -0.2f, color, model);
        mesh.Vertex(0.34f, -0.3f, -0.2f, color, model);
        mesh.Vertex(0, -0.3f, 0.4f, color, model);
        mesh.Vertex(-0.34f, -0.3f, -0.2f, color, model);
        mesh.Fan(part3, mesh.vertexCount() - part3); mesh.AddBlendRange(face3, blend);
        int part4 = mesh.vertexCount(); int face4 = mesh.count();
        mesh.Vertex(-0.34f, -0.3f, -0.2f, color, model);
        mesh.Vertex(0.34f, -0.3f, -0.2f, color, model);
        mesh.Vertex(0, -0.3f, 0.4f, color, model);
        mesh.Fan(part4, mesh.vertexCount() - part4); mesh.AddBlendRange(face4, blend);
    }
}

class BulletLineShape : MeshBuilder
{
    public void createMesh(Mesh mesh)
    {
        List<float> model = Transform.Identity(); List<float> color = null; int material = 0;
        model = Transform.Scale(model, 1.2f, 1.2f, 1.2f);
        int part1 = mesh.vertexCount(); int face1 = mesh.count();
        mesh.Vertex(0, 0.5f, 0, color, model);
        mesh.Vertex(-0.34f, -0.3f, -0.2f, color, model);
        mesh.Vertex(0, 0.5f, 0, color, model);
        mesh.Vertex(0.34f, -0.3f, -0.2f, color, model);
        mesh.Vertex(0, 0.5f, 0, color, model);
        mesh.Vertex(0, -0.3f, 0.4f, color, model);
        for (int vi = part1; vi + 1 < mesh.vertexCount(); vi += 2) mesh.Line(vi, vi + 1); mesh.AddRange(face1, material);
        int part2 = mesh.vertexCount(); int face2 = mesh.count();
        mesh.Vertex(-0.34f, -0.3f, -0.2f, color, model);
        mesh.Vertex(0.34f, -0.3f, -0.2f, color, model);
        mesh.Vertex(0, -0.3f, 0.4f, color, model);
        mesh.LineStrip(part2, mesh.vertexCount() - part2, true); mesh.AddRange(face2, material);
    }
}

class MiddleBulletShape : MeshBuilder
{
    public void createMesh(Mesh mesh)
    {
        List<float> model = Transform.Identity(); List<float> color = null; Blend? blend = null;
        blend = GlBlend.SrcAlphaOneMinusSrcAlpha;
        model = Transform.Scale(model, 1.1f, 1.0f, 1.1f);
        color = [0, 0, 0, 1];
        int part1 = mesh.vertexCount(); int face1 = mesh.count();
        mesh.Vertex(-0.17f, 0.3f, -0.1f, color, model);
        mesh.Vertex(-0.34f, -0.3f, -0.2f, color, model);
        mesh.Vertex(0.34f, -0.3f, -0.2f, color, model);
        mesh.Vertex(0.17f, 0.3f, -0.1f, color, model);
        mesh.Vertex(0.17f, 0.3f, -0.1f, color, model);
        mesh.Vertex(0.34f, -0.3f, -0.2f, color, model);
        mesh.Vertex(0, -0.3f, 0.4f, color, model);
        mesh.Vertex(0, 0.3f, 0.2f, color, model);
        mesh.Vertex(0, 0.3f, 0.2f, color, model);
        mesh.Vertex(0, -0.3f, 0.4f, color, model);
        mesh.Vertex(-0.34f, -0.3f, -0.2f, color, model);
        mesh.Vertex(-0.17f, 0.3f, -0.1f, color, model);
        mesh.Quads(part1, mesh.vertexCount() - part1); mesh.AddBlendRange(face1, blend);
        int part2 = mesh.vertexCount(); int face2 = mesh.count();
        mesh.Vertex(-0.17f, -0.3f, -0.1f, color, model);
        mesh.Vertex(0.17f, -0.3f, -0.1f, color, model);
        mesh.Vertex(0, -0.3f, 0.2f, color, model);
        mesh.Vertex(-0.34f, -0.3f, -0.2f, color, model);
        mesh.Vertex(0.34f, -0.3f, -0.2f, color, model);
        mesh.Vertex(0, -0.3f, 0.4f, color, model);
        for (int vi = part2; vi + 2 < mesh.vertexCount(); vi += 3) mesh.Triangle(vi, vi + 1, vi + 2); mesh.AddBlendRange(face2, blend);
        blend = GlBlend.SrcAlphaOne;
        model = Transform.Scale(model, 1.4f, 1.3f, 1.4f);
        color = [0.1f, 0.2f, 0.3f, 1];
        int part3 = mesh.vertexCount(); int face3 = mesh.count();
        mesh.Vertex(-0.17f, 0.3f, -0.1f, color, model);
        mesh.Vertex(-0.34f, -0.3f, -0.2f, color, model);
        mesh.Vertex(0.34f, -0.3f, -0.2f, color, model);
        mesh.Vertex(0.17f, 0.3f, -0.1f, color, model);
        mesh.Vertex(0.17f, 0.3f, -0.1f, color, model);
        mesh.Vertex(0.34f, -0.3f, -0.2f, color, model);
        mesh.Vertex(0, -0.3f, 0.4f, color, model);
        mesh.Vertex(0, 0.3f, 0.2f, color, model);
        mesh.Vertex(0, 0.3f, 0.2f, color, model);
        mesh.Vertex(0, -0.3f, 0.4f, color, model);
        mesh.Vertex(-0.34f, -0.3f, -0.2f, color, model);
        mesh.Vertex(-0.17f, 0.3f, -0.1f, color, model);
        mesh.Quads(part3, mesh.vertexCount() - part3); mesh.AddBlendRange(face3, blend);
        int part4 = mesh.vertexCount(); int face4 = mesh.count();
        mesh.Vertex(-0.17f, 0.3f, -0.1f, color, model);
        mesh.Vertex(0.17f, 0.3f, -0.1f, color, model);
        mesh.Vertex(0, 0.3f, 0.2f, color, model);
        mesh.Vertex(-0.34f, -0.3f, -0.2f, color, model);
        mesh.Vertex(0.34f, -0.3f, -0.2f, color, model);
        mesh.Vertex(0, -0.3f, 0.4f, color, model);
        for (int vi = part4; vi + 2 < mesh.vertexCount(); vi += 3) mesh.Triangle(vi, vi + 1, vi + 2); mesh.AddBlendRange(face4, blend);
    }
}

class MiddleBulletLineShape : MeshBuilder
{
    public void createMesh(Mesh mesh)
    {
        List<float> model = Transform.Identity(); List<float> color = null; int material = 0;
        model = Transform.Scale(model, 1.4f, 1.3f, 1.4f);
        int part1 = mesh.vertexCount(); int face1 = mesh.count();
        mesh.Vertex(-0.17f, 0.3f, -0.1f, color, model);
        mesh.Vertex(-0.34f, -0.3f, -0.2f, color, model);
        mesh.Vertex(0.17f, 0.3f, -0.1f, color, model);
        mesh.Vertex(0.34f, -0.3f, -0.2f, color, model);
        mesh.Vertex(0, 0.3f, 0.2f, color, model);
        mesh.Vertex(0, -0.3f, 0.4f, color, model);
        for (int vi = part1; vi + 1 < mesh.vertexCount(); vi += 2) mesh.Line(vi, vi + 1); mesh.AddRange(face1, material);
        int part2 = mesh.vertexCount(); int face2 = mesh.count();
        mesh.Vertex(-0.17f, 0.3f, -0.1f, color, model);
        mesh.Vertex(0.17f, 0.3f, -0.1f, color, model);
        mesh.Vertex(0, 0.3f, 0.2f, color, model);
        mesh.LineStrip(part2, mesh.vertexCount() - part2, true); mesh.AddRange(face2, material);
        int part3 = mesh.vertexCount(); int face3 = mesh.count();
        mesh.Vertex(-0.34f, -0.3f, -0.2f, color, model);
        mesh.Vertex(0.34f, -0.3f, -0.2f, color, model);
        mesh.Vertex(0, -0.3f, 0.4f, color, model);
        mesh.LineStrip(part3, mesh.vertexCount() - part3, true); mesh.AddRange(face3, material);
    }
}

class CounterBulletShape : MeshBuilder
{
    public void createMesh(Mesh mesh)
    {
        List<float> model = Transform.Identity(); List<float> color = null; Blend? blend = null;
        blend = GlBlend.SrcAlphaOneMinusSrcAlpha;
        color = [0, 0, 0, 1];
        int part1 = mesh.vertexCount(); int face1 = mesh.count();
        mesh.Vertex(0, 0, 0.5f, color, model);
        mesh.Vertex(0.5f, 0, 0, color, model);
        mesh.Vertex(0, 0.5f, 0, color, model);
        mesh.Vertex(-0.5f, 0, 0, color, model);
        mesh.Vertex(0, -0.5f, 0, color, model);
        mesh.Vertex(0.5f, 0, 0, color, model);
        mesh.Fan(part1, mesh.vertexCount() - part1); mesh.AddBlendRange(face1, blend);
        blend = GlBlend.SrcAlphaOne;
        model = Transform.Scale(model, 1.2f, 1.2f, 1.2f);
        color = [0.5f, 0.5f, 0.5f, 1];
        int part2 = mesh.vertexCount(); int face2 = mesh.count();
        mesh.Vertex(0, 0, 0.5f, color, model);
        mesh.Vertex(0.5f, 0, 0, color, model);
        mesh.Vertex(0, 0.5f, 0, color, model);
        mesh.Vertex(-0.5f, 0, 0, color, model);
        mesh.Vertex(0, -0.5f, 0, color, model);
        mesh.Vertex(0.5f, 0, 0, color, model);
        mesh.Fan(part2, mesh.vertexCount() - part2); mesh.AddBlendRange(face2, blend);
    }
}

class CounterBulletLineShape : MeshBuilder
{
    public void createMesh(Mesh mesh)
    {
        List<float> model = Transform.Identity(); List<float> color = null; int material = 0;
        model = Transform.Scale(model, 1.2f, 1.2f, 1.2f);
        int part1 = mesh.vertexCount(); int face1 = mesh.count();
        mesh.Vertex(0.5f, 0, 0, color, model);
        mesh.Vertex(0, 0.5f, 0, color, model);
        mesh.Vertex(-0.5f, 0, 0, color, model);
        mesh.Vertex(0, -0.5f, 0, color, model);
        mesh.LineStrip(part1, mesh.vertexCount() - part1, true); mesh.AddRange(face1, material);
        int part2 = mesh.vertexCount(); int face2 = mesh.count();
        mesh.Vertex(0, 0, 0.5f, color, model);
        mesh.Vertex(0.5f, 0, 0, color, model);
        mesh.Vertex(0, 0, 0.5f, color, model);
        mesh.Vertex(0, 0.5f, 0, color, model);
        mesh.Vertex(0, 0, 0.5f, color, model);
        mesh.Vertex(-0.5f, 0, 0, color, model);
        mesh.Vertex(0, 0, 0.5f, color, model);
        mesh.Vertex(0, -0.5f, 0, color, model);
        for (int vi = part2; vi + 1 < mesh.vertexCount(); vi += 2) mesh.Line(vi, vi + 1); mesh.AddRange(face2, material);
    }
}

class EnemyShape : Shape
{
    public required MeshShape meshShape;
    public static EnemyShape Make(MeshBuilder builder) =>
        new EnemyShape { meshShape = MeshShape.Make(builder) };

    public void draw_3(List<float> model, List<float> color, Blend? blend, Vector3 pos, float cd, float deg)
    {
        meshShape.draw_3(model, color, blend, pos, cd, deg);
    }

    public void draw_5(List<float> model, List<float> color, Blend? blend, Vector3 pos, float cd, float deg, float cnt, Vector size)
    {
        draw_6(model, color, blend, pos, cd, deg, cnt, size.x, size.y);
    }

    public void draw_6(List<float> model, List<float> color, Blend? blend, Vector3 pos, float cd, float deg, float cnt, float sx, float sy)
    {
        List<float> parent1 = model;
        model = Transform.Translate(model, pos.x, pos.y, pos.z);
        model = Transform.Rotate(model, cd * 180 / Math.PI, 0, 1, 0);
        model = Transform.Rotate(model, deg * 180 / Math.PI, 0, 0, 1);
        model = Transform.Scale(model, sx, sy, 1);
        model = Transform.Rotate(model, cnt * 3.0f, 0, 1, 0);
        meshShape.draw_0(model, color, blend);
        model = parent1;
    }

    public void close()
    {
        meshShape.close();
    }
}

class Enemy1Shape : MeshBuilder
{
    public void createMesh(Mesh mesh)
    {
        List<float> model = Transform.Identity(); List<float> color = null; Blend? blend = null;
        blend = GlBlend.SrcAlphaOneMinusSrcAlpha;
        List<float> parent1 = model;
        model = Transform.Translate(model, 0, -0.6f, 0);
        model = Transform.Scale(model, 0.5f, 1.4f, 0.5f);
        PyramidShape.appendShadow(mesh, model, color, blend, 0.5f, 0.5f, 0.3f);
        model = parent1;
        List<float> parent2 = model;
        model = Transform.Rotate(model, 120, 0, 0, 1);
        model = Transform.Translate(model, 0.5f, -0.2f, 0);
        model = Transform.Scale(model, 0.4f, 1.0f, 0.4f);
        PyramidShape.appendShadow(mesh, model, color, blend, 0.2f, 0.2f, 0.5f);
        model = parent2;
        color = [0.2f, 0.2f, 0.5f, 1];
        List<float> parent3 = model;
        model = Transform.Rotate(model, 240, 0, 0, 1);
        model = Transform.Translate(model, -0.5f, -0.2f, 0);
        model = Transform.Scale(model, 0.4f, 1.0f, 0.4f);
        PyramidShape.appendShadow(mesh, model, color, blend, 0.2f, 0.2f, 0.5f);
        model = parent3;
        color = [1, 1, 0.6f, 1];
        List<float> parent4 = model;
        model = Transform.Translate(model, 0, -0.6f, 0);
        model = Transform.Scale(model, 0.3f, 1.2f, 0.3f);
        PyramidShape.append(mesh, model, color, blend);
        model = parent4;
        color = [0.5f, 0.5f, 1, 1];
        List<float> parent5 = model;
        model = Transform.Rotate(model, 120, 0, 0, 1);
        model = Transform.Translate(model, 0.5f, -0.2f, 0);
        model = Transform.Scale(model, 0.2f, 0.8f, 0.2f);
        PyramidShape.append(mesh, model, color, blend);
        model = parent5;
        color = [0.5f, 0.5f, 1, 1];
        List<float> parent6 = model;
        model = Transform.Rotate(model, 240, 0, 0, 1);
        model = Transform.Translate(model, -0.5f, -0.2f, 0);
        model = Transform.Scale(model, 0.2f, 0.8f, 0.2f);
        PyramidShape.append(mesh, model, color, blend);
        model = parent6;
        blend = GlBlend.SrcAlphaOne;
    }
}

class Enemy1TrailShape : MeshBuilder
{
    public void createMesh(Mesh mesh)
    {
        List<float> model = Transform.Identity(); List<float> color = null;
        List<float> parent1 = model;
        model = Transform.Translate(model, 0, -0.6f, 0);
        model = Transform.Scale(model, 0.3f, 1.2f, 0.3f);
        PyramidShape.appendLineShape(mesh, model, color, false, null);
        model = parent1;
        List<float> parent2 = model;
        model = Transform.Rotate(model, 120, 0, 0, 1);
        model = Transform.Translate(model, 0.5f, -0.2f, 0);
        model = Transform.Scale(model, 0.2f, 0.8f, 0.2f);
        PyramidShape.appendLineShape(mesh, model, color, false, null);
        model = parent2;
        List<float> parent3 = model;
        model = Transform.Rotate(model, 240, 0, 0, 1);
        model = Transform.Translate(model, -0.5f, -0.2f, 0);
        model = Transform.Scale(model, 0.2f, 0.8f, 0.2f);
        PyramidShape.appendLineShape(mesh, model, color, false, null);
        model = parent3;
    }
}

class Enemy2Shape : MeshBuilder
{
    public void createMesh(Mesh mesh)
    {
        List<float> model = Transform.Identity(); List<float> color = null; Blend? blend = null;
        blend = GlBlend.SrcAlphaOneMinusSrcAlpha;
        List<float> parent1 = model;
        model = Transform.Translate(model, 0, -0.5f, 0);
        model = Transform.Scale(model, 0.5f, 1.2f, 0.5f);
        PyramidShape.appendShadow(mesh, model, color, blend, 0.5f, 0.4f, 0.5f);
        model = parent1;
        List<float> parent2 = model;
        model = Transform.Rotate(model, 60, 0, 0, 1);
        model = Transform.Translate(model, 0.6f, -0.7f, 0);
        model = Transform.Scale(model, 0.4f, 1.4f, 0.4f);
        PyramidShape.appendShadow(mesh, model, color, blend, 0.9f, 0.6f, 0.5f);
        model = parent2;
        List<float> parent3 = model;
        model = Transform.Rotate(model, 300, 0, 0, 1);
        model = Transform.Translate(model, -0.6f, -0.7f, 0);
        model = Transform.Scale(model, 0.4f, 1.4f, 0.4f);
        PyramidShape.appendShadow(mesh, model, color, blend, 0.9f, 0.6f, 0.5f);
        model = parent3;
        color = [1, 0.9f, 1.0f, 1];
        List<float> parent4 = model;
        model = Transform.Translate(model, 0, -0.5f, 0);
        model = Transform.Scale(model, 0.3f, 1.0f, 0.3f);
        PyramidShape.append(mesh, model, color, blend);
        model = parent4;
        color = [0.9f, 0.6f, 0.5f, 1];
        List<float> parent5 = model;
        model = Transform.Rotate(model, 60, 0, 0, 1);
        model = Transform.Translate(model, 0.6f, -0.7f, 0);
        model = Transform.Scale(model, 0.2f, 1.2f, 0.2f);
        PyramidShape.append(mesh, model, color, blend);
        model = parent5;
        color = [0.9f, 0.6f, 0.5f, 1];
        List<float> parent6 = model;
        model = Transform.Rotate(model, 300, 0, 0, 1);
        model = Transform.Translate(model, -0.6f, -0.7f, 0);
        model = Transform.Scale(model, 0.2f, 1.2f, 0.2f);
        PyramidShape.append(mesh, model, color, blend);
        model = parent6;
        blend = GlBlend.SrcAlphaOne;
    }
}

class Enemy2TrailShape : MeshBuilder
{
    public void createMesh(Mesh mesh)
    {
        List<float> model = Transform.Identity(); List<float> color = null;
        List<float> parent1 = model;
        model = Transform.Translate(model, 0, -0.5f, 0);
        model = Transform.Scale(model, 0.3f, 1.0f, 0.3f);
        PyramidShape.appendLineShape(mesh, model, color, false, null);
        model = parent1;
        List<float> parent2 = model;
        model = Transform.Rotate(model, 60, 0, 0, 1);
        model = Transform.Translate(model, 0.6f, -0.7f, 0);
        model = Transform.Scale(model, 0.2f, 1.2f, 0.2f);
        PyramidShape.appendLineShape(mesh, model, color, false, null);
        model = parent2;
        List<float> parent3 = model;
        model = Transform.Rotate(model, 300, 0, 0, 1);
        model = Transform.Translate(model, -0.6f, -0.7f, 0);
        model = Transform.Scale(model, 0.2f, 1.2f, 0.2f);
        PyramidShape.appendLineShape(mesh, model, color, false, null);
        model = parent3;
    }
}

class Enemy3Shape : MeshBuilder
{
    public void createMesh(Mesh mesh)
    {
        List<float> model = Transform.Identity(); List<float> color = null; Blend? blend = null;
        blend = GlBlend.SrcAlphaOneMinusSrcAlpha;
        List<float> parent1 = model;
        model = Transform.Translate(model, 0, -0.4f, 0);
        model = Transform.Scale(model, 0.5f, 1.4f, 0.5f);
        PyramidShape.appendShadow(mesh, model, color, blend, 0.5f, 0.5f, 0.3f);
        model = parent1;
        List<float> parent2 = model;
        model = Transform.Rotate(model, 150, 0, 0, 1);
        model = Transform.Translate(model, 0.5f, 0.2f, 0);
        model = Transform.Scale(model, 0.4f, 1.0f, 0.4f);
        PyramidShape.appendShadow(mesh, model, color, blend, 0.2f, 0.2f, 0.5f);
        model = parent2;
        color = [0.2f, 0.2f, 0.5f, 1];
        List<float> parent3 = model;
        model = Transform.Rotate(model, 210, 0, 0, 1);
        model = Transform.Translate(model, -0.5f, 0.2f, 0);
        model = Transform.Scale(model, 0.4f, 1.0f, 0.4f);
        PyramidShape.appendShadow(mesh, model, color, blend, 0.2f, 0.2f, 0.5f);
        model = parent3;
        color = [1, 0.6f, 0.9f, 1];
        List<float> parent4 = model;
        model = Transform.Translate(model, 0, -0.4f, 0);
        model = Transform.Scale(model, 0.3f, 1.2f, 0.3f);
        PyramidShape.append(mesh, model, color, blend);
        model = parent4;
        color = [0.3f, 0.5f, 1, 1];
        List<float> parent5 = model;
        model = Transform.Rotate(model, 150, 0, 0, 1);
        model = Transform.Translate(model, 0.5f, 0.2f, 0);
        model = Transform.Scale(model, 0.2f, 0.8f, 0.2f);
        PyramidShape.append(mesh, model, color, blend);
        model = parent5;
        color = [0.3f, 0.5f, 1, 1];
        List<float> parent6 = model;
        model = Transform.Rotate(model, 210, 0, 0, 1);
        model = Transform.Translate(model, -0.5f, 0.2f, 0);
        model = Transform.Scale(model, 0.2f, 0.8f, 0.2f);
        PyramidShape.append(mesh, model, color, blend);
        model = parent6;
        blend = GlBlend.SrcAlphaOne;
    }
}

class Enemy3TrailShape : MeshBuilder
{
    public void createMesh(Mesh mesh)
    {
        List<float> model = Transform.Identity(); List<float> color = null;
        List<float> parent1 = model;
        model = Transform.Translate(model, 0, -0.4f, 0);
        model = Transform.Scale(model, 0.3f, 1.2f, 0.3f);
        PyramidShape.appendLineShape(mesh, model, color, false, null);
        model = parent1;
        List<float> parent2 = model;
        model = Transform.Rotate(model, 150, 0, 0, 1);
        model = Transform.Translate(model, 0.5f, 0.2f, 0);
        model = Transform.Scale(model, 0.2f, 0.8f, 0.2f);
        PyramidShape.appendLineShape(mesh, model, color, false, null);
        model = parent2;
        List<float> parent3 = model;
        model = Transform.Rotate(model, 210, 0, 0, 1);
        model = Transform.Translate(model, -0.5f, 0.2f, 0);
        model = Transform.Scale(model, 0.2f, 0.8f, 0.2f);
        PyramidShape.appendLineShape(mesh, model, color, false, null);
        model = parent3;
    }
}

class TriangleParticleShape : MeshBuilder
{
    public void createMesh(Mesh mesh)
    {
        List<float> model = Transform.Identity(); List<float> color = null; int material = 0;
        int part1 = mesh.vertexCount(); int face1 = mesh.count();
        mesh.Vertex(0, 0.5f, 0, color, model);
        mesh.Vertex(0.4f, -0.3f, 0, color, model);
        mesh.Vertex(-0.4f, -0.3f, 0, color, model);
        mesh.LineStrip(part1, mesh.vertexCount() - part1, true); mesh.AddRange(face1, material);
    }
}

class PillarShape
{
    public const float TICKNESS = 4.0f;
    public const float RADIUS_RATIO = 0.3f;
    public required MeshShape meshShape;
    public static PillarShape Make(MeshBuilder builder) =>
        new PillarShape { meshShape = MeshShape.Make(builder) };

    public static void appendPillar(Mesh mesh, List<float> model, List<float> color, float r, float g, float b, bool outside = false)
    {
        Blend? blend = GlBlend.SrcAlphaOneMinusSrcAlpha;
        int part1 = mesh.vertexCount(); int face1 = mesh.count();
        color = [r, g, b, 1];
        for (int i = 0; i < 8; i++)
        {
            float d = Math.PI * 2 * i / 8;
            mesh.Vertex(GameMath.sin(d) * Field.CIRCLE_RADIUS * RADIUS_RATIO, TICKNESS, GameMath.cos(d) * Field.CIRCLE_RADIUS * RADIUS_RATIO, color, model);
            d = d + (Math.PI * 2 / 8);
            mesh.Vertex(GameMath.sin(d) * Field.CIRCLE_RADIUS * RADIUS_RATIO, TICKNESS, GameMath.cos(d) * Field.CIRCLE_RADIUS * RADIUS_RATIO, color, model);
            mesh.Vertex(GameMath.sin(d) * Field.CIRCLE_RADIUS * RADIUS_RATIO, -TICKNESS, GameMath.cos(d) * Field.CIRCLE_RADIUS * RADIUS_RATIO, color, model);
            d = d - (Math.PI * 2 / 8);
            mesh.Vertex(GameMath.sin(d) * Field.CIRCLE_RADIUS * RADIUS_RATIO, -TICKNESS, GameMath.cos(d) * Field.CIRCLE_RADIUS * RADIUS_RATIO, color, model);
        }

        mesh.Quads(part1, mesh.vertexCount() - part1); mesh.AddBlendRange(face1, blend);
        if (!((outside)))
        {
            color = [r, g, b, 1];
            int part2 = mesh.vertexCount(); int face2 = mesh.count();
            for (int i = 0; i < 8; i++)
            {
                float d = Math.PI * 2 * i / 8;
                mesh.Vertex(0, TICKNESS, 0, color, model);
                mesh.Vertex(GameMath.sin(d) * Field.CIRCLE_RADIUS * RADIUS_RATIO, TICKNESS, GameMath.cos(d) * Field.CIRCLE_RADIUS * RADIUS_RATIO, color, model);
                d = d + (Math.PI * 2 / 8);
                mesh.Vertex(GameMath.sin(d) * Field.CIRCLE_RADIUS * RADIUS_RATIO, TICKNESS, GameMath.cos(d) * Field.CIRCLE_RADIUS * RADIUS_RATIO, color, model);
                d = d - (Math.PI * 2 / 8);
                mesh.Vertex(0, -TICKNESS, 0, color, model);
                mesh.Vertex(GameMath.sin(d) * Field.CIRCLE_RADIUS * RADIUS_RATIO, -TICKNESS, GameMath.cos(d) * Field.CIRCLE_RADIUS * RADIUS_RATIO, color, model);
                d = d + (Math.PI * 2 / 8);
                mesh.Vertex(GameMath.sin(d) * Field.CIRCLE_RADIUS * RADIUS_RATIO, -TICKNESS, GameMath.cos(d) * Field.CIRCLE_RADIUS * RADIUS_RATIO, color, model);
            }

            for (int vi = part2; vi + 2 < mesh.vertexCount(); vi += 3) mesh.Triangle(vi, vi + 1, vi + 2); mesh.AddBlendRange(face2, blend);
        }

        color = [0.1f, 0.1f, 0.1f, 1];
        for (int i = 0; i < 8; i++)
        {
            float d = Math.PI * 2 * i / 8;
            int part3 = mesh.vertexCount(); int face3 = mesh.count();
            mesh.Vertex(GameMath.sin(d) * Field.CIRCLE_RADIUS * RADIUS_RATIO, TICKNESS, GameMath.cos(d) * Field.CIRCLE_RADIUS * RADIUS_RATIO, color, model);
            d = d + (Math.PI * 2 / 8);
            mesh.Vertex(GameMath.sin(d) * Field.CIRCLE_RADIUS * RADIUS_RATIO, TICKNESS, GameMath.cos(d) * Field.CIRCLE_RADIUS * RADIUS_RATIO, color, model);
            mesh.Vertex(GameMath.sin(d) * Field.CIRCLE_RADIUS * RADIUS_RATIO, -TICKNESS, GameMath.cos(d) * Field.CIRCLE_RADIUS * RADIUS_RATIO, color, model);
            d = d - (Math.PI * 2 / 8);
            mesh.Vertex(GameMath.sin(d) * Field.CIRCLE_RADIUS * RADIUS_RATIO, -TICKNESS, GameMath.cos(d) * Field.CIRCLE_RADIUS * RADIUS_RATIO, color, model);
            mesh.LineStrip(part3, mesh.vertexCount() - part3); mesh.AddBlendRange(face3, blend);
        }

        blend = GlBlend.SrcAlphaOne;
    }

    public void draw_2(List<float> model, List<float> color, Blend? blend, float y, float deg)
    {
        List<float> parent1 = model;
        model = Transform.Translate(model, 0, y, 0);
        model = Transform.Rotate(model, deg * 180 / Math.PI, 0, 1, 0);
        meshShape.draw_0(model, color, blend);
        model = parent1;
    }

    public void close()
    {
        meshShape.close();
    }
}

class Pillar1Shape : MeshBuilder
{
    public void createMesh(Mesh mesh)
    {
        List<float> model = Transform.Identity(); List<float> color = null;
        model = Transform.Scale(model, 0.6f, 1.0f, 0.6f);
        PillarShape.appendPillar(mesh, model, color, 0.5f, 0.4f, 0.4f);
    }
}

class Pillar2Shape : MeshBuilder
{
    public void createMesh(Mesh mesh)
    {
        List<float> model = Transform.Identity(); List<float> color = null;
        model = Transform.Scale(model, 0.8f, 1.0f, 0.8f);
        PillarShape.appendPillar(mesh, model, color, 0.6f, 0.3f, 0.3f);
    }
}

class Pillar3Shape : MeshBuilder
{
    public void createMesh(Mesh mesh)
    {
        List<float> model = Transform.Identity(); List<float> color = null;
        PillarShape.appendPillar(mesh, model, color, 0.5f, 0.5f, 0.4f);
    }
}

class Pillar4Shape : MeshBuilder
{
    public void createMesh(Mesh mesh)
    {
        List<float> model = Transform.Identity(); List<float> color = null;
        model = Transform.Scale(model, 1.1f, 1.0f, 1.1f);
        PillarShape.appendPillar(mesh, model, color, 0.5f, 0.4f, 0.5f);
    }
}

class OutsidePillarShape : MeshBuilder
{
    public void createMesh(Mesh mesh)
    {
        List<float> model = Transform.Identity(); List<float> color = null;
        model = Transform.Scale(model, 7.0f, 3.0f, 7.0f);
        PillarShape.appendPillar(mesh, model, color, 0.2f, 0.2f, 0.3f, true);
    }
}
