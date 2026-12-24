// Copyright 2006 Kenta Cho. Some rights reserved.

class Collision
{
    public bool hit = false;
    public bool feedback = false;
}

class World
{
    // TODO(tcs): give world a value
    public static OdeHandle world;
    // TODO(tcs): give contactGroup a value
    public static OdeHandle contactGroup;
    public static Dictionary<OdeHandle, OdeActor> actor = [];
    // TODO(tcs): give staticActor a value
    public static OdeActor staticActor;
    // TODO(tcs): give space a value
    public OdeHandle space;
    public bool initialized = false;
    public void init_0()
    {
        world = McdPhysics.WorldCreate();
        McdPhysics.WorldConfigure(world);
        space = McdPhysics.SpaceCreate();
        contactGroup = McdPhysics.GroupCreate();
        actor = [];
        initialized = true;
    }

    public void close()
    {
        if (!(initialized))
            return;
        McdPhysics.GroupDestroy(contactGroup);
        McdPhysics.SpaceDestroy(space);
        McdPhysics.WorldDestroy(world);
        initialized = false;
    }

    public void move_1(float step)
    {
        McdPhysics.Collide(space, nearCallback);
        McdPhysics.WorldStep(world);
    }

    public void resetJointFeedback()
    {
        McdPhysics.ResetFeedback();
    }

    public void removeAllContactJoints()
    {
        McdPhysics.GroupEmpty(contactGroup);
    }

    public void setGravity(float x, float y, float z)
    {
        McdPhysics.WorldGravity(world, x, y, z);
    }

    public void createPlane(float a, float b, float c, float d)
    {
        _ = McdPhysics.Plane(space, a, b, c, d);
    }

    public OdeHandle bodyCreate(OdeActor a)
    {
        var id = McdPhysics.BodyCreate(world);
        storeOdeActor(id, a);
        return id;
    }

    public void storeOdeActor(OdeHandle id, OdeActor a)
    {
        if (id == null)
            staticActor = a;
        else
            actor[id] = a;
    }

    public void bodyDestroy(OdeHandle id)
    {
        actor.Remove(id);
        McdPhysics.BodyDestroy(id);
    }

    public static void nearCallback(OdeHandle o1, OdeHandle o2)
    {
        var b1 = McdPhysics.GetBody(o1);
        var b2 = McdPhysics.GetBody(o2);
        if (McdPhysics.Same(b1, b2))
            return;
        var a1 = b1 == null ? staticActor : actor[b1];
        var a2 = b2 == null ? staticActor : actor[b2];
        var f1 = new Collision { };
        var f2 = new Collision { };
        a1.collide_2(a2, f1);
        a2.collide_2(a1, f2);
        if (!(f1.hit) && !(f2.hit))
            return;
        foreach (var c in McdPhysics.Contacts(world, contactGroup, o1, o2, f1.feedback || f2.feedback))
        {
            if (f1.feedback)
                a1.getOde().addContactJoint(c.X, c.Y, c.Z, c.Joint, 1);
            if (f2.feedback)
                a2.getOde().addContactJoint(c.X, c.Y, c.Z, c.Joint, 2);
        }
    }
}
