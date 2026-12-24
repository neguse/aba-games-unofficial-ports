// Copyright 2006 Kenta Cho. Some rights reserved.
using Lub;

class CentBarrage
{
    public int type = 0;
    public float speedRank = 0;
    public int interval = 0;
    public string wayMorphBml = "";
    public float wayMorphRank = 0;
    public string barMorphBml = "";
    public float barMorphRank = 0;
    public void set_4_BulletPool_Ship_EnemyState_Single(BulletPool bullets, Ship ship, EnemyState state, float orderRatio = 0)
    {
        state.barrage.clear();
        switch (type)
        {
            case CentBarrageBasicBarrageType.AIM or CentBarrageBasicBarrageType.FRONT or CentBarrageBasicBarrageType.PLUMB or CentBarrageBasicBarrageType.AIM_IN_ORDER:
                state.barrage.addBml_4("basic", "straight.xml", 1, speedRank);
                break;
            case CentBarrageBasicBarrageType.SIDE:
                state.barrage.addBml_4("basic", "side.xml", 1, speedRank);
                break;
            case CentBarrageBasicBarrageType.ONE_SIDE:
                state.barrage.addBml_4("basic", "sideoneway.xml", 1, speedRank);
                break;
        }

        if ((wayMorphBml) != null)
            state.barrage.addBml_4("waymorph", wayMorphBml, wayMorphRank, speedRank);
        if ((barMorphBml) != null)
            state.barrage.addBml_4("barmorph", barMorphBml, barMorphRank, speedRank);
        int sc = 0;
        if (type == CentBarrageBasicBarrageType.AIM_IN_ORDER)
            sc = GameMath.integer((interval * orderRatio));
        state.barrage.setWait(sc, interval);
        state.topBullet = state.barrage.addTopBullet_3(bullets, ship);
        if (!((state.topBullet) != null))
            return;
        state.topBullet.activated = false;
        switch (type)
        {
            case CentBarrageBasicBarrageType.AIM or CentBarrageBasicBarrageType.AIM_IN_ORDER:
                break;
            case CentBarrageBasicBarrageType.FRONT or CentBarrageBasicBarrageType.SIDE or CentBarrageBasicBarrageType.ONE_SIDE:
                state.setTopBulletDirection = true;
                state.topBullet.unsetAimTop();
                break;
            case CentBarrageBasicBarrageType.PLUMB:
                state.setPlumbDirection = true;
                state.topBullet.unsetAimTop();
                break;
        }
    }
}

static class CentHeadToAndFrom
{
    public static void initLengthAndSize(CentHead h, int size)
    {
        // TODO(tcs): this is no TinyC#: DefaultExpression
        float ss = default(float);
        switch (size)
        {
            case 0:
                h.bodyLength = 4 + EnemySpecBase.rand.nextInt(4);
                ss = 0.9f + EnemySpecBase.rand.nextFloat(0.3f);
                break;
            case 1:
                h.bodyLength = 5 + EnemySpecBase.rand.nextInt(3);
                ss = 1.3f + EnemySpecBase.rand.nextFloat(0.2f);
                break;
            case 2:
                h.bodyLength = 7 + EnemySpecBase.rand.nextInt(2);
                ss = 1.6f + EnemySpecBase.rand.nextFloat(0.1f);
                break;
        }

        h.baseSize = size;
        h.sizeScale = new Vector3 { x = ss, y = ss, z = 1 };
        h.massScale = ss * ss;
    }

    public static float calcBarrageRank(float br)
    {
        if (br < 0.01f)
            return 0;
        else
            return 1 - 1 / GameMath.sqrt(br);
    }

    public static Vec3 calcBarrageSpeedAndInterval(float rank, float br, float minInterval = 20, float maxInterval = 120)
    {
        float speed = 0;
        int interval = 0;
        float sr = br * (0.5f + EnemySpecBase.rand.nextSignedFloat(0.2f));
        float ir = br - sr;
        if (sr < 1)
        {
            sr = 1;
        }
        else
        {
            rank -= sr;
            sr = 2.5f - 1.5f / GameMath.sqrt(sr);
        }

        speed = sr;
        if (ir < 1)
            ir = 1;
        else
            rank -= ir;
        interval = GameMath.integer((minInterval + (maxInterval - minInterval) / ir));
        return new Vec3(rank, speed, interval);
    }

    public static Vec3 calcForwardForceAndSlowVelocity(CentHead h, float rank, int size)
    {
        float forwardForceScale = 0;
        float slowVelocityRatio = 0;
        forwardForceScale = 1;
        if (EnemySpecBase.rand.nextInt(5) == 0)
        {
            float ff = rank * (0.1f + EnemySpecBase.rand.nextFloat(0.3f - size * 0.1f));
            if (ff < 0)
                ff = 0;
            forwardForceScale = 1 + GameMath.sqrt(ff);
            rank -= ff * 0.2f;
        }

        forwardForceScale *= (float)h.bodyLength / 5;
        slowVelocityRatio = 1;
        if (size >= 1)
        {
            float sv = rank * (0.1f + EnemySpecBase.rand.nextFloat(0.1f)) * size;
            if (sv < 0)
                sv = 0;
            slowVelocityRatio = 1 + sv * 3;
            rank -= sv * 0.2f;
        }

        return new Vec3(rank, forwardForceScale, slowVelocityRatio);
    }

