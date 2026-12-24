// Copyright 2009 Kenta Cho. Some rights reserved.

class Player
{
    const float speed = 3.0f;
    const int invincibleDuration = 180;
    const int restartDuration = 240;
    const int fireInterval = 2;
    const int homingLaserFireInterval = 10;
    public Vector3 Pos = Vector3.Zero;
    public Vector3 Vel = Vector3.Zero;
    Vector3 ppos = Vector3.Zero;
    Quaternion shotOrientation = new Quaternion(0, 0, 0, 0);
    Shape shape = new Shape { };
    float fireTicks = 0;
    float fireAngleTicks = 0;
    float homingLaserFireTicks = 0;
    public float invincibleTicks = 0;
    List<PlayerData> data = [];
    float depthSpeed = 0;
    public bool isInReplay = false;
    float accel = 0;
    public void Init()
    {
        shape = GearShape.Create(1, 0.8f, 0.2f, new Color32(250, 100, 100, 240), new Color32(250, 200, 200, 240), true);
        for (int i = 0; i < 4; i++)
            data.Add(new PlayerData { Scale = 2, Color = new Vector4(1, 0, 0, 1) });
        shotOrientation = Quaternion.CreateFromAxisAngle(new Vector3(0, 0, 1), 0);
    }

    public void Initialize()
    {
        Pos = new Vector3(0, -Tube.Radius * 0.3f, 0);
        ppos = Pos;
        Vel = Vector3.Zero;
        fireAngleTicks = 0;
        fireTicks = 1;

        homingLaserFireTicks = 0;
        invincibleTicks = -1;
        depthSpeed = 1;
        accel = 0;
    }

    public void StartRecord()
    {
        var replay = Game.frame.replay;
        isInReplay = false;
        replay.StartRecord();
    }

    public void StartReplay()
    {
        var replay = Game.frame.replay;
        isInReplay = true;
        replay.StartReplay();
    }

    public void SetLookAt()
    {
        var frame = Game.frame;
        frame.LookAt(new Vector3(Pos.X * 0.8f, Pos.Y * 0.8f, 36), new Vector3(Pos.X * 0.7f, Pos.Y * 0.7f, 0), new Vector3(0, 1, 0));
    }

