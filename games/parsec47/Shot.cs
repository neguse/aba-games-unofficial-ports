// Copyright 2003 Kenta Cho. All rights reserved.
using Lub;
class Shot {
  public required string meshKey;
  public bool isExist = false;
  public static Shot Make() =>
      new Shot { meshKey = ActorMesh.nextKey() };

  public Vector pos = new Vector { };
  public const float SPEED = 1;

  public const float FIELD_SPACE = 1;
  // TODO(tcs): give field a value
  public Field field;
  public Vector vel = new Vector { };
  public float deg = 0;
  public int cnt = 0;
  public const int RETRO_CNT = 4;

  public void init(ActorInitializer ini) {
    ShotInitializer si = (ShotInitializer) ini;
    field = si.field;
  }

  public void set(Vector p, float d) {
    pos.x = p.x; pos.y = p.y;
    deg = d;
    vel.x = sin(deg) * SPEED;
    vel.y = cos(deg) * SPEED;
    cnt = 0;
    isExist = true;
  }

  public void move() {
    pos.x += vel.x;
    pos.y += vel.y;
    if (field.checkHit_2(pos, FIELD_SPACE))
      isExist = false;
    cnt++;
  }

  public void draw(List<float> model, List<float> color, Blend? blend, Mesh target = null) {
    var mesh = new Mesh { key = $"Shot-draw-{meshKey}" };
    float r=0;
    if (cnt > RETRO_CNT)
      r = 1;
    else
      r = GameMath.integer(cnt / RETRO_CNT);
    P47Screen.setRetroParam(r, 0.2f);
    P47Screen.appendBoxRetro(mesh, pos.x, pos.y, 0.2f, 1, deg);

    if (mesh.count() > 0) Gfx.Draw(Game.shader, mesh.count(), mesh.Bindings(model, color, 1),
        new DrawOptions { Depth = false, Cull = GfxCull.None, Blend = blend });
  }
}

