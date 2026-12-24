// Copyright 2008 Kenta Cho. Some rights reserved.

class Player
{
    const float collisionWidth = 0.5f;
    const int fireInterval = 2;
    const float shotSpeed = 2.5f;
    const int invincibleInterval = 240;
    const int restartInterval = 60;
    const int maxLeft = 3;
    const int firstExtendScore = 1000000;
    static readonly Random random = new Random { };
    public Vector3 Pos = Vector3.Zero;
    public Vector2 Pos2 = Vector2.Zero;
    public float deg = 0;
    float tiresDeg = 0;
    Vector2 blurVel = Vector2.Zero;
    BlurNormalTextureCubeListShape shape = new BlurNormalTextureCubeListShape { };
    BlurNormalTextureCubeListShape shapeTurret = new BlurNormalTextureCubeListShape { };
    BlurNormalTextureCubeListShape shapeTires = new BlurNormalTextureCubeListShape { };
    int areaX = 0;
    int areaY = 0;
    Vector2 areaOfs = Vector2.Zero;
    public int fireCnt = 0;
    public int shotCnt = 0;
    public float cnt = 0;
    Vector2 dashVel = Vector2.Zero;
    public float dashCnt = 0;
    public bool aPressed = false;
    public float multiplier = 0;
    float baseMultiplier = 0;
    public float bonusCnt = 0;
    public int score = 0;
    public int left = 0;
    public int nextExtendScore = 0;
    int addedExtendScore = 0;
    public bool IsInHyper = false;
    int hyperStartCnt = 0;
    int bonusCntLength = 0;
    public float baseRank = 0;
    float hyperRank = 0;
    QuadListShape stateShape = new QuadListShape { };
    public float restartCnt = 0;
    float blinkCnt = 0;
    int blinkInterval = 0;
    bool hasShape = false;
    float velZ = 0;
    public float gameoverCnt = 0;
    float turnMessageCnt = 0;
    float hyperMessageCnt = 0;
    float dashMessageCnt = 0;
    int dashNumCnt = 0;
    bool isPlayedBonusGetSe = false;
    public bool isInReplay = false;
    ReplayData replayData = new ReplayData(1, 1f / 60, true, Vector2.Zero, 0, 0, false);

    public static void SetRandomSeed(int s)
    {
        random.SetSeed(s);
    }

    public void Init()
    {
        shape.BeginAdd(1);
        shape.AddVector3Vector3float(Vector3.Zero, new Vector3(0, 0, -1), 0.75f);
        shape.EndAdd();
        shapeTurret.BeginAdd(2);
        shapeTurret.AddVector3Vector3float(new Vector3(0, 1.25f, 0), new Vector3(0, 0, -1), 0.5f);
        shapeTurret.AddVector3Vector3float(new Vector3(0, 2.25f, 0), new Vector3(0, 0, -1), 0.5f);
        shapeTurret.EndAdd();
        shapeTires.BeginAdd(4);
        shapeTires.AddVector3Vector3float(new Vector3(1.5f, 1.5f, 0), Vector3.Zero, 0.5f);
        shapeTires.AddVector3Vector3float(new Vector3(-1.5f, 1.5f, 0), Vector3.Zero, 0.5f);
        shapeTires.AddVector3Vector3float(new Vector3(-1.5f, -1.5f, 0), Vector3.Zero, 0.5f);
        shapeTires.AddVector3Vector3float(new Vector3(1.5f, -1.5f, 0), Vector3.Zero, 0.5f);
        shapeTires.EndAdd();
        stateShape.Initializeintbytebytebytebyte(512, 10, 10, 10, 255);
    }

    public void SetStartPos(int x, int y)
    {
        areaX = x;
        areaY = y;
        Pos2 = new Vector2(Stage.AreaSize * areaX * 2, Stage.AreaSize * areaY * 2);
        Pos = Pos with { X = Pos2.X, Y = Pos2.Y };
    }

    public void Start()
    {
        var field = Game.frame.field;
        field.Offset = Pos2;
        areaOfs = Vector2.Zero;
        deg = 0;
        tiresDeg = 0;
        field.Deg = 0;
        cnt = 0;
        bonusCnt = 0;
        score = 0;
        hyperRank = 0;
        baseRank = 0;
        Respawn();
        restartCnt = invincibleInterval;
        left = 2;
        addedExtendScore = firstExtendScore;
        nextExtendScore = firstExtendScore;
        bonusCntLength = 1;
        gameoverCnt = 0;
        turnMessageCnt = -300;
        hyperMessageCnt = -300;
        dashMessageCnt = -400;
        dashNumCnt = 5;
        stateShape.Clear();
        SetStartAreas();
        isInReplay = false;
    }

