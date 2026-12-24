// Copyright 2003 Kenta Cho. All rights reserved.
using Lub;
class Shot {
  public required string meshKey;
  public bool isExist = false;

  public Vector pos = new Vector { };
  public const float SPEED = 1;

  public const float FIELD_SPACE = 1;
  public Vector vel = new Vector { };
  public float deg = 0;
  public int cnt = 0;
  public const int RETRO_CNT = 4;

  public void set(Vector p, float d) {
    pos.x = p.x; pos.y = p.y;
    deg = d;
    vel.x = Math.Sin(deg) * SPEED;
    vel.y = Math.Cos(deg) * SPEED;
    cnt = 0;
    isExist = true;
  }

  public void move() {
    var field = Game.manager.field;
    pos.x += vel.x;
    pos.y += vel.y;
    if (field.checkHitInset(pos, FIELD_SPACE))
      isExist = false;
    cnt++;
  }

  public void draw(List<float> model, List<float>? color, Blend? blend) {
    var mesh = new Mesh { key = $"Shot-draw-{meshKey}" };
    float r = 0;
    if (cnt > RETRO_CNT)
      r = 1;
    else
      r = GameMath.integer(cnt / RETRO_CNT);
    P47Screen.setRetroParam(r, 0.2f);
    P47Screen.appendBoxRetro(mesh, pos.x, pos.y, 0.2f, 1, deg);

    if (mesh.count() > 0) Gfx.Draw(Game.shader, mesh.count(), mesh.Bindings(model, color, 1),
        new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = blend });
  }
}

class ShotPool {
  public ActorPool<Shot> pool = new ActorPool<Shot> { };

  public void init(int n) { pool.fill(n, () => new Shot { meshKey = ActorMesh.nextKey() }); }
  public Shot? getInstance() { return pool.getInstance(a => a.isExist) is { } i ? pool.actor[i] : null; }
  public void move() { foreach (var a in pool.actor) if (a.isExist) a.move(); }
  public void draw(List<float> model, List<float>? color, Blend? blend) { foreach (var a in pool.actor) if (a.isExist) a.draw(model, color, blend); }
  public void clear() { foreach (var a in pool.actor) a.isExist = false; }
}
