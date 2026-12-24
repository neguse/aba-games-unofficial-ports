// Copyright 2009 Kenta Cho. Some rights reserved.

class Player
{
    const float speed = 3.0f;
    const int invincibleDuration = 180;
    const int restartDuration = 240;
    const int fireInterval = 2;
    const int homingLaserFireInterval = 10;
    public Vector3 Pos = new Vector3 { };
    public Vector3 Vel = new Vector3 { };
    Vector3 ppos = new Vector3 { };
    public required GtgFrame Frame;
    public required GameState GameState;
    public required Field Field;
    public required Pad Pad;
    public required Replay Replay;
    public required ParticlePool Particles;
    public required Sound Sound;
    // TODO(tcs): give shots a value
    ShotPool shots;
    // TODO(tcs): give homingLasers a value
    PlayerHomingLaserPool homingLasers;
    // TODO(tcs): give enemies a value
    EnemyPool enemies;
    // TODO(tcs): give middleEnemies a value
    MiddleEnemyPool middleEnemies;
    Quaternion shotOrientation = new Quaternion { };
    public required Shape Shape;
    public required Shape EdgeShape;
    float fireTicks = 0;
    float fireAngleTicks = 0;
    float homingLaserFireTicks = 0;
    public float invincibleTicks = 0;
    public required List<PlayerData> Data;
    float depthSpeed = 0;
    public bool isInReplay = false;
    float accel = 0;
    public static Player Make(GtgFrame frame, GameState gameState, Field field, Pad pad, Replay replay, ParticlePool particles, Sound sound)
    {
        var shape = GearShape.Create(frame, 1, 0.8f, 0.2f, new Color { R = 250, G = 100, B = 100, A = 240 }, new Color
        {
            R = 250,
            G = 200,
            B = 200,
            A = 240,
        }, true);
        var edgeShape = GearEdgeShape.Create(frame, 1, 0.8f, 0.5f, 0.1f);
        var data = GtgArrays.Make(4, () => new PlayerData { });
        for (int i = 0; i < 4; i++)
        {
            data[(i)].Pos.Z = 0;
            data[(i)].Scale = 2;
            data[(i)].Color.X = 1;
            data[(i)].Color.Y = 0;
            data[(i)].Color.Z = 0;
            data[(i)].Color.W = 1;
        }
        return new Player
        {
            Frame = frame,
            GameState = gameState,
            Field = field,
            Pad = pad,
            Replay = replay,
            Particles = particles,
            Sound = sound,
            Shape = shape,
            EdgeShape = edgeShape,
            Data = data,
            shotOrientation = (Quaternion.CreateFromAxisAngle(new Vector3 { X = 0, Y = 0, Z = 1 }, 0)).Copy(),
        };
    }

    public void SetParams(ShotPool shots, PlayerHomingLaserPool homingLasers, EnemyPool enemies, MiddleEnemyPool middleEnemies)
    {
        this.shots = shots;
        this.homingLasers = homingLasers;
        this.enemies = enemies;
        this.middleEnemies = middleEnemies;
    }

    public void Initialize()
    {
        Pos.X = 0;
        Pos.Y = -Tube.Radius * 0.3f;
        Pos.Z = 0;
        ppos = (Pos).Copy();
        Vel = (Vector3.Zero()).Copy();
        {
            fireAngleTicks = 0;
            fireTicks = 1;
        }

        homingLaserFireTicks = 0;
        invincibleTicks = -1;
        depthSpeed = 1;
        accel = 0;
    }

    public void StartRecord()
    {
        isInReplay = false;
        Replay.StartRecord();
    }

    public void StartReplay()
    {
        isInReplay = true;
        Replay.StartReplay();
    }

    public void SetLookAt()
    {
        Frame.LookAt(new Vector3 { X = Pos.X * 0.8f, Y = Pos.Y * 0.8f, Z = 36 }, new Vector3 { X = Pos.X * 0.7f, Y = Pos.Y * 0.7f, Z = 0 }, new Vector3
        {
            X = 0,
            Y = 1,
            Z = 0,
        });
    }

