// Copyright 2009 Kenta Cho. Some rights reserved.

class TurretPool : IActorUpdater<Turret>
{
    public ActorPool<Turret> pool = new ActorPool<Turret> { Capacity = 16 };
    const float LaserBaseLength = 7.0f;
    public void Clear()
    {
        foreach (var a in pool.Actors)
            if (a.Cue is { } cue) cue.Stop(AudioStopOptions.Immediate);
        pool.Clear();
    }

    public int Add(Vector3 pos, Vector3 vel, bool hasLaser)
    {
        Turret a = new Turret { };
        a.Pos = pos;
        a.TargetVel = vel;
        a.Vel = vel * 14;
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
        var player = Game.frame.actors.player;
        var lasers = Game.frame.actors.lasers;
        var pillars = Game.frame.actors.pillars;
        var particles = Game.frame.actors.particles;
        var sound = Game.frame.sound;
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
            var started = sound.GetCue("Laser");
            started.Apply3D(a.Listener, a.Emitter);
            a.Listener.Position = sound.ListenerPos;
            started.Play();
            a.Cue = started;
        }

        a.LaserLength += (a.LaserSpeed * Stage.GameSpeed) * SimulationTime.Step;
        Vector3 v = a.Pos - a.SourcePos;
        v = v.Normalize();
        Vector3 p = a.SourcePos;
        float l = a.LaserLength % LaserBaseLength;
        p += v * l;
        v *= LaserBaseLength;
        int i = GameMath.integer(a.LaserLength);
        while (true)
        {
            if (p.X * p.X + p.Y * p.Y > Tube.Radius * Tube.Radius || pillars.CheckHit(p))
            {
                a.LaserLength = l;
                if (SimulationTime.Emit) particles.AddintVector3Vector3floatfloatfloatfloatfloatfloat(4, p, v, 0.2f, 15, 0.2f, 1, 0.4f, 0.8f);
                a.Emitter.Position = p;
                break;
            }

            if (p.Z > -10 && Vector3.Distance(p, player.Pos) < 5.0f)
            {
                player.Destroy();
            }

            lasers.AddVector3Vector3float(p, v, LaserBaseLength * 0.8f);
            if (SimulationTime.Emit && i % 12 == 0)
                particles.AddintVector3Vector3floatfloatfloatfloatfloatfloat(1, p, v, 0.1f, 7, 0.2f, 1, 0.4f, 0.8f);
            p += v;
            i++;
            if (l > a.LaserLength || p.Z > Field.FrontDepth)
            {
                a.Emitter.Position = p;
                break;
            }
            l += LaserBaseLength;
        }

        a.Listener.Position = sound.ListenerPos;
        if (a.Cue is { } cue) cue.Apply3D(a.Listener, a.Emitter);
        return true;
    }

    public void Remove(int i)
    {
        var enemies = Game.frame.actors.middleEnemies;
        if (pool.Actors[i].HasLaser)
        {
            if (pool.Actors[i].Cue is { } cue) cue.Stop(AudioStopOptions.Immediate);
            pool.Actors[i].Cue = null;
        }

        enemies.OnTurretRemovedint(i);
        pool.Remove(i);
    }

    public void Update()
    {
        pool.Update(this);
    }
}

class Turret
{
    public Vector3 Pos = Vector3.Zero;
    public Vector3 TargetVel = Vector3.Zero;
    public Vector3 Vel = Vector3.Zero;
    public bool IsInTube = false;
    public bool HasLaser = false;
    public float LaserLength = 0;
    public float LaserSpeed = 0;
    public Vector3 SourcePos = Vector3.Zero;
    // 鳴り始めるまで null
    public Cue? Cue = null;
    public AudioListener Listener = new AudioListener { };
    public AudioEmitter Emitter = new AudioEmitter { };
}
