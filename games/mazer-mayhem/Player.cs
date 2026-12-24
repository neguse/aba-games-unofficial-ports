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
    // TODO(tcs): give random a value
    static Random random;
    public required MmFrame Frame;
    public required Field Field;
    public required Pad Pad;
    public required Stage Stage;
    public required WallPool Walls;
    // TODO(tcs): give balls a value
    BallPool balls;
    // TODO(tcs): give shots a value
    ShotPool shots;
    // TODO(tcs): give grenades a value
    GrenadePool grenades;
    public required BoardPool PlayerBoards;
    public required BoardPool BallBoards;
    // TODO(tcs): give bullets a value
    BulletPool bullets;
    public required ParticlePool Particles;
    public required Record Entry;
    public required Replay Replay;
    public required Sound Sound;
    public Vector3 storedPos = new Vector3 { };
    Vector2 storedPos2 = new Vector2 { };
    public float deg = 0;
    float tiresDeg = 0;
    Vector2 blurVel = new Vector2 { };
    public required BlurNormalTextureCubeListShape Shape;
    public required BlurNormalTextureCubeListShape ShapeTurret;
    public required BlurNormalTextureCubeListShape ShapeTires;
    Vector4 bv = new Vector4 { };
    int storedAreaX = 0;
    int storedAreaY = 0;
    Vector2 areaOfs = new Vector2 { };
    int fireCnt = 0;
    public int shotCnt = 0;
    public float cnt = 0;
    public required QuadListShape ShadowShape;
    Vector2 dashVel = new Vector2 { };
    public float dashCnt = 0;
    bool aPressed = false;
    float multiplier = 0;
    float baseMultiplier = 0;
    float bonusCnt = 0;
    public int score = 0;
    public int left = 0;
    int nextExtendScore = 0;
    int addedExtendScore = 0;
    public bool storedIsInHyper = false;
    int hyperStartCnt = 0;
    int bonusCntLength = 0;
    float baseRank = 0;
    float hyperRank = 0;
    public required QuadListShape StateShape;
    float restartCnt = 0;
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
    ReplayData replayData = new ReplayData { };
    // TODO(tcs): give replayDataEnumerator a value
    ReplayCursor replayDataEnumerator;
    public static void SetRandomSeed(Int32 s)
    {
        random = Random.Make(s);
    }

    public static Player Make(MmFrame frame, Field field, Pad pad, Stage stage, WallPool walls, BoardPool playerBoards, BoardPool ballBoards, ParticlePool particles, Record entry, Replay replay, Sound sound)
    {
        var shape = BlurNormalTextureCubeListShape.Make(frame);
        shape.BeginAdd(1);
        shape.AddVector3Vector3float((Vector3.Zero()).Copy(), new Vector3 { X = 0, Y = 0, Z = -1 }, 0.75f);
        shape.EndAdd();
        var shapeTurret = BlurNormalTextureCubeListShape.Make(frame);
        shapeTurret.BeginAdd(2);
        shapeTurret.AddVector3Vector3float(new Vector3 { X = 0, Y = 1.25f, Z = 0 }, new Vector3 { X = 0, Y = 0, Z = -1 }, 0.5f);
        shapeTurret.AddVector3Vector3float(new Vector3 { X = 0, Y = 2.25f, Z = 0 }, new Vector3 { X = 0, Y = 0, Z = -1 }, 0.5f);
        shapeTurret.EndAdd();
        var shapeTires = BlurNormalTextureCubeListShape.Make(frame);
        shapeTires.BeginAdd(4);
        shapeTires.AddVector3Vector3float(new Vector3 { X = 1.5f, Y = 1.5f, Z = 0 }, (Vector3.Zero()).Copy(), 0.5f);
        shapeTires.AddVector3Vector3float(new Vector3 { X = -1.5f, Y = 1.5f, Z = 0 }, (Vector3.Zero()).Copy(), 0.5f);
        shapeTires.AddVector3Vector3float(new Vector3 { X = -1.5f, Y = -1.5f, Z = 0 }, (Vector3.Zero()).Copy(), 0.5f);
        shapeTires.AddVector3Vector3float(new Vector3 { X = 1.5f, Y = -1.5f, Z = 0 }, (Vector3.Zero()).Copy(), 0.5f);
        shapeTires.EndAdd();
        var shadowShape = QuadListShape.Make(frame);
        shadowShape.Initializeintbytebytebytebyte(1, 0, 0, 0, 160);
        var stateShape = QuadListShape.Make(frame);
        stateShape.Initializeintbytebytebytebyte(512, 10, 10, 10, 255);
        return new Player
        {
            Frame = frame,
            Field = field,
            Pad = pad,
            Stage = stage,
            Walls = walls,
            PlayerBoards = playerBoards,
            BallBoards = ballBoards,
            Particles = particles,
            Entry = entry,
            Replay = replay,
            Sound = sound,
            Shape = shape,
            ShapeTurret = shapeTurret,
            ShapeTires = shapeTires,
            ShadowShape = shadowShape,
            StateShape = stateShape,
        };
    }

    public void SetParams(BallPool balls, BulletPool bullets, ShotPool shots, GrenadePool grenades)
    {
        this.balls = balls;
        this.bullets = bullets;
        this.shots = shots;
        this.grenades = grenades;
    }

    public void SetStartPos(int x, int y)
    {
        storedAreaX = x;
        storedAreaY = y;
        {
            storedPos2.X = Stage.AreaSize * storedAreaX * 2;
            storedPos.X = storedPos2.X;
        }

        {
            storedPos2.Y = Stage.AreaSize * storedAreaY * 2;
            storedPos.Y = storedPos2.Y;
        }
    }

    public void Start()
    {
        Field.Offset = (storedPos2).Copy();
        {
            areaOfs.Y = 0;
            areaOfs.X = areaOfs.Y;
        }

        deg = 0;
        tiresDeg = 0;
        Field.Deg = 0;
        cnt = 0;
        bonusCnt = 0;
        score = 0;
        {
            hyperRank = 0;
            baseRank = hyperRank;
        }

        Respawn();
        restartCnt = invincibleInterval;
        left = 2;
        {
            addedExtendScore = firstExtendScore;
            nextExtendScore = addedExtendScore;
        }

        bonusCntLength = 1;
        gameoverCnt = 0;
        turnMessageCnt = -300;
        hyperMessageCnt = -300;
        dashMessageCnt = -400;
        dashNumCnt = 5;
        StateShape.Clear();
        SetStartAreas();
        isInReplay = false;
    }

    void SetStartAreas()
    {
        Stage.AddAreas(storedAreaX - Stage.AreaCenterOffset, storedAreaY - Stage.AreaCenterOffset, Stage.AreaWidth, Stage.AreaWidth);
        Stage.SetFloorShape(storedAreaX, storedAreaY);
    }

    public void StartReplay()
    {
        isInReplay = true;
        replayDataEnumerator = Replay.GetEnumerator();
    }

    public void Respawn()
    {
        storedPos.Z = 24.0f;
        velZ = 0;
        {
            blurVel.Y = 0;
            blurVel.X = blurVel.Y;
        }

        {
            shotCnt = 0;
            fireCnt = shotCnt;
        }

        {
            dashVel.Y = 0;
            dashVel.X = dashVel.Y;
        }

        dashCnt = 0;
        aPressed = true;
        {
            baseMultiplier = 0;
            multiplier = baseMultiplier;
        }

        bonusCnt = 0;
        bonusCntLength = 1;
        storedIsInHyper = false;
        hyperStartCnt = 0;
        hyperRank = 0;
        {
            blinkInterval = 30;
            blinkCnt = blinkInterval;
        }

        hasShape = false;
    }

    public void Update()
    {
        if (SimulationTime.Variable)
        {
            if (isInReplay)
            {
                if (!replayDataEnumerator.MoveNext()) { Frame.StartTitle(); return; }
                replayData = replayDataEnumerator.Current();
            }
            else
            {
                replayData.Clear();
                replayData.Step = SimulationTime.Step;
                replayData.Seconds = Frame.StepSeconds;
                replayData.Emit = SimulationTime.Emit;
                replayData.Stick = Pad.ThumbStickLeft().Copy();
                replayData.LeftTrigger = Pad.ButtonL() ? 1 : Pad.LeftTrigger();
                replayData.RightTrigger = Pad.ButtonR() ? 1 : Pad.RightTrigger();
                replayData.ButtonA = Pad.ButtonA();
                Replay.Add(replayData);
            }
        }
        isPlayedBonusGetSe = false;
        if (gameoverCnt > 0)
        {
            gameoverCnt += SimulationTime.Step;
            if (gameoverCnt > 600)
            {
                RecordScore();
                Frame.StartTitle();
                return;
            }

            if (Pad.ButtonA() || Pad.ButtonStart())
            {
                if (!aPressed && gameoverCnt > 60 && !isInReplay)
                {
                    aPressed = true;
                    RecordScore();
                    Frame.StartTitle();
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

        Vector2 left = new Vector2 { };
        if (SimulationTime.Variable) left = replayData.Stick.Copy();
        else if (!isInReplay)
        {
            replayData.Clear();
            left = (Pad.ThumbStickLeft()).Copy();
            replayData.Stick = (left).Copy();
        }
        else
        {
            if (!replayDataEnumerator.MoveNext())
            {
                Frame.StartTitle();
                return;
            }

            replayData = (replayDataEnumerator.Current()).Copy();
            left = (replayData.Stick).Copy();
        }

        float turnSpeed = 0.025f;
        if (dashCnt > 0)
            turnSpeed += dashCnt * 0.005f;
        float trl = 0;
        float trr = 0;
        if (!isInReplay)
        {
            trl = Pad.LeftTrigger();
            trr = Pad.RightTrigger();
            if (Pad.ButtonL())
                trl = 1.0f;
            if (Pad.ButtonR())
                trr = 1.0f;
            replayData.LeftTrigger = trl;
            replayData.RightTrigger = trr;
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
        Vector2 vel = (Vector2.Transform((left).Copy(), (Matrix.CreateFromYawPitchRoll(0, 0, -deg)).Copy())).Copy();
        vel *= 0.5f;
        velZ -= 0.03f * SimulationTime.Step;
        storedPos.Z += velZ * SimulationTime.Step;
        if (storedPos.Z < 1.0f && velZ < 0)
        {
            storedPos.Z = 1.0f;
            velZ *= -0.6f;
        }

        dashCnt -= SimulationTime.Step;
        if (!storedIsInHyper && multiplier >= 1.0f)
        {
            if (trl > 0.75f && trr > 0.75f)
            {
                if (SimulationTime.Emit) hyperStartCnt++;
                if (hyperStartCnt >= 3)
                {
                    storedIsInHyper = true;
                    baseMultiplier = multiplier - (100.0f - multiplier);
                    Particle p = new Particle { };
                    Quaternion qd = new Quaternion { };
                    for (int i = 0; i < 3; i++)
                    {
                        for (int j = 0; j < 32; j++)
                        {
                            qd = (Quaternion.CreateFromAxisAngle(new Vector3 { X = 0, Y = 0, Z = -1 }, j * Math.PI * 2 / 32)).Copy();
                            p.SetFixed((storedPos).Copy(), (qd).Copy(), 0.05f * multiplier * i, 60, 0, 0, 0, 150, 250, 50, 0.5f);
                            _ = Particles.Add(p);
                        }
                    }

                    hyperStartCnt = 0;
                    bonusCntLength = GameMath.integer(multiplier);
                    bullets.ChangeToBonusInRange((storedPos).Copy(), multiplier * 0.5f);
                    hyperMessageCnt = 99999;
                    Sound.PlaySe("HyperStart");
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
            ba = Pad.ButtonA();
            replayData.ButtonA = ba;
            if (!SimulationTime.Variable) Replay.Add(replayData);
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
                    dashVel = (vel * 3).Copy();
                    Grenade g = new Grenade { };
                    g.Set((storedPos).Copy(), (vel).Copy(), deg);
                    _ = grenades.Add(g);
                    Sound.PlaySe("Dash");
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
        if (Walls.CheckHit((storedPos).Copy()))
        {
            vel.X += (storedPos.X - Walls.HitPos().X) * Walls.HitDistRatio() * 2;
            vel.Y += (storedPos.Y - Walls.HitPos().Y) * Walls.HitDistRatio() * 2;
            storedPos.Z += 0.1f * SimulationTime.Step;
        }

        Vector2 pp2 = (storedPos2).Copy();
        storedPos.X += vel.X * SimulationTime.Step;
        storedPos.Y += vel.Y * SimulationTime.Step;
        Vector3 v = Vector3.FromVector2((vel).Copy(), 0);
        Stage.CheckWallHit(storedPos, v);
        storedPos2.X = storedPos.X;
        storedPos2.Y = storedPos.Y;
        areaOfs += (storedPos2 - pp2);
        bool isAreaChenged = false;
        if (areaOfs.X <= -Stage.AreaSize)
        {
            areaOfs.X += Stage.AreaSize * 2;
            storedAreaX--;
            Stage.AddAreas(storedAreaX - Stage.AreaCenterOffset, storedAreaY - Stage.AreaCenterOffset, 1, Stage.AreaWidth);
            Stage.RemoveAreas(storedAreaX + Stage.AreaCenterOffset + 1, storedAreaY - Stage.AreaCenterOffset, 1, Stage.AreaWidth);
            isAreaChenged = true;
        }
        else if (areaOfs.X >= Stage.AreaSize)
        {
            areaOfs.X -= Stage.AreaSize * 2;
            storedAreaX++;
            Stage.AddAreas(storedAreaX + Stage.AreaCenterOffset, storedAreaY - Stage.AreaCenterOffset, 1, Stage.AreaWidth);
            Stage.RemoveAreas(storedAreaX - Stage.AreaCenterOffset - 1, storedAreaY - Stage.AreaCenterOffset, 1, Stage.AreaWidth);
            isAreaChenged = true;
        }

        if (areaOfs.Y <= -Stage.AreaSize)
        {
            areaOfs.Y += Stage.AreaSize * 2;
            storedAreaY--;
            Stage.AddAreas(storedAreaX - Stage.AreaCenterOffset, storedAreaY - Stage.AreaCenterOffset, Stage.AreaWidth, 1);
            Stage.RemoveAreas(storedAreaX - Stage.AreaCenterOffset, storedAreaY + Stage.AreaCenterOffset + 1, Stage.AreaWidth, 1);
            isAreaChenged = true;
        }
        else if (areaOfs.Y >= Stage.AreaSize)
        {
            areaOfs.Y -= Stage.AreaSize * 2;
            storedAreaY++;
            Stage.AddAreas(storedAreaX - Stage.AreaCenterOffset, storedAreaY + Stage.AreaCenterOffset, Stage.AreaWidth, 1);
            Stage.RemoveAreas(storedAreaX - Stage.AreaCenterOffset, storedAreaY - Stage.AreaCenterOffset - 1, Stage.AreaWidth, 1);
            isAreaChenged = true;
        }

        if (isAreaChenged)
            Stage.SetFloorShape(storedAreaX, storedAreaY);
        Field.SetOffset((storedPos2).Copy(), deg);
        blurVel += (vel - blurVel) * SimulationTime.Blend(0.1f);
        if (SimulationTime.Emit) fireCnt--;
        if (SimulationTime.Emit && fireCnt <= 0 && ba && storedPos.Z < 10.0f)
        {
            float od = (shotCnt % 8) * 0.05f * ((shotCnt % 2) * 2 - 1);
            Fire(deg - od / 4);
            Fire(deg + od);
            shotCnt++;
            fireCnt += fireInterval;
            if (storedIsInHyper)
                Sound.PlaySe("ShotHyper");
            else
                Sound.PlaySe("Shot");
        }

        cnt += SimulationTime.Step;
        turnMessageCnt += SimulationTime.Step;
        baseRank += 0.001f * SimulationTime.Step;
        if (storedIsInHyper)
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
            if (bullets.CheckHit((storedPos2).Copy(), collisionWidth))
            {
                Destroy();
                return;
            }
        }
    }

    public void EndHyperMode()
    {
        multiplier = 0;
        storedIsInHyper = false;
        hyperRank = 0;
    }

    public void Destroy()
    {
        bullets.RemoveAll();
        Quaternion qd = new Quaternion { };
        Particle p = new Particle { };
        for (int i = 0; i < 32; i++)
        {
            qd = (Quaternion.CreateFromYawPitchRoll(random.NextDouble() * Math.PI * 2, random.NextDouble() * Math.PI * 2, random.NextDouble() * Math.PI * 2)).Copy();
            for (int j = 0; j < 2; j++)
            {
                p.Set((storedPos).Copy(), (qd).Copy(), 1, 30, 200, 200, 200, 0, 0, 0, 1.0f);
                _ = Particles.AddForced(p);
            }

            for (int j = 0; j < 6; j++)
            {
                p.Set((storedPos).Copy(), (qd).Copy(), 3, 90, 250, 0, 0, 250, 200, 0, 0.33f);
                _ = Particles.AddForced(p);
            }
        }

        Respawn();
        left--;
        restartCnt = invincibleInterval + restartInterval;
        Sound.PlaySe("PlayerDestroyed");
        if (left < 0)
            StartGameover();
    }

    void StartGameover()
    {
        gameoverCnt = 1;
        Frame.StartGameover();
    }

    void RecordScore()
    {
        if (!isInReplay)
            Entry.RecordScore(score);
    }

    public void UpdateStateShape()
    {
        if (isInReplay)
            return;
        StateShape.BeginAdd();
        _ = Letter.DrawQuadListShapeintintfloatfloatfloat(StateShape, score, 9, 1.75f, 1.5f, 0.1f);
        float sz = 1.0f + bonusCnt * 0.01f;
        if (!storedIsInHyper && multiplier < 100.0f)
            sz *= 0.5f;
        float x = Letter.DrawQuadListShapeintintfloatfloatfloat(StateShape, GameMath.integer(multiplier), 3, 1.7f, -1.7f, 0.15f * sz);
        if (storedIsInHyper)
            _ = Letter.DrawQuadListShapestringfloatfloatfloat(StateShape, "x", x - sz * 0.12f, -1.7f, 0.07f * sz);
        _ = Letter.DrawQuadListShapeintfloatfloatfloat(StateShape, GameMath.integer((Rank() * 100)), 1.75f, 1.15f, 0.03f);
        _ = Letter.DrawQuadListShapeintintfloatfloatfloat(StateShape, nextExtendScore, 9, 1.75f, 1.35f, 0.05f);
        if (gameoverCnt > 30)
        {
            _ = Letter.DrawQuadListShapestringfloatfloatfloat(StateShape, "game over", -0.7f, 0, 0.08f);
        }
        else
        {
            if (turnMessageCnt >= 0 && turnMessageCnt < 240)
            {
                _ = Letter.DrawQuadListShapestringfloatfloatfloat(StateShape, "push      or      to turn", -1.0f, 0, 0.04f);
                _ = Letter.DrawQuadListShapestringfloatfloatfloat(StateShape, "ls", -0.64f, 0, 0.08f);
                _ = Letter.DrawQuadListShapestringfloatfloatfloat(StateShape, "rs", 0, 0, 0.08f);
            }

            if (hyperMessageCnt >= 0 && hyperMessageCnt < 240)
            {
                _ = Letter.DrawQuadListShapestringfloatfloatfloat(StateShape, "hold      and      to enter hyper mode", -1.35f, 0, 0.04f);
                _ = Letter.DrawQuadListShapestringfloatfloatfloat(StateShape, "ls", -0.95f, 0, 0.08f);
                _ = Letter.DrawQuadListShapestringfloatfloatfloat(StateShape, "rs", -0.22f, 0, 0.08f);
            }

            if (dashMessageCnt >= 0 && dashMessageCnt < 240)
            {
                _ = Letter.DrawQuadListShapestringfloatfloatfloat(StateShape, "tap   to dash", -0.6f, 0.5f, 0.04f);
                _ = Letter.DrawQuadListShapestringfloatfloatfloat(StateShape, "a", -0.34f, 0.5f, 0.08f);
            }
        }

        if (Frame.PauseCnt() >= 0 && (Frame.PauseCnt() % 60 < 30))
            _ = Letter.DrawQuadListShapestringfloatfloatfloat(StateShape, "pause", -0.2f, -1.5f, 0.05f);
        StateShape.EndAdd();
    }

    void Fire(float d)
    {
        Shot s = new Shot { };
        s.Set((storedPos).Copy(), d, shotSpeed);
        _ = shots.Add(s);
    }

    public void GetBonus(Vector3 p)
    {
        multiplier += 1.0f;
        if (!storedIsInHyper)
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
        b.Set((p).Copy(), (p.X - storedPos.X) * 0.1f, (p.Y - storedPos.Y) * 0.1f, 1.0f);
        QuadListShape s = PlayerBoards.GetShape(PlayerBoards.NextId());
        s.BeginAdd();
        float lx = Letter.DrawQuadListShapeintfloatfloatfloat(s, GameMath.integer(multiplier), 0, 0, 1.0f);
        s.EndAdd();
        b.Shape = s;
        _ = PlayerBoards.AddForced(b);
        if (!isPlayedBonusGetSe)
        {
            isPlayedBonusGetSe = true;
            Sound.PlaySe("Bonus");
        }
    }

    public void AddScoreint(int sc)
    {
        if (gameoverCnt > 0)
            return;
        if (storedIsInHyper)
            score += sc * GameMath.integer(multiplier);
        else
            score += sc;
        if (score >= nextExtendScore)
        {
            if (left < maxLeft)
            {
                left++;
                Sound.PlaySe("Extend");
            }

            addedExtendScore += firstExtendScore;
            nextExtendScore += addedExtendScore;
        }
    }

    public void AddScoreintVector3(int sc, Vector3 p)
    {
        AddScoreint(sc);
        if (!storedIsInHyper)
            return;
        Board b = new Board { };
        b.Set((p).Copy(), (storedPos.X - p.X) * 0.03f, (storedPos.Y - p.Y) * 0.03f, 0.3f);
        QuadListShape s = BallBoards.GetShape(BallBoards.NextId());
        s.BeginAdd();
        float lx = Letter.DrawQuadListShapeintfloatfloatfloat(s, GameMath.integer(multiplier), 0, 0, 2.0f);
        _ = Letter.DrawQuadListShapestringfloatfloatfloat(s, "x", lx - 0.9f, 0, 1.0f);
        s.EndAdd();
        b.Shape = s;
        _ = BallBoards.AddForced(b);
    }

    public void Draw()
    {
        bv.X = blurVel.X;
        bv.Y = blurVel.Y;
        float br = 5;
        if (dashCnt > 0)
            br += dashCnt;
        // TODO(tcs): Velocity is a method now: set it with a method of its own
        Frame.Velocity() = (bv * br).Copy();
        if (!hasShape)
            return;
        if (storedIsInHyper && (cnt % 2) < 1)
        {
            // TODO(tcs): EffectColor is a method now: set it with a method of its own
            Frame.EffectColor() = new Vector4 { X = 1, Y = 0.5f, Z = 0.5f, W = 1 };
            // TODO(tcs): BlurColor is a method now: set it with a method of its own
            Frame.BlurColor() = new Vector4 { X = 1.0f, Y = 0.5f, Z = 0.5f, W = 0.2f };
        }
        else
        {
            // TODO(tcs): EffectColor is a method now: set it with a method of its own
            Frame.EffectColor() = new Vector4 { X = 1, Y = 1, Z = 1, W = 1 };
            // TODO(tcs): BlurColor is a method now: set it with a method of its own
            Frame.BlurColor() = new Vector4 { X = 0, Y = 0, Z = 0, W = 0.2f };
        }

        // TODO(tcs): BlurThickness is a method now: set it with a method of its own
        Frame.BlurThickness() = 0.2f;
        Shape.DrawDeg((storedPos).Copy(), deg);
        // TODO(tcs): EffectColor is a method now: set it with a method of its own
        Frame.EffectColor() = new Vector4 { X = 1, Y = 0.5f, Z = 0.5f, W = 1 };
        // TODO(tcs): BlurColor is a method now: set it with a method of its own
        Frame.BlurColor() = new Vector4 { X = 0, Y = 0, Z = 0, W = 0.6f };
        // TODO(tcs): BlurThickness is a method now: set it with a method of its own
        Frame.BlurThickness() = 0.1f;
        ShapeTurret.DrawDeg((storedPos).Copy(), deg);
        Vector3 tp = (storedPos).Copy();
        tp.X -= blurVel.X;
        tp.Y -= blurVel.Y;
        tp.Z -= 1.0f + Math.Sin((cnt % 120) * (Math.PI * 2 / 60)) * 0.5f;
        ShapeTires.DrawDeg((tp).Copy(), tiresDeg);
    }

    public void DrawState()
    {
        if (isInReplay)
            return;
        StateShape.DrawVector3((Vector3.Zero()).Copy());
        Frame.ChangeTechnique("BlurTech");
        // TODO(tcs): Velocity is a method now: set it with a method of its own
        Frame.Velocity() = (Vector4.Zero()).Copy();
        Vector3 p = new Vector3 { };
        p.X = 3.2f;
        p.Y = -2.4f;
        float sz = 0.08f;
        for (int i = 0; i < left; i++)
        {
            // TODO(tcs): EffectColor is a method now: set it with a method of its own
            Frame.EffectColor() = new Vector4 { X = 1, Y = 0.5f, Z = 0.5f, W = 1 };
            // TODO(tcs): BlurColor is a method now: set it with a method of its own
            Frame.BlurColor() = new Vector4 { X = 0, Y = 0, Z = 0, W = 0.6f };
            // TODO(tcs): BlurThickness is a method now: set it with a method of its own
            Frame.BlurThickness() = 0.1f;
            p.Z = -sz * 0.25f + 2.0f;
            ShapeTires.DrawVector3Quaternionfloatfloatfloat((p).Copy(), (Quaternion.Identity()).Copy(), sz, sz, sz * 0.25f);
            p.Z = 2.0f;
            ShapeTurret.DrawVector3Quaternionfloatfloatfloat((p).Copy(), (Quaternion.Identity()).Copy(), sz, sz, sz * 0.25f);
            // TODO(tcs): EffectColor is a method now: set it with a method of its own
            Frame.EffectColor() = new Vector4 { X = 1, Y = 1, Z = 1, W = 1 };
            // TODO(tcs): BlurColor is a method now: set it with a method of its own
            Frame.BlurColor() = new Vector4 { X = 0, Y = 0, Z = 0, W = 0.2f };
            // TODO(tcs): BlurThickness is a method now: set it with a method of its own
            Frame.BlurThickness() = 0.2f;
            Shape.DrawVector3Quaternionfloatfloatfloat((p).Copy(), (Quaternion.Identity()).Copy(), sz, sz, sz * 0.25f);
            p.X -= 0.5f;
        }
    }

    public Vector3 Pos()
    {
        return (storedPos).Copy();
    }

    public Vector2 Pos2()
    {
        return (storedPos2).Copy();
    }

    public bool IsInHyper()
    {
        return storedIsInHyper;
    }

    public int AreaX()
    {
        return storedAreaX;
    }

    public int AreaY()
    {
        return storedAreaY;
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
