// Copyright 2004 Kenta Cho. Some rights reserved.
using Lub;

class Ship : BulletTarget
{
    public const float IN_SIGHT_DEPTH_DEFAULT = 35;
    public const float RELPOS_MAX_Y = 10;
    public const int GRADE_NUM = 3;
    public static List<string> GRADE_LETTER = [
        "N",
        "H",
        "E"
    ];
    public static List<string> GRADE_STR = [
        "NORMAL",
        "HARD",
        "EXTREME"
    ];
    public static bool replayMode = false;
    public static bool cameraMode = false;
    public static bool drawFrontMode = false;
    public bool isGameOver = false;
    public const int RESTART_CNT = 268;
    public const int INVINCIBLE_CNT = 228;
    public const float HIT_WIDTH = 0.00025f;
    public const float EYE_HEIGHT = 0.8f;
    public const float LOOKAT_HEIGHT = 0.9f;
    public required Rand rand;
    public required RecordablePad pad;
    public required Tunnel tunnel;
    // TODO(tcs): give shots a value
    public ShotPool shots;
    // TODO(tcs): give particles a value
    public ParticlePool particles;
    // TODO(tcs): give gameState a value
    public InGameState gameState;
    public required Vector _pos;
    public required Vector _relPos;
    public required Vector _eyePos;
    public required Vector rocketPos;
    public float d1 = 0;
    public float d2 = 0;
    public int grade = 0;
    public float nextStarAppDist = 0;
    public required Vector starPos;
    public int lap = 0;
    public static List<float> SPEED_DEFAULT = [0.4f, 0.6f, 0.8f];
    public static List<float> SPEED_MAX = [0.8f, 1.2f, 1.6f];
    public static List<float> ACCEL_RATIO = [0.002f, 0.003f, 0.004f];
    public float targetSpeed = 0;
    public float _speed = 0;
    public float _inSightDepth = 0;
    public static List<float> BANK_MAX_DEFAULT = [0.8f, 1.0f, 1.2f];
    public const float OUT_OF_COURSE_BANK = 1.0f;
    public const float RELPOS_Y_MOVE = 0.1f;
    public float bank = 0;
    public float bankMax = 0;
    public float tunnelOfs = 0;
    public required Vector3 pos3;
    public required ShipShape _shape;
    public required Vector3 epos;
    // TODO(tcs): give chargingShot a value
    public Shot chargingShot;
    public const int FIRE_INTERVAL = 2;
    public const int STAR_SHELL_INTERVAL = 7;
    public float regenerativeCharge = 0;
    public float fireCnt = 0;
    public const float GUNPOINT_WIDTH = 0.05f;
    public int fireShotCnt = 0;
    public float sideFireCnt = 0;
    public int sideFireShotCnt = 0;
    public Vector gunpointPos = new Vector { };
    public int rank = 0;
    public int bossAppRank = 0;
    public int bossAppNum = 0;
    public int zoneEndRank = 0;
    public bool _inBossMode = false;
    public bool _isBossModeEnd = false;
    public float cnt = 0;
    public float screenShakeCnt = 0;
    public float screenShakeIntense = 0;
    // TODO(tcs): give camera a value
    public Camera camera;
    public bool btnPressed = false;
    public static Ship Make(RecordablePad pad, Tunnel tunnel)
    {
        var ship = new Ship
        {
            rand = new Rand { },
            pad = pad,
            tunnel = tunnel,
            _pos = new Vector { },
            _relPos = new Vector { },
            _eyePos = new Vector { },
            rocketPos = new Vector { },
            starPos = new Vector { },
            pos3 = new Vector3 { },
            epos = new Vector3 { },
            _shape = ShipShape.Make(1),
        };
        ship.shape().create(ShipShapeType.SMALL);
        ship.gunpointPos = new Vector { };
        ship.camera = Camera.Make(ship);
        drawFrontMode = true;
        cameraMode = true;
        return ship;
    }

    public void setParticles(ParticlePool particles)
    {
        this.particles = particles;
    }

    public void setShots(ShotPool shots)
    {
        this.shots = shots;
    }

    public void setGameState(InGameState gameState)
    {
        this.gameState = gameState;
    }

