// Copyright 2004 Kenta Cho. All rights reserved.
using Lub;
class BulletActor {
  public bool isExist = false;

  public static float totalBulletsSpeed = 0;
  public BulletInst bullet = new BulletInst { };

  public const float FIELD_SPACE = 0.5f;
  public bool isSimple = false;
  public bool isTop = false;
  public bool isVisible = false;
  public Vector ppos = new Vector { };
  public const float SHIP_HIT_WIDTH = 0.4f;
  public int cnt = 0;
  public bool isWait = false;
  public int postWait = 0;
  public int waitCnt = 0;
  public bool isMorphSeed = false;

  public static void resetTotalBulletsSpeed() {
    totalBulletsSpeed = 0;
  }

  public void start(float speedRank, int shape, int color, float size,
		     float xReverse, float yReverse,
		     BulletTarget target, int type) {
    isExist = true;
    isTop = false;
    isWait = false;
    isVisible = true;
    isMorphSeed = false;
    ppos.x = bullet.pos.x;
    ppos.y = bullet.pos.y;
    bullet.setParam(speedRank, shape, color, size, xReverse, yReverse, target, type);
    cnt = 0;
  }

  public void setPattern(List<PatternState> runner,
		  float x, float y, float deg, float speed,
		  float rank, float speedRank,
		  int shape, int color, float size,
		  float xReverse, float yReverse,
		  BulletTarget target, int type,
		  List<int> parser, List<float> ranks, List<float> speeds,
		  int morphNum, int morphIdx) {
    bullet.setPattern(runner, x, y, deg, speed, rank);
    bullet.setMorph(parser, ranks, speeds, morphNum, morphIdx);
    isSimple = false;
    start(speedRank, shape, color, size, xReverse, yReverse, target, type);
  }

  public void set(float x, float y, float deg, float speed,
		  float rank, float speedRank,
		  int shape, int color, float size,
		  float xReverse, float yReverse,
		  BulletTarget target, int type) {
    bullet.set(x, y, deg, speed, rank);
    bullet.morphIdx = 0; bullet.morphNum = bullet.morphIdx;
    isSimple = true;
    start(speedRank, shape, color, size, xReverse, yReverse, target, type);
  }

  public void setInvisible() {
    isVisible = false;
  }

  public void setTop() {
    isTop = true;
    setInvisible();
  }

  public void unsetTop() {
    isTop = false;
  }

  public void setWait(int prvw, int pstw) {
    isWait = true;
    waitCnt = prvw;
    postWait = pstw;
  }

  public void setMorphSeed() {
    isMorphSeed = true;
  }

  public void rewind() {
    bullet.remove();
    List<PatternState> runner = BulletInst.createRunner(bullet.parser[0]);
    bullet.setRunner(runner);
    bullet.resetMorph();
  }

  public void removeForced() {
    if (!isSimple)
      bullet.remove();
    isExist = false;
  }

  public void removeForcedVisible() {
    var particles = Game.manager.particles;
    if (isVisible) {
      particles.add(1, bullet.pos, bullet.deg, 0, bullet.velocity * bullet.speedRank(), 0.4f,
		    ParticleType.SPARK);
      removeForced();
    }
  }

  public void removeForcedVisibleEnemy() {
    var particles = Game.manager.particles;
    if (isVisible && bullet.type == BulletType.ENEMY) {
      particles.add(1, bullet.pos, bullet.deg, 0, bullet.velocity * bullet.speedRank(), 0.4f,
		    ParticleType.SPARK);
      removeForced();
    }
  }

  public void checkShipHit() {
    var ship = Game.manager.ship;
    float bmvx = 0;
    float bmvy = 0;
    float inaa = 0;
    bmvx = ppos.x;
    bmvy = ppos.y;
    bmvx -= bullet.pos.x;
    bmvy -= bullet.pos.y;
    inaa = bmvx * bmvx + bmvy * bmvy;
    if (inaa > 0.00001f) {
      float sofsx = 0;
      float sofsy = 0;
      float inab = 0;
      float hd = 0;
      sofsx = ship.pos.x;
      sofsy = ship.pos.y;
      sofsx -= bullet.pos.x;
      sofsy -= bullet.pos.y;
      inab = bmvx * sofsx + bmvy * sofsy;
      if (inab >= 0 && inab <= inaa) {
	hd = sofsx * sofsx + sofsy * sofsy - inab * inab / inaa;
	if (hd >= 0 && hd <= SHIP_HIT_WIDTH) {
	  ship.destroyed();
	}
      }
    }
  }