    public const float COLOR_R = 0.5f;
    public const float COLOR_G = 0.25f;
    public const float COLOR_B = 1.0f;
    public static readonly List<string> BAR_MORPH_BML = [
        "baraccel.xml",
        "whip.xml",
        "slidebar.xml",
        "slidebaraccel.xml",
        "slidewhip.xml"
    ];
    public static CentHead create(Field field, Ship ship, BulletPool bullets, World world, float rank, int size)
    {
        CentHead h = CentHead.Make(field, ship, bullets, world, CentHeadCentType.TO_AND_FROM);
        h.headSpec = h;
        h.bodySpec = CentBody.Make(field, ship, bullets, world, h, CentBodyCentType.TO_AND_FROM, COLOR_R, COLOR_G, COLOR_B);
        initLengthAndSize(h, size);
        float rk = rank;
        if (size <= 0)
        {
            h.bodyBarrage = null;
        }
        else
        {
            h.bodyBarrage = new CentBarrage { };
            if (EnemySpecBase.rand.nextInt(2) == 0)
                h.bodyBarrage.type = CentBarrageBasicBarrageType.PLUMB;
            else
                h.bodyBarrage.type = CentBarrageBasicBarrageType.SIDE;
            h.bodyBarrage.wayMorphBml = null;
            float br_0 = rk * (0.1f * size + EnemySpecBase.rand.nextFloat(0.1f));
            float brv_0 = calcBarrageRank(br_0);
            if (brv_0 >= 0.1f)
            {
                h.bodyBarrage.barMorphBml = BAR_MORPH_BML[EnemySpecBase.rand.nextInt(BAR_MORPH_BML.Count)];
                h.bodyBarrage.barMorphRank = brv_0;
                rk -= br_0 * 2;
            }
            else
            {
                h.bodyBarrage.barMorphBml = null;
            }

            // TODO(tcs): this is no TinyC#: DefaultExpression
            float sp_0 = default(float);
            // TODO(tcs): this is no TinyC#: DefaultExpression
            int iv_0 = default(int);
            {
                Vec3 values_0 = calcBarrageSpeedAndInterval(rk, rk * 0.25f, 20, 150);
                rk = values_0.X;
                sp_0 = values_0.Y;
                iv_0 = GameMath.integer(values_0.Z);
            }

            h.bodyBarrage.speedRank = sp_0;
            h.bodyBarrage.interval = iv_0;
        }

        h.headBarrage = new CentBarrage { };
        h.headBarrage.type = CentBarrageBasicBarrageType.FRONT;
        h.headBarrage.wayMorphBml = null;
        float br_1 = rk * (0.1f * size + EnemySpecBase.rand.nextFloat(0.3f));
        float brv_1 = calcBarrageRank(br_1);
        if (brv_1 >= 0.1f)
        {
            h.headBarrage.barMorphBml = BAR_MORPH_BML[EnemySpecBase.rand.nextInt(BAR_MORPH_BML.Count)];
            h.headBarrage.barMorphRank = brv_1;
            rk -= br_1 * 2;
        }
        else
        {
            h.headBarrage.barMorphBml = null;
        }

        // TODO(tcs): this is no TinyC#: DefaultExpression
        float ffs = default(float);
        // TODO(tcs): this is no TinyC#: DefaultExpression
        float svr = default(float);
        {
            Vec3 values_1 = calcForwardForceAndSlowVelocity(h, rk, size);
            rk = values_1.X;
            ffs = values_1.Y;
            svr = values_1.Z;
        }

        h.forwardForceScale = ffs;
        h.slowVelocityRatio = svr;
        // TODO(tcs): this is no TinyC#: DefaultExpression
        float sp_1 = default(float);
        // TODO(tcs): this is no TinyC#: DefaultExpression
        int iv_1 = default(int);
        switch (size)
        {
            case 0:
            {
                Vec3 values_2 = calcBarrageSpeedAndInterval(rk, rk);
                rk = values_2.X;
                sp_1 = values_2.Y;
                iv_1 = GameMath.integer(values_2.Z);
            }

                break;
            case 1:
            {
                Vec3 values_3 = calcBarrageSpeedAndInterval(rk, rk, 10, 90);
                rk = values_3.X;
                sp_1 = values_3.Y;
                iv_1 = GameMath.integer(values_3.Z);
            }

                break;
            case 2:
            {
                Vec3 values_4 = calcBarrageSpeedAndInterval(rk, rk, 5, 60);
                rk = values_4.X;
                sp_1 = values_4.Y;
                iv_1 = GameMath.integer(values_4.Z);
            }

                break;
        }

        h.headBarrage.speedRank = sp_1;
        h.headBarrage.interval = iv_1;
        h._colorR = COLOR_R;
        h._colorG = COLOR_G;
        h._colorB = COLOR_B;
        return h;
    }
}

static class CentHeadChase
{
    public static void initLengthAndSize(CentHead h, int size)
    {
        // TODO(tcs): this is no TinyC#: DefaultExpression
        float ss = default(float);
        switch (size)
        {
            case 0:
                h.bodyLength = 4 + EnemySpecBase.rand.nextInt(4);
                ss = 0.9f + EnemySpecBase.rand.nextFloat(0.3f);
                break;
            case 1:
                h.bodyLength = 5 + EnemySpecBase.rand.nextInt(3);
                ss = 1.3f + EnemySpecBase.rand.nextFloat(0.2f);
                break;
            case 2:
                h.bodyLength = 7 + EnemySpecBase.rand.nextInt(2);
                ss = 1.6f + EnemySpecBase.rand.nextFloat(0.1f);
                break;
        }

        h.baseSize = size;
        h.sizeScale = new Vector3 { x = ss, y = ss, z = 1 };
        h.massScale = ss * ss;
    }

    public static float calcBarrageRank(float br)
    {
        if (br < 0.01f)
            return 0;
        else
            return 1 - 1 / GameMath.sqrt(br);
    }

    public static Vec3 calcBarrageSpeedAndInterval(float rank, float br, float minInterval = 20, float maxInterval = 120)
    {
        float speed = 0;
        int interval = 0;
        float sr = br * (0.5f + EnemySpecBase.rand.nextSignedFloat(0.2f));
        float ir = br - sr;
        if (sr < 1)
        {
            sr = 1;
        }
        else
        {
            rank -= sr;
            sr = 2.5f - 1.5f / GameMath.sqrt(sr);
        }

        speed = sr;
        if (ir < 1)
            ir = 1;
        else
            rank -= ir;
        interval = GameMath.integer((minInterval + (maxInterval - minInterval) / ir));
        return new Vec3(rank, speed, interval);
    }

    public static Vec3 calcForwardForceAndSlowVelocity(CentHead h, float rank, int size)
    {
        float forwardForceScale = 0;
        float slowVelocityRatio = 0;
        forwardForceScale = 1;
        if (EnemySpecBase.rand.nextInt(5) == 0)
        {
            float ff = rank * (0.1f + EnemySpecBase.rand.nextFloat(0.3f - size * 0.1f));
            if (ff < 0)
                ff = 0;
            forwardForceScale = 1 + GameMath.sqrt(ff);
            rank -= ff * 0.2f;
        }

        forwardForceScale *= (float)h.bodyLength / 5;
        slowVelocityRatio = 1;
        if (size >= 1)
        {
            float sv = rank * (0.1f + EnemySpecBase.rand.nextFloat(0.1f)) * size;
            if (sv < 0)
                sv = 0;
            slowVelocityRatio = 1 + sv * 3;
            rank -= sv * 0.2f;
        }

        return new Vec3(rank, forwardForceScale, slowVelocityRatio);
    }

