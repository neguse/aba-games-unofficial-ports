// Copyright 2003 Kenta Cho. All rights reserved.
using Lub;
class P47GameManager {

  public bool nowait = false;
  public int difficulty = 0;
  public int parsecSlot = 0;
  public const int ROLL = 0;
  public const int LOCK = 1;
  public int mode = 0;
  public const int TITLE_STATE = 0;
  public const int IN_GAME = 1;
  public const int GAMEOVER = 2;
  public const int PAUSE = 3;
  public int state = 0;

  public Pad pad = new Pad { };
  public const int ENEMY_MAX = 32;
  public P47PrefManager prefManager = new P47PrefManager { };
  public P47Rand rand = new P47Rand { };
  public Field field = new Field { };
  public Ship ship = new Ship { };
  public EnemyPool enemies = new EnemyPool { };
  public ParticlePool particles = new ParticlePool { };
  public FragmentPool fragments = new FragmentPool { };
  public BulletActorPool bullets = new BulletActorPool { };
  public ShotPool shots = new ShotPool { };
  public RollPool rolls = new RollPool { };
  public LockPool targetLocks = new LockPool { };
  public BonusPool bonuses = new BonusPool { };
  public StageManager stageManager = new StageManager { };
  public const int FIRST_EXTEND = 200000;
  public const int EVERY_EXTEND = 500000;
  public const int LEFT_MAX = 4;
  public int left = 0;
  public int score = 0;
  public int extendScore = 0;
  public int cnt = 0;
  public int pauseCnt = 0;
  public const int BOSS_WING_NUM = 4;
  public int bossShield = 0;
  public List<int> bossWingShield = Lists.Repeat(0, BOSS_WING_NUM);
  public static List<float> SLOWDOWN_START_BULLETS_SPEED = [30, 42];
  public float interval = 0;
  public Title title = new Title { };

  public void init() {
    prefManager.init();
    Field.createMeshes();
    field.init();
    Ship.createMeshes();
    ship.init();
    particles.init(128);
    fragments.init(128);
    BulletActor.createMeshes();
    bullets.init(512);
    LetterRender.createMeshes();
    shots.init(32);
    rolls.init(4);
    targetLocks.init(4);
    enemies.init(ENEMY_MAX);
    bonuses.init(128);
    stageManager.init();
    title.init();
    interval = 16;
  }

  public void start() {
    startTitle();
  }

  public void close() {
    SoundManager.close();
    LetterRender.deleteMeshes();
    Field.deleteMeshes();
    Ship.deleteMeshes();
    BulletActor.deleteMeshes();
  }

  public void addScore(int sc) {
    score += sc;
    if (score > extendScore) {
      if (left < LEFT_MAX) {
	SoundManager.playSe(SoundManager.EXTEND);
	left++;
      }
      if (extendScore <= FIRST_EXTEND)
	extendScore = EVERY_EXTEND;
      else
	extendScore += EVERY_EXTEND;
    }
  }

  public void shipDestroyed() {
    if (mode == ROLL)
      releaseRoll();
    else
      releaseLock();
    clearBullets();
    left--;
    if (left < 0)
      startGameover();
  }

  public void addParticle(Vector pos, float deg, float ofs, float speed) {
    var pt = particles.getInstanceForced();
    pt.set(pos, deg, ofs, speed);
  }

  public void addFragments(int n, float x1, float y1, float x2, float y2, float z,
			   float speed, float deg) {
    for (int index0 = 0; index0 < n; index0++) {
      var ft = fragments.getInstanceForced();
      ft.set(x1, y1, x2, y2, z, speed, deg);
    }
  }

  public void addEnemy(Vector pos, float d, EnemyType type, int moveParser) {
    if (enemies.getInstance() is not { } en)
      return;
    en.set(pos, d, type, moveParser);
  }

  public void clearBullets() {
    foreach (var bullet in bullets.pool.actor) if (bullet.isExist) bullet.toRetro();
  }

  public void addBoss(Vector pos, float d, EnemyType type) {
    if (enemies.getInstance() is not { } en)
      return;
    en.setBoss(pos, d, type);
  }

