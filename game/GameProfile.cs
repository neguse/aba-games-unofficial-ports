// このゲームのキーの割り当て、pad の割り当て、音の名前、保存の場所の名前。
static class GameProfile
{
    public const string Id = "tumiki";
    public const string MusicExtension = "ogg";
    public static readonly List<string> Music = ["we_are_tumiki_fighters", "just_over_the_horizon", "panic_on_meadow", "here_comes_a_gigantic_toy", "battle_over_the_junk_city", "return_to_home"];
    public static readonly List<string> Sounds = ["ship_shot", "stuck", "stuck_bonus", "stuck_destroyed", "ship_destroyed", "enemy_damaged", "small_enemy_destroyed", "enemy_destroyed", "boss_destroyed", "extend", "warning", "propeller", "stuck_bonus_pushin"];
    public static readonly List<int> Channels = [0, 1, 2, 3, 2, 4, 5, 6, 6, 7, 7, 7, 2];
    public static readonly List<KeyBinding> Controls = [
        new KeyBinding { Key = "up", Mask = 1 },
        new KeyBinding { Key = "w", Mask = 1 },
        new KeyBinding { Key = "down", Mask = 2 },
        new KeyBinding { Key = "s", Mask = 2 },
        new KeyBinding { Key = "left", Mask = 4 },
        new KeyBinding { Key = "a", Mask = 4 },
        new KeyBinding { Key = "right", Mask = 8 },
        new KeyBinding { Key = "d", Mask = 8 },
        new KeyBinding { Key = "z", Mask = 16 },
        new KeyBinding { Key = "left ctrl", Mask = 16 },
        new KeyBinding { Key = ".", Mask = 16 },
        new KeyBinding { Key = "x", Mask = 32 },
        new KeyBinding { Key = "left alt", Mask = 32 },
        new KeyBinding { Key = "left shift", Mask = 32 },
        new KeyBinding { Key = "right shift", Mask = 32 },
        new KeyBinding { Key = "/", Mask = 32 },
        new KeyBinding { Key = "p", Mask = 64 },
        new KeyBinding { Key = "escape", Mask = 128 }
    ];

    public static int PadMask(PadInput p)
    {
        return p.LeftMask() | (p.A() ? 16 : 0) | (p.B() ? 32 : 0) | (p.Start ? 64 : 0) | (p.Back ? 128 : 0);
    }
}
