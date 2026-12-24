using Lub;
// Copyright 2006 Kenta Cho. Some rights reserved.

class ContactJoint
{
    public OdeHandle jointID = OdeHandle.None;
    public int bodyIdx = 0;
    public Vector3 pos = new Vector3 { };
    public Vector3 feedbackForce = new Vector3 { };
}

// ODE の body か geom を持つもの。
union OdeActor(Enemy, Ship, ShipTail, SimpleBullet, Shot, EnhancedShot, Wall)
{
    public OdeBody getOde()
    {
        return this switch
        {
            Enemy a => a.ode,
            Ship a => a.ode,
            ShipTail a => a.ode,
            SimpleBullet a => a.ode,
            Shot a => a.ode,
            EnhancedShot a => a.ode,
            Wall a => a.ode,
        };
    }

    // actor と近づいた。当たるかどうかを flags に書く。
    public void collide_2(OdeActor actor, Collision flags)
    {
        switch (this)
        {
            case Enemy a:
                a.collide_2(actor, flags);
                break;
            case Ship a:
                a.collide_2(actor, flags);
                break;
            case ShipTail a:
                a.collide_2(actor, flags);
                break;
            case SimpleBullet a:
                a.collide_2(actor, flags);
                break;
            case Shot a:
                a.collide_2(actor, flags);
                break;
            case EnhancedShot a:
                a.collide_2(actor, flags);
                break;
            case Wall:
                break;
        }
    }
}

// The body and geoms of one actor.
class OdeBody
{
    public bool exists = false;
    public static bool collided = false;
    public OdeHandle _bodyId = OdeHandle.None;
    public List<OdeHandle> geomId = Lists.Repeat(OdeHandle.None, 8);
    public List<OdeHandle> transformedGeomId = Lists.Repeat(OdeHandle.None, 8);
    public int geomNum = 0;
    public int trGeomNum = 0;
    public int contactJointNum = 0;
    // feedback を受けない actor のものは空。
    public List<ContactJoint> contactJoint = [];
    public bool bodyCreated = false;
    public static Vector3 force = new Vector3 { };

    public void enableFeedback()
    {
        for (int i = 0; i < 16; i++)
            contactJoint.Add(new ContactJoint { });
    }

    public void create(OdeActor owner)
    {
        _bodyId = Game.manager.world.bodyCreate(owner);
        bodyCreated = true;
        Ode.BodyGravity(_bodyId, false);
        setWithoutBody();
    }

    public void setWithoutBody()
    {
        geomNum = 0;
        trGeomNum = 0;
        clearContactJoint();
        exists = true;
    }

    public void remove_0()
    {
        removeBodyAndGeom();
        removeExistence();
    }

    public void removeBodyAndGeom()
    {
        if (!exists)
            return;
        for (int i_0 = 0; i_0 < trGeomNum; i_0++)
            Ode.GeomDestroy(transformedGeomId[i_0]);
        for (int i_1 = 0; i_1 < geomNum; i_1++)
            Ode.GeomDestroy(geomId[i_1]);
        if (bodyCreated)
        {
            Game.manager.world.bodyDestroy(_bodyId);
            bodyCreated = false;
        }
    }

    public void removeExistence()
    {
        exists = false;
    }

    public void addGeom_1(OdeHandle geom)
    {
        if (geomNum >= 8)
            return;
        if (bodyCreated)
            Ode.GeomBody(geom, _bodyId);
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
        Ode.BodyForce(_bodyId, x, y, z);
    }

    public void addRelForce(float x = 0, float y = 0, float z = 0)
    {
        Ode.BodyRelForce(_bodyId, x, y, z);
    }

    public void addRelForceAtRelPos(float x, float y, float z, float ox, float oy, float oz)
    {
        Ode.BodyForceAt(_bodyId, x, y, z, ox, oy, oz);
    }

    public void addTorque(float x = 0, float y = 0, float z = 0)
    {
        Ode.BodyForce(_bodyId, x, y, z);
    }

    public Vector3 getForce()
    {
        var f = Ode.GetForce(_bodyId);
        force.x = f.X;
        force.y = f.Y;
        force.z = f.Z;
        return force;
    }

    public void reset()
    {
        resetLinearVel();
        resetAngularVel();
        resetForce();
        resetTorque();
    }

    public Vec3 getLinearVel()
    {
        return Ode.GetVelocity(_bodyId);
    }

    public void setLinearVel(Vec3 v)
    {
        Ode.BodyVelocity(_bodyId, v.X, v.Y, v.Z);
    }

    public Vec3 getAngularVel()
    {
        return Ode.GetAngularVelocity(_bodyId);
    }

    public void setAngularVel(Vec3 v)
    {
        Ode.BodyAngularVelocity(_bodyId, v.X, v.Y, v.Z);
    }

