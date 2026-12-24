// Copyright 2009 Kenta Cho. Some rights reserved.

class HomingLaserPool
{
    // TODO(tcs): give pool a value
    ActorPool<HomingLaser> pool;
    // TODO(tcs): give Actors a value
    public List<HomingLaser> Actors;
    // TODO(tcs): give frame a value
    GtgFrame frame;
    // TODO(tcs): give field a value
    Field field;
    // TODO(tcs): give lasers a value
    LaserPool lasers;
    // TODO(tcs): give player a value
    Player player;
    // TODO(tcs): give pillars a value
    PillarPool pillars;
    // TODO(tcs): give particles a value
    ParticlePool particles;
    // TODO(tcs): give sound a value
    Sound sound;
    public static HomingLaserPool Make(int n, GtgFrame frame, Field field, LaserPool lasers, Player player, PillarPool pillars, ParticlePool particles, Sound sound)
    {
        var homingLaserPool = new HomingLaserPool { };
        // TODO(tcs): a lambda is one expression: a loop, or data that is given back
        homingLaserPool.pool = ActorPool<HomingLaser>.Make(n, () => new HomingLaser { }, a => homingLaserPool.UpdateT(a), a => { }, i => homingLaserPool.Remove(i));
        homingLaserPool.Actors = homingLaserPool.pool.Actors;
        homingLaserPool.frame = frame;
        homingLaserPool.field = field;
        homingLaserPool.lasers = lasers;
        homingLaserPool.player = player;
        homingLaserPool.pillars = pillars;
        homingLaserPool.particles = particles;
        homingLaserPool.sound = sound;
        return homingLaserPool;
    }

    public void Clear()
    {
        // TODO(tcs): a lambda is one expression: a loop, or data that is given back
        pool.ForEach((HomingLaser a) =>
        {
            if (a.Cue != null)
                a.Cue.Stop(AudioStopOptions.Immediate);
        });
        pool.Clear();
    }

    public void Add(Vector3 from, Vector3 to, float speed)
    {
        HomingLaser a = new HomingLaser { };
        a.Pos = (from).Copy();
        a.Vel = (to - from).Copy();
        a.Vel.Normalize();
        a.Vel *= speed;
        _ = pool.AddT(a);
    }

    public bool UpdateT(HomingLaser a)
    {
        a.Pos += (a.Vel * Stage.GameSpeedSqrt) * SimulationTime.Step;
        if (pillars.CheckHit((a.Pos).Copy()))
        {
            particles.AddintVector3Vector3floatfloatfloatfloatfloatfloat(24, (a.Pos).Copy(), (a.Vel).Copy(), 0.5f, 10, 0.8f, 1.0f, 0.4f, 0.7f);
            return false;
        }

        float tt = -a.Pos.Z / (a.Vel.Z * Stage.GameSpeed);
        if (tt < 1)
            tt = 1;
        float tx = a.Pos.X + a.Vel.X * tt;
        float ty = a.Pos.Y + a.Vel.Y * tt;
        a.Vel.X += ((player.Pos.X + player.Vel.X * tt - tx) * (0.05f / tt)) * SimulationTime.Step;
        a.Vel.Y += ((player.Pos.Y + player.Vel.Y * tt - ty) * (0.05f / tt)) * SimulationTime.Step;
        if (SimulationTime.Emit) lasers.AddVector3Vector3floatint((a.Pos).Copy(), (a.Vel).Copy(), a.Vel.Length() * 0.8f, 25);
        if (SimulationTime.Emit) particles.AddintVector3Vector3floatfloatfloatfloatfloatfloat(6, (a.Pos).Copy(), (a.Vel).Copy(), 0.1f, 15, 0.4f, 1, 0.2f, 0.8f);
        if (a.Pos.Z > -10 && Vector3.Distance((a.Pos).Copy(), (player.Pos).Copy()) < 5.0f)
        {
            player.Destroy();
        }

        if (a.Cue == null)
        {
            a.Cue = sound.GetCue("HomingLaser");
            a.Listener = new AudioListener { };
            a.Emitter = new AudioEmitter { };
            a.Cue.Apply3D(a.Listener, a.Emitter);
            a.Cue.Play();
        }

        a.Listener.Position = (sound.ListenerPos).Copy();
        a.Emitter.Position = (a.Pos).Copy();
        a.Emitter.Velocity = (a.Vel).Copy();
        a.Cue.Apply3D(a.Listener, a.Emitter);
        return (a.Pos.Z < Field.FrontDepth * 2);
    }

    public void Remove(int i)
    {
        if (Actors[(i)].Cue != null)
        {
            Actors[(i)].Cue.Stop(AudioStopOptions.Immediate);
            Actors[(i)].Cue = null;
        }

        pool.Remove(i);
    }

    public void Update()
    {
        pool.Update();
    }
}

class HomingLaser : ActorCopy<HomingLaser>
{
    public Vector3 Pos = new Vector3 { };
    public Vector3 Vel = new Vector3 { };
    // TODO(tcs): give Cue a value
    public Cue Cue;
    // TODO(tcs): give Listener a value
    public AudioListener Listener;
    // TODO(tcs): give Emitter a value
    public AudioEmitter Emitter;
    public HomingLaser Copy()
    {
        return new HomingLaser
        {
            Pos = Pos.Copy(),
            Vel = Vel.Copy(),
            Cue = Cue,
            Listener = Listener,
            Emitter = Emitter
        };
    }

    public HomingLaser CopyActor()
    {
        return Copy();
    }
}
