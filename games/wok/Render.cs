using Lub;
static class WkRender {
 public static List<float> vertices=[];
 static int version = 0;
 public static void Init(){}
 public static void Rect(int x,int y,int w,int h,int u,int v,float r,float g,float b){
  vertices.Add(x/320f-1);vertices.Add(1-y/240f);vertices.Add(w/320f);vertices.Add(-h/240f);
  vertices.Add(u);vertices.Add(v);vertices.Add(w);vertices.Add(h);
  vertices.Add(r);vertices.Add(g);vertices.Add(b);vertices.Add(1);
 }
 public static void Sprite(int n,int x,int y){Rect(x,y,WkData.widths[n],WkData.heights[n],0,WkData.ys[n],1,1,1);}
 public static void Solid(int x,int y,int w,int h){Rect(x,y,w,h,-1,0,WkData.zoneColor.X/255f,WkData.zoneColor.Y/255f,WkData.zoneColor.Z/255f);}
 public static void Frame(){
  version++;
  var shader=Gfx.UseShader("wok", GameShaders.vertex, GameShaders.fragment);
  var image = Png.Load("images/atlas.png");
  TextureRef? atlasOrNull=image.Pixels is { } pixels ? Gfx.UseTexture("atlas", WkData.atlasWidth, WkData.atlasHeight, GfxPixelFormat.Rgba8, pixels, image.Version, new TextureOptions { }) : null;
  // 100 Hz を超える画面では、始めの 1 step が進む前に描く番が来る。空の buffer は作れない。
  if(atlasOrNull is not { } atlas||vertices.Count==0)return;
  var rects=Gfx.UseBuffer("rects", vertices, version);
  Gfx.BeginPass(new PassOptions {Target=Scene.Target,ClearColor=new Color(1, 1, 1)});
  Gfx.Draw(shader, vertices.Count/12*6, [new Binding("rectangles", rects), new Binding("atlas", atlas)],
      new DrawOptions { Depth=false, DepthWrite=false, Cull=GfxCull.None });
  Gfx.EndPass();
 }
}
