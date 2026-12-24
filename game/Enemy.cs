// Copyright 2004 Kenta Cho. All rights reserved.
using static GameMath;
using Lub;
class Enemy: Actor {
  public bool isExist = false;
  public bool getExist() { return isExist; }
  public void setExist(bool value) { isExist = value; }

  public static int totalNum = 0;

  // TODO(tcs): give manager a value
  public GameManager manager;
  // TODO(tcs): give field a value
  public Field field;
  // TODO(tcs): give bullets a value
  public BulletActorPool bullets;
  // TODO(tcs): give ship a value
  public Ship ship;
  // TODO(tcs): give splinters a value
  public SplinterPool splinters;
  // TODO(tcs): give particles a value
  public ParticlePool particles;
  // TODO(tcs): give fragments a value
  public ActorPool fragments;
  // TODO(tcs): give gauge a value
  public DamageGauge gauge;
  // TODO(tcs): give spec a value
  public EnemySpec spec;
  public const int PARTS_MAX_NUM = 8;
  // TODO(tcs): fill this list: every item needs a value
  public List<EnemyPart> parts = [];
  public int partsNum = 0;
  public int fireCnt = 0;
  public int attackFormIdx = 0;
  public int attackPtnIdx = 0;
  public int barragePtnIdx = 0;
  // TODO(tcs): give pos a value
  public Vector pos;
  public int cnt = 0;
  // TODO(tcs): give mv a value
  public EnemyMovement mv;
  public bool isBoss = false;

  public static void resetTotalNum() {
    totalNum = 0;
  }

  public Actor newActor() {
    return new Enemy { };
  }

  public void init(ActorInitializer ini) {
    EnemyInitializer ei = (EnemyInitializer) ini;
    manager = ei.manager;
    field = ei.field;
    bullets = ei.bullets;
    ship = ei.ship;
    splinters = ei.splinters;
    particles = ei.particles;
    fragments = ei.fragments;
    gauge = ei.gauge;
    pos = new Vector { };
    mv = EnemyMovement.Make();
    for (int _i = 0; _i < PARTS_MAX_NUM; _i++) { parts[_i] = EnemyPart.Make(ship, bullets, fragments); }
  }

  public void set(float x, float y, EnemySpec spec, EnemyMovePattern mp, bool isBoss) {
    pos.x = x;
    pos.y = y;
    this.spec = spec;
    this.isBoss = isBoss;
    partsNum = 0;
    foreach (var eps in spec.parts) {
      parts[partsNum].set(eps);
      partsNum++;
    }
    for (int j = 0; j < partsNum - 1; j++)
      for (int i = j + 1; i < partsNum; i++)
	parts[j].addCoverPart(parts[i]);
    fireCnt = 0;
    attackFormIdx = 0;
    attackPtnIdx = 0;
    barragePtnIdx = 0;
    if (mp is BulletMLMovePattern bm) {
      mv.moveBullet = bullets.addMoveBullet(bm.parser, bm.speed, x, y, bm.deg, ship);
    } else {
      mv.moveBullet = null;
      PointsMovePattern pm = (PointsMovePattern) mp;
      mv.pattern = pm;
      mv.movePointIdx = 0;
      mv.deg = pm.deg;
      mv.onRoute = false;
      mv.reachFirstPointFirst = false; mv.reachFirstPoint = mv.reachFirstPointFirst;
      mv.withdraw = false;
      mv.withdrawPos.x = pos.x;
      mv.withdrawPos.y = pos.y;
    }
    cnt = 0;
    isExist = true;
  }

  public void remove() {
    for (int i = 0 ; i < partsNum; i++) {
      EnemyPart p = parts[i];
      p.remove();
    }
    mv.moveBullet.removeForced();
    isExist = false;
  }

  public void breakIntoFragments() {
    for (int i = 0 ; i < partsNum; i++) {
      EnemyPart p = parts[i];
      if (p.shield > 0)
	p.breakIntoFragments(pos);
    }
  }

  public void movePatternChanged() {
    mv.movePointIdx = 0;
    mv.reachFirstPoint = false;
  }

  public static float BOSS_MOVE_DEG = 0.04f;

