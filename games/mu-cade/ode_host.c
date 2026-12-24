// Ode.ref.cs の中身。ODE は 1 つの thread から使う。
#include <lub/lub_extension.h>
#include <ode/ode.h>

typedef struct { float x, y, z; } Vector;
typedef struct { float rows[3][4]; } Rotation;
typedef struct { int64_t joint; Vector position; } Contact;
_Static_assert(sizeof(dMass) == 17 * sizeof(double), "OdeMass");

#define HANDLE(i) ((void *)(uintptr_t) * (const int64_t *)arguments[i])
#define INT(i) (*(const int32_t *)arguments[i])
#define BOOL(i) (*(const bool *)arguments[i])
#define FLOAT(i) (*(const float *)arguments[i])
#define MASS(i) (*(const dMass *)arguments[i])
#define RETURN(type, ...) (*(type *)into = (__VA_ARGS__))
#define RETURN_HANDLE(p) RETURN(int64_t, (int64_t)(uintptr_t)(p))

static Vector vector(const dReal *v) { return (Vector){(float)v[0], (float)v[1], (float)v[2]}; }

LUB_NATIVE(Ode_WorldCreate) { RETURN_HANDLE(dWorldCreate()); }
LUB_NATIVE(Ode_WorldDestroy) { dWorldDestroy(HANDLE(0)); }
LUB_NATIVE(Ode_WorldConfigure) {
    dWorldSetContactMaxCorrectingVel(HANDLE(0), 2.5);
    dWorldSetContactSurfaceLayer(HANDLE(0), .01);
}
LUB_NATIVE(Ode_WorldStep) { dWorldQuickStep(HANDLE(0), .05); }
LUB_NATIVE(Ode_WorldGravity) { dWorldSetGravity(HANDLE(0), FLOAT(1), FLOAT(2), FLOAT(3)); }
LUB_NATIVE(Ode_SpaceCreate) { RETURN_HANDLE(dHashSpaceCreate(0)); }
LUB_NATIVE(Ode_SpaceDestroy) { dSpaceDestroy(HANDLE(0)); }
LUB_NATIVE(Ode_GroupCreate) { RETURN_HANDLE(dJointGroupCreate(1000)); }
LUB_NATIVE(Ode_GroupDestroy) { dJointGroupDestroy(HANDLE(0)); }
LUB_NATIVE(Ode_GroupEmpty) { dJointGroupEmpty(HANDLE(0)); }
LUB_NATIVE(Ode_Seed) { dRandSetSeed(INT(0)); }

LUB_NATIVE(Ode_BodyCreate) { RETURN_HANDLE(dBodyCreate(HANDLE(0))); }
LUB_NATIVE(Ode_BodyDestroy) { dBodyDestroy(HANDLE(0)); }
LUB_NATIVE(Ode_BodyGravity) { dBodySetGravityMode(HANDLE(0), BOOL(1)); }
LUB_NATIVE(Ode_BodyPosition) { dBodySetPosition(HANDLE(0), FLOAT(1), FLOAT(2), FLOAT(3)); }
LUB_NATIVE(Ode_BodyRotation) {
    const Rotation *rotation = (const Rotation *)arguments[1];
    dMatrix3 m;
    for (int i = 0; i < 12; i++) m[i] = rotation->rows[i / 4][i % 4];
    dBodySetRotation(HANDLE(0), m);
}
LUB_NATIVE(Ode_BodyVelocity) { dBodySetLinearVel(HANDLE(0), FLOAT(1), FLOAT(2), FLOAT(3)); }
LUB_NATIVE(Ode_BodyAngularVelocity) { dBodySetAngularVel(HANDLE(0), FLOAT(1), FLOAT(2), FLOAT(3)); }
LUB_NATIVE(Ode_BodyForce) { dBodyAddForce(HANDLE(0), FLOAT(1), FLOAT(2), FLOAT(3)); }
LUB_NATIVE(Ode_BodyRelForce) { dBodyAddRelForce(HANDLE(0), FLOAT(1), FLOAT(2), FLOAT(3)); }
LUB_NATIVE(Ode_BodyForceAt) { dBodyAddRelForceAtRelPos(HANDLE(0), FLOAT(1), FLOAT(2), FLOAT(3), FLOAT(4), FLOAT(5), FLOAT(6)); }
LUB_NATIVE(Ode_BodySetForce) { dBodySetForce(HANDLE(0), FLOAT(1), FLOAT(2), FLOAT(3)); }
LUB_NATIVE(Ode_BodySetTorque) { dBodySetTorque(HANDLE(0), FLOAT(1), FLOAT(2), FLOAT(3)); }
LUB_NATIVE(Ode_BodyMass) { dBodySetMass(HANDLE(0), &MASS(1)); }
LUB_NATIVE(Ode_BodyEnable) { dBodyEnable(HANDLE(0)); }
LUB_NATIVE(Ode_BodyDisable) { dBodyDisable(HANDLE(0)); }
LUB_NATIVE(Ode_GetPosition) { RETURN(Vector, vector(dBodyGetPosition(HANDLE(0)))); }
LUB_NATIVE(Ode_GetVelocity) { RETURN(Vector, vector(dBodyGetLinearVel(HANDLE(0)))); }
LUB_NATIVE(Ode_GetAngularVelocity) { RETURN(Vector, vector(dBodyGetAngularVel(HANDLE(0)))); }
LUB_NATIVE(Ode_GetForce) { RETURN(Vector, vector(dBodyGetForce(HANDLE(0)))); }
LUB_NATIVE(Ode_GetRotation) {
    const dReal *m = dBodyGetRotation(HANDLE(0));
    for (int i = 0; i < 12; i++) ((Rotation *)into)->rows[i / 4][i % 4] = (float)m[i];
}

