// Copyright 2003 Kenta Cho. All rights reserved.
using Lub;
class Bonus {
  public required string meshKey;
  public bool isExist = false;

  public static float rate = 0;
  public static int bonusScore = 0;

  public const float BASE_SPEED = 0.1f;
  public static float speed = 0;
  public const float INHALE_WIDTH = 3;
  public const float ACQUIRE_WIDTH = 1;
  public const int RETRO_CNT = 20;
  public const float BOX_SIZE = 0.4f;
  public static P47Rand rand = new P47Rand { };
  public Vector pos = new Vector { };
  public Vector vel = new Vector { };
  public int cnt = 0;
  public bool isDown = false;
  public bool isInhaled = false;
  public int inhaleCnt = 0;

  public static void resetBonusScore() {
    bonusScore = 10;
  }

  public static void setSpeedRate(float r) {
    rate = r;
    speed = BASE_SPEED * rate;
  }

  public void set(Vector p, Vector? ofs) {
    pos.x = p.x;
    pos.y = p.y;
    if (ofs is { } o) {
      pos.x += o.x;
      pos.y += o.y;
    }
    vel.x = rand.nextSignedFloat(0.07f);
    vel.y = rand.nextSignedFloat(0.07f);
    cnt = 0;
    inhaleCnt = 0;
    isDown = true;
    isInhaled = false;
    isExist = true;
  }

  public void missBonus() {
    resetBonusScore();
  }

  public void getBonus() {
    var manager = Game.manager;
    SoundManager.playSe(SoundManager.GET_BONUS);
    manager.addScore(bonusScore);
    if (bonusScore < 1000)
      bonusScore += 10;
  }

  public void move() {
    var ship = Game.manager.ship;
    var field = Game.manager.field;
    float fieldLimitX = field.size.x / 6 * 5;
    float fieldLimitY = field.size.y / 10 * 9;
    pos.x += vel.x;
    pos.y += vel.y;
    vel.x -= vel.x / 50;
    if (pos.x > fieldLimitX) {
      pos.x = fieldLimitX;
      if (vel.x > 0)
	vel.x = -vel.x;
    } else if (pos.x < -fieldLimitX) {
      pos.x = -fieldLimitX;
      if (vel.x < 0)
	vel.x = -vel.x;
    }
    if (isDown) {
      vel.y += (-speed - vel.y) / 50;
      if (pos.y < -fieldLimitY) {
	isDown = false;
	pos.y = -fieldLimitY;
	vel.y = speed;
      }
    } else {
      vel.y += (speed - vel.y) / 50;
      if (pos.y > fieldLimitY) {
	missBonus();
	isExist = false;
	return;
      }
    }
    cnt++;
    if (cnt < RETRO_CNT)
      return;
    float d = pos.dist(ship.pos);
    if (d < ACQUIRE_WIDTH * (1 + (float) inhaleCnt * 0.2f) && ship.cnt >= -Ship.INVINCIBLE_CNT) {
      getBonus();
      isExist = false;
      return;
    }
    if (isInhaled) {
      inhaleCnt++;
      float ip = (INHALE_WIDTH - d) / 48;
      if (ip < 0.025f)
	ip = 0.025f;
      vel.x += (ship.pos.x - pos.x) * ip;
      vel.y += (ship.pos.y - pos.y) * ip;
      if (ship.cnt < -Ship.INVINCIBLE_CNT) {
	isInhaled = false;
	inhaleCnt = 0;
      }
    } else {
      if (d < INHALE_WIDTH && ship.cnt >= -Ship.INVINCIBLE_CNT)
	isInhaled = true;
    }
  }

  public void draw(List<float> model, List<float>? color, Blend? blend) {
    var mesh = new Mesh { key = $"Bonus-draw-{meshKey}" };
    float retro = 0;
    if (cnt < RETRO_CNT)
      retro = 1 - (float) cnt / RETRO_CNT;
    else
      retro = 0;
    float d = cnt * 0.1f;
    float ox = Math.Sin(d) * 0.3f;
    float oy = Math.Cos(d) * 0.3f;
    if (retro > 0) {
      P47Screen.setRetroParam(retro, 0.2f);
      P47Screen.appendBoxRetro(mesh, pos.x - ox, pos.y - oy, BOX_SIZE / 2, BOX_SIZE / 2, 0);
      P47Screen.appendBoxRetro(mesh, pos.x + ox, pos.y + oy, BOX_SIZE / 2, BOX_SIZE / 2, 0);
      P47Screen.appendBoxRetro(mesh, pos.x - oy, pos.y + ox, BOX_SIZE / 2, BOX_SIZE / 2, 0);
      P47Screen.appendBoxRetro(mesh, pos.x + oy, pos.y - ox, BOX_SIZE / 2, BOX_SIZE / 2, 0);
    } else {
      if (isInhaled)
	color = [0.8f, 0.6f, 0.4f, 0.7f];
      else if (isDown)
	color = [0.4f, 0.9f, 0.6f, 0.7f];
      else
	color = [0.8f, 0.9f, 0.5f, 0.7f];
      P47Screen.appendBoxLine(mesh, color, pos.x - ox - BOX_SIZE / 2, pos.y - oy - BOX_SIZE / 2,
			    BOX_SIZE, BOX_SIZE);
      P47Screen.appendBoxLine(mesh, color, pos.x + ox - BOX_SIZE / 2, pos.y + oy - BOX_SIZE / 2,
			    BOX_SIZE, BOX_SIZE);
      P47Screen.appendBoxLine(mesh, color, pos.x - oy - BOX_SIZE / 2, pos.y + ox - BOX_SIZE / 2,
			    BOX_SIZE, BOX_SIZE);
      P47Screen.appendBoxLine(mesh, color, pos.x + oy - BOX_SIZE / 2, pos.y - ox - BOX_SIZE / 2,
			    BOX_SIZE, BOX_SIZE);
    }

    if (mesh.count() > 0) Gfx.Draw(Game.shader, mesh.count(), mesh.Bindings(model, color, 1),
        new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = blend });
  }
}

class BonusPool {
  public ActorPool<Bonus> pool = new ActorPool<Bonus> { };

  public void init(int n) { pool.fill(n, () => new Bonus { meshKey = ActorMesh.nextKey() }); }
  public Bonus? getInstance() { return pool.getInstance(a => a.isExist) is { } i ? pool.actor[i] : null; }
  public void move() { foreach (var a in pool.actor) if (a.isExist) a.move(); }
  public void draw(List<float> model, List<float>? color, Blend? blend) { foreach (var a in pool.actor) if (a.isExist) a.draw(model, color, blend); }
  public void clear() { foreach (var a in pool.actor) a.isExist = false; }
}
