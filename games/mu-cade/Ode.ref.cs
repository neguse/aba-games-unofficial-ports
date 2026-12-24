using Lub;

// ODE の world、space、body、geom、joint、joint の group。Value は C の pointer。
record struct OdeHandle(long Value)
{
    public static readonly OdeHandle None = new OdeHandle(0);
}

record struct OdeVector(double X, double Y, double Z, double W)
{
    public static readonly OdeVector Zero = new OdeVector(0, 0, 0, 0);
}

// ODE の dMass。
record struct OdeMass(double Mass, OdeVector Center, OdeVector InertiaX, OdeVector InertiaY, OdeVector InertiaZ)
{
    public static readonly OdeMass Zero = new OdeMass(0, OdeVector.Zero, OdeVector.Zero, OdeVector.Zero, OdeVector.Zero);
}

// 3 行 4 列の回転。4 列目は使わない。
record struct OdeRotation(Vec4 X, Vec4 Y, Vec4 Z);

record struct OdeContact(OdeHandle Joint, Vec3 Position);

// ode_host.c にある、ODE の関数。
static partial class Ode
{
    public static partial OdeHandle WorldCreate();
    public static partial void WorldDestroy(OdeHandle world);
    public static partial void WorldConfigure(OdeHandle world);
    public static partial void WorldStep(OdeHandle world);
    public static partial void WorldGravity(OdeHandle world, float x, float y, float z);
    public static partial OdeHandle SpaceCreate();
    public static partial void SpaceDestroy(OdeHandle space);
    public static partial OdeHandle GroupCreate();
    public static partial void GroupDestroy(OdeHandle group);
    public static partial void GroupEmpty(OdeHandle group);
    public static partial void Seed(int seed);

    public static partial OdeHandle BodyCreate(OdeHandle world);
    public static partial void BodyDestroy(OdeHandle body);
    public static partial void BodyGravity(OdeHandle body, bool enabled);
    public static partial void BodyPosition(OdeHandle body, float x, float y, float z);
    public static partial void BodyRotation(OdeHandle body, OdeRotation rotation);
    public static partial void BodyVelocity(OdeHandle body, float x, float y, float z);
    public static partial void BodyAngularVelocity(OdeHandle body, float x, float y, float z);
    public static partial void BodyForce(OdeHandle body, float x, float y, float z);
    public static partial void BodyRelForce(OdeHandle body, float x, float y, float z);
    public static partial void BodyForceAt(OdeHandle body, float x, float y, float z, float ox, float oy, float oz);
    public static partial void BodySetForce(OdeHandle body, float x, float y, float z);
    public static partial void BodySetTorque(OdeHandle body, float x, float y, float z);
    public static partial void BodyMass(OdeHandle body, OdeMass mass);
    public static partial void BodyEnable(OdeHandle body);
    public static partial void BodyDisable(OdeHandle body);
    public static partial Vec3 GetPosition(OdeHandle body);
    public static partial Vec3 GetVelocity(OdeHandle body);
    public static partial Vec3 GetAngularVelocity(OdeHandle body);
    public static partial Vec3 GetForce(OdeHandle body);
    public static partial OdeRotation GetRotation(OdeHandle body);

    public static partial OdeMass MassBox(float x, float y, float z);
    public static partial OdeMass MassTranslate(OdeMass mass, float x, float y, float z);
    public static partial OdeMass MassAdjust(OdeMass mass, float value);
    public static partial OdeMass MassAdd(OdeMass a, OdeMass b);

    // space が None なら、どの space にも入らない geom。
    public static partial OdeHandle Box(OdeHandle space, float x, float y, float z);
    public static partial OdeHandle Sphere(OdeHandle space, float radius);
    public static partial OdeHandle Plane(OdeHandle space, float x, float y, float z, float d);
    public static partial OdeHandle Transform(OdeHandle space);
    public static partial void TransformGeom(OdeHandle transform, OdeHandle geom);
    public static partial void GeomDestroy(OdeHandle geom);
    public static partial void GeomPosition(OdeHandle geom, float x, float y, float z);
    public static partial void GeomBody(OdeHandle geom, OdeHandle body);
    // body の無い geom なら None。
    public static partial OdeHandle GetBody(OdeHandle geom);

    public static partial OdeHandle Hinge(OdeHandle world);
    public static partial void JointDestroy(OdeHandle joint);
    public static partial void JointAttach(OdeHandle joint, OdeHandle a, OdeHandle b);
    public static partial void HingeAnchor(OdeHandle joint, float x, float y, float z);
    public static partial void HingeAxis(OdeHandle joint, float x, float y, float z);
    public static partial void HingeLimit(OdeHandle joint, int parameter, float value);

    // 近い 2 つの geom の組ごとに near を呼ぶ。near が false を返したらやめる。最後までやめなければ true。
    public static partial bool Collide(OdeHandle space, Func<OdeHandle, OdeHandle, bool> near);
    public static partial bool CollideWith(OdeHandle geom, OdeHandle space, Func<OdeHandle, OdeHandle, bool> near);
    // 当たっている点ごとに joint を group に作る。返すのは feedback を受ける joint で、ResetFeedback の後 100 個まで。
    public static partial List<OdeContact> Contacts(OdeHandle world, OdeHandle group, OdeHandle a, OdeHandle b, bool feedback);
    public static partial void ResetFeedback();
    // Contacts が返した joint が、WorldStep で 1 つ目 (body は 1) か 2 つ目 (body は 2) の body に掛けた力。
    public static partial Vec3 Feedback(OdeHandle joint, int body);
}
