// Copyright 2004 Kenta Cho. All rights reserved.
using static GameMath;
using Lub;
class TumikiSet {
  public required List<Tumiki> tumiki;
  public required int score;
  public required int fireScore;
  public required int fireScoreInterval;
  public required float sizeXm;
  public required float sizeXp;
  public required float sizeYm;
  public required float sizeYp;
  public required float size;
  public static TumikiSet Make(int score, int fireScore, int fireScoreInterval, List<Tumiki> tumiki)
  {
      var itsSizeYm = float.MaxValue;
      var itsSizeXm = itsSizeYm;
      var itsSizeYp = 1.17549435e-38f;
      var itsSizeXp = itsSizeYp;
      foreach (var t in tumiki) {
      .sizeXm = Math.Min(itsSizeXm, t.ofs.x - t.size.x); .sizeXp = Math.Max(itsSizeXp, t.ofs.x + t.size.x);
      .sizeYm = Math.Min(itsSizeYm, t.ofs.y - t.size.y); .sizeYp = Math.Max(itsSizeYp, t.ofs.y + t.size.y);
    }
      return new TumikiSet
      {
          score = score,
          fireScore = fireScore,
          fireScoreInterval = fireScoreInterval,
          tumiki = tumiki,
          sizeYm = itsSizeYm,
          sizeXm = itsSizeXm,
          sizeYp = itsSizeYp,
          sizeXp = itsSizeXp,
          size = -itsSizeXm + itsSizeXp - itsSizeYm + itsSizeYp,
      };
  }
  public static TumikiSet getInstance(string name) { return GameData.Find_tumiki(name); }
public int addTopBullets(int barragePtnIdx, BulletActorPool bullets, List<EnemyTopBullet> etb,
			   BulletTarget target, int type) {
    int etbIdx = 0;
    foreach (var t in tumiki) {
      BulletActor ba = t.addTopBullet(barragePtnIdx, bullets, target, type);
      if (ba != null) {
	etb[etbIdx].actor = ba;
	etb[etbIdx].tumiki = t;
	etb[etbIdx].deactivated = false;
	etbIdx++;
      }
    }
    return etbIdx;
  }

  public void breakIntoFragmentsAt(ActorPool fragments, float x, float y, float d) {
    foreach (var t in tumiki) {
      float ox = t.ofs.x * cos(d) - t.ofs.y * sin(d);
      float oy = t.ofs.x * sin(d) + t.ofs.y * cos(d);
      Fragment fr = (Fragment) fragments.getInstanceForced();
      fr.set(t.shape, t.color, x + ox, y + oy, t.size);
    }
  }

  public void breakIntoFragments(ActorPool fragments, Vector pos, float d) {
    breakIntoFragmentsAt(fragments, pos.x, pos.y, d);
  }

  public void drawRotated(List<float> model, List<float> tint, Blend? blend, bool depth, GfxCull cull, float width, Vector pos, float z, float deg) {
    foreach (var t in tumiki)
      t.drawRotated(model, tint, blend, depth, cull, width, pos, z, 0, deg);
  }

  public void drawShadeRotated(List<float> model, List<float> tint, Blend? blend, bool depth, GfxCull cull, float width, Vector pos, float z, int shade, float deg) {
    foreach (var t in tumiki)
      t.drawRotated(model, tint, blend, depth, cull, width, pos, z, shade, deg);
  }

  public void drawShadeScaled(List<float> model, List<float> tint, Blend? blend, bool depth, GfxCull cull, float width, Vector pos, float z, int shade, float deg, float size) {
    foreach (var t in tumiki)
      t.drawScaled(model, tint, blend, depth, cull, width, pos, z, shade, deg, size);
  }

  public void draw(List<float> model, List<float> tint, Blend? blend, bool depth, GfxCull cull, float width, Vector pos, float z) {
    foreach (var t in tumiki)
      t.draw(model, tint, blend, depth, cull, width, pos, z, 0);
  }

  public void drawShade(List<float> model, List<float> tint, Blend? blend, bool depth, GfxCull cull, float width, Vector pos, float z, int shade) {
    foreach (var t in tumiki)
      t.draw(model, tint, blend, depth, cull, width, pos, z, shade);
  }

  public void drawAt(List<float> model, List<float> tint, Blend? blend, bool depth, GfxCull cull, float width, float x, float y, float z, bool damaged, bool wounded) {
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
