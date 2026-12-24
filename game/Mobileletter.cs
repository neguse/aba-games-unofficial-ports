// Copyright 2004 Kenta Cho. All rights reserved.
using static GameMath;
using Lub;
class MobileLetter: Actor {
  public bool isExist = false;
  public bool getExist() { return isExist; }
  public void setExist(bool value) { isExist = value; }

  // TODO(tcs): a field cannot start with a call: set it in Init(), or let Rand be made with new
  public static Rand rand = Rand.Make();
  // TODO(tcs): give pos a value
  public Vector pos;
  public float deg = 0;
  public float md = 0;
  // TODO(tcs): give vel a value
  public Vector vel;
  // TODO(tcs): give root a value
  public Vector root;
  public float length = 0;
  public int str = 0;
  public int color = 0;
  public float size = 0;
  public int cnt = 0;



  public Actor newActor() {
    return new MobileLetter { };
  }

  public void init(ActorInitializer ini) {
    pos = new Vector { };
    vel = new Vector { };
    root = new Vector { };
  }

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

  public void draw(List<float> model, List<float> tint, Blend? blend, Mesh target = null) {
    bool depth = false; GfxCull cull = GfxCull.None; float width = 1;
    LetterRender.drawLetter(model, tint, blend, depth, cull, width, str, pos.x, pos.y, size, deg, color);
  }
}

class MobileLetterInitializer: ActorInitializer {
}

class MobileLetterPool {
  public required ActorPool Pool;
  public required List<Actor> actor;

  public required Field field;
  public required Rand rand;

  public static MobileLetterPool Make(int n, ActorInitializer ini, Field f)
  {
      var pool = ActorPool.Make(n, new MobileLetter { }, ini);
      return new MobileLetterPool { Pool = pool, actor = pool.actor, field = f, rand = Rand.Make() };
  }
  public Actor getInstance() { return Pool.getInstance(); }
  public void move() { Pool.move(); }
  public void draw(List<float> model, List<float> color, Blend? blend, Mesh target = null) { Pool.draw(model, color, blend, target); }
  public void clear() { Pool.clear(); }

  public void add(string str, float x, float lgt, float size, int cnt, int col) {
    int color = col;
    if (col < 0)
      rand.setSeed(-col);
    var strBytes = str;
    for (int letterIndex = 0; letterIndex < strBytes.ByteCount(); letterIndex++) {
      string c = AsciiText.At(strBytes, letterIndex);
      MobileLetter ml = (MobileLetter) getInstance();
      if (ml == null)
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