  public void move() {
    var field = Game.manager.field;
    var ship = Game.manager.ship;
    var particles = Game.manager.particles;
    var splinters = Game.manager.splinters;
    var enemies = Game.manager.enemies;
    Vector tpos = bullet.target.getTargetPos();
    ppos.x = bullet.pos.x;
    ppos.y = bullet.pos.y;
    if (isTop) {
      bullet.deg = (Math.Atan2(tpos.x - bullet.pos.x, tpos.y - bullet.pos.y) * bullet.xReverse
		    + Math.PI / 2) * bullet.yReverse - Math.PI / 2;
    }
    if (isWait && waitCnt > 0) {
      waitCnt--;
      if (bullet.vanished)
	removeForced();
      return;
    }
    if (!isSimple) {
      bullet.move();
      if (bullet.isEnd()) {
	if (isTop) {
	  rewind();
	  if (isWait) {
	    waitCnt = postWait;
	    return;
	  }
	} else if (isMorphSeed) {
	  removeForced();
	  return;
	}
      }
    }
    if (bullet.vanished) {
      removeForced();
      return;
    }
    bullet.pos.x +=
      (Math.Sin(bullet.deg) * bullet.velocity + bullet.acc.x) * bullet.speedRank() * bullet.xReverse;
    bullet.pos.y +=
      (Math.Cos(bullet.deg) * bullet.velocity - bullet.acc.y) * bullet.speedRank() * bullet.yReverse;
    if (isVisible) {
      switch (bullet.type) {
      case BulletType.ENEMY:
	totalBulletsSpeed += bullet.velocity * bullet.speedRank();
	if (splinters.checkHit(bullet.pos)) {
	  removeForcedVisible();
	} else {
	  if (ship.stuckEnemies.checkHitWithoutMyShip(bullet.pos) is { } hse) {
	    particles.add(3, bullet.pos, bullet.deg, 0.1f,
			  bullet.velocity * bullet.speedRank() / 2, 0.6f,
			  ParticleType.SMOKE);
	    particles.add(20, bullet.pos, 0, Math.PI * 2, 3, 0.4f, ParticleType.SPARK);
	    SoundManager.playSe(Se.STUCK_DESTROYED);
	    ship.hitStuckEnemiesPart(hse);
	    removeForced();
	  } else {
	    checkShipHit();
	  }
	}
	break;
      case BulletType.SHIP:
	if (enemies.checkHit(bullet.pos, 1)) {
	  particles.add(3, bullet.pos, bullet.deg, 0.1f, bullet.velocity * bullet.speedRank() / 2, 0.5f,
			ParticleType.SMOKE);
	  particles.add(3, bullet.pos, bullet.deg + Math.PI, 1, bullet.velocity * bullet.speedRank(), 0.3f,
			ParticleType.SPARK);
	  removeForced();
	}
	break;
      default:
          break;
      }
      if (field.checkHitInset(bullet.pos, FIELD_SPACE))
	removeForced();
    }
    cnt++;
  }

  public const int BULLET_COLOR = 8;
  public const int BULLET_SHADE = 3;

  public void draw(List<float> model, List<float>? tint, Blend? blend) {
    bool depth = false; GfxCull cull = GfxCull.Front; float width = bullet.type == BulletType.ENEMY ? 2 : 1;
    if (!isVisible)
      return;
    float d = 0;
    d = (-bullet.deg * bullet.xReverse + Math.PI / 2) * bullet.yReverse - Math.PI / 2;
    List<float> parent1 = model;
    model = Transform.Translate(model, bullet.pos.x, bullet.pos.y, 0);
    int s = 0;
    switch (bullet.shape) {
    case 0:
      model = Transform.Rotate(model, GameMath.rtod(d), 0, 0, 1);
      model = Transform.Scale(model, bullet.bulletSize * 0.2f, bullet.bulletSize * 0.5f, 0.3f);
      s = 0;
      break;
    case 1:
      model = Transform.Rotate(model, GameMath.rtod(d), 0, 0, 1);
      model = Transform.Scale(model, bullet.bulletSize * 0.2f, bullet.bulletSize * 0.5f, 0.3f);
      s = 5;
      break;
    case 2:
      model = Transform.Rotate(model, cnt * 11, 0, 0, 1);
      model = Transform.Scale(model, bullet.bulletSize * 0.4f, bullet.bulletSize * 0.4f, 0.3f);
      s = 0;
      break;
    default:
        break;
    }
    {
      Mesh shape2 = Tumiki.meshes[s +
	       (BULLET_COLOR + bullet.color) * Tumiki.SHAPE_NUM +
	       BULLET_SHADE * Tumiki.COLOR_NUM * Tumiki.SHAPE_NUM];
      if (cull == GfxCull.None) {
        Gfx.Draw(Game.shader, shape2.count(), shape2.Bindings(model, tint, width),
            new DrawOptions { Depth = depth, DepthWrite = depth, Cull = cull, Blend = blend });
      } else foreach (var range in shape2.ranges) {
        Gfx.Draw(Game.shader, range.count, shape2.Bindings(model, tint, width, range.first / 3),
            new DrawOptions { Depth = depth, DepthWrite = depth,
            Cull = range.cull == GfxCull.None ? GfxCull.None : cull, Blend = blend });
      }
    }
    model = parent1;
  }
}

