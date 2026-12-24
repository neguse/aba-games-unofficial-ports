// Copyright 2003 Kenta Cho. All rights reserved.
using Lub;
class Fragment {
  public required string meshKey;
  public bool isExist = false;
  public static Fragment Make() =>
      new Fragment { meshKey = ActorMesh.nextKey(), pos = Vector.zeros(POINT_NUM), vel = Vector.zeros(POINT_NUM) };

  public const float R = 1;
  public const float G = 0.8f;
  public const float B = 0.6f;

  public static P47Rand rand = new P47Rand { };
  public const int POINT_NUM = 2;
  public required List<Vector> pos;
  public required List<Vector> vel;
  public Vector impact = new Vector { };
  public float z = 0;
  public float lumAlp = 0;
  public float retro = 0;
  public int cnt = 0;

  public void set(float x1, float y1, float x2, float y2, float z, float speed, float deg) {
    float r1 = rand.nextFloat(1);
    float r2 = rand.nextFloat(1);
    pos[0].x = x1 * r1 + x2 * (1 - r1);
    pos[0].y = y1 * r1 + y2 * (1 - r1);
    pos[1].x = x1 * r2 + x2 * (1 - r2);
    pos[1].y = y1 * r2 + y2 * (1 - r2);
    for (int index1 = 0; index1 < POINT_NUM; index1++) {
      vel[index1].x = rand.nextSignedFloat(1) * speed;
      vel[index1].y = rand.nextSignedFloat(1) * speed;
    }
    impact.x = Math.Sin(deg) * speed * 4;
    impact.y = Math.Cos(deg) * speed * 4;
    this.z = z;
    cnt = 32 + rand.nextInt(24);
    lumAlp = 0.8f + rand.nextFloat(0.2f);
    retro = 1;
    isExist = true;
  }

  public void move() {
    cnt--;
    if (cnt < 0) {
      isExist = false;
      return;
    }
    for (int index2 = 0; index2 < POINT_NUM; index2++) {
      pos[index2].add(vel[index2]);
      pos[index2].add(impact);
      vel[index2].mul(0.98f);
    }
    impact.mul(0.95f);
    lumAlp *= 0.98f;
    retro *= 0.97f;
  }

  public void draw(List<float> model, List<float>? color, Blend? blend) {
    var mesh = new Mesh { key = $"Fragment-draw-{meshKey}" };
    P47Screen.setRetroZ(z);
    P47Screen.setRetroParam(retro, 0.2f);
    P47Screen.appendLineRetro(mesh, pos[0].x, pos[0].y, pos[1].x, pos[1].y);

    if (mesh.count() > 0) Gfx.Draw(Game.shader, mesh.count(), mesh.Bindings(model, color, 1),
        new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = blend });
  }

  // mesh に線の両端を足す。
  public void drawLuminous(Mesh mesh) {
    if (lumAlp < 0.2f) return;
    List<float> color = [R, G, B, lumAlp];
    mesh.Vertex(pos[0].x, pos[0].y, z, color);
    mesh.Vertex(pos[1].x, pos[1].y, z, color);
  }
}

class FragmentPool {
  public ActorPool<Fragment> pool = new ActorPool<Fragment> { };

  public void init(int n) { pool.fill(n, () => Fragment.Make()); }
  public Fragment getInstanceForced() { return pool.getInstanceForced(); }
  public void move() { foreach (var a in pool.actor) if (a.isExist) a.move(); }
  public void draw(List<float> model, List<float>? color, Blend? blend) { foreach (var a in pool.actor) if (a.isExist) a.draw(model, color, blend); }
  public void drawLuminous(Mesh mesh) { foreach (var a in pool.actor) if (a.isExist) a.drawLuminous(mesh); }
}
