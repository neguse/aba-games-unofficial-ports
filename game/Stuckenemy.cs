// Copyright 2004 Kenta Cho. All rights reserved.
using Lub;
class StuckEnemy {
  public bool isExist = false;

  public bool isConnected = false;

  public TumikiSet tumikiSet = new TumikiSet { };
  public Vector ofs = new Vector { };
  public Vector lofs = new Vector { };
  public float stDeg = 0;
  public Vector pos = new Vector { };
  public float deg = 0;
  // 当たりの四角の 4 つの角。
  public required List<Vector> colDatums;
  public bool isMyShip = false;
  public List<EnemyTopBullet> topBullet = [];
  public int barragePtnIdx = 0;
  public VirtualBulletTarget target = new VirtualBulletTarget { };
  public int cnt = 0;
  public float colSize = 0;
  public const int CONNECTED_ENEMY_MAX = 16;
  public List<StuckEnemy> connectedEnemy = [];

  public bool set(float x, float y, float d, TumikiSet ts, int bpi) {
    var stuckEnemies = Game.manager.ship.stuckEnemies;
    ofs.x = x; ofs.y = y;
    stDeg = d;
    tumikiSet = ts;
    barragePtnIdx = bpi;
    isMyShip = false;
    cnt = 0;
    connectedEnemy.Clear();
    setColSize();
    if (!stuckEnemies.checkConnected(this))
      return false;
    addTopBullets();
    isExist = true;
    return true;
  }

  public void setColSize() {
    colSize = -tumikiSet.sizeXm;
    if (colSize < tumikiSet.sizeXp)
      colSize = tumikiSet.sizeXp;
    if (colSize < -tumikiSet.sizeYm)
      colSize = -tumikiSet.sizeYm;
    if (colSize < tumikiSet.sizeYp)
      colSize = tumikiSet.sizeYp;
    colSize *= COLLISION_RATIO;
  }

  public void addTopBullets() {
    var bullets = Game.manager.bullets;
    tumikiSet.addTopBullets(barragePtnIdx, bullets, topBullet, target, BulletType.SHIP);
  }

  public void removeTopBullets() {
    foreach (var etb in topBullet)
      if (etb.actor is { } actor)
	actor.removeForced();
  }

  public void remove() {
    removeTopBullets();
    isExist = false;
  }

  public void setTopBulletsPos() {
    foreach (var etb in topBullet) {
      if (etb.actor is { } actor) {
	float stox = etb.tumiki.ofs.x * Math.Cos(deg) - etb.tumiki.ofs.y * Math.Sin(deg);
	float stoy = etb.tumiki.ofs.x * Math.Sin(deg) + etb.tumiki.ofs.y * Math.Cos(deg);
	actor.bullet.pos.x = pos.x + stox;
	actor.bullet.pos.y = pos.y + stoy;
	actor.bullet.deg = deg - Math.PI / 2;
      }
    }
  }

  public void setAsMyShip(TumikiSet ts) {
    ofs.x = 0; ofs.y = 0; stDeg = 0;
    tumikiSet = ts;
    isMyShip = true;
    connectedEnemy.Clear();
    setColSize();
    isExist = true;
  }

  public void breakIntoFragments() {
    var manager = Game.manager;
    var fragments = Game.manager.fragments;
    var bullets = Game.manager.bullets;
    var stuckEnemies = Game.manager.ship.stuckEnemies;
    if (manager.mode == GameMode.EXTRA && stuckEnemies.pullInRatio < 1)
      return;
    tumikiSet.breakIntoFragments(fragments, pos, deg);
    bullets.clearStuckEnemyHit(this);
  }

  public const float SPLINTER_FLYIN_RATIO_X = 0.03f;
  public const float SPLINTER_FLYIN_RATIO_Y = 0.01f;
  public const float SPLINTER_FLYIN_DEG_RATIO = -0.03f;
  public const float SPLINTER_FLYIN_MOVE_Y = 0.36f;
  public const float SPLINTER_FLYIN_MOVE_DEG_MAX = 0.2f;

  public void breakIntoSplinter() {
    var splinters = Game.manager.splinters;
    if (splinters.getInstance() is not { } sp)
      return;
    float md = lofs.x * SPLINTER_FLYIN_DEG_RATIO;
    if (md > SPLINTER_FLYIN_MOVE_DEG_MAX)
      md = SPLINTER_FLYIN_MOVE_DEG_MAX;
    else if (md < -SPLINTER_FLYIN_MOVE_DEG_MAX)
      md = -SPLINTER_FLYIN_MOVE_DEG_MAX;
    sp.setFlying(pos,
	   lofs.x * SPLINTER_FLYIN_RATIO_X,
	   lofs.y * SPLINTER_FLYIN_RATIO_Y + SPLINTER_FLYIN_MOVE_Y,
	   deg, md, tumikiSet, barragePtnIdx);
  }

