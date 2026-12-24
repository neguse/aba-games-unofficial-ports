using Lub;

// ゲームを 1 本だけ載せるアプリ (web と Frame)。
// window は 640x480 で、ゲームは window に描く。
// ゲームが Scene.End を呼んだら、page があれば一覧に戻るよう頼み (quit)、無ければ終わる。
class Standalone : IGame
{
    Game game = new Game { };
    bool ending = false;

    public void Init()
    {
        App.Config(new ConfigOptions { Width = 640, Height = 480 });
        game.Init();
    }

    public void Frame(float dt)
    {
        Scene.Target = Gfx.MainTex;
        var (width, height) = Gfx.Size();
        Scene.ViewWidth = width;
        Scene.ViewHeight = height;
        game.Frame(dt);
        EndIfRequested();
    }

    public void EndIfRequested()
    {
        if (!Scene.Ended || ending)
            return;
        ending = true;
        if (Host.Available())
            Host.Send("quit", "");
        else
            App.Quit();
    }
}
