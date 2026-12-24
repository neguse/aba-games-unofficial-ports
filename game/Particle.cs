// Copyright 2004 Kenta Cho. All rights reserved.
using static GameMath;
using Lub;
class Particle: Actor {
  public bool isExist = false;
  public bool getExist() { return isExist; }
  public void setExist(bool value) { isExist = value; }

  // TODO(tcs): a field cannot start with a call: set it in Init(), or let Rand be made with new
  public static Rand rand = Rand.Make();
  // TODO(tcs): give pos a value
  public Vector pos;
  // TODO(tcs): give vel a value
  public Vector vel;
  public float alpha = 0;
  public float size = 0;
  public int type = 0;
  public int cnt = 0;



  public Actor newActor() {
    return new Particle { };
  }

  public void init(ActorInitializer ini) {
    pos = new Vector { };
    vel = new Vector { };
  }

  public void set(Vector p, float deg, float od, float speed, float s, int t) {
    pos.x = p.x;
    pos.y = p.y;
    float sb = rand.nextFloat(0.5f) + 0.75f;
    float d = deg + rand.nextSignedFloat(od);
    vel.x = -sin(d) * speed * sb;
    vel.y = -cos(d) * speed * sb;
    cnt = 16 + rand.nextInt(16);
    alpha = 0.8f + rand.nextFloat(0.2f);
    sb = rand.nextFloat(0.5f) + 0.75f;
    size = s * sb;
    type = t;
    isExist = true;
  }

  public void move() {
    cnt--;
    if (cnt < 0) {
      isExist = false;
      return;
    }
    pos.add(vel);
    vel.mul(0.9f);
    alpha *= 0.9f;
    switch (type) {
    case ParticleType.SMOKE:
      size *= 1.025f;
      break;
    case ParticleType.SPARK:
      size *= 1.01f;
      break;
    }
  }

  public void draw(List<float> model, List<float> tint, Blend? blend, Mesh target = null) {
    Mesh mesh = target;
    switch (type) {
    case ParticleType.SMOKE:
      tint = [0.8f, 0.8f, 0.8f, alpha];
      break;
    case ParticleType.SPARK:
      if ((cnt & 1) == 0)
	tint = [1, 0.4f, 0.2f, alpha];
      else
	tint = [1, 1, 0.1f, alpha];
      break;
    }
    mesh.Vertex(pos.x - size, pos.y - size, 0, tint);
    mesh.Vertex(pos.x + size, pos.y - size, 0, tint);
    mesh.Vertex(pos.x + size, pos.y + size, 0, tint);
    mesh.Vertex(pos.x - size, pos.y + size, 0, tint);
  }
}

class ParticleInitializer: ActorInitializer {
}

class ParticlePool {
  public required ActorPool Pool;
  public required List<Actor> actor;

  public static ParticlePool Make(int n, ActorInitializer ini)
  {
      var pool = ActorPool.Make(n, new Particle { }, ini);
      return new ParticlePool { Pool = pool, actor = pool.actor };
  }
  public Actor getInstanceForced() { return Pool.getInstanceForced(); }
  public void move() { Pool.move(); }
  public void draw(List<float> model, List<float> color, Blend? blend, Mesh target = null) { Pool.draw(model, color, blend, target); }
  public void clear() { Pool.clear(); }

  public void add(int n, Vector pos, float deg, float degWdt, float speed, float size, int type) {
    for (int i = 0; i < n; i++) {
      Particle p = (Particle) getInstanceForced();
      p.set(pos, deg, degWdt, speed, size, type);
    }
  }
}

  static class ParticleType { public const int SMOKE = 0; public const int SPARK = 1; }
