using Lub;

// lub が読み込んだ Ode.so を試し、終わりに PASS を書く。引数に bug があれば、呼び返された関数の中で止まる。
class MucadePhysicsTests : IGame
{
    static int failures = 0;

    static void Check(bool success, string message)
    {
        if (success)
            return;
        failures++;
        Console.WriteLine($"FAIL {message}");
    }

    static void CheckFinite(Vec3 v, string message)
    {
        Check(v.X - v.X == 0 && v.Y - v.Y == 0 && v.Z - v.Z == 0, message);
    }

    static bool Near(Vec4 a, Vec4 b)
    {
        return Math.Abs(a.X - b.X) < 1e-6f && Math.Abs(a.Y - b.Y) < 1e-6f && Math.Abs(a.Z - b.Z) < 1e-6f;
    }

    static void Lifecycle(int run)
    {
        var world = Ode.WorldCreate();
        Ode.WorldConfigure(world);
        Ode.WorldGravity(world, 0, 0, -2);
        var space = Ode.SpaceCreate();
        var group = Ode.GroupCreate();
        var body = Ode.BodyCreate(world);
        var box = Ode.Box(space, 1, 1, 1);
        var floor = Ode.Plane(space, 0, 0, 1, 0);
        Ode.BodyMass(body, Ode.MassAdjust(Ode.MassBox(1, 1, 1), 1));
        Ode.BodyPosition(body, 0, 0, 0.45f);
        Ode.GeomBody(box, body);
        Dictionary<OdeHandle, string> bodies = [];
        bodies[body] = "body";
        Check(bodies[Ode.GetBody(box)] == "body", "GetBody did not preserve dictionary identity");
        Check(Ode.GetBody(box) == body, "body identity");
        Check(Ode.GetBody(floor) == OdeHandle.None, "a geom without a body");

        var rotation = new OdeRotation(new Vec4(0, -1, 0, 0), new Vec4(1, 0, 0, 0), new Vec4(0, 0, 1, 0));
        Ode.BodyRotation(body, rotation);
        var turned = Ode.GetRotation(body);
        Check(Near(turned.X, rotation.X) && Near(turned.Y, rotation.Y) && Near(turned.Z, rotation.Z), "rotation");
        Ode.BodyRelForce(body, 1, 0, 0);
        var force = Ode.GetForce(body);
        Check(Near(new Vec4(force.X, force.Y, force.Z, 0), new Vec4(0, 1, 0, 0)), "relative force");
        Ode.BodySetForce(body, 0, 0, 0);
        Ode.BodySetTorque(body, 0, 0, 0);
        Ode.BodyVelocity(body, 0, 0, 0);
        Ode.BodyAngularVelocity(body, 0, 0, 0);
        Ode.BodyDisable(body);
        Ode.BodyEnable(body);

        List<OdeHandle> found = [];
        Check(Ode.Collide(space, (a, b) => Keep(found, a, b)), "Collide did not run to the end");
        Check(found.Count == 2 && !found.Contains(OdeHandle.None), "Collide callback");
        found.Clear();
        Check(Ode.CollideWith(box, space, (a, b) => Keep(found, a, b)), "CollideWith did not run to the end");
        Check(found.Count == 2 && !found.Contains(OdeHandle.None), "CollideWith callback");
        Check(!Ode.CollideWith(box, space, (a, b) => false), "a callback that gives false did not stop CollideWith");

        Ode.ResetFeedback();
        List<OdeContact> contacts = [];
        for (int i = 0; i < 35; i++)
            contacts = [.. contacts, .. Ode.Contacts(world, group, box, floor, true)];
        Check(contacts.Count == 100, $"feedback storage must hold exactly 100, not {contacts.Count}");
        Ode.WorldStep(world);
        foreach (var contact in contacts)
        {
            CheckFinite(Ode.Feedback(contact.Joint, 1), "body 1 feedback");
            CheckFinite(Ode.Feedback(contact.Joint, 2), "body 2 feedback");
        }
        Ode.GroupEmpty(group);
        Ode.ResetFeedback();
        Check(Ode.Contacts(world, group, box, floor, false).Count == 0, "disabled feedback must not return contacts");
        Ode.GroupEmpty(group);

        // 入れ物の geom は中身を持たないので、中身も自分で消す。
        var transformed = Ode.Transform(space);
        var child = Ode.Box(OdeHandle.None, 1, 1, 1);
        Ode.TransformGeom(transformed, child);
        Ode.GeomPosition(child, 2, 0, 0);
        Ode.GeomBody(transformed, body);
        Ode.GeomDestroy(child);
        if (run % 2 == 0)
        {
            Ode.GeomDestroy(transformed);
            Ode.BodyDestroy(body);
        }
        Ode.GroupDestroy(group);
        Ode.SpaceDestroy(space);
        Ode.WorldDestroy(world);
    }

    static bool Keep(List<OdeHandle> found, OdeHandle a, OdeHandle b)
    {
        found.Add(a);
        found.Add(b);
        return true;
    }

    static void StopInCallback()
    {
        var space = Ode.SpaceCreate();
        _ = Ode.Box(space, 1, 1, 1);
        _ = Ode.Box(space, 1, 1, 1);
        _ = Ode.Box(space, 1, 1, 1);
        List<bool> none = [];
        _ = Ode.Collide(space, (a, b) => none[0]);
        Console.WriteLine("FAIL a stopped callback came back");
    }

    public void Init()
    {
        if (App.Args().Contains("bug"))
        {
            StopInCallback();
            return;
        }
        for (int i = 0; i < 3; i++)
        {
            if (OdeReference.Run() is { } failure)
                Check(false, failure);
        }
        for (int run = 0; run < 20; run++)
            Lifecycle(run);
        if (failures == 0)
            Console.WriteLine("PASS Mu-cade native ODE: original contact/force/hinge fixtures x3; lifecycle/callback/feedback-limit checks x20");
        App.Quit(failures == 0 ? 0 : 1);
    }

    public void Frame(float dt)
    {
    }
}