    public void Update()
    {
        var gameState = Game.frame.actors.gameState;
        var sound = Game.frame.sound;
        var pad = Game.frame.pad;
        var replay = Game.frame.replay;
        var enemies = Game.frame.actors.enemies;
        var middleEnemies = Game.frame.actors.middleEnemies;
        var shots = Game.frame.actors.shots;
        var homingLasers = Game.frame.actors.playerHomingLasers;
        ReplayData rd = new ReplayData(SimulationTime.Step, Vector2.Zero, 0, 0);
        if (isInReplay && replay.HasNext())
            rd = replay.Get();
        Vector2 stick = Vector2.Zero;
        if (isInReplay)
        {
            stick = rd.Stick;
        }
        else
        {
            stick = pad.ThumbStickLeft() + pad.ThumbStickRight();
            rd = rd with { Stick = stick };
        }

        float lt = 0;
        if (isInReplay)
        {
            lt = rd.LeftTrigger;
        }
        else
        {
            lt = pad.LeftTrigger();
            if (pad.ButtonL() || pad.ButtonA())
                lt = 1;
            rd = rd with { LeftTrigger = lt };
        }

        float rt = 0;
        if (isInReplay)
        {
            rt = rd.RightTrigger;
        }
        else
        {
            rt = pad.RightTrigger();
            if (pad.ButtonR() || pad.ButtonB())
                rt = 1;
            rd = rd with { RightTrigger = rt };
        }

        if (!isInReplay) replay.Add(rd);
        if (gameState.IsInGameOver())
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
        Pos = Pos with { X = Pos.X + Math.Sin(sa) * sl, Y = Pos.Y + Math.Cos(sa) * sl };
        float td = Pos.X * Pos.X + Pos.Y * Pos.Y;
        if (td > Tube.Radius * 0.9f * Tube.Radius * 0.9f)
        {
            td = Math.Sqrt(td);
            td = Tube.Radius * 0.9f / td;
            Pos = Pos with { X = Pos.X * td, Y = Pos.Y * td };
        }

        Vel = (Pos - ppos) / SimulationTime.Step;
        ppos = Pos;
        if (lt > 0)
        {
            float brake = SimulationTime.Variable ? lt : pad.LeftTrigger();
            depthSpeed += (1 - brake - depthSpeed) * SimulationTime.Blend(0.2f);
            if (depthSpeed < 1)
                depthSpeed = 1;
        }

        if (rt > 0)
        {
            depthSpeed += rt * accel * SimulationTime.Step;
            if (depthSpeed > 1.25f)
                gameState.OnAccelPressed();
        }

        depthSpeed += (1 - depthSpeed) * SimulationTime.Blend(0.005f);
        Stage.GameSpeed += (depthSpeed - Stage.GameSpeed) * SimulationTime.Blend(0.05f);
        fireTicks -= SimulationTime.Step;
        fireAngleTicks += SimulationTime.Step;
        if (fireTicks <= 0)
        {
            fireTicks = SimulationTime.Repeat(fireTicks, fireInterval);
            shots.Add(shotOrientation);
            float fa = fireAngleTicks * 0.02f;
            float foa = 0;
            for (int i = 0; i < 4; i++)
            {
                Quaternion fo = Quaternion.CreateFromAxisAngle(new Vector3(Math.Sin(fa + foa), Math.Cos(fa + foa), 1), Math.Sin(fa * 5) * 0.15f);
                shots.Add(shotOrientation * fo);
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
                sound.PlaySe("PlayerLaser");
                homingLaserFireTicks = SimulationTime.Repeat(homingLaserFireTicks, homingLaserFireInterval);
            }
            else
            {
                ei = middleEnemies.GetNearest(Pos.X, Pos.Y, 50);
                if (ei >= 0)
                {
                    homingLasers.Add(true, ei, 8.0f, fireAngleTicks * 1.0f);
                    sound.PlaySe("PlayerLaser");
                    homingLaserFireTicks = SimulationTime.Repeat(homingLaserFireTicks, homingLaserFireInterval);
                }
            }
        }

        sound.ListenerPos = Pos;
    }

    public void Destroy()
    {
        var gameState = Game.frame.actors.gameState;
        var particles = Game.frame.actors.particles;
        var sound = Game.frame.sound;
        if (invincibleTicks >= 0)
            return;
        particles.Clear();
        particles.AddintVector3floatfloatfloatfloatfloatfloatfloat(128, Pos, 5, 0, 30, 0.5f, 0.5f, 1, 1);
        particles.AddintVector3floatfloatfloatfloatfloatfloatfloat(1024, Pos, 20, 1, 10, 1, 0.5f, 1, 1);
        invincibleTicks = restartDuration;
        depthSpeed = 1;
        sound.PlaySe("PlayerDestroyed");
        gameState.Miss();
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
            data[i].Pos = data[i].Pos with { X = Pos.X + Math.Sin(a) * 2, Y = Pos.Y + Math.Cos(a) * 2 };
            data[i].Orientation = Quaternion.CreateFromYawPitchRoll(a, a, a);
            a += Math.PI / 2;
        }

        for (int i = 0; i < 4; i++)
        {
            Shape.AddInstance(data[i].Pos, data[i].Scale, data[i].Orientation, data[i].Color);
        }

        shape.Draw();
    }

    public void IncrementAccel()
    {
        accel += 0.01f;
    }
}

class PlayerData
{
    public Vector3 Pos = Vector3.Zero;
    public float Scale = 0;
    public Quaternion Orientation = new Quaternion(0, 0, 0, 0);
    public Vector4 Color = Vector4.Zero;
}
