// Copyright 2004 Kenta Cho. All rights reserved.
using Lub;
class DamageGauge {

  public int cnt = 0;
  public List<DamageGaugeItem> item = [new DamageGaugeItem { }, new DamageGaugeItem { }, new DamageGaugeItem { }];

  public void init() {
    cnt = 0;
    foreach (var dgi in item)
      dgi.part = null;
  }

  public void add(EnemyPart ep) {
    int mc = int.MaxValue;
    var si = item[0];
    foreach (var dgi in item) {
      if (dgi.part != null) {
	if (dgi.part == ep) {
	  dgi.cnt = cnt;
	  return;
	}
	if (mc > dgi.cnt) {
	  si = dgi;
	  mc = dgi.cnt;
	}
      } else if (mc >= 0) {
	si = dgi;
	mc = int.MinValue;
      }
    }
    si.part = ep;
    si.cnt = cnt;
  }

  public void move() {
    foreach (var dgi in item) {
      if (dgi.part is { } part && part.shield <= 0)
	dgi.part = null;
    }
    cnt++;
  }

  public void draw(List<float> model, List<float>? tint, Blend? blend, bool depth, GfxCull cull, float width) {
    float x = 18;
    float y = -13;
    foreach (var dgi in item) {
      if (dgi.part is { } part) {
	TumikiSet ts = part.spec.tumikiSet;
	float s = 1 / ts.size * 3;
	float sx = x / s;
	float sy = y / s;
	List<float> parent1 = model;
	model = Transform.Scale(model, s, s, s);
	ts.drawAt(model, tint, blend, depth, cull, width, sx, sy, 0.9f, false, false);
	model = parent1;
	float sl = part.shield;
	int i = 0;
	while (sl > 0)
	{
	  float sx2 = 11;
	  float slb = sl;
	  if (slb > 100)
	    slb = 100;
	  float sx1 = sx2 - slb / 10;
	  List<float> parent2 = model;
	  model = Transform.Translate(model, sx1 + sx2 / 2, y - 0.4f, 1 + i * 0.1f);
	  model = Transform.Scale(model, sx2 - sx1, 0.4f, 1);
	  {
      Mesh shape3 = Tumiki.meshes[((3 + i) % Tumiki.COLOR_NUM) * Tumiki.SHAPE_NUM +
		     3 * Tumiki.COLOR_NUM * Tumiki.SHAPE_NUM];
      if (cull == GfxCull.None) {
        Gfx.Draw(Game.shader, shape3.count(), shape3.Bindings(model, tint, width),
            new DrawOptions { Depth = depth, DepthWrite = depth, Cull = cull, Blend = blend });
      } else foreach (var range in shape3.ranges) {
        Gfx.Draw(Game.shader, range.count, shape3.Bindings(model, tint, width, range.first / 3),
            new DrawOptions { Depth = depth, DepthWrite = depth,
            Cull = range.cull == GfxCull.None ? GfxCull.None : cull, Blend = blend });
      }
    }
	  model = parent2;
	    i++;
	    sl -= 100;
	}
      }
      y += 1.8f;
    }
  }

}

class DamageGaugeItem {

  public EnemyPart? part = null;
  public int cnt = 0;
  public int disapCnt = 0;
}
