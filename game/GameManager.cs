// Copyright 2004 Kenta Cho. All rights reserved.
using static GameMath;
using Lub;
class GameManager {

  public bool nowait = false;
  public int state = 0;
  public int stage = 0;
  public int mode = GameMode.EXTRA;

  // TODO(tcs): give pad a value
  public Pad pad;
  // TODO(tcs): give prefManager a value
  public PrefManager prefManager;
  // TODO(tcs): give stageManager a value
  public StageManager stageManager;
  // TODO(tcs): give rand a value
  public Rand rand;
  // TODO(tcs): give field a value
  public Field field;
  // TODO(tcs): give ship a value
  public Ship ship;
  // TODO(tcs): give particles a value
  public ParticlePool particles;
  // TODO(tcs): give fragments a value
  public ActorPool fragments;
  // TODO(tcs): give bullets a value
  public BulletActorPool bullets;
  // TODO(tcs): give enemies a value
  public EnemyPool enemies;
  // TODO(tcs): give splinters a value
  public SplinterPool splinters;
  // TODO(tcs): give signs a value
  public ActorPool signs;
  // TODO(tcs): give gauge a value
  public DamageGauge gauge;
  // TODO(tcs): give letters a value
  public MobileLetterPool letters;
  // TODO(tcs): give attractManager a value
  public AttractManager attractManager;
  public int cnt = 0;
  public int pauseCnt = 0;
  public const float SLOWDOWN_START_BULLETS_SPEED = 30;
  public float interval = 0;
  public int score = 0;
  public const int LEFT_BONUS_NORMAL = 10000;
  public const int LEFT_BONUS_EXTRA = 30000;
  public int leftBonus = 0;
  public const int LEFT_NUM = 2;
  public int left = 0;
  public const int FIRST_EXTEND_NORMAL = 100000;
  public const int EVERY_EXTEND_NORMAL = 300000;
  public const int FIRST_EXTEND_EXTRA = 200000;
  public const int EVERY_EXTEND_EXTRA = 500000;
  public int firstExtend = 0;
  public int everyExtend = 0;
  public int extendScore = 0;
  public const int BOSSTIMER_FREEZED = 999999999;
  public int bossTimer = 0;
  public const int STAGE_END_CNT = 360;
  public int bossDstCnt = 0;
  public const int CREDIT_NUM = 2;
  public int credit = 0;

  public void init() {
    GameData.Initialize();
    pad = new Pad { };
    prefManager = PrefManager.Make();
    rand = Rand.Make();
    field = new Field { };
    field.init();
    ParticleInitializer pi = new ParticleInitializer { };
    particles = ParticlePool.Make(128, pi);
    Fragment fragmentClass = new Fragment { };
    FragmentInitializer fi = new FragmentInitializer { };
    fragments = ActorPool.Make(128, fragmentClass, fi);
    ship = new Ship { };
    ship.init(pad, field, particles, fragments, this);
    SplinterInitializer si = new SplinterInitializer { ship = ship, field = field, particles = particles, manager = this };
    splinters = SplinterPool.Make(144, si);
    BulletActorInitializer bi = new BulletActorInitializer
    {
        field = field,
        ship = ship,
        particles = particles,
        splinters = splinters,
    };
    bullets = BulletActorPool.Make(512, bi);
    ship.setBulletActorPool(bullets);
    ship.initStuckEnemies(splinters);
    gauge = DamageGauge.Make();
    EnemyInitializer ei = new EnemyInitializer
    {
        manager = this,
        field = field,
        bullets = bullets,
        ship = ship,
        splinters = splinters,
        particles = particles,
        fragments = fragments,
        gauge = gauge,
    };
    enemies = EnemyPool.Make(64, ei);
    bullets.setEnemies(enemies);
    ScoreSignInitializer ssi = new ScoreSignInitializer { };
    ScoreSign scoreSignClass = new ScoreSign { };
    signs = ActorPool.Make(32, scoreSignClass, ssi);
    MobileLetterInitializer mli = new MobileLetterInitializer { };
    letters = MobileLetterPool.Make(32, mli, field);
    stageManager = StageManager.Make(this, enemies, field);
    bullets.setStageManager(stageManager);
    attractManager = new AttractManager { pad = pad, prefManager = prefManager, gameManager = this };
    SoundManager.init(this);
    Tumiki.createMeshes();
    LetterRender.createMeshes();
  }

