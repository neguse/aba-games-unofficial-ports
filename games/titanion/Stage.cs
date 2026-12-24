// Copyright 2006 Kenta Cho. Some rights reserved.
using Lub;

class Stage
{
    public bool randomized = false;
    public const int PHASE_RESULT_SHOW_CNT = 150;
    public const int PHASE_START_SHOW_CNT = 90;
    public required Field field;
    public required EnemyPool enemies;
    public required BulletPool bullets;
    public required Player player;
    public required ParticlePool particles;
    public required ParticlePool bonusParticles;
    public required PillarPool pillars;
    public required GameState gameState;
    public required TitanionRand rand;
    public int appCnt = 0;
    // TODO(tcs): give middleEnemySpec a value
    public EnemySpec middleEnemySpec;
    // TODO(tcs): give smallEnemy1Spec a value
    public EnemySpec smallEnemy1Spec;
    // TODO(tcs): give smallEnemy2Spec a value
    public EnemySpec smallEnemy2Spec;
    public required EnemyShape enemy1Shape;
    public required EnemyShape enemy2Shape;
    public required EnemyShape enemy3Shape;
    public required EnemyShape enemy1TrailShape;
    public required EnemyShape enemy2TrailShape;
    public required EnemyShape enemy3TrailShape;
    public required BulletSpec bulletSpec;
    public required BulletSpec middleBulletSpec;
    public required BulletSpec counterBulletSpec;
    public required BulletShapeBase bulletShape;
    public required BulletShapeBase bulletLineShape;
    public required BulletShapeBase middleBulletShape;
    public required BulletShapeBase middleBulletLineShape;
    public required BulletShapeBase counterBulletShape;
    public required BulletShapeBase counterBulletLineShape;
    public required PillarSpec pillarSpec;
    public List<PillarShape> pillarShapes = [];
    // TODO(tcs): give outsidePillarShape a value
    public PillarShape outsidePillarShape;
    public int smallEnemyNum = 0;
    public int smallEnemyFormationNum = 0;
    public float rank = 0;
    public int phaseTime = 0;
    public bool stageStarted = false;
    public bool waitNextFormationPhase = false;
    public int middleEnemyAppInterval = 0;
    public int _attackSmallEnemyNum = 0;
    public float goingDownBeforeStandByRatio = 0;
    public int appCntInterval = 0;
    public int formationIdx = 0;
    public int cnt = 0;
    public float rankTrg = 0;
    public int phaseNum = 0;
    public int shotFiredNum = 0;
    public int shotHitNum = 0;
    public int shotFiredNumRsl = 0;
    public int shotHitNumRsl = 0;
    public int shotFiredNumTotal = 0;
    public int shotHitNumTotal = 0;
    public float hitRatio = 0;
    public int hitRatioBonus = 0;
    public bool counterBulletEnabled = false;
    public static Stage Make(Field field, EnemyPool enemies, BulletPool bullets, Player player, ParticlePool particles, ParticlePool bonusParticles, PillarPool pillars, GameState gameState)
    {
        var itsBulletShape = BulletShapeBase.Make(new BulletShape { }, false);
        var itsBulletLineShape = BulletShapeBase.Make(new BulletLineShape { }, false);
        var itsMiddleBulletShape = BulletShapeBase.Make(new MiddleBulletShape { }, false);
        var itsMiddleBulletLineShape = BulletShapeBase.Make(new MiddleBulletLineShape { }, false);
        var itsCounterBulletShape = BulletShapeBase.Make(new CounterBulletShape { }, true);
        var itsCounterBulletLineShape = BulletShapeBase.Make(new CounterBulletLineShape { }, true);
        var stage = new Stage
        {
            field = field,
            enemies = enemies,
            bullets = bullets,
            player = player,
            particles = particles,
            bonusParticles = bonusParticles,
            pillars = pillars,
            gameState = gameState,
            rand = Titanionnew Rand { },
            enemy1Shape = EnemyShape.Make(new Enemy1Shape { }),
            enemy2Shape = EnemyShape.Make(new Enemy2Shape { }),
            enemy3Shape = EnemyShape.Make(new Enemy3Shape { }),
            enemy1TrailShape = EnemyShape.Make(new Enemy1TrailShape { }),
            enemy2TrailShape = EnemyShape.Make(new Enemy2TrailShape { }),
            enemy3TrailShape = EnemyShape.Make(new Enemy3TrailShape { }),
            bulletShape = itsBulletShape,
            bulletLineShape = itsBulletLineShape,
            middleBulletShape = itsMiddleBulletShape,
            middleBulletLineShape = itsMiddleBulletLineShape,
            counterBulletShape = itsCounterBulletShape,
            counterBulletLineShape = itsCounterBulletLineShape,
            bulletSpec = new BulletSpec
        {
            field = field,
            player = player,
            enemies = enemies,
            particles = particles,
            shape = itsBulletShape,
            lineShape = itsBulletLineShape,
            gameState = gameState,
        },
            middleBulletSpec = new BulletSpec
        {
            field = field,
            player = player,
            enemies = enemies,
            particles = particles,
            shape = itsMiddleBulletShape,
            lineShape = itsMiddleBulletLineShape,
            gameState = gameState,
        },
            counterBulletSpec = new BulletSpec
        {
            field = field,
            player = player,
            enemies = enemies,
            particles = particles,
            shape = itsCounterBulletShape,
            lineShape = itsCounterBulletLineShape,
            gameState = gameState,
        },
            pillarSpec = new PillarSpec { field = field },
        };
        stage.pillarShapes.Add(PillarShape.Make(new Pillar1Shape { }));
        stage.pillarShapes.Add(PillarShape.Make(new Pillar2Shape { }));
        stage.pillarShapes.Add(PillarShape.Make(new Pillar3Shape { }));
        stage.pillarShapes.Add(PillarShape.Make(new Pillar4Shape { }));
        stage.outsidePillarShape = PillarShape.Make(new OutsidePillarShape { });
        return stage;
    }

