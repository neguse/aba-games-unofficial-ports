// Copyright 2009 Kenta Cho. Some rights reserved.

class HomingLaserPool : IActorUpdater<HomingLaser>
{
    public ActorPool<HomingLaser> pool = new ActorPool<HomingLaser> { Capacity = 16 };
    public void Clear()
    {
        foreach (var a in pool.Actors)
            if (a.Cue is { } cue) cue.Stop(AudioStopOptions.Immediate);
        pool.Clear();
    }

    public void Add(Vector3 from, Vector3 to, float speed)
    {
        HomingLaser a = new HomingLaser { };
        a.Pos = from;
        a.Vel = to - from;
        a.Vel = a.Vel.Normalize();
        a.Vel *= speed;
        _ = pool.AddT(a);
    }

    public bool UpdateT(HomingLaser a)
    {
        var player = Game.frame.actors.player;
        var lasers = Game.frame.actors.lasers;
        var pillars = Game.frame.actors.pillars;
        var particles = Game.frame.actors.particles;
        var sound = Game.frame.sound;
        a.Pos += (a.Vel * Stage.GameSpeedSqrt) * SimulationTime.Step;
        if (pillars.CheckHit(a.Pos))
        {
            particles.AddintVector3Vector3floatfloatfloatfloatfloatfloat(24, a.Pos, a.Vel, 0.5f, 10, 0.8f, 1.0f, 0.4f, 0.7f);
            return false;
        }

        float tt = -a.Pos.Z / (a.Vel.Z * Stage.GameSpeed);
        if (tt < 1)
            tt = 1;
        float tx = a.Pos.X + a.Vel.X * tt;
        float ty = a.Pos.Y + a.Vel.Y * tt;
        a.Vel = a.Vel with { X = a.Vel.X + ((player.Pos.X + player.Vel.X * tt - tx) * (0.05f / tt)) * SimulationTime.Step, Y = a.Vel.Y + ((player.Pos.Y + player.Vel.Y * tt - ty) * (0.05f / tt)) * SimulationTime.Step };
        if (SimulationTime.Emit) lasers.AddVector3Vector3floatint(a.Pos, a.Vel, a.Vel.Length() * 0.8f, 25);
        if (SimulationTime.Emit) particles.AddintVector3Vector3floatfloatfloatfloatfloatfloat(6, a.Pos, a.Vel, 0.1f, 15, 0.4f, 1, 0.2f, 0.8f);
        if (a.Pos.Z > -10 && Vector3.Distance(a.Pos, player.Pos) < 5.0f)
        {
            player.Destroy();
        }

        if (a.Cue == null)
        {
            var started = sound.GetCue("HomingLaser");
            started.Apply3D(a.Listener, a.Emitter);
            started.Play();
            a.Cue = started;
        }

        a.Listener.Position = sound.ListenerPos;
        a.Emitter.Position = a.Pos;
        a.Emitter.Velocity = a.Vel;
        if (a.Cue is { } cue) cue.Apply3D(a.Listener, a.Emitter);
        return (a.Pos.Z < Field.FrontDepth * 2);
    }

    public void Remove(int i)
    {
        if (pool.Actors[i].Cue is { } cue) cue.Stop(AudioStopOptions.Immediate);
        pool.Actors[i].Cue = null;

        pool.Remove(i);
    }

    public void Update()
    {
        pool.Update(this);
    }
}

class HomingLaser
{
    public Vector3 Pos = Vector3.Zero;
    public Vector3 Vel = Vector3.Zero;
    // 鳴り始めるまで null
    public Cue? Cue = null;
    public AudioListener Listener = new AudioListener { };
    public AudioEmitter Emitter = new AudioEmitter { };
}