  public void start() {
    stage = 0;
    startTitle();
  }

  public void close() {

    SoundManager.close();
    LetterRender.deleteMeshes();
    Tumiki.deleteMeshes();
  }

  public void startTitle() {
    state = GameState.TITLE;
    Music.haltMusic();
    if (stage >= StageManager.STAGE_NUM)
      stage = StageManager.STAGE_NUM - 1;
    field.start(stage);
    field.setGroundY(0);
    letters.clear();
    signs.clear();
    attractManager.startTitle();
  }

  public void startInGame() {
    state = GameState.IN_GAME;
    score = 0;
    left = LEFT_NUM;
    if (mode == GameMode.NORMAL) {
      firstExtend = FIRST_EXTEND_NORMAL;
      everyExtend = EVERY_EXTEND_NORMAL;
      leftBonus = LEFT_BONUS_NORMAL;
    } else {
      firstExtend = FIRST_EXTEND_EXTRA;
      everyExtend = EVERY_EXTEND_EXTRA;
      leftBonus = LEFT_BONUS_EXTRA;
    }
    extendScore = firstExtend;
    startStage();
    field.setGroundY(0);
    Splinter.setSignNum(0);
    signs.clear();
  }

  public void startInGameFirst() {
    stage = 0;
    startInGame();
    state = GameState.START_GAME;
    ship.startStage();
    Splinter.setSignNum(2);
    credit = CREDIT_NUM;
  }

  public void startEnding() {
    state = GameState.END_GAME;
    ship.backToHome();
    addScore(left * leftBonus, ship.pos);
    left = 0;
    credit = 0;
    letters.add("MISSION COMPLETED!", 110, 400, 12, 500, 1);
    SoundManager.playBgmOnce(Bgm.ENDING);
  }

  public void drawWarning() {
    letters.add("WARNING", 132, 210, 32, 250, 0);
    letters.add("HERE COMES A GIGANTIC TOY", 80, 280, 10, 250, -3);
  }

  public void setInGame() {
    state = GameState.IN_GAME;
  }

  public static List<string> stageMessage =
    [
     "WE ARE TUMIKI FIGHTERS!",
     "JUST OVER THE HORIZON",
     "PANIC ON MEADOW",
     "COASTLINE UNDER FIRE",
     "JUNK CITY CENTRAL"
    ];
  public void startStage() {
    fragments.clear();
    particles.clear();
    letters.clear();
    enemies.clear();
    bullets.clear();
    splinters.clear();
    ship.start();
    stageManager.start(stage);
    field.start(stage);
    gauge.init();
    bossTimer = BOSSTIMER_FREEZED;
    bossDstCnt = -1;
    letters.add($"STAGE {stage + 1}", 180, 150, 24, 240, -4);
    letters.add(stageMessage[stage], 320 - stageMessage[stage].ByteCount() * 10, 270, 10, 240, -2);
    int si = stage % (SoundManager.STAGE_BGM_NUM * 2 - 1);
    if (si >= SoundManager.STAGE_BGM_NUM)
      si = SoundManager.STAGE_BGM_NUM * 2 - si - 2;
    SoundManager.playBgm(Bgm.STG1 + si);
  }

  public void startGameover() {
    state = GameState.GAMEOVER;
    setScreenShake(0, 0);
    letters.clear();
    cnt = 0;
    prefManager.setHiScore(score, stage);
    Music.fadeMusic();
  }

  public void startPause() {
    state = GameState.PAUSE;
    pauseCnt = 0;
  }

  public void resumePause() {
    state = GameState.IN_GAME;
  }

  public void addScore(int sc, Vector pos) {
    if (sc <= 0)
      return;
    score += sc;
    ScoreSign ss = (ScoreSign) signs.getInstanceForced();
    float s = 0.3f + (float) sc / 3000;
    if (s > 1.2f)
      s = 1.2f;
    ss.set(pos, sc, s);
    if (score > extendScore) {
      SoundManager.playSe(Se.EXTEND);
      left++;
      if (extendScore <= firstExtend)
	extendScore = everyExtend;
      else
	extendScore += everyExtend;
    }
  }

  public void shipDestroyed() {
    bullets.clearVisible();
    left--;
    if (left < 0)
      startGameover();
  }