    public void start(int grd, int seed)
    {
        rand.setSeed(seed);
        grade = grd;
        tunnelOfs = 0;
        {
            _pos.y = 0;
            _pos.x = _pos.y;
        }

        {
            _relPos.y = 0;
            _relPos.x = _relPos.y;
        }

        {
            _eyePos.y = 0;
            _eyePos.x = _eyePos.y;
        }

        bank = 0;
        _speed = 0;
        {
            d2 = 0;
            d1 = d2;
        }

        cnt = -INVINCIBLE_CNT;
        {
            sideFireShotCnt = 0;
            fireShotCnt = sideFireShotCnt;
        }

        _inSightDepth = IN_SIGHT_DEPTH_DEFAULT;
        rank = 0;
        bankMax = BANK_MAX_DEFAULT[grade];
        nextStarAppDist = 0;
        lap = 1;
        isGameOver = false;
        restart();
        if (replayMode)
            camera.start();
        btnPressed = true;
    }

    public void restart()
    {
        targetSpeed = 0;
        fireCnt = 0;
        sideFireCnt = 99999;
        if ((chargingShot != null))
        {
            chargingShot.remove();
            chargingShot = null;
        }

        regenerativeCharge = 0;
    }

    public void close()
    {
        _shape.close();
    }

    public void move()
    {
        cnt += SimulationTime.Step;
        int btn = 0;
        int dir = 0;
        if (!(replayMode))
        {
            btn = pad.getButtonState();
            dir = pad.getDirState();
            pad.record();
        }
        else
        {
            int ps = pad.replay();
            if (ps == RecordablePad.REPLAY_END)
            {
                ps = 0;
                isGameOver = true;
            }

            dir = ps & (PadDir.UP | PadDir.DOWN | PadDir.LEFT | PadDir.RIGHT);
            btn = ps & PadButton.ANY;
        }

        if (btnPressed)
        {
            if ((btn != 0))
                btn = 0;
            else
                btnPressed = false;
        }

        if (isGameOver)
        {
            {
                dir = 0;
                btn = dir;
            }

            _speed = _speed * SimulationTime.Decay(0.9f);
            clearVisibleBullets();
            if (cnt < -INVINCIBLE_CNT)
                cnt = -RESTART_CNT;
        }
        else if (cnt < -INVINCIBLE_CNT)
        {
            {
                dir = 0;
                btn = dir;
            }

            _relPos.y = _relPos.y * SimulationTime.Decay(0.99f);
            clearVisibleBullets();
        }

        float aimSpeed = targetSpeed;
        if (((btn & PadButton.B) != 0))
        {
            aimSpeed = aimSpeed * (0.5f);
        }
        else
        {
            float chargeAcceleration = regenerativeCharge * SimulationTime.Blend(0.1f);
            _speed = _speed + (chargeAcceleration);
            aimSpeed = aimSpeed + (chargeAcceleration);
            regenerativeCharge = regenerativeCharge - (chargeAcceleration);
        }

        if (_speed < aimSpeed)
        {
            _speed = _speed + ((aimSpeed - _speed) * SimulationTime.Blend(0.015f));
        }
        else
        {
            if (((btn & PadButton.B) != 0))
                regenerativeCharge = regenerativeCharge - ((aimSpeed - _speed) * SimulationTime.Blend(0.05f));
            _speed = _speed + ((aimSpeed - _speed) * SimulationTime.Blend(0.05f));
        }

        _pos.y = _pos.y + (_speed * SimulationTime.Step);
        tunnelOfs = tunnelOfs + (_speed * SimulationTime.Step);
        int tmv = GameMath.integer(tunnelOfs);
        tunnel.goToNextSlice(tmv);
        addScore(tmv);
        tunnelOfs = _pos.y - GameMath.integer(_pos.y);
        if (pos().y >= tunnel.getTorusLength())
        {
            // TODO(tcs): pos is a method now: set it with a method of its own
            pos().y = pos().y - (tunnel.getTorusLength());
            lap++;
        }

        tunnel.setShipPos(_relPos.x, tunnelOfs, _pos.y);
        tunnel.setSlices();
        tunnel.setSlicesBackward();
        Vector3 sp = tunnel.getPos_1_Vector(_relPos);
        pos3.x = sp.x;
        pos3.y = sp.y;
        pos3.z = sp.z;
        if (SimulationTime.Variable)
        {
            float targetBank = (dir & PadDir.LEFT) != 0 ? bankMax : (dir & PadDir.RIGHT) != 0 ? -bankMax : 0;
            bank = SimulationTime.FollowAndDecay(bank, targetBank, targetBank == 0 ? 0 : 0.1f, 0.9f);
        }
        else
        {
            if (((dir & PadDir.RIGHT) != 0)) bank = bank + ((-bankMax - bank) * 0.1f);
            if (((dir & PadDir.LEFT) != 0)) bank = bank + ((bankMax - bank) * 0.1f);
        }
        bool overAccel = false;
        if (((dir & PadDir.UP) != 0))
        {
            if (_relPos.y < RELPOS_MAX_Y)
            {
                _relPos.y = _relPos.y + (RELPOS_Y_MOVE * SimulationTime.Step);
            }
            else
            {
                targetSpeed = targetSpeed + (ACCEL_RATIO[grade] * SimulationTime.Step);
                if (((!(((btn & PadButton.B) != 0))) && (!(_inBossMode))) && (!(_isBossModeEnd)))
                    overAccel = true;
            }
        }

        if ((((dir & PadDir.DOWN) != 0)) && (_relPos.y > 0))
            _relPos.y = _relPos.y - (RELPOS_Y_MOVE * SimulationTime.Step);
        float acc = _relPos.y * (SPEED_MAX[grade] - SPEED_DEFAULT[grade]) / RELPOS_MAX_Y + SPEED_DEFAULT[grade];
        if (overAccel)
            targetSpeed = targetSpeed + ((acc - targetSpeed) * SimulationTime.Blend(0.001f));
        else if (targetSpeed < acc)
            targetSpeed = targetSpeed + ((acc - targetSpeed) * SimulationTime.Blend(0.005f));
        else
            targetSpeed = targetSpeed + ((acc - targetSpeed) * SimulationTime.Blend(0.03f));
        _inSightDepth = IN_SIGHT_DEPTH_DEFAULT * (1 + _relPos.y / RELPOS_MAX_Y);
        if (_speed > SPEED_MAX[grade])
            _inSightDepth = _inSightDepth + (IN_SIGHT_DEPTH_DEFAULT * (_speed - SPEED_MAX[grade]) / SPEED_MAX[grade] * 3.0f);
        if (!SimulationTime.Variable) bank = bank * 0.9f;
        _pos.x = _pos.x + (bank * 0.08f * (SliceState.DEFAULT_RAD / tunnel.getRadius(_relPos.y)) * SimulationTime.Step);
        if (_pos.x < 0)
            _pos.x = _pos.x + (Math.PI * 2);
        else if (_pos.x >= Math.PI * 2)
            _pos.x = _pos.x - (Math.PI * 2);
        _relPos.x = _pos.x;
        float ox = _relPos.x - _eyePos.x;
        if (ox > Math.PI)
            ox = ox - (Math.PI * 2);
        else if (ox < -Math.PI)
            ox = ox + (Math.PI * 2);
        _eyePos.x = _eyePos.x + (ox * SimulationTime.Blend(0.1f));
        if (_eyePos.x < 0)
            _eyePos.x = _eyePos.x + (Math.PI * 2);
        else if (_eyePos.x >= Math.PI * 2)
            _eyePos.x = _eyePos.x - (Math.PI * 2);
        Slice sl = tunnel.getSlice(_relPos.y);
        float co = tunnel.checkInCourse(_relPos);
        if (co != 0)
        {
            float bm = (-OUT_OF_COURSE_BANK * co - bank) * 0.075f;
            if (bm > 1)
                bm = 1;
            else if (bm < -1)
                bm = -1;
            _speed = _speed * SimulationTime.Decay(1 - GameMath.fabs(bm));
            bank = bank + (bm * SimulationTime.Step);
            float lo = GameMath.fabs(pos().x - sl.getLeftEdgeDeg());
            if (lo > Math.PI)
                lo = Math.PI * 2 - lo;
            float ro = GameMath.fabs(pos().x - sl.getRightEdgeDeg());
            if (ro > Math.PI)
                ro = Math.PI * 2 - ro;
            // TODO(tcs): pos is a method now: set it with a method of its own
            if (lo > ro)
                pos().x = sl.getRightEdgeDeg();
            else
                pos().x = sl.getLeftEdgeDeg();
            _relPos.x = _pos.x;
        }

        d1 = d1 + ((sl.d1() - d1) * SimulationTime.Blend(0.05f));
        d2 = d2 + ((sl.d2() - d2) * SimulationTime.Blend(0.05f));
        if (((btn & PadButton.B) != 0))
        {
            if (!((chargingShot != null)))
            {
                chargingShot = shots.getInstanceForced();
                chargingShot.set_3(true);
            }
        }
        else
        {
            if ((chargingShot != null))
            {
                chargingShot.release();
                chargingShot = null;
            }

            if (((btn & PadButton.A) != 0))
            {
                if (fireCnt <= 0)
                {
                    fireCnt = SimulationTime.Repeat(fireCnt, FIRE_INTERVAL);
                    Shot shot = shots.getInstance();
                    if ((shot != null))
                    {
                        if ((fireShotCnt % STAR_SHELL_INTERVAL) == 0)
                            shot.set_3(false, true);
                        else
                            shot.set_3();
                        gunpointPos.x = _relPos.x + GUNPOINT_WIDTH * ((fireShotCnt % 2) * 2 - 1);
                        gunpointPos.y = _relPos.y;
                        shot.update(gunpointPos);
                        fireShotCnt++;
                    }
                }

                if (sideFireCnt <= 0)
                {
                    sideFireCnt = SimulationTime.Repeat(sideFireCnt, 99999);
                    Shot shot = shots.getInstance();
                    if ((shot != null))
                    {
                        float sideFireDeg = (speed() - SPEED_DEFAULT[grade]) / (SPEED_MAX[grade] - SPEED_DEFAULT[grade]) * 0.1f;
                        if (sideFireDeg < 0.01f)
                            sideFireDeg = 0.01f;
                        float d = sideFireDeg * (sideFireShotCnt % 5) * 0.2f;
                        if ((sideFireShotCnt % 2) == 1)
                            d = -d;
                        if ((sideFireShotCnt % STAR_SHELL_INTERVAL) == 0)
                            shot.set_3(false, true, d);
                        else
                            shot.set_3(false, false, d);
                        gunpointPos.x = _relPos.x + GUNPOINT_WIDTH * ((fireShotCnt % 2) * 2 - 1);
                        gunpointPos.y = _relPos.y;
                        shot.update(gunpointPos);
                        sideFireShotCnt++;
                    }
                }
            }
        }

        if (fireCnt > 0)
            fireCnt -= SimulationTime.Step;
        int ssc = 99999;
        if (speed() > SPEED_DEFAULT[grade] * 1.33f)
        {
            ssc = GameMath.integer((100000 / ((speed() - SPEED_DEFAULT[grade] * 1.33f) * 99999 / (SPEED_MAX[grade] - SPEED_DEFAULT[grade]) + 1)));
        }

        if (sideFireCnt > ssc)
            sideFireCnt = ssc;
        if (sideFireCnt > 0)
            sideFireCnt -= SimulationTime.Step;
        rocketPos.x = _relPos.x - bank * 0.1f;
        rocketPos.y = _relPos.y;
        if ((chargingShot != null))
            chargingShot.update(rocketPos);
        if (cnt >= -INVINCIBLE_CNT)
            shape().addParticles(rocketPos, particles);
        if (SimulationTime.Emit) nextStarAppDist -= speed();
        if (nextStarAppDist <= 0)
        {
            for (int i = 0; i < 5; i++)
            {
                Particle pt = particles.getInstance();
                if (!((pt != null)))
                    break;
                starPos.x = relPos().x + rand.nextSignedFloat(Math.PI / 2) + Math.PI;
                starPos.y = 32;
                pt.set_12(starPos, -8 - rand.nextFloat(56), Math.PI, 0, 0, 0.6f, 0.7f, 0.9f, 100, ParticlePType.STAR);
            }

            nextStarAppDist = 1;
        }

        if (screenShakeCnt > 0)
            screenShakeCnt -= SimulationTime.Step;
        if (replayMode)
            camera.move();
    }

