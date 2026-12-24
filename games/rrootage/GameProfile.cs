using Lub;

// このゲームのキーの割り当て、pad の割り当て、音の名前、保存の場所の名前。
static class GameProfile
{
    public const string Id = "rrootage";
    public const string MusicExtension = "ogg";
    public static readonly List<string> Music = ["stg_a", "stg_b", "stg_c"];
    public static readonly List<string> Sounds = ["laser_start", "laser", "damage", "bomb", "destroied", "explosion1", "explosion2", "miss", "extend", "grz", "grzinv", "shot", "change", "reflec1", "reflec2", "ref_ready"];
    public static readonly List<int> Channels = [0, 1, 2, 3, 4, 5, 6, 7, 4, 6, 7, 6, 7, 7, 7, 7];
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
        new KeyBinding(Key.X, 32),
        new KeyBinding(Key.Slash, 32),
        new KeyBinding(Key.LeftAlt, 32),
        new KeyBinding(Key.RightAlt, 32),
        new KeyBinding(Key.LeftShift, 32),
        new KeyBinding(Key.RightShift, 32),
        new KeyBinding(Key.P, 64),
        new KeyBinding(Key.Escape, 128),
        new KeyBinding(Key.W, 1),
        new KeyBinding(Key.S, 2),
        new KeyBinding(Key.A, 4),
        new KeyBinding(Key.D, 8),
        new KeyBinding(Key.Keypad7, 5),
        new KeyBinding(Key.Keypad9, 9),
        new KeyBinding(Key.Keypad1, 6),
        new KeyBinding(Key.Keypad3, 10)
    ];

    public static int PadMask(PadInput p)
    {
        return p.LeftMask() | (p.A() ? 16 : 0) | (p.B() ? 32 : 0) | (p.Start ? 64 : 0) | (p.Back ? 128 : 0);
    }
}
