using Lub;

// gamepad と XR の controller を合わせた状態 (Y は上が +)。
class PadInput
{
    public float LeftX = 0;
    public float LeftY = 0;
    public float RightX = 0;
    public float RightY = 0;
    public float LeftTrigger = 0;
    public float RightTrigger = 0;
    public bool Up = false;
    public bool Down = false;
    public bool Left = false;
    public bool Right = false;
    public bool Primary = false;
    public bool Secondary = false;
    public bool West = false;
    public bool North = false;
    public bool Start = false;
    public bool Back = false;
    public bool LeftShoulder = false;
    public bool RightShoulder = false;

    public static int DirectionMask(float x, float y, bool up, bool down, bool left, bool right)
    {
        return (up || y > .35f ? 1 : 0) | (down || y < -.35f ? 2 : 0) | (left || x < -.35f ? 4 : 0) | (right || x > .35f ? 8 : 0);
    }

    public int LeftMask() { return DirectionMask(LeftX, LeftY, Up, Down, Left, Right); }
    public int RightMask() { return DirectionMask(RightX, RightY, false, false, false, false); }
    public bool A() { return Primary || RightTrigger > .35f; }
    public bool B() { return Secondary || LeftTrigger > .35f; }
}

// lub のキー名 (Lub.Input.KeyDown に渡す名前) と、押したときに立てる mask の bit。
class KeyBinding
{
    public required string Key;
    public required int Mask;
}

// キーと pad を、ゲームの入力の mask にする。
// キーの割り当ては GameProfile.Controls (lub のキー名と mask の組)、pad の割り当ては GameProfile.PadMask。
// 入力のフォーカスが無いときは何も押していないことにする。
static class GameInput
{
    public static bool Focused()
    {
        return Xr.Active() ? Xr.Focused() : Input.Focused();
    }

    public static int Mask()
    {
        if (!Focused())
            return 0;
        int mask = 0;
        // TODO(tcs): a key is one of the enum Key now
        for (int i = 0; i < GameProfile.Controls.Count; i++)
            if (Input.KeyDown(GameProfile.Controls[i].Key))
                mask |= GameProfile.Controls[i].Mask;
        return mask | GameProfile.PadMask(Pad());
    }

    static float Stronger(float a, float b)
    {
        return Math.Abs(a) >= Math.Abs(b) ? a : b;
    }

    public static PadInput Pad()
    {
        var state = new PadInput { };
        for (int player = 0; player < 4; player++)
        {
            if (!Input.GamepadConnected(player))
                continue;
            state.LeftX = Stronger(state.LeftX, Input.GamepadAxis(player, InputPadAxis.LeftX));
            state.LeftY = Stronger(state.LeftY, -Input.GamepadAxis(player, InputPadAxis.LeftY));
            state.RightX = Stronger(state.RightX, Input.GamepadAxis(player, InputPadAxis.RightX));
            state.RightY = Stronger(state.RightY, -Input.GamepadAxis(player, InputPadAxis.RightY));
            state.LeftTrigger = Math.Max(state.LeftTrigger, Input.GamepadAxis(player, InputPadAxis.LeftTrigger));
            state.RightTrigger = Math.Max(state.RightTrigger, Input.GamepadAxis(player, InputPadAxis.RightTrigger));
            state.Up = state.Up || Input.GamepadDown(player, InputPadButton.DpadUp);
            state.Down = state.Down || Input.GamepadDown(player, InputPadButton.DpadDown);
            state.Left = state.Left || Input.GamepadDown(player, InputPadButton.DpadLeft);
            state.Right = state.Right || Input.GamepadDown(player, InputPadButton.DpadRight);
            state.Primary = state.Primary || Input.GamepadDown(player, InputPadButton.South);
            state.Secondary = state.Secondary || Input.GamepadDown(player, InputPadButton.East);
            state.West = state.West || Input.GamepadDown(player, InputPadButton.West);
            state.North = state.North || Input.GamepadDown(player, InputPadButton.North);
            state.Start = state.Start || Input.GamepadDown(player, InputPadButton.Start);
            state.Back = state.Back || Input.GamepadDown(player, InputPadButton.Back);
            state.LeftShoulder = state.LeftShoulder || Input.GamepadDown(player, InputPadButton.LeftShoulder);
            state.RightShoulder = state.RightShoulder || Input.GamepadDown(player, InputPadButton.RightShoulder);
        }
        // 平面のゲームを XR の中で見せているときも、XR の controller で操作できる
        var lOrNull = Xr.Input(XrHand.Left);
        var rOrNull = Xr.Input(XrHand.Right);
        if (lOrNull is { } l && l.Active)
        {
            state.LeftX = Stronger(state.LeftX, l.Stick.X);
            state.LeftY = Stronger(state.LeftY, l.Stick.Y);
            state.LeftTrigger = Math.Max(state.LeftTrigger, l.Trigger);
            state.Start = state.Start || l.Menu || l.Primary;
            state.Back = state.Back || l.Secondary;
        }
        if (rOrNull is { } r && r.Active)
        {
            state.RightX = Stronger(state.RightX, r.Stick.X);
            state.RightY = Stronger(state.RightY, r.Stick.Y);
            state.RightTrigger = Math.Max(state.RightTrigger, r.Trigger);
            state.Primary = state.Primary || r.Primary;
            state.Secondary = state.Secondary || r.Secondary;
            state.Start = state.Start || r.Menu;
        }
        return state;
    }

    // マウスの位置を、ゲームの 640x480 の座標にする (Scene.View* は Target を映している window の矩形)。
    public static float PointerX()
    {
        var mx = Input.MousePos().X;
        return (mx - Scene.ViewX) * 640 / Math.Max(1, Scene.ViewWidth);
    }

    public static float PointerY()
    {
        var my = Input.MousePos().Y;
        return (my - Scene.ViewY) * 480 / Math.Max(1, Scene.ViewHeight);
    }
}
