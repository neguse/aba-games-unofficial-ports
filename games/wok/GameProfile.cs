using Lub;

// このゲームのキーの割り当て、pad の割り当て、音の名前、保存の場所の名前。
static class GameProfile
{
    public const string Id = "wok";
    public const string MusicExtension = "wav";
    public static readonly List<string> Music = ["wok1", "wok2"];
    public static readonly List<string> Sounds = ["gen", "score", "miss"];
    public static readonly List<int> Channels = [0, 1, 2];
    public static readonly List<KeyBinding> Controls = [
        new KeyBinding(Key.Escape, 128)
    ];

    public static int PadMask(PadInput p)
    {
        return p.Back ? 128 : 0;
    }
}