    void SetStartAreas()
    {
        var stage = Game.frame.stage;
        stage.AddAreas(areaX - Stage.AreaCenterOffset, areaY - Stage.AreaCenterOffset, Stage.AreaWidth, Stage.AreaWidth);
        stage.SetFloorShape(areaX, areaY);
    }

    public void StartReplay()
    {
        var replay = Game.frame.replay;
        isInReplay = true;
        replay.StartReplay();
    }

    public void Respawn()
    {
        Pos = Pos with { Z = 24.0f };
        velZ = 0;
        blurVel = Vector2.Zero;
        shotCnt = 0;
        fireCnt = 0;
        dashVel = Vector2.Zero;
        dashCnt = 0;
        aPressed = true;
        baseMultiplier = 0;
        multiplier = 0;
        bonusCnt = 0;
        bonusCntLength = 1;
        IsInHyper = false;
        hyperStartCnt = 0;
        hyperRank = 0;
        blinkInterval = 30;
        blinkCnt = 30;
        hasShape = false;
    }

    public void Update()
    {
        var frame = Game.frame;
        var field = Game.frame.field;
        var pad = Game.frame.pad;
        var stage = Game.frame.stage;
        var walls = Game.frame.walls;
        var grenades = Game.frame.grenades;
        var bullets = Game.frame.bullets;
        var addedParticles = Game.frame.addedParticles;
        var replay = Game.frame.replay;
        var sound = Game.frame.sound;
        if (SimulationTime.Variable)
        {
            if (isInReplay)
            {
                if (!replay.HasNext()) { frame.StartTitle(); return; }
                replayData = replay.Get();
            }
            else
            {
                float leftTrigger = pad.ButtonL() ? 1 : pad.LeftTrigger();
                float rightTrigger = pad.ButtonR() ? 1 : pad.RightTrigger();
                replayData = new ReplayData(SimulationTime.Step, frame.StepSeconds, SimulationTime.Emit, pad.ThumbStickLeft(), leftTrigger, rightTrigger, pad.ButtonA());
                replay.Add(replayData);
            }
        }
        isPlayedBonusGetSe = false;
        if (gameoverCnt > 0)
        {
            gameoverCnt += SimulationTime.Step;
            if (gameoverCnt > 600)
            {
                RecordScore();
                frame.StartTitle();
                return;
            }

            if (pad.ButtonA() || pad.ButtonStart())
            {
                if (!aPressed && gameoverCnt > 60 && !isInReplay)
                {
                    aPressed = true;
                    RecordScore();
                    frame.StartTitle();
                    return;
                }
            }
            else
            {
                aPressed = false;
            }

            return;
        }

        if (restartCnt >= 0)
        {
            restartCnt -= SimulationTime.Step;
            if (restartCnt > invincibleInterval)
                return;
            blinkCnt -= SimulationTime.Step;
            if (blinkCnt < 0)
            {
                blinkInterval = (int)restartCnt / 8;
                blinkCnt = blinkInterval;
            }

            hasShape = (blinkCnt > blinkInterval / 2);
            if (restartCnt < 0)
                hasShape = true;
        }

        Vector2 left = Vector2.Zero;
        if (SimulationTime.Variable) left = replayData.Stick;
        else if (!isInReplay)
        {
            left = pad.ThumbStickLeft();
            replayData = replayData with { Stick = left, LeftTrigger = 0, RightTrigger = 0, ButtonA = false };
        }
        else
        {
            if (!replay.HasNext())
            {
                frame.StartTitle();
                return;
            }

            replayData = replay.Get();
            left = replayData.Stick;
        }

        float turnSpeed = 0.025f;
        if (dashCnt > 0)
            turnSpeed += dashCnt * 0.005f;
        float trl = 0;
        float trr = 0;
        if (!isInReplay)
        {
            trl = pad.LeftTrigger();
            trr = pad.RightTrigger();
            if (pad.ButtonL())
                trl = 1.0f;
            if (pad.ButtonR())
                trr = 1.0f;
            replayData = replayData with { LeftTrigger = trl, RightTrigger = trr };
        }
        else
        {
            trl = replayData.LeftTrigger;
            trr = replayData.RightTrigger;
        }

        float tr = trr - trl;
        if (tr != 0)
        {
            turnMessageCnt = 99999;
            deg += turnSpeed * tr * SimulationTime.Step;
        }

        tiresDeg += MathUtil.NormalizeDeg(deg - tiresDeg) * SimulationTime.Blend(0.1f);
        tiresDeg = MathUtil.NormalizeDeg(tiresDeg);
        Vector2 vel = Vector2.Transform(left, Matrix.CreateFromYawPitchRoll(0, 0, -deg));
        vel *= 0.5f;
        velZ -= 0.03f * SimulationTime.Step;
        Pos = Pos with { Z = Pos.Z + velZ * SimulationTime.Step };
        if (Pos.Z < 1.0f && velZ < 0)
        {
            Pos = Pos with { Z = 1.0f };
            velZ *= -0.6f;
        }

        dashCnt -= SimulationTime.Step;
        if (!IsInHyper && multiplier >= 1.0f)
        {
            if (trl > 0.75f && trr > 0.75f)
            {
                if (SimulationTime.Emit) hyperStartCnt++;
                if (hyperStartCnt >= 3)
                {
                    IsInHyper = true;
                    baseMultiplier = multiplier - (100.0f - multiplier);
                    for (int i = 0; i < 3; i++)
                    {
                        for (int j = 0; j < 32; j++)
                        {
                            Quaternion qd = Quaternion.CreateFromAxisAngle(new Vector3(0, 0, -1), j * Math.PI * 2 / 32);
                            Particle p = new Particle { };
                            p.SetFixed(Pos, qd, 0.05f * multiplier * i, 60, 0, 0, 0, 150, 250, 50, 0.5f);
                            _ = addedParticles.Add(p);
                        }
                    }

                    hyperStartCnt = 0;
                    bonusCntLength = GameMath.integer(multiplier);
                    bullets.ChangeToBonusInRange(Pos, multiplier * 0.5f);
                    hyperMessageCnt = 99999;
                    sound.PlaySe("HyperStart");
                }
            }
            else
            {
                hyperStartCnt = 0;
            }
        }

        bool ba = false;
        if (!isInReplay)
        {
            ba = pad.ButtonA();
            replayData = replayData with { ButtonA = ba };
            if (!SimulationTime.Variable) replay.Add(replayData);
        }
        else
        {
            ba = replayData.ButtonA;
        }

        if (ba)
        {
            if (!aPressed)
            {
                aPressed = true;
                if (dashCnt < 0)
                {
                    dashCnt = 10;
                    dashVel = vel * 3;
                    Grenade g = new Grenade { };
                    g.Set(Pos, vel, deg);
                    _ = grenades.Add(g);
                    sound.PlaySe("Dash");
                    if (dashNumCnt > 0)
                    {
                        dashNumCnt--;
                        if (dashNumCnt <= 0)
                            dashMessageCnt = 99999;
                    }
                }
            }
        }
        else
        {
            aPressed = false;
        }

        dashMessageCnt += SimulationTime.Step;
        vel += dashVel;
        dashVel *= SimulationTime.Decay(0.9f);
        if (walls.CheckHit(Pos))
        {
            vel = new Vector2(vel.X + (Pos.X - walls.HitPos.X) * walls.HitDistRatio * 2, vel.Y + (Pos.Y - walls.HitPos.Y) * walls.HitDistRatio * 2);
            Pos = Pos with { Z = Pos.Z + 0.1f * SimulationTime.Step };
        }

        Vector2 pp2 = Pos2;
        Pos = Pos with { X = Pos.X + vel.X * SimulationTime.Step, Y = Pos.Y + vel.Y * SimulationTime.Step };
        Vector3 v = Vector3.FromVector2(vel, 0);
        Pos = stage.CheckWallHit(Pos, v).Pos;
        Pos2 = new Vector2(Pos.X, Pos.Y);
        areaOfs += (Pos2 - pp2);
        bool isAreaChenged = false;
        if (areaOfs.X <= -Stage.AreaSize)
        {
            areaOfs = areaOfs with { X = areaOfs.X + Stage.AreaSize * 2 };
            areaX--;
            stage.AddAreas(areaX - Stage.AreaCenterOffset, areaY - Stage.AreaCenterOffset, 1, Stage.AreaWidth);
            stage.RemoveAreas(areaX + Stage.AreaCenterOffset + 1, areaY - Stage.AreaCenterOffset, 1, Stage.AreaWidth);
            isAreaChenged = true;
        }
        else if (areaOfs.X >= Stage.AreaSize)
        {
            areaOfs = areaOfs with { X = areaOfs.X - Stage.AreaSize * 2 };
            areaX++;
            stage.AddAreas(areaX + Stage.AreaCenterOffset, areaY - Stage.AreaCenterOffset, 1, Stage.AreaWidth);
            stage.RemoveAreas(areaX - Stage.AreaCenterOffset - 1, areaY - Stage.AreaCenterOffset, 1, Stage.AreaWidth);
            isAreaChenged = true;
        }

        if (areaOfs.Y <= -Stage.AreaSize)
        {
            areaOfs = areaOfs with { Y = areaOfs.Y + Stage.AreaSize * 2 };
            areaY--;
            stage.AddAreas(areaX - Stage.AreaCenterOffset, areaY - Stage.AreaCenterOffset, Stage.AreaWidth, 1);
            stage.RemoveAreas(areaX - Stage.AreaCenterOffset, areaY + Stage.AreaCenterOffset + 1, Stage.AreaWidth, 1);
            isAreaChenged = true;
        }
        else if (areaOfs.Y >= Stage.AreaSize)
        {
            areaOfs = areaOfs with { Y = areaOfs.Y - Stage.AreaSize * 2 };
            areaY++;
            stage.AddAreas(areaX - Stage.AreaCenterOffset, areaY + Stage.AreaCenterOffset, Stage.AreaWidth, 1);
            stage.RemoveAreas(areaX - Stage.AreaCenterOffset, areaY - Stage.AreaCenterOffset - 1, Stage.AreaWidth, 1);
            isAreaChenged = true;
        }

        if (isAreaChenged)
            stage.SetFloorShape(areaX, areaY);
        field.SetOffset(Pos2, deg);
        blurVel += (vel - blurVel) * SimulationTime.Blend(0.1f);
        if (SimulationTime.Emit) fireCnt--;
        if (SimulationTime.Emit && fireCnt <= 0 && ba && Pos.Z < 10.0f)
        {
            float od = (shotCnt % 8) * 0.05f * ((shotCnt % 2) * 2 - 1);
            Fire(deg - od / 4);
            Fire(deg + od);
            shotCnt++;
            fireCnt += fireInterval;
            if (IsInHyper)
                sound.PlaySe("ShotHyper");
            else
                sound.PlaySe("Shot");
        }

        cnt += SimulationTime.Step;
        turnMessageCnt += SimulationTime.Step;
        baseRank += 0.001f * SimulationTime.Step;
        if (IsInHyper)
        {
            hyperRank += 0.00002f * multiplier * (1 + baseRank) * SimulationTime.Step;
            baseRank += 0.00001f * multiplier * SimulationTime.Step;
            multiplier += (baseMultiplier - multiplier) * SimulationTime.Blend(0.02f * (1 - bonusCnt / bonusCntLength));
            baseMultiplier -= 0.1f * SimulationTime.Step;
            if (bonusCnt > 0)
                bonusCnt -= SimulationTime.Step;
            if (multiplier <= 1.0f)
                EndHyperMode();
        }
        else
        {
            if (multiplier >= 100.0f)
                hyperMessageCnt += SimulationTime.Step;
        }

        if (HasCollision())
        {
            if (bullets.CheckHit(Pos2, collisionWidth))
            {
                Destroy();
                return;
            }
        }
    }

