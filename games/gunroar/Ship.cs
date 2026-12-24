// Copyright 2005 Kenta Cho. Some rights reserved.
using Lub;

class Ship
{
    public const float INITIAL_SCROLL_SPEED = 0.01f;
    public const float SCROLL_SPEED_MAX = 0.1f;
    public const float SCROLL_START_Y = 2.5f;
    public List<Boat> boat = [
        new Boat
        {
            idx = 0,
            shape = new BaseShape { size = 0.7f, distRatio = 0.6f, spinyRatio = 0.6f, type = BaseShapeShapeType.SHIP_ROUNDTAIL, r = 0.5f, g = 0.7f, b = 0.5f },
            bridgeShape = new BaseShape { size = 0.3f, distRatio = 0.6f, spinyRatio = 0.6f, type = BaseShapeShapeType.BRIDGE, r = 0.3f, g = 0.7f, b = 0.3f },
        },
        new Boat
        {
            idx = 1,
            shape = new BaseShape { size = 0.7f, distRatio = 0.6f, spinyRatio = 0.6f, type = BaseShapeShapeType.SHIP_ROUNDTAIL, r = 0.4f, g = 0.3f, b = 0.8f },
            bridgeShape = new BaseShape { size = 0.3f, distRatio = 0.6f, spinyRatio = 0.6f, type = BaseShapeShapeType.BRIDGE, r = 0.2f, g = 0.3f, b = 0.6f },
        }
    ];
    public int gameMode = 0;
    public int boatNum = 1;
    public float scrollSpeed = INITIAL_SCROLL_SPEED;
    public float scrollSpeedBase = INITIAL_SCROLL_SPEED;
    public Vector _midstPos = new Vector { };
    public Vector _higherPos = new Vector { };
    public Vector _lowerPos = new Vector { };
    public Vector _nearPos = new Vector { };
    public Vector _nearVel = new Vector { };
    public BaseShape bridgeShape = new BaseShape { size = 0.3f, distRatio = 0.2f, spinyRatio = 0.1f, type = BaseShapeShapeType.BRIDGE, r = 0.3f, g = 0.7f, b = 0.7f };
    public void setRandSeed(int seed)
    {
        Boat.setRandSeed(seed);
    }

    public void start(int gameMode)
    {
        this.gameMode = gameMode;
        if (gameMode == InGameStateGameMode.DOUBLE_PLAY)
            boatNum = 2;
        else
            boatNum = 1;
        scrollSpeedBase = INITIAL_SCROLL_SPEED;
        for (int i = 0; i < boatNum; i++)
            boat[i].start(gameMode);
        _midstPos.y = 0;
        _midstPos.x = 0;

        _higherPos.y = 0;
        _higherPos.x = 0;

        _lowerPos.y = 0;
        _lowerPos.x = 0;

        _nearPos.y = 0;
        _nearPos.x = 0;

        _nearVel.y = 0;
        _nearVel.x = 0;

        restart();
    }

    public void restart()
    {
        scrollSpeed = scrollSpeedBase;
        for (int i = 0; i < boatNum; i++)
            boat[i].restart();
    }

    public void move()
    {
        var field = Game.manager.field;
        var gameState = Game.manager.inGameState;
        field.scroll(scrollSpeed);
        bool sf = false;
        for (int i = 0; i < boatNum; i++)
        {
            boat[i].move();
            if ((boat[i].hasCollision() && (boat[i].pos.x > field.size.x / 3)) && (boat[i].pos.y < -field.size.y / 4 * 3))
                sf = true;
        }

        if (sf)
            gameState.shrinkScoreReel();
        if (higherPos().y >= SCROLL_START_Y)
            scrollSpeed = scrollSpeed + ((SCROLL_SPEED_MAX - scrollSpeed) * 0.1f);
        else
            scrollSpeed = scrollSpeed + ((scrollSpeedBase - scrollSpeed) * 0.1f);
        scrollSpeedBase = scrollSpeedBase + ((SCROLL_SPEED_MAX - scrollSpeedBase) * 0.00001f);
    }

    public bool checkBulletHit(Vector p, Vector pp)
    {
        for (int i = 0; i < boatNum; i++)
            if (boat[i].checkBulletHit(p, pp))
                return true;
        return false;
    }

    public void clearBullets()
    {
        var gameState = Game.manager.inGameState;
        gameState.clearBullets();
    }

    public void destroyed()
    {
        for (int i = 0; i < boatNum; i++)
            boat[i].destroyedBoat();
    }

