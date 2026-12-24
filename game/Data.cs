// Copyright 2004 Kenta Cho. All rights reserved.

class EnemySpec
{
    public List<EnemyPartSpec> parts = [];
    public List<AttackForm> attackForm = [];
    public float sizeXm = 0;
    public float sizeXp = 0;
    public float sizeYm = 0;
    public float sizeYp = 0;
    public static EnemySpec Make(List<EnemyPartSpec> parts, List<AttackForm> forms)
    {
        float xm = float.MaxValue;
        float xp = 1.17549435e-38f;
        float ym = float.MaxValue;
        float yp = 1.17549435e-38f;
        foreach (var p in parts)
        {
            xm = Math.Min(xm, p.ofs.x + p.tumikiSet.sizeXm);
            xp = Math.Max(xp, p.ofs.x + p.tumikiSet.sizeXp);
            ym = Math.Min(ym, p.ofs.y + p.tumikiSet.sizeYm);
            yp = Math.Max(yp, p.ofs.y + p.tumikiSet.sizeYp);
        }
        return new EnemySpec { parts = parts, attackForm = forms, sizeXm = xm, sizeXp = xp, sizeYm = ym, sizeYp = yp };
    }
}

class EnemyPartSpec
{
    public TumikiSet tumikiSet = new TumikiSet { };
    public Vector ofs = new Vector { };
    public float shield = 0;
    public float damageToMainBody = 0;
    public int destroyedFormIdx = 0;
}

class AttackForm
{
    public required float shield;
    public required int barragePtnStartIdx;
    public required List<int> attackPeriod;
    public required List<int> breakPeriod;
}

class StagePattern
{
    public required int randSeed;
    public required int warningCnt;
    public required List<EnemyAppearancePattern> pattern;
}

class EnemyAppearancePattern
{
    public required int startTime;
    public required int duration;
    public required int interval;
    public required int posType;
    public required float pos;
    public required float width;
    public required bool waitTillEnemiesDestroyed;
    public required EnemySpec spec;
    public required EnemyMovePattern move;
}

union EnemyMovePattern(BulletMLMovePattern, PointsMovePattern);
class BulletMLMovePattern { public required float deg; public required int parser; public required float speed; }
class MoveRoute { public required int index; public required float speed; public required List<Vector> point; }
class PointsMovePattern
{
    public float deg = 0;
    public const int BASIC_PATTERN_IDX = -1;
    public int withdrawCnt = 0;
    public List<MoveRoute> routes = [];
    public MoveRoute? route(int index)
    {
        foreach (var r in routes) if (r.index == index) return r;
        return null;
    }
    public MoveRoute basicRoute() => route(BASIC_PATTERN_IDX) ?? throw new Exception("the enemy has no basic route");
}

class FieldPattern
{
    public required int randSeed;
    public required float scrollSpeed;
    public required float br;
    public required float bg;
    public required float bb;
    public required float gr;
    public required float gg;
    public required float gb;
    public required float mtr;
    public required float mtg;
    public required float mtb;
    public float mrr() { return (br * 2 + gr) / 3; }
    public float mrg() { return (bg * 2 + gg) / 3; }
    public float mrb() { return (bb * 2 + gb) / 3; }
    public required List<FieldLinePattern> line;
}
class FieldLinePattern
{
    public required List<TumikiSet> tumikiSet;
    public required List<int> interval;
    public required float z;
    public int cnt = 0;
    public required bool onGround;
}

static class AppearancePos
{
    public const int FRONT = 0;
    public const int TOP = 1;
}
