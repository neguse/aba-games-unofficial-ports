// Copyright 2004 Kenta Cho. All rights reserved.
using Lub;
class Enemy {
  public bool isExist = false;

  public static int totalNum = 0;

  public EnemySpec spec = new EnemySpec { };
  public const int PARTS_MAX_NUM = 8;
  public required List<EnemyPart> parts;
  public int partsNum = 0;
  public int fireCnt = 0;
  public int attackFormIdx = 0;
  public int attackPtnIdx = 0;
  public int barragePtnIdx = 0;
  public Vector pos = new Vector { };
  public int cnt = 0;
  public EnemyMovement mv = new EnemyMovement { };
  public bool isBoss = false;

  public static void resetTotalNum() {
    totalNum = 0;
  }

  public void set(float x, float y, EnemySpec spec, EnemyMovePattern mp, bool isBoss) {
    var ship = Game.manager.ship;
    var bullets = Game.manager.bullets;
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
    switch (mp) {
    case BulletMLMovePattern bm:
      mv.moveBullet = bullets.addMoveBullet(bm.parser, bm.speed, x, y, bm.deg, ship);
      if (mv.moveBullet == null)
	return;
      break;
    case PointsMovePattern pm:
      mv.moveBullet = null;
      mv.pattern = pm;
      mv.movePointIdx = 0;
      mv.deg = pm.deg;
      mv.onRoute = false;
      mv.reachFirstPoint = false; mv.reachFirstPointFirst = false;
      mv.withdraw = false;
      mv.withdrawPos.x = pos.x;
      mv.withdrawPos.y = pos.y;
      break;
    }
    cnt = 0;
    isExist = true;
  }

