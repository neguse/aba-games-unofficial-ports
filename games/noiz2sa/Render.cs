using Lub;
static class NrRender {
    // TODO(tcs): give decay a value
    static PixelLayer decay;
    // TODO(tcs): give smoke a value
    static PixelLayer smoke;
    // TODO(tcs): give blend a value
    static PixelLayer blend;
    // TODO(tcs): give present a value
    static PixelLayer present;
    static bool initialized = false;
    static int version = 0;
    static int ping = 0;
    // TODO(tcs): give shader a value
    static ShaderRef shader;
    // TODO(tcs): give tables a value
    static TextureRef tables;
    // TODO(tcs): give sprites a value
    static TextureRef sprites;
    static int drawIndex = 0;
    public static void Init(){
        
        decay=new PixelLayer { width = 320 };decay.Rect(0,0,320,480,0,0,320,480,1);
        smoke=new PixelLayer { width = 320 };smoke.Rect(0,0,320,480,0,0,320,480,2);
        blend=new PixelLayer { width = 320 };blend.Rect(0,0,320,480,0,0,320,480,3);
        present=new PixelLayer { width = 640 };present.Rect(0,0,640,480,0,0,640,480,4);
    }
    static void Draw(PixelLayer layer,TextureRef first,TextureRef second,TextureRef third){
        if(layer.rectangles.Count==0)return;
        var buffer=Gfx.UseBuffer($"rects{drawIndex}", layer.rectangles, version);drawIndex++;
        Gfx.Draw(shader, layer.rectangles.Count/12*6,
            [
                new Binding("rectangles", buffer),
                new Binding("first", first),
                new Binding("second", second),
                new Binding("third", third),
                new Binding("tables", tables),
                new Binding("sprites", sprites),
            ],
            new DrawOptions { Depth=false, DepthWrite=false, Cull=GfxCull.None });
    }
    static void Paint(PixelLayer layer){Draw(layer,tables,tables,tables);}
    // Draws into the frame's layers just before they are composed; the browser test paints its palette swatches here.
    // TODO(tcs): give overlay a value
    public static Action overlay;
    public static void Frame(){
        if(overlay!=null)overlay();
        shader=Gfx.UseShader("noiz2sa", GameShaders.vertex, GameShaders.fragment);
        var tablePixelsImage = Png.Load("images/tables.png");
        var spritePixelsImage = Png.Load("images/sprites.png");
        tables=tablePixelsImage.Pixels is { } tablePixels ? Gfx.UseTexture("tables", 256, 260, GfxPixelFormat.Rgba8, tablePixels, tablePixelsImage.Version, new TextureOptions { }) : null;
        sprites=spritePixelsImage.Pixels is { } spritePixels ? Gfx.UseTexture("sprites", 40, 280, GfxPixelFormat.Rgba8, spritePixels, spritePixelsImage.Version, new TextureOptions { }) : null;
        if(shader==null||tables==null||sprites==null)return;
        List<TextureRef> targets=[];
        for(int i=0;i<7;i++){
            if(Gfx.KeepTexture($"layer{i}", 1) is not { } target)return;targets.Add(target);
        }
        if(!initialized){foreach(var target in targets){Gfx.BeginPass(new PassOptions {Target=target});Gfx.EndPass();}initialized=true;}
        version++;drawIndex=0;ping=1-ping;
        Gfx.BeginPass(new PassOptions {Target=targets[ping]});Draw(decay,targets[1-ping],tables,tables);Paint(NrScreen.l1buf);Gfx.EndPass();
        Gfx.BeginPass(new PassOptions {Target=targets[2+ping]});Draw(smoke,targets[3-ping],tables,tables);Paint(NrScreen.l2buf);Gfx.EndPass();
        Gfx.BeginPass(new PassOptions {Target=targets[4]});Draw(blend,targets[ping],targets[2+ping],tables);Paint(NrScreen.buf);Gfx.EndPass();
        Gfx.BeginPass(new PassOptions {Target=targets[5]});Paint(NrScreen.lpbuf);Gfx.EndPass();
        Gfx.BeginPass(new PassOptions {Target=targets[6]});Paint(NrScreen.rpbuf);Gfx.EndPass();
        Gfx.BeginPass(new PassOptions {Target=Scene.Target});Draw(present,targets[4],targets[5],targets[6]);Paint(NrScreen.video);Gfx.EndPass();
    }
}
