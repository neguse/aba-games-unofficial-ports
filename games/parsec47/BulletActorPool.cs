// Copyright 2003 Kenta Cho. All rights reserved.
using Lub;
class BulletActorPool {
  public ActorPool<BulletActor> pool = new ActorPool<BulletActor> { };

  public int cnt = 0;

  public void init(int n) { pool.fill(n, () => new BulletActor { meshKey = ActorMesh.nextKey() }); }
  public BulletActor? getInstance() { return pool.getInstance(a => a.isExist) is { } i ? pool.actor[i] : null; }
  public void draw(List<float> model, List<float>? color, Blend? blend) { foreach (var a in pool.actor) if (a.isExist) a.draw(model, color, blend); }

  // rb が撃つ、まっすぐ飛ぶ弾。
  public void addBullet(P47Bullet rb, float deg, float speed) {
    if (getInstance() is not { } ba)
      return;
    if (rb.isMorph) {
      List<PatternState> runner = P47Bullet.createRunner(rb.morphParser[rb.morphIdx]);
      ba.setMorphPattern(runner, rb.pos.x, rb.pos.y, deg, speed,
	     rb.rankNum,
	     rb.speedRank, rb.shape, rb.color, rb.bulletSize, rb.xReverse,
	     rb.morphParser, rb.morphNum, rb.morphIdx + 1, rb.morphCnt - 1);
    } else {
      ba.set(rb.pos.x, rb.pos.y, deg, speed,
	     rb.rankNum,
	     rb.speedRank, rb.shape, rb.color, rb.bulletSize, rb.xReverse);
    }
  }

  // rb が撃つ、弾幕で動く弾。
  public void addScriptBullet(P47Bullet rb, PatternState state, float deg, float speed) {
    if (getInstance() is not { } ba)
      return;
    List<PatternState> runner = [state];
    if (rb.isMorph)
      ba.setMorphPattern(runner, rb.pos.x, rb.pos.y, deg, speed,
	     rb.rankNum,
	     rb.speedRank, rb.shape, rb.color, rb.bulletSize, rb.xReverse,
	     rb.morphParser, rb.morphNum, rb.morphIdx, rb.morphCnt);
    else
      ba.setPattern(runner, rb.pos.x, rb.pos.y, deg, speed,
	     rb.rankNum,
	     rb.speedRank, rb.shape, rb.color, rb.bulletSize, rb.xReverse);
  }

  // 敵を動かす、見えない弾。
  public BulletActor? addMoveBullet(List<PatternState> runner,
			       float x, float y, float deg, float speed,
			       float rank,
			       float speedRank, int shape, int color, float size, float xReverse) {
    if (getInstance() is not { } ba)
      return null;
    ba.setPattern(runner, x, y, deg, speed, rank, speedRank, shape, color, size, xReverse);
    ba.setInvisible();
    return ba;
  }

  // 敵が撃つ弾幕の、元になる見えない弾。
  public BulletActor? addTopBullet(int parser,
			       List<PatternState> runner,
			       float x, float y, float deg, float speed,
			       float rank,
			       float speedRank, int shape, int color, float size, float xReverse) {
    if (addMoveBullet(runner, x, y, deg, speed, rank, speedRank, shape, color, size, xReverse) is not { } ba)
      return null;
    ba.setTop(parser);
    return ba;
  }

  public BulletActor? addMorphTopBullet(int parser,
			       List<PatternState> runner,
			       float x, float y, float deg, float speed,
			       float rank,
			       float speedRank, int shape, int color, float size, float xReverse,
			       List<int> morph, int morphNum, int morphCnt) {
    if (getInstance() is not { } ba)
      return null;
    ba.setMorphPattern(runner, x, y, deg, speed, rank,
	   speedRank, shape, color, size, xReverse,
	   morph, morphNum, 0, morphCnt);
    ba.setTop(parser);
    return ba;
  }

  public void move() {
    foreach (var a in pool.actor) if (a.isExist) a.move();
    cnt++;
  }

  public int getTurn() {
    return cnt;
  }

  public void clear() {
    foreach (var a in pool.actor) if (a.isExist) a.remove();
  }
}