    public void close()
    {
        enemy1Shape.close();
        enemy2Shape.close();
        enemy3Shape.close();
        enemy1TrailShape.close();
        enemy2TrailShape.close();
        enemy3TrailShape.close();
        bulletShape.close();
        bulletLineShape.close();
        middleBulletShape.close();
        middleBulletLineShape.close();
        counterBulletShape.close();
        counterBulletLineShape.close();
        foreach (var ps in pillarShapes)
            ps.close();
        outsidePillarShape.close();
    }

    public void start_1(int randSeed)
    {
        clear();
        rand.setSeed(randSeed);
        EnemySpec.setRandSeed(randSeed);
        TurretSpec.setRandSeed(randSeed);
        PlayerSpec.setRandSeed(randSeed);
        ParticleSpecs.setRandSeed(randSeed);
        Sound.setRandSeed(randSeed);
        {
            rankTrg = 0;
            rank = rankTrg;
        }

        phaseNum = 0;
        cnt = 0;
        {
            shotHitNumTotal = 0;
            shotFiredNumTotal = shotHitNumTotal;
        }

        for (int i = 0; i < 1000; i++)
        {
            cnt++;
            moveOutsidePillars();
            pillars.move_0();
        }

        startPhase();
    }

    public void clear()
    {
        {
            smallEnemyFormationNum = 0;
            smallEnemyNum = smallEnemyFormationNum;
        }

        rank = 0;
        phaseTime = 0;
        {
            waitNextFormationPhase = false;
            stageStarted = waitNextFormationPhase;
        }

        middleEnemyAppInterval = 0;
        _attackSmallEnemyNum = 0;
        goingDownBeforeStandByRatio = 0;
        appCntInterval = 0;
        formationIdx = 0;
        cnt = 0;
        rankTrg = 0;
        phaseNum = 0;
        {
            shotHitNum = 0;
            shotFiredNum = shotHitNum;
        }

        {
            shotHitNumRsl = 0;
            shotFiredNumRsl = shotHitNumRsl;
        }

        {
            shotHitNumTotal = 0;
            shotFiredNumTotal = shotHitNumTotal;
        }

        hitRatio = 0;
        hitRatioBonus = 0;
        counterBulletEnabled = false;
    }

    public void startPhase()
    {
        phaseTime = 0;
        phaseNum++;
        if (phaseNum > 1)
            calcHitRatioBonus();
        if (phaseNum % 10 == 0)
            Sound.fadeBgm();
        setEnemySpecs();
        initPillars();
    }

