using Lub;

// ゲームを 1 本だけ載せるアプリ (web と Frame)。
// ゲームは window いっぱいに描く。window は 640x480 で開き、web では page の canvas の箱の大きさになる。
// ゲームが Scene.End を呼んだら、page があれば一覧に戻るよう頼み (quit)、無ければ終わる。
class Standalone
{
    bool ending = false;

    public void Init()
    {
        App.Config(new ConfigOptions { Width = 640, Height = 480 });
        Game.Init();
    }

    public void Frame(float dt)
    {
        var (width, height) = Gfx.Size();
        Scene.ViewWidth = width;
        Scene.ViewHeight = height;
        Game.Frame(dt);
        if (App.Quitting())
            Game.Quit();
        EndIfRequested();
    }

    void EndIfRequested()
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