  public void addShot(Vector pos, float deg) {
    if (shots.getInstance() is not { } shot)
      return;
    shot.set(pos, deg);
  }

  public void addRoll() {
    if (rolls.getInstance() is not { } roll)
      return;
    roll.set();
  }

  public void addLock() {
    if (targetLocks.getInstance() is not { } targetLock)
      return;
    targetLock.set();
  }

  public void releaseRoll() {
    foreach (var roll in rolls.pool.actor) if (roll.isExist) roll.released = true;
  }

  public void releaseLock() {
    foreach (var targetLock in targetLocks.pool.actor) if (targetLock.isExist) targetLock.released = true;
  }

  public void addBonus(Vector pos, Vector? ofs, int num) {
    for (int index4 = 0; index4 < num; index4++) {
      if (bonuses.getInstance() is not { } bonus)
	return;
      bonus.set(pos, ofs);
    }
  }

  public void setBossShieldMeter(int bs, int s1, int s2, int s3, int s4, float r) {
    r *= 0.7f;
    bossShield = GameMath.integer(bs * r);
    bossWingShield[0] = GameMath.integer(s1 * r);
    bossWingShield[1] = GameMath.integer(s2 * r);
    bossWingShield[2] = GameMath.integer(s3 * r);
    bossWingShield[3] = GameMath.integer(s4 * r);
  }

  public const int PRACTICE = 0;
  public const int NORMAL = 1;
  public const int HARD = 2;
  public const int EXTREME = 3;
  public const int QUIT = 4;

  public void startStage(int difficulty, int parsecSlot, int startParsec, int mode) {
    enemies.clear();
    bullets.clear();
    this.difficulty = difficulty;
    this.parsecSlot = parsecSlot;
    this.mode = mode;
    int stageType = rand.nextInt(99999);
    switch (difficulty) {
    case PRACTICE:
      stageManager.setRank(1, 4, startParsec, stageType);
      ship.setSpeedRate(0.7f);
      Bonus.setSpeedRate(0.6f);
      break;
    case NORMAL:
      stageManager.setRank(10, 8, startParsec, stageType);
      ship.setSpeedRate(0.9f);
      Bonus.setSpeedRate(0.8f);
      break;
    case HARD:
      stageManager.setRank(22, 12, startParsec, stageType);
      ship.setSpeedRate(1);
      Bonus.setSpeedRate(1);
      break;
    case EXTREME:
      stageManager.setRank(36, 16, startParsec, stageType);
      ship.setSpeedRate(1.2f);
      Bonus.setSpeedRate(1.3f);
      break;
    case QUIT:
      stageManager.setRank(0, 0, 0, 0);
      ship.setSpeedRate(1);
      Bonus.setSpeedRate(1);
      break;
    default:
        break;
    }
  }

  public void initShipState() {
    left = 2;
    score = 0;
    extendScore = FIRST_EXTEND;
    ship.start();
  }

  public void startInGame() {
    state = IN_GAME;
    initShipState();
    startStage(difficulty, parsecSlot, title.getStartParsec(difficulty, parsecSlot), mode);
  }

  public void startTitle() {
    state = TITLE_STATE;
    title.start();
    initShipState();
    bullets.clear();
    ship.cnt = 0;
    startStage(difficulty, parsecSlot, title.getStartParsec(difficulty, parsecSlot), mode);
    cnt = 0;
    Sound.stopMusic();
  }

  public void startGameover() {
    state = GAMEOVER;
    bonuses.clear();
    shots.clear();
    rolls.clear();
    targetLocks.clear();
    setScreenShake(0, 0);
    interval = 16;
    cnt = 0;
    if (score > prefManager.hiScore[mode][difficulty][parsecSlot])
      prefManager.hiScore[mode][difficulty][parsecSlot] = score;
    if (stageManager.parsec > prefManager.reachedParsec[mode][difficulty])
      prefManager.reachedParsec[mode][difficulty] = stageManager.parsec;
    Sound.fadeMusic();
    prefManager.save();
  }

  public void startPause() {
    state = PAUSE;
    pauseCnt = 0;
  }