  public int bossDestroyed() {
    Music.fadeMusic();
    bullets.clearVisible();
    ship.breakStuckEnemies();
    bullets.clear();
    if (bossDstCnt < 0)
      bossDstCnt = 0;

    int bs = ((int) bossTimer / 60) * 10 + 10000;
    if (bs > 20000)
      bs = 20000;
    else if (bs < 10000)
      bs = 10000;
    if (mode == GameMode.EXTRA)
      bs *= 3;
    return bs;
  }

  public void bossInAttack(int tm) {
    bossTimer = integer(tm * 16.66667f);
  }

  public void setRank(float r) {
    stageManager.setRank(r);
  }

  public void move() {
    if (pad.escape) {
      startTitle();
      return;
    }
    switch (state) {
    case GameState.START_GAME or GameState.IN_GAME or GameState.END_GAME:
      moveInGame();
      break;
    case GameState.GAMEOVER:
      moveGameover();
      break;
    case GameState.PAUSE:
      movePause();
      break;
    case GameState.TITLE:
      moveTitle();
      break;
    }
    cnt++;
  }

  public bool pPrsd = true;

  public void moveInGame() {
    if (bossDstCnt > STAGE_END_CNT - 120 && stage >= StageManager.STAGE_NUM - 1) {
      stage++;
      bossDstCnt = -1;
      bossTimer = BOSSTIMER_FREEZED;
      startEnding();
      return;
    }
    if (bossDstCnt > STAGE_END_CNT) {
      stage++;
      startStage();
      return;
    } else if (bossDstCnt == STAGE_END_CNT - 119) {
      SoundManager.playSe(Se.PROPELLER);
    }
    if (state == GameState.IN_GAME)
      stageManager.move();
    field.move();
    splinters.move();
    if (bossDstCnt > STAGE_END_CNT - 120) {
      bullets.clearVisible();
      bullets.clear();
      ship.endMove();
    } else if (state == GameState.IN_GAME) {
      ship.move();
    } else if (state == GameState.START_GAME) {
      ship.startMove();
    } else {
      ship.backToHomeMove();
    }
    BulletActor.resetTotalBulletsSpeed();
    bullets.move();
    Enemy.resetTotalNum();
    enemies.move();
    particles.move();
    fragments.move();
    signs.move();
    gauge.move();
    letters.move();
    moveScreenShake();
    Tumiki.move();
    if (bossDstCnt >= 0) {
      bossDstCnt++;
      ship.breakStuckEnemies();
    } else if (bossTimer < BOSSTIMER_FREEZED) {
      bossTimer -= 17;
      if (bossTimer < 0) {
	bullets.clearVisible();
	bullets.clear();
	ship.breakStuckEnemies();
	bossTimer = 0;
	bossDstCnt = 0;
	Music.fadeMusic();
      }
    }
    if (pad.pause) {
      if (!pPrsd) {
	pPrsd = true;
	if (state == GameState.IN_GAME)
	  startPause();
      }
    } else {
      pPrsd = false;
    }

  }

  public bool btnPrsd = false;
  public bool arwPrsd = false;
  public bool isContinue = false;

  public void moveGameover() {
    bool gotoNextState = false;
    if (cnt == 48)
      letters.add("GAME OVER", 100, 230, 28, 400, 4);
    if (cnt <= 64) {
      arwPrsd = true; btnPrsd = arwPrsd;
      isContinue = false;
    } else {
      if ((pad.getButtonState() & (Pad.PAD_BUTTON1 | Pad.PAD_BUTTON2)) != 0) {
	if (!btnPrsd)
	  gotoNextState = true;
      } else {
	btnPrsd = false;
      }
      if (credit > 0) {
	int key = (pad.getPadState() & (Pad.PAD_LEFT | Pad.PAD_RIGHT));
	if (key != 0) {
	  if (!arwPrsd) {
	    arwPrsd = true;
	    if ((key & Pad.PAD_LEFT) != 0)
	      isContinue = true;
	    if ((key & Pad.PAD_RIGHT) != 0)
	      isContinue = false;
	  }
	} else {
	  arwPrsd = false;
	}
      }
    }
    if ((cnt > 64 && gotoNextState) || cnt > 700) {
      if (isContinue && cnt <= 700) {
	credit--;
	startInGame();
      } else {
	startTitle();
      }
    }
    field.move();
    bullets.move();
    enemies.move();
    particles.move();
    fragments.move();
    letters.move();
    Tumiki.move();
  }