    public void draw(List<float> model)
    {
        List<float>? color = null;
        for (int i = 0; i < boatNum; i++)
            boat[i].draw(model);
        if ((gameMode == InGameStateGameMode.DOUBLE_PLAY) && boat[0].hasCollision())
        {
            color = [0.5f, 0.5f, 0.9f, 0.8f];
            var geometry1 = new Mesh { key = "ship-link" };
            int first1 = geometry1.vertexCount();
            geometry1.Vertex(boat[0].pos.x, boat[0].pos.y, 0, color);
            color = [0.5f, 0.5f, 0.9f, 0.3f];
            geometry1.Vertex(midstPos().x, midstPos().y, 0, color);
            color = [0.5f, 0.5f, 0.9f, 0.8f];
            geometry1.Vertex(boat[1].pos.x, boat[1].pos.y, 0, color);
            geometry1.LineStrip(first1, geometry1.vertexCount() - first1);
            Gfx.Draw(Game.shader, geometry1.count(), geometry1.Bindings(model, null, 1),
                new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = GlBlend.SrcAlphaOne });
            List<float> parent1 = model;
            model = Transform.Translate(model, midstPos().x, midstPos().y, 0);
            model = Transform.Rotate(model, -degAmongBoats() * 180 / Math.PI, 0, 0, 1);
            bridgeShape.draw(model, null, GlBlend.SrcAlphaOne);
            model = parent1;
        }
    }

    public void drawFront(List<float> model)
    {
        for (int i = 0; i < boatNum; i++)
            boat[i].drawFront(model);
    }

    public void drawShape(List<float> model)
    {
        boat[0].drawShape(model);
    }

    public void setReplayMode(float turnSpeed, bool reverseFire)
    {
        foreach (var b in boat)
            b.setReplayMode(turnSpeed, reverseFire);
    }

    public void unsetReplayMode()
    {
        foreach (var b in boat)
            b.unsetReplayMode();
    }

    public bool replayMode()
    {
        return boat[0].replayMode();
    }

    public Vector midstPos()
    {
        _midstPos.y = 0;
        _midstPos.x = 0;

        for (int i = 0; i < boatNum; i++)
        {
            _midstPos.x = _midstPos.x + (boat[i].pos.x);
            _midstPos.y = _midstPos.y + (boat[i].pos.y);
        }

        _midstPos.opDivAssign(boatNum);
        return _midstPos;
    }

    public Vector higherPos()
    {
        _higherPos.y = -99999;
        for (int i = 0; i < boatNum; i++)
        {
            if (boat[i].pos.y > _higherPos.y)
            {
                _higherPos.x = boat[i].pos.x;
                _higherPos.y = boat[i].pos.y;
            }
        }

        return _higherPos;
    }

    public Vector lowerPos()
    {
        _lowerPos.y = 99999;
        for (int i = 0; i < boatNum; i++)
        {
            if (boat[i].pos.y < _lowerPos.y)
            {
                _lowerPos.x = boat[i].pos.x;
                _lowerPos.y = boat[i].pos.y;
            }
        }

        return _lowerPos;
    }

    public Vector nearPos(Vector p)
    {
        float dist = 99999;
        for (int i = 0; i < boatNum; i++)
        {
            if (boat[i].pos.dist_1(p) < dist)
            {
                dist = boat[i].pos.dist_1(p);
                _nearPos.x = boat[i].pos.x;
                _nearPos.y = boat[i].pos.y;
            }
        }

        return _nearPos;
    }

    public Vector nearVel(Vector p)
    {
        float dist = 99999;
        for (int i = 0; i < boatNum; i++)
        {
            if (boat[i].pos.dist_1(p) < dist)
            {
                dist = boat[i].pos.dist_1(p);
                _nearVel.x = boat[i].vel.x;
                _nearVel.y = boat[i].vel.y;
            }
        }

        return _nearVel;
    }

    public float distAmongBoats()
    {
        return boat[0].pos.dist_1(boat[1].pos);
    }

    public float degAmongBoats()
    {
        if (distAmongBoats() < 0.1f)
            return 0;
        else
            return Math.Atan2(boat[0].pos.x - boat[1].pos.x, boat[0].pos.y - boat[1].pos.y);
    }
}

class Boat
{
    public const int RESTART_CNT = 300;
    public const int INVINCIBLE_CNT = 228;
    public const float HIT_WIDTH = 0.02f;
    public const int INITIAL_FIRE_INTERVAL = 2;
    public const int INITIAL_FIRE_INTERVAL_MAX = 4;
    public const int FIRE_LANCE_INTERVAL = 15;
    public const float SPEED_BASE = 0.15f;
    public const float TURN_RATIO_BASE = 0.2f;
    public const float SLOW_TURN_RATIO = 0;
    public const float TURN_CHANGE_RATIO = 0.5f;
    public static GunroarRand rand = new GunroarRand { };
    public static PadState padInput = new PadState { };
    public static TwinStickState stickInput = new TwinStickState { };
    public static MouseState mouseInput = new MouseState { };
    public Vector pos = new Vector { };
    public Vector firePos = new Vector { };
    public float deg = 0;
    public float speed = 0;
    public float turnRatio = 0;
    public required BaseShape shape;
    public required BaseShape bridgeShape;
    public int fireCnt = 0;
    public int fireSprCnt = 0;
    public float fireInterval = INITIAL_FIRE_INTERVAL;
    public float fireSprDeg = 0;
    public int fireLanceCnt = 0;
    public float fireDeg = 0;
    public bool aPressed = false;
    public bool bPressed = false;
    public int cnt = 0;
    public bool onBlock = false;
    public Vector vel = new Vector { };
    public Vector refVel = new Vector { };
    public int shieldCnt = 0;
    public ShieldShape shieldShape = new ShieldShape { };
    public bool _replayMode = false;
    public float turnSpeed = 1;
    public bool reverseFire = false;
    public int gameMode = 0;
    public float vx = 0;
    public float vy = 0;
    public required int idx;
    public static void setRandSeed(int seed)
    {
        rand.setSeed(seed);
    }