  public void movePointsMove() {
    Vector aim = null;
    float ax = 0;
    float ay = 0;
    float speed = 0;
    // TODO(tcs): fill this list: every item needs a value
    List<Vector> pt = [];
    if (!mv.withdraw) {
      MoveRoute route = mv.pattern.route(barragePtnIdx);
      pt = route.point;
      speed = route.speed;
      if (!mv.reachFirstPointFirst)
	speed *= 3;
      else if (!mv.reachFirstPoint)
	speed *= 2;
      if (mv.movePointIdx >= pt.Count)
	mv.movePointIdx = 0;
      aim = pt[mv.movePointIdx];
      if (cnt >= mv.pattern.withdrawCnt) {
	mv.withdraw = true;
	mv.onRoute = false;
      }
    }
    if (mv.withdraw) {
      ax = mv.withdrawPos.x;
      ay = mv.withdrawPos.y;
      speed = mv.pattern.route(PointsMovePattern.BASIC_PATTERN_IDX).speed * 2;
    } else {
      ax = aim.x * field.size.x;
      ay = aim.y * field.size.x;
    }
    float d = atan2(ax - pos.x, ay - pos.y);
    float od = d - mv.deg;
    if (od > PI)
      od -= PI * 2;
    else if (od < -PI)
      od += PI * 2;
    float aod = fabs(od);
    if (aod < BOSS_MOVE_DEG) {
      mv.deg = d;
    } else if (od > 0) {
      mv.deg += BOSS_MOVE_DEG;
      if (mv.deg >= PI * 2)
	mv.deg -= PI * 2;
    } else {
      mv.deg -= BOSS_MOVE_DEG;
      if (mv.deg < 0)
	mv.deg += PI * 2;
    }
    pos.x += sin(mv.deg) * speed;
    pos.y += cos(mv.deg) * speed;
    if (!mv.onRoute) {
      if (aod < PI / 2) {
	mv.onRoute = true;
      }
    } else {
      if (aod > PI / 2) {
	if (mv.withdraw) {
	  remove();
	  return;
	}
	if (isBoss && !mv.reachFirstPointFirst)
	  manager.bossInAttack(mv.pattern.withdrawCnt);
	mv.reachFirstPointFirst = true; mv.reachFirstPoint = mv.reachFirstPointFirst;
	mv.onRoute = false;
	mv.movePointIdx++;
	if (mv.movePointIdx >= pt.Count)
	  mv.movePointIdx = 0;
      }
    }
  }

  public void addTopBullets() {
    for (int i = 0 ; i < partsNum; i++)
      parts[i].addTopBullets(barragePtnIdx);
    setTopBulletsPos();
  }

  public void removeTopBullets() {
    for (int i = 0 ; i < partsNum; i++)
      parts[i].removeTopBullets();
  }

  public void setTopBulletsPos() {
    for (int i = 0 ; i < partsNum; i++)
      parts[i].setTopBulletsPos(pos.x, pos.y);
  }

  public void checkWoundedParts() {
    for (int i = 0 ; i < partsNum; i++) {
      if (parts[i].shield > 0) {
	EnemyPart ep = parts[i];
	ep.wounded = false;
	if (ep.shield < ep.firstShield / 2) {
	  if ((cnt & 15) < 3)
	    ep.wounded = true;
	} else if (ep.shield < ep.firstShield / 3) {
	  if ((cnt & 7) < 3)
	    ep.wounded = true;
	} else if (ep.shield < ep.firstShield / 4) {
	  if ((cnt & 3) < 3)
	    ep.wounded = true;
	}
      }
    }
  }

  public void move() {
    // TODO(tcs): this is always true now
    if (true) {
      pos.x = mv.moveBullet.bullet.pos.x;
      pos.y = mv.moveBullet.bullet.pos.y;
      if (field.checkHitBounds(pos,
			 spec.sizeXm * 2, spec.sizeXp * 2, spec.sizeYm * 2, spec.sizeYp * 2)) {
	remove();
	return;
      }
    } else {
      movePointsMove();
      if (!mv.reachFirstPoint) {
	cnt++;
	totalNum++;
	return;
      }
    }
    fireCnt--;
    AttackForm af = spec.attackForm[attackFormIdx];
    if (fireCnt < 0) {
      fireCnt = af.attackPeriod[attackPtnIdx] + af.breakPeriod[attackPtnIdx];
      barragePtnIdx = af.barragePtnStartIdx + attackPtnIdx;
      addTopBullets();
      attackPtnIdx++;
      if (attackPtnIdx >= af.attackPeriod.Count)
	attackPtnIdx = 0;
    } else if (fireCnt < af.breakPeriod[attackPtnIdx]) {
      removeTopBullets();
    }
    setTopBulletsPos();
    checkWoundedParts();
    cnt++;
    totalNum++;
  }

  public void draw(List<float> model, List<float> tint, Blend? blend, Mesh target = null) {
    bool depth = true; GfxCull cull = GfxCull.Front; float width = 1;
    float z = -0.5f;
    for (int i = 0 ; i < partsNum; i++) {
      EnemyPart p = parts[i];
      if (p.shield > 0)
	p.draw(model, tint, blend, depth, cull, width, pos, z);
      if (i == 0)
	z += 0.2f;
      else
	z += 0.05f;
    }
  }