    public void addBoostParticles(int n, float sp)
    {
        for (int i = 0; i < n; i++)
        {
            Particle pt = particles.getInstanceForced();
            pt.set_12(relPos(), 1, rand.nextSignedFloat(Math.PI * 0.01f), 0, sp + rand.nextSignedFloat(0.25f), 0.9f, 0.5f, 1.0f);
        }
    }

    public Vector getTargetPos()
    {
        return _relPos;
    }

    public List<float> setEyepos()
    {
        float scale = 1;
        float ex = 0;
        float ey = 0;
        float ez = 0;
        float lx = 0;
        float ly = 0;
        float lz = 0;
        float deg = 0;
        if ((!(replayMode)) || (!(cameraMode)))
        {
            epos.x = _eyePos.x;
            epos.y = -1.1f;
            epos.y = epos.y + (_relPos.y * 0.3f);
            epos.z = 30.0f;
            Vector3 ep3 = tunnel.getPos_1_Vector3(epos);
            ex = ep3.x;
            ey = ep3.y;
            ez = ep3.z;
            epos.x = _eyePos.x;
            epos.y = epos.y + (6.0f);
            epos.y = epos.y + (_relPos.y * 0.3f);
            epos.z = 0;
            Vector3 lp3 = tunnel.getPos_1_Vector3(epos);
            lx = lp3.x;
            ly = lp3.y;
            lz = lp3.z;
            deg = _eyePos.x;
        }
        else
        {
            Vector3 ep3 = tunnel.getPos_1_Vector3(camera.cameraPos());
            ex = ep3.x;
            ey = ep3.y;
            ez = ep3.z;
            Vector3 lp3 = tunnel.getPos_1_Vector3(camera.lookAtPos());
            lx = lp3.x;
            ly = lp3.y;
            lz = lp3.z;
            deg = camera.deg();
            scale = 1 / camera.zoom();
        }

        if (screenShakeCnt > 0)
        {
            float mx = rand.nextSignedFloat(screenShakeIntense * (screenShakeCnt + 6));
            float my = rand.nextSignedFloat(screenShakeIntense * (screenShakeCnt + 6));
            float mz = rand.nextSignedFloat(screenShakeIntense * (screenShakeCnt + 6));
            ex = ex + (mx);
            ey = ey + (my);
            ez = ez + (mz);
            lx = lx + (mx);
            ly = ly + (my);
            lz = lz + (mz);
        }

        return Transform.LookAt(Transform.Perspective(10000, scale), ex, ey, ez, lx, ly, lz, GameMath.sin(deg), -GameMath.cos(deg), 0);
    }

