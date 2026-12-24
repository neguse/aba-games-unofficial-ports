// Copyright 2009 Kenta Cho. Some rights reserved.

class TurretPool
{
    // TODO(tcs): give pool a value
    ActorPool<Turret> pool;
    // TODO(tcs): give Actors a value
    public List<Turret> Actors;
    const float LaserBaseLength = 7.0f;
    // TODO(tcs): give frame a value
    GtgFrame frame;
    // TODO(tcs): give field a value
    Field field;
    // TODO(tcs): give lasers a value
    LaserPool lasers;
    // TODO(tcs): give pillars a value
    PillarPool pillars;
    // TODO(tcs): give player a value
    Player player;
    // TODO(tcs): give particles a value
    ParticlePool particles;
    // TODO(tcs): give sound a value
    Sound sound;
    // TODO(tcs): give enemies a value
    MiddleEnemyPool enemies;
    public static TurretPool Make(int n, GtgFrame frame, Field field, LaserPool lasers, PillarPool pillars, Player player, ParticlePool particles, Sound sound)
    {
        var turretPool = new TurretPool { };
        // TODO(tcs): a lambda is one expression: a loop, or data that is given back
        turretPool.pool = ActorPool<Turret>.Make(n, () => new Turret { }, a => turretPool.UpdateT(a), a => { }, i => turretPool.Remove(i));
        turretPool.Actors = turretPool.pool.Actors;
        turretPool.frame = frame;
        turretPool.field = field;
        turretPool.lasers = lasers;
        turretPool.pillars = pillars;
        turretPool.player = player;
        turretPool.particles = particles;
        turretPool.sound = sound;
        return turretPool;
    }

    public void SetParams(MiddleEnemyPool enemies)
    {
        this.enemies = enemies;
    }

    public void Clear()
    {
        // TODO(tcs): a lambda is one expression: a loop, or data that is given back
        pool.ForEach((Turret a) =>
        {
            if (a.Cue != null)
                a.Cue.Stop(AudioStopOptions.Immediate);
        });
        pool.Clear();
    }

    public int Add(Vector3 pos, Vector3 vel, bool hasLaser)
    {
        Turret a = new Turret { };
        a.Pos = (pos).Copy();
        a.TargetVel = (vel).Copy();
        a.Vel = (vel * 14).Copy();
        if (hasLaser)
        {
            a.HasLaser = true;
            a.LaserLength = 0;
            a.LaserSpeed = 5.0f;
        }

        return pool.AddT(a);
    }

    public bool UpdateT(Turret a)
    {
        float pl = a.Pos.Length();
        bool isInTube = (pl < Tube.Radius * 1.2f);
        if (isInTube)
        {
            a.IsInTube = true;
            a.Vel += (a.TargetVel - a.Vel) * SimulationTime.Blend(0.2f);
        }
        else
        {
            if (a.IsInTube)
                return false;
        }

        if (a.SourcePos.Z > Field.FireBoundaryDepth * 2)
            return false;
        a.Pos += (a.Vel * Stage.GameSpeedSqrt) * SimulationTime.Step;
        if (!a.HasLaser)
            return true;
        if (a.Cue == null)
        {
            a.Cue = sound.GetCue("Laser");
            a.Listener = new AudioListener { };
            a.Emitter = new AudioEmitter { };
            a.Cue.Apply3D(a.Listener, a.Emitter);
            a.Listener.Position = (sound.ListenerPos).Copy();
            a.Cue.Play();
        }

        a.LaserLength += (a.LaserSpeed * Stage.GameSpeed) * SimulationTime.Step;
        Vector3 v = (a.Pos - a.SourcePos).Copy();
        v.Normalize();
        Vector3 p = (a.SourcePos).Copy();
        float l = a.LaserLength % LaserBaseLength;
        p += v * l;
        v *= LaserBaseLength;
        int i = GameMath.integer(a.LaserLength);
        while (true)
        {
            if (p.X * p.X + p.Y * p.Y > Tube.Radius * Tube.Radius || pillars.CheckHit((p).Copy()))
            {
                a.LaserLength = l;
                if (SimulationTime.Emit) particles.AddintVector3Vector3floatfloatfloatfloatfloatfloat(4, (p).Copy(), (v).Copy(), 0.2f, 15, 0.2f, 1, 0.4f, 0.8f);
                a.Emitter.Position = (p).Copy();
                break;
            }

            if (p.Z > -10 && Vector3.Distance((p).Copy(), (player.Pos).Copy()) < 5.0f)
            {
                player.Destroy();
            }

            lasers.AddVector3Vector3float((p).Copy(), (v).Copy(), LaserBaseLength * 0.8f);
            if (SimulationTime.Emit && i % 12 == 0)
                particles.AddintVector3Vector3floatfloatfloatfloatfloatfloat(1, (p).Copy(), (v).Copy(), 0.1f, 7, 0.2f, 1, 0.4f, 0.8f);
            p += v;
            i++;
            if (l > a.LaserLength || p.Z > Field.FrontDepth)
            {
                a.Emitter.Position = (p).Copy();
                break;
            }
            l += LaserBaseLength;
        }

        a.Listener.Position = (sound.ListenerPos).Copy();
        a.Cue.Apply3D(a.Listener, a.Emitter);
        return true;
    }

    public void Remove(int i)
    {
        if (Actors[(i)].HasLaser)
        {
            Actors[(i)].Cue.Stop(AudioStopOptions.Immediate);
            Actors[(i)].Cue = null;
        }

        enemies.OnTurretRemovedint(i);
        pool.Remove(i);
    }

    public void Update()
    {
        pool.Update();
    }
}

class Turret : ActorCopy<Turret>
{
    public Vector3 Pos = new Vector3 { };
    public Vector3 TargetVel = new Vector3 { };
    public Vector3 Vel = new Vector3 { };
    public bool IsInTube = false;
    public bool HasLaser = false;
    public float LaserLength = 0;
    public float LaserSpeed = 0;
    public Vector3 SourcePos = new Vector3 { };
    // TODO(tcs): give Cue a value
    public Cue Cue;
    // TODO(tcs): give Listener a value
    public AudioListener Listener;
    // TODO(tcs): give Emitter a value
    public AudioEmitter Emitter;
    public Turret Copy()
    {
        return new Turret
        {
            Pos = Pos.Copy(),
            TargetVel = TargetVel.Copy(),
            Vel = Vel.Copy(),
            IsInTube = IsInTube,
            HasLaser = HasLaser,
            LaserLength = LaserLength,
            LaserSpeed = LaserSpeed,
            SourcePos = SourcePos.Copy(),
            Cue = Cue,
            Listener = Listener,
            Emitter = Emitter
        };
    }

    public Turret CopyActor()
    {
        return Copy();
    }
}