    public void start(int gameMode)
    {
        var field = Game.manager.field;
        var pad = Game.manager.pad;
        var twinStick = Game.manager.twinStick;
        var mouse = Game.manager.mouse;
        this.gameMode = gameMode;
        if (gameMode == InGameStateGameMode.DOUBLE_PLAY)
        {
            switch (idx)
            {
                case 0:
                {
                    pos.x = -field.size.x * 0.5f;
                    break;
                }

                case 1:
                {
                    pos.x = field.size.x * 0.5f;
                    break;
                }
                default:
                    break;
            }
        }
        else
        {
            pos.x = 0;
        }

        pos.y = -field.size.y * 0.8f;
        firePos.y = 0;
        firePos.x = 0;

        vel.y = 0;
        vel.x = 0;

        deg = 0;
        speed = SPEED_BASE;
        turnRatio = TURN_RATIO_BASE;
        cnt = -INVINCIBLE_CNT;
        bPressed = true;
        aPressed = true;

        padInput = pad.getNullState();
        stickInput = twinStick.getNullState();
        mouseInput = mouse.getNullState();
    }

    public void restart()
    {
        var field = Game.manager.field;
        switch (gameMode)
        {
            case InGameStateGameMode.NORMAL:
            {
                fireCnt = 99999;
                fireInterval = 99999;
                break;
            }

            case InGameStateGameMode.TWIN_STICK or InGameStateGameMode.DOUBLE_PLAY or InGameStateGameMode.MOUSE:
            {
                fireCnt = 0;
                fireInterval = INITIAL_FIRE_INTERVAL;
                break;
            }
            default:
                break;
        }

        fireSprCnt = 0;
        fireSprDeg = 0.5f;
        fireLanceCnt = 0;
        if (field.getBlock_1(pos) >= 0)
            onBlock = true;
        else
            onBlock = false;
        refVel.y = 0;
        refVel.x = 0;

        shieldCnt = 20 * 60;
    }

    public void move()
    {
        var field = Game.manager.field;
        var wakes = Game.manager.wakes;
        var enemies = Game.manager.enemies;
        var gameState = Game.manager.inGameState;
        float px = pos.x;
        float py = pos.y;
        cnt++;
        vy = 0;
        vx = 0;

        switch (gameMode)
        {
            case InGameStateGameMode.NORMAL:
            {
                moveNormal();
                break;
            }

            case InGameStateGameMode.TWIN_STICK:
            {
                moveTwinStick();
                break;
            }

            case InGameStateGameMode.DOUBLE_PLAY:
            {
                moveDoublePlay();
                break;
            }

            case InGameStateGameMode.MOUSE:
            {
                moveMouse();
                break;
            }
            default:
                break;
        }

        if (gameState.isGameOver)
        {
            clearBullets();
            if (cnt < -INVINCIBLE_CNT)
                cnt = -RESTART_CNT;
        }
        else if (cnt < -INVINCIBLE_CNT)
        {
            clearBullets();
        }

        vx = vx * (speed);
        vy = vy * (speed);
        vx = vx + (refVel.x);
        vy = vy + (refVel.y);
        refVel.opMulAssign(0.9f);
        if (field.checkInField_2(pos.x, pos.y - field.lastScrollY))
            pos.y = pos.y - (field.lastScrollY);
        if ((onBlock || (field.getBlock_2(pos.x + vx, pos.y) < 0)) && field.checkInField_2(pos.x + vx, pos.y))
        {
            pos.x = pos.x + (vx);
            vel.x = vx;
        }
        else
        {
            vel.x = 0;
            refVel.x = 0;
        }

        bool srf = false;
        if ((onBlock || (field.getBlock_2(px, pos.y + vy) < 0)) && field.checkInField_2(pos.x, pos.y + vy))
        {
            pos.y = pos.y + (vy);
            vel.y = vy;
        }
        else
        {
            vel.y = 0;
            refVel.y = 0;
        }

        if (field.getBlock_2(pos.x, pos.y) >= 0)
        {
            if (!onBlock)
                if (cnt <= 0)
                    onBlock = true;
                else
                {
                    if (field.checkInField_2(pos.x, pos.y - field.lastScrollY))
                    {
                        pos.x = px;
                        pos.y = py;
                    }
                    else
                    {
                        destroyed();
                    }
                }
        }
        else
        {
            onBlock = false;
        }

        switch (gameMode)
        {
            case InGameStateGameMode.NORMAL:
            {
                fireNormal();
                break;
            }

            case InGameStateGameMode.TWIN_STICK:
            {
                fireTwinStick();
                break;
            }

            case InGameStateGameMode.DOUBLE_PLAY:
            {
                fireDobulePlay();
                break;
            }

            case InGameStateGameMode.MOUSE:
            {
                fireMouse();
                break;
            }
            default:
                break;
        }

        if ((cnt % 3 == 0) && (cnt >= -INVINCIBLE_CNT))
        {
            float sp = 0;
            if ((vx != 0) || (vy != 0))
                sp = 0.4f;
            else
                sp = 0.2f;
            sp = sp * (1 + rand.nextSignedFloat(0.33f));
            sp = sp * (SPEED_BASE);
            shape.addWake(wakes, pos, deg, sp);
        }

        if (enemies.checkHitShip(pos.x, pos.y) is { } he)
        {
            float rd = 0;
            if (pos.dist_1(he.pos()) < 0.1f)
                rd = 0;
            else
                rd = Math.Atan2(pos.x - he.pos().x, pos.y - he.pos().y);
            float sz = he.size();
            refVel.x = Math.Sin(rd) * sz * 0.1f;
            refVel.y = Math.Cos(rd) * sz * 0.1f;
            float rs = refVel.vctSize();
            if (rs > 1)
            {
                refVel.x = refVel.x / (rs);
                refVel.y = refVel.y / (rs);
            }
        }

        if (shieldCnt > 0)
            shieldCnt--;
    }

