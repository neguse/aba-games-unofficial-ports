// Copyright 2003 Kenta Cho. All rights reserved.
using Lub;
class BulletActorPool {
  public required ActorPool Pool;
  public required List<Actor> actor;

  public int cnt = 0;

  public static BulletActorPool Make(int n, ActorInitializer ini)
  {
      var pool = ActorPool.Make(n, BulletActor.Make(), ini);
      var bulletActorPool = new BulletActorPool { Pool = pool, actor = pool.actor };
      P47Bullet.world = new P47World { pool = bulletActorPool };
      BulletActor.init_0();
      bulletActorPool.cnt = 0;
      return bulletActorPool;
  }
  public Actor getInstance() { return Pool.getInstance(); }
  public void draw(List<float> model, List<float> color, Blend? blend, Mesh target = null) { Pool.draw(model, color, blend, target); }

  public void addBullet_2(float deg, float speed) {
    if (getInstance() is not { } ba)
      return;
    P47Bullet rb = (P47Bullet) P47Bullet.now;
    if (rb.isMorph) {
      List<PatternState> runner = P47Bullet.createRunner(rb.morphParser[rb.morphIdx]);
      ba.set_15(runner, P47Bullet.now.pos.x, P47Bullet.now.pos.y, deg, speed,
	     P47Bullet.now.rankNum,
	     rb.speedRank, rb.shape, rb.color, rb.bulletSize, rb.xReverse,
	     rb.morphParser, rb.morphNum, rb.morphIdx + 1, rb.morphCnt - 1);
    } else {
      ba.set_10(P47Bullet.now.pos.x, P47Bullet.now.pos.y, deg, speed,
	     P47Bullet.now.rankNum,
	     rb.speedRank, rb.shape, rb.color, rb.bulletSize, rb.xReverse);
    }
  }

  public void addScriptBullet(PatternState state, float deg, float speed) {
    if (getInstance() is not { } ba)
      return;
    List<PatternState> runner = [state];
    P47Bullet rb = (P47Bullet) P47Bullet.now;
    if (rb.isMorph)
      ba.set_15(runner, P47Bullet.now.pos.x, P47Bullet.now.pos.y, deg, speed,
	     P47Bullet.now.rankNum,
	     rb.speedRank, rb.shape, rb.color, rb.bulletSize, rb.xReverse,
	     rb.morphParser, rb.morphNum, rb.morphIdx, rb.morphCnt);
    else
      ba.set_11(runner, P47Bullet.now.pos.x, P47Bullet.now.pos.y, deg, speed,
	     P47Bullet.now.rankNum,
	     rb.speedRank, rb.shape, rb.color, rb.bulletSize, rb.xReverse);
  }

  public BulletActor addBullet_11(List<PatternState> runner,
			       float x, float y, float deg, float speed,
			       float rank,
			       float speedRank, int shape, int color, float size, float xReverse) {
    if (getInstance() is not { } ba)
      return null;
    ba.set_11(runner, x, y, deg, speed, rank, speedRank, shape, color, size, xReverse);
    ba.setInvisible();
    return ba;
  }

  public BulletActor addBullet_12(int parser,
			       List<PatternState> runner,
			       float x, float y, float deg, float speed,
			       float rank,
			       float speedRank, int shape, int color, float size, float xReverse) {
    BulletActor ba =
      addBullet_11(runner, x, y, deg, speed, rank, speedRank, shape, color, size, xReverse);
    if (ba == null)
      return null;
    ba.setTop(parser);
    return ba;
  }

  public BulletActor addBullet_15(int parser,
			       List<PatternState> runner,
			       float x, float y, float deg, float speed,
			       float rank,
			       float speedRank, int shape, int color, float size, float xReverse,
			       List<int> morph, int morphNum, int morphCnt) {
    if (getInstance() is not { } ba)
      return null;
    ba.set_15(runner, x, y, deg, speed, rank,
	   speedRank, shape, color, size, xReverse,
	   morph, morphNum, 0, morphCnt);
    ba.setTop(parser);
    return ba;
  }

  public void move() {
    Pool.move();
    cnt++;
  }

  public int getTurn() {
    return cnt;
  }

  public void killMe(P47Bullet bullet) {
    bullet.owner.remove();
  }

  public void clear() {
    for (int index0 = 0; index0 < actor.Count; index0++) {
      if (actor[index0].isExist)
	((BulletActor) actor[index0]).remove();
    }
  }

}