  public const float COLLISION_RATIO = 0.8f;
  public const float COLLISION_RATIO_WIDE = 3.3f;

  public void setNormalCollision() {
    float sd = Math.Sin(deg) * COLLISION_RATIO;
    float cd = Math.Cos(deg) * COLLISION_RATIO;
    setCollision(sd, cd);
  }

  public void setWideCollision() {
    float sd = Math.Sin(deg) * COLLISION_RATIO_WIDE;
    float cd = Math.Cos(deg) * COLLISION_RATIO_WIDE;
    setCollision(sd, cd);
  }

  public void setCollision(float sd, float cd) {
    colDatums[0].x = pos.x + tumikiSet.sizeXm * cd;
    colDatums[0].y = pos.y + tumikiSet.sizeXm * sd;
    colDatums[1].x = pos.x - tumikiSet.sizeYm * sd;
    colDatums[1].y = pos.y + tumikiSet.sizeYm * cd;
    colDatums[2].x = pos.x + tumikiSet.sizeXp * cd;
    colDatums[2].y = pos.y + tumikiSet.sizeXp * sd;
    colDatums[3].x = pos.x - tumikiSet.sizeYp * sd;
    colDatums[3].y = pos.y + tumikiSet.sizeYp * cd;
  }

  public void move() {
    var manager = Game.manager;
    var field = Game.manager.field;
    var ship = Game.manager.ship;
    var stuckEnemies = Game.manager.ship.stuckEnemies;
    deg = stDeg + ship.deg;
    float osd = 0;
    float ocd = 0;
    osd = Math.Sin(ship.deg);
    ocd = Math.Cos(ship.deg);
    lofs.x = ofs.x * ocd - ofs.y * osd;
    lofs.y = ofs.x * osd + ofs.y * ocd;
    if (manager.mode == GameMode.EXTRA) {
      pos.x = ship.pos.x + lofs.x * stuckEnemies.pullInRatio;
      pos.y = ship.pos.y + lofs.y * stuckEnemies.pullInRatio;
    } else {
      pos.x = ship.pos.x + lofs.x;
      pos.y = ship.pos.y + lofs.y;
    }
    setNormalCollision();
    target.pos.x = pos.x - Math.Cos(deg) * Ship.TARGET_DISTANCE;
    target.pos.y = pos.y - Math.Sin(deg) * Ship.TARGET_DISTANCE;
    setTopBulletsPos();
    cnt++;
    int mp = 1;
    int sen = Se.STUCK_BONUS;
    if (manager.mode == GameMode.EXTRA)
      if (stuckEnemies.pullInRatio >= 1)
	mp = 5;
      else
	sen = Se.STUCK_BONUS_PUSHIN;
    if (tumikiSet.fireScoreInterval > 0 &&
	(cnt % tumikiSet.fireScoreInterval) == 0 &&
	!field.checkHit(pos)) {
      manager.addScore(tumikiSet.fireScore * mp, pos);
      SoundManager.playSe(sen);
    }
    if (!isMyShip) {
      stuckEnemies.totalSize += tumikiSet.size;
    } else {
      for (int i = 0; i < connectedEnemy.Count; i++) {
	if (!connectedEnemy[i].isExist)
	  connectedEnemy.RemoveAt(i);
      }
    }
  }

  public void draw(List<float> model, List<float>? tint, Blend? blend) {
    var manager = Game.manager;
    var stuckEnemies = Game.manager.ship.stuckEnemies;
    bool depth = true; GfxCull cull = GfxCull.Front; float width = 1;
    if (!isMyShip) {
      if (manager.mode == GameMode.EXTRA && stuckEnemies.pullInRatio < 1)
	tumikiSet.drawShadeScaled(model, tint, blend, depth, cull, width, pos, 0.2f, 1, deg, stuckEnemies.pullInRatio);
      else
	tumikiSet.drawRotated(model, tint, blend, depth, cull, width, pos, 0.2f, deg);
    }
  }

  public bool checkHit(Vector pos) {
    if (pos.checkSide(colDatums[0], colDatums[1]) *
	pos.checkSide(colDatums[3], colDatums[2]) < 0 &&
	pos.checkSide(colDatums[1], colDatums[2]) *
	pos.checkSide(colDatums[0], colDatums[3]) < 0)
      return true;
    else
      return false;
  }

  public bool checkConnected(StuckEnemy se) {
    if (se.ofs.dist(ofs) > se.colSize + colSize)
      return false;
    se.addConnected(this);
    addConnected(se);
    return true;
  }

