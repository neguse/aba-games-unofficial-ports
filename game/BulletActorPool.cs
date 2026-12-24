// Copyright 2004 Kenta Cho. All rights reserved.
using static GameMath;
using Lub;
class BulletActorPool {
  public required ActorPool Pool;
  public required List<Actor> actor;

  public int cnt = 0;

  public static BulletActorPool Make(int n, ActorInitializer ini)
  {
      var pool = ActorPool.Make(n, new BulletActor { }, ini);
      var bulletActorPool = new BulletActorPool { Pool = pool, actor = pool.actor };
      BulletInst.world = new BulletWorld { pool = bulletActorPool };
      BulletActor.resetIds();
      bulletActorPool.cnt = 0;
      return bulletActorPool;
  }
  public Actor getInstance() { return Pool.getInstance(); }

  public void setEnemies(EnemyPool enemies) {
    foreach (var a in actor)
      ((BulletActor) a).setEnemies(enemies);
  }

  public void setStageManager(StageManager stageManager) {
    foreach (var a in actor)
      ((BulletActor) a).setStageManager(stageManager);
  }

  public void addBullet(float deg, float speed) {
    BulletActor ba = (BulletActor) getInstance();
    if (ba == null)
      return;
    BulletInst rb = (BulletInst) BulletInst.now;
    if (rb.deactivated)
      return;
    int nmi = rb.morphIdx + 1;
    if (nmi < rb.morphNum) {
      List<PatternState> runner = BulletInst.createRunner(rb.parser[nmi]);
        ba.setPattern(runner, BulletInst.now.pos.x, BulletInst.now.pos.y, deg, speed,
	     rb.ranks[nmi], rb.speeds[nmi],
	     rb.shape, rb.color, rb.bulletSize, rb.xReverse, rb.yReverse, rb.target, rb.type,
	     rb.parser, rb.ranks, rb.speeds, rb.morphNum, nmi);
      ba.setMorphSeed();
    } else {
      nmi--;
      ba.set(BulletInst.now.pos.x, BulletInst.now.pos.y, deg, speed,
	     rb.ranks[nmi], rb.speeds[nmi],
	     rb.shape, rb.color, rb.bulletSize, rb.xReverse, rb.yReverse, rb.target, rb.type);
    }
  }

  public void addScriptBullet(PatternState state, float deg, float speed) {
    BulletActor ba = (BulletActor) getInstance();
    if (ba == null)
      return;
    BulletInst rb = (BulletInst) BulletInst.now;
    if (rb.deactivated)
      return;
    List<PatternState> runner = [state];
    ba.setPattern(runner, BulletInst.now.pos.x, BulletInst.now.pos.y, deg, speed,
	   rb.ranks[rb.morphIdx], rb.speeds[rb.morphIdx],
	   rb.shape, rb.color, rb.bulletSize, rb.xReverse, rb.yReverse, rb.target, rb.type,
	   rb.parser, rb.ranks, rb.speeds, rb.morphNum, rb.morphIdx);
  }

  public BulletActor addTopBullet(List<int> parser,
				  List<float> ranks, List<float> speeds,
				  float x, float y, float deg, float speed,
				  int shape, int color, float size,
				  float xReverse, float yReverse,
				  BulletTarget target, int type,
				  int prevWait, int postWait) {
    List<PatternState> runner = BulletInst.createRunner(parser[0]);
    BulletActor ba = (BulletActor) getInstance();
    if (ba == null)
      return null;
    ba.setPattern(runner, x, y, deg, speed,
	   ranks[0], speeds[0],
	   shape, color, size, xReverse, yReverse, target, type,
	   parser, ranks, speeds, parser.Count, 0);
    ba.setWait(prevWait, postWait);
    ba.setTop();
    return ba;
  }

  public BulletActor addMoveBullet(int parser, float speed,
				   float x, float y, float deg, BulletTarget target) {
    List<PatternState> runner = BulletInst.createRunner(parser);
    BulletActor ba = (BulletActor) getInstance();
    if (ba == null)
      return null;
    ba.setPattern(runner, x, y, deg, 0,
	   0, speed,
	   0, 0, 0, 1, 1, target, BulletType.MOVE,
	   null, null, null, 0, 0);
    ba.setInvisible();
    return ba;
  }

  public void move() {
    Pool.move();
    cnt++;
  }

  public void drawShots(List<float> model, List<float> tint, Blend? blend, bool depth, GfxCull cull, float width) {
    foreach (var ac in actor)
      if (ac.getExist()) {
	BulletActor ba = (BulletActor) ac;
	if (ba.bullet.type == BulletType.SHIP)
	  ac.draw(model, tint, blend);
      }
  }

  public void drawBullets(List<float> model, List<float> tint, Blend? blend, bool depth, GfxCull cull, float width) {
    foreach (var ac in actor)
      if (ac.getExist()) {
	BulletActor ba = (BulletActor) ac;
	if (ba.bullet.type == BulletType.ENEMY)
	  ac.draw(model, tint, blend);
      }
  }

  public int getTurn() {
    return cnt;
  }

  public void killMe(BulletInst bullet) {
    bullet.owner.remove();
  }

  public void clear() {
    foreach (var ac in actor) {
      if (ac.getExist())
	((BulletActor) ac).removeForced();
    }
  }

  public void clearVisible() {
    foreach (var ac in actor) {
      if (ac.getExist())
	((BulletActor) ac).removeForcedVisible();
    }
  }

  public void clearVisibleEnemy() {
    foreach (var ac in actor) {
      if (ac.getExist())
	((BulletActor) ac).removeForcedVisibleEnemy();
    }
  }

  public void clearStuckEnemyHit(StuckEnemy se) {
    se.setWideCollision();
    foreach (var ac in actor) {
      if (ac.getExist()) {
	BulletActor ba = (BulletActor) ac;
	if (se.checkHit(ba.bullet.pos)) {
	  ba.removeForcedVisible();
	}
      }
    }
  }

}