    public void calcHitRatioBonus()
    {
        shotFiredNumRsl = shotFiredNum;
        shotHitNumRsl = shotHitNum;
        {
            shotHitNum = 0;
            shotFiredNum = shotHitNum;
        }

        if (shotFiredNumRsl <= 0)
        {
            hitRatio = 0;
        }
        else
        {
            hitRatio = (float)shotHitNumRsl / shotFiredNumRsl;
        }

        float r = (float)(GameMath.integer((hitRatio * 100))) / 100;
        if (r > 1)
            r = 1;
        hitRatioBonus = GameMath.integer((10000.0f * r * r * r * r));
        if ((gameState.mode_0() == GameStateMode.MODERN))
            return;
        if ((gameState.mode_0() == GameStateMode.BASIC))
            hitRatioBonus = hitRatioBonus * (10);
        gameState.addScore_2(hitRatioBonus, true);
    }

    public void setEnemySpecs()
    {
        rankTrg = rankTrg + (1.25f);
        rank = rank + ((rankTrg - rank) * 0.33f);
        if (phaseNum % 10 == 0)
            rank = rank * (0.1f);
        if (!((randomized)))
        {
            int rs = phaseNum;
            switch (gameState.mode_0())
            {
                case GameStateMode.CLASSIC:
                    rs = rs * (2);
                    break;
                case GameStateMode.BASIC:
                    break;
                case GameStateMode.MODERN:
                    rs = rs * (3);
                    break;
            }

            rand.setSeed(rs);
            EnemySpec.setRandSeed(rs);
            TurretSpec.setRandSeed(rs);
        }

        counterBulletEnabled = false;
        int en = 0;
        switch (gameState.mode_0())
        {
            case GameStateMode.CLASSIC:
                en = 24 + GameMath.integer(((50 + rand.nextInt(10)) * GameMath.sqrt(rank) * 0.2f));
                smallEnemyNum = 4 + rand.nextInt(2);
                if (rank > 10)
                    counterBulletEnabled = true;
                middleEnemyAppInterval = 6 + rand.nextInt(2);
                break;
            case GameStateMode.BASIC:
                en = 32 + GameMath.integer(((50 + rand.nextInt(10)) * GameMath.sqrt(rank) * 0.33f));
                smallEnemyNum = 7 + rand.nextInt(4);
                middleEnemyAppInterval = 5 + rand.nextInt(2);
                break;
            case GameStateMode.MODERN:
                en = 24 + GameMath.integer(((50 + rand.nextInt(10)) * GameMath.sqrt(rank) * 0.5f));
                smallEnemyNum = 4 + rand.nextInt(2);
                middleEnemyAppInterval = 7 + rand.nextInt(3);
                break;
        }

        smallEnemyFormationNum = (int)(GameMath.integer(en / smallEnemyNum)) + 1;
        middleEnemySpec = MiddleEnemySpec.Make(field, bullets, player, particles, bonusParticles, enemies, this, enemy3Shape, enemy3TrailShape, middleBulletSpec, counterBulletSpec, gameState).spec;
        middleEnemySpec.setRank(rank * 0.15f);
        smallEnemy1Spec = SE1Spec.Make(field, bullets, player, particles, bonusParticles, enemies, this, enemy1Shape, enemy1TrailShape, bulletSpec, counterBulletSpec, gameState).spec;
        smallEnemy1Spec.setRank(rank * 0.22f);
        smallEnemy2Spec = SE2Spec.Make(field, bullets, player, particles, bonusParticles, enemies, this, enemy2Shape, enemy2TrailShape, bulletSpec, counterBulletSpec, gameState).spec;
        smallEnemy2Spec.setRank(rank * 0.22f);
        _attackSmallEnemyNum = GameMath.integer(GameMath.sqrt(rank + 2));
        goingDownBeforeStandByRatio = 0;
        if (rand.nextFloat(rank + 1) > 2)
            goingDownBeforeStandByRatio = rand.nextFloat(0.2f) + 0.1f;
        appCntInterval = 48 + rand.nextSignedInt(10);
        appCntInterval = GameMath.integer(appCntInterval * ((0.5f + 0.5f / GameMath.sqrt(rank))));
        if ((gameState.mode_0() == GameStateMode.MODERN))
        {
            appCntInterval = GameMath.integer(appCntInterval * (0.75f));
            _attackSmallEnemyNum = _attackSmallEnemyNum * (2);
        }

        appCnt = 0;
        formationIdx = 0;
        stageStarted = false;
        waitNextFormationPhase = false;
    }