    public void moveNormal()
    {
        var pad = Game.manager.pad;
        var gameState = Game.manager.inGameState;
        if (!_replayMode)
        {
            padInput = pad.getState();
        }
        else
        {
            if (pad.inputRecord.hasNext())
            {
                padInput = pad.replay();
            }
            else
            {
                gameState.isGameOver = true;
                padInput = pad.getNullState();
            }
        }

        if (gameState.isGameOver || (cnt < -INVINCIBLE_CNT))
            padInput.clear();
        if ((padInput.dir & PadStateDir.UP) != 0)
            vy = 1;
        if ((padInput.dir & PadStateDir.DOWN) != 0)
            vy = -1;
        if ((padInput.dir & PadStateDir.RIGHT) != 0)
            vx = 1;
        if ((padInput.dir & PadStateDir.LEFT) != 0)
            vx = -1;
        if ((vx != 0) && (vy != 0))
        {
            vx = vx * (0.7f);
            vy = vy * (0.7f);
        }

        if ((vx != 0) || (vy != 0))
        {
            float ad = Math.Atan2(vx, vy);
            ad = GameMath.normalizeDeg(ad);
            ad = ad - (deg);
            ad = GameMath.normalizeDeg(ad);
            deg = deg + (ad * turnRatio * turnSpeed);
            deg = GameMath.normalizeDeg(deg);
        }
    }

    public void moveTwinStick()
    {
        var twinStick = Game.manager.twinStick;
        var gameState = Game.manager.inGameState;
        if (!_replayMode)
        {
            stickInput = twinStick.getState();
        }
        else
        {
            if (twinStick.inputRecord.hasNext())
            {
                stickInput = twinStick.replay();
            }
            else
            {
                gameState.isGameOver = true;
                stickInput = twinStick.getNullState();
            }
        }

        if (gameState.isGameOver || (cnt < -INVINCIBLE_CNT))
            stickInput.clear();
        vx = stickInput.left.x;
        vy = stickInput.left.y;
        if ((vx != 0) || (vy != 0))
        {
            float ad = Math.Atan2(vx, vy);
            ad = GameMath.normalizeDeg(ad);
            ad = ad - (deg);
            ad = GameMath.normalizeDeg(ad);
            deg = deg + (ad * turnRatio * turnSpeed);
            deg = GameMath.normalizeDeg(deg);
        }
    }

    public void moveDoublePlay()
    {
        var twinStick = Game.manager.twinStick;
        var gameState = Game.manager.inGameState;
        switch (idx)
        {
            case 0:
            {
                if (!_replayMode)
                {
                    stickInput = twinStick.getState();
                }
                else
                {
                    if (twinStick.inputRecord.hasNext())
                    {
                        stickInput = twinStick.replay();
                    }
                    else
                    {
                        gameState.isGameOver = true;
                        stickInput = twinStick.getNullState();
                    }
                }

                if (gameState.isGameOver || (cnt < -INVINCIBLE_CNT))
                    stickInput.clear();
                vx = stickInput.left.x;
                vy = stickInput.left.y;
                break;
            }

            case 1:
            {
                vx = stickInput.right.x;
                vy = stickInput.right.y;
                break;
            }
            default:
                break;
        }

        if ((vx != 0) || (vy != 0))
        {
            float ad = Math.Atan2(vx, vy);
            ad = GameMath.normalizeDeg(ad);
            ad = ad - (deg);
            ad = GameMath.normalizeDeg(ad);
            deg = deg + (ad * turnRatio * turnSpeed);
            deg = GameMath.normalizeDeg(deg);
        }
    }

