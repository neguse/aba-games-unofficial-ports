using Lub;

static class BrowserHooks
{
    public static void Command(int command, float value)
    {
        var g = Game.manager;
        if (command == 0)
        {
            g.enemies.clear();
            g.stageManager.idle = true;
        }
        if (command == 1)
        {
            for (int i = 0; i < 8; i++)
                g.ship.addTail_1(1);
        }
        if (command == 2)
        {
            var spec = CentHeadChase.create(30, 2);
            _ = spec.setJointedEnemies_5(0, 10, 0, 0);
        }
        if (command == 3)
        {
            g.score = 7654321;
            g.startGameOver();
        }
        if (command == 4)
        {
            g.clearAll();
            var failure = OdeReference.Run();
            g.startTitle();
            if (failure is { } message)
                Host.Send("test.physics.fail", message);
            else
                Host.Send("test.physics.done", "1");
        }
    }

    public static void Report()
    {
        var g = Game.manager;
        var p = g.ship;
        int shots = 0;
        foreach (var shot in p.shots.pool.actor)
        {
            if (shot.ode.exists)
                shots++;
        }

        Host.Send("test.state", $"{g.state},{p._pos.x},{p._pos.y},{p.tailNum},{p.enhancedShotCnt},{(g.paused ? 1 : 0)},{g.time},{g.prefManager.prefData.highScore[0]},{TwinStickPad.input},{shots},{p.trgDeg},{(g._isGameOver ? 1 : 0)},{g.score},{p.restartCnt}");
    }
}

// 原作の ODE で取った、当たりと力と蝶番の軌跡と比べる。
static class OdeReference
{
    static string? failure = null;
    static readonly List<float> reference = [
        59f, 5f, 0.571875f, 0f, -0.0100158456f, 4.571875f, 0f, -0.0100158457f, 0f, 0f, 9.99801936f,
        119f, 5f, 2.26875f, 0f, -0.01f, 6.26875f, 0f, -0.0100000001f, 0f, 0f, 10.0000001f,
        179f, 5f, 5.090625f, 0f, -0.01f, 9.090625f, 0f, -0.0100000001f, 0f, 0f, 10f,
        239f, 5f, 9.0375f, 0f, -0.00999999966f, 13.0375f, 0f, -0.0100000001f, 0f, 0f, 9.99999997f,
        299f, 5f, 14.109375f, 0f, -0.00999999951f, 18.109375f, 0f, -0.0100000001f, 0f, 0f, 9.99999998f,
        359f, 4f, 19.1625f, 0f, -0.0099999996f, 23.1643651f, 0f, -3.75607769f, 0f, 0f, 7.99999995f,
        419f, 0f, 23.1046387f, 0f, -4.89290368f, 27.0953596f, 0f, -24.3692741f, 0f, 0f, 0f,
        479f, 0f, 25.9273244f, 0f, -27.134076f, 29.901354f, 0f, -62.9824706f, 0f, 0f, 0f,
        539f, 0f, 27.6250101f, 0f, -67.3752484f, 31.5823484f, 0f, -119.595667f, 0f, 0f, 0f,
        599f, 0f, 28.1976958f, 0f, -125.616421f, 32.1383429f, 0f, -194.208863f, 0f, 0f, 0f
    ];
    static readonly List<float> chainReference = [
        599f, -0.980286337f, -6.36093847f, 1.14291272f, -0.0252237692f, -6.60355634f, 1.50103316f, 0.949540308f, -6.48335296f, 1.8859723f, 1.79248823f, -5.98902652f, 2.31634236f, 2.41385808f, -5.21811034f, 2.60966964f, 2.89063485f, -4.33696082f, 2.68079432f, 3.32608604f, -3.4332434f, 2.7032802f, 3.70564017f, -2.50675861f, 2.80146187f,
        1199f, 0.75208507f, -5.28502118f, 2.06679669f, 1.59299712f, -4.74858353f, 2.21047471f, 2.39299397f, -4.14850514f, 2.21822738f, 3.14603187f, -3.49380011f, 2.3546222f, 3.74371646f, -2.70343419f, 2.63334916f, 4.06937314f, -1.77104964f, 2.97639083f, 4.1001714f, -0.773927667f, -3.04185101f, 3.86567287f, 0.198476356f, -2.77326295f
    ];

    static void Near(float a, float b, float tolerance, string label)
    {
        if (!(Math.Abs(a - b) <= tolerance))
            failure = failure ?? $"{label}: {a} != {b}";
    }

