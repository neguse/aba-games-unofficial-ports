// Copyright 2004 Kenta Cho. All rights reserved.

class EnemySpec
{
    public required List<EnemyPartSpec> parts;
    public required List<AttackForm> attackForm;
    public required float sizeXm;
    public required float sizeXp;
    public required float sizeYm;
    public required float sizeYp;
    public static EnemySpec Make(List<EnemyPartSpec> parts, List<AttackForm> forms)
    {
        var itsSizeYm = float.MaxValue;
        var itsSizeXm = itsSizeYm;
        var itsSizeYp = 1.17549435e-38f;
        var itsSizeXp = itsSizeYp;
        foreach (var p in parts)
        {
            .sizeXm = Math.Min(itsSizeXm, p.ofs.x + p.tumikiSet.sizeXm);
            .sizeXp = Math.Max(itsSizeXp, p.ofs.x + p.tumikiSet.sizeXp);
            .sizeYm = Math.Min(itsSizeYm, p.ofs.y + p.tumikiSet.sizeYm);
            .sizeYp = Math.Max(itsSizeYp, p.ofs.y + p.tumikiSet.sizeYp);
        }
        return new EnemySpec
        {
            parts = parts,
            attackForm = forms,
            sizeYm = itsSizeYm,
            sizeXm = itsSizeXm,
            sizeYp = itsSizeYp,
            sizeXp = itsSizeXp,
        };
    }
}

class EnemyPartSpec
{
    public required TumikiSet tumikiSet;
    public required Vector ofs;
    public required float shield;
    public required float damageToMainBody;
    public required int destroyedFormIdx;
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

interface EnemyMovePattern { }
class BulletMLMovePattern : EnemyMovePattern { public required float deg; public required int parser; public required float speed; }
class MoveRoute { public required int index; public required float speed; public required List<Vector> point; }
class PointsMovePattern : EnemyMovePattern
{
    public float deg = 0;
    public const int BASIC_PATTERN_IDX = -1;
    public int withdrawCnt = 0;
    // TODO(tcs): give routes a value
    public List<MoveRoute> routes;
    public MoveRoute route(int index)
    {
        foreach (var r in routes) if (r.index == index) return r;
        return null;
    }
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
    static class AppearancePos { public const int FRONT = 0;
    public const int TOP = 1; }
