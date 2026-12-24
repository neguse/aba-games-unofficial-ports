// Copyright 2004 Kenta Cho. All rights reserved.
using Lub;
class ScoreSign {
  public bool isExist = false;

  public Vector pos = new Vector { };
  public float my = 0;
  public float size = 0;
  public int num = 0;
  public int cnt = 0;

  public const float FIELD_X = 14.5f;

  public void set(Vector p, int n, float s) {
    pos.x = p.x;
    pos.y = p.y;
    if (pos.x > FIELD_X - s * 2)
      pos.x = FIELD_X - s * 2;
    num = n;
    size = s;
    my = 0.3f;
    cnt = 60;
    isExist = true;
  }

  public void move() {
    cnt--;
    if (cnt < 0) {
      isExist = false;
      return;
    }
    pos.y += my;
    my *= 0.92f;
  }

  public void draw(List<float> model, List<float>? tint, Blend? blend) {
    bool depth = false; GfxCull cull = GfxCull.Front; float width = 1;
    LetterRender.drawNumSign(model, tint, blend, depth, cull, width, num, pos.x, pos.y, size, 3);
  }
}

class ScoreSignPool {
  public ActorPool<ScoreSign> pool = new ActorPool<ScoreSign> { };

  public void init(int n) { pool.fill(n, () => new ScoreSign { }); }
  public ScoreSign getInstanceForced() { return pool.getInstanceForced(); }
  public void move() { foreach (var a in pool.actor) if (a.isExist) a.move(); }
  public void draw(List<float> model, List<float>? tint, Blend? blend) { foreach (var a in pool.actor) if (a.isExist) a.draw(model, tint, blend); }
  public void clear() { foreach (var a in pool.actor) a.isExist = false; }
}