    public void EndHyperMode()
    {
        multiplier = 0;
        IsInHyper = false;
        hyperRank = 0;
    }

    public void Destroy()
    {
        var bullets = Game.frame.bullets;
        var addedParticles = Game.frame.addedParticles;
        var sound = Game.frame.sound;
        bullets.RemoveAll();
        for (int i = 0; i < 32; i++)
        {
            Quaternion qd = Quaternion.CreateFromYawPitchRoll(random.NextDouble() * Math.PI * 2, random.NextDouble() * Math.PI * 2, random.NextDouble() * Math.PI * 2);
            for (int j = 0; j < 2; j++)
            {
                Particle p = new Particle { };
                p.Set(Pos, qd, 1, 30, 200, 200, 200, 0, 0, 0, 1.0f);
                _ = addedParticles.AddForced(p);
            }

            for (int j = 0; j < 6; j++)
            {
                Particle p = new Particle { };
                p.Set(Pos, qd, 3, 90, 250, 0, 0, 250, 200, 0, 0.33f);
                _ = addedParticles.AddForced(p);
            }
        }

        Respawn();
        left--;
        restartCnt = invincibleInterval + restartInterval;
        sound.PlaySe("PlayerDestroyed");
        if (left < 0)
            StartGameover();
    }

    void StartGameover()
    {
        var frame = Game.frame;
        gameoverCnt = 1;
        frame.StartGameover();
    }