  public void resumePause() {
    state = IN_GAME;
  }

  public void stageMove() {
    stageManager.move();
  }

  public bool pPrsd = true;

  public void inGameMove() {
    stageMove();
    field.move();
    ship.move();
    bonuses.move();
    shots.move();
    enemies.move();
    if (mode == ROLL)
      rolls.move();
    else
      targetLocks.move();
    BulletActor.resetTotalBulletsSpeed();
    bullets.move();
    particles.move();
    fragments.move();
    moveScreenShake();
    if (pad.pause) {
      if (!pPrsd) {
	pPrsd = true;
	startPause();
      }
    } else {
      pPrsd = false;
    }
    if (!nowait) {
      if (BulletActor.totalBulletsSpeed > SLOWDOWN_START_BULLETS_SPEED[mode]) {
	float sm = BulletActor.totalBulletsSpeed / SLOWDOWN_START_BULLETS_SPEED[mode];
	if (sm > 1.75f)
	  sm = 1.75f;
	interval += (sm * 16 - interval) * 0.1f;
      } else {
	interval += (16 - interval) * 0.08f;
      }
    }
  }

  public bool btnPrsd = true;

  public void titleMove() {
    title.move();
    if (cnt <= 8) {
      btnPrsd = true;
    } else {
      int btn = pad.getButtonState();
      if ((btn & Pad.PAD_BUTTON1) != 0) {
	if (!btnPrsd) {
	  title.setStatus();
	  if (difficulty >= P47PrefManager.DIFFICULTY_NUM)
	    startTitle();
	  else
	    startInGame();
	  return;
	}
      } else if ((btn & Pad.PAD_BUTTON2) != 0) {
	if (!btnPrsd) {
	  title.changeMode();
	  btnPrsd = true;
	}
      } else {
	btnPrsd = false;
      }
    }
    stageMove();
    field.move();
    enemies.move();
    bullets.move();
  }

  public void gameoverMove() {
    bool gotoNextState = false;
    if (cnt <= 64) {
      btnPrsd = true;
    } else {
      if ((pad.getButtonState() & (Pad.PAD_BUTTON1 | Pad.PAD_BUTTON2)) != 0) {
	if (!btnPrsd)
	  gotoNextState = true;
      } else {
	btnPrsd = false;
      }
    }
    if (cnt > 64 && gotoNextState) {
	startTitle();
    } else if (cnt > 500) {
	startTitle();
    }
    field.move();
    enemies.move();
    bullets.move();
    particles.move();
    fragments.move();
  }

  public void pauseMove() {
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

  public void move() {
    if (pad.escape) {
      startTitle();
      return;
    }
    switch (state) {
    case IN_GAME:
      inGameMove();
      break;
    case TITLE_STATE:
      titleMove();
      break;
    case GAMEOVER:
      gameoverMove();
      break;
    case PAUSE:
      pauseMove();
      break;
    default: break;
    }
    cnt++;
  }

  public void inGameDraw(List<float> model, List<float>? color, Blend? blend) {
    field.draw(model, color, blend);
    P47Screen.setRetroColor(0.2f, 0.7f, 0.5f, 1);
    blend = GlBlend.SrcAlphaOneMinusSrcAlpha;
    bonuses.draw(model, color, blend);
    blend = GlBlend.SrcAlphaOne;
    color = [Particle.R, Particle.G, Particle.B, 1];
    var mesh = new Mesh { key = "inGameDraw-particles" };
    particles.draw(mesh, color);
    for (int vi = 0; vi + 1 < mesh.vertexCount(); vi += 2) mesh.Line(vi, vi + 1);
    if (mesh.count() > 0) Gfx.Draw(Game.shader, mesh.count(), mesh.Bindings(model, color, 1),
        new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = blend });
    P47Screen.setRetroColor(Fragment.R, Fragment.G, Fragment.B, 1);
    fragments.draw(model, color, blend);
    P47Screen.setRetroZ(0);
    ship.draw(model, color, blend);
    P47Screen.setRetroColor(0.8f, 0.8f, 0.2f, 0.8f);
    shots.draw(model, color, blend);
    P47Screen.setRetroColor(1.0f, 0.8f, 0.5f, 1);
    if (mode == ROLL)
      rolls.draw(model, color, blend);
    else
      targetLocks.draw(model, color, blend);
    enemies.draw(model, color, blend);
    bullets.draw(model, color, blend);
  }