    // 始めに外れた所。無ければ null。
    public static string? Run()
    {
        failure = null;
        Ode.Seed(1);
        var w = Ode.WorldCreate();
        Ode.WorldConfigure(w);
        var group = Ode.GroupCreate();
        var floor = Ode.Box(OdeHandle.None, 40, 40, 1);
        Ode.GeomPosition(floor, 0, 0, -1);
        List<OdeHandle> bodies = [];
        List<OdeHandle> geoms = [];
        for (int i = 0; i < 2; i++)
        {
            var b = Ode.BodyCreate(w);
            bodies.Add(b);
            Ode.BodyGravity(b, false);
            Ode.BodyMass(b, Ode.MassAdjust(Ode.MassBox(1, 1, 1), 1));
            Ode.BodyPosition(b, i * 4, 0, 2);
            if (i == 0)
                geoms.Add(Ode.Box(OdeHandle.None, 1, 1, 1));
            else
                geoms.Add(Ode.Sphere(OdeHandle.None, 0.5f));
            Ode.GeomBody(geoms[i], b);
        }

        for (int t = 0; t < 600; t++)
        {
            Ode.ResetFeedback();
            List<OdeHandle> joints = [];
            for (int i = 0; i < 2; i++)
            {
                Ode.BodyForce(bodies[i], t < 300 ? 0.125f : -0.125f, 0, -2);
                foreach (var contact in Ode.Contacts(w, group, geoms[i], floor, true))
                    joints.Add(contact.Joint);
            }

            Ode.WorldStep(w);
            if (t % 60 == 59)
            {
                var force = new Vec3(0, 0, 0);
                foreach (var joint in joints)
                    force += Ode.Feedback(joint, 1);
                var box = Ode.GetPosition(bodies[0]);
                var ball = Ode.GetPosition(bodies[1]);
                List<float> row = [t, joints.Count, box.X, box.Y, box.Z, ball.X, ball.Y, ball.Z, force.X, force.Y, force.Z];
                int r = (t + 1) / 60 - 1;
                if (row[1] != reference[r * 11 + 1])
                {
                    failure = failure ?? $"ODE contacts {t}";
                }
                else
                {
                    for (int i = 2; i < row.Count; i++)
                        Near(row[i], reference[r * 11 + i], 0.00005f, $"ODE {t}/{i + 1}");
                }
            }

            Ode.GroupEmpty(group);
        }

        Ode.GroupDestroy(group);
        Ode.GeomDestroy(floor);
        for (int i = 0; i < 2; i++)
            Ode.GeomDestroy(geoms[i]);
        Ode.WorldDestroy(w);

        Ode.Seed(1);
        var world = Ode.WorldCreate();
        Ode.WorldConfigure(world);
        List<OdeHandle> chain = [];
        for (int i = 0; i < 8; i++)
        {
            var b = Ode.BodyCreate(world);
            chain.Add(b);
            Ode.BodyGravity(b, false);
            Ode.BodyMass(b, Ode.MassAdjust(Ode.MassBox(1, 0.5f, 1), 1));
            Ode.BodyPosition(b, 0, -i, 0);
            if (i > 0)
            {
                var joint = Ode.Hinge(world);
                Ode.JointAttach(joint, b, chain[i - 1]);
                Ode.HingeAnchor(joint, 0, -i + 0.5f, 0);
                Ode.HingeAxis(joint, 0, 0, 1);
                Ode.HingeLimit(joint, 0, -1);
                Ode.HingeLimit(joint, 1, 1);
            }
        }

        for (int i = 0; i < 1200; i++)
        {
            Ode.BodyForce(chain[0], Math.Sin(i * 0.031f) * 2, Math.Cos(i * 0.019f) * 2, 0);
            Ode.BodyForceAt(chain[0], 0.3f, 0, 0, 0, 0.5f, 0);
            for (int j = 0; j < 8; j++)
            {
                var v = Ode.GetVelocity(chain[j]);
                Ode.BodyVelocity(chain[j], v.X * 0.99f, v.Y * 0.99f, v.Z * 0.99f);
                v = Ode.GetAngularVelocity(chain[j]);
                Ode.BodyAngularVelocity(chain[j], v.X * 0.9f, v.Y * 0.9f, v.Z * 0.9f);
            }

            Ode.WorldStep(world);
            if (i == 599 || i == 1199)
            {
                int r = i == 599 ? 0 : 1;
                for (int j = 0; j < 8; j++)
                {
                    var p = Ode.GetPosition(chain[j]);
                    var q = Ode.GetRotation(chain[j]);
                    Near(p.X, chainReference[r * 25 + j * 3 + 1], 0.00005f, "hinge x");
                    Near(p.Y, chainReference[r * 25 + j * 3 + 2], 0.00005f, "hinge y");
                    Near(Math.Atan2(q.Y.X, q.Y.Y), chainReference[r * 25 + j * 3 + 3], 0.00005f, "hinge angle");
                }
            }
        }

        Ode.WorldDestroy(world);
        return failure;
    }
}