    public void initPillars()
    {
        pillars.setEnd();
        Pillar pp = null;
        int pln = 0;
        int pn = phaseNum;
        List<int> pshapes = [];
        while (true)
        {
            if (pn <= 0)
                break;
            if (pn >= 20)
            {
                pshapes.Add(3);
                pn = pn - (20);
            }
            else if (pn >= 10)
            {
                pshapes.Add(2);
                pn = pn - (10);
            }
            else if (pn >= 5)
            {
                pshapes.Add(1);
                pn = pn - (5);
            }
            else
            {
                pshapes.Add(0);
                pn--;
            }

            pln++;
        }

        float maxY = -15 + pln * 8;
        for (int i = 0; i < pln; i++)
        {
            Pillar p = pillars.getInstance();
            if ((!(((p) != null))))
                break;
            p.set_7(pillarSpec, -80 - i * 10, maxY, pp, pillarShapes[pshapes[i]], (pln - i) * 0.03f);
            pp = p;
        }
    }

    public void move_0()
    {
        if (appCnt <= 0)
        {
            if ((formationIdx % middleEnemyAppInterval) == middleEnemyAppInterval - 1)
            {
                Enemy me = enemies.getInstance();
                if ((!(((me) != null))))
                    return;
                float middleX = rand.nextFloat(field.circularDistance());
                middleX = field.normalizeX(middleX);
                float middleSP = 0.1f + rand.nextSignedFloat(0.01f);
                float middleAV = middleSP * 0.4f + rand.nextSignedFloat(0.005f);
                float middleER = rand.nextFloat(0.5f);
                float middleED = rand.nextFloat(Math.PI * 2);
                me.set_5(middleEnemySpec, middleX, field.size().y * Field.PIT_SIZE_Y_RATIO, Math.PI, middleSP);
                me.setMiddleEnemyState(middleSP, middleAV, middleER, middleED);
            }

            float x = rand.nextFloat(field.circularDistance());
            x = field.normalizeX(x);
            float sp = 0.15f + rand.nextSignedFloat(0.01f);
            float av = sp * 0.5f + rand.nextSignedFloat(0.005f);
            float dst = sp * 6.0f;
            float er = rand.nextFloat(0.8f);
            float ed = rand.nextFloat(Math.PI * 2);
            Enemy fe = null;
            float fir = 0;
            for (int i = 0; i < smallEnemyNum; i++)
            {
                Enemy e = enemies.getInstance();
                if ((!(((e) != null))))
                    break;
                EnemySpec ses = null;
                int appPattern = formationIdx % 2;
                switch (formationIdx % 3)
                {
                    case 0 or 1:
                        ses = smallEnemy1Spec;
                        break;
                    case 2:
                        ses = smallEnemy2Spec;
                        break;
                }

                e.set_5(ses, x, field.size().y * Field.PIT_SIZE_Y_RATIO + i * dst, Math.PI, sp);
                bool gd = false;
                if (rand.nextFloat(1) < goingDownBeforeStandByRatio)
                    gd = true;
                if ((!(((fe) != null))))
                {
                    e.setSmallEnemyState(sp, av, GameMath.integer((i * (dst / sp))), appPattern, er, ed, gd);
                    fe = e;
                }
                else
                {
                    e.setSmallEnemyState(sp, av, GameMath.integer((i * (dst / sp))), appPattern, er, ed, gd, fir, fe);
                }

                fir = fir + ((1.0f / smallEnemyNum));
            }

            smallEnemyFormationNum--;
            formationIdx++;
            if (smallEnemyFormationNum <= 0)
            {
                stageStarted = true;
                appCnt = 9999999;
            }
            else
            {
                appCnt = appCnt + (appCntInterval * (1 - GameMath.integer(1 / (enemies.num() + 1))));
            }
        }

        appCnt--;
        phaseTime++;
        if ((((((((phaseNum >= 10)) && ((phaseNum % 10 == 0)))) && ((phaseTime == 120)))) && ((gameState.isInGameAndNotGameOver()))))
            Sound.nextBgm();
        cnt++;
        moveOutsidePillars();
        if (enemies.numInScreen() > 0)
            gameState.mulMultiplier(0.999f);
        if ((((stageStarted)) && (((enemies.num() <= 0)))))
            startPhase();
    }

