using Lub;

// このゲームのキーの割り当て、pad の割り当て、音の名前、保存の場所の名前。
static class GameProfile
{
    public const string Id = "gunroar";
    public const string MusicExtension = "ogg";
    public static readonly List<string> Music = ["gr0", "gr1", "gr2", "gr3"];
    public static readonly List<string> Sounds = ["shot", "lance", "hit", "turret_destroyed", "destroyed", "small_destroyed", "explode", "ship_destroyed", "ship_shield_lost", "score_up"];
    public static readonly List<int> Channels = [0, 1, 2, 3, 4, 5, 6, 7, 7, 6];
    public static readonly List<KeyBinding> Controls = [
        new KeyBinding(Key.Up, 1),
        new KeyBinding(Key.Keypad8, 1),
        new KeyBinding(Key.Down, 2),
        new KeyBinding(Key.Keypad2, 2),
        new KeyBinding(Key.Left, 4),
        new KeyBinding(Key.Keypad4, 4),
        new KeyBinding(Key.Right, 8),
        new KeyBinding(Key.Keypad6, 8),
        new KeyBinding(Key.Z, 16),
        new KeyBinding(Key.Period, 16),
        new KeyBinding(Key.LeftCtrl, 16),
        new KeyBinding(Key.RightCtrl, 16),
        new KeyBinding(Key.Enter, 32),
        new KeyBinding(Key.X, 32),
        new KeyBinding(Key.Slash, 32),
        new KeyBinding(Key.LeftAlt, 32),
        new KeyBinding(Key.RightAlt, 32),
        new KeyBinding(Key.LeftShift, 32),
        new KeyBinding(Key.RightShift, 32),
        new KeyBinding(Key.P, 64),
        new KeyBinding(Key.Escape, 128),
        new KeyBinding(Key.W, 256),
        new KeyBinding(Key.S, 512),
        new KeyBinding(Key.A, 1024),
        new KeyBinding(Key.D, 2048),
        new KeyBinding(Key.I, 4096),
        new KeyBinding(Key.K, 8192),
        new KeyBinding(Key.J, 16384),
        new KeyBinding(Key.L, 32768)
    ];

    public static int PadMask(PadInput p)
    {
        return p.LeftMask() | p.LeftMask() << 8 | p.RightMask() << 12 | (p.A() ? 16 : 0) | (p.B() ? 32 : 0) | (p.Start ? 64 : 0) | (p.Back ? 128 : 0);
    }
}
