// Copyright 2004 Kenta Cho. All rights reserved.
using static GameMath;
using Lub;
class ScoreSign: Actor {
  public bool isExist = false;
  public bool getExist() { return isExist; }
  public void setExist(bool value) { isExist = value; }

  // TODO(tcs): give pos a value
  public Vector pos;
  public float my = 0;
  public float size = 0;
  public int num = 0;
  public int cnt = 0;

  public Actor newActor() {
    return new ScoreSign { };
  }

  public void init(ActorInitializer ini) {
    pos = new Vector { };
  }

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

  public void draw(List<float> model, List<float> tint, Blend? blend, Mesh target = null) {
    bool depth = false; GfxCull cull = GfxCull.Front; float width = 1;
    LetterRender.drawNumSign(model, tint, blend, depth, cull, width, num, pos.x, pos.y, size, 3);
  }
}

class ScoreSignInitializer: ActorInitializer {
}