  public void movePause() {
    pauseCnt++;
    if (pad.pause) {
      if (!pPrsd) {
	pPrsd = true;
	resumePause();
      }
    } else {
      pPrsd = false;
    }
  }

  public void moveTitle() {
    attractManager.moveTitle();
    field.move();
    Tumiki.move();
  }

  public void draw() {
    List<float> model = Transform.Ortho(); List<float> tint = null;
    Blend? blend = null; bool depth = false; GfxCull cull = GfxCull.None; float width = 1;
    cull = GfxCull.None;
    field.drawBack(model, tint, blend, depth, cull, width);
    cull = GfxCull.Front;
    model = setEyepos();
    switch (state) {
    case GameState.START_GAME or GameState.IN_GAME or GameState.PAUSE or GameState.END_GAME:
      drawInGame(model, tint, blend, depth, cull, width);
      break;
    case GameState.GAMEOVER:
      drawGameover(model, tint, blend, depth, cull, width);
      break;
    case GameState.TITLE:
      drawTitle(model, tint, blend, depth, cull, width);
      break;
    }
    model = Transform.Ortho(); depth = false;
    cull = GfxCull.None;
    letters.draw(model, tint, blend);
    switch (state) {
    case GameState.IN_GAME:
      drawStatusInGame(model, tint, blend, depth, cull, width);
      break;
    case GameState.GAMEOVER or GameState.END_GAME:
      drawStatusGameover(model, tint, blend, depth, cull, width);
      break;
    case GameState.PAUSE:
      drawStatusPause(model, tint, blend, depth, cull, width);
      break;
    case GameState.TITLE:
      drawStatusTitle(model, tint, blend, depth, cull, width);
      break;
    case GameState.START_GAME:
      break;
    }
    cull = GfxCull.Front;

  }

  public void drawInGame(List<float> model, List<float> tint, Blend? blend, bool depth, GfxCull cull, float width) {
    depth = true;
    field.draw(model, tint, blend, depth, cull, width);
    enemies.draw(model, tint, blend);
    splinters.draw(model, tint, blend);
    if (state == GameState.START_GAME)
      ship.drawFriendly(model, tint, blend, depth, cull, width);
    else if (state == GameState.END_GAME)
      ship.drawFriendlyBack(model, tint, blend, depth, cull, width);
    ship.draw(model, tint, blend, depth, cull, width);
    depth = false;
    blend = GlBlend.SrcAlphaOne;
    var mesh = new Mesh { key = "particles" };
    particles.draw(model, tint, blend, mesh);
    mesh.Quads(0, mesh.vertexCount());
    if (mesh.count() > 0) Gfx.Draw(Game.shader, mesh.count(), mesh.Bindings(model, tint, 1), new DrawOptions { Depth = false, Cull = cull, Blend = blend });
    blend = null;
    fragments.draw(model, tint, blend);
    bullets.drawShots(model, tint, blend, depth, cull, width);
    signs.draw(model, tint, blend);
    depth = true;
    gauge.draw(model, tint, blend, depth, cull, width);
    drawLeft(model, tint, blend, depth, cull, width);
    depth = false;
    width = 2;
    bullets.drawBullets(model, tint, blend, depth, cull, width);
    width = 1;
  }

  public void drawGameover(List<float> model, List<float> tint, Blend? blend, bool depth, GfxCull cull, float width) {
    depth = true;
    field.draw(model, tint, blend, depth, cull, width);
    enemies.draw(model, tint, blend);
    depth = false;
    blend = GlBlend.SrcAlphaOne;
    var mesh = new Mesh { key = "particles" };
    particles.draw(model, tint, blend, mesh);
    mesh.Quads(0, mesh.vertexCount());
    if (mesh.count() > 0) Gfx.Draw(Game.shader, mesh.count(), mesh.Bindings(model, tint, 1), new DrawOptions { Depth = false, Cull = cull, Blend = blend });
    blend = null;
    fragments.draw(model, tint, blend);
    bullets.drawShots(model, tint, blend, depth, cull, width);
  }

  public void drawTitle(List<float> model, List<float> tint, Blend? blend, bool depth, GfxCull cull, float width) {
    depth = true;
    field.draw(model, tint, blend, depth, cull, width);
    depth = false;
  }

