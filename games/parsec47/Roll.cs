// Copyright 2003 Kenta Cho. All rights reserved.
using Lub;
class Roll {
  public required string meshKey;
  public bool isExist = false;
  public static Roll Make() =>
      new Roll { meshKey = ActorMesh.nextKey(), pos = Vector.zeros(LENGTH), vel = Vector.zeros(LENGTH) };

  public bool released = false;
  public const int LENGTH = 4;
  public required List<Vector> pos;
  public const int NO_COLLISION_CNT = 45;
  public int cnt = 0;

  public const float BASE_LENGTH = 1.0f;
  public const float BASE_RESISTANCE = 0.8f;
  public const float BASE_SPRING = 0.2f;
  public const float BASE_SIZE = 0.2f;
  public const float BASE_DIST = 3;
  public const float SPEED = 0.75f;
  public required List<Vector> vel;
  public float dist = 0;

  public void set() {
    var ship = Game.manager.ship;
    for (int index1 = 0; index1 < LENGTH; index1++) {
      pos[index1].x = ship.pos.x;
      pos[index1].y = ship.pos.y;
      vel[index1].y = 0; vel[index1].x = 0;
    }
    cnt = 0;
    dist = 0;
    released = false;
    isExist = true;
  }

  public void move() {
    var ship = Game.manager.ship;
    var field = Game.manager.field;
    var manager = Game.manager;
    if (released) {
      pos[0].y += SPEED;
      if (pos[0].y > field.size.y) {
	isExist = false;
	return;
      }
      manager.addParticle(pos[0], Math.PI,
			  BASE_SIZE * LENGTH, SPEED / 8);
    } else {
      if (this.dist < BASE_DIST)
	this.dist += BASE_DIST / 90;
      pos[0].x = ship.pos.x + Math.Sin(cnt * 0.1f) * this.dist;
      pos[0].y = ship.pos.y + Math.Cos(cnt * 0.1f) * this.dist;
    }
    float dist = 0;
    float deg = 0;
    float v = 0;
    for (int index2 = 1; index2 < LENGTH; index2++) {
      pos[index2].x += vel[index2].x;
      pos[index2].y += vel[index2].y;
      vel[index2].x *= BASE_RESISTANCE;
      vel[index2].y *= BASE_RESISTANCE;
      dist = pos[index2].dist(pos[index2 - 1]);
      if (dist <= BASE_LENGTH)
	continue;
      v = (dist - BASE_LENGTH) * BASE_SPRING;
      deg = Math.Atan2(pos[index2 - 1].x - pos[index2].x, pos[index2 - 1].y - pos[index2].y);
      vel[index2].x += Math.Sin(deg) * v; vel[index2].y += Math.Cos(deg) * v;
    }
    cnt++;
  }

  public void draw(List<float> model, List<float>? color, Blend? blend) {
    var mesh = new Mesh { key = $"Roll-draw-{meshKey}" };
    if (released)
      P47Screen.setRetroParam(1, 0.2f);
    else
      P47Screen.setRetroParam(0.5f, 0.2f);
    for (int index3 = 0; index3 < LENGTH; index3++) {
      P47Screen.appendBoxRetro(mesh, pos[index3].x, pos[index3].y,
			     BASE_SIZE * (LENGTH - index3),  BASE_SIZE * (LENGTH - index3),
			     cnt * 0.1f);
    }

    if (mesh.count() > 0) Gfx.Draw(Game.shader, mesh.count(), mesh.Bindings(model, color, 1),
        new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = blend });
  }
}

class RollPool {
  public ActorPool<Roll> pool = new ActorPool<Roll> { };

  public void init(int n) { pool.fill(n, () => Roll.Make()); }
  public Roll? getInstance() { return pool.getInstance(a => a.isExist) is { } i ? pool.actor[i] : null; }
  public void move() { foreach (var a in pool.actor) if (a.isExist) a.move(); }
  public void draw(List<float> model, List<float>? color, Blend? blend) { foreach (var a in pool.actor) if (a.isExist) a.draw(model, color, blend); }
  public void clear() { foreach (var a in pool.actor) a.isExist = false; }
}