    public const float COLOR_R = 0.75f;
    public const float COLOR_G = 0.25f;
    public const float COLOR_B = 0.75f;
    public static readonly List<string> WAY_MORPH_BML = [
        "accnway.xml",
        "decnway.xml",
        "nway.xml"
    ];
    public static readonly List<string> BAR_MORPH_BML = [
        "bar.xml",
        "baraccel.xml",
        "whip.xml"
    ];
    public static CentHead create(Field field, Ship ship, BulletPool bullets, World world, float rank, int size)
    {
        CentHead h = CentHead.Make(field, ship, bullets, world, CentHeadCentType.CHASE);
        h.headSpec = h;
        h.bodySpec = CentBody.Make(field, ship, bullets, world, h, CentBodyCentType.CHASE, COLOR_R, COLOR_G, COLOR_B);
        initLengthAndSize(h, size);
        float rk = rank;
        if (size <= 1)
        {
            h.bodyBarrage = null;
        }
        else
        {
            h.bodyBarrage = new CentBarrage { };
            h.bodyBarrage.type = CentBarrageBasicBarrageType.AIM_IN_ORDER;
            h.bodyBarrage.wayMorphBml = null;
            float br_0 = rk * (0.1f + EnemySpecBase.rand.nextFloat(0.1f));
            float brv_0 = calcBarrageRank(br_0);
            if (brv_0 >= 0.1f)
            {
                h.bodyBarrage.barMorphBml = BAR_MORPH_BML[EnemySpecBase.rand.nextInt(BAR_MORPH_BML.Count)];
                h.bodyBarrage.barMorphRank = brv_0;
                rk -= br_0 * 2;
            }
            else
            {
                h.bodyBarrage.barMorphBml = null;
            }

            // TODO(tcs): this is no TinyC#: DefaultExpression
            float sp_0 = default(float);
            // TODO(tcs): this is no TinyC#: DefaultExpression
            int iv_0 = default(int);
            {
                Vec3 values_0 = calcBarrageSpeedAndInterval(rk, rk * 0.2f);
                rk = values_0.X;
                sp_0 = values_0.Y;
                iv_0 = GameMath.integer(values_0.Z);
            }

            h.bodyBarrage.speedRank = sp_0;
            h.bodyBarrage.interval = iv_0;
        }

        h.headBarrage = new CentBarrage { };
        h.headBarrage.type = CentBarrageBasicBarrageType.FRONT;
        // TODO(tcs): this is no TinyC#: DefaultExpression
        float wr = default(float);
        switch (size)
        {
            case 0:
                wr = 0;
                break;
            case 1:
                wr = rk * (0.2f + EnemySpecBase.rand.nextFloat(0.1f));
                break;
            case 2:
                wr = rk * (0.1f + EnemySpecBase.rand.nextFloat(0.1f));
                break;
        }

        float br_1 = rk * EnemySpecBase.rand.nextFloat(0.3f);
        float wrv = calcBarrageRank(wr);
        float brv_1 = calcBarrageRank(br_1);
        if (wrv >= 0.2f)
        {
            h.headBarrage.wayMorphBml = WAY_MORPH_BML[EnemySpecBase.rand.nextInt(WAY_MORPH_BML.Count)];
            h.headBarrage.wayMorphRank = wrv;
            rk -= wr * 2;
        }
        else
        {
            h.headBarrage.wayMorphBml = null;
        }

        if (brv_1 >= 0.1f)
        {
            h.headBarrage.barMorphBml = BAR_MORPH_BML[EnemySpecBase.rand.nextInt(BAR_MORPH_BML.Count)];
            h.headBarrage.barMorphRank = brv_1;
            rk -= br_1 * 2;
        }
        else
        {
            h.headBarrage.barMorphBml = null;
        }

        // TODO(tcs): this is no TinyC#: DefaultExpression
        float ffs = default(float);
        // TODO(tcs): this is no TinyC#: DefaultExpression
        float svr = default(float);
        {
            Vec3 values_1 = calcForwardForceAndSlowVelocity(h, rk, size);
            rk = values_1.X;
            ffs = values_1.Y;
            svr = values_1.Z;
        }

        h.forwardForceScale = ffs;
        h.slowVelocityRatio = svr;
        // TODO(tcs): this is no TinyC#: DefaultExpression
        float sp_1 = default(float);
        // TODO(tcs): this is no TinyC#: DefaultExpression
        int iv_1 = default(int);
        if (size <= 0)
        {
            Vec3 values_2 = calcBarrageSpeedAndInterval(rk, rk);
            rk = values_2.X;
            sp_1 = values_2.Y;
            iv_1 = GameMath.integer(values_2.Z);
        }
        else
        {
            Vec3 values_3 = calcBarrageSpeedAndInterval(rk, rk, 10, 90);
            rk = values_3.X;
            sp_1 = values_3.Y;
            iv_1 = GameMath.integer(values_3.Z);
        }

        h.headBarrage.speedRank = sp_1;
        h.headBarrage.interval = iv_1;
        h._colorR = COLOR_R;
        h._colorG = COLOR_G;
        h._colorB = COLOR_B;
        return h;
    }
}

static class CentHeadRoll
{
    public static void initLengthAndSize(CentHead h, int size)
    {
        // TODO(tcs): this is no TinyC#: DefaultExpression
        float ss = default(float);
        switch (size)
        {
            case 0:
                h.bodyLength = 4 + EnemySpecBase.rand.nextInt(4);
                ss = 0.9f + EnemySpecBase.rand.nextFloat(0.3f);
                break;
            case 1:
                h.bodyLength = 5 + EnemySpecBase.rand.nextInt(3);
                ss = 1.3f + EnemySpecBase.rand.nextFloat(0.2f);
                break;
            case 2:
                h.bodyLength = 7 + EnemySpecBase.rand.nextInt(2);
                ss = 1.6f + EnemySpecBase.rand.nextFloat(0.1f);
                break;
        }

        h.baseSize = size;
        h.sizeScale = new Vector3 { x = ss, y = ss, z = 1 };
        h.massScale = ss * ss;
    }

    public static float calcBarrageRank(float br)
    {
        if (br < 0.01f)
            return 0;
        else
            return 1 - 1 / GameMath.sqrt(br);
    }

    public static Vec3 calcBarrageSpeedAndInterval(float rank, float br, float minInterval = 20, float maxInterval = 120)
    {
        float speed = 0;
        int interval = 0;
        float sr = br * (0.5f + EnemySpecBase.rand.nextSignedFloat(0.2f));
        float ir = br - sr;
        if (sr < 1)
        {
            sr = 1;
        }
        else
        {
            rank -= sr;
            sr = 2.5f - 1.5f / GameMath.sqrt(sr);
        }

        speed = sr;
        if (ir < 1)
            ir = 1;
        else
            rank -= ir;
        interval = GameMath.integer((minInterval + (maxInterval - minInterval) / ir));
        return new Vec3(rank, speed, interval);
    }

    public static Vec3 calcForwardForceAndSlowVelocity(CentHead h, float rank, int size)
    {
        float forwardForceScale = 0;
        float slowVelocityRatio = 0;
        forwardForceScale = 1;
        if (EnemySpecBase.rand.nextInt(5) == 0)
        {
            float ff = rank * (0.1f + EnemySpecBase.rand.nextFloat(0.3f - size * 0.1f));
            if (ff < 0)
                ff = 0;
            forwardForceScale = 1 + GameMath.sqrt(ff);
            rank -= ff * 0.2f;
        }

        forwardForceScale *= (float)h.bodyLength / 5;
        slowVelocityRatio = 1;
        if (size >= 1)
        {
            float sv = rank * (0.1f + EnemySpecBase.rand.nextFloat(0.1f)) * size;
            if (sv < 0)
                sv = 0;
            slowVelocityRatio = 1 + sv * 3;
            rank -= sv * 0.2f;
        }

        return new Vec3(rank, forwardForceScale, slowVelocityRatio);
    }