    void RecordScore()
    {
        var entry = Game.frame.entry;
        if (!isInReplay)
            entry.RecordScore(score);
    }

    public void UpdateStateShape()
    {
        var frame = Game.frame;
        if (isInReplay)
            return;
        stateShape.BeginAdd();
        _ = Letter.DrawQuadListShapeintintfloatfloatfloat(stateShape, score, 9, 1.75f, 1.5f, 0.1f);
        float sz = 1.0f + bonusCnt * 0.01f;
        if (!IsInHyper && multiplier < 100.0f)
            sz *= 0.5f;
        float x = Letter.DrawQuadListShapeintintfloatfloatfloat(stateShape, GameMath.integer(multiplier), 3, 1.7f, -1.7f, 0.15f * sz);
        if (IsInHyper)
            _ = Letter.DrawQuadListShapestringfloatfloatfloat(stateShape, "x", x - sz * 0.12f, -1.7f, 0.07f * sz);
        _ = Letter.DrawQuadListShapeintfloatfloatfloat(stateShape, GameMath.integer(Rank() * 100), 1.75f, 1.15f, 0.03f);
        _ = Letter.DrawQuadListShapeintintfloatfloatfloat(stateShape, nextExtendScore, 9, 1.75f, 1.35f, 0.05f);
        if (gameoverCnt > 30)
        {
            _ = Letter.DrawQuadListShapestringfloatfloatfloat(stateShape, "game over", -0.7f, 0, 0.08f);
        }
        else
        {
            if (turnMessageCnt >= 0 && turnMessageCnt < 240)
            {
                _ = Letter.DrawQuadListShapestringfloatfloatfloat(stateShape, "push      or      to turn", -1.0f, 0, 0.04f);
                _ = Letter.DrawQuadListShapestringfloatfloatfloat(stateShape, "ls", -0.64f, 0, 0.08f);
                _ = Letter.DrawQuadListShapestringfloatfloatfloat(stateShape, "rs", 0, 0, 0.08f);
            }

            if (hyperMessageCnt >= 0 && hyperMessageCnt < 240)
            {
                _ = Letter.DrawQuadListShapestringfloatfloatfloat(stateShape, "hold      and      to enter hyper mode", -1.35f, 0, 0.04f);
                _ = Letter.DrawQuadListShapestringfloatfloatfloat(stateShape, "ls", -0.95f, 0, 0.08f);
                _ = Letter.DrawQuadListShapestringfloatfloatfloat(stateShape, "rs", -0.22f, 0, 0.08f);
            }

            if (dashMessageCnt >= 0 && dashMessageCnt < 240)
            {
                _ = Letter.DrawQuadListShapestringfloatfloatfloat(stateShape, "tap   to dash", -0.6f, 0.5f, 0.04f);
                _ = Letter.DrawQuadListShapestringfloatfloatfloat(stateShape, "a", -0.34f, 0.5f, 0.08f);
            }
        }

        if (frame.PauseCnt() >= 0 && (frame.PauseCnt() % 60 < 30))
            _ = Letter.DrawQuadListShapestringfloatfloatfloat(stateShape, "pause", -0.2f, -1.5f, 0.05f);
        stateShape.EndAdd();
    }