    public void moveMouse()
    {
        var pad = Game.manager.pad;
        var mouse = Game.manager.mouse;
        var mouseAndPad = Game.manager.mouseAndPad;
        var gameState = Game.manager.inGameState;
        if (!_replayMode)
        {
            MouseAndPadState mps = mouseAndPad.getState();
            padInput = mps.padState;
            mouseInput = mps.mouseState;
        }
        else
        {
            if (mouseAndPad.inputRecord.hasNext())
            {
                MouseAndPadState mps = mouseAndPad.replay();
                padInput = mps.padState;
                mouseInput = mps.mouseState;
            }
            else
            {
                gameState.isGameOver = true;
                padInput = pad.getNullState();
                mouseInput = mouse.getNullState();
            }
        }

        if (gameState.isGameOver || (cnt < -INVINCIBLE_CNT))
        {
            padInput.clear();
            mouseInput.clear();
        }

        if ((padInput.dir & PadStateDir.UP) != 0)
            vy = 1;
        if ((padInput.dir & PadStateDir.DOWN) != 0)
            vy = -1;
        if ((padInput.dir & PadStateDir.RIGHT) != 0)
            vx = 1;
        if ((padInput.dir & PadStateDir.LEFT) != 0)
            vx = -1;
        if ((vx != 0) && (vy != 0))
        {
            vx = vx * (0.7f);
            vy = vy * (0.7f);
        }

        if ((vx != 0) || (vy != 0))
        {
            float ad = Math.Atan2(vx, vy);
            ad = GameMath.normalizeDeg(ad);
            ad = ad - (deg);
            ad = GameMath.normalizeDeg(ad);
            deg = deg + (ad * turnRatio * turnSpeed);
            deg = GameMath.normalizeDeg(deg);
        }
    }

    public void fireNormal()
    {
        var smokes = Game.manager.smokes;
        var shots = Game.manager.shots;
        if ((padInput.button & PadStateButton.A) != 0)
        {
            turnRatio = turnRatio + ((SLOW_TURN_RATIO - turnRatio) * TURN_CHANGE_RATIO);
            fireInterval = INITIAL_FIRE_INTERVAL;
            if (!aPressed)
            {
                fireCnt = 0;
                aPressed = true;
            }
        }
        else
        {
            turnRatio = turnRatio + ((TURN_RATIO_BASE - turnRatio) * TURN_CHANGE_RATIO);
            aPressed = false;
            fireInterval = fireInterval * (1.033f);
            if (fireInterval > INITIAL_FIRE_INTERVAL_MAX)
                fireInterval = 99999;
        }

        fireDeg = deg;
        if (reverseFire)
            fireDeg = fireDeg + (Math.PI);
        if (fireCnt <= 0)
        {
            SoundManager.playSe("shot.wav");
            int foc = (fireSprCnt % 2) * 2 - 1;
            firePos.x = pos.x + Math.Cos(fireDeg + Math.PI) * 0.2f * foc;
            firePos.y = pos.y - Math.Sin(fireDeg + Math.PI) * 0.2f * foc;
            if (shots.getInstance() is { } s)
                s.set(firePos, fireDeg);
            fireCnt = GameMath.integer(fireInterval);
            float td = 0;
            switch (foc)
            {
                case -1:
                {
                    td = fireSprDeg * (fireSprCnt / 2 % 4 + 1) * 0.2f;
                    break;
                }

                case 1:
                {
                    td = -fireSprDeg * (fireSprCnt / 2 % 4 + 1) * 0.2f;
                    break;
                }
                default:
                    break;
            }

            fireSprCnt++;
            if (shots.getInstance() is { } s2)
                s2.set(firePos, fireDeg + td);
            Smoke sm = smokes.getInstanceForced();
            float sd = fireDeg + td / 2;
            sm.setUp_7(firePos, Math.Sin(sd) * Shot.SPEED * 0.33f, Math.Cos(sd) * Shot.SPEED * 0.33f, 0, SmokeSmokeType.SPARK, 10, 0.33f);
        }

        fireCnt--;
        if ((padInput.button & PadStateButton.B) != 0)
        {
            if (((!bPressed) && (fireLanceCnt <= 0)) && (!shots.existsLance()))
            {
                SoundManager.playSe("lance.wav");
                float fd = deg;
                if (reverseFire)
                    fd = fd + (Math.PI);
                if (shots.getInstance() is { } s)
                    s.set(pos, fd, true);
                for (int i = 0; i < 4; i++)
                {
                    Smoke sm = smokes.getInstanceForced();
                    float sd = fd + rand.nextSignedFloat(1);
                    sm.setUp_7(pos, Math.Sin(sd) * Shot.LANCE_SPEED * i * 0.2f, Math.Cos(sd) * Shot.LANCE_SPEED * i * 0.2f, 0, SmokeSmokeType.SPARK, 15, 0.5f);
                }

                fireLanceCnt = FIRE_LANCE_INTERVAL;
            }

            bPressed = true;
        }
        else
        {
            bPressed = false;
        }

        fireLanceCnt--;
    }