    public const float COLOR_R = 0.25f;
    public const float COLOR_G = 0.75f;
    public const float COLOR_B = 0.75f;
    public static readonly List<string> WAY_MORPH_BML = [
        "nway.xml",
        "round.xml"
    ];
    public static readonly List<string> BAR_MORPH_BML = [
        "bar.xml",
        "baraccel.xml",
        "whip.xml",
        "slidebar.xml",
        "slidebaraccel.xml",
        "slidewhip.xml"
    ];
    public static CentHead create(Field field, Ship ship, BulletPool bullets, World world, float rank, int size)
    {
        CentHead h = CentHead.Make(field, ship, bullets, world, CentHeadCentType.ROLL);
        h.headSpec = h;
        h.bodySpec = CentBody.Make(field, ship, bullets, world, h, CentBodyCentType.ROLL, COLOR_R, COLOR_G, COLOR_B);
        initLengthAndSize(h, size);
        h.bodyLength = 6;
        float rk = rank;
        h.bodyBarrage = new CentBarrage { };
        h.bodyBarrage.type = CentBarrageBasicBarrageType.ONE_SIDE;
        h.bodyBarrage.wayMorphBml = null;
        float br_0 = rk * (0.1f * size + EnemySpecBase.rand.nextFloat(0.1f));
        float brv_0 = calcBarrageRank(br_0);
        if (brv_0 >= 0.1f)
        {
            h.bodyBarrage.barMorphBml = BAR_MORPH_BML[EnemySpecBase.rand.nextInt(BAR_MORPH_BML.Count)];
            h.bodyBarrage.barMorphRank = brv_0;
            rk -= br_0 * 2;
        }
        else
        {
            h.bodyBarrage.barMorphBml = null;
        }

        // TODO(tcs): this is no TinyC#: DefaultExpression
        float sp_0 = default(float);
        // TODO(tcs): this is no TinyC#: DefaultExpression
        int iv_0 = default(int);
        switch (size)
        {
            case 0:
            {
                Vec3 values_0 = calcBarrageSpeedAndInterval(rk, rk * 0.5f, 10, 60);
                rk = values_0.X;
                sp_0 = values_0.Y;
                iv_0 = GameMath.integer(values_0.Z);
            }

                break;
            case 1:
            {
                Vec3 values_1 = calcBarrageSpeedAndInterval(rk, rk * 0.3f, 5, 40);
                rk = values_1.X;
                sp_0 = values_1.Y;
                iv_0 = GameMath.integer(values_1.Z);
            }

                break;
            case 2:
            {
                Vec3 values_2 = calcBarrageSpeedAndInterval(rk, rk * 0.3f, 3, 24);
                rk = values_2.X;
                sp_0 = values_2.Y;
                iv_0 = GameMath.integer(values_2.Z);
            }

                break;
        }

        h.bodyBarrage.speedRank = sp_0;
        h.bodyBarrage.interval = iv_0;
        if (size <= 0)
        {
            h.headBarrage = h.bodyBarrage;
            // TODO(tcs): this is no TinyC#: DefaultExpression
            float ffs_0 = default(float);
            // TODO(tcs): this is no TinyC#: DefaultExpression
            float svr_0 = default(float);
            {
                Vec3 values_3 = calcForwardForceAndSlowVelocity(h, rk, size);
                rk = values_3.X;
                ffs_0 = values_3.Y;
                svr_0 = values_3.Z;
            }

            h.forwardForceScale = ffs_0;
            h.slowVelocityRatio = svr_0;
        }
        else
        {
            h.headBarrage = new CentBarrage { };
            h.headBarrage.type = CentBarrageBasicBarrageType.FRONT;
            float wr = rk * (size * 0.2f + EnemySpecBase.rand.nextFloat(0.2f));
            float br_1 = rk * EnemySpecBase.rand.nextFloat(0.2f);
            float wrv = calcBarrageRank(wr);
            float brv_1 = calcBarrageRank(br_1);
            if (wrv >= 0.2f)
            {
                h.headBarrage.wayMorphBml = WAY_MORPH_BML[EnemySpecBase.rand.nextInt(WAY_MORPH_BML.Count)];
                h.headBarrage.wayMorphRank = wrv;
                rk -= wr * 2;
            }
            else
            {
                h.headBarrage.wayMorphBml = null;
            }

            if (brv_1 >= 0.1f)
            {
                h.headBarrage.barMorphBml = BAR_MORPH_BML[EnemySpecBase.rand.nextInt(BAR_MORPH_BML.Count)];
                h.headBarrage.barMorphRank = brv_1;
                rk -= br_1 * 2;
            }
            else
            {
                h.headBarrage.barMorphBml = null;
            }

            // TODO(tcs): this is no TinyC#: DefaultExpression
            float ffs_1 = default(float);
            // TODO(tcs): this is no TinyC#: DefaultExpression
            float svr_1 = default(float);
            {
                Vec3 values_4 = calcForwardForceAndSlowVelocity(h, rk, size);
                rk = values_4.X;
                ffs_1 = values_4.Y;
                svr_1 = values_4.Z;
            }

            h.forwardForceScale = ffs_1;
            h.slowVelocityRatio = svr_1;
            // TODO(tcs): this is no TinyC#: DefaultExpression
            float sp_1 = default(float);
            // TODO(tcs): this is no TinyC#: DefaultExpression
            int iv_1 = default(int);
            {
                Vec3 values_5 = calcBarrageSpeedAndInterval(rk, rk, 10, 60);
                rk = values_5.X;
                sp_1 = values_5.Y;
                iv_1 = GameMath.integer(values_5.Z);
            }

            h.headBarrage.speedRank = sp_1;
            h.headBarrage.interval = iv_1;
        }

        h._colorR = COLOR_R;
        h._colorG = COLOR_G;
        h._colorB = COLOR_B;
        return h;
    }
}