    public void resetLinearVel()
    {
        Ode.BodyVelocity(_bodyId, 0, 0, 0);
    }

    public void resetAngularVel()
    {
        Ode.BodyAngularVelocity(_bodyId, 0, 0, 0);
    }

    public void resetForce()
    {
        Ode.BodySetForce(_bodyId, 0, 0, 0);
    }

    public void resetTorque()
    {
        Ode.BodySetTorque(_bodyId, 0, 0, 0);
    }

    public void slowLinearVel(float ratio = 0.1f)
    {
        var v = getLinearVel();
        setLinearVel(new Vec3(v.X * (1 - ratio), v.Y * (1 - ratio), v.Z * (1 - ratio)));
    }

    public void slowAngularVel(float ratio = 0.1f)
    {
        var v = getAngularVel();
        setAngularVel(new Vec3(v.X * (1 - ratio), v.Y * (1 - ratio), v.Z * (1 - ratio)));
    }

    public void limitLinearVel(float max, float ratio = 0.1f)
    {
        var v = getLinearVel();
        float size = GameMath.sqrt(v.X * v.X + v.Y * v.Y + v.Z * v.Z);
        if (size > max)
        {
            float p = 1 + (max / size - 1) * ratio;
            setLinearVel(new Vec3(v.X * p, v.Y * p, v.Z * p));
        }
    }

    public void limitAngularVel(float max, float ratio = 0.1f)
    {
        var v = getAngularVel();
        float size = GameMath.sqrt(v.X * v.X + v.Y * v.Y + v.Z * v.Z);
        if (size > max)
        {
            float p = 1 + (max / size - 1) * ratio;
            setAngularVel(new Vec3(v.X * p, v.Y * p, v.Z * p));
        }
    }

    public void enableBody()
    {
        Ode.BodyEnable(_bodyId);
    }

    public void disableBody()
    {
        Ode.BodyDisable(_bodyId);
    }

    public void setDeg(float d)
    {
        Ode.BodyRotation(_bodyId, new OdeRotation(new Vec4(GameMath.cos(d), -GameMath.sin(d), 0, 0), new Vec4(GameMath.sin(d), GameMath.cos(d), 0, 0), new Vec4(0, 0, 1, 0)));
    }

    public float getDeg()
    {
        var r = Ode.GetRotation(_bodyId);
        return (GameMath.atan2(-r.X.Y, r.X.X) + GameMath.atan2(r.Y.X, r.Y.Y)) / 2;
    }

    public void getRot(List<float> m)
    {
        var r = Ode.GetRotation(_bodyId);
        m[0] = r.X.X;
        m[1] = r.Y.X;
        m[2] = r.Z.X;
        m[3] = 0;
        m[4] = r.X.Y;
        m[5] = r.Y.Y;
        m[6] = r.Z.Y;
        m[7] = 0;
        m[8] = r.X.Z;
        m[9] = r.Y.Z;
        m[10] = r.Z.Z;
        m[11] = 0;
        m[12] = 0;
        m[13] = 0;
        m[14] = 0;
        m[15] = 1;
    }

    public void setRot(List<float> r)
    {
        Ode.BodyRotation(_bodyId, new OdeRotation(new Vec4(r[0], r[4], r[8], 0), new Vec4(r[1], r[5], r[9], 0), new Vec4(r[2], r[6], r[10], 0)));
    }

    public void clearContactJoint()
    {
        contactJointNum = 0;
    }

    public void addContactJoint(OdeContact contact, int body)
    {
        if (contactJointNum >= 16)
            return;
        var c = contactJoint[contactJointNum];
        contactJointNum++;
        c.pos.x = contact.Position.X;
        c.pos.y = contact.Position.Y;
        c.pos.z = contact.Position.Z;
        c.jointID = contact.Joint;
        c.bodyIdx = body;
    }

    public void getFeedbackForce()
    {
        for (int i = 0; i < contactJointNum; i++)
        {
            var c = contactJoint[i];
            var f = Ode.Feedback(c.jointID, c.bodyIdx);
            c.feedbackForce.x = f.X;
            c.feedbackForce.y = f.Y;
            c.feedbackForce.z = f.Z;
        }
    }

    public bool checkCollide()
    {
        collided = false;
        for (int i = 0; i < geomNum; i++)
        {
            collided = !Ode.CollideWith(geomId[i], Game.manager.world.space, (a, b) => false);
            if (collided)
                break;
        }

        return collided;
    }

    public void doCollide()
    {
        for (int i = 0; i < geomNum; i++)
            _ = Ode.CollideWith(geomId[i], Game.manager.world.space, (a, b) => World.nearCallback(a, b));
    }

    public OdeHandle bodyId()
    {
        return _bodyId;
    }
}
