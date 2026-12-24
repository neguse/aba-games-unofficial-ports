// Copyright 2004 Kenta Cho. All rights reserved.
using Lub;
class TumikiSet {
  public List<Tumiki> tumiki = [];
  public int score = 0;
  public int fireScore = 0;
  public int fireScoreInterval = 0;
  public float sizeXm = 0;
  public float sizeXp = 0;
  public float sizeYm = 0;
  public float sizeYp = 0;
  public float size = 0;

  public static TumikiSet Make(int score, int fireScore, int fireScoreInterval, List<Tumiki> tumiki) {
    float xm = float.MaxValue;
    float xp = 1.17549435e-38f;
    float ym = float.MaxValue;
    float yp = 1.17549435e-38f;
    foreach (var t in tumiki) {
      xm = Math.Min(xm, t.ofs.x - t.size.x); xp = Math.Max(xp, t.ofs.x + t.size.x);
      ym = Math.Min(ym, t.ofs.y - t.size.y); yp = Math.Max(yp, t.ofs.y + t.size.y);
    }
    return new TumikiSet {
      score = score, fireScore = fireScore, fireScoreInterval = fireScoreInterval, tumiki = tumiki,
      sizeXm = xm, sizeXp = xp, sizeYm = ym, sizeYp = yp, size = -xm + xp - ym + yp,
    };
  }

  public static TumikiSet getInstance(string name) { return GameData.Find_tumiki(name); }

  // etb を、撃ち始めた弾 1 つに 1 つ入れ直す。
  public void addTopBullets(int barragePtnIdx, BulletActorPool bullets, List<EnemyTopBullet> etb,
			    BulletTarget target, int type) {
    etb.Clear();
    foreach (var t in tumiki) {
      if (t.addTopBullet(barragePtnIdx, bullets, target, type) is { } ba)
	etb.Add(new EnemyTopBullet { actor = ba, tumiki = t });
    }
  }

  public void breakIntoFragmentsAt(FragmentPool fragments, float x, float y, float d) {
    foreach (var t in tumiki) {
      float ox = t.ofs.x * Math.Cos(d) - t.ofs.y * Math.Sin(d);
      float oy = t.ofs.x * Math.Sin(d) + t.ofs.y * Math.Cos(d);
      var fr = fragments.getInstanceForced();
      fr.set(t.shape, t.color, x + ox, y + oy, t.size);
    }
  }

  public void breakIntoFragments(FragmentPool fragments, Vector pos, float d) {
    breakIntoFragmentsAt(fragments, pos.x, pos.y, d);
  }

  public void drawRotated(List<float> model, List<float>? tint, Blend? blend, bool depth, GfxCull cull, float width, Vector pos, float z, float deg) {
    foreach (var t in tumiki)
      t.drawRotated(model, tint, blend, depth, cull, width, pos, z, 0, deg);
  }

  public void drawShadeRotated(List<float> model, List<float>? tint, Blend? blend, bool depth, GfxCull cull, float width, Vector pos, float z, int shade, float deg) {
    foreach (var t in tumiki)
      t.drawRotated(model, tint, blend, depth, cull, width, pos, z, shade, deg);
  }

  public void drawShadeScaled(List<float> model, List<float>? tint, Blend? blend, bool depth, GfxCull cull, float width, Vector pos, float z, int shade, float deg, float size) {
    foreach (var t in tumiki)
      t.drawScaled(model, tint, blend, depth, cull, width, pos, z, shade, deg, size);
  }

  public void draw(List<float> model, List<float>? tint, Blend? blend, bool depth, GfxCull cull, float width, Vector pos, float z) {
    foreach (var t in tumiki)
      t.draw(model, tint, blend, depth, cull, width, pos, z, 0);
  }

  public void drawShade(List<float> model, List<float>? tint, Blend? blend, bool depth, GfxCull cull, float width, Vector pos, float z, int shade) {
    foreach (var t in tumiki)
      t.draw(model, tint, blend, depth, cull, width, pos, z, shade);
  }

  public void drawAt(List<float> model, List<float>? tint, Blend? blend, bool depth, GfxCull cull, float width, float x, float y, float z, bool damaged, bool wounded) {
    foreach (var t in tumiki)
      t.drawAt(model, tint, blend, depth, cull, width, x, y, z, 0, damaged, wounded);
  }

  public bool checkHit(Vector p, float x, float y) {
    foreach (var t in tumiki)
      if (t.checkHit(p, x, y))
	return true;
    return false;
  }
}
