// Copyright 2003 Kenta Cho. All rights reserved.
using Lub;
class Lock {
  public required string meshKey;
  public bool isExist = false;
  public static Lock Make() =>
      new Lock { meshKey = ActorMesh.nextKey(), pos = Vector.zeros(LENGTH) };

  public const int SEARCH = 0;
  public const int SEARCHED = 1;
  public const int LOCKING = 2;
  public const int LOCKED = 3;
  public const int FIRED = 4;
  public const int HIT_STATE = 5;
  public const int CANCELED = 6;
  public int state = 0;
  public const int LENGTH = 12;
  public required List<Vector> pos;
  public const int NO_COLLISION_CNT = 8;
  public int cnt = 0;
  public float targetLockMinY = 0;
  public Enemy? targetLockedEnemy = null;
  public int targetLockedPart = 0;
  public Vector targetLockedPos = new Vector { };
  public bool released = false;

  public static P47Rand rand = new P47Rand { };
  public Vector vel = new Vector { };

  public void reset() {
    var ship = Game.manager.ship;
    for (int index1 = 0; index1 < LENGTH; index1++) {
      pos[index1].x = ship.pos.x;
      pos[index1].y = ship.pos.y;
    }
    vel.x = rand.nextSignedFloat(1.5f);
    vel.y = -2;
    cnt = 0;
  }

  public void set() {
    var field = Game.manager.field;
    reset();
    state = SEARCH;
    targetLockMinY = field.size.y * 2;
    released = false;
    isExist = true;
  }

  public void hit() {
    state = HIT_STATE;
    cnt = 0;
  }

  public const float SPEED = 0.01f;
  public const int LOCK_CNT = 8;

  public void move() {
    var field = Game.manager.field;
    var manager = Game.manager;
    if (state == LOCKED && cnt >= NO_COLLISION_CNT) state = FIRED;
    if (state == SEARCH) {
      isExist = false;
      return;
    } else if (state == SEARCHED) {
      state = LOCKING;
      SoundManager.playSe(SoundManager.LOCK);
    }
    if (state != HIT_STATE && state != CANCELED && targetLockedEnemy is { } locked) {
      if (targetLockedPart < 0) {
	targetLockedPos.x = locked.pos.x;
	targetLockedPos.y = locked.pos.y;
      } else {
	targetLockedPos.x = locked.pos.x + locked.type.batteryType[targetLockedPart].collisionPos.x;
	targetLockedPos.y = locked.pos.y + locked.type.batteryType[targetLockedPart].collisionPos.y;
      }
    }
    switch (state) {
    case LOCKING:
      if (cnt >= LOCK_CNT) {
	state = LOCKED;
	SoundManager.playSe(SoundManager.LASER);
	cnt = 0;
      }
      break;
    case LOCKED or FIRED or CANCELED:
      if (state != CANCELED) {
	if (targetLockedEnemy is not { } enemy || !enemy.isExist ||
	    enemy.shield <= 0 ||
	    (targetLockedPart >= 0 && enemy.battery[targetLockedPart].shield <= 0) ) {
	  state = CANCELED;
	} else {
	  vel.x += (targetLockedPos.x - pos[0].x) * SPEED;
	  vel.y += (targetLockedPos.y - pos[0].y) * SPEED;
	}
	vel.x *= 0.9f;
	vel.y *= 0.9f;
	pos[0].x += (targetLockedPos.x - pos[0].x) * 0.002f * cnt;
	pos[0].y += (targetLockedPos.y - pos[0].y) * 0.002f * cnt;
      } else {
	vel.y += (field.size.y * 2 - pos[0].y) * SPEED;
      }
      for (int index2 = LENGTH - 1; index2 > 0; index2--) {
	pos[index2].x = pos[index2-1].x;
	pos[index2].y = pos[index2-1].y;
      }
      pos[0].x += vel.x;
      pos[0].y += vel.y;
      if (pos[0].y > field.size.y + 5) {
	if (state == CANCELED) {
	  isExist = false;
	  return;
	} else {
	  state = LOCKED;
	  SoundManager.playSe(SoundManager.LASER);
	  reset();
	}
      }
      float d = Math.Atan2(pos[1].x - pos[0].x, pos[1].y - pos[0].y);
      manager.addParticle(pos[0], d, 0, SPEED * 32);
      break;
    case HIT_STATE:
      for (int index3 = 1; index3 < LENGTH; index3++) {
	pos[index3].x = pos[index3-1].x;
	pos[index3].y = pos[index3-1].y;
      }
      if (cnt > 5) {
	if (!released) {
	  state = LOCKED;
	  SoundManager.playSe(SoundManager.LASER);
	  reset();
	} else {
	  isExist = false;
	  return;
	}
      }
      break;
    default:
        break;
    }
    cnt++;
  }

  public void draw(List<float> model, List<float>? color, Blend? blend) {
    var mesh = new Mesh { key = $"Lock-draw-{meshKey}" };
    switch (state) {
    case LOCKING: {
      float y = targetLockedPos.y - (LOCK_CNT - cnt) * 0.5f;
      float angle = (LOCK_CNT - cnt) * 0.1f;
      float radius = (LOCK_CNT - cnt) * 0.5f + 0.8f;
      P47Screen.setRetroParam(GameMath.integer((LOCK_CNT - cnt) / LOCK_CNT), 0.2f);
      for (int index4 = 0; index4 < 3; index4++) {
	P47Screen.appendBoxRetro(mesh, targetLockedPos.x + Math.Sin(angle) * radius,
			       y + Math.Cos(angle) * radius,
			       0.2f, 1, angle + 3.14f / 2);
	angle += 6.28f / 3;
      }
      break; }
    case LOCKED or FIRED or CANCELED or HIT_STATE:
      float d = 0;
      float r = 0.8f;
      P47Screen.setRetroParam(0, 0.2f);
      for (int index5 = 0; index5 < 3; index5++) {
	P47Screen.appendBoxRetro(mesh, targetLockedPos.x + Math.Sin(d) * r,
			       targetLockedPos.y + Math.Cos(d) * r,
			       0.2f, 1, d + 3.14f / 2);
	d += 6.28f / 3;
      }
      r = cnt * 0.1f;
      for (int index6 = 0; index6 < LENGTH - 1; index6++) {
	float rr = r;
	if (rr < 0)
	  rr = 0;
	else if (rr > 1)
	  rr = 1;
	P47Screen.setRetroParam(rr, 0.33f);
	P47Screen.appendLineRetro(mesh, pos[index6].x, pos[index6].y, pos[index6 + 1].x, pos[index6 + 1].y);
	r -= 0.1f;
      }
      break;
    default:
        break;
    }

    if (mesh.count() > 0) Gfx.Draw(Game.shader, mesh.count(), mesh.Bindings(model, color, 1),
        new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = blend });
  }
}

class LockPool {
  public ActorPool<Lock> pool = new ActorPool<Lock> { };

  public void init(int n) { pool.fill(n, () => Lock.Make()); }
  public Lock? getInstance() { return pool.getInstance(a => a.isExist) is { } i ? pool.actor[i] : null; }
  public void move() { foreach (var a in pool.actor) if (a.isExist) a.move(); }
  public void draw(List<float> model, List<float>? color, Blend? blend) { foreach (var a in pool.actor) if (a.isExist) a.draw(model, color, blend); }
  public void clear() { foreach (var a in pool.actor) a.isExist = false; }
}
