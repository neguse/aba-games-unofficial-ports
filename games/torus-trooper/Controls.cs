using Lub;
static class FrameControls
{
    static int directions = 0;
    static bool shoot = false;
    static bool charge = false;
    static bool viewPressed = false;
    static bool recenterPressed = false;
    static bool Held(bool held, float value) => value >= (held ? 0.25f : 0.4f);
    public static void Read(GameManager manager, XrInput? leftInput, XrInput? rightInput)
    {
        // つながっていない手は null にする。
        XrInput? left = leftInput is { } l && l.Active ? l : null;
        XrInput? right = rightInput is { } r && r.Active ? r : null;
        bool view = right is { } viewHand && viewHand.StickClick;
        if (view && !viewPressed) TtRender.FirstPerson = !TtRender.FirstPerson;
        viewPressed = view;
        bool recenter = left is { } recenterHand && recenterHand.Secondary;
        if (recenter && !recenterPressed) TtRender.Recenter();
        recenterPressed = recenter;
        int next = 0;
        if (left is { } hand)
        {
            if (Held((directions & PadDir.LEFT) != 0, -hand.Stick.X)) next |= PadDir.LEFT;
            if (Held((directions & PadDir.RIGHT) != 0, hand.Stick.X)) next |= PadDir.RIGHT;
            if (Held((directions & PadDir.UP) != 0, hand.Stick.Y)) next |= PadDir.UP;
            if (Held((directions & PadDir.DOWN) != 0, -hand.Stick.Y)) next |= PadDir.DOWN;
        }
        directions = next;
        shoot = Held(shoot, right is { } shootHand ? shootHand.Trigger : 0);
        charge = Held(charge, left is { } chargeHand ? chargeHand.Trigger : 0);
        bool title = !manager.inGame;
        bool confirm = right is { } confirmHand && confirmHand.Primary;
        bool back = right is { } backHand && backHand.Secondary;
        manager.pad.directions = directions;
        manager.pad.buttons = title || manager.ship.isGameOver
            ? (confirm ? PadButton.A : 0) | (title && back ? PadButton.B : 0)
            : (shoot ? PadButton.A : 0) | (charge ? PadButton.B : 0);
        manager.pad.pause = right is { } menuHand && menuHand.Menu || left is { } pauseHand && pauseHand.Primary;
        manager.pad.escape = !title && manager.inGameState.pauseCnt > 0 && back;
    }
    public static void ReadDesktop(GameManager manager)
    {
        int directions = 0;
        int buttons = 0;
        if (Input.KeyDown(Key.Up) || Input.KeyDown(Key.Keypad8) || Input.KeyDown(Key.Keypad7) || Input.KeyDown(Key.Keypad9) || Input.KeyDown(Key.W)) directions |= PadDir.UP;
        if (Input.KeyDown(Key.Down) || Input.KeyDown(Key.Keypad2) || Input.KeyDown(Key.Keypad1) || Input.KeyDown(Key.Keypad3) || Input.KeyDown(Key.S)) directions |= PadDir.DOWN;
        if (Input.KeyDown(Key.Left) || Input.KeyDown(Key.Keypad4) || Input.KeyDown(Key.Keypad7) || Input.KeyDown(Key.Keypad1) || Input.KeyDown(Key.A)) directions |= PadDir.LEFT;
        if (Input.KeyDown(Key.Right) || Input.KeyDown(Key.Keypad6) || Input.KeyDown(Key.Keypad9) || Input.KeyDown(Key.Keypad3) || Input.KeyDown(Key.D)) directions |= PadDir.RIGHT;
        if (Input.KeyDown(Key.Z) || Input.KeyDown(Key.LeftCtrl) || Input.KeyDown(Key.RightCtrl) || Input.KeyDown(Key.Period)) buttons |= PadButton.A;
        if (Input.KeyDown(Key.X) || Input.KeyDown(Key.LeftAlt) || Input.KeyDown(Key.RightAlt) || Input.KeyDown(Key.LeftShift) || Input.KeyDown(Key.RightShift) || Input.KeyDown(Key.Slash)) buttons |= PadButton.B;
        bool pause = Input.KeyDown(Key.P);
        bool escape = Input.KeyDown(Key.Escape);
        for (int player = 0; player < 4; player++)
        {
            if (!Input.GamepadConnected(player)) continue;
            float x = Input.GamepadAxis(player, InputPadAxis.LeftX);
            float y = Input.GamepadAxis(player, InputPadAxis.LeftY);
            if (y < -0.35f || Input.GamepadDown(player, InputPadButton.DpadUp)) directions |= PadDir.UP;
            if (y > 0.35f || Input.GamepadDown(player, InputPadButton.DpadDown)) directions |= PadDir.DOWN;
            if (x < -0.35f || Input.GamepadDown(player, InputPadButton.DpadLeft)) directions |= PadDir.LEFT;
            if (x > 0.35f || Input.GamepadDown(player, InputPadButton.DpadRight)) directions |= PadDir.RIGHT;
            if (Input.GamepadDown(player, InputPadButton.South) || Input.GamepadAxis(player, InputPadAxis.RightTrigger) > 0.35f) buttons |= PadButton.A;
            if (Input.GamepadDown(player, InputPadButton.East) || Input.GamepadAxis(player, InputPadAxis.LeftTrigger) > 0.35f) buttons |= PadButton.B;
            pause = pause || Input.GamepadDown(player, InputPadButton.Start);
            escape = escape || Input.GamepadDown(player, InputPadButton.Back);
        }
        manager.pad.directions = directions; manager.pad.buttons = buttons;
        manager.pad.pause = pause; manager.pad.escape = escape;
    }
}
