// Copyright 2008 Kenta Cho. Some rights reserved.

static class Engine
{
    public const float Damping = 0.99f;
    public const float DeltaTime = 0.01f;
}

class CircleParticle
{
    public Vector3 Pos = Vector3.Zero;
    public Vector3 PrevPos = Vector3.Zero;
    public float Elasticity = 0.75f;
    public float Friction = 0.01f;
    public bool IsFixed = false;
    public Quaternion Rotation = Quaternion.Identity;
    public Quaternion AngleRate = Quaternion.Identity;
    public float Radius = 1.0f;
    float storedInvMass = 1.0f;
    Vector3 forces = Vector3.Zero;

    public void Set(Vector3 p)
    {
        PrevPos = p;
        Pos = p;
        forces = Vector3.Zero;
    }

    public void Update()
    {
        if (IsFixed)
            return;
        if (SimulationTime.Step != 1)
        {
            float step = SimulationTime.Step;
            float decay = SimulationTime.Decay(Engine.Damping);
            float sum = (1 - decay) / (1 - Engine.Damping);
            Vector3 velocity = Velocity();
            Vector3 acceleration = forces * Engine.DeltaTime;
            Pos += velocity * (Engine.Damping * sum) + acceleration * (Engine.Damping / (1 - Engine.Damping) * (step - Engine.Damping * sum));
            SetVelocity(velocity * decay + acceleration * (Engine.Damping * sum));
            forces = Vector3.Zero;
            Rotation *= MmTime.Rotation(AngleRate);
            AngleRate = Quaternion.Lerp(AngleRate, Quaternion.Identity, SimulationTime.Blend(0.01f));
            return;
        }
        Vector3 temp = Pos;
        forces *= Engine.DeltaTime;
        Vector3 nv = Velocity() + forces;
        nv *= Engine.Damping;
        Pos += nv;
        PrevPos = temp;
        forces = Vector3.Zero;
        Rotation *= AngleRate;
        AngleRate = Quaternion.Lerp(AngleRate, Quaternion.Identity, 0.01f);
    }

    public void AddForce(Vector3 f)
    {
        forces += f * storedInvMass;
    }

    public void AddMasslessForce(Vector3 f)
    {
        forces += f;
    }

    public void CheckCollision(CircleParticle state)
    {
        float bd = Radius + state.Radius;
        if (Math.Abs(Pos.X - state.Pos.X) > bd || Math.Abs(Pos.Y - state.Pos.Y) > bd || Math.Abs(Pos.Z - state.Pos.Z) > bd)
            return;
        Vector3 collisionNormal = Pos - state.Pos;
        float mag = collisionNormal.Length();
        float collisionDepth = (Radius + state.Radius) - mag;
        if (collisionDepth > 0)
        {
            collisionNormal /= mag;
            Resolve(state, collisionNormal, collisionDepth);
        }
    }

    void Resolve(CircleParticle state, Vector3 normal, float depth)
    {
        if (!IsFixed)
            ResolveAngleRate(state.Velocity(), normal);
        if (!state.IsFixed)
            state.ResolveAngleRate(Velocity(), -normal);
        if (IsFixed && state.IsFixed)
            return;
        Vector3 mtd = normal * depth;
        float te = Elasticity + state.Elasticity;
        float sumInvMass = InvMass() + state.InvMass();
        float tf = Clamp(1 - (Friction + state.Friction), 0, 1);
        Collision ca = GetComponents(normal);
        Collision cb = state.GetComponents(normal);
        Vector3 vnA = (cb.Vn * ((te + 1) * InvMass())) + (ca.Vn * (state.InvMass() - te * InvMass()));
        vnA /= sumInvMass;
        Vector3 vnB = (ca.Vn * ((te + 1) * state.InvMass())) + (cb.Vn * (InvMass() - te * state.InvMass()));
        vnB /= sumInvMass;
        Vector3 mtdA = mtd * (InvMass() / sumInvMass);
        Vector3 mtdB = mtd * (-state.InvMass() / sumInvMass);
        vnA += ca.Vt * tf;
        vnB += cb.Vt * tf;
        if (!IsFixed)
            ResolveCollision(mtdA, vnA);
        if (!state.IsFixed)
            state.ResolveCollision(mtdB, vnB);
    }

    public void ResolveAngleRate(Vector3 vel, Vector3 normal)
    {
        AngleRate = Quaternion.Lerp(AngleRate, Quaternion.CreateFromAxisAngle(vel, Vector3.Dot(vel, normal)), 0.5f);
    }

    float Clamp(float input, float min, float max)
    {
        if (input > max)
            return max;
        if (input < min)
            return min;
        return input;
    }

    Collision GetComponents(Vector3 collisionNormal)
    {
        Vector3 vel = Velocity();
        float vdotn = Vector3.Dot(collisionNormal, vel);
        Vector3 vn = collisionNormal * vdotn;
        return new Collision(vn, vel - vn);
    }

    void ResolveCollision(Vector3 mtd, Vector3 vel)
    {
        Pos += mtd;
        SetVelocity(vel);
    }

    public Vector3 Velocity()
    {
        return Pos - PrevPos;
    }

    public void SetVelocity(Vector3 value)
    {
        PrevPos = Pos - value;
    }

    public void SetMass(float value)
    {
        storedInvMass = 1 / value;
    }

    public float InvMass()
    {
        return (IsFixed) ? 0 : storedInvMass;
    }
}

// 衝突の向きの速さ Vn と、それに直角な速さ Vt
record struct Collision(Vector3 Vn, Vector3 Vt);

static class SpringConstraint
{
    // 2 つの点を restLength の間に近づけた位置を返す。
    public static (Vector3 P1, Vector3 P2) Resolve(Vector3 p1, Vector3 p2, float invMass1, float invMass2, float stiffness, float restLength)
    {
        float deltaLength = Vector3.Distance(p1, p2);
        float diff = (deltaLength - restLength) / (deltaLength * (invMass1 + invMass2) + 0.0001f);
        Vector3 dmds = (p1 - p2) * (diff * SimulationTime.Blend(stiffness));
        return (p1 - (dmds * invMass1), p2 + dmds * invMass2);
    }
}