  public void checkAttackFormChange() {
    int ai = attackFormIdx + 1;
    if (ai >= spec.attackForm.Count)
      return;
    if (spec.attackForm[ai].shield < parts[0].shield)
      return;
    attackFormIdx++;
    removeTopBullets();
    foreach (var ep in parts) {
      if (ep.shield > 0)
	if (ep.spec.destroyedFormIdx >= 0 && attackFormIdx >= ep.spec.destroyedFormIdx) {
	  ep.breakIntoFragments(pos);
	  ep.remove();
	}
    }
    particles.add(8, pos, 0, PI * 2, 0.3f, 3, ParticleType.SMOKE);
    SoundManager.playSe(Se.ENEMY_DESTROYED);
    fireCnt = 100;
    attackPtnIdx = 0;
    barragePtnIdx = 0;
  }

  public bool checkHit(Vector p, float damage) {
    float dm = damage;
    for (int i = 0 ; i < partsNum; i++) {
      EnemyPart ep = parts[i];
      if (ep.checkHit(p, dm, pos)) {
	if (ep.shield <= 0) {
	  if (ep.spec.damageToMainBody > 0) {
	    parts[0].shield -= ep.spec.damageToMainBody;
	    particles.add(5, pos, 0, PI * 2, 0.1f, parts[0].spec.tumikiSet.size / 4, ParticleType.SMOKE);
	  }
	  manager.addScore(ep.spec.tumikiSet.score, p);
	  if (ep.firstShield <= 1)
	    SoundManager.playSe(Se.SMALL_ENEMY_DESTROYED);
	  else
	    SoundManager.playSe(Se.ENEMY_DESTROYED);
	  ep.remove();
	  particles.add(8, p, 0, PI * 2, 1, 0.5f, ParticleType.SPARK);
	  Splinter sp = (Splinter) splinters.getInstance();
	  if (sp != null) {
	    bool bs = isBoss;
	    if (i != 0)
	      bs = false;
	    sp.set
	      (pos.x + ep.spec.ofs.x, pos.y + ep.spec.ofs.y, ep.spec.tumikiSet, barragePtnIdx, bs);
	  }
	  if (parts[0].shield <= 0) {
	    if (i != 0)
	      parts[0].spec.tumikiSet.breakIntoFragments(fragments, pos, 0);
	    breakIntoFragments();
	    if (isBoss) {
	      int sc = manager.bossDestroyed();
	      manager.addScore(sc, p);
	    }
	    remove();
	  } else {
	    for (int j = 0; j < i; j++)
	      parts[j].activateCoveredTopBullets(barragePtnIdx);
	  }
	}
	setTopBulletsPos();
	checkAttackFormChange();
	gauge.add(ep);
	return true;
      }
    }
    return false;
  }
}

class EnemyInitializer: ActorInitializer {

  public required GameManager manager;
  public required Field field;
  public required BulletActorPool bullets;
  public required Ship ship;
  public required SplinterPool splinters;
  public required ActorPool fragments;
  public required ParticlePool particles;
  public required DamageGauge gauge;
}

class EnemyPool {
  public required ActorPool Pool;
  public required List<Actor> actor;

  public static EnemyPool Make(int n, ActorInitializer ini)
  {
      var pool = ActorPool.Make(n, new Enemy { }, ini);
      return new EnemyPool { Pool = pool, actor = pool.actor };
  }
  public Actor getInstance() { return Pool.getInstance(); }
  public void move() { Pool.move(); }
  public void draw(List<float> model, List<float> color, Blend? blend, Mesh target = null) { Pool.draw(model, color, blend, target); }
  public void clear() { Pool.clear(); }

  public bool checkHit(Vector pos, float damage) {
    foreach (var ac in actor) {
      if (ac.getExist()) {
	Enemy en = (Enemy) ac;
	if (en.checkHit(pos, damage))
	  return true;
      }
    }
    return false;
  }

}

class EnemyPart {

  public const int TOP_BULLET_MAX = 16;
  // TODO(tcs): fill this list: every item needs a value
  public List<EnemyTopBullet> topBullet = [];
  public int topBulletNum = 0;
  public float shield = 0;
  public float firstShield = 0;
  public bool damaged = false;
  public bool wounded = false;
  // TODO(tcs): give spec a value
  public EnemyPartSpec spec;

  // TODO(tcs): fill this list: every item needs a value
  public List<EnemyPart> coverParts = [];
  public int coverPartsNum = 0;
  public required BulletTarget target;
  public required BulletActorPool bullets;
  public required ActorPool fragments;

  public static EnemyPart Make(BulletTarget target, BulletActorPool bullets, ActorPool fragments)
  {
      var enemyPart = new EnemyPart { target = target, bullets = bullets, fragments = fragments };
      for (int _i = 0; _i < TOP_BULLET_MAX; _i++) { enemyPart.topBullet[_i] = new EnemyTopBullet { }; }
      return enemyPart;
  }

