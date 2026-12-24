// Copyright 2004 Kenta Cho. All rights reserved.
using static GameMath;
class StageManager {

  public const int STAGE_NUM = 5;
  public float rank = 0;
  public float speedRank = 0;

  public const int APPEARANCE_MAX = 8;
  public required GameManager manager;
  public required EnemyPool enemies;
  public required Field field;
  // TODO(tcs): fill this list: every item needs a value
  public List<StagePattern> stage = [];
  // TODO(tcs): give current a value
  public List<EnemyAppearancePattern> current;
  public int patternIndex = 0;
  // TODO(tcs): give nextApp a value
  public EnemyAppearancePattern nextApp;
  public int cnt = 0;
  // TODO(tcs): fill this list: every item needs a value
  public List<EnemyAppearance> appearance = [];
  public int eaIdx = 0;
  public required Rand rand;
  public int warningCnt = 0;
  public bool bossComing = false;

  public static StageManager Make(GameManager manager, EnemyPool enemies, Field field)
  {
      var stageManager = new StageManager { manager = manager, enemies = enemies, field = field, rand = Rand.Make() };
      for (int _i = 0; _i < APPEARANCE_MAX; _i++) { stageManager.appearance[_i] = new EnemyAppearance { }; }
      stageManager.eaIdx = stageManager.appearance.Count;
      stageManager.stage = GameData.stage;
      return stageManager;
  }

  public void start(int sn) {
    current = stage[sn].pattern;
    patternIndex = 0;
    nextApp = current[patternIndex];
    patternIndex++;
    rand.setSeed(stage[sn].randSeed);
    warningCnt = stage[sn].warningCnt;
    BulletInst.setRandSeed(stage[sn].randSeed);
    cnt = 0;
    bossComing = false;
    rank = 0;
    speedRank = 1;
    foreach (var ea in appearance)
      ea.cnt = -1;
  }

  public void setAppearance(EnemyAppearancePattern eap, bool isBoss) {
    eaIdx--;
    if (eaIdx < 0)
      eaIdx = appearance.Count - 1;
    EnemyAppearance ea = appearance[eaIdx];
    ea.pattern = eap;
    ea.cnt = 0;
    ea.wait = eap.waitTillEnemiesDestroyed;
    ea.isBoss = isBoss;
  }

  public void move() {
    if (nextApp != null) {
      while (nextApp.startTime <= cnt) {
	setAppearance(nextApp, bossComing);
	if (bossComing)
	  bossComing = false;
	if (patternIndex >= current.Count) {
	  nextApp = null;
	  break;
	}
	nextApp = current[patternIndex];
    patternIndex++;
      }
    }
    cnt++;
    if (cnt == warningCnt) {
      manager.drawWarning();
      bossComing = true;
      Music.fadeMusic();
    }
    if (cnt >= warningCnt && cnt <= warningCnt + 200 && (cnt - warningCnt) % 100 == 0)
      SoundManager.playSe(Se.WARNING);
    if (cnt == warningCnt + 240) {
      if (manager.stage == STAGE_NUM - 1)
	SoundManager.playBgm(Bgm.LAST_BOSS);
      else
	SoundManager.playBgm(Bgm.BOSS);
    }
    foreach (var ea in appearance) {
      if (ea.cnt < 0)
	continue;
      if (ea.wait && Enemy.totalNum <= 0)
	ea.wait = false;
      if ((ea.cnt % ea.pattern.interval) == 0) {
	EnemyAppearancePattern p = ea.pattern;
	float x = 0;
	float y = 0;
	switch (p.posType) {
	case AppearancePos.FRONT:
	  x = field.size.x - p.spec.sizeXm * 1.1f;
	  y = field.size.y * (p.pos + rand.nextSignedFloat(p.width));
	  break;
	case AppearancePos.TOP:
	  x = field.size.x * (p.pos + rand.nextSignedFloat(p.width));
	  y = field.size.y - p.spec.sizeYm * 1.1f;
	  break;
	}
	if (!ea.wait)
	  addEnemy(x, y, p.spec, p.move, ea.isBoss);
      }
      ea.cnt++;
      if (ea.cnt >= ea.pattern.duration) {
	ea.cnt = -1;
	continue;
      }
    }
  }

  public void addEnemy(float x, float y, EnemySpec spec, EnemyMovePattern move, bool isBoss) {
    Enemy en = (Enemy) enemies.getInstance();
    if (en == null)
      return;
    en.set(x, y, spec, move, isBoss);
  }

  public void setRank(float r) {
    rank = r * 0.24f;
  }
}

class EnemyAppearance {

  // TODO(tcs): give pattern a value
  public EnemyAppearancePattern pattern;
  public int cnt = 0;
  public bool wait = false;
  public bool isBoss = false;
}
