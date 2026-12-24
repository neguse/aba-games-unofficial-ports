// Copyright 2004 Kenta Cho. All rights reserved.
using Lub;
class BulletActorPool {
  public ActorPool<BulletActor> pool = new ActorPool<BulletActor> { };

  public int cnt = 0;

  public void init(int n) { pool.fill(n, () => new BulletActor { }); }
  public BulletActor? getInstance() { return pool.getInstance(a => a.isExist) is { } i ? pool.actor[i] : null; }

  // rb が撃つ、まっすぐ飛ぶ弾。
  public void addBullet(BulletInst rb, float deg, float speed) {
    if (getInstance() is not { } ba)
      return;
    if (rb.deactivated)
      return;
    int nmi = rb.morphIdx + 1;
    if (nmi < rb.morphNum) {
      List<PatternState> runner = BulletInst.createRunner(rb.parser[nmi]);
      ba.setPattern(runner, rb.pos.x, rb.pos.y, deg, speed,
	     rb.ranks[nmi], rb.speeds[nmi],
	     rb.shape, rb.color, rb.bulletSize, rb.xReverse, rb.yReverse, rb.target, rb.type,
	     rb.parser, rb.ranks, rb.speeds, rb.morphNum, nmi);
      ba.setMorphSeed();
    } else {
      nmi--;
      ba.set(rb.pos.x, rb.pos.y, deg, speed,
	     rb.ranks[nmi], rb.speeds[nmi],
	     rb.shape, rb.color, rb.bulletSize, rb.xReverse, rb.yReverse, rb.target, rb.type);
    }
  }

  // rb が撃つ、弾幕で動く弾。
  public void addScriptBullet(BulletInst rb, PatternState state, float deg, float speed) {
    if (getInstance() is not { } ba)
      return;
    if (rb.deactivated)
      return;
    List<PatternState> runner = [state];
    ba.setPattern(runner, rb.pos.x, rb.pos.y, deg, speed,
	   rb.ranks[rb.morphIdx], rb.speeds[rb.morphIdx],
	   rb.shape, rb.color, rb.bulletSize, rb.xReverse, rb.yReverse, rb.target, rb.type,
	   rb.parser, rb.ranks, rb.speeds, rb.morphNum, rb.morphIdx);
  }

  public BulletActor? addTopBullet(List<int> parser,
				  List<float> ranks, List<float> speeds,
				  float x, float y, float deg, float speed,
				  int shape, int color, float size,
				  float xReverse, float yReverse,
				  BulletTarget target, int type,
				  int prevWait, int postWait) {
    List<PatternState> runner = BulletInst.createRunner(parser[0]);
    if (getInstance() is not { } ba)
      return null;
    ba.setPattern(runner, x, y, deg, speed,
	   ranks[0], speeds[0],
	   shape, color, size, xReverse, yReverse, target, type,
	   parser, ranks, speeds, parser.Count, 0);
    ba.setWait(prevWait, postWait);
    ba.setTop();
    return ba;
  }

  public BulletActor? addMoveBullet(int parser, float speed,
				   float x, float y, float deg, BulletTarget target) {
    List<PatternState> runner = BulletInst.createRunner(parser);
    if (getInstance() is not { } ba)
      return null;
    ba.setPattern(runner, x, y, deg, 0,
	   0, speed,
	   0, 0, 0, 1, 1, target, BulletType.MOVE,
	   [], [], [], 0, 0);
    ba.setInvisible();
    return ba;
  }

  public void move() {
    foreach (var a in pool.actor) if (a.isExist) a.move();
    cnt++;
  }

  public void drawShots(List<float> model, List<float>? tint, Blend? blend, bool depth, GfxCull cull, float width) {
    foreach (var ba in pool.actor)
      if (ba.isExist) {
	if (ba.bullet.type == BulletType.SHIP)
	  ba.draw(model, tint, blend);
      }
  }

  public void drawBullets(List<float> model, List<float>? tint, Blend? blend, bool depth, GfxCull cull, float width) {
    foreach (var ba in pool.actor)
      if (ba.isExist) {
	if (ba.bullet.type == BulletType.ENEMY)
	  ba.draw(model, tint, blend);
      }
  }

  public int getTurn() {
    return cnt;
  }

  public void clear() {
    foreach (var ac in pool.actor) {
      if (ac.isExist)
	ac.removeForced();
    }
  }

  public void clearVisible() {
    foreach (var ac in pool.actor) {
      if (ac.isExist)
	ac.removeForcedVisible();
    }
  }

  public void clearVisibleEnemy() {
    foreach (var ac in pool.actor) {
      if (ac.isExist)
	ac.removeForcedVisibleEnemy();
    }
  }

  public void clearStuckEnemyHit(StuckEnemy se) {
    se.setWideCollision();
    foreach (var ba in pool.actor) {
      if (ba.isExist) {
	if (se.checkHit(ba.bullet.pos)) {
	  ba.removeForcedVisible();
	}
      }
    }
  }

}
