using Lub;

// このゲームのキーの割り当て、pad の割り当て、音の名前、保存の場所の名前。
static class GameProfile
{
    public const string Id = "parsec47";
    public const string MusicExtension = "ogg";
    public static readonly List<string> Music = ["ptn0", "ptn1", "ptn2", "ptn3"];
    public static readonly List<string> Sounds = ["shot", "rollchg", "rollrls", "shipdst", "getbonus", "extend", "enemydst", "largedst", "bossdst", "lock", "laser"];
    public static readonly List<int> Channels = [0, 1, 2, 1, 3, 4, 5, 6, 7, 1, 2];
    public static readonly List<KeyBinding> Controls = [
        new KeyBinding(Key.Up, 1),
        new KeyBinding(Key.Keypad8, 1),
        new KeyBinding(Key.W, 1),
        new KeyBinding(Key.Down, 2),
        new KeyBinding(Key.Keypad2, 2),
        new KeyBinding(Key.S, 2),
        new KeyBinding(Key.Left, 4),
        new KeyBinding(Key.Keypad4, 4),
        new KeyBinding(Key.A, 4),
        new KeyBinding(Key.Right, 8),
        new KeyBinding(Key.Keypad6, 8),
        new KeyBinding(Key.D, 8),
        new KeyBinding(Key.Z, 16),
        new KeyBinding(Key.LeftCtrl, 16),
        new KeyBinding(Key.X, 32),
        new KeyBinding(Key.LeftAlt, 32),
        new KeyBinding(Key.LeftShift, 32),
        new KeyBinding(Key.P, 64),
        new KeyBinding(Key.Escape, 128)
    ];

    public static int PadMask(PadInput p)
    {
        return p.LeftMask() | (p.A() ? 16 : 0) | (p.B() ? 32 : 0) | (p.Start ? 64 : 0) | (p.Back ? 128 : 0);
    }
}