    public void setScreenShake(int cnt, float its)
    {
        screenShakeCnt = cnt;
        screenShakeIntense = its;
    }

    public bool checkBulletHit(Vector p, Vector pp)
    {
        if (cnt <= 0)
            return false;
        float bmvx = 0;
        float bmvy = 0;
        float inaa = 0;
        bmvx = pp.x;
        bmvy = pp.y;
        bmvx = bmvx - (p.x);
        bmvy = bmvy - (p.y);
        if (bmvx > Math.PI)
            bmvx = bmvx - (Math.PI * 2);
        else if (bmvx < -Math.PI)
            bmvx = bmvx + (Math.PI * 2);
        inaa = bmvx * bmvx + bmvy * bmvy;
        if (inaa > 0.00001f)
        {
            float sofsx = 0;
            float sofsy = 0;
            float inab = 0;
            float hd = 0;
            sofsx = _relPos.x;
            sofsy = _relPos.y;
            sofsx = sofsx - (p.x);
            sofsy = sofsy - (p.y);
            if (sofsx > Math.PI)
                sofsx = sofsx - (Math.PI * 2);
            else if (sofsx < -Math.PI)
                sofsx = sofsx + (Math.PI * 2);
            inab = bmvx * sofsx + bmvy * sofsy;
            if ((inab >= 0) && (inab <= inaa))
            {
                hd = sofsx * sofsx + sofsy * sofsy - inab * inab / inaa;
                if ((hd >= 0) && (hd <= HIT_WIDTH))
                {
                    destroyed();
                    return true;
                }
            }
        }

        return false;
    }

