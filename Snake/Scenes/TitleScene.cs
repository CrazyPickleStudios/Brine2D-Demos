// The title screen. A scene is a self-contained screen with its own world, UI and
// update loop. This one shows the controls and the high score, waits for any key or
// button, then asks the scene manager to load GameScene. It is the first scene
// started in Program.cs.

using Snake.Common;
using Snake.Services;
using Snake.UI;

namespace Snake.Scenes;

public class TitleScene : Scene
{
    private readonly ISceneManager _sceneManager;
    private readonly IHighScoreStore _highScores;
    private readonly UICanvas _canvas;

    public TitleScene(ISceneManager sceneManager, IHighScoreStore highScores, UICanvas canvas)
    {
        _sceneManager = sceneManager;
        _highScores = highScores;
        _canvas = canvas;
    }

    protected override void OnEnter()
    {
        // UICanvas doesn't know about the letterboxed design resolution on its own.
        _canvas.ScreenSize = new Vector2(BoardLayout.Width, BoardLayout.Height);

        _canvas.Add(new UILabel("SNAKE")
        {
            Anchor = UIAnchor.MiddleCenter,
            AnchorOffset = new Vector2(0, -80),
            Color = Color.White
        });

        _canvas.Add(new UILabel($"HIGH SCORE: {_highScores.Load()}")
        {
            Anchor = UIAnchor.MiddleCenter,
            AnchorOffset = new Vector2(0, -20),
            Color = Color.White
        });

        _canvas.Add(new UILabel("PRESS ANY KEY TO START")
        {
            Anchor = UIAnchor.MiddleCenter,
            AnchorOffset = new Vector2(0, 40),
            Color = Color.White
        });

        _canvas.Add(new UILabel("MOVE: ARROWS / WASD     PAUSE: P     TITLE: ESC")
        {
            Anchor = UIAnchor.BottomCenter,
            AnchorOffset = new Vector2(0, -24),
            Color = Color.White
        });

        World.AddSystem(new UICanvasRenderSystem(_canvas));
    }

    protected override void OnUpdate(GameTime gameTime)
    {
        _canvas.Update((float)gameTime.DeltaTime);

        if (Input.IsAnyKeyPressed() || Input.IsAnyGamepadButtonPressedOnAny(out _))
        {
            _sceneManager.LoadScene<GameScene>();
        }
    }
}
