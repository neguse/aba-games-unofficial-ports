// Copyright 2005 Kenta Cho. Some rights reserved.
using Lub;

interface Drawable
{
    public void draw(List<float> model, List<float> color, Blend? blend);
}

interface Collidable
{
    public Vector getCollision();
    public bool checkCollision(float ax, float ay, Collidable shape = null);
}

interface DrawableShape : Drawable
{
    public void close();
}

static class ShapeMesh
{
    static int nextMesh = 0;
    public static Mesh create()
    {
        Mesh mesh = new Mesh { key = $"shape-{nextMesh}" }; nextMesh++;
        return mesh;
    }

    public static void draw(Mesh mesh, int opaqueCount, List<float> model, List<float> color, Blend? blend)
    {
        if (opaqueCount > 0)
            Gfx.Draw(Game.shader, opaqueCount, mesh.Bindings(model, color, 1),
                new DrawOptions { Depth = false, Cull = GfxCull.None });
        if (mesh.count() > opaqueCount)
            Gfx.Draw(Game.shader, mesh.count() - opaqueCount, mesh.Bindings(model, color, 1, opaqueCount / 3),
                new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = blend });
    }
}

class ResizableDrawable : Drawable, Collidable
{
    public Vector getCollision()
    {
        return collisionBounds();
    }

    public bool checkCollision(float ax, float ay, Collidable shape = null)
    {
        float cx = 0;
        float cy = 0;
        if (shape != null)
        {
            cx = collisionBounds().x + shape.getCollision().x;
            cy = collisionBounds().y + shape.getCollision().y;
        }
        else
        {
            cx = collisionBounds().x;
            cy = collisionBounds().y;
        }

        if ((ax <= cx) && (ay <= cy))
            return true;
        else
            return false;
    }

    // TODO(tcs): give _shape a value
    public Drawable _shape;
    public float _size = 0;
    public Vector _collision = new Vector { };
    public void draw(List<float> model, List<float> color, Blend? blend)
    {
        model = Transform.Scale(model, _size, _size, _size);
        _shape.draw(model, color, blend);
    }

    // TODO(tcs): make this property two methods, or a field
    public Drawable shape()
    {
        get
        {
            return _shape;
        }

        set
        {
            _shape = value;
        }
    }

    // TODO(tcs): make this property two methods, or a field
    public float size()
    {
        get
        {
            return _size;
        }

        set
        {
            _size = value;
        }
    }

    public Vector collisionBounds()
    {
        Collidable cd = (Collidable)_shape;
        // TODO(tcs): a question about the kind of a class: a union, an enum of kinds or a method of an interface
        if ((_shape is CollidableBaseShape) || (_shape is DestructiveBulletShape) || (_shape is ShotShape))
        {
            _collision.x = cd.getCollision().x * _size;
            _collision.y = cd.getCollision().y * _size;
            return _collision;
        }
        else
        {
            return null;
        }
    }
}
