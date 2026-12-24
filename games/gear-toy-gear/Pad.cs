using Lub;
class Pad
{
    static readonly List<Key> keys = [ Key.W, Key.S, Key.A, Key.D, Key.Up, Key.Keypad8, Key.Down, Key.Keypad2, Key.Left, Key.Keypad4, Key.Right, Key.Keypad6,
        Key.Z, Key.M, Key.X, Key.Comma, Key.C, Key.Period, Key.V, Key.Slash, Key.Q, Key.E, Key.F1, Key.P, Key.Escape ];
    static readonly List<int> bits = [ 1, 2, 4, 8, 16, 16, 32, 32, 64, 64, 128, 128,
        256, 256, 512, 512, 1024, 1024, 2048, 2048, 4096, 8192, 16384, 16384, 32768 ];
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
            float lx = Input.GamepadAxis(player, InputPadAxis.LeftX);
            float ly = Input.GamepadAxis(player, InputPadAxis.LeftY);
            float rx = Input.GamepadAxis(player, InputPadAxis.RightX);
            float ry = Input.GamepadAxis(player, InputPadAxis.RightY);
            if (ly < -0.35f || Input.GamepadDown(player, InputPadButton.DpadUp)) input |= 1;
            if (ly > 0.35f || Input.GamepadDown(player, InputPadButton.DpadDown)) input |= 2;
            if (lx < -0.35f || Input.GamepadDown(player, InputPadButton.DpadLeft)) input |= 4;
            if (lx > 0.35f || Input.GamepadDown(player, InputPadButton.DpadRight)) input |= 8;
            if (ry < -0.35f) input |= 16;
            if (ry > 0.35f) input |= 32;
            if (rx < -0.35f) input |= 64;
            if (rx > 0.35f) input |= 128;
            if (Input.GamepadDown(player, InputPadButton.South)) input |= 256;
            if (Input.GamepadDown(player, InputPadButton.East)) input |= 512;
            if (Input.GamepadDown(player, InputPadButton.LeftShoulder)) input |= 1024;
            if (Input.GamepadDown(player, InputPadButton.RightShoulder)) input |= 2048;
            if (Input.GamepadAxis(player, InputPadAxis.LeftTrigger) > 0.35f) input |= 4096;
            if (Input.GamepadAxis(player, InputPadAxis.RightTrigger) > 0.35f) input |= 8192;
            if (Input.GamepadDown(player, InputPadButton.Start)) input |= 16384;
            if (Input.GamepadDown(player, InputPadButton.Back)) input |= 32768;
        }
    }
    public void Update() { }
    public void SetGamePadPlayerIndex(int index) { }
    public int CheckGameStartPressed() => ButtonAny() || !immersive && ButtonStart() ? 4 : -1;
    static Vector2 Stick(XrInput? input)
    {
        if (input is not { } hand || !hand.Active) return Vector2.Zero;
        float length = Math.Sqrt(hand.Stick.X * hand.Stick.X + hand.Stick.Y * hand.Stick.Y);
        float scale = length > 0.15f ? Math.Min(1, (length - 0.15f) / 0.85f) / length : 0;
        return new Vector2(hand.Stick.X * scale, hand.Stick.Y * scale);
    }
    static int Bit(int bit) => !immersive && (input & bit) != 0 ? 1 : 0;
    public Vector2 ThumbStickLeft() => immersive ? Stick(left) : new Vector2(Bit(8) - Bit(4), Bit(1) - Bit(2));
    public Vector2 ThumbStickRight() => new Vector2(Bit(128) - Bit(64), Bit(16) - Bit(32));
    public bool ButtonA() => Bit(256) != 0;
    public bool ButtonB() => Bit(512) != 0;
    public bool ButtonL() => Bit(1024) != 0;
    public bool ButtonR() => Bit(2048) != 0;
    public bool ButtonAny() => immersive ? right is { } hand && hand.Active && hand.Primary : (input & 3840) != 0;
    public float LeftTrigger() => immersive ? (left is { } hand && hand.Active && hand.Trigger >= 0.05f ? hand.Trigger : 0) : Bit(4096);
    public float RightTrigger() => immersive ? (right is { } hand && hand.Active && hand.Trigger >= 0.05f ? hand.Trigger : 0) : Bit(8192);
    public bool ButtonStart() => immersive ? right is { } r && r.Active && r.Menu || left is { } l && l.Active && l.Primary : Bit(16384) != 0;
    public bool ButtonBack() => immersive ? paused && right is { } hand && hand.Active && hand.Secondary : Bit(32768) != 0;
}
