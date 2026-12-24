using Lub;
// What every draw of a frame reads.
record struct NrResources(ShaderRef Shader, TextureRef Tables, TextureRef Sprites);
static class NrRender {
    static PixelLayer decay=new PixelLayer { width = 320 };
    static PixelLayer smoke=new PixelLayer { width = 320 };
    static PixelLayer blend=new PixelLayer { width = 320 };
    static PixelLayer present=new PixelLayer { width = 640 };
    // Drawn over the game's layer; the browser test puts its palette swatches here.
    public static PixelLayer overlay=new PixelLayer { width = 320 };
    static bool initialized = false;
    static int version = 0;
    static int ping = 0;
    static int drawIndex = 0;
    public static void Init(){
        decay.Rect(0,0,320,480,0,0,320,480,1);
        smoke.Rect(0,0,320,480,0,0,320,480,2);
        blend.Rect(0,0,320,480,0,0,320,480,3);
        present.Rect(0,0,640,480,0,0,640,480,4);
    }
    static void Draw(NrResources use,PixelLayer layer,TextureRef first,TextureRef second,TextureRef third){
        if(layer.rectangles.Count==0)return;
        var buffer=Gfx.UseBuffer($"rects{drawIndex}", layer.rectangles, version);drawIndex++;
        Gfx.Draw(use.Shader, layer.rectangles.Count/12*6,
            [
                new Binding("rectangles", buffer),
                new Binding("first", first),
                new Binding("second", second),
                new Binding("third", third),
                new Binding("tables", use.Tables),
                new Binding("sprites", use.Sprites),
            ],
            new DrawOptions { Depth=false, DepthWrite=false, Cull=GfxCull.None });
    }
    static void Paint(NrResources use,PixelLayer layer){Draw(use,layer,use.Tables,use.Tables,use.Tables);}
    public static void Frame(){
        var shader=Gfx.UseShader("noiz2sa", GameShaders.vertex, GameShaders.fragment);
        var tableImage = Png.Load("images/tables.png");
        var spriteImage = Png.Load("images/sprites.png");
        if(tableImage.Pixels is not { } tablePixels||spriteImage.Pixels is not { } spritePixels)return;
        var tables=Gfx.UseTexture("tables", 256, 260, GfxPixelFormat.Rgba8, tablePixels, tableImage.Version, new TextureOptions { });
        var sprites=Gfx.UseTexture("sprites", 40, 280, GfxPixelFormat.Rgba8, spritePixels, spriteImage.Version, new TextureOptions { });
        var use=new NrResources(shader,tables,sprites);
        List<TextureRef> targets=[];
        for(int i=0;i<7;i++)targets.Add(Gfx.UseTextureEmpty($"layer{i}", i>=5?160:320, 480, GfxPixelFormat.Rgba8, new TextureOptions { Target=true, Filter=GfxFilter.Nearest }));
        if(!initialized){foreach(var target in targets){Gfx.BeginPass(new PassOptions {Target=target});Gfx.EndPass();}initialized=true;}
        version++;drawIndex=0;ping=1-ping;
        Gfx.BeginPass(new PassOptions {Target=targets[ping]});Draw(use,decay,targets[1-ping],tables,tables);Paint(use,NrScreen.l1buf);Gfx.EndPass();
        Gfx.BeginPass(new PassOptions {Target=targets[2+ping]});Draw(use,smoke,targets[3-ping],tables,tables);Paint(use,NrScreen.l2buf);Gfx.EndPass();
        Gfx.BeginPass(new PassOptions {Target=targets[4]});Draw(use,blend,targets[ping],targets[2+ping],tables);Paint(use,NrScreen.buf);Paint(use,overlay);Gfx.EndPass();
        Gfx.BeginPass(new PassOptions {Target=targets[5]});Paint(use,NrScreen.lpbuf);Gfx.EndPass();
        Gfx.BeginPass(new PassOptions {Target=targets[6]});Paint(use,NrScreen.rpbuf);Gfx.EndPass();
        Gfx.BeginPass(new PassOptions {Target=Scene.Target});Draw(use,present,targets[4],targets[5],targets[6]);Paint(use,NrScreen.video);Gfx.EndPass();
    }
}
