// Copyright 2004 Kenta Cho. All rights reserved.
using Lub;
class Fragment {
  public bool isExist = false;

  public static Rand rand = new Rand { };
  public Vector pos = new Vector { };
  public Vector vel = new Vector { };
  public Vector size = new Vector { };
  public float deg = 0;
  public float md = 0;
  public int shape = 0;
  public int color = 0;
  public int cnt = 0;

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

  public void draw(List<float> model, List<float>? tint, Blend? blend) {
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
            Cull = range.cull == GfxCull.None ? GfxCull.None : cull, Blend = blend });
      }
    }
    model = parent1;
  }
}

class FragmentPool {
  public ActorPool<Fragment> pool = new ActorPool<Fragment> { };

  public void init(int n) { pool.fill(n, () => new Fragment { }); }
  public Fragment getInstanceForced() { return pool.getInstanceForced(); }
  public void move() { foreach (var a in pool.actor) if (a.isExist) a.move(); }
  public void draw(List<float> model, List<float>? tint, Blend? blend) { foreach (var a in pool.actor) if (a.isExist) a.draw(model, tint, blend); }
  public void clear() { foreach (var a in pool.actor) a.isExist = false; }
}
