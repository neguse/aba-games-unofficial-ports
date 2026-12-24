class OdeHandle
{
}

class OdeMass
{
}

class OdeContact
{
    // TODO(tcs): give Joint a value
    public OdeHandle Joint;
    public float X = 0;
    public float Y = 0;
    public float Z = 0;
}

static class McdPhysics
{
    // TODO(tcs): this is no TinyC#: default
    public static OdeHandle WorldCreate() => default;
    public static void WorldDestroy(OdeHandle a)
    {
    }

    public static void WorldConfigure(OdeHandle a)
    {
    }

    public static void WorldStep(OdeHandle a)
    {
    }

    public static void WorldGravity(OdeHandle a, float x, float y, float z)
    {
    }

    // TODO(tcs): this is no TinyC#: default
    public static OdeHandle SpaceCreate() => default;
    public static void SpaceDestroy(OdeHandle a)
    {
    }

    // TODO(tcs): this is no TinyC#: default
    public static OdeHandle GroupCreate() => default;
    public static void GroupDestroy(OdeHandle a)
    {
    }

    public static void GroupEmpty(OdeHandle a)
    {
    }

    public static void Seed(int seed)
    {
    }

    // TODO(tcs): this is no TinyC#: default
    public static OdeHandle BodyCreate(OdeHandle a) => default;
    public static void BodyDestroy(OdeHandle a)
    {
    }

    public static void BodyGravity(OdeHandle a, int enabled)
    {
    }

    public static void BodyPosition(OdeHandle a, float x, float y, float z)
    {
    }

    public static void BodyForce(OdeHandle a, float x, float y, float z)
    {
    }

    public static void BodyRelForce(OdeHandle a, float x, float y, float z)
    {
    }

    public static void BodyVelocity(OdeHandle a, float x, float y, float z)
    {
    }

    public static void BodyAngularVelocity(OdeHandle a, float x, float y, float z)
    {
    }

    public static void BodySetForce(OdeHandle a, float x, float y, float z)
    {
    }

    public static void BodySetTorque(OdeHandle a, float x, float y, float z)
    {
    }

    public static void BodyForceAt(OdeHandle a, float x, float y, float z, float ox, float oy, float oz)
    {
    }

    public static void BodyEnable(OdeHandle a)
    {
    }

    public static void BodyDisable(OdeHandle a)
    {
    }

    public static void BodyMass(OdeHandle a, OdeMass m)
    {
    }

    // TODO(tcs): this is no TinyC#: default
    public static OdeHandle Box(OdeHandle a, float x, float y, float z) => default;
    // TODO(tcs): this is no TinyC#: default
    public static OdeHandle Sphere(OdeHandle a, float r) => default;
    // TODO(tcs): this is no TinyC#: default
    public static OdeHandle Plane(OdeHandle a, float x, float y, float z, float d) => default;
    // TODO(tcs): this is no TinyC#: default
    public static OdeHandle Transform(OdeHandle a) => default;
    public static void TransformGeom(OdeHandle a, OdeHandle b)
    {
    }

    public static void GeomDestroy(OdeHandle a)
    {
    }

    public static void GeomPosition(OdeHandle a, float x, float y, float z)
    {
    }

    public static void GeomBody(OdeHandle a, OdeHandle b)
    {
    }

    // TODO(tcs): this is no TinyC#: default
    public static OdeHandle GetBody(OdeHandle a) => default;
    // TODO(tcs): this is no TinyC#: default
    public static bool Same(OdeHandle a, OdeHandle b) => default;
    // TODO(tcs): this is no TinyC#: default
    public static OdeHandle Hinge(OdeHandle a) => default;
    public static void JointDestroy(OdeHandle a)
    {
    }

    public static void JointAttach(OdeHandle a, OdeHandle b, OdeHandle c)
    {
    }

    public static void HingeAnchor(OdeHandle a, float x, float y, float z)
    {
    }

    public static void HingeAxis(OdeHandle a, float x, float y, float z)
    {
    }

    public static void HingeLimit(OdeHandle a, int param, float value)
    {
    }

    public static void MassBox(OdeMass m, float x, float y, float z)
    {
    }

    public static void MassTranslate(OdeMass m, float x, float y, float z)
    {
    }

    public static void MassAdjust(OdeMass m, float value)
    {
    }

    public static void MassAdd(OdeMass m, OdeMass n)
    {
    }

    // TODO(tcs): this is no TinyC#: default
    public static OdeMass Mass() => default;
    // TODO(tcs): this is no TinyC#: default
    public static List<float> BodyVector(OdeHandle body, int kind) => default;
    public static void BodyRotation(OdeHandle body, List<float> rotation)
    {
    }

    public static void Collide(OdeHandle space, Action<OdeHandle, OdeHandle> callback)
    {
    }

    public static void CollideWith(OdeHandle geom, OdeHandle space, Action<OdeHandle, OdeHandle> callback)
    {
    }

    public static void ResetFeedback()
    {
    }

    // TODO(tcs): this is no TinyC#: default
    public static List<OdeContact> Contacts(OdeHandle world, OdeHandle group, OdeHandle a, OdeHandle b, bool feedback) => default;
    // TODO(tcs): this is no TinyC#: default
    public static List<float> Feedback(OdeHandle joint, int body) => default;
}
