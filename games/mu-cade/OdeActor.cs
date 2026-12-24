using Lub;
// Copyright 2006 Kenta Cho. Some rights reserved.

class ContactJoint
{
    // TODO(tcs): give jointID a value
    public OdeHandle jointID;
    public int bodyIdx = 0;
    public Vector3 pos = new Vector3 { };
    public Vector3 feedbackForce = new Vector3 { };
}

interface OdeActor
{
    public OdeBody getOde();
    public bool getExists();
    public void setExists(bool exists);
    public void collide_2(OdeActor actor, Collision flags);
    public void clearContactJoint();
    public void checkFeedbackForce();
    public void remove_0();
}

// The body and geoms of one actor. World registration, exists and clearContactJoint go through the owner, so an actor's own clearContactJoint runs from set_1.
class OdeBody
{
    public required OdeActor owner;
    public static bool collided = false;
    // TODO(tcs): give world a value
    public World world;
    // TODO(tcs): give _bodyId a value
    public OdeHandle _bodyId;
    public List<OdeHandle> geomId = McdArrays.Make<OdeHandle>(8, () => null);
    public List<OdeHandle> transformedGeomId = McdArrays.Make<OdeHandle>(8, () => null);
    public int geomNum = 0;
    public int trGeomNum = 0;
    public int contactJointNum = 0;
    // TODO(tcs): give contactJoint a value
    public List<ContactJoint> contactJoint;
    public bool bodyCreated = false;
    public static Vector3 vvct = new Vector3 { };
    public static Vector3 force = new Vector3 { };

    public static void initFirst()
    {
    }

    public void setWorld(World w)
    {
        world = w;
    }

    public void init_1_Boolean(bool feedback = false)
    {
        if (feedback)
            contactJoint = McdArrays.Make(16, () => new ContactJoint { });
        bodyCreated = false;
    }

    public void set_1(bool withBody = true)
    {
        if (withBody)
        {
            _bodyId = world.bodyCreate(owner);
            bodyCreated = true;
            McdPhysics.BodyGravity(_bodyId, 0);
        }
        else
            world.storeOdeActor(null, owner);
        geomNum = 0;
        trGeomNum = 0;
        owner.clearContactJoint();
        owner.setExists(true);
    }

    public void remove_0()
    {
        removeBodyAndGeom();
        removeExistence();
    }

    public void removeBodyAndGeom()
    {
        if (!(owner.getExists()))
            return;
        for (int i_0 = 0; i_0 < trGeomNum; i_0++)
            McdPhysics.GeomDestroy(transformedGeomId[i_0]);
        for (int i_1 = 0; i_1 < geomNum; i_1++)
            McdPhysics.GeomDestroy(geomId[i_1]);
        if (bodyCreated)
        {
            world.bodyDestroy(_bodyId);
            bodyCreated = false;
        }
    }

    public void removeExistence()
    {
        owner.setExists(false);
    }

    public void setMass_1(OdeMass mass)
    {
        McdPhysics.BodyMass(_bodyId, mass);
    }

    public void addGeom_1(OdeHandle geom)
    {
        if (geomNum >= 8)
            return;
        if (bodyCreated)
            McdPhysics.GeomBody(geom, _bodyId);
        geomId[geomNum] = geom;
        geomNum++;
    }

    public void addTransformedGeom(OdeHandle geom)
    {
        if (trGeomNum < 8)
        {
            transformedGeomId[trGeomNum] = geom;
            trGeomNum++;
        }
    }

    public void addForce(float x = 0, float y = 0, float z = 0)
    {
        McdPhysics.BodyForce(_bodyId, x, y, z);
    }

    public void addRelForce(float x = 0, float y = 0, float z = 0)
    {
        McdPhysics.BodyRelForce(_bodyId, x, y, z);
    }

    public void addRelForceAtRelPos(float x, float y, float z, float ox, float oy, float oz)
    {
        McdPhysics.BodyForceAt(_bodyId, x, y, z, ox, oy, oz);
    }

    public void addTorque(float x = 0, float y = 0, float z = 0)
    {
        McdPhysics.BodyForce(_bodyId, x, y, z);
    }

    public Vector3 getForce()
    {
        var f = McdPhysics.BodyVector(_bodyId, 3);
        force.x = f[0];
        force.y = f[1];
        force.z = f[2];
        return force;
    }

    public void reset()
    {
        resetLinearVel();
        resetAngularVel();
        resetForce();
        resetTorque();
    }

    public List<float> getLinearVel()
    {
        return McdPhysics.BodyVector(_bodyId, 1);
    }

    public void setLinearVel(Vec3 v)
    {
        McdPhysics.BodyVelocity(_bodyId, v.X, v.Y, v.Z);
    }

    public List<float> getAngularVel()
    {
        return McdPhysics.BodyVector(_bodyId, 2);
    }

    public void setAngularVel(Vec3 v)
    {
        McdPhysics.BodyAngularVelocity(_bodyId, v.X, v.Y, v.Z);
    }

    public void resetLinearVel()
    {
        McdPhysics.BodyVelocity(_bodyId, 0, 0, 0);
    }

    public void resetAngularVel()
    {
        McdPhysics.BodyAngularVelocity(_bodyId, 0, 0, 0);
    }

    public void resetForce()
    {
        McdPhysics.BodySetForce(_bodyId, 0, 0, 0);
    }

    public void resetTorque()
    {
        McdPhysics.BodySetTorque(_bodyId, 0, 0, 0);
    }

