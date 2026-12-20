// Maps raw keys and gamepad inputs to named actions (MoveX, Launch). Game code asks
// "is Launch pressed?" instead of "is Space pressed?", so changing or adding a
// binding only means editing this file. It is registered as a singleton in
// Program.cs and injected wherever input is read.

namespace BrickBreaker.Controls;

public class GameActions
{
    public InputAction MoveX { get; } = new("MoveX",
        new KeyAxisBinding(Key.Right, Key.Left),
        new KeyAxisBinding(Key.D, Key.A),
        new GamepadStickBinding(GamepadStick.Left, GamepadStickAxis.X));

    public InputAction Launch { get; } = new("Launch",
        new KeyBinding(Key.Space),
        new GamepadButtonBinding(GamepadButton.A));
}