  public void drawInfo(List<float> model, List<float> tint, Blend? blend, bool depth, GfxCull cull, float width) {
    LetterRender.drawString(model, tint, blend, depth, cull, width, "SCORE", 4, 4, 12, LetterDirection.TO_RIGHT, -3);
    LetterRender.drawNum(model, tint, blend, depth, cull, width, score, 300, 4, 12, LetterDirection.TO_RIGHT, 3);
    if (bossTimer < BOSSTIMER_FREEZED && (bossDstCnt & 31) > 8) {
      LetterRender.drawTime(model, tint, blend, depth, cull, width, bossTimer, 600, 32, 10, 3);
    }
  }

  public void drawLeft(List<float> model, List<float> tint, Blend? blend, bool depth, GfxCull cull, float width) {
    float x = -field.size.x * 0.85f;
    float sz = 0.4f;
    int i = 0;
    while (i < left)
    {
      List<float> parent1 = model;
      model = Transform.Scale(model, sz, sz, sz);
      ship.drawLeft(model, tint, blend, depth, cull, width, x / sz, -field.size.y * 0.82f / sz, 1 / sz);
      model = parent1;
        i++;
        x += 2;
    }
  }

  public void drawStatusInGame(List<float> model, List<float> tint, Blend? blend, bool depth, GfxCull cull, float width) {
    drawInfo(model, tint, blend, depth, cull, width);
  }

  public void drawStatusGameover(List<float> model, List<float> tint, Blend? blend, bool depth, GfxCull cull, float width) {
    drawInfo(model, tint, blend, depth, cull, width);
    if (credit > 0 && cnt > 64) {
      LetterRender.drawString(model, tint, blend, depth, cull, width, "CONTINUE", 280, 400, 10, LetterDirection.TO_RIGHT, 1);
      if (isContinue) {
	LetterRender.drawString(model, tint, blend, depth, cull, width, "YES", 480, 400, 12, LetterDirection.TO_RIGHT, 0);
	LetterRender.drawString(model, tint, blend, depth, cull, width, "NO", 562, 402, 8, LetterDirection.TO_RIGHT, 2);
      } else {
	LetterRender.drawString(model, tint, blend, depth, cull, width, "YES", 483, 402, 8, LetterDirection.TO_RIGHT, 2);
	LetterRender.drawString(model, tint, blend, depth, cull, width, "NO", 560, 400, 12, LetterDirection.TO_RIGHT, 0);
      }
      LetterRender.drawString(model, tint, blend, depth, cull, width, $"CREDIT {credit}", 32, 420, 8,
			      LetterDirection.TO_RIGHT, 3);
    }
  }

  public void drawStatusPause(List<float> model, List<float> tint, Blend? blend, bool depth, GfxCull cull, float width) {
    drawInfo(model, tint, blend, depth, cull, width);
    if ((pauseCnt % 60) < 30)
      LetterRender.drawString(model, tint, blend, depth, cull, width, "PAUSE", 280, 220, 12, LetterDirection.TO_RIGHT, -5);
  }

  public void drawStatusTitle(List<float> model, List<float> tint, Blend? blend, bool depth, GfxCull cull, float width) {
    attractManager.drawTitle(model, tint, blend, depth, cull, width);
  }

  public int screenShakeCnt = 0;
  public float screenShakeIntense = 0;

  public void setScreenShake(int cnt, float intense) {
    screenShakeCnt = cnt;
    screenShakeIntense = intense;
  }

  public void moveScreenShake() {
    if (screenShakeCnt > 0)
      screenShakeCnt--;
  }

  public List<float> setEyepos() {
    float x = 0;
    float y = 0;
    if (screenShakeCnt > 0) {
      x = rand.nextSignedFloat(screenShakeIntense * (screenShakeCnt + 10));
      y = rand.nextSignedFloat(screenShakeIntense * (screenShakeCnt + 10));
    }
    return Transform.Translate(Transform.Perspective(), x, y, -field.eyeZ);
  }
}
  static class GameState { public const int START_GAME = 0; public const int IN_GAME = 1; public const int GAMEOVER = 2; public const int PAUSE = 3; public const int TITLE = 4; public const int END_GAME = 5; }
  static class GameMode { public const int NORMAL = 0; public const int EXTRA = 1; }
