// Maps raw keys and gamepad buttons to named actions (MoveX, Fire). Game code asks
// "is Fire pressed?" instead of "is Space pressed?", so changing or adding a
// binding only means editing this file. It is registered as a singleton in
// Program.cs and injected into PlayerShipBehavior.

namespace SpaceShooter.Player;

public class PlayerActions
{
    public InputActionMap Map { get; }
    public InputAction MoveX { get; }
    public InputAction Fire { get; }

    public PlayerActions()
    {
        Map = new InputActionMap("Player");

        MoveX = new InputAction("MoveX",
            new KeyAxisBinding(Key.Right, Key.Left),
            new GamepadStickBinding(GamepadStick.Left, GamepadStickAxis.X));

        Fire = new InputAction("Fire",
            new KeyBinding(Key.Space),
            new GamepadButtonBinding(GamepadButton.A));

        Map.AddAction(MoveX);
        Map.AddAction(Fire);
    }
}