  public void titleDraw(List<float> model, List<float>? color, Blend? blend) {
    field.draw(model, color, blend);
    enemies.draw(model, color, blend);
    bullets.draw(model, color, blend);
  }

  public void gameoverDraw(List<float> model, List<float>? color, Blend? blend) {
    field.draw(model, color, blend);
    color = [Particle.R, Particle.G, Particle.B, 1];
    var mesh = new Mesh { key = "gameoverDraw-particles" };
    particles.draw(mesh, color);
    for (int vi = 0; vi + 1 < mesh.vertexCount(); vi += 2) mesh.Line(vi, vi + 1);
    if (mesh.count() > 0) Gfx.Draw(Game.shader, mesh.count(), mesh.Bindings(model, color, 1),
        new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = blend });
    P47Screen.setRetroColor(Fragment.R, Fragment.G, Fragment.B, 1);
    fragments.draw(model, color, blend);
    P47Screen.setRetroZ(0);
    enemies.draw(model, color, blend);
    bullets.draw(model, color, blend);
  }

  public void inGameDrawLuminous(List<float> model, List<float>? color, Blend? blend) {
    var mesh = new Mesh { key = "inGameDrawLuminous-particles" };
    particles.drawLuminous(mesh);
    fragments.drawLuminous(mesh);
    for (int vi = 0; vi + 1 < mesh.vertexCount(); vi += 2) mesh.Line(vi, vi + 1);
    if (mesh.count() > 0) Gfx.Draw(Game.shader, mesh.count(), mesh.Bindings(model, color, 1),
        new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = blend });
  }

  public void gameoverDrawLuminous(List<float> model, List<float>? color, Blend? blend) {
    var mesh = new Mesh { key = "gameoverDrawLuminous-particles" };
    particles.drawLuminous(mesh);
    fragments.drawLuminous(mesh);
    for (int vi = 0; vi + 1 < mesh.vertexCount(); vi += 2) mesh.Line(vi, vi + 1);
    if (mesh.count() > 0) Gfx.Draw(Game.shader, mesh.count(), mesh.Bindings(model, color, 1),
        new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = blend });
  }

  public void drawBoard(List<float> model, List<float>? color, Blend? blend, int x, int y, int width, int height) {
    var mesh = new Mesh { key = $"P47GameManager-drawBoard-{x}-{y}" };
    color = [0, 0, 0, 1];
    int part1 = mesh.vertexCount();
    mesh.Vertex(x, y, 0, color);
    mesh.Vertex(x + width, y, 0, color);
    mesh.Vertex(x + width, y + height, 0, color);
    mesh.Vertex(x, y + height, 0, color);
    mesh.Quads(part1, mesh.vertexCount() - part1);

    if (mesh.count() > 0) Gfx.Draw(Game.shader, mesh.count(), mesh.Bindings(model, color, 1),
        new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = blend });
  }

  public void drawSideBoards(List<float> model, List<float>? color, Blend? blend) {
    blend = null;
    drawBoard(model, color, blend, 0, 0, 160, 480);
    drawBoard(model, color, blend, 480, 0, 160, 480);
    blend = GlBlend.SrcAlphaOne;
  }

  public void drawScore(List<float> model, List<float>? color, Blend? blend) {
    LetterRender.drawNum(model, color, blend, score, 120, 28, 25, LetterRender.TO_UP);
    LetterRender.drawNum(model, color, blend, Bonus.bonusScore, 24, 20, 12, LetterRender.TO_UP);
  }

  public void drawLeft(List<float> model, List<float>? color, Blend? blend) {
    if (left < 0)
      return;
    LetterRender.drawString(model, color, blend, "LEFT", 520, 260, 25, LetterRender.TO_DOWN);
    LetterRender.changeColor(LetterRender.RED);
    LetterRender.drawNum(model, color, blend, left, 520, 450, 25, LetterRender.TO_DOWN);
    LetterRender.changeColor(LetterRender.WHITE);
  }

  public void drawParsec(List<float> model, List<float>? color, Blend? blend) {
    int ps = stageManager.parsec;
    if (ps < 10)
      LetterRender.drawNum(model, color, blend, stageManager.parsec, 600, 26, 25, LetterRender.TO_DOWN);
    else if (ps < 100)
      LetterRender.drawNum(model, color, blend, stageManager.parsec, 600, 68, 25, LetterRender.TO_DOWN);
    else
      LetterRender.drawNum(model, color, blend, stageManager.parsec, 600, 110, 25, LetterRender.TO_DOWN);
  }

  public void drawBox(List<float> model, List<float>? color, Blend? blend, int x, int y, int w, int h) {
    var mesh = new Mesh { key = $"P47GameManager-drawBox-{x}-{y}" };
    if (w <= 0)
      return;
    color = [1, 1, 1, 0.5f];
    P47Screen.appendBoxSolid(mesh, color, x, y, w, h);
    color = [1, 1, 1, 1];
    P47Screen.appendBoxLine(mesh, color, x, y, w, h);

    if (mesh.count() > 0) Gfx.Draw(Game.shader, mesh.count(), mesh.Bindings(model, color, 1),
        new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = blend });
  }

  public void drawBossShieldMeter(List<float> model, List<float>? color, Blend? blend) {
    drawBox(model, color, blend, 165, 6, bossShield, 6);
    int y = 24;
    for (int index5 = 0; index5 < BOSS_WING_NUM; index5++) {
      switch (index5 % 2) {
      case 0:
	drawBox(model, color, blend, 165, y, bossWingShield[index5], 6);
	break;
      case 1:
	drawBox(model, color, blend, 475 - bossWingShield[index5], y, bossWingShield[index5], 6);
	y += 12;
	break;
      default:
          break;
      }
    }
  }

  public void drawSideInfo(List<float> model, List<float>? color, Blend? blend) {
    drawSideBoards(model, color, blend);
    drawScore(model, color, blend);
    drawLeft(model, color, blend);
    drawParsec(model, color, blend);
  }

  public void inGameDrawStatus(List<float> model, List<float>? color, Blend? blend) {
    drawSideInfo(model, color, blend);
    if (stageManager.bossSection)
      drawBossShieldMeter(model, color, blend);
  }

  public void titleDrawStatus(List<float> model, List<float>? color, Blend? blend) {
    drawSideBoards(model, color, blend);
    drawScore(model, color, blend);
    title.draw(model, color, blend);
  }

  public void gameoverDrawStatus(List<float> model, List<float>? color, Blend? blend) {
    drawSideInfo(model, color, blend);
    if (cnt > 64) {
      LetterRender.drawString(model, color, blend, "GAME OVER", 220, 200, 15, LetterRender.TO_RIGHT);
    }
  }

  public void pauseDrawStatus(List<float> model, List<float>? color, Blend? blend) {
    drawSideInfo(model, color, blend);
    if ((pauseCnt % 60) < 30)
      LetterRender.drawString(model, color, blend, "PAUSE", 280, 220, 12, LetterRender.TO_RIGHT);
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

  public void draw() {
    List<float> model = setEyepos();
    List<float>? color = null; Blend? blend = GlBlend.SrcAlphaOne;
    switch (state) {
    case IN_GAME or PAUSE:
      inGameDraw(model, color, blend);
      break;
    case TITLE_STATE:
      titleDraw(model, color, blend);
      break;
    case GAMEOVER:
      gameoverDraw(model, color, blend);
      break;
    default: break;
    }
    model = Transform.Ortho();
    switch (state) {
    case IN_GAME:
      inGameDrawStatus(model, color, blend);
      break;
    case TITLE_STATE:
      titleDrawStatus(model, color, blend);
      break;
    case GAMEOVER:
      gameoverDrawStatus(model, color, blend);
      break;
    case PAUSE:
      pauseDrawStatus(model, color, blend);
      break;
    default: break;
    }
  }
}