class CentHead : EnemySpec, JointedEnemySpec, ConnectedParticlesBodyAddable
{
    public static readonly List<List<int>> TURN_TRG_DEG = [
        [
            5,
            4,
            3,
            -1,
            -1,
            -1,
            3,
            4
        ],
        [
            5,
            6,
            7,
            6,
            5,
            -1,
            -1,
            -1
        ],
        [
            -1,
            -1,
            7,
            0,
            1,
            0,
            7,
            -1
        ],
        [
            1,
            -1,
            -1,
            -1,
            1,
            2,
            3,
            2
        ]
    ];
    public const float SIZE = 1.0f;
    public const float WIDTH = 0.25f;
    public const float MASS = 1.0f;
    public const float FORWARD_FORCE_BASE = 5;
    public const float ANGULAR_FORCE_BASE = 10;
    public const float SLOW_VELOCITY_RATIO_CONST = 0.01f;
    public const float SLOW_ANGULAR_RATIO = 0.1f;
    // TODO(tcs): give headSpec a value
    public CentHead headSpec;
    public int bodyLength = 0;
    public int baseSize = 0;
    public required int centType;
    public required Field field;
    public required Ship ship;
    public required BulletPool bullets;
    public required World world;
    public required ShapeGroup shape;
    public Drawable subShape = null;
    public bool _rotate2d = true;
    public bool _collideBullet = false;
    public float _colorR = 0;
    public float _colorG = 0;
    public float _colorB = 0;
    public bool move_2(Enemy enemy, EnemyState state)
    {
        if (field.checkInField_1_Vector3(state.pos))
        {
            if (state.isHead)
                enemy.ode.addRelForce(0, FORWARD_FORCE_BASE * state.forwardForceScale);
            if ((state.topBullet) != null)
                state.topBullet.activated = true;
            _ = state.linePoint.enableSpectrumColor(true);
            switch (state.type)
            {
                case CentHeadCentType.TO_AND_FROM:
                    enemy.ode.slowLinearVel(CentHead.SLOW_VELOCITY_RATIO_CONST * state.slowVelocityRatio * (1 + (state.turnCnt * 0.1f)));
                    break;
                case CentHeadCentType.CHASE:
                    enemy.ode.slowLinearVel(CentHead.SLOW_VELOCITY_RATIO_CONST * state.slowVelocityRatio * 0.25f);
                    break;
                case CentHeadCentType.ROLL:
                    enemy.ode.slowLinearVel(CentHead.SLOW_VELOCITY_RATIO_CONST * state.slowVelocityRatio * 5);
                    break;
            }
        }
        else
        {
            if ((state.topBullet) != null)
                state.topBullet.activated = false;
            _ = state.linePoint.enableSpectrumColor(false);
        }

        enemy.ode.slowAngularVel(CentHead.SLOW_ANGULAR_RATIO);
        if (!(state.isHead))
            return true;
        if (field.checkInField_1_Vector3(state.pos))
            enemy.ode.slowLinearVel(CentHead.SLOW_VELOCITY_RATIO_CONST * state.slowVelocityRatio);
        if (state.turnCnt > 0)
            state.turnCnt--;
        // TODO(tcs): this is no TinyC#: DefaultExpression
        float ad = default(float);
        float angularForce = ANGULAR_FORCE_BASE;
        switch (state.type)
        {
            case CentHeadCentType.TO_AND_FROM:
                int ti = -1;
                if (state.pos.x > field.size().x * 0.5f)
                    ti = 3;
                else if (state.pos.x < -field.size().x * 0.5f)
                    ti = 1;
                if (ti >= 0 && TURN_TRG_DEG[ti][state.trgDeg] >= 0)
                {
                    state.trgDeg = TURN_TRG_DEG[ti][state.trgDeg];
                    if (state.turnCnt <= 0)
                        state.turnCnt = 60;
                }
                else
                {
                    if (state.pos.y < -field.size().y * 0.5f)
                        ti = 2;
                    else if (state.pos.y > field.size().y * 0.5f)
                        ti = 0;
                    if (ti >= 0 && TURN_TRG_DEG[ti][state.trgDeg] >= 0)
                    {
                        state.trgDeg = TURN_TRG_DEG[ti][state.trgDeg];
                        if (state.turnCnt <= 0)
                            state.turnCnt = 60;
                    }
                }

                ad = state.trgDeg * Math.PI / 4;
                break;
            case CentHeadCentType.CHASE:
                ad = GameMath.atan2(-ship.pos().x + state.pos.x, ship.pos().y - state.pos.y);
                break;
            case CentHeadCentType.ROLL:
                if ((state.nextJointedEnemy) != null)
                {
                    Enemy e_0 = state.nextJointedEnemy;
                    // TODO(tcs): this is no TinyC#: DefaultExpression
                    EnemyState s_0 = default(EnemyState);
                    while (true)
                    {
                        s_0 = e_0.getState_0();
                        if (!((s_0.nextJointedEnemy) != null) || !(s_0.nextJointedEnemy.exists))
                            break;
                        e_0 = s_0.nextJointedEnemy;
                    }

                    ad = GameMath.atan2(-s_0.pos.x + state.pos.x, s_0.pos.y - state.pos.y);
                }
                else
                {
                    ad = state.deg + Math.PI / 5;
                }

                float sd = GameMath.atan2(-ship.pos().x + state.pos.x, ship.pos().y - state.pos.y);
                float sf = FORWARD_FORCE_BASE * state.forwardForceScale * 0.16f;
                enemy.ode.addForce(-GameMath.sin(sd) * sf, GameMath.cos(sd) * sf);
                break;
        }

        ad = GameMath.normalizeDeg(ad);
        ad -= state.deg;
        ad = GameMath.normalizeDeg(ad);
        float f = ad;
        if (f > 1)
            f = 1;
        else if (f < -1)
            f = -1;
        enemy.ode.addRelForceAtRelPos(0, state.sizeScale.x * SIZE / 2, 0, angularForce * f, 0, 0);
        Enemy e_1 = enemy;
        while (true)
        {
            EnemyState s_1 = e_1.getState_0();
            e_1 = s_1.nextJointedEnemy;
            if (!((e_1) != null) || !(e_1.exists))
                break;
            s_1.trgDeg = state.trgDeg;
            s_1.moveFlag = state.moveFlag;
        }

        enemy.ode.addForce(0, 0, -Field.GRAVITY * state.massScale);
        return true;
    }

    public void remove_1(Enemy enemy)
    {
        Enemy e = enemy;
        while (true)
        {
            EnemyState s = e.getState_0();
            e = s.nextJointedEnemy;
            if (!((e) != null) || !(e.exists))
                break;
            e.remove_0();
        }
    }

    public void destroyed_2(Enemy enemy, EnemyState state)
    {
        if (state.isHead)
        {
            Enemy e = enemy;
            int idx = 0;
            while (true)
            {
                EnemyState s = e.getState_0();
                e = s.nextJointedEnemy;
                if (!((e) != null) || !(e.exists))
                    break;
                e.removeAsTail(idx);
                idx++;
            }

            addConnectedParticlesHead(enemy, state);
            enemy.addScore_2((baseSize + 1) * 50 + bodyLength * 10);
        }
    }

    public void addConnectedParticlesHead(Enemy enemy, EnemyState state)
    {
        float d = GameMath.atan2(state.pos.x, -state.pos.y);
        for (int i = 0; i < 6; i++)
            enemy.addConnectedParticles_3_Single_Single_Boolean(d + EnemySpecBase.rand.nextSignedFloat(Math.PI / 4), 6.0f, false);
    }