    public void slowLinearVel(float ratio = 0.1f)
    {
        var v = getLinearVel();
        setLinearVel(new Vec3(v[0] * (1 - ratio), v[1] * (1 - ratio), v[2] * (1 - ratio)));
    }

    public void slowAngularVel(float ratio = 0.1f)
    {
        var v = getAngularVel();
        setAngularVel(new Vec3(v[0] * (1 - ratio), v[1] * (1 - ratio), v[2] * (1 - ratio)));
    }

    public void limitLinearVel(float max, float ratio = 0.1f)
    {
        var v = getLinearVel();
        float size = GameMath.sqrt(v[0] * v[0] + v[1] * v[1] + v[2] * v[2]);
        if (size > max)
        {
            float p = 1 + (max / size - 1) * ratio;
            setLinearVel(new Vec3(v[0] * p, v[1] * p, v[2] * p));
        }
    }

    public void limitAngularVel(float max, float ratio = 0.1f)
    {
        var v = getAngularVel();
        float size = GameMath.sqrt(v[0] * v[0] + v[1] * v[1] + v[2] * v[2]);
        if (size > max)
        {
            float p = 1 + (max / size - 1) * ratio;
            setAngularVel(new Vec3(v[0] * p, v[1] * p, v[2] * p));
        }
    }

    public void enableBody()
    {
        McdPhysics.BodyEnable(_bodyId);
    }

    public void disableBody()
    {
        McdPhysics.BodyDisable(_bodyId);
    }

    public void setDeg(float d)
    {
        McdPhysics.BodyRotation(_bodyId, [GameMath.cos(d), -GameMath.sin(d), 0, 0, GameMath.sin(d), GameMath.cos(d), 0, 0, 0, 0, 1, 0]);
    }

    public float getDeg()
    {
        var r = McdPhysics.BodyVector(_bodyId, 4);
        return (GameMath.atan2(-r[1], r[0]) + GameMath.atan2(r[4], r[5])) / 2;
    }

    public void getRot(List<float> m)
    {
        var r = McdPhysics.BodyVector(_bodyId, 4);
        m[0] = r[0];
        m[1] = r[4];
        m[2] = r[8];
        m[3] = 0;
        m[4] = r[1];
        m[5] = r[5];
        m[6] = r[9];
        m[7] = 0;
        m[8] = r[2];
        m[9] = r[6];
        m[10] = r[10];
        m[11] = 0;
        m[12] = 0;
        m[13] = 0;
        m[14] = 0;
        m[15] = 1;
    }

    public void setRot(List<float> r)
    {
        McdPhysics.BodyRotation(_bodyId, [r[0], r[4], r[8], 0, r[1], r[5], r[9], 0, r[2], r[6], r[10], 0]);
    }

    public void clearContactJoint()
    {
        contactJointNum = 0;
    }

    public void addContactJoint(float x, float y, float z, OdeHandle joint, int body)
    {
        if (contactJointNum >= 16)
            return;
        var c = contactJoint[contactJointNum];
        contactJointNum++;
        c.pos.x = x;
        c.pos.y = y;
        c.pos.z = z;
        c.jointID = joint;
        c.bodyIdx = body;
    }

    public void getFeedbackForce()
    {
        for (int i = 0; i < contactJointNum; i++)
        {
            var c = contactJoint[i];
            var f = McdPhysics.Feedback(c.jointID, c.bodyIdx);
            c.feedbackForce.x = f[0];
            c.feedbackForce.y = f[1];
            c.feedbackForce.z = f[2];
        }
    }

    public bool checkCollide()
    {
        collided = false;
        for (int i = 0; i < geomNum; i++)
        {
            // TODO(tcs): a lambda is one expression: a loop, or data that is given back
            McdPhysics.CollideWith(geomId[i], world.space, (OdeHandle a, OdeHandle b) =>
            {
                collided = true;
            });
            if (collided)
                break;
        }

        return collided;
    }

    public void doCollide()
    {
        // TODO(tcs): this is no TinyC#: lambda with types
        for (int i = 0; i < geomNum; i++)
            McdPhysics.CollideWith(geomId[i], world.space, (OdeHandle a,OdeHandle b)=>World.nearCallback(a,b));
    }

    public OdeHandle bodyId()
    {
        return _bodyId;
    }
}

// TODO(tcs): this is no TinyC#: where
class OdeActorPool<T> where T : Actor, OdeActor
{
    public required ActorPool<T> pool;
    public required List<T> actor;
    // TODO(tcs): this is no TinyC#: type object
    public static OdeActorPool<T> Make(int n, List<object> args, Func<T> create)
    {
        var itsPool = ActorPool<T>.Make(n, args, create);
        return new OdeActorPool<T> { pool = itsPool, actor = itsPool.actor };
    }

    public T getInstance()
    {
        return pool.getInstance();
    }

    public List<T> getMultipleInstances(int n)
    {
        return pool.getMultipleInstances(n);
    }

    public void move_0()
    {
        pool.move_0();
    }

    public void draw(List<float> model, List<float> tint, Blend? blend, string key, Mesh target = null)
    {
        pool.draw(model, tint, blend, key, target);
    }

    public void init_1_World(World world)
    {
        foreach (var a in actor)
            a.getOde().setWorld(world);
    }

    public void clearContactJoint()
    {
        foreach (var a in actor)
            if (a.getExists())
                a.clearContactJoint();
    }

    public void checkFeedbackForce()
    {
        foreach (var a in actor)
            if (a.getExists())
                a.checkFeedbackForce();
    }

    public void clear()
    {
        foreach (var a in actor)
            if (a.getExists())
                a.remove_0();
        pool.actorIdx = 0;
    }
}
