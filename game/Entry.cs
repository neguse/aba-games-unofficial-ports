using Lub;

// 配るゲームの入口。試験は、この file の代わりに自分の入口を使う。
class Entry : IGame
{
    Standalone app = new Standalone { };

    public void Init() { app.Init(); }
    public void Frame(float dt) { app.Frame(dt); }
}