    public void moveOutsidePillars()
    {
        if (cnt % 120 == 0)
        {
            Pillar p = pillars.getInstance();
            if ((p) != null)
                p.set_7(pillarSpec, 180, 0, null, outsidePillarShape, ((GameMath.integer((int)cnt / 120)) % 2 * 2 - 1) * 0.003f, true);
        }
    }

    public void countShotFired()
    {
        if (phaseTime >= PHASE_RESULT_SHOW_CNT)
        {
            shotFiredNum++;
            shotFiredNumTotal++;
        }
    }

    public void countShotHit()
    {
        if (phaseTime >= PHASE_RESULT_SHOW_CNT)
        {
            shotHitNum++;
            shotHitNumTotal++;
        }
    }

    public void draw_0(List<float> model, List<float> color, Blend? blend)
    {
        if ((((((((gameState.mode_0() != GameStateMode.MODERN))) && ((phaseTime < PHASE_RESULT_SHOW_CNT))))) && ((phaseNum > 1))))
        {
            Letter.drawString(model, color, blend, "SHOTS FIRED", 152, 250, 6, LetterDirection.TO_RIGHT, false, 0, 1, 1, 0.33f);
            Letter.drawNum(model, color, blend, shotFiredNumRsl, 480, 250, 6);
            Letter.drawString(model, color, blend, "NUMBER OF HITS", 152, 280, 6, LetterDirection.TO_RIGHT, false, 0, 1, 1, 0.33f);
            Letter.drawNum(model, color, blend, shotHitNumRsl, 480, 280, 6);
            Letter.drawString(model, color, blend, "HIT-MISS RATIO", 152, 310, 6);
            Letter.drawNum(model, color, blend, GameMath.integer((hitRatio * 10000)), 480, 310, 6, 3, -1, 2);
            Letter.drawString(model, color, blend, "BONUS", 200, 350, 6, LetterDirection.TO_RIGHT, false, 0, 1, 0.33f, 0.33f);
            Letter.drawNum(model, color, blend, hitRatioBonus, 440, 350, 6);
        }
        else if (phaseTime < PHASE_RESULT_SHOW_CNT + PHASE_START_SHOW_CNT)
        {
            Letter.drawNum(model, color, blend, phaseNum, 392, 200, 10);
            Letter.drawString(model, color, blend, "PHASE", 232, 200, 10);
        }
    }

    public void drawPhaseNum(List<float> model, List<float> color, Blend? blend)
    {
        Letter.drawNum(model, color, blend, phaseNum, 622, 448, 10);
    }

    public void drawGameover(List<float> model, List<float> color, Blend? blend)
    {
        float hr = 0;
        if (shotFiredNumTotal > 0)
            hr = (float)shotHitNumTotal / shotFiredNumTotal;
        Letter.drawString(model, color, blend, "SHOTS FIRED", 152, 250, 6, LetterDirection.TO_RIGHT, false, 0, 1, 1, 0.33f);
        Letter.drawNum(model, color, blend, shotFiredNumTotal, 480, 250, 6);
        Letter.drawString(model, color, blend, "NUMBER OF HITS", 152, 280, 6, LetterDirection.TO_RIGHT, false, 0, 1, 1, 0.33f);
        Letter.drawNum(model, color, blend, shotHitNumTotal, 480, 280, 6);
        Letter.drawString(model, color, blend, "HIT-MISS RATIO", 152, 310, 6);
        Letter.drawNum(model, color, blend, GameMath.integer((hr * 10000)), 480, 310, 6, 3, -1, 2);
    }

    public int attackSmallEnemyNum()
    {
        return _attackSmallEnemyNum;
    }

    public bool existsCounterBullet()
    {
        return (((((counterBulletEnabled)) && ((stageStarted)))) && (((enemies.numBeforeAlign() <= 0))));
    }
}
