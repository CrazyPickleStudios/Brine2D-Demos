// Maps keys and gamepad inputs to named actions. Game code asks "is Fire down?"
// instead of "is Space down?", so rebinding only ever means editing this file.

namespace SpaceRocks.Controls;

public class GameActions
{
    public InputAction Turn { get; } = new("Turn",
        new KeyAxisBinding(Key.Right, Key.Left),
        new KeyAxisBinding(Key.D, Key.A),
        new GamepadStickBinding(GamepadStick.Left, GamepadStickAxis.X));

    public InputAction Thrust { get; } = new("Thrust",
        new KeyBinding(Key.Up),
        new KeyBinding(Key.W),
        new GamepadButtonBinding(GamepadButton.A));

    public InputAction Fire { get; } = new("Fire",
        new KeyBinding(Key.Space),
        new GamepadButtonBinding(GamepadButton.X));

    public InputAction Confirm { get; } = new("Confirm",
        new KeyBinding(Key.Enter),
        new GamepadButtonBinding(GamepadButton.Start));

    public InputAction Back { get; } = new("Back",
        new KeyBinding(Key.Escape),
        new GamepadButtonBinding(GamepadButton.Back));
}
