// このゲームのキーの割り当て、pad の割り当て、音の名前、保存の場所の名前。
static class GameProfile
{
    public const string Id = "masashikun-hi";
    public const string MusicExtension = "ogg";
    public static readonly List<string> Music = [];
    public static readonly List<string> Sounds = [];
    public static readonly List<int> Channels = [];
    public static readonly List<KeyBinding> Controls = [];

    public static int PadMask(PadInput p)
    {
        return p.Back ? 128 : 0;
    }
}