LUB_NATIVE(Ode_MassBox) {
    dMass m;
    dMassSetBox(&m, 1, FLOAT(0), FLOAT(1), FLOAT(2));
    RETURN(dMass, m);
}
LUB_NATIVE(Ode_MassTranslate) {
    dMass m = MASS(0);
    dMassTranslate(&m, FLOAT(1), FLOAT(2), FLOAT(3));
    RETURN(dMass, m);
}
LUB_NATIVE(Ode_MassAdjust) {
    dMass m = MASS(0);
    dMassAdjust(&m, FLOAT(1));
    RETURN(dMass, m);
}
LUB_NATIVE(Ode_MassAdd) {
    dMass m = MASS(0);
    dMassAdd(&m, &MASS(1));
    RETURN(dMass, m);
}

LUB_NATIVE(Ode_Box) { RETURN_HANDLE(dCreateBox(HANDLE(0), FLOAT(1), FLOAT(2), FLOAT(3))); }
LUB_NATIVE(Ode_Sphere) { RETURN_HANDLE(dCreateSphere(HANDLE(0), FLOAT(1))); }
LUB_NATIVE(Ode_Plane) { RETURN_HANDLE(dCreatePlane(HANDLE(0), FLOAT(1), FLOAT(2), FLOAT(3), FLOAT(4))); }
LUB_NATIVE(Ode_Transform) { RETURN_HANDLE(dCreateGeomTransform(HANDLE(0))); }
LUB_NATIVE(Ode_TransformGeom) { dGeomTransformSetGeom(HANDLE(0), HANDLE(1)); }
LUB_NATIVE(Ode_GeomDestroy) { dGeomDestroy(HANDLE(0)); }
LUB_NATIVE(Ode_GeomPosition) { dGeomSetPosition(HANDLE(0), FLOAT(1), FLOAT(2), FLOAT(3)); }
LUB_NATIVE(Ode_GeomBody) { dGeomSetBody(HANDLE(0), HANDLE(1)); }
LUB_NATIVE(Ode_GetBody) { RETURN_HANDLE(dGeomGetBody(HANDLE(0))); }

LUB_NATIVE(Ode_Hinge) { RETURN_HANDLE(dJointCreateHinge(HANDLE(0), 0)); }
LUB_NATIVE(Ode_JointDestroy) { dJointDestroy(HANDLE(0)); }
LUB_NATIVE(Ode_JointAttach) { dJointAttach(HANDLE(0), HANDLE(1), HANDLE(2)); }
LUB_NATIVE(Ode_HingeAnchor) { dJointSetHingeAnchor(HANDLE(0), FLOAT(1), FLOAT(2), FLOAT(3)); }
LUB_NATIVE(Ode_HingeAxis) { dJointSetHingeAxis(HANDLE(0), FLOAT(1), FLOAT(2), FLOAT(3)); }
LUB_NATIVE(Ode_HingeLimit) { dJointSetHingeParam(HANDLE(0), INT(1), FLOAT(2)); }

typedef struct { TcsHeap *heap; TcsFunc *near; bool going; } Near;
static void near_callback(void *data, dGeomID a, dGeomID b) {
    Near *call = data;
    if (!call->going) return;
    int64_t first = (int64_t)(uintptr_t)a, second = (int64_t)(uintptr_t)b;
    bool going = false;
    call->going = tcs_call_func(call->heap, call->near, &going, (void *const[]){&first, &second}) && going;
}
LUB_NATIVE(Ode_Collide) {
    Near call = {heap, *(TcsFunc *const *)arguments[1], true};
    dSpaceCollide(HANDLE(0), &call, near_callback);
    RETURN(bool, call.going);
}
LUB_NATIVE(Ode_CollideWith) {
    Near call = {heap, *(TcsFunc *const *)arguments[2], true};
    dSpaceCollide2(HANDLE(0), HANDLE(1), &call, near_callback);
    RETURN(bool, call.going);
}