    void Fire(float d)
    {
        var shots = Game.frame.shots;
        Shot s = new Shot { };
        s.Set(Pos, d, shotSpeed);
        _ = shots.Add(s);
    }

    public void GetBonus(Vector3 p)
    {
        var playerBoards = Game.frame.playerBoards;
        var sound = Game.frame.sound;
        multiplier += 1.0f;
        if (!IsInHyper)
        {
            if (multiplier > 100.0f)
                multiplier = 100.0f;
        }
        else
        {
            if (multiplier > 999.0f)
                multiplier = 999.0f;
        }

        bonusCnt = bonusCntLength;
        Board b = new Board { };
        b.Set(p, (p.X - Pos.X) * 0.1f, (p.Y - Pos.Y) * 0.1f, 1.0f);
        QuadListShape s = playerBoards.NextShape();
        s.BeginAdd();
        _ = Letter.DrawQuadListShapeintfloatfloatfloat(s, GameMath.integer(multiplier), 0, 0, 1.0f);
        s.EndAdd();
        _ = playerBoards.AddForced(b);
        if (!isPlayedBonusGetSe)
        {
            isPlayedBonusGetSe = true;
            sound.PlaySe("Bonus");
        }
    }

    public void AddScoreint(int sc)
    {
        var sound = Game.frame.sound;
        if (gameoverCnt > 0)
            return;
        if (IsInHyper)
            score += sc * GameMath.integer(multiplier);
        else
            score += sc;
        if (score >= nextExtendScore)
        {
            if (left < maxLeft)
            {
                left++;
                sound.PlaySe("Extend");
            }

            addedExtendScore += firstExtendScore;
            nextExtendScore += addedExtendScore;
        }
    }

