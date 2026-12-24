// Copyright 2002-2003 Kenta Cho. All rights reserved.

class Vector {
public int x = 0;
public int y = 0;
}
class Ship {
public Vector pos = new Vector { };
public Vector bombPos = new Vector { };
public int cnt = 0;
public int laserCnt = 0;
public int speed = 0;
public int invCnt = 0;
public int bombCnt = 0;
public int bombWdt = 0;
public int grzCnt = 0;
public int grzInvCnt = 0;
public int rollingCnt = 0;
public int grzWdt = 0;
public int grzf = 0;
public float d = 0;
public int color = 0;
public int colorChgCnt = 0;
public int fldWdt = 0;
public int absEng = 0;
public int rfCnt = 0;
public int rfMtr = 0;
public int rfMtrDec = 0;
public int rfWdt = 0;
public int reflects = 0;
}
class Laser {
public int y = 0;
public int color = 0;
public int cnt = 0;
}
class Shot {
public float x = 0;
public float y = 0;
public float mx = 0;
public float my = 0;
public float d = 0;
public int cnt = 0;
public int color = 0;
public float width = 0;
public float height = 0;
}
class Frag {
public float x = 0;
public float y = 0;
public float z = 0;
public float mx = 0;
public float my = 0;
public float mz = 0;
public float width = 0;
public float height = 0;
public int d1 = 0;
public int d2 = 0;
public int md1 = 0;
public int md2 = 0;
public List<int> r = Lists.Repeat(0, RrConstants.FRAG_COLOR_NUM);
public List<int> g = Lists.Repeat(0, RrConstants.FRAG_COLOR_NUM);
public List<int> b = Lists.Repeat(0, RrConstants.FRAG_COLOR_NUM);
public int cnt = 0;
}
class Plane {
public float x = 0;
public float y = 0;
public float z = 0;
public float ox = 0;
public float oy = 0;
public float mx = 0;
public float my = 0;
public int d1 = 0;
public float width = 0;
public float height = 0;
public int xn = 0;
public int yn = 0;
public int r = 0;
public int g = 0;
public int b = 0;
public int a = 0;
}
class HiScore {
public List<List<int>> score = [];
public List<List<int>> cleard = [];
public int stage = 0;
public int mode = 0;
public static HiScore Make() {
    return new HiScore {
        score = RrArrays.Make(RrConstants.MODE_NUM, () => Lists.Repeat(0, RrConstants.STAGE_NUM)),
        cleard = RrArrays.Make(RrConstants.MODE_NUM, () => Lists.Repeat(0, RrConstants.STAGE_NUM)),
    };
}
}
class Barrage {
public int bulletml = 0;
public float maxRank = 0;
public float rank = 0;
}
class Attack {
public void copyFrom(Attack source) {
    barrageType=source.barrageType; barrageIdx=source.barrageIdx; rank=source.rank;
    xReverse=source.xReverse; xrAlter=source.xrAlter;
    for(int i=0;i<RrConstants.MORPH_PATTERN_MAX;i++)morphIdx[i]=source.morphIdx[i];
    morphCnt=source.morphCnt; morphHalf=source.morphHalf; morphType=source.morphType;
    morphRank=source.morphRank; speedRank=source.speedRank; ikaType=source.ikaType;
}

public int barrageType = 0;
public int barrageIdx = 0;
public float rank = 0;
public int xReverse = 0;
public int xrAlter = 0;
public List<int> morphIdx = Lists.Repeat(0, RrConstants.MORPH_PATTERN_MAX);
public int morphCnt = 0;
public int morphHalf = 0;
public int morphType = 0;
public float morphRank = 0;
public float speedRank = 0;
public int ikaType = 0;
}
class Battery {
public Foe? foe = null;
public int x = 0;
public int y = 0;
}
class BatteryShape {
public void copyFrom(BatteryShape source) {
    color=source.color;
    for(int i=0;i<RrConstants.BULLET_TYPE_NUM;i++){bulletShape[i]=source.bulletShape[i];bulletSize[i]=source.bulletSize[i];}
}

public int color = 0;
public List<int> bulletShape = Lists.Repeat(0, RrConstants.BULLET_TYPE_NUM);
public List<float> bulletSize = Lists.Repeat(0f, RrConstants.BULLET_TYPE_NUM);
}
class BatteryGroup {
public List<Attack> attack = [];
public List<Battery> battery = [];
public int batteryNum = 0;
public BatteryShape shape = new BatteryShape { };
public Limiter limiter = new Limiter { };
public static BatteryGroup Make() {
    return new BatteryGroup {
        attack = RrArrays.Make(RrConstants.BATTERY_PATTERN_MAX, () => new Attack { }),
        battery = RrArrays.Make(RrConstants.BATTERY_MAX, () => new Battery { }),
    };
}
}
class Boss {
public List<Attack> topAttack = [];
public Battery topBattery = new Battery { };
public Limiter topLimiter = new Limiter { };
public BatteryShape shape = new BatteryShape { };
public List<BatteryGroup> batteryGroup = [];
public int batteryGroupNum = 0;
public int x = 0;
public int y = 0;
public int d = 0;
public List<int> mpx = Lists.Repeat(0, RrConstants.MOVE_POINT_MAX);
public List<int> mpy = Lists.Repeat(0, RrConstants.MOVE_POINT_MAX);
public int mpNum = 0;
public int mpIdx = 0;
public int speed = 0;
public int md = 0;
public int onRoute = 0;
public int patternIdx = 0;
public int patternNum = 0;
public int patternCnt = 0;
public int patternLgt = 0;
public int color = 0;
public List<int> bulletShape = Lists.Repeat(0, 3);
public List<float> bulletSize = Lists.Repeat(0f, 3);
public List<int> collisionX = Lists.Repeat(0, RrConstants.COLLISION_NUM);
public List<int> collisionY = Lists.Repeat(0, RrConstants.COLLISION_NUM);
public int collisionYUp = 0;
public int shield = 0;
public int patternChangeShield = 0;
public int damaged = 0;
public int damageCnt = 0;
public int cnt = 0;
public int state = 0;
public int stateCnt = 0;
public int r = 0;
public int g = 0;
public int b = 0;
public static Boss Make() {
    return new Boss {
        topAttack = RrArrays.Make(RrConstants.BATTERY_PATTERN_MAX, () => new Attack { }),
        batteryGroup = RrArrays.Make(RrConstants.BATTERY_GROUP_MAX, () => BatteryGroup.Make()),
    };
}
}
class BossWing {
public List<List<float>> x = [];
public List<List<float>> y = [];
public List<List<float>> z = [];
public int wingNum = 0;
public float size = 0;
public static BossWing Make() {
    return new BossWing {
        x = RrArrays.Make(RrConstants.BOSS_WING_MAX, () => Lists.Repeat(0f, 2)),
        y = RrArrays.Make(RrConstants.BOSS_WING_MAX, () => Lists.Repeat(0f, 2)),
        z = RrArrays.Make(RrConstants.BOSS_WING_MAX, () => Lists.Repeat(0f, 2)),
    };
}
}
class BossTree {
public List<float> x = Lists.Repeat(0f, RrConstants.TREE_MAX_LENGTH);
public List<float> y = Lists.Repeat(0f, RrConstants.TREE_MAX_LENGTH);
public List<float> z = Lists.Repeat(0f, RrConstants.TREE_MAX_LENGTH);
public List<float> ex = Lists.Repeat(0f, RrConstants.BATTERY_MAX);
public List<float> ey = Lists.Repeat(0f, RrConstants.BATTERY_MAX);
public List<float> ez = Lists.Repeat(0f, RrConstants.BATTERY_MAX);
public List<BossWing> wing = [];
public List<BossWing> eWing = [];
public int posNum = 0;
public int epNum = 0;
public int diffuse = 0;
public static BossTree Make() {
    return new BossTree {
        wing = RrArrays.Make(RrConstants.TREE_MAX_LENGTH, () => BossWing.Make()),
        eWing = RrArrays.Make(RrConstants.BATTERY_MAX, () => BossWing.Make()),
    };
}
}
class BossShape {
public List<BossTree> tree = [];
public int r = 0;
public int g = 0;
public int b = 0;
public int diffuse = 0;
public static BossShape Make() {
    return new BossShape { tree = RrArrays.Make(RrConstants.BATTERY_GROUP_MAX, () => BossTree.Make()) };
}
}
class Limiter {
public int cnt = 0;
public int max = 0;
public int on = 0;
}
class Foe {
public Vector pos = new Vector { };
public Vector vel = new Vector { };
public Vector ppos = new Vector { };
public Vector spos = new Vector { };
public Vector mv = new Vector { };
public int d = 0;
public int spd = 0;
public FoeCommand? cmd = null;
public float rank = 0;
public int spc = 0;
public int cnt = 0;
public int cntTotal = 0;
public int xReverse = 0;
public int fireCnt = 0;
public int slowMvCnt = 0;
public int parser = 0;
public List<int> morphParser = Lists.Repeat(0, RrConstants.MORPH_PATTERN_MAX);
public int morphCnt = 0;
public int morphHalf = 0;
public float morphRank = 0;
public float speedRank = 0;
public int color = 0;
public int shapeType = 0;
public List<int> bulletShape = Lists.Repeat(0, 3);
public List<float> bulletSize = Lists.Repeat(0f, 3);
public Limiter limiter = new Limiter { };
public int ikaType = 0;
public int grzRng = 0;
public void copyFrom(Foe f) {
pos.x=f.pos.x; pos.y=f.pos.y;
vel.x=f.vel.x; vel.y=f.vel.y;
ppos.x=f.ppos.x; ppos.y=f.ppos.y;
spos.x=f.spos.x; spos.y=f.spos.y;
mv.x=f.mv.x; mv.y=f.mv.y;
d=f.d;
spd=f.spd;
cmd=f.cmd;
rank=f.rank;
spc=f.spc;
cnt=f.cnt;
cntTotal=f.cntTotal;
xReverse=f.xReverse;
fireCnt=f.fireCnt;
slowMvCnt=f.slowMvCnt;
parser=f.parser;
for(int i=0;i<f.morphParser.Count;i++) morphParser[i]=f.morphParser[i];
morphCnt=f.morphCnt;
morphHalf=f.morphHalf;
morphRank=f.morphRank;
speedRank=f.speedRank;
color=f.color;
shapeType=f.shapeType;
for(int i=0;i<f.bulletShape.Count;i++) bulletShape[i]=f.bulletShape[i];
for(int i=0;i<f.bulletSize.Count;i++) bulletSize[i]=f.bulletSize[i];
limiter=f.limiter;
ikaType=f.ikaType;
grzRng=f.grzRng;
}

}
