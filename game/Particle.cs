// Copyright 2004 Kenta Cho. All rights reserved.
using Lub;
class Particle {
  public bool isExist = false;

  public static Rand rand = new Rand { };
  public Vector pos = new Vector { };
  public Vector vel = new Vector { };
  public float alpha = 0;
  public float size = 0;
  public int type = 0;
  public int cnt = 0;

  public void set(Vector p, float deg, float od, float speed, float s, int t) {
    pos.x = p.x;
    pos.y = p.y;
    float sb = rand.nextFloat(0.5f) + 0.75f;
    float d = deg + rand.nextSignedFloat(od);
    vel.x = -Math.Sin(d) * speed * sb;
    vel.y = -Math.Cos(d) * speed * sb;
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
    default:
        break;
    }
  }

  // mesh に四角を 1 つ足す。
  public void draw(Mesh mesh) {
    List<float> tint = [1, 1, 1, alpha];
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
    default:
        break;
    }
    mesh.Vertex(pos.x - size, pos.y - size, 0, tint);
    mesh.Vertex(pos.x + size, pos.y - size, 0, tint);
    mesh.Vertex(pos.x + size, pos.y + size, 0, tint);
    mesh.Vertex(pos.x - size, pos.y + size, 0, tint);
  }
}

class ParticlePool {
  public ActorPool<Particle> pool = new ActorPool<Particle> { };

  public void init(int n) { pool.fill(n, () => new Particle { }); }
  public Particle getInstanceForced() { return pool.getInstanceForced(); }
  public void move() { foreach (var a in pool.actor) if (a.isExist) a.move(); }
  public void draw(Mesh mesh) { foreach (var a in pool.actor) if (a.isExist) a.draw(mesh); }
  public void clear() { foreach (var a in pool.actor) a.isExist = false; }

  public void add(int n, Vector pos, float deg, float degWdt, float speed, float size, int type) {
    for (int i = 0; i < n; i++) {
      var p = getInstanceForced();
      p.set(pos, deg, degWdt, speed, size, type);
    }
  }
}

static class ParticleType
{
    public const int SMOKE = 0;
    public const int SPARK = 1;
}