    public void fireTwinStick()
    {
        var smokes = Game.manager.smokes;
        var shots = Game.manager.shots;
        if (Math.Abs(stickInput.right.x) + Math.Abs(stickInput.right.y) > 0.01f)
        {
            fireDeg = Math.Atan2(stickInput.right.x, stickInput.right.y);
            if (fireCnt <= 0)
            {
                SoundManager.playSe("shot.wav");
                int foc = (fireSprCnt % 2) * 2 - 1;
                float rsd = stickInput.right.vctSize();
                if (rsd > 1)
                    rsd = 1;
                fireSprDeg = 1 - rsd + 0.05f;
                firePos.x = pos.x + Math.Cos(fireDeg + Math.PI) * 0.2f * foc;
                firePos.y = pos.y - Math.Sin(fireDeg + Math.PI) * 0.2f * foc;
                fireCnt = GameMath.integer(fireInterval);
                float td = 0;
                switch (foc)
                {
                    case -1:
                    {
                        td = fireSprDeg * (fireSprCnt / 2 % 4 + 1) * 0.2f;
                        break;
                    }

                    case 1:
                    {
                        td = -fireSprDeg * (fireSprCnt / 2 % 4 + 1) * 0.2f;
                        break;
                    }
                    default:
                        break;
                }

                fireSprCnt++;
                if (shots.getInstance() is { } s)
                    s.set(firePos, fireDeg + td / 2, false, 2);
                if (shots.getInstance() is { } s2)
                    s2.set(firePos, fireDeg + td, false, 2);
                Smoke sm = smokes.getInstanceForced();
                float sd = fireDeg + td / 2;
                sm.setUp_7(firePos, Math.Sin(sd) * Shot.SPEED * 0.33f, Math.Cos(sd) * Shot.SPEED * 0.33f, 0, SmokeSmokeType.SPARK, 10, 0.33f);
            }
        }
        else
        {
            fireDeg = 99999;
        }

        fireCnt--;
    }

    public void fireDobulePlay()
    {
        var ship = Game.manager.ship;
        var smokes = Game.manager.smokes;
        var shots = Game.manager.shots;
        var gameState = Game.manager.inGameState;
        if (gameState.isGameOver || (cnt < -INVINCIBLE_CNT))
            return;
        float dist = ship.distAmongBoats();
        fireInterval = INITIAL_FIRE_INTERVAL + 10.0f / (dist + 0.005f);
        if (dist < 2)
            fireInterval = 99999;
        else if (dist < 4)
            fireInterval = fireInterval * (3);
        else if (dist < 6)
            fireInterval = fireInterval * (1.6f);
        if (fireCnt > fireInterval)
            fireCnt = GameMath.integer(fireInterval);
        if (fireCnt <= 0)
        {
            SoundManager.playSe("shot.wav");
            int foc = (fireSprCnt % 2) * 2 - 1;
            fireDeg = 0;
            firePos.x = pos.x + Math.Cos(fireDeg + Math.PI) * 0.2f * foc;
            firePos.y = pos.y - Math.Sin(fireDeg + Math.PI) * 0.2f * foc;
            if (shots.getInstance() is { } s)
                s.set(firePos, fireDeg, false, 2);
            fireCnt = GameMath.integer(fireInterval);
            Smoke sm = smokes.getInstanceForced();
            float sd = fireDeg;
            sm.setUp_7(firePos, Math.Sin(sd) * Shot.SPEED * 0.33f, Math.Cos(sd) * Shot.SPEED * 0.33f, 0, SmokeSmokeType.SPARK, 10, 0.33f);
            if (idx == 0)
            {
                float fd = ship.degAmongBoats() + Math.PI / 2;
                float td = 0;
                switch (foc)
                {
                    case -1:
                    {
                        td = fireSprDeg * (fireSprCnt / 2 % 4 + 1) * 0.15f;
                        break;
                    }

                    case 1:
                    {
                        td = -fireSprDeg * (fireSprCnt / 2 % 4 + 1) * 0.15f;
                        break;
                    }
                    default:
                        break;
                }

                firePos.x = ship.midstPos().x + Math.Cos(fd + Math.PI) * 0.2f * foc;
                firePos.y = ship.midstPos().y - Math.Sin(fd + Math.PI) * 0.2f * foc;
                if (shots.getInstance() is { } s2)
                    s2.set(firePos, fd, false, 2);
                if (shots.getInstance() is { } s3)
                    s3.set(firePos, fd + td, false, 2);
                sm = smokes.getInstanceForced();
                sm.setUp_7(firePos, Math.Sin(fd + td / 2) * Shot.SPEED * 0.33f, Math.Cos(fd + td / 2) * Shot.SPEED * 0.33f, 0, SmokeSmokeType.SPARK, 10, 0.33f);
            }

            fireSprCnt++;
        }

        fireCnt--;
    }

