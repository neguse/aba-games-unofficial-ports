// Copyright 2004 Kenta Cho. All rights reserved.
using static GameMath;
using Lub;
class Fragment: Actor {
  public bool isExist = false;
  public bool getExist() { return isExist; }
  public void setExist(bool value) { isExist = value; }

  // TODO(tcs): a field cannot start with a call: set it in Init(), or let Rand be made with new
  public static Rand rand = Rand.Make();
  // TODO(tcs): give pos a value
  public Vector pos;
  // TODO(tcs): give vel a value
  public Vector vel;
  // TODO(tcs): give size a value
  public Vector size;
  public float deg = 0;
  public float md = 0;
  public int shape = 0;
  public int color = 0;
  public int cnt = 0;



  public Actor newActor() {
    return new Fragment { };
  }

  public void init(ActorInitializer ini) {
    pos = new Vector { };
    vel = new Vector { };
    size = new Vector { };
  }

  public void set(int sh, int cl, float x, float y, Vector s) {
    shape = sh;
    color = cl;
    pos.x = x;
    pos.y = y;
    size.x = s.x;
    size.y = s.y;
    vel.x = rand.nextSignedFloat(0.2f);
    vel.y = rand.nextSignedFloat(0.1f);
    deg = 0;
    md = rand.nextSignedFloat(8);
    cnt = 32 + rand.nextInt(48);
    isExist = true;
  }

  public const float GRAVITY = 0.012f;

  public void move() {
    cnt--;
    if (cnt < 0) {
      isExist = false;
      return;
    }
    pos.add(vel);
    vel.y -= GRAVITY;
    deg += md;
  }

  public void draw(List<float> model, List<float> tint, Blend? blend, Mesh target = null) {
    bool depth = false; GfxCull cull = GfxCull.Front; float width = 1;
    if (cnt < 16) {
      if ((cnt & 1) == 1)
	return;
    } else if (cnt < 32) {
      if ((cnt % 3) == 2)
	return;
    } else {
      if ((cnt % 4) == 3)
	return;
    }
    List<float> parent1 = model;
    model = Transform.Translate(model, pos.x, pos.y, -1);
    model = Transform.Rotate(model, deg, 0, 0, 1);
    model = Transform.Scale(model, size.x, size.y, (size.x  + size.y) / 2);
    {
      Mesh shape2 = Tumiki.meshes[shape + color * Tumiki.SHAPE_NUM +
	       Tumiki.SHAPE_NUM * Tumiki.COLOR_NUM];
      if (cull == GfxCull.None) {
        Gfx.Draw(Game.shader, shape2.count(), shape2.Bindings(model, tint, width),
            new DrawOptions { Depth = depth, DepthWrite = depth, Cull = cull, Blend = blend });
      } else foreach (var range in shape2.ranges) {
        Gfx.Draw(Game.shader, range.count, shape2.Bindings(model, tint, width, range.first / 3),
            new DrawOptions { Depth = depth, DepthWrite = depth,
            Cull = range.material == (int)GfxCull.None ? GfxCull.None : cull, Blend = blend });
      }
    }
    model = parent1;
  }
}

class FragmentInitializer: ActorInitializer {
}
