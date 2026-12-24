// Copyright 2004 Kenta Cho. All rights reserved.
using Lub;
class MobileLetter {
  public bool isExist = false;

  public static Rand rand = new Rand { };
  public Vector pos = new Vector { };
  public float deg = 0;
  public float md = 0;
  public Vector vel = new Vector { };
  public Vector root = new Vector { };
  public float length = 0;
  public int str = 0;
  public int color = 0;
  public float size = 0;
  public int cnt = 0;

  public void set(float px, float py, float rx, float ry,
		  float l, int st, int cl, float si, int cn) {
    pos.x = px;
    pos.y = py;
    root.x = rx;
    root.y = ry;
    length = l;
    vel.x = rand.nextSignedFloat(2.5f);
    vel.y = rand.nextSignedFloat(1);
    str = st;
    color = cl;
    size = si;
    cnt = cn;
    deg = 0;
    md = rand.nextSignedFloat(10);
    isExist = true;
  }

  public const float GRAVITY = 0.2f;

  public void move() {
    cnt--;
    if (cnt < 0) {
      pos.x += (root.x - pos.x) * 0.97f;
      deg *= 0.95f;
      pos.y -= 3;
      if (pos.y < root.y - size * LetterRender.LETTER_HEIGHT)
	isExist = false;
      return;
    }
    pos.add(vel);
    vel.y += GRAVITY;
    deg += md;
    deg *= 0.95f;
    if (pos.dist(root) > length) {
      vel.mul(-0.57f);
      md *= -0.4f;
      pos.add(vel);
      pos.x += (root.x - pos.x) * 0.5f;
    }
    deg *= 0.99f;
  }

  public void draw(List<float> model, List<float>? tint, Blend? blend) {
    bool depth = false; GfxCull cull = GfxCull.None; float width = 1;
    LetterRender.drawLetter(model, tint, blend, depth, cull, width, str, pos.x, pos.y, size, deg, color);
  }
}

class MobileLetterPool {
  public ActorPool<MobileLetter> pool = new ActorPool<MobileLetter> { };

  public Rand rand = new Rand { };

  public void init(int n) { pool.fill(n, () => new MobileLetter { }); }
  public MobileLetter? getInstance() { return pool.getInstance(a => a.isExist) is { } i ? pool.actor[i] : null; }
  public void move() { foreach (var a in pool.actor) if (a.isExist) a.move(); }
  public void draw(List<float> model, List<float>? tint, Blend? blend) { foreach (var a in pool.actor) if (a.isExist) a.draw(model, tint, blend); }
  public void clear() { foreach (var a in pool.actor) a.isExist = false; }

  public void add(string str, float x, float lgt, float size, int cnt, int col) {
    var field = Game.manager.field;
    int color = col;
    if (col < 0)
      rand.setSeed(-col);
    for (int letterIndex = 0; letterIndex < str.ByteCount(); letterIndex++) {
      string c = AsciiText.At(str, letterIndex);
      if (getInstance() is not { } ml)
	return;
      if (c != " ") {
	int idx = LetterRender.convertCharToInt(c);
	if (col < 0)
	  color = rand.nextInt(LetterRender.COLOR_NUM);
	ml.set(x, field.size.y, x, field.size.y, lgt, idx, color, size, cnt);
      }
      x += LetterRender.LETTER_WIDTH * size;
    }
  }
}
