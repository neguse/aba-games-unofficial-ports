// Copyright 2004 Kenta Cho. All rights reserved.
class StageManager {

  public const int STAGE_NUM = 5;
  public float rank = 0;
  public float speedRank = 0;

  public const int APPEARANCE_MAX = 8;
  public List<EnemyAppearancePattern> current = [];
  public int patternIndex = 0;
  // 次に出す敵。全部出したら null。
  public EnemyAppearancePattern? nextApp = null;
  public int cnt = 0;
  public List<EnemyAppearance> appearance = [];
  public int eaIdx = 0;
  public Rand rand = new Rand { };
  public int warningCnt = 0;
  public bool bossComing = false;

  public void init() {
    for (int i = 0; i < APPEARANCE_MAX; i++) appearance.Add(new EnemyAppearance { });
    eaIdx = appearance.Count;
  }

  public void start(int sn) {
    var stage = GameData.stage[sn];
    current = stage.pattern;
    patternIndex = 0;
    nextApp = current[patternIndex];
    patternIndex++;
    rand.setSeed(stage.randSeed);
    warningCnt = stage.warningCnt;
    BulletInst.setRandSeed(stage.randSeed);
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
    var manager = Game.manager;
    var field = Game.manager.field;
    while (nextApp is { } next && next.startTime <= cnt) {
      setAppearance(next, bossComing);
      if (bossComing)
	bossComing = false;
      if (patternIndex >= current.Count) {
	nextApp = null;
	break;
      }
      nextApp = current[patternIndex];
      patternIndex++;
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
      if (ea.cnt < 0 || ea.pattern is not { } p)
	continue;
      if (ea.wait && Enemy.totalNum <= 0)
	ea.wait = false;
      if ((ea.cnt % p.interval) == 0) {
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
	default:
	  break;
	}
	if (!ea.wait)
	  addEnemy(x, y, p.spec, p.move, ea.isBoss);
      }
      ea.cnt++;
      if (ea.cnt >= p.duration) {
	ea.cnt = -1;
	continue;
      }
    }
  }

  public void addEnemy(float x, float y, EnemySpec spec, EnemyMovePattern move, bool isBoss) {
    var enemies = Game.manager.enemies;
    if (enemies.getInstance() is not { } en)
      return;
    en.set(x, y, spec, move, isBoss);
  }

  public void setRank(float r) {
    rank = r * 0.24f;
  }
}

class EnemyAppearance {

  public EnemyAppearancePattern? pattern = null;
  public int cnt = 0;
  public bool wait = false;
  public bool isBoss = false;
}
