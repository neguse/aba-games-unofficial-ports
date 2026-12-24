using Lub;

// このゲームのキーの割り当て、pad の割り当て、音の名前、保存の場所の名前。
static class GameProfile
{
    public const string Id = "mu-cade";
    public const string MusicExtension = "ogg";
    public static readonly List<string> Music = ["mcd1", "mcd2", "mcd3", "mcd4"];
    public static readonly List<string> Sounds = ["shot", "hit", "bullethit", "destroyed", "addtail", "breaktail", "enhancedshot", "shipdestroyed", "extend"];
    public static readonly List<int> Channels = [0, 1, 2, 3, 4, 5, 0, 6, 7];
    public static readonly List<KeyBinding> Controls = [
        new KeyBinding(Key.Up, 1),
        new KeyBinding(Key.Down, 2),
        new KeyBinding(Key.Left, 4),
        new KeyBinding(Key.Right, 8),
        new KeyBinding(Key.W, 1),
        new KeyBinding(Key.S, 2),
        new KeyBinding(Key.A, 4),
        new KeyBinding(Key.D, 8),
        new KeyBinding(Key.Keypad8, 1),
        new KeyBinding(Key.Keypad2, 2),
        new KeyBinding(Key.Keypad4, 4),
        new KeyBinding(Key.Keypad6, 8),
        new KeyBinding(Key.Keypad7, 5),
        new KeyBinding(Key.Keypad9, 9),
        new KeyBinding(Key.Keypad1, 6),
        new KeyBinding(Key.Keypad3, 10),
        new KeyBinding(Key.I, 16),
        new KeyBinding(Key.K, 32),
        new KeyBinding(Key.J, 64),
        new KeyBinding(Key.L, 128),
        new KeyBinding(Key.Z, 256),
        new KeyBinding(Key.LeftCtrl, 256),
        new KeyBinding(Key.RightCtrl, 256),
        new KeyBinding(Key.Period, 256),
        new KeyBinding(Key.X, 512),
        new KeyBinding(Key.LeftAlt, 512),
        new KeyBinding(Key.RightAlt, 512),
        new KeyBinding(Key.LeftShift, 512),
        new KeyBinding(Key.RightShift, 512),
        new KeyBinding(Key.Slash, 512),
        new KeyBinding(Key.Enter, 512),
        new KeyBinding(Key.Space, 512),
        new KeyBinding(Key.P, 1024),
        new KeyBinding(Key.Escape, 2048)
    ];

    public static int PadMask(PadInput p)
    {
        return p.LeftMask() | p.RightMask() << 4 | (p.A() ? 256 : 0) | (p.B() ? 512 : 0) | (p.Start ? 1024 : 0) | (p.Back ? 2048 : 0);
    }
}