  public void remove() {
    for (int i = 0 ; i < partsNum; i++) {
      EnemyPart p = parts[i];
      p.remove();
    }
    if (mv.moveBullet is { } bullet)
      bullet.removeForced();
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
    var manager = Game.manager;
    var field = Game.manager.field;
    var aim = new Vector { };
    float ax = 0;
    float ay = 0;
    float speed = 0;
    List<Vector> pt = [];
    if (!mv.withdraw) {
      MoveRoute route = mv.pattern.route(barragePtnIdx) ?? mv.pattern.basicRoute();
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
      speed = mv.pattern.basicRoute().speed * 2;
    } else {
      ax = aim.x * field.size.x;
      ay = aim.y * field.size.x;
    }
    float d = Math.Atan2(ax - pos.x, ay - pos.y);
    float od = d - mv.deg;
    if (od > Math.PI)
      od -= Math.PI * 2;
    else if (od < -Math.PI)
      od += Math.PI * 2;
    float aod = Math.Abs(od);
    if (aod < BOSS_MOVE_DEG) {
      mv.deg = d;
    } else if (od > 0) {
      mv.deg += BOSS_MOVE_DEG;
      if (mv.deg >= Math.PI * 2)
	mv.deg -= Math.PI * 2;
    } else {
      mv.deg -= BOSS_MOVE_DEG;
      if (mv.deg < 0)
	mv.deg += Math.PI * 2;
    }
    pos.x += Math.Sin(mv.deg) * speed;
    pos.y += Math.Cos(mv.deg) * speed;
    if (!mv.onRoute) {
      if (aod < Math.PI / 2) {
	mv.onRoute = true;
      }
    } else {
      if (aod > Math.PI / 2) {
	if (mv.withdraw) {
	  remove();
	  return;
	}
	if (isBoss && !mv.reachFirstPointFirst)
	  manager.bossInAttack(mv.pattern.withdrawCnt);
	mv.reachFirstPoint = true; mv.reachFirstPointFirst = true;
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
    var field = Game.manager.field;
    if (mv.moveBullet is { } mover) {
      pos.x = mover.bullet.pos.x;
      pos.y = mover.bullet.pos.y;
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
      if (mv.moveBullet == null) {
	if (mv.pattern.route(barragePtnIdx) != null)
	  movePatternChanged();
      }
    } else if (fireCnt < af.breakPeriod[attackPtnIdx]) {
      removeTopBullets();
    }
    setTopBulletsPos();
    checkWoundedParts();
    cnt++;
    totalNum++;
  }

  public void draw(List<float> model, List<float>? tint, Blend? blend) {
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
    var particles = Game.manager.particles;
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
    particles.add(8, pos, 0, Math.PI * 2, 0.3f, 3, ParticleType.SMOKE);
    SoundManager.playSe(Se.ENEMY_DESTROYED);
    fireCnt = 100;
    attackPtnIdx = 0;
    barragePtnIdx = 0;
  }

  public bool checkHit(Vector p, float damage) {
    var manager = Game.manager;
    var particles = Game.manager.particles;
    var fragments = Game.manager.fragments;
    var splinters = Game.manager.splinters;
    var gauge = Game.manager.gauge;
    float dm = damage;
    if (mv.moveBullet == null && !mv.reachFirstPointFirst)
      dm = 0;
    for (int i = 0 ; i < partsNum; i++) {
      EnemyPart ep = parts[i];
      if (ep.checkHit(p, dm, pos)) {
	if (ep.shield <= 0) {
	  if (ep.spec.damageToMainBody > 0) {
	    parts[0].shield -= ep.spec.damageToMainBody;
	    particles.add(5, pos, 0, Math.PI * 2, 0.1f, parts[0].spec.tumikiSet.size / 4, ParticleType.SMOKE);
	  }
	  manager.addScore(ep.spec.tumikiSet.score, p);
	  if (ep.firstShield <= 1)
	    SoundManager.playSe(Se.SMALL_ENEMY_DESTROYED);
	  else
	    SoundManager.playSe(Se.ENEMY_DESTROYED);
	  ep.remove();
	  particles.add(8, p, 0, Math.PI * 2, 1, 0.5f, ParticleType.SPARK);
	  if (splinters.getInstance() is { } sp) {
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

class EnemyPool {
  public ActorPool<Enemy> pool = new ActorPool<Enemy> { };

  public void init(int n) { pool.fill(n, () => new Enemy { parts = EnemyPart.create(Enemy.PARTS_MAX_NUM) }); }
  public Enemy? getInstance() { return pool.getInstance(a => a.isExist) is { } i ? pool.actor[i] : null; }
  public void move() { foreach (var a in pool.actor) if (a.isExist) a.move(); }
  public void draw(List<float> model, List<float>? tint, Blend? blend) { foreach (var a in pool.actor) if (a.isExist) a.draw(model, tint, blend); }
  public void clear() { foreach (var a in pool.actor) a.isExist = false; }

  public bool checkHit(Vector pos, float damage) {
    foreach (var en in pool.actor) {
      if (en.isExist) {
	if (en.checkHit(pos, damage))
	  return true;
      }
    }
    return false;
  }

}

class EnemyPart {

  public List<EnemyTopBullet> topBullet = [];
  public float shield = 0;
  public float firstShield = 0;
  public bool damaged = false;
  public bool wounded = false;
  public EnemyPartSpec spec = new EnemyPartSpec { };

  public List<EnemyPart> coverParts = [];

  public static List<EnemyPart> create(int count) {
    List<EnemyPart> parts = [];
    for (int i = 0; i < count; i++) parts.Add(new EnemyPart { });
    return parts;
  }

  public void set(EnemyPartSpec s) {
    spec = s;
    shield = s.shield; firstShield = s.shield;
    damaged = false; wounded = false;
    topBullet.Clear();
    coverParts.Clear();
  }

  public void remove() {
    removeTopBullets();
    shield = -1;
  }

  public void addTopBullets(int barragePtnIdx) {
    if (shield <= 0)
      return;
    spec.tumikiSet.addTopBullets(barragePtnIdx, Game.manager.bullets, topBullet, Game.manager.ship, BulletType.ENEMY);
  }

  public void activateCoveredTopBullets(int barragePtnIdx) {
    if (shield <= 0)
      return;
    foreach (var etb in topBullet) {
      if (etb.deactivated) {
	etb.actor = etb.tumiki.addTopBullet(barragePtnIdx, Game.manager.bullets, Game.manager.ship, BulletType.ENEMY);
	etb.deactivated = false;
	etb.coverChecked = false;
      }
    }
  }

  public void removeTopBullets() {
    foreach (var etb in topBullet)
      if (etb.actor is { } actor) {
	actor.removeForced();
	etb.actor = null;
      }
  }

  public void setTopBulletsPos(float x, float y) {
    if (shield <= 0)
      return;
    foreach (var etb in topBullet) {
      if (etb.actor is { } actor) {
	float ofsx = spec.ofs.x + etb.tumiki.ofs.x;
	float ofsy = spec.ofs.y + etb.tumiki.ofs.y;
	actor.bullet.pos.x = x + ofsx;
	actor.bullet.pos.y = y + ofsy;
	if (coverParts.Count > 0 && !etb.coverChecked) {
	  foreach (var cover in coverParts) {
	    if (cover.shield > 0 && cover.covers(ofsx, ofsy)) {
	      actor.removeForced();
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
    coverParts.Add(part);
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
    var fragments = Game.manager.fragments;
    spec.tumikiSet.breakIntoFragmentsAt(fragments, pos.x + spec.ofs.x, pos.y + spec.ofs.y, 0);
  }

  public void draw(List<float> model, List<float>? tint, Blend? blend, bool depth, GfxCull cull, float width, Vector pos, float z) {
    spec.tumikiSet.drawAt(model, tint, blend, depth, cull, width, pos.x + spec.ofs.x, pos.y + spec.ofs.y, z, damaged, wounded);
    damaged = false;
  }
}

class EnemyTopBullet {

  // 覆いの下で止まっている間は null。
  public required BulletActor? actor;
  public required Tumiki tumiki;
  public bool deactivated = false;
  public bool coverChecked = false;
}

class EnemyMovement {

  // 弾幕で動く敵の、動きを決める見えない弾。点をたどる敵では null。
  public BulletActor? moveBullet = null;
  public PointsMovePattern pattern = new PointsMovePattern { };
  public int movePointIdx = 0;
  public float deg = 0;
  public bool onRoute = false;
  public bool reachFirstPoint = false;
  public bool reachFirstPointFirst = false;
  public bool withdraw = false;
  public Vector withdrawPos = new Vector { };
}
