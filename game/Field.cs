// Copyright 2004 Kenta Cho. All rights reserved.
using static GameMath;
using Lub;
class Field {

  public const float GROUND_LEVEL = -17;
  public const int FIELD_NUM = 5;
  // TODO(tcs): give size a value
  public Vector size;
  public float eyeZ = 0;

  // TODO(tcs): give fieldObjs a value
  public ActorPool fieldObjs;
  // TODO(tcs): fill this list: every item needs a value
  public List<FieldPattern> fieldPattern = [];
  // TODO(tcs): give pattern a value
  public FieldPattern pattern;
  // TODO(tcs): give clearColor a value
  public Color clearColor;
  // TODO(tcs): give rand a value
  public Rand rand;
  public float mnx = 0;
  public float groundOffset = 0;

  public void init() {
    size = new Vector { };
    size.x = 21;
    size.y = 16;
    eyeZ = 20;
    fieldPattern = GameData.field;
    FieldObj fieldObjClass = new FieldObj { };
    FieldObjInitializer foi = new FieldObjInitializer { field = this };
    fieldObjs = ActorPool.Make(64, fieldObjClass, foi);
    rand = Rand.Make();
  }

  public const float GROUND_Y = 280;
  // TODO(tcs): fill this list: every item needs a value
  public List<Vector> backMountPos = [];

  public void start(int sn) {
    pattern = fieldPattern[sn];
    rand.setSeed(pattern.randSeed);
    clearColor = new Color(pattern.br, pattern.bg, pattern.bb);
    foreach (var flp in pattern.line)
      flp.cnt = flp.interval[rand.nextInt(flp.interval.Count)];
    fieldObjs.clear();
    float x = 0;
    float nx = 0;
    float tx = 0;
    float ty = 0;
    for (int i = 0; i < 4; i++) {
      tx = i * 160 + 80 + rand.nextSignedFloat(30);
      ty = GROUND_Y - 5 - rand.nextFloat(25);
      nx =  160 + i * 160 + rand.nextSignedFloat(30);
      backMountPos[i * 2] = new Vector { x = x, y = GROUND_Y };
      backMountPos[i * 2 + 1] = new Vector { x = tx, y = ty };
      x = nx;
    }
    for (int i = 0; i < 8; i++) {
      backMountPos[8 + i] = new Vector { x = backMountPos[i].x + 640, y = backMountPos[i].y };
    }
    backMountPos[16] = new Vector { x = 1280, y = GROUND_Y };
    mnx = 0;
  }

  public void move() {
    fieldObjs.move();
    foreach (var flp in pattern.line) {
      flp.cnt--;
      if (flp.cnt <= 0) {
	FieldObj fo = (FieldObj) fieldObjs.getInstance();
	if (fo != null) {
	  TumikiSet ts = flp.tumikiSet[rand.nextInt(flp.tumikiSet.Count)];
	  if (flp.onGround)
	    fo.setGround(ts, flp.z, pattern.scrollSpeed);
	  else
	    fo.setSky(ts, flp.z, pattern.scrollSpeed / 3 * 2, rand);
	}
	flp.cnt = flp.interval[rand.nextInt(flp.interval.Count)];
      }
    }
    mnx += pattern.scrollSpeed;
    if (mnx >= 640)
      mnx -= 640;
  }

  public void draw(List<float> model, List<float> tint, Blend? blend, bool depth, GfxCull cull, float width) {
    fieldObjs.draw(model, tint, blend);
  }

  public void setGroundY(float y) {
    groundOffset = y;
  }

