// Copyright 2003 Kenta Cho. All rights reserved.
using Lub;
class Title {
  public Mesh logo = new Mesh { key = "title-logo" };

  public List<List<int>> slotNum = [[0,0,0,0,0], [0,0,0,0,0]];
  public List<List<int>> startReachedParsec = [[0,0,0,0], [0,0,0,0]];
  public int curX = 0;
  public int curY = 0;
  public int mode = 0;
  public const int BOX_COUNT = 16;
  public int boxCnt = 0;

  public void init() {
    var gameManager = Game.manager;
    var prefManager = Game.manager.prefManager;
    gameManager.difficulty = prefManager.selectedDifficulty;
    gameManager.parsecSlot = prefManager.selectedParsecSlot;
    gameManager.mode = prefManager.selectedMode;
  }

  public void start() {
    var gameManager = Game.manager;
    var prefManager = Game.manager.prefManager;
    var field = Game.manager.field;
    for (int index0 = 0; index0 < P47PrefManager.MODE_NUM; index0++) {
      for (int index1 = 0; index1 < P47PrefManager.DIFFICULTY_NUM; index1++) {
	slotNum[index0][index1] = GameMath.integer((prefManager.reachedParsec[index0][index1] - 1) / 10) + 1;
	startReachedParsec[index0][index1] = slotNum[index0][index1] * 10 + 1;
	if (slotNum[index0][index1] > 10)
	  slotNum[index0][index1] = 10;
      }
      slotNum[index0][P47PrefManager.DIFFICULTY_NUM] = 1;
    }
    curX = gameManager.parsecSlot;
    curY = gameManager.difficulty;
    mode = gameManager.mode;
    boxCnt = BOX_COUNT;
    field.setColor(mode);
  }

  public int getStartParsec(int dif, int psl) {
    var prefManager = Game.manager.prefManager;
    if (psl < P47PrefManager.REACHED_PARSEC_SLOT_NUM - 1) {
      return psl * 10 + 1;
    } else {
      int rp = prefManager.reachedParsec[mode][dif];
      rp--;
      rp = GameMath.integer(rp / 10);
      rp *= 10;
      rp++;
      return rp;
    }
  }

  public bool padPrsd = true;

  public void move() {
    var pad = Game.manager.pad;
    var gameManager = Game.manager;
    int ps = pad.getPadState();
    if (!padPrsd) {
      if ((ps & Pad.PAD_DOWN) != 0) {
	curY++;
	if (curY >= slotNum[mode].Count)
	  curY = 0;
	if (curX >= slotNum[mode][curY])
	  curX = slotNum[mode][curY] - 1;
      } else if ((ps & Pad.PAD_UP) != 0) {
	curY--;
	if (curY < 0)
	  curY = slotNum[mode].Count - 1;
	if (curX >= slotNum[mode][curY])
	  curX = slotNum[mode][curY] - 1;
      } else if ((ps & Pad.PAD_RIGHT) != 0) {
	curX++;
	if (curX >= slotNum[mode][curY])
	  curX = 0;
      } else if ((ps & Pad.PAD_LEFT) != 0) {
	curX--;
	if (curX < 0)
	  curX = slotNum[mode][curY] - 1;
      }
      if (ps != 0) {
	boxCnt = BOX_COUNT;
	padPrsd = true;
	gameManager.startStage(curY, curX, getStartParsec(curY, curX), mode);
      }
    } else {
      if (ps == 0)
	padPrsd = false;
    }
    if (boxCnt >= 0)
      boxCnt--;
  }

  public void setStatus() {
    var gameManager = Game.manager;
    var prefManager = Game.manager.prefManager;
    gameManager.difficulty = curY;
    gameManager.parsecSlot = curX;
    gameManager.mode = mode;
    if (curY < P47PrefManager.DIFFICULTY_NUM) {
      prefManager.selectedDifficulty = curY;
      prefManager.selectedParsecSlot = curX;
      prefManager.selectedMode = mode;
    }
  }

  public void changeMode() {
    var gameManager = Game.manager;
    var field = Game.manager.field;
    mode++;
    if (mode >= P47PrefManager.MODE_NUM)
      mode = 0;
    if (curX >= slotNum[mode][curY])
      curX = slotNum[mode][curY] - 1;
    field.setColor(mode);
    gameManager.startStage(curY, curX, getStartParsec(curY, curX), mode);
  }