    public void AddScoreintVector3(int sc, Vector3 p)
    {
        var ballBoards = Game.frame.ballBoards;
        AddScoreint(sc);
        if (!IsInHyper)
            return;
        Board b = new Board { };
        b.Set(p, (Pos.X - p.X) * 0.03f, (Pos.Y - p.Y) * 0.03f, 0.3f);
        QuadListShape s = ballBoards.NextShape();
        s.BeginAdd();
        float lx = Letter.DrawQuadListShapeintfloatfloatfloat(s, GameMath.integer(multiplier), 0, 0, 2.0f);
        _ = Letter.DrawQuadListShapestringfloatfloatfloat(s, "x", lx - 0.9f, 0, 1.0f);
        s.EndAdd();
        _ = ballBoards.AddForced(b);
    }

    public void Draw()
    {
        var frame = Game.frame;
        float br = 5;
        if (dashCnt > 0)
            br += dashCnt;
        frame.Velocity = new Vector4(blurVel.X, blurVel.Y, 0, 0) * br;
        if (!hasShape)
            return;
        if (IsInHyper && (cnt % 2) < 1)
        {
            frame.EffectColor = new Vector4(1, 0.5f, 0.5f, 1);
            frame.BlurColor = new Vector4(1.0f, 0.5f, 0.5f, 0.2f);
        }
        else
        {
            frame.EffectColor = new Vector4(1, 1, 1, 1);
            frame.BlurColor = new Vector4(0, 0, 0, 0.2f);
        }

        frame.BlurThickness = 0.2f;
        shape.DrawDeg(Pos, deg);
        frame.EffectColor = new Vector4(1, 0.5f, 0.5f, 1);
        frame.BlurColor = new Vector4(0, 0, 0, 0.6f);
        frame.BlurThickness = 0.1f;
        shapeTurret.DrawDeg(Pos, deg);
        Vector3 tp = Pos;
        tp = new Vector3(tp.X - blurVel.X, tp.Y - blurVel.Y, tp.Z - (1.0f + Math.Sin((cnt % 120) * (Math.PI * 2 / 60)) * 0.5f));
        shapeTires.DrawDeg(tp, tiresDeg);
    }

    public void DrawState()
    {
        var frame = Game.frame;
        if (isInReplay)
            return;
        stateShape.DrawVector3(Vector3.Zero);
        frame.ChangeTechnique("BlurTech");
        frame.Velocity = Vector4.Zero;
        Vector3 p = new Vector3(3.2f, -2.4f, 0);
        float sz = 0.08f;
        for (int i = 0; i < left; i++)
        {
            frame.EffectColor = new Vector4(1, 0.5f, 0.5f, 1);
            frame.BlurColor = new Vector4(0, 0, 0, 0.6f);
            frame.BlurThickness = 0.1f;
            p = p with { Z = -sz * 0.25f + 2.0f };
            shapeTires.DrawVector3Quaternionfloatfloatfloat(p, Quaternion.Identity, sz, sz, sz * 0.25f);
            p = p with { Z = 2.0f };
            shapeTurret.DrawVector3Quaternionfloatfloatfloat(p, Quaternion.Identity, sz, sz, sz * 0.25f);
            frame.EffectColor = new Vector4(1, 1, 1, 1);
            frame.BlurColor = new Vector4(0, 0, 0, 0.2f);
            frame.BlurThickness = 0.2f;
            shape.DrawVector3Quaternionfloatfloatfloat(p, Quaternion.Identity, sz, sz, sz * 0.25f);
            p = p with { X = p.X - 0.5f };
        }
    }

    public float Rank()
    {
        return baseRank + hyperRank;
    }

    public bool HasCollision()
    {
        return (restartCnt < 0);
    }

    public bool IsStarted()
    {
        return (restartCnt <= invincibleInterval);
    }

    public bool IsInGameover()
    {
        return (gameoverCnt > 0);
    }
}
