using Lub;
class Game : IGame {
 float elapsed = 0;
 int input = 0;
 bool escapePressed = false;
 bool scoresLoaded = false;
 bool captured = false;
 bool wasFocused=true;
 float pointerX=320;
 float pointerY=240;
 int lastX=-1;
 int lastY=-1;
 int lastButtons=-1;
 public void Init(){
  WkRandom.Seed(1);WkRender.Init();WkAttract.initTitle();
  WkRandom.Seed(Random.Shared.Next());
 }
 // タイトル以外ではマウスを window に閉じ込め、相対移動を 3 倍で使う。タイトルではマウスの位置を使う。
 // pad のスティックと十字キーでも動かす。フォーカスを失ったら、遊んでいる途中ならタイトルに戻る。
 // 位置かボタンが変わったときと、クリックしたときだけ WkScreen に渡す。
 void readPointer(float dt){
  bool focused=GameInput.Focused();
  bool playing=WkCore.status!=WkConstants.TITLE;
  if(wasFocused&&!focused&&playing)WkAttract.initTitle();
  wasFocused=focused;
  bool capture=focused&&WkCore.status!=WkConstants.TITLE;
  if(capture!=captured)captured=Input.CaptureMouse(capture)&&capture;
  if(!focused)return;
  var delta = Input.MouseDelta();
  bool clicked=Input.MousePressed(MouseButton.Left);
  if(WkCore.status!=WkConstants.TITLE){pointerX+=delta.X*3;pointerY+=delta.Y*3;}
  else if(delta.X!=0||delta.Y!=0||clicked||Input.MousePressed(MouseButton.Right)){pointerX=GameInput.PointerX();pointerY=GameInput.PointerY();}
  var pad=GameInput.Pad();
  pointerX+=(pad.RightX!=0?pad.RightX:pad.LeftX)*600*dt;pointerY-=(pad.RightY!=0?pad.RightY:pad.LeftY)*600*dt;
  if(pad.Left)pointerX-=600*dt;if(pad.Right)pointerX+=600*dt;if(pad.Up)pointerY-=600*dt;if(pad.Down)pointerY+=600*dt;
  pointerX=Math.Clamp(pointerX,0,639);pointerY=Math.Clamp(pointerY,0,479);
  int x=(int)pointerX;
  int y=(int)pointerY;
  int b=(Input.MouseDown(MouseButton.Left)||pad.A()?1:0)|(Input.MouseDown(MouseButton.Right)||pad.Secondary?2:0);
  // フレームの間に押して離したクリックも押したことにする
  if(clicked&&!Input.MouseDown(MouseButton.Left))WkScreen.Pointer(x,y,b|1);
  if(x!=lastX||y!=lastY||b!=lastButtons||clicked){WkScreen.Pointer(x,y,b);lastX=x;lastY=y;lastButtons=b;}
 }
 public void Frame(float dt){
  if (App.Quitting()) OnQuit();
        input=GameInput.Mask();
  readPointer(dt);
  if(!scoresLoaded&&GameSave.Ready("scores")){scoresLoaded=true;if(GameSave.Load("scores") is { } scores)WkPreference.Load(scores);}
  elapsed+=Math.Min(dt,0.05f);
  while(elapsed>=0.01f){
   elapsed-=0.01f;bool escape=(input&128)!=0;
   if(escape&&!escapePressed){if(WkCore.status==WkConstants.TITLE)WkCore.quitWok();else WkAttract.initTitle();}
   escapePressed=escape;int buttons=WkScreen.buttons;
   int mx=WkScreen.mx;
   int my=WkScreen.my;
   // A click acts where it was pressed, even if the pointer has moved on since.
   if(WkScreen.clickPending){WkScreen.buttons|=1;WkScreen.mx=WkScreen.clickX;WkScreen.my=WkScreen.clickY;}
   WkCore.move();WkRender.vertices.Clear();WkCore.draw();WkCore.rank++;
   WkScreen.clickPending=false;WkScreen.buttons=buttons;WkScreen.mx=mx;WkScreen.my=my;
  }
  WkRender.Frame();WkSound.Frame(dt);GameAudio.Update(dt);
 }
 // TODO(tcs): this runs in the last frame now, before anything is drawn
 public void OnQuit(){WkPreference.Save();}
}
