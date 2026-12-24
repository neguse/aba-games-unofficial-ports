// Copyright 2004 Kenta Cho. All rights reserved.
using static GameMath;
using Lub;
class AttractManager {

  public required Pad pad;
  public required PrefManager prefManager;
  public required GameManager gameManager;
  public int cnt = 0;
  public bool btnPrsd = false;

  public void startTitle() {
    cnt = 0;
    btnPrsd = true;
  }

  public void moveTitle() {
    cnt++;
    if (cnt <= 16) {
      btnPrsd = true;
    } else {
      if ((pad.getButtonState() & Pad.PAD_BUTTON1) != 0) {
	if (!btnPrsd) {
	  gameManager.startInGameFirst();
	  return;
	}
      } else {
	btnPrsd = false;
      }
    }
  }

  public void drawTitle(List<float> model, List<float> tint, Blend? blend, bool depth, GfxCull cull, float width) {
    if (cnt % 64 < 32)
      LetterRender.drawString(model, tint, blend, depth, cull, width, "PUSH SHOT BUTTON TO START", 250, 390, 7, LetterDirection.TO_RIGHT, 3);
    int c = cnt % 1200;
    if (c < 300) {
      drawTitleBoard(model, tint, blend, depth, cull, width, 70, 50, 16);
    } else {
      drawTitleBoard(model, tint, blend, depth, cull, width, 30, 360, 8);
      int dr = (c - 300) / 30;
      if (dr > PrefManager.RANKING_NUM)
	dr = PrefManager.RANKING_NUM;
      for (int i = 0; i < dr; i++) {
	string rs = $"{i + 1}";
	float x = 100;
	float y = i * 30 + 32;
	switch (i) {
	case 0:
	  rs = $"{rs}ST";
	  break;
	case 1:
	  rs = $"{rs}ND";
	  break;
	case 2:
	  rs = $"{rs}RD";
	  break;
	case 9:
	  x -= 19;
      rs = $"{rs}TH";
      break;
	default:
	  rs = $"{rs}TH";
	  break;
	}
	LetterRender.drawString(model, tint, blend, depth, cull, width, rs, x, y, 9, LetterDirection.TO_RIGHT, 3);
	LetterRender.drawNum(model, tint, blend, depth, cull, width, prefManager.ranking[i].score, 400, y, 9,
			     LetterDirection.TO_RIGHT, 3);
	if (prefManager.ranking[i].stage >= StageManager.STAGE_NUM)
	  rs = "A";
	else
	  rs = $"{prefManager.ranking[i].stage + 1}";
	LetterRender.drawString(model, tint, blend, depth, cull, width, rs, 500, y, 9, LetterDirection.TO_RIGHT, 3);
      }
    }
  }

  public static List<List<int>> TITLE_PTN =
    [
     [-4,-1,-1,-1,-1,-1,-1,-1,-1,-0,-0,-0,-0,-0],
     [-0,-1,19,20,12, 8,10, 8,-1,-0,-0,-0,-0,-0],
     [-0,-1,-1,-1,-1,-1,-1,-1,-1,-2,-0,-0,-0,-0],
     [-0,-0,-4,-1,-1,-1,-1,-1,-1,-1,-1,-1,-1,-0],
     [-0,-0,-0,-1, 5, 8, 6, 7,19, 4,17,18,-1,-0],
     [-0,-0,-0,-1,-1,-1,-1,-1,-1,-1,-1,-1,-1,-2],
     ];
  public static List<List<int>> TITLE_CLR =
    [
     [0, 1, 2, 3, 4, 5, 1, 2, 3,-1,-1,-1,-1,-1],
     [-1, 2, 5, 1, 3, 0, 2, 3, 1,-1,-1,-1,-1,-1],
     [-1, 5, 2, 3, 0, 4, 1, 4, 5, 2,-1,-1,-1,-1],
     [-1,-1, 3, 5, 1, 2, 4, 1, 0, 3, 4, 1, 5,-1],
     [-1,-1,-1, 2, 4, 3, 1, 4, 5, 2, 0, 3, 2,-1],
     [-1,-1,-1, 1, 5, 0, 3, 1, 3, 4, 5, 2, 1, 3],
     ];

  public void drawTitleBoard(List<float> model, List<float> tint, Blend? blend, bool depth, GfxCull cull, float width, float x, float y, float s) {
    List<float> parent1 = model;
    model = Transform.Translate(model, x, y, 0);
    model = Transform.Scale(model, s, s, s);
    int tx = 0;
    int ty = 0;
    ty = 0;
    foreach (var tpl in TITLE_PTN) {
      tx = 0;
      foreach (var tp in tpl) {
	int c = TITLE_CLR[ty][tx];
	List<float> parent2 = model;
	model = Transform.Translate(model, tx * 2, ty * 2, 0);
	if (tp < 0) {
	  int ti = -tp - 1;
	  model = Transform.Scale(model, 0.75f, 0.75f, 0.75f);
	  {
      Mesh shape3 = Tumiki.meshes[ti + c * Tumiki.SHAPE_NUM];
      if (cull == GfxCull.None) {
        Gfx.Draw(Game.shader, shape3.count(), shape3.Bindings(model, tint, width),
            new DrawOptions { Depth = depth, DepthWrite = depth, Cull = cull, Blend = blend });
      } else foreach (var range in shape3.ranges) {
        Gfx.Draw(Game.shader, range.count, shape3.Bindings(model, tint, width, range.first / 3),
            new DrawOptions { Depth = depth, DepthWrite = depth,
            Cull = range.material == (int)GfxCull.None ? GfxCull.None : cull, Blend = blend });
      }
    }
	} else if (tp > 0) {
	  int li = tp + 10;
	  model = Transform.Scale(model, 0.9f, 0.9f, 0.9f);
	  {
      Mesh shape4 = LetterRender.meshes[li + c * LetterRender.LETTER_NUM];
      if (cull == GfxCull.None) {
        Gfx.Draw(Game.shader, shape4.count(), shape4.Bindings(model, tint, width),
            new DrawOptions { Depth = depth, DepthWrite = depth, Cull = cull, Blend = blend });
      } else foreach (var range in shape4.ranges) {
        Gfx.Draw(Game.shader, range.count, shape4.Bindings(model, tint, width, range.first / 3),
            new DrawOptions { Depth = depth, DepthWrite = depth,
            Cull = range.material == (int)GfxCull.None ? GfxCull.None : cull, Blend = blend });
      }
    }
	}
	model = parent2;
	tx++;
      }
      ty++;
    }
    model = parent1;
  }
}
