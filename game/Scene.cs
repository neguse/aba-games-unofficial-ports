using Lub;

// ゲームと、ゲームを載せるアプリ (1 本だけの Standalone か collection) の境目。
// アプリは OnFrame の前に Target を決め、ゲームはそこに描く。
// アプリは Target を映している window の矩形 (Input.MousePos と同じ px) も View* に入れる。
// ゲームは終わりたいときに End を呼ぶ。終わり方 (アプリの終了か一覧に戻るか) はアプリが決める。
static class Scene
{
    // TODO(tcs): null! says that something will be there later: give it a value now, or say T?
    public static TextureRef Target = null!;
    public static float ViewX = 0;
    public static float ViewY = 0;
    public static float ViewWidth = 640;
    public static float ViewHeight = 480;
    public static bool Ended = false;

    public static void End()
    {
        Ended = true;
    }
}