  public void set(EnemyPartSpec s) {
    spec = s;
    shield = s.shield; firstShield = shield;
    damaged = false; wounded = damaged;
    topBulletNum = 0;
    coverPartsNum = 0;
  }

  public void remove() {
    removeTopBullets();
    shield = -1;
  }

  public void addTopBullets(int barragePtnIdx) {
    if (shield <= 0)
      return;
    topBulletNum = spec.tumikiSet.addTopBullets
      (barragePtnIdx, bullets, topBullet, target, BulletType.ENEMY);
    for (int i = 0 ; i < topBulletNum; i++) {
      topBullet[i].coverChecked = false;
    }
  }

  public void activateCoveredTopBullets(int barragePtnIdx) {
    if (shield <= 0)
      return;
    for (int i = 0 ; i < topBulletNum; i++) {
      EnemyTopBullet etb = topBullet[i];
      if (etb.deactivated) {
	etb.actor = etb.tumiki.addTopBullet
	  (barragePtnIdx, bullets, target, BulletType.ENEMY);
	etb.deactivated = false;
	etb.coverChecked = false;
      }
    }
  }

  public void removeTopBullets() {
    // TODO(tcs): this is always true now
    for (int i = 0 ; i < topBulletNum; i++)
      if (true) {
	topBullet[i].actor.removeForced();
	topBullet[i].actor = null;
      }
  }

  public void setTopBulletsPos(float x, float y) {
    if (shield <= 0)
      return;
    for (int i = 0 ; i < topBulletNum; i++) {
      EnemyTopBullet etb = topBullet[i];
      // TODO(tcs): this is always true now
      if (true) {
	float ofsx = spec.ofs.x + etb.tumiki.ofs.x;
	float ofsy = spec.ofs.y + etb.tumiki.ofs.y;
	etb.actor.bullet.pos.x = x + ofsx;
	etb.actor.bullet.pos.y = y + ofsy;
	if (coverPartsNum > 0 && !etb.coverChecked) {
	  for (int j = 0; j < coverPartsNum; j++) {
	    if (coverParts[j].shield > 0 && coverParts[j].covers(ofsx, ofsy)) {
	      etb.actor.removeForced();
	      etb.actor = null;
	      etb.deactivated = true;
	      break;
	    }
	  }
	  etb.coverChecked = true;
	}
      }
    }
  }

  public void addCoverPart(EnemyPart part) {
    coverParts[coverPartsNum] = part;
    coverPartsNum++;
  }

  public bool covers(float x, float y) {
    float ox = x - spec.ofs.x;
    float oy = y - spec.ofs.y;
    if (spec.tumikiSet.sizeXm <= ox && ox <= spec.tumikiSet.sizeXp &&
	spec.tumikiSet.sizeYm <= oy && oy <= spec.tumikiSet.sizeYp)
      return true;
    else
      return false;
  }

  public bool checkHit(Vector pos, float damage, Vector pPos) {
    if (shield <= 0)
      return false;
    bool f = false;
    f = spec.tumikiSet.checkHit(pos, pPos.x + spec.ofs.x, pPos.y + spec.ofs.y);
    if (f && damage > 0) {
      shield -= damage;
      damaged = true;
      SoundManager.playSe(Se.ENEMY_DAMAGED);
    }
    return f;
  }

  public void breakIntoFragments(Vector pos) {
    spec.tumikiSet.breakIntoFragmentsAt(fragments, pos.x + spec.ofs.x, pos.y + spec.ofs.y, 0);
  }

  public void draw(List<float> model, List<float> tint, Blend? blend, bool depth, GfxCull cull, float width, Vector pos, float z) {
    spec.tumikiSet.drawAt(model, tint, blend, depth, cull, width, pos.x + spec.ofs.x, pos.y + spec.ofs.y, z, damaged, wounded);
    damaged = false;
  }
}

class EnemyTopBullet {

  // TODO(tcs): give actor a value
  public BulletActor actor;
  // TODO(tcs): give tumiki a value
  public Tumiki tumiki;
  public bool deactivated = false;
  public bool coverChecked = false;
}

class EnemyMovement {

  // TODO(tcs): give moveBullet a value
  public BulletActor moveBullet;
  // TODO(tcs): give pattern a value
  public PointsMovePattern pattern;
  public int movePointIdx = 0;
  public float deg = 0;
  public bool onRoute = false;
  public bool reachFirstPoint = false;
  public bool reachFirstPointFirst = false;
  public bool withdraw = false;
  public required Vector withdrawPos;

  public static EnemyMovement Make() =>
      new EnemyMovement { withdrawPos = new Vector { } };
}
