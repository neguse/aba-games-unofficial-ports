// Copyright 2003 Kenta Cho. All rights reserved.
using Lub;
class Particle: LuminousActor {
  public required string meshKey;
  public bool isExist = false;
  public static Particle Make() =>
      new Particle { meshKey = ActorMesh.nextKey() };

  public const float R = 1;
  public const float G = 1;
  public const float B = 0.5f;

  public static P47Rand rand = new P47Rand { };
  public Vector pos = new Vector { };
  public Vector ppos = new Vector { };
  public Vector vel = new Vector { };
  public float z = 0;
  public float mz = 0;
  public float pz = 0;
  public float lumAlp = 0;
  public int cnt = 0;

  public void init(ActorInitializer ini) {
  }

  public void set(Vector p, float d, float ofs, float speed) {
    if (ofs > 0) {
      pos.x = p.x + sin(d) * ofs;
      pos.y = p.y + cos(d) * ofs;
    } else {
      pos.x = p.x;
      pos.y = p.y;
    }
    z = 0;
    float sb = rand.nextFloat(0.5f) + 0.75f;
    vel.x = sin(d) * speed * sb;
    vel.y = cos(d) * speed * sb;
    mz = rand.nextSignedFloat(0.7f);
    cnt = 12 + rand.nextInt(48);
    lumAlp = 0.8f + rand.nextFloat(0.2f);
    isExist = true;
  }

  public void move() {
    cnt--;
    if (cnt < 0) {
      isExist = false;
      return;
    }
    ppos.x = pos.x; ppos.y = pos.y; pz = z;
    pos.add(vel);
    vel.mul(0.98f);
    z += mz;
    lumAlp *= 0.98f;
  }

  public void draw(List<float> model, List<float> color, Blend? blend, Mesh target = null) {
    Mesh mesh = target;
    mesh.Vertex(ppos.x, ppos.y, pz, color);
    mesh.Vertex(pos.x, pos.y, z, color);
  }

  public void drawLuminous(List<float> model, List<float> color, Blend? blend, Mesh target = null) {
    Mesh mesh = target;
    if (lumAlp < 0.2f) return;
    color = [R, G, B, lumAlp];
    mesh.Vertex(ppos.x, ppos.y, pz, color);
    mesh.Vertex(pos.x, pos.y, z, color);
  }
}