  public void drawBox(List<float> model, List<float>? color, Blend? blend, int x, int y, int w, int h) {
    var mesh = new Mesh { key = $"Title-drawBox-{x}-{y}" };
    color = [1, 1, 1, 1];
    P47Screen.appendBoxLine(mesh, color, x, y, w, h);
    color = [1, 1, 1, 0.5f];
    P47Screen.appendBoxSolid(mesh, color, x, y, w, h);

    if (mesh.count() > 0) Gfx.Draw(Game.shader, mesh.count(), mesh.Bindings(model, color, 1),
        new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = blend });
  }

  public void drawBoxLight(List<float> model, List<float>? color, Blend? blend, int x, int y, int w, int h) {
    var mesh = new Mesh { key = $"Title-drawBoxLight-{x}-{y}" };
    color = [1, 1, 1, 0.7f];
    P47Screen.appendBoxLine(mesh, color, x, y, w, h);
    color = [1, 1, 1, 0.3f];
    P47Screen.appendBoxSolid(mesh, color, x, y, w, h);

    if (mesh.count() > 0) Gfx.Draw(Game.shader, mesh.count(), mesh.Bindings(model, color, 1),
        new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = blend });
  }

  public const int BOX_SMALL_SIZE = 24;
  public static List<string> DIFFICULTY_SHORT_STR = ["P", "N", "H", "E", "Q"];
  public static List<string> DIFFICULTY_STR = ["PRACTICE", "NORMAL", "HARD", "EXTREME", "QUIT"];
  public static List<string> MODE_STR = ["ROLL", "LOCK"];

  public void drawTitleBoard(List<float> model, Blend? blend) {
    if (logo.count() == 0) {
      logo.Vertex(180, 20, 0, [0, 0, 0, 1]);
      logo.Vertex(308, 20, 0, [1, 0, 0, 1]);
      logo.Vertex(308, 148, 0, [1, 1, 0, 1]);
      logo.Vertex(180, 148, 0, [0, 1, 0, 1]);
      logo.Quads(0, 4);
    }
    Gfx.Draw(Game.shader, logo.count(), logo.Bindings(model, [1, 1, 1, 1], 1, 0, TitleImage.title),
        new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = blend });
  }

  public void draw(List<float> model, List<float>? color, Blend? blend) {
    var prefManager = Game.manager.prefManager;
    int sx = 0;
    int sy = 0;
    LetterRender.drawString(model, color, blend, DIFFICULTY_STR[curY], 470 - DIFFICULTY_STR[curY].ByteCount() * 14, 150,
       10, LetterRender.TO_RIGHT);
    LetterRender.drawString(model, color, blend, MODE_STR[mode], 470 - MODE_STR[mode].ByteCount() * 14, 450,
       10, LetterRender.TO_RIGHT);
    if (curX > 0) {
      LetterRender.drawString(model, color, blend, "START AT PARSEC", 290, 180, 6, LetterRender.TO_RIGHT);
      LetterRender.drawNum(model, color, blend, getStartParsec(curY, curX), 470, 180, 6, LetterRender.TO_RIGHT);
    }
    if (curY < P47PrefManager.DIFFICULTY_NUM)
      LetterRender.drawNum(model, color, blend, prefManager.hiScore[mode][curY][curX], 470, 210, 10, LetterRender.TO_RIGHT);
    sy = 260;
    for (int index2 = 0; index2 < P47PrefManager.DIFFICULTY_NUM + 1; index2++) {
      sx = 180;
      for (int index3 = 0; index3 < slotNum[mode][index2]; index3++) {
	if (index3 == curX && index2 == curY) {
	  int bs = GameMath.integer((BOX_COUNT - boxCnt) / 2);
	  drawBox(model, color, blend, sx - bs, sy - bs, BOX_SMALL_SIZE + bs * 2, BOX_SMALL_SIZE + bs * 2);
	  if (index3 == 0) {
	    LetterRender.drawString(model, color, blend, DIFFICULTY_SHORT_STR[index2], sx + 13, sy + 13, 12, LetterRender.TO_RIGHT);
	  } else {
	    LetterRender.drawString(model, color, blend, DIFFICULTY_SHORT_STR[index2], sx + 4, sy + 13, 12, LetterRender.TO_RIGHT);
	    if (index3 >= P47PrefManager.REACHED_PARSEC_SLOT_NUM - 1) {
	      LetterRender.drawString(model, color, blend, "X", sx + 21, sy + 14, 12, LetterRender.TO_RIGHT);
	    } else {
	      LetterRender.drawNum(model, color, blend, index3, sx + 22, sy + 13, 12, LetterRender.TO_RIGHT);
	    }
	  }
	} else {
	  drawBoxLight(model, color, blend, sx, sy, BOX_SMALL_SIZE, BOX_SMALL_SIZE);
	}
	sx += 28;
      }
      sy += 32;
      if (index2 == P47PrefManager.DIFFICULTY_NUM - 1)
	sy += 15;
    }
    drawTitleBoard(model, blend);
  }
}
