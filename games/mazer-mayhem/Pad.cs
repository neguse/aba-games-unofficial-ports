using Lub;
class Pad
{
    static readonly List<Key> keys = [ Key.Up, Key.W, Key.Keypad8, Key.Down, Key.S, Key.Keypad2, Key.Left, Key.A, Key.Keypad4, Key.Right, Key.D, Key.Keypad6,
        Key.X, Key.Period, Key.Z, Key.Comma, Key.C, Key.Slash, Key.F1, Key.Escape ];
    static readonly List<int> bits = [1, 1, 1, 2, 2, 2, 4, 4, 4, 8, 8, 8, 16, 16, 32, 32, 64, 64, 128, 256];
    // Keyboard state as the original gamepad's bits; the XR controllers replace it while a session runs.
    public static int input = 0;
    static XrInput? left = null;
    static XrInput? right = null;
    static bool immersive = false;
    static bool paused = false;
    public static void Read(XrInput? leftHand, XrInput? rightHand, bool isPaused = false)
    {
        immersive = true;
        left = leftHand;
        right = rightHand;
        paused = isPaused;
    }
    public static void ReadDesktop()
    {
        immersive = false;
        input = 0;
        for (int i = 0; i < keys.Count; i++)
            if (Input.KeyDown(keys[i])) input |= bits[i];
        for (int player = 0; player < 4; player++)
        {
            if (!Input.GamepadConnected(player)) continue;
            float x = Input.GamepadAxis(player, InputPadAxis.LeftX);
            float y = Input.GamepadAxis(player, InputPadAxis.LeftY);
            if (y < -0.35f || Input.GamepadDown(player, InputPadButton.DpadUp)) input |= 1;
            if (y > 0.35f || Input.GamepadDown(player, InputPadButton.DpadDown)) input |= 2;
            if (x < -0.35f || Input.GamepadDown(player, InputPadButton.DpadLeft)) input |= 4;
            if (x > 0.35f || Input.GamepadDown(player, InputPadButton.DpadRight)) input |= 8;
            if (Input.GamepadDown(player, InputPadButton.South)) input |= 16;
            if (Input.GamepadDown(player, InputPadButton.LeftShoulder) || Input.GamepadAxis(player, InputPadAxis.LeftTrigger) > 0.35f) input |= 32;
            if (Input.GamepadDown(player, InputPadButton.RightShoulder) || Input.GamepadAxis(player, InputPadAxis.RightTrigger) > 0.35f) input |= 64;
            if (Input.GamepadDown(player, InputPadButton.Start)) input |= 128;
            if (Input.GamepadDown(player, InputPadButton.Back)) input |= 256;
        }
    }
    public void Update() { }
    static Vector2 Stick(XrInput? input)
    {
        if (input is not { } hand || !hand.Active) return Vector2.Zero;
        float length = Math.Sqrt(hand.Stick.X * hand.Stick.X + hand.Stick.Y * hand.Stick.Y);
        float scale = length > 0.15f ? Math.Min(1, (length - 0.15f) / 0.85f) / length : 0;
        return new Vector2(hand.Stick.X * scale, hand.Stick.Y * scale);
    }
    static int Bit(int bit) => !immersive && (input & bit) != 0 ? 1 : 0;
    public Vector2 ThumbStickLeft() => immersive ? Stick(left) : new Vector2(Bit(8) - Bit(4), Bit(1) - Bit(2));
    public Vector2 ThumbStickRight() => Vector2.Zero;
    public bool ButtonA() => immersive ? right is { } hand && hand.Active && hand.Primary : Bit(16) != 0;
    public bool ButtonL() => Bit(32) != 0;
    public bool ButtonR() => Bit(64) != 0;
    public float LeftTrigger() => immersive && left is { } hand && hand.Active && hand.Trigger >= 0.05f ? hand.Trigger : 0;
    public float RightTrigger() => immersive && right is { } hand && hand.Active && hand.Trigger >= 0.05f ? hand.Trigger : 0;
    public bool ButtonStart() => immersive ? right is { } r && r.Active && r.Menu || left is { } l && l.Active && l.Primary : Bit(128) != 0;
    public bool ButtonBack() => immersive ? paused && right is { } hand && hand.Active && hand.Secondary : Bit(256) != 0;
}