  public void drawBack(List<float> model, List<float> tint, Blend? blend, bool depth, GfxCull cull, float width) {
    var mesh = new Mesh { key = "field-back" };
    int part1 = mesh.vertexCount();
    tint = [pattern.gr, pattern.gg, pattern.gb, 1];
    mesh.Vertex(0, 480, 0, tint);
    mesh.Vertex(640, 480, 0, tint);
    float gy1 = 400 - groundOffset;
    mesh.Vertex(640, gy1, 0, tint);
    mesh.Vertex(0, gy1, 0, tint);
    mesh.Vertex(0, gy1, 0, tint);
    mesh.Vertex(640, gy1, 0, tint);
    tint = [pattern.mrr(), pattern.mrg(), pattern.mrb(), 1];
    float gy2 = GROUND_Y - groundOffset;
    mesh.Vertex(640, gy2, 0, tint);
    mesh.Vertex(0, gy2, 0, tint);
    mesh.Quads(part1, mesh.vertexCount() - part1);
    int idx = 0;
    int part2 = mesh.vertexCount();
    for (int i = 0; i < backMountPos.Count / 2; i++) {
      float x1 = (backMountPos[idx].x - mnx);
      float x2 = (backMountPos[idx + 1].x - mnx);
      float x3 = (backMountPos[idx + 2].x - mnx);
      if (x1 >= 640)
	break;
      if (x3 >= 0) {
	tint = [pattern.mrr(), pattern.mrg(), pattern.mrb(), 1];
	mesh.Vertex(x1, backMountPos[idx].y - groundOffset, 0, tint);
	tint = [pattern.mtr, pattern.mtg, pattern.mtb, 1];
	mesh.Vertex(x2, backMountPos[idx + 1].y - groundOffset, 0, tint);
	tint = [pattern.mrr(), pattern.mrg(), pattern.mrb(), 1];
	mesh.Vertex(x3, backMountPos[idx + 2].y - groundOffset, 0, tint);
      }
      idx += 2;
    }
    for (int vi = part2; vi + 2 < mesh.vertexCount(); vi += 3) mesh.Triangle(vi, vi + 1, vi + 2);

    Gfx.Draw(Game.shader, mesh.count(), mesh.Bindings(model, tint, width),
        new DrawOptions { Depth = depth, DepthWrite = depth, Cull = cull, Blend = blend });
  }

  public bool checkHit(Vector p) {
    if (p.x < -size.x || p.x > size.x || p.y < -size.y || p.y > size.y)
      return true;
    return false;
  }

  public bool checkHitInset(Vector p, float space) {
    if (p.x < -size.x + space || p.x > size.x - space ||
	p.y < -size.y + space || p.y > size.y - space)
      return true;
    return false;
  }

  public bool checkHitBounds(Vector p, float xm, float xp, float ym, float yp) {
    if (p.x < -size.x - xp || p.x > size.x - xm ||
	p.y < -size.y - yp || p.y > size.y - ym)
      return true;
    return false;
  }
}

class FieldObj: Actor {
  public bool isExist = false;
  public bool getExist() { return isExist; }
  public void setExist(bool value) { isExist = value; }

  // TODO(tcs): give field a value
  public Field field;
  // TODO(tcs): give pos a value
  public Vector pos;
  public float speed = 0;
  public float z = 0;
  public float fx = 0;
  // TODO(tcs): give tumikiSet a value
  public TumikiSet tumikiSet;

  public Actor newActor() {
    return new FieldObj { };
  }

  public void init(ActorInitializer ini) {
    FieldObjInitializer foi = (FieldObjInitializer) ini;
    field = foi.field;
    pos = new Vector { };
  }

  public float calcXLimit() {
    float sz = field.eyeZ - z;
    float x = field.size.x / field.eyeZ * sz * 1.3f;
    return x;
  }

  public float calcHeight() {
    return Field.GROUND_LEVEL - tumikiSet.sizeYm;
  }

  public float calcSkyHeight(Rand rand) {
    float sz = field.eyeZ - z;
    float y = field.size.y / field.eyeZ * sz * 0.8f;
    return rand.nextFloat(y);
  }

  public void set(TumikiSet ts, float z, float s) {
    tumikiSet = ts;
    this.z = z;
    pos.x = calcXLimit();
    fx = -pos.x;
    speed = s;
    isExist = true;
  }

  public void setGround(TumikiSet ts, float z, float s) {
    set(ts, z, s);
    pos.y = calcHeight();
  }

  public void setSky(TumikiSet ts, float z, float s, Rand rand) {
    set(ts, z, s);
    pos.y = calcSkyHeight(rand);
  }

  public void move() {
    pos.x -= speed;
    if (pos.x < fx)
      isExist = false;
  }

  public void draw(List<float> model, List<float> tint, Blend? blend, Mesh target = null) {
    bool depth = true; GfxCull cull = GfxCull.Front; float width = 1;
    tumikiSet.drawShade(model, tint, blend, depth, cull, width, pos, z, 2);
  }
}

class FieldObjInitializer: ActorInitializer {

  public required Field field;
}