    public void Update()
    {
        ReplayData rd = new ReplayData { Step = SimulationTime.Step };
        if (isInReplay && Replay.HasNext())
            rd = (Replay.Get()).Copy();
        Vector2 stick = new Vector2 { };
        if (isInReplay)
        {
            stick = (rd.Stick).Copy();
        }
        else
        {
            stick = (Pad.ThumbStickLeft() + Pad.ThumbStickRight()).Copy();
            rd.Stick = (stick).Copy();
        }

        float lt = 0;
        if (isInReplay)
        {
            lt = rd.LeftTrigger;
        }
        else
        {
            lt = Pad.LeftTrigger();
            if (Pad.ButtonL() || Pad.ButtonA())
                lt = 1;
            rd.LeftTrigger = lt;
        }

        float rt = 0;
        if (isInReplay)
        {
            rt = rd.RightTrigger;
        }
        else
        {
            rt = Pad.RightTrigger();
            if (Pad.ButtonR() || Pad.ButtonB())
                rt = 1;
            rd.RightTrigger = rt;
        }

        if (!isInReplay) Replay.Add(rd);
        if (GameState.IsInGameOver())
        {
            Stage.GameSpeed += (1 - Stage.GameSpeed) * SimulationTime.Blend(0.1f);
            return;
        }

        if (invincibleTicks >= 0)
        {
            invincibleTicks -= SimulationTime.Step;
            if (invincibleTicks > invincibleDuration)
            {
                Stage.GameSpeed += (1 - Stage.GameSpeed) * SimulationTime.Blend(0.1f);
                return;
            }
        }

        float sa = Math.Atan2(stick.X, stick.Y);
        float sl = stick.Length();
        if (sl > 1)
            sl = 1;
        sl *= speed * Stage.GameSpeedSqrt * SimulationTime.Step;
        Pos.X += Math.Sin(sa) * sl;
        Pos.Y += Math.Cos(sa) * sl;
        float td = Pos.X * Pos.X + Pos.Y * Pos.Y;
        if (td > Tube.Radius * 0.9f * Tube.Radius * 0.9f)
        {
            td = Math.Sqrt(td);
            td = Tube.Radius * 0.9f / td;
            Pos.X *= td;
            Pos.Y *= td;
        }

        Vel = ((Pos - ppos) / SimulationTime.Step).Copy();
        ppos = (Pos).Copy();
        if (lt > 0)
        {
            float brake = SimulationTime.Variable ? lt : Pad.LeftTrigger();
            depthSpeed += (1 - brake - depthSpeed) * SimulationTime.Blend(0.2f);
            if (depthSpeed < 1)
                depthSpeed = 1;
        }

        if (rt > 0)
        {
            depthSpeed += rt * accel * SimulationTime.Step;
            if (depthSpeed > 1.25f)
                GameState.OnAccelPressed();
        }

        depthSpeed += (1 - depthSpeed) * SimulationTime.Blend(0.005f);
        Stage.GameSpeed += (depthSpeed - Stage.GameSpeed) * SimulationTime.Blend(0.05f);
        fireTicks -= SimulationTime.Step;
        fireAngleTicks += SimulationTime.Step;
        if (fireTicks <= 0)
        {
            fireTicks = SimulationTime.Repeat(fireTicks, fireInterval);
            shots.Add((shotOrientation).Copy());
            float fa = fireAngleTicks * 0.02f;
            float foa = 0;
            for (int i = 0; i < 4; i++)
            {
                Quaternion fo = (Quaternion.CreateFromAxisAngle(new Vector3
                {
                    X = Math.Sin(fa + foa),
                    Y = Math.Cos(fa + foa),
                    Z = 1,
                }, Math.Sin(fa * 5) * 0.15f)).Copy();
                shots.Add((shotOrientation * fo).Copy());
                foa += Math.PI / 2;
            }
        }

        homingLaserFireTicks = Math.Max(0, homingLaserFireTicks) - SimulationTime.Step;
        if (homingLaserFireTicks <= 0)
        {
            int ei = 0;
            ei = enemies.GetNearest(Pos.X, Pos.Y, 50);
            if (ei >= 0)
            {
                homingLasers.Add(false, ei, 12.0f, fireAngleTicks * 1.0f);
                Sound.PlaySe("PlayerLaser");
                homingLaserFireTicks = SimulationTime.Repeat(homingLaserFireTicks, homingLaserFireInterval);
            }
            else
            {
                ei = middleEnemies.GetNearest(Pos.X, Pos.Y, 50);
                if (ei >= 0)
                {
                    homingLasers.Add(true, ei, 8.0f, fireAngleTicks * 1.0f);
                    Sound.PlaySe("PlayerLaser");
                    homingLaserFireTicks = SimulationTime.Repeat(homingLaserFireTicks, homingLaserFireInterval);
                }
            }
        }

        Sound.ListenerPos = (Pos).Copy();
    }

    public void Destroy()
    {
        if (invincibleTicks >= 0)
            return;
        Particles.Clear();
        Particles.AddintVector3floatfloatfloatfloatfloatfloatfloat(128, (Pos).Copy(), 5, 0, 30, 0.5f, 0.5f, 1, 1);
        Particles.AddintVector3floatfloatfloatfloatfloatfloatfloat(1024, (Pos).Copy(), 20, 1, 10, 1, 0.5f, 1, 1);
        invincibleTicks = restartDuration;
        depthSpeed = 1;
        Sound.PlaySe("PlayerDestroyed");
        GameState.Miss();
    }

    public bool IsActive()
    {
        return invincibleTicks <= invincibleDuration;
    }

    public void Draw()
    {
        if (invincibleTicks > invincibleDuration || invincibleTicks % 30 > 15)
            return;
        Shape.BeginAddInstance();
        float a = fireAngleTicks * 0.05f;
        for (int i = 0; i < 4; i++)
        {
            Data[(i)].Pos.X = Pos.X + Math.Sin(a) * 2;
            Data[(i)].Pos.Y = Pos.Y + Math.Cos(a) * 2;
            Data[(i)].Orientation = (Quaternion.CreateFromYawPitchRoll(a, a, a)).Copy();
            a += Math.PI / 2;
        }

        for (int i = 0; i < 4; i++)
        {
            Shape.AddInstance((Data[(i)].Pos).Copy(), Data[(i)].Scale, (Data[(i)].Orientation).Copy(), (Data[(i)].Color).Copy());
        }

        Shape.Draw();
    }

    public void IncrementAccel()
    {
        accel += 0.01f;
    }
}

class PlayerData : ActorCopy<PlayerData>
{
    public Vector3 Pos = new Vector3 { };
    public float Scale = 0;
    public Quaternion Orientation = new Quaternion { };
    public Vector4 Color = new Vector4 { };
    public PlayerData Copy()
    {
        return new PlayerData
        {
            Pos = Pos.Copy(),
            Scale = Scale,
            Orientation = Orientation.Copy(),
            Color = Color.Copy()
        };
    }

    public PlayerData CopyActor()
    {
        return Copy();
    }
}
