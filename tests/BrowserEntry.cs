using Lub;

// ブラウザで試すときの入口。
// ページが topic `test` で送る "番号,値" を BrowserHooks.Command に渡し、毎フレームの終わりに BrowserHooks.Report がゲームの様子を送る。
class BrowserEntry : IGame
{
    Standalone app = new Standalone { };

    public void Init() { app.Init(); }

    public void Frame(float dt)
    {
        while (Host.Poll() is { } message)
        {
            if (message.Topic != "test")
                continue;
            var values = message.Payload.SplitBy(",");
            BrowserHooks.Command(values[0].ToIntOrNull() ?? -1, values[1].ToFloatOrNull() ?? 0);
        }
        app.Frame(dt);
        BrowserHooks.Report();
    }
}