static dJointFeedback feedbacks[100];
static int feedback_count;
LUB_NATIVE(Ode_ResetFeedback) { feedback_count = 0; }
LUB_NATIVE(Ode_Contacts) {
    dGeomID a = HANDLE(2), b = HANDLE(3);
    dContact contact[4] = {0};
    int count = dCollide(a, b, 4, &contact[0].geom, sizeof(dContact));
    int kept = !BOOL(4) ? 0 : count < 100 - feedback_count ? count : 100 - feedback_count;
    TcsList *list = tcs_list(heap, types->result, kept);
    for (int i = 0; i < count; i++) {
        dJointID joint = dJointCreateContact(HANDLE(0), HANDLE(1), &contact[i]);
        dJointAttach(joint, dGeomGetBody(a), dGeomGetBody(b));
        if (i >= kept) continue;
        dJointSetFeedback(joint, &feedbacks[feedback_count++]);
        ((Contact *)list->items)[i] = (Contact){(int64_t)(uintptr_t)joint, vector(contact[i].geom.pos)};
    }
    list->count = kept;
    RETURN(TcsList *, list);
}
LUB_NATIVE(Ode_Feedback) {
    const dJointFeedback *feedback = dJointGetFeedback(HANDLE(0));
    RETURN(Vector, vector(INT(1) == 1 ? feedback->f1 : feedback->f2));
}

LUB_EXTENSION(Ode,
    LUB_FUNCTION(Ode_WorldCreate), LUB_FUNCTION(Ode_WorldDestroy), LUB_FUNCTION(Ode_WorldConfigure), LUB_FUNCTION(Ode_WorldStep),
    LUB_FUNCTION(Ode_WorldGravity), LUB_FUNCTION(Ode_SpaceCreate), LUB_FUNCTION(Ode_SpaceDestroy), LUB_FUNCTION(Ode_GroupCreate),
    LUB_FUNCTION(Ode_GroupDestroy), LUB_FUNCTION(Ode_GroupEmpty), LUB_FUNCTION(Ode_Seed), LUB_FUNCTION(Ode_BodyCreate),
    LUB_FUNCTION(Ode_BodyDestroy), LUB_FUNCTION(Ode_BodyGravity), LUB_FUNCTION(Ode_BodyPosition), LUB_FUNCTION(Ode_BodyRotation),
    LUB_FUNCTION(Ode_BodyVelocity), LUB_FUNCTION(Ode_BodyAngularVelocity), LUB_FUNCTION(Ode_BodyForce), LUB_FUNCTION(Ode_BodyRelForce),
    LUB_FUNCTION(Ode_BodyForceAt), LUB_FUNCTION(Ode_BodySetForce), LUB_FUNCTION(Ode_BodySetTorque), LUB_FUNCTION(Ode_BodyMass),
    LUB_FUNCTION(Ode_BodyEnable), LUB_FUNCTION(Ode_BodyDisable), LUB_FUNCTION(Ode_GetPosition), LUB_FUNCTION(Ode_GetVelocity),
    LUB_FUNCTION(Ode_GetAngularVelocity), LUB_FUNCTION(Ode_GetForce), LUB_FUNCTION(Ode_GetRotation), LUB_FUNCTION(Ode_MassBox),
    LUB_FUNCTION(Ode_MassTranslate), LUB_FUNCTION(Ode_MassAdjust), LUB_FUNCTION(Ode_MassAdd), LUB_FUNCTION(Ode_Box),
    LUB_FUNCTION(Ode_Sphere), LUB_FUNCTION(Ode_Plane), LUB_FUNCTION(Ode_Transform), LUB_FUNCTION(Ode_TransformGeom),
    LUB_FUNCTION(Ode_GeomDestroy), LUB_FUNCTION(Ode_GeomPosition), LUB_FUNCTION(Ode_GeomBody), LUB_FUNCTION(Ode_GetBody),
    LUB_FUNCTION(Ode_Hinge), LUB_FUNCTION(Ode_JointDestroy), LUB_FUNCTION(Ode_JointAttach), LUB_FUNCTION(Ode_HingeAnchor),
    LUB_FUNCTION(Ode_HingeAxis), LUB_FUNCTION(Ode_HingeLimit), LUB_FUNCTION(Ode_Collide), LUB_FUNCTION(Ode_CollideWith),
    LUB_FUNCTION(Ode_Contacts), LUB_FUNCTION(Ode_ResetFeedback), LUB_FUNCTION(Ode_Feedback))