    public void destroyed()
    {
        if (cnt <= 0)
            return;
        for (int i = 0; i < 256; i++)
        {
            Particle pt = particles.getInstanceForced();
            pt.set_12(relPos(), 1, rand.nextSignedFloat(Math.PI / 8), rand.nextSignedFloat(2.5f), 0.5f + rand.nextFloat(1), 1, 0.2f + rand.nextFloat(0.8f), 0.2f, 32);
        }

        gameState.shipDestroyed();
        SoundManager.playSe("myship_dest.wav");
        setScreenShake(32, 0.05f);
        restart();
        cnt = -RESTART_CNT;
    }

    public bool hasCollision()
    {
        if (cnt < -INVINCIBLE_CNT)
            return false;
        else
            return true;
    }

    public void rankUp(bool isBoss)
    {
        if ((((_inBossMode) && (!(isBoss)))) || (isGameOver))
            return;
        if (_inBossMode)
        {
            bossAppNum--;
            if (bossAppNum <= 0)
            {
                rank++;
                gameState.gotoNextZone();
                _inBossMode = false;
                _isBossModeEnd = true;
                bossAppRank = 9999999;
                return;
            }
        }

        rank++;
        if (rank >= bossAppRank)
            _inBossMode = true;
    }

    public void gotoNextZoneForced()
    {
        bossAppNum = 0;
        _inBossMode = false;
        _isBossModeEnd = true;
        bossAppRank = 9999999;
    }

