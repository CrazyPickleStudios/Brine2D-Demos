// Maps raw keys and gamepad inputs to named actions. Game code asks "was Up pressed?"
// instead of "was W or the arrow key pressed?", so changing or adding a binding only
// means editing this file. It is registered as a singleton in Program.cs and
// injected wherever input is read.

namespace Snake.Controls;

public class GameActions
{
    /// <summary>Steer up: arrow key, W or d-pad.</summary>
    public InputAction Up { get; } = new("Up",
        new KeyBinding(Key.Up),
        new KeyBinding(Key.W),
        new GamepadButtonBinding(GamepadButton.DPadUp));

    /// <summary>Steer down: arrow key, S or d-pad.</summary>
    public InputAction Down { get; } = new("Down",
        new KeyBinding(Key.Down),
        new KeyBinding(Key.S),
        new GamepadButtonBinding(GamepadButton.DPadDown));

    /// <summary>Steer left: arrow key, A or d-pad.</summary>
    public InputAction Left { get; } = new("Left",
        new KeyBinding(Key.Left),
        new KeyBinding(Key.A),
        new GamepadButtonBinding(GamepadButton.DPadLeft));

    /// <summary>Steer right: arrow key, D or d-pad.</summary>
    public InputAction Right { get; } = new("Right",
        new KeyBinding(Key.Right),
        new KeyBinding(Key.D),
        new GamepadButtonBinding(GamepadButton.DPadRight));

    /// <summary>Pause or resume: P or the Start button.</summary>
    public InputAction Pause { get; } = new("Pause",
        new KeyBinding(Key.P),
        new GamepadButtonBinding(GamepadButton.Start));
}
