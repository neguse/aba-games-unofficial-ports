// Copyright 2001 Kenta Cho. All rights reserved.

class Vector {
public float x = 0;
public float y = 0;
public Vector Copy(){return new Vector{x=x,y=y};}
}
class Ball {
public Vector pos = new Vector { };
public Vector vel = new Vector { };
public float radius = 0;
public int color = 0;
public int size = 0;
public int sprPtn = 0;
}
class Pan {
public Vector pos = new Vector { };
public Vector prvPos = new Vector { };
public Vector vel = new Vector { };
public float deg = 0;
}
class PanPos {
public Vector p1 = new Vector { };
public Vector p2 = new Vector { };
public Vector p3 = new Vector { };
public Vector p4 = new Vector { };
public Vector pc1 = new Vector { };
public Vector pc2 = new Vector { };
public Vector v1 = new Vector { };
public Vector v2 = new Vector { };
public float v1l = 0;
public float v2l = 0;
public PanPos Copy(){return new PanPos{p1=p1.Copy(),p2=p2.Copy(),p3=p3.Copy(),p4=p4.Copy(),pc1=pc1.Copy(),pc2=pc2.Copy(),v1=v1.Copy(),v2=v2.Copy(),v1l=v1l,v2l=v2l};}
}
class Board {
public float x = 0;
public float y = 0;
public float mx = 0;
public float my = 0;
public int sc = 0;
public int mp = 0;
public int cnt = 0;
public int apCnt = 0;
}
class Generator {
public int x = 0;
public int y = 0;
public int cnt = 0;
public int apCnt = 0;
public int spc = 0;
}
