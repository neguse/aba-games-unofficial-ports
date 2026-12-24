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
public List<int> r = Make(RrConstants.FRAG_COLOR_NUM, () => 0);
public List<int> g = Make(RrConstants.FRAG_COLOR_NUM, () => 0);
public List<int> b = Make(RrConstants.FRAG_COLOR_NUM, () => 0);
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
public List<List<int>> score = Make(RrConstants.MODE_NUM, () => Make(RrConstants.STAGE_NUM, () => 0));
public List<List<int>> cleard = Make(RrConstants.MODE_NUM, () => Make(RrConstants.STAGE_NUM, () => 0));
public int stage = 0;
public int mode = 0;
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
public List<int> morphIdx = Make(RrConstants.MORPH_PATTERN_MAX, () => 0);
public int morphCnt = 0;
public int morphHalf = 0;
public int morphType = 0;
public float morphRank = 0;
public float speedRank = 0;
public int ikaType = 0;
}
class Battery {
// TODO(tcs): give foe a value
public Foe foe;
public int x = 0;
public int y = 0;
}
class BatteryShape {
public void copyFrom(BatteryShape source) {
    color=source.color;
    for(int i=0;i<RrConstants.BULLET_TYPE_NUM;i++){bulletShape[i]=source.bulletShape[i];bulletSize[i]=source.bulletSize[i];}
}

public int color = 0;
public List<int> bulletShape = Make(RrConstants.BULLET_TYPE_NUM, () => 0);
public List<float> bulletSize = Make(RrConstants.BULLET_TYPE_NUM, () => 0f);
}
class BatteryGroup {
public List<Attack> attack = Make(RrConstants.BATTERY_PATTERN_MAX, () => new Attack { });
public List<Battery> battery = Make(RrConstants.BATTERY_MAX, () => new Battery { });
public int batteryNum = 0;
public BatteryShape shape = new BatteryShape { };
public Limiter limiter = new Limiter { };
}
class Boss {
public List<Attack> topAttack = Make(RrConstants.BATTERY_PATTERN_MAX, () => new Attack { });
public Battery topBattery = new Battery { };
public Limiter topLimiter = new Limiter { };
public BatteryShape shape = new BatteryShape { };
public List<BatteryGroup> batteryGroup = Make(RrConstants.BATTERY_GROUP_MAX, () => new BatteryGroup { });
public int batteryGroupNum = 0;
public int x = 0;
public int y = 0;
public int d = 0;
public List<int> mpx = Make(RrConstants.MOVE_POINT_MAX, () => 0);
public List<int> mpy = Make(RrConstants.MOVE_POINT_MAX, () => 0);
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
public List<int> bulletShape = Make(3, () => 0);
public List<float> bulletSize = Make(3, () => 0f);
public List<int> collisionX = Make(RrConstants.COLLISION_NUM, () => 0);
public List<int> collisionY = Make(RrConstants.COLLISION_NUM, () => 0);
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
}
class BossWing {
public List<List<float>> x = Make(RrConstants.BOSS_WING_MAX, () => Make(2, () => 0f));
public List<List<float>> y = Make(RrConstants.BOSS_WING_MAX, () => Make(2, () => 0f));
public List<List<float>> z = Make(RrConstants.BOSS_WING_MAX, () => Make(2, () => 0f));
public int wingNum = 0;
public float size = 0;
}
class BossTree {
public List<float> x = Make(RrConstants.TREE_MAX_LENGTH, () => 0f);
public List<float> y = Make(RrConstants.TREE_MAX_LENGTH, () => 0f);
public List<float> z = Make(RrConstants.TREE_MAX_LENGTH, () => 0f);
public List<float> ex = Make(RrConstants.BATTERY_MAX, () => 0f);
public List<float> ey = Make(RrConstants.BATTERY_MAX, () => 0f);
public List<float> ez = Make(RrConstants.BATTERY_MAX, () => 0f);
public List<BossWing> wing = Make(RrConstants.TREE_MAX_LENGTH, () => new BossWing { });
public List<BossWing> eWing = Make(RrConstants.BATTERY_MAX, () => new BossWing { });
public int posNum = 0;
public int epNum = 0;
public int diffuse = 0;
}
class BossShape {
public List<BossTree> tree = Make(RrConstants.BATTERY_GROUP_MAX, () => new BossTree { });
public int r = 0;
public int g = 0;
public int b = 0;
public int diffuse = 0;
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
// TODO(tcs): give cmd a value
public FoeCommand cmd;
public float rank = 0;
public int spc = 0;
public int cnt = 0;
public int cntTotal = 0;
public int xReverse = 0;
public int fireCnt = 0;
public int slowMvCnt = 0;
public int parser = 0;
public List<int> morphParser = Make(RrConstants.MORPH_PATTERN_MAX, () => 0);
public int morphCnt = 0;
public int morphHalf = 0;
public float morphRank = 0;
public float speedRank = 0;
public int color = 0;
public int shapeType = 0;
public List<int> bulletShape = Make(3, () => 0);
public List<float> bulletSize = Make(3, () => 0f);
// TODO(tcs): give limiter a value
public Limiter limiter;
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