  public void addConnected(StuckEnemy se) {
    if (connectedEnemy.Count >= CONNECTED_ENEMY_MAX)
      return;
    connectedEnemy.Add(se);
  }

  public void scanConnected() {
    isConnected = true;
    foreach (var se in connectedEnemy) {
      if (se.isExist)
	if (!se.isConnected)
	  se.scanConnected();
    }
  }

  public void activateTopBullets() {
    foreach (var etb in topBullet)
      if (etb.actor is { } actor)
	actor.bullet.deactivated = false;
  }

  public void deactivateTopBullets() {
    foreach (var etb in topBullet)
      if (etb.actor is { } actor)
	actor.bullet.deactivated = true;
  }
}

class StuckEnemyPool {
  public ActorPool<StuckEnemy> pool = new ActorPool<StuckEnemy> { };

  public float pullInRatio = 0;
  public float totalSize = 0;

  public const int PULLIN_CNT_MAX = 16;
  public int pullInCnt = 0;

  public StuckEnemy? getInstance() { return pool.getInstance(a => a.isExist) is { } i ? pool.actor[i] : null; }
  public void draw(List<float> model, List<float>? tint, Blend? blend) { foreach (var a in pool.actor) if (a.isExist) a.draw(model, tint, blend); }

  public void init(int n) {
    pool.fill(n, () => new StuckEnemy { colDatums = Vector.zeros(4) });
    initPullIn();
  }

  public void initPullIn() {
    pullInCnt = 0;
    pullInRatio = 1;
  }

  public bool checkHit(Vector pos) {
    if (pullInCnt > 0)
      return false;
    foreach (var se in pool.actor) {
      if (se.isExist) {
	if (se.checkHit(pos))
	  return true;
      }
    }
    return false;
  }

  public StuckEnemy? checkHitWithoutMyShip(Vector pos) {
    if (pullInCnt > 0)
      return null;
    foreach (var se in pool.actor) {
      if (se.isExist) {
	if (!se.isMyShip && se.checkHit(pos))
	  return se;
      }
    }
    return null;
  }

  public void removeAllEnemies() {
    foreach (var se in pool.actor) {
      if (se.isExist) {
	if (!se.isMyShip) {
	  se.breakIntoFragments();
	  se.remove();
	}
      }
    }
    initPullIn();
  }

  public void flyinAllEnemies() {
    foreach (var se in pool.actor) {
      if (se.isExist) {
	if (!se.isMyShip) {
	  se.breakIntoSplinter();
	  se.remove();
	}
      }
    }
    initPullIn();
  }

  public bool checkConnected(StuckEnemy nse) {
    bool connected = false;
    foreach (var se in pool.actor) {
      if (se.isExist) {
	if (se.checkConnected(nse))
	  connected = true;
      }
    }
    return connected;
  }

  public void removeStuckEnemy(StuckEnemy hse) {
    hse.breakIntoFragments();
    hse.remove();
    scanConnected();
    foreach (var se in pool.actor) {
      if (se.isExist) {
	if (!se.isMyShip && !se.isConnected) {
	  se.breakIntoFragments();
	  se.remove();
	}
      }
    }
  }

  public void scanConnected() {
    StuckEnemy? myShip = null;
    foreach (var se in pool.actor) {
      if (se.isExist) {
	if (se.isMyShip)
	  myShip = se;
	se.isConnected = false;
      }
    }
    if (myShip is { } root)
      root.scanConnected();
  }

  public void pullIn() {
    if (pullInCnt == 0)
      deactivateTopBullets();
    if (pullInCnt < PULLIN_CNT_MAX)
      pullInCnt++;
    pullInRatio = 1 - ((float) pullInCnt) / PULLIN_CNT_MAX;
  }

  public void pushOut() {
    if (pullInCnt > 0)
      pullInCnt--;
    if (pullInCnt == 0)
      activateTopBullets();
    pullInRatio = 1 - ((float) pullInCnt) / PULLIN_CNT_MAX;
  }

  public void activateTopBullets() {
    foreach (var se in pool.actor) {
      if (se.isExist) {
	if (!se.isMyShip)
	  se.activateTopBullets();
      }
    }
  }

  public void deactivateTopBullets() {
    foreach (var se in pool.actor) {
      if (se.isExist) {
	if (!se.isMyShip)
	  se.deactivateTopBullets();
      }
    }
  }

  public void move() {
    var manager = Game.manager;
    totalSize = 0;
    foreach (var ac in pool.actor) {
      if (ac.isExist)
	ac.move();
    }
    if (manager.mode == GameMode.EXTRA)
      manager.setRank(totalSize * 0.02f);
  }
}