    public void addConnectedParticlesBody(Enemy enemy, EnemyState state)
    {
        enemy.addConnectedParticles_3_Single_Single_Boolean(state.deg + Math.PI / 2, 1.5f * state.sizeScale.x);
        enemy.addConnectedParticles_3_Single_Single_Boolean(state.deg - Math.PI / 2, 1.5f * state.sizeScale.x);
    }

    public void drawSubShape(List<float> model, List<float> tint, Blend? blend, string key, EnemyState state)
    {
        if (state.isHead)
        {
            List<float> parent1 = model;
            model = Transform.Translate(model, state.pos.x, state.pos.y, state.pos.z);
            model = Transform.Multiply(model, state.rot);
            model = Transform.Scale(model, state.sizeScale.x, state.sizeScale.y, state.sizeScale.z);
            subShape.draw(model, tint, blend, $"{key}-draw-1");
            model = parent1;
        }
    }

    // TODO(tcs): give bodySpec a value
    public EnemySpec bodySpec;
    // TODO(tcs): give sizeScale a value
    public Vector3 sizeScale;
    public float massScale = 0;
    public float forwardForceScale = 0;
    public float slowVelocityRatio = 0;
    // TODO(tcs): give headBarrage a value
    public CentBarrage headBarrage;
    // TODO(tcs): give bodyBarrage a value
    public CentBarrage bodyBarrage;
    public static CentHead Make(Field field, Ship ship, BulletPool bullets, World world, int centType)
    {
        var itsShape = new ShapeGroup { };
        itsShape.addShape(Square.Make(world, MASS, 0, 0, SIZE * WIDTH, SIZE));
        return new CentHead
        {
            centType = centType,
            field = field,
            ship = ship,
            bullets = bullets,
            world = world,
            shape = itsShape,
            subShape = new EyeShape { },
        };
    }

    public void initState(Enemy enemy, EnemyState state)
    {
        state.type = centType;
        EnemySpecBase.initState(shape, world, enemy, state);
        setHeadBarrage(state);
        if (state.pos.x < 0)
        {
            if (state.pos.y < 0)
                state.trgDeg = 7;
            else
                state.trgDeg = 5;
        }
        else
        {
            if (state.pos.y < 0)
                state.trgDeg = 1;
            else
                state.trgDeg = 3;
        }

        state.turnCnt = 0;
        state.moveFlag = 0;
        state.forwardForceScale = forwardForceScale;
        state.slowVelocityRatio = slowVelocityRatio;
        state.isHead = true;
        state.linePoint.setSpectrumParams(_colorR, _colorG, _colorB, 1.0f);
    }

    public void setHeadBarrage(EnemyState state)
    {
        if ((state.topBullet) != null)
        {
            state.topBullet.removeForced();
            state.topBullet = null;
        }

        if ((headBarrage) != null)
            headBarrage.set_4_BulletPool_Ship_EnemyState_Single(bullets, ship, state);
    }

    public Enemy setJointedEnemies_5(EnemyPool enemies, float x, float y, float z, float deg)
    {
        if (bodyLength <= 0)
            return null;
        List<Enemy> je = enemies.getMultipleInstances(bodyLength);
        if (!((je) != null))
            return null;
        bool app = true;
        bool isFirst = true;
        float ex = x;
        float ey = y;
        foreach (var e in je)
        {
            if (isFirst)
            {
                app = e.set_8_EnemySpec_Single_Single_Single_Single_Vector3_Single_Int32(this, ex, ey, z, deg, sizeScale, massScale, 1) && app;
                isFirst = false;
            }
            else
            {
                app = e.set_8_EnemySpec_Single_Single_Single_Single_Vector3_Single_Int32(bodySpec, ex, ey, z, deg, sizeScale, massScale, 1) && app;
            }

            ex += GameMath.sin(deg) * sizeScale.x * SIZE * 1.1f;
            ey += -GameMath.cos(deg) * sizeScale.x * SIZE * 1.1f;
        }

        if (!(app))
        {
            foreach (var e in je)
                e.remove_0();
            return null;
        }

        for (int i_0 = 0; i_0 < je.Count - 1; i_0++)
        {
            OdeHandle jid = McdPhysics.Hinge(World.world);
            McdPhysics.HingeLimit(jid, 0, -1);
            McdPhysics.HingeLimit(jid, 1, 1);
            McdPhysics.JointAttach(jid, je[i_0].ode.bodyId(), je[i_0 + 1].ode.bodyId());
            McdPhysics.HingeAnchor(jid, (je[i_0].pos().x + je[i_0 + 1].pos().x) / 2, (je[i_0].pos().y + je[i_0 + 1].pos().y) / 2, (je[i_0].pos().z + je[i_0 + 1].pos().z) / 2);
            McdPhysics.HingeAxis(jid, 0, 0, 1);
            List<OdeHandle> joints = null;
            joints = McdArrays.Append(joints, jid);
            je[i_0].setJoints(joints);
        }

        for (int i_1 = 0; i_1 < je.Count; i_1++)
        {
            Enemy pe = null;
            Enemy ne = null;
            if (i_1 > 0)
                pe = je[i_1 - 1];
            if (i_1 < je.Count - 1)
                ne = je[i_1 + 1];
            je[i_1].setJointedEnemiesPrevNext(pe, ne);
            je[i_1].setJointedEnemies_1(je);
        }

        for (int i_2 = 1; i_2 < je.Count; i_2++)
        {
            EnemyState s = je[i_2].getState_0();
            if ((bodyBarrage) != null)
                bodyBarrage.set_4_BulletPool_Ship_EnemyState_Single(bullets, ship, s, (float)i_2 / je.Count / 2);
            s.forwardForceScale = forwardForceScale;
        }

        return je[0];
    }

    public void collide_3(Enemy enemy, EnemyState state, OdeActor actor)
    {
    }

    public void recordLinePoints_2(EnemyState state, LinePoint lp)
    {
        EnemySpecBase.recordLinePoints_2(shape, state, lp);
    }

    public void drawShadow_1(List<float> model, List<float> tint, Blend? blend, string key, LinePoint lp)
    {
        shape.drawShadow_1(model, tint, blend, $"{key}-drawShadow_1-1", lp);
    }

    public bool rotate2d()
    {
        return _rotate2d;
    }

    public bool collideBullet()
    {
        return _collideBullet;
    }

    public float colorR()
    {
        return _colorR;
    }

    public float colorG()
    {
        return _colorG;
    }

    public float colorB()
    {
        return _colorB;
    }
}