    public void startNextZone()
    {
        _isBossModeEnd = false;
    }

    public void rankDown()
    {
        if (_inBossMode)
            return;
        rank--;
    }

    public void setBossApp(int rank, int num, int zoneEndRank)
    {
        bossAppRank = rank;
        bossAppNum = num;
        this.zoneEndRank = zoneEndRank;
        _inBossMode = false;
    }

    public void addScore(int sc)
    {
        gameState.addScore(sc);
    }

    public void clearVisibleBullets()
    {
        gameState.clearVisibleBullets();
    }

    public void draw(List<float> model, List<float> tint, Blend? blend, GfxCull cull, float lineWidth)
    {
        if ((cnt < -INVINCIBLE_CNT) || (((cnt < 0) && ((-cnt % 32) < 16))))
            return;
        List<float> parent1 = model;
        model = Transform.Translate(model, pos3.x, pos3.y, pos3.z);
        model = Transform.Rotate(model, (pos().x - bank) * 180 / Math.PI, 0, 0, 1);
        model = Transform.Rotate(model, d1 * 180 / Math.PI, 0, 1, 0);
        model = Transform.Rotate(model, d2 * 180 / Math.PI, 1, 0, 0);
        _shape.draw(model, tint, blend, cull, lineWidth);
        model = parent1;
    }

    public void drawFront(List<float> model, List<float> tint, Blend? blend, GfxCull cull, float lineWidth)
    {
        Letter.drawNum(model, tint, blend, cull, lineWidth, GameMath.integer((speed() * 2500)), 490, 420, 20);
        Letter.drawString(model, tint, blend, cull, lineWidth, "KM/H", 540, 445, 12);
        Letter.drawNum(model, tint, blend, cull, lineWidth, rank, 150, 432, 16);
        Letter.drawString(model, tint, blend, cull, lineWidth, "/", 185, 448, 10);
        Letter.drawNum(model, tint, blend, cull, lineWidth, zoneEndRank - rank, 250, 448, 10);
    }

    public Vector pos()
    {
        return _pos;
    }

    public Vector relPos()
    {
        return _relPos;
    }

    public Vector eyePos()
    {
        return _eyePos;
    }

    public float speed()
    {
        return _speed;
    }

    public ShipShape shape()
    {
        return _shape;
    }

    public float inSightDepth()
    {
        return _inSightDepth;
    }

    public bool inBossMode()
    {
        return _inBossMode;
    }

    public bool isBossModeEnd()
    {
        return _isBossModeEnd;
    }
}

static class ShipGrade
{
    public const int NORMAL = 0;
    public const int HARD = 1;
    public const int EXTREME = 2;
}
