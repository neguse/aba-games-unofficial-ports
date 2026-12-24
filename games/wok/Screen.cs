static class WkScreen {
 public static bool clickPending = false;
 public static int mx=320;
 public static int my=240;
 public static int buttons = 0;
 public static int clickX = 0;
 public static int clickY = 0;
 public static void initMouse(){}
 public static void Pointer(int x,int y,int b){
  mx=x;my=y;buttons=b;if((b&1)!=0){clickPending=true;clickX=x;clickY=y;}
 }
 public static void drawSprite(int n,int x,int y){WkRender.Sprite(n,x,y);}
 public static int drawNum(int n,int x,int y){
  bool drawn=false;
  for(int d=100000000;d>0;d/=10){int nd=n/d;if(nd>0||drawn){n-=d*nd;drawSprite(nd+WkConstants.NUM_SPRITE_IDX,x,y);x+=50;drawn=true;}}
  if(!drawn){drawSprite(WkConstants.NUM_SPRITE_IDX,x,y);x+=52;}return x;
 }
 public static int drawNumPaper(int n,int x,int y,int pc){
  int ofs=pc*6;pc+=WkConstants.PPS_SPRITE_IDX;bool drawn=false;
  for(int d=1000000;d>0;d/=10){int nd=n/d;if(nd>0||drawn){n-=d*nd;drawSprite(pc,x,y);x+=ofs;drawn=true;}}return x;
 }
 public static void fillRect(int x,int y,int w,int h){WkRender.Solid(x,y,w,h);}
 public static void drawThrownZone(){fillRect(595,0,64,480);}
}