class CentBody : EnemySpec, ConnectedParticlesBodyAddable
{
    public static readonly List<List<int>> TURN_TRG_DEG = [
        [
            5,
            4,
            3,
            -1,
            -1,
            -1,
            3,
            4
        ],
        [
            5,
            6,
            7,
            6,
            5,
            -1,
            -1,
            -1
        ],
        [
            -1,
            -1,
            7,
            0,
            1,
            0,
            7,
            -1
        ],
        [
            1,
            -1,
            -1,
            -1,
            1,
            2,
            3,
            2
        ]
    ];
    public const float SIZE = 1.0f;
    public const float WIDTH = 0.25f;
    public const float MASS = 1.0f;
    public const float FORWARD_FORCE_BASE = 5;
    public const float ANGULAR_FORCE_BASE = 10;
    public const float SLOW_VELOCITY_RATIO = 0.01f;
    public const float SLOW_ANGULAR_RATIO = 0.1f;
    public required CentHead headSpec;
    public int bodyLength = 0;
    public int baseSize = 0;
    public required int centType;
    public required float centColorR;
    public required float centColorG;
    public required float centColorB;
    public required Field field;
    public required Ship ship;
    public required BulletPool bullets;
    public required World world;
    public required ShapeGroup shape;
    public Drawable subShape = null;
    public bool _rotate2d = true;
    public bool _collideBullet = false;
    public float _colorR = 0;
    public float _colorG = 0;
    public float _colorB = 0;
    public bool move_2(Enemy enemy, EnemyState state)
    {
        if (field.checkInField_1_Vector3(state.pos))
        {
            if (state.isHead)
                enemy.ode.addRelForce(0, FORWARD_FORCE_BASE * state.forwardForceScale);
            if ((state.topBullet) != null)
                state.topBullet.activated = true;
            _ = state.linePoint.enableSpectrumColor(true);
            switch (state.type)
            {
                case CentBodyCentType.TO_AND_FROM:
                    enemy.ode.slowLinearVel(CentHead.SLOW_VELOCITY_RATIO_CONST * state.slowVelocityRatio * (1 + (state.turnCnt * 0.1f)));
                    break;
                case CentBodyCentType.CHASE:
                    enemy.ode.slowLinearVel(CentHead.SLOW_VELOCITY_RATIO_CONST * state.slowVelocityRatio * 0.25f);
                    break;
                case CentBodyCentType.ROLL:
                    enemy.ode.slowLinearVel(CentHead.SLOW_VELOCITY_RATIO_CONST * state.slowVelocityRatio * 5);
                    break;
            }
        }
        else
        {
            if ((state.topBullet) != null)
                state.topBullet.activated = false;
            _ = state.linePoint.enableSpectrumColor(false);
        }

        enemy.ode.slowAngularVel(CentHead.SLOW_ANGULAR_RATIO);
        if (!(state.isHead))
            return true;
        if (field.checkInField_1_Vector3(state.pos))
            enemy.ode.slowLinearVel(CentHead.SLOW_VELOCITY_RATIO_CONST * state.slowVelocityRatio);
        if (state.turnCnt > 0)
            state.turnCnt--;
        // TODO(tcs): this is no TinyC#: DefaultExpression
        float ad = default(float);
        float angularForce = ANGULAR_FORCE_BASE;
        switch (state.type)
        {
            case CentBodyCentType.TO_AND_FROM:
                int ti = -1;
                if (state.pos.x > field.size().x * 0.5f)
                    ti = 3;
                else if (state.pos.x < -field.size().x * 0.5f)
                    ti = 1;
                if (ti >= 0 && TURN_TRG_DEG[ti][state.trgDeg] >= 0)
                {
                    state.trgDeg = TURN_TRG_DEG[ti][state.trgDeg];
                    if (state.turnCnt <= 0)
                        state.turnCnt = 60;
                }
                else
                {
                    if (state.pos.y < -field.size().y * 0.5f)
                        ti = 2;
                    else if (state.pos.y > field.size().y * 0.5f)
                        ti = 0;
                    if (ti >= 0 && TURN_TRG_DEG[ti][state.trgDeg] >= 0)
                    {
                        state.trgDeg = TURN_TRG_DEG[ti][state.trgDeg];
                        if (state.turnCnt <= 0)
                            state.turnCnt = 60;
                    }
                }

                ad = state.trgDeg * Math.PI / 4;
                break;
            case CentBodyCentType.CHASE:
                ad = GameMath.atan2(-ship.pos().x + state.pos.x, ship.pos().y - state.pos.y);
                break;
            case CentBodyCentType.ROLL:
                if ((state.nextJointedEnemy) != null)
                {
                    Enemy e_0 = state.nextJointedEnemy;
                    // TODO(tcs): this is no TinyC#: DefaultExpression
                    EnemyState s_0 = default(EnemyState);
                    while (true)
                    {
                        s_0 = e_0.getState_0();
                        if (!((s_0.nextJointedEnemy) != null) || !(s_0.nextJointedEnemy.exists))
                            break;
                        e_0 = s_0.nextJointedEnemy;
                    }

                    ad = GameMath.atan2(-s_0.pos.x + state.pos.x, s_0.pos.y - state.pos.y);
                }
                else
                {
                    ad = state.deg + Math.PI / 5;
                }

                float sd = GameMath.atan2(-ship.pos().x + state.pos.x, ship.pos().y - state.pos.y);
                float sf = FORWARD_FORCE_BASE * state.forwardForceScale * 0.16f;
                enemy.ode.addForce(-GameMath.sin(sd) * sf, GameMath.cos(sd) * sf);
                break;
        }

        ad = GameMath.normalizeDeg(ad);
        ad -= state.deg;
        ad = GameMath.normalizeDeg(ad);
        float f = ad;
        if (f > 1)
            f = 1;
        else if (f < -1)
            f = -1;
        enemy.ode.addRelForceAtRelPos(0, state.sizeScale.x * SIZE / 2, 0, angularForce * f, 0, 0);
        Enemy e_1 = enemy;
        while (true)
        {
            EnemyState s_1 = e_1.getState_0();
            e_1 = s_1.nextJointedEnemy;
            if (!((e_1) != null) || !(e_1.exists))
                break;
            s_1.trgDeg = state.trgDeg;
            s_1.moveFlag = state.moveFlag;
        }

        enemy.ode.addForce(0, 0, -Field.GRAVITY * state.massScale);
        return true;
    }

    public void remove_1(Enemy enemy)
    {
        Enemy e = enemy;
        while (true)
        {
            EnemyState s = e.getState_0();
            e = s.nextJointedEnemy;
            if (!((e) != null) || !(e.exists))
                break;
            e.remove_0();
        }
    }

    public void destroyed_2(Enemy enemy, EnemyState state)
    {
        if (state.isHead)
        {
            Enemy e = enemy;
            int idx = 0;
            while (true)
            {
                EnemyState s = e.getState_0();
                e = s.nextJointedEnemy;
                if (!((e) != null) || !(e.exists))
                    break;
                e.removeAsTail(idx);
                idx++;
            }

            addConnectedParticlesHead(enemy, state);
            enemy.addScore_2((baseSize + 1) * 50 + bodyLength * 10);
        }
    }