    public void fireMouse()
    {
        var smokes = Game.manager.smokes;
        var shots = Game.manager.shots;
        float fox = mouseInput.x - pos.x;
        float foy = mouseInput.y - pos.y;
        if (Math.Abs(fox) < 0.01f)
            fox = 0.01f;
        if (Math.Abs(foy) < 0.01f)
            foy = 0.01f;
        fireDeg = Math.Atan2(fox, foy);
        if ((mouseInput.button & (MouseStateButton.LEFT | MouseStateButton.RIGHT)) != 0)
        {
            if (fireCnt <= 0)
            {
                SoundManager.playSe("shot.wav");
                int foc = (fireSprCnt % 2) * 2 - 1;
                float rsd = stickInput.right.vctSize();
                float fstd = 0.05f;
                if ((mouseInput.button & MouseStateButton.RIGHT) != 0)
                    fstd = fstd + (0.5f);
                fireSprDeg = fireSprDeg + ((fstd - fireSprDeg) * 0.16f);
                firePos.x = pos.x + Math.Cos(fireDeg + Math.PI) * 0.2f * foc;
                firePos.y = pos.y - Math.Sin(fireDeg + Math.PI) * 0.2f * foc;
                fireCnt = GameMath.integer(fireInterval);
                float td = 0;
                switch (foc)
                {
                    case -1:
                    {
                        td = fireSprDeg * (fireSprCnt / 2 % 4 + 1) * 0.2f;
                        break;
                    }

                    case 1:
                    {
                        td = -fireSprDeg * (fireSprCnt / 2 % 4 + 1) * 0.2f;
                        break;
                    }
                    default:
                        break;
                }

                fireSprCnt++;
                if (shots.getInstance() is { } s)
                    s.set(firePos, fireDeg + td / 2, false, 2);
                if (shots.getInstance() is { } s2)
                    s2.set(firePos, fireDeg + td, false, 2);
                Smoke sm = smokes.getInstanceForced();
                float sd = fireDeg + td / 2;
                sm.setUp_7(firePos, Math.Sin(sd) * Shot.SPEED * 0.33f, Math.Cos(sd) * Shot.SPEED * 0.33f, 0, SmokeSmokeType.SPARK, 10, 0.33f);
            }
        }

        fireCnt--;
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
        inaa = bmvx * bmvx + bmvy * bmvy;
        if (inaa > 0.00001f)
        {
            float sofsx = 0;
            float sofsy = 0;
            float inab = 0;
            float hd = 0;
            sofsx = pos.x;
            sofsy = pos.y;
            sofsx = sofsx - (p.x);
            sofsy = sofsy - (p.y);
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
        var ship = Game.manager.ship;
        var gameState = Game.manager.inGameState;
        if (cnt <= 0)
            return;
        if (shieldCnt > 0)
        {
            destroyedBoatShield();
            return;
        }

        ship.destroyed();
        gameState.shipDestroyed();
    }

    public void destroyedBoatShield()
    {
        var sparks = Game.manager.sparks;
        var screen = Game.manager.screen;
        for (int i = 0; i < 100; i++)
        {
            Spark sp = sparks.getInstanceForced();
            sp.set(pos, rand.nextSignedFloat(1), rand.nextSignedFloat(1), 0.5f + rand.nextFloat(0.5f), 0.5f + rand.nextFloat(0.5f), 0, 40 + rand.nextInt(40));
        }

        SoundManager.playSe("ship_shield_lost.wav");
        screen.setScreenShake(30, 0.02f);
        shieldCnt = 0;
        cnt = -INVINCIBLE_CNT / 2;
    }

    public void destroyedBoat()
    {
        var sparks = Game.manager.sparks;
        var smokes = Game.manager.smokes;
        var screen = Game.manager.screen;
        for (int i = 0; i < 128; i++)
        {
            Spark sp = sparks.getInstanceForced();
            sp.set(pos, rand.nextSignedFloat(1), rand.nextSignedFloat(1), 0.5f + rand.nextFloat(0.5f), 0.5f + rand.nextFloat(0.5f), 0, 40 + rand.nextInt(40));
        }

        SoundManager.playSe("ship_destroyed.wav");
        for (int i = 0; i < 64; i++)
        {
            Smoke s = smokes.getInstanceForced();
            s.setUp_7(pos, rand.nextSignedFloat(0.2f), rand.nextSignedFloat(0.2f), rand.nextFloat(0.1f), SmokeSmokeType.EXPLOSION, 50 + rand.nextInt(30), 1);
        }

        screen.setScreenShake(60, 0.05f);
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

    public void draw(List<float> model)
    {
        List<float>? color = null;
        if (cnt < -INVINCIBLE_CNT)
            return;
        if (fireDeg < 99999)
        {
            color = [0.5f, 0.9f, 0.7f, 0.4f];
            var geometry1 = new Mesh { key = $"boat-aim-{idx}" };
            int first1 = geometry1.vertexCount();
            geometry1.Vertex(pos.x, pos.y, 0, color);
            color = [0.5f, 0.9f, 0.7f, 0.8f];
            geometry1.Vertex(pos.x + Math.Sin(fireDeg) * 20, pos.y + Math.Cos(fireDeg) * 20, 0, color);
            geometry1.LineStrip(first1, geometry1.vertexCount() - first1);
            Gfx.Draw(Game.shader, geometry1.count(), geometry1.Bindings(model, null, 1),
                new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = GlBlend.SrcAlphaOne });
        }

        if ((cnt < 0) && ((-cnt % 32) < 16))
            return;
        model = Transform.Translate(model, pos.x, pos.y, 0);
        model = Transform.Rotate(model, -deg * 180 / Math.PI, 0, 0, 1);
        shape.draw(model, null, GlBlend.SrcAlphaOne);
        bridgeShape.draw(model, null, GlBlend.SrcAlphaOne);
        if (shieldCnt > 0)
        {
            float ss = 0.66f;
            if (shieldCnt < 120)
                ss = ss * ((float)shieldCnt / 120);
            model = Transform.Scale(model, ss, ss, ss);
            model = Transform.Rotate(model, shieldCnt * 5, 0, 0, 1);
            shieldShape.draw(model, null, GlBlend.SrcAlphaOne);
        }
    }

    public void drawFront(List<float> model)
    {
        List<float>? color = null;
        if (cnt < -INVINCIBLE_CNT)
            return;
        if (gameMode == InGameStateGameMode.MOUSE)
        {
            color = [0.7f, 0.9f, 0.8f, 1.0f];
            float width = 2;
            drawSight(model, mouseInput.x, mouseInput.y, 0.3f, color, width, "mouse-sight-inner");
            float ss = 0.9f - 0.8f * ((cnt + 1024) % 32) / 32;
            color = [0.5f, 0.9f, 0.7f, 0.8f];
            drawSight(model, mouseInput.x, mouseInput.y, ss, color, width, "mouse-sight-outer");
        }
    }

    public void drawSight(List<float> model, float x, float y, float size, List<float>? color, float width, string key)
    {
        var geometry1 = new Mesh { key = $"{key}-1" };
        int first1 = geometry1.vertexCount();
        geometry1.Vertex(x - size, y - size * 0.5f, 0, color);
        geometry1.Vertex(x - size, y - size, 0, color);
        geometry1.Vertex(x - size * 0.5f, y - size, 0, color);
        geometry1.LineStrip(first1, geometry1.vertexCount() - first1);
        Gfx.Draw(Game.shader, geometry1.count(), geometry1.Bindings(model, null, width),
            new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = GlBlend.SrcAlphaOne });
        var geometry2 = new Mesh { key = $"{key}-2" };
        int first2 = geometry2.vertexCount();
        geometry2.Vertex(x + size, y - size * 0.5f, 0, color);
        geometry2.Vertex(x + size, y - size, 0, color);
        geometry2.Vertex(x + size * 0.5f, y - size, 0, color);
        geometry2.LineStrip(first2, geometry2.vertexCount() - first2);
        Gfx.Draw(Game.shader, geometry2.count(), geometry2.Bindings(model, null, width),
            new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = GlBlend.SrcAlphaOne });
        var geometry3 = new Mesh { key = $"{key}-3" };
        int first3 = geometry3.vertexCount();
        geometry3.Vertex(x + size, y + size * 0.5f, 0, color);
        geometry3.Vertex(x + size, y + size, 0, color);
        geometry3.Vertex(x + size * 0.5f, y + size, 0, color);
        geometry3.LineStrip(first3, geometry3.vertexCount() - first3);
        Gfx.Draw(Game.shader, geometry3.count(), geometry3.Bindings(model, null, width),
            new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = GlBlend.SrcAlphaOne });
        var geometry4 = new Mesh { key = $"{key}-4" };
        int first4 = geometry4.vertexCount();
        geometry4.Vertex(x - size, y + size * 0.5f, 0, color);
        geometry4.Vertex(x - size, y + size, 0, color);
        geometry4.Vertex(x - size * 0.5f, y + size, 0, color);
        geometry4.LineStrip(first4, geometry4.vertexCount() - first4);
        Gfx.Draw(Game.shader, geometry4.count(), geometry4.Bindings(model, null, width),
            new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = GlBlend.SrcAlphaOne });
    }

    public void drawShape(List<float> model)
    {
        shape.draw(model, null, GlBlend.SrcAlphaOne);
        bridgeShape.draw(model, null, GlBlend.SrcAlphaOne);
    }

    public void clearBullets()
    {
        var gameState = Game.manager.inGameState;
        gameState.clearBullets();
    }

    public void setReplayMode(float turnSpeed, bool reverseFire)
    {
        _replayMode = true;
        this.turnSpeed = turnSpeed;
        this.reverseFire = reverseFire;
    }

    public void unsetReplayMode()
    {
        _replayMode = false;
        turnSpeed = GameManager.shipTurnSpeed;
        reverseFire = GameManager.shipReverseFire;
    }

    public bool replayMode()
    {
        return _replayMode;
    }
}
