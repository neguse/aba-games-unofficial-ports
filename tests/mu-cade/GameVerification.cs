using Lub;

static class McdVerification
{
    static int failures = 0;
    static void Check(bool condition, string message) { if (!condition) { failures++; Console.WriteLine($"FAIL {message}"); } }
    static void Near(float a, float b, float t, string label) { if (!(Math.Abs(a - b) <= t)) { failures++; Console.WriteLine($"FAIL {label}: {a} != {b}"); } }
    static void Tick(int input, int n = 1)
    {
        TwinStickPad.input = input;
        for (int i = 0; i < n; i++) Game.manager.move_0();
    }
    static int Count<T>(ActorPool<T> pool, Func<T, bool> exists)
    {
        int n = 0;
        foreach (var a in pool.actor) if (exists(a)) n++;
        return n;
    }
    static int CountBullets() { return Count(Game.manager.bullets.simpleBullets.pool, a => a.ode.exists); }
    static int CountEnemies() { return Count(Game.manager.enemies.pool, a => a.ode.exists); }
    static void Fresh()
    {
        var g = Game.manager;
        g.rand.setSeed(1); g.startInGame(); g.enemies.clear(); g.stageManager.idle = true; Tick(0, 73);
    }
    static CentHead CreateCentHead(int kind, float rank, int size)
    {
        if (kind == 0) return CentHeadToAndFrom.create(rank, size);
        if (kind == 1) return CentHeadChase.create(rank, size);
        return CentHeadRoll.create(rank, size);
    }
    static void Controls()
    {
        var g = Game.manager;
        Check(g.ship.tails.Count == 63 && g.stageManager.appearances.Count == 32, "tail and appearance slots");
        Check(g.state == 0, "starts in title"); Tick(0, 3); Tick(256); Check(g.state == 2, "shot button starts the game");
        Fresh(); Check(g.ship.restartCnt <= 0 && g.ship.ode.exists, "ship ready");
        float x = g.ship._pos.x; Tick(8, 20); Check(g.ship._pos.x > x + 0.1f, "movement");
        float angle = g.ship.deg; Tick(256 | 1, 10); Near(g.ship.trgDeg, angle, 0.1f, "held aim"); Check(Count(g.ship.shots.pool, a => a.ode.exists) > 0, "shots fired");
        Tick(128, 10); Near(g.ship.trgDeg, -GameMath.PI / 2, 0.0001f, "second stick");
        int time = g.time; Tick(1024); Tick(0, 5); Check(g.paused && g.time == time, "pause freezes time");
        Tick(1024); Tick(0); Check(!g.paused && g.time > time, "pause resumes");
        Console.WriteLine("CONTROLS");
    }
    static void Tails()
    {
        var g = Game.manager;
        Fresh(); for (int i = 0; i < 8; i++) g.ship.addTail_1(1);
        Check(g.ship.tailNum == 8 && g.ship.getMultiplier() > 1, "eight tail joints");
        Tick(0, 120); Check(g.ship.tailNum == 8, "tail joints hold");
        int mult = g.ship.getMultiplier(); Tick(512);
        Check(g.ship.tailNum == 0 && g.ship.enhancedShotCnt == mult * 5 - 1 && g.ship.bulletDisapCnt > 0, "cutting tails");
        Tick(256, 3); Check(Count(g.ship.enhancedShots.pool, a => a.ode.exists) > 0, "enhanced shots");
        Console.WriteLine("TAILS");
    }
    static void Scores()
    {
        var g = Game.manager;
        Fresh(); g.score = 49999; g.addScore_1(1); Check(g.left == 1 && g.nextExtendScore == 200000, "first extend");
        g.score = 199999; g.addScore_1(1); Check(g.left == 2 && g.nextExtendScore == 400000, "second extend");
        g.score = 399999; g.addScore_1(1); Check(g.left == 2 && g.nextExtendScore == 600000, "extend cap");
        g.left = 0; g.ship.destroyed_0(); Check(g._isGameOver && g.left == -1, "loss");
        g.prefManager.prefData.recordResult(7654321, 123456);
        Check(g.prefManager.prefData.highScore[0] == 7654321 && g.prefManager.prefData.time[0] == 123456, "ranking record");
        int old = g.prefManager.prefData.highScore[0]; g.prefManager.loadText("bad");
        Check(g.prefManager.prefData.highScore[0] == old, "bad ranking text rejected");
        Console.WriteLine("SCORES");
    }
    static void Enemies()
    {
        var g = Game.manager;
        for (int kind = 0; kind < 3; kind++)
        {
            for (int size = 0; size <= 2; size++)
            {
                string label = $" kind {kind} size {size}";
                Fresh(); CentHead spec = CreateCentHead(kind, 30, size);
                Check(spec.setJointedEnemies_5(0, 10, 0, 0) != null && CountEnemies() == spec.bodyLength, $"jointed enemies{label}");
                int most = 0;
                for (int i = 0; i < 240; i++) { Tick(0); most = Math.Max(most, CountBullets()); }
                Check(most > 0, $"enemy barrage{label}");
                int before = NullLub.DrawnVertices(); g.draw(); Check(NullLub.DrawnVertices() - before > 0, $"enemy draw{label}");
            }
        }
        Fresh(); int score = g.score;
        if (g.enemies.getInstance() is { } block)
        {
            Check(block.setUp(g.stageManager._blockSpec, 0, 0, 0, 0, 1, 1, 1, 1), "block set");
            Ode.BodyPosition(block.ode._bodyId, 30, 0, -11); Tick(0, 2); Check(!block.ode.exists && g.score > score, "fallen block scores");
        }
        else Check(false, "block set");
        int drawn = NullLub.DrawnVertices(); Letter.drawString(Transform.Ortho(), [1, 1, 1, 1], GlBlend.SrcAlphaOne, "test", "ABC 123", 10, 20, 3);
        Check(NullLub.DrawnVertices() - drawn > 100, "glyphs");
        var lp = LinePoint.Make(); Check(lp.pos.Count == 8 && lp.posHist.Count == 40 && lp.posHist[0].Count == 8, "line point history");
        Fresh(); CentHead chase = CentHeadChase.create(30, 1);
        if (chase.setJointedEnemies_5(0, 10, 0, 0) is { } chaseHead)
        {
            Ode.BodyPosition(chaseHead.ode._bodyId, 30, 0, -11); Tick(0, 2);
            Check(!chaseHead.ode.exists && Count(g.tailParticles.pool, a => a.exists) > 0, "fallen head drops tail particles");
            Tick(0, 180); Check(g.ship.tailNum > 0 && g.ship.getMultiplier() == g.ship.tailNum + 1, "tail particles join the ship");
        }
        else Check(false, "chase head");
        Console.WriteLine("ENEMIES");
    }
    static void Stage()
    {
        var g = Game.manager;
        Fresh(); g.stageManager.idle = false;
        int maxEnemies = 0;
        int maxBullets = 0;
        for (int i = 1; i <= 4000; i++)
        {
            Tick(256 | (i % 240 < 120 ? 4 : 8));
            maxEnemies = Math.Max(maxEnemies, CountEnemies()); maxBullets = Math.Max(maxBullets, CountBullets());
            // The ship is destroyed only when it falls below z -10; putting it back before that keeps it alive for the whole run.
            if (i % 120 == 0 || Ode.GetPosition(g.ship.ode._bodyId).Z < -9) { Ode.BodyPosition(g.ship.ode._bodyId, 0, 0, 0); g.ship.ode.reset(); }
        }
        Check(maxEnemies > 10 && maxBullets > 0 && g.stageManager.rank > 0, $"stage run: enemies {maxEnemies} bullets {maxBullets} rank {g.stageManager.rank}");
        Console.WriteLine("STAGE");
    }
    // Original bundled ODE DLL: Box/sphere contacts, feedback and falling off the floor.
    static readonly List<List<float>> reference = [
        [59, 5, 0.571875f, 0, -0.0100158456f, 4.571875f, 0, -0.0100158457f, 0, 0, 9.99801936f],
        [119, 5, 2.26875f, 0, -0.01f, 6.26875f, 0, -0.0100000001f, 0, 0, 10.0000001f],
        [179, 5, 5.090625f, 0, -0.01f, 9.090625f, 0, -0.0100000001f, 0, 0, 10f],
        [239, 5, 9.0375f, 0, -0.00999999966f, 13.0375f, 0, -0.0100000001f, 0, 0, 9.99999997f],
        [299, 5, 14.109375f, 0, -0.00999999951f, 18.109375f, 0, -0.0100000001f, 0, 0, 9.99999998f],
        [359, 4, 19.1625f, 0, -0.0099999996f, 23.1643651f, 0, -3.75607769f, 0, 0, 7.99999995f],
        [419, 0, 23.1046387f, 0, -4.89290368f, 27.0953596f, 0, -24.3692741f, 0, 0, 0],
        [479, 0, 25.9273244f, 0, -27.134076f, 29.901354f, 0, -62.9824706f, 0, 0, 0],
        [539, 0, 27.6250101f, 0, -67.3752484f, 31.5823484f, 0, -119.595667f, 0, 0, 0],
        [599, 0, 28.1976958f, 0, -125.616421f, 32.1383429f, 0, -194.208863f, 0, 0, 0] ];
    static void AddVec3(List<float> row, Vec3 v) { row.Add(v.X); row.Add(v.Y); row.Add(v.Z); }
    static void Contacts()
    {
        Ode.Seed(1); OdeHandle w = Ode.WorldCreate(); Ode.WorldConfigure(w); OdeHandle group = Ode.GroupCreate();
        OdeHandle floor = Ode.Box(OdeHandle.None, 40, 40, 1); Ode.GeomPosition(floor, 0, 0, -1);
        List<OdeHandle> bodies = []; List<OdeHandle> geoms = [];
        for (int i = 0; i < 2; i++)
        {
            OdeHandle b = Ode.BodyCreate(w); bodies.Add(b); Ode.BodyGravity(b, false);
            Ode.BodyMass(b, Ode.MassAdjust(Ode.MassBox(1, 1, 1), 1)); Ode.BodyPosition(b, i * 4, 0, 2);
            geoms.Add(i == 0 ? Ode.Box(OdeHandle.None, 1, 1, 1) : Ode.Sphere(OdeHandle.None, 0.5f)); Ode.GeomBody(geoms[i], b);
        }
        for (int t = 0; t <= 599; t++)
        {
            Ode.ResetFeedback(); List<OdeContact> contacts = [];
            for (int i = 0; i < 2; i++)
            {
                Ode.BodyForce(bodies[i], t < 300 ? 0.125f : -0.125f, 0, -2);
                foreach (var c in Ode.Contacts(w, group, geoms[i], floor, true)) contacts.Add(c);
            }
            Ode.WorldStep(w);
            if (t % 60 == 59)
            {
                List<float> row = []; row.Add(t); row.Add(contacts.Count);
                foreach (var b in bodies) AddVec3(row, Ode.GetPosition(b));
                var sum = new Vec3(0, 0, 0);
                foreach (var c in contacts) sum += Ode.Feedback(c.Joint, 1);
                AddVec3(row, sum);
                List<float> expected = reference[(t + 1) / 60 - 1];
                Check(row[1] == expected[1], $"ODE contacts {t}: {row[1]} != {expected[1]}");
                for (int i = 2; i < row.Count; i++) Near(row[i], expected[i], 0.00005f, $"ODE {t}/{i + 1}");
            }
            Ode.GroupEmpty(group);
        }
        Ode.GroupDestroy(group); Ode.GeomDestroy(floor); foreach (var geom in geoms) Ode.GeomDestroy(geom); Ode.WorldDestroy(w);
        Console.WriteLine("ODE CONTACTS");
    }
    static readonly List<List<float>> chainReference = [
        [599, -0.980286337f, -6.36093847f, 1.14291272f, -0.0252237692f, -6.60355634f, 1.50103316f, 0.949540308f, -6.48335296f, 1.8859723f, 1.79248823f, -5.98902652f, 2.31634236f, 2.41385808f, -5.21811034f, 2.60966964f, 2.89063485f, -4.33696082f, 2.68079432f, 3.32608604f, -3.4332434f, 2.7032802f, 3.70564017f, -2.50675861f, 2.80146187f],
        [1199, 0.75208507f, -5.28502118f, 2.06679669f, 1.59299712f, -4.74858353f, 2.21047471f, 2.39299397f, -4.14850514f, 2.21822738f, 3.14603187f, -3.49380011f, 2.3546222f, 3.74371646f, -2.70343419f, 2.63334916f, 4.06937314f, -1.77104964f, 2.97639083f, 4.1001714f, -0.773927667f, -3.04185101f, 3.86567287f, 0.198476356f, -2.77326295f] ];
    static void Chain()
    {
        Ode.Seed(1); OdeHandle world = Ode.WorldCreate(); Ode.WorldConfigure(world);
        List<OdeHandle> bodies = [];
        for (int i = 0; i <= 7; i++)
        {
            OdeHandle b = Ode.BodyCreate(world); bodies.Add(b); Ode.BodyGravity(b, false);
            Ode.BodyMass(b, Ode.MassAdjust(Ode.MassBox(1, 0.5f, 1), 1)); Ode.BodyPosition(b, 0, -i, 0);
            if (i > 0)
            {
                OdeHandle joint = Ode.Hinge(world); Ode.JointAttach(joint, b, bodies[i - 1]); Ode.HingeAnchor(joint, 0, -i + 0.5f, 0);
                Ode.HingeAxis(joint, 0, 0, 1); Ode.HingeLimit(joint, 0, -1); Ode.HingeLimit(joint, 1, 1);
            }
        }
        for (int i = 0; i <= 1199; i++)
        {
            Ode.BodyForce(bodies[0], Math.Sin(i * 0.031f) * 2, Math.Cos(i * 0.019f) * 2, 0); Ode.BodyForceAt(bodies[0], 0.3f, 0, 0, 0, 0.5f, 0);
            foreach (var b in bodies)
            {
                var v = Ode.GetVelocity(b); Ode.BodyVelocity(b, v.X * 0.99f, v.Y * 0.99f, v.Z * 0.99f);
                v = Ode.GetAngularVelocity(b); Ode.BodyAngularVelocity(b, v.X * 0.9f, v.Y * 0.9f, v.Z * 0.9f);
            }
            Ode.WorldStep(world);
            if (i == 599 || i == 1199)
            {
                List<float> row = chainReference[i == 599 ? 0 : 1];
                for (int j = 0; j < bodies.Count; j++)
                {
                    var p = Ode.GetPosition(bodies[j]);
                    var r = Ode.GetRotation(bodies[j]);
                    Near(p.X, row[j * 3 + 1], 0.00005f, "hinge x"); Near(p.Y, row[j * 3 + 2], 0.00005f, "hinge y");
                    Near(Math.Atan2(r.Y.X, r.Y.Y), row[j * 3 + 3], 0.00005f, "hinge angle");
                }
            }
        }
        Ode.WorldDestroy(world);
        Console.WriteLine("ODE CHAIN");
    }
    static bool Same(Vec4 a, Vec4 b) { return Math.Abs(a.X - b.X) < 1e-6f && Math.Abs(a.Y - b.Y) < 1e-6f && Math.Abs(a.Z - b.Z) < 1e-6f; }
    static bool Finite(Vec3 v) { return v.X - v.X == 0 && v.Y - v.Y == 0 && v.Z - v.Z == 0; }
    static bool Keep(List<OdeHandle> found, OdeHandle a, OdeHandle b) { found.Add(a); found.Add(b); return true; }
    // int に入らないほど遠い物体があっても、当たりを調べ終え、近い組を見つける。
    static void Far()
    {
        OdeHandle world = Ode.WorldCreate(); OdeHandle space = Ode.SpaceCreate();
        List<float> places = [0, 0.5f, 1e12f, -1e12f];
        foreach (var at in places)
        {
            OdeHandle body = Ode.BodyCreate(world); Ode.BodyPosition(body, at, at, at); Ode.GeomBody(Ode.Box(space, 1, 1, 1), body);
        }
        List<OdeHandle> found = [];
        Check(Ode.Collide(space, (a, b) => Keep(found, a, b)) && found.Count == 2, "the near pair among far bodies");
        Ode.SpaceDestroy(space); Ode.WorldDestroy(world);
        Console.WriteLine("ODE FAR");
    }
    // 作った物の番号、当たりの呼び返し、反力を覚える数の上限、消す順番
    static void Lifecycle(int run)
    {
        OdeHandle world = Ode.WorldCreate(); Ode.WorldConfigure(world); Ode.WorldGravity(world, 0, 0, -2);
        OdeHandle space = Ode.SpaceCreate(); OdeHandle group = Ode.GroupCreate(); OdeHandle body = Ode.BodyCreate(world);
        OdeHandle box = Ode.Box(space, 1, 1, 1); OdeHandle floor = Ode.Plane(space, 0, 0, 1, 0);
        Ode.BodyMass(body, Ode.MassAdjust(Ode.MassBox(1, 1, 1), 1)); Ode.BodyPosition(body, 0, 0, 0.45f); Ode.GeomBody(box, body);
        Dictionary<OdeHandle, string> names = []; names[body] = "body";
        Check(names[Ode.GetBody(box)] == "body" && Ode.GetBody(floor) == OdeHandle.None, "the body of a geom");

        var rotation = new OdeRotation(new Vec4(0, -1, 0, 0), new Vec4(1, 0, 0, 0), new Vec4(0, 0, 1, 0));
        Ode.BodyRotation(body, rotation);
        var turned = Ode.GetRotation(body);
        Check(Same(turned.X, rotation.X) && Same(turned.Y, rotation.Y) && Same(turned.Z, rotation.Z), "rotation");
        Ode.BodyRelForce(body, 1, 0, 0);
        var force = Ode.GetForce(body);
        Check(Same(new Vec4(force.X, force.Y, force.Z, 0), new Vec4(0, 1, 0, 0)), "relative force");
        Ode.BodySetForce(body, 0, 0, 0); Ode.BodySetTorque(body, 0, 0, 0); Ode.BodyVelocity(body, 0, 0, 0); Ode.BodyAngularVelocity(body, 0, 0, 0);
        Ode.BodyDisable(body); Ode.BodyEnable(body);

        List<OdeHandle> found = [];
        Check(Ode.Collide(space, (a, b) => Keep(found, a, b)) && found.Count == 2 && !found.Contains(OdeHandle.None), "the pairs of a space");
        found.Clear();
        Check(Ode.CollideWith(box, space, (a, b) => Keep(found, a, b)) && found.Count == 2 && !found.Contains(OdeHandle.None), "the pairs of a geom");
        Check(!Ode.CollideWith(box, space, (a, b) => false), "a callback that gives false ends the pairs");

        Ode.ResetFeedback(); List<OdeContact> contacts = [];
        for (int i = 0; i < 35; i++) foreach (var c in Ode.Contacts(world, group, box, floor, true)) contacts.Add(c);
        Check(contacts.Count == 100, $"100 contacts keep their force, not {contacts.Count}");
        Ode.WorldStep(world);
        foreach (var c in contacts) Check(Finite(Ode.Feedback(c.Joint, 1)) && Finite(Ode.Feedback(c.Joint, 2)), "the force of a contact");
        Ode.GroupEmpty(group); Ode.ResetFeedback();
        Check(Ode.Contacts(world, group, box, floor, false).Count == 0, "contacts without their force");
        Ode.GroupEmpty(group);

        // 入れ物の geom は中身を持たないので、中身も自分で消す。
        OdeHandle holder = Ode.Transform(space); OdeHandle child = Ode.Box(OdeHandle.None, 1, 1, 1);
        Ode.TransformGeom(holder, child); Ode.GeomPosition(child, 2, 0, 0); Ode.GeomBody(holder, body); Ode.GeomDestroy(child);
        if (run % 2 == 0) { Ode.GeomDestroy(holder); Ode.BodyDestroy(body); }
        Ode.GroupDestroy(group); Ode.SpaceDestroy(space); Ode.WorldDestroy(world);
    }
    public static void Main()
    {
        Game.Init();
        Controls();
        Tails();
        Scores();
        Enemies();
        Stage();
        Game.manager.clearAll();
        Contacts();
        Chain();
        Far();
        for (int run = 0; run < 20; run++) Lifecycle(run);
        Console.WriteLine("ODE LIFECYCLE");
        Console.WriteLine($"RESULT {failures}");
    }
}
