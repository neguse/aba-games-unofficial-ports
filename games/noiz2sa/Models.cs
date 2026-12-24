// Copyright 2002 Kenta Cho. All rights reserved.

class Vector {
public int x = 0;
public int y = 0;
}
class Ship {
public Vector pos = new Vector { };
public int cnt = 0;
public int shotCnt = 0;
public int speed = 0;
public int invCnt = 0;
}
class Shot {
public Vector pos = new Vector { };
public int cnt = 0;
}
class Frag {
public Vector pos = new Vector { };
public Vector vel = new Vector { };
public int width = 0;
public int height = 0;
public int cnt = 0;
public int spc = 0;
}
class Bonus {
public Vector pos = new Vector { };
public Vector vel = new Vector { };
public int cnt = 0;
public int down = 0;
}
class Board {
public int x = 0;
public int y = 0;
public int z = 0;
public int width = 0;
public int height = 0;
}
class HiScore {
public List<int> stageScore = Make(NrConstants.STAGE_NUM+NrConstants.ENDLESS_STAGE_NUM, () => 0);
public List<List<int>> sceneScore = Make(NrConstants.STAGE_NUM, () => Make(NrConstants.SCENE_NUM, () => 0));
public int stage = 0;
}
class Barrage {
public int bulletml = 0;
public PatternNumber maxRank=new PatternNumber { High = 0, Low = 0 };
public PatternNumber exactRank=new PatternNumber { High = 0, Low = 0 };
public float rank = 0;
public int type = 0;
public int frq = 0;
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
public int type = 0;
public int shield = 0;
public int cnt = 0;
public int color = 0;
public int hit = 0;
public int parser = 0;
}