    public void addConnectedParticlesHead(Enemy enemy, EnemyState state)
    {
        float d = GameMath.atan2(state.pos.x, -state.pos.y);
        for (int i = 0; i < 6; i++)
            enemy.addConnectedParticles_3_Single_Single_Boolean(d + EnemySpecBase.rand.nextSignedFloat(Math.PI / 4), 6.0f, false);
    }

    public void addConnectedParticlesBody(Enemy enemy, EnemyState state)
    {
        enemy.addConnectedParticles_3_Single_Single_Boolean(state.deg + Math.PI / 2, 1.5f * state.sizeScale.x);
        enemy.addConnectedParticles_3_Single_Single_Boolean(state.deg - Math.PI / 2, 1.5f * state.sizeScale.x);
    }

    public void drawSubShape(List<float> model, List<float> tint, Blend? blend, string key, EnemyState state)
    {
        if (state.isHead)
        {
            List<float> parent1 = model;
            model = Transform.Translate(model, state.pos.x, state.pos.y, state.pos.z);
            model = Transform.Multiply(model, state.rot);
            model = Transform.Scale(model, state.sizeScale.x, state.sizeScale.y, state.sizeScale.z);
            subShape.draw(model, tint, blend, $"{key}-draw-1");
            model = parent1;
        }
    }

    public static CentBody Make(Field field, Ship ship, BulletPool bullets, World world, CentHead headSpec, int centType, float centColorR, float centColorG, float centColorB)
    {
        var itsShape = new ShapeGroup { };
        itsShape.addShape(Square.Make(world, MASS, 0, 0, SIZE / 4, SIZE));
        return new CentBody
        {
            centType = centType,
            centColorR = centColorR,
            centColorG = centColorG,
            centColorB = centColorB,
            field = field,
            ship = ship,
            bullets = bullets,
            world = world,
            headSpec = headSpec,
            shape = itsShape,
            subShape = new EyeShape { },
        };
    }

    public void initState(Enemy enemy, EnemyState state)
    {
        state.type = centType;
        EnemySpecBase.initState(shape, world, enemy, state);
        state.trgDeg = 0;
        state.turnCnt = 0;
        state.moveFlag = 0;
        state.isHead = false;
        state.destroyable = state.isHead;
        _colorR = centColorR;
        _colorG = centColorG;
        _colorB = centColorB;
        state.linePoint.setSpectrumParams(_colorR, _colorG, _colorB, 1.0f);
    }

    public void collide_3(Enemy enemy, EnemyState state, OdeActor actor)
    {
    }

    public void recordLinePoints_2(EnemyState state, LinePoint lp)
    {
        EnemySpecBase.recordLinePoints_2(shape, state, lp);
    }

    public void drawShadow_1(List<float> model, List<float> tint, Blend? blend, string key, LinePoint lp)
    {
        shape.drawShadow_1(model, tint, blend, $"{key}-drawShadow_1-1", lp);
    }

    public bool rotate2d()
    {
        return _rotate2d;
    }

    public bool collideBullet()
    {
        return _collideBullet;
    }

    public float colorR()
    {
        return _colorR;
    }

    public float colorG()
    {
        return _colorG;
    }

    public float colorB()
    {
        return _colorB;
    }
}

interface ConnectedParticlesBodyAddable
{
    void addConnectedParticlesBody(Enemy enemy, EnemyState state);
}

class Block : EnemySpec
{
    public const float SLOW_VELOCITY_RATIO = 0.022f;
    public const float SLOW_ANGULAR_RATIO = 0.022f;
    public required Field field;
    public required Ship ship;
    public required BulletPool bullets;
    public required World world;
    public required ShapeGroup shape;
    public Drawable subShape = null;
    public bool _rotate2d = true;
    public bool _collideBullet = false;
    public float _colorR = 0;
    public float _colorG = 0;
    public float _colorB = 0;
    public static Block Make(Field field, Ship ship, BulletPool bullets, World world)
    {
        var itsShape = new ShapeGroup { };
        itsShape.addShape(Box.Make(world, 1, 0, 0, 0, 1, 1, 1));
        return new Block
        {
            field = field,
            ship = ship,
            bullets = bullets,
            world = world,
            shape = itsShape,
            _rotate2d = false,
            _collideBullet = true,
        };
    }

    public void initState(Enemy enemy, EnemyState state)
    {
        EnemySpecBase.initState(shape, world, enemy, state);
        _colorR = 0;
        _colorG = 0;
        _colorB = 1;
        state.linePoint.setSpectrumParams(_colorR, _colorG, _colorB, 0.7f);
        state.type = -1;
    }

    public bool move_2(Enemy enemy, EnemyState state)
    {
        if (field.checkInField_1_Vector3(state.pos))
        {
            enemy.ode.slowLinearVel(SLOW_VELOCITY_RATIO * state.massScale);
            _ = state.linePoint.enableSpectrumColor(true);
        }
        else
        {
            _ = state.linePoint.enableSpectrumColor(false);
        }

        enemy.ode.slowAngularVel(SLOW_ANGULAR_RATIO);
        enemy.ode.addForce(0, 0, -Field.GRAVITY * 0.25f * state.massScale);
        return true;
    }

    public void destroyed_2(Enemy enemy, EnemyState state)
    {
        float d = GameMath.atan2(state.pos.x, -state.pos.y);
        for (int i = 0; i < 5; i++)
            enemy.addConnectedParticles_3_Single_Single_Boolean(d + EnemySpecBase.rand.nextSignedFloat(Math.PI / 4), 4.0f * state.sizeScale.x);
        enemy.addScore_2(100, 0.3f);
    }

    public void collide_3(Enemy enemy, EnemyState state, OdeActor actor)
    {
    }

    public void recordLinePoints_2(EnemyState state, LinePoint lp)
    {
        EnemySpecBase.recordLinePoints_2(shape, state, lp);
    }

    public void drawShadow_1(List<float> model, List<float> tint, Blend? blend, string key, LinePoint lp)
    {
        shape.drawShadow_1(model, tint, blend, $"{key}-drawShadow_1-1", lp);
    }

    public bool rotate2d()
    {
        return _rotate2d;
    }

    public bool collideBullet()
    {
        return _collideBullet;
    }

    public float colorR()
    {
        return _colorR;
    }

    public float colorG()
    {
        return _colorG;
    }

    public float colorB()
    {
        return _colorB;
    }

    public void drawSubShape(List<float> model, List<float> tint, Blend? blend, string key, EnemyState state)
    {
    }
}

static class CentBarrageBasicBarrageType
{
    public const int AIM = 0;
    public const int FRONT = 1;
    public const int PLUMB = 2;
    public const int SIDE = 3;
    public const int ONE_SIDE = 4;
    public const int AIM_IN_ORDER = 5;
}

static class CentHeadCentType
{
    public const int TO_AND_FROM = 0;
    public const int CHASE = 1;
    public const int ROLL = 2;
}

static class CentBodyCentType
{
    public const int TO_AND_FROM = 0;
    public const int CHASE = 1;
    public const int ROLL = 2;
}
