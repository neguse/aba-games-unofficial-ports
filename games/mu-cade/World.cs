// Copyright 2006 Kenta Cho. Some rights reserved.

class Collision
{
    public bool hit = false;
    public bool feedback = false;
}

class World
{
    public static OdeHandle world = OdeHandle.None;
    public static OdeHandle contactGroup = OdeHandle.None;
    // body の持ち主。
    static Dictionary<OdeHandle, OdeActor> actor = [];
    public OdeHandle space = OdeHandle.None;
    public bool initialized = false;
    public void init_0()
    {
        world = Ode.WorldCreate();
        Ode.WorldConfigure(world);
        space = Ode.SpaceCreate();
        contactGroup = Ode.GroupCreate();
        actor = [];
        initialized = true;
    }

    public void close()
    {
        if (!(initialized))
            return;
        Ode.GroupDestroy(contactGroup);
        Ode.SpaceDestroy(space);
        Ode.WorldDestroy(world);
        initialized = false;
    }

    public void move_1(float step)
    {
        _ = Ode.Collide(space, (a, b) => nearCallback(a, b));
        Ode.WorldStep(world);
    }

    public void resetJointFeedback()
    {
        Ode.ResetFeedback();
    }

    public void removeAllContactJoints()
    {
        Ode.GroupEmpty(contactGroup);
    }

    public void setGravity(float x, float y, float z)
    {
        Ode.WorldGravity(world, x, y, z);
    }

    public void createPlane(float a, float b, float c, float d)
    {
        _ = Ode.Plane(space, a, b, c, d);
    }

    public OdeHandle bodyCreate(OdeActor a)
    {
        var id = Ode.BodyCreate(world);
        actor[id] = a;
        return id;
    }

    public void bodyDestroy(OdeHandle id)
    {
        actor.Remove(id);
        Ode.BodyDestroy(id);
    }

    // body の無い geom は床のもの。
    static OdeActor actorOf(OdeHandle body)
    {
        return body == OdeHandle.None ? Game.manager.field.floorWall : actor[body];
    }

    public static bool nearCallback(OdeHandle o1, OdeHandle o2)
    {
        var b1 = Ode.GetBody(o1);
        var b2 = Ode.GetBody(o2);
        if (b1 == b2)
            return true;
        var a1 = actorOf(b1);
        var a2 = actorOf(b2);
        var f1 = new Collision { };
        var f2 = new Collision { };
        a1.collide_2(a2, f1);
        a2.collide_2(a1, f2);
        if (!(f1.hit) && !(f2.hit))
            return true;
        foreach (var c in Ode.Contacts(world, contactGroup, o1, o2, f1.feedback || f2.feedback))
        {
            if (f1.feedback)
                a1.getOde().addContactJoint(c, 1);
            if (f2.feedback)
                a2.getOde().addContactJoint(c, 2);
        }

        return true;
    }
}
