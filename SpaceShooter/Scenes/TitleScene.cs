// The title screen. A scene is a self-contained screen with its own world, UI and
// update loop. This one shows the high score and waits for any key or button, then
// asks the scene manager to load GameScene. It is the first scene started in
// Program.cs.

namespace SpaceShooter.Scenes;

public class TitleScene : Scene
{
    private readonly ISceneManager _sceneManager;
    private readonly IHighScoreStore _highScoreStore;
    private readonly UICanvas _canvas;

    public TitleScene(ISceneManager sceneManager, IHighScoreStore highScoreStore, UICanvas canvas)
    {
        _sceneManager = sceneManager;
        _highScoreStore = highScoreStore;
        _canvas = canvas;
    }

    protected override void OnEnter()
    {
        _canvas.ScreenSize = new Vector2(DesignResolution.Width, DesignResolution.Height); // UICanvas's default factory doesn't yet know about the design resolution

        var highScore = _highScoreStore.Load();

        _canvas.Add(new UILabel("SPACE SHOOTER")
        {
            Anchor = UIAnchor.MiddleCenter,
            AnchorOffset = new Vector2(0, -40),
            Color = Color.White
        });

        _canvas.Add(new UILabel("PRESS ANY KEY TO START")
        {
            Anchor = UIAnchor.MiddleCenter,
            AnchorOffset = new Vector2(0, 20),
            Color = Color.White
        });

        _canvas.Add(new UILabel($"HIGH SCORE: {highScore}")
        {
            Anchor = UIAnchor.MiddleCenter,
            AnchorOffset = new Vector2(0, 80),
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
