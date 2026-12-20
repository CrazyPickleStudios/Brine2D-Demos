// The play session. It owns the SnakeBoard (the rules) and mirrors it into entities
// (the picture): one for the head, one per body segment, one for the food. Each
// frame it reads input, advances the board on a timer and reacts to the outcome. The
// rules live in SnakeBoard, the grid-to-pixel work in GridPositionSystem and the
// score in GameSession, so the scene only coordinates them.

using Snake.Common;
using Snake.Controls;
using Snake.Gameplay;
using Snake.Services;
using Snake.UI;

namespace Snake.Scenes;

public class GameScene : Scene
{
    // The phases of a play session. Ready waits for the first direction, so the snake
    // does not start moving the instant the scene loads.
    private enum GameState
    {
        Ready,
        Playing,
        Paused,
        GameOver
    }

    // How many turns can be queued between steps. Two lets a quick "up, left" make a
    // U-turn that a single remembered key would drop, without letting input pile up.
    private const int MaxQueuedTurns = 2;

    // Stops the key that caused the crash from instantly dismissing the game over screen.
    private const float GameOverInputDelay = 0.75f;

    // On-screen sprite size in pixels. The art is much larger, so it is scaled down by
    // dividing this by each texture's own width (below).
    private const float SpriteSize = 36f;

    private const float AnimalTextureWidth = 128f;

    private const float SquareTextureWidth = 32f;

    private static readonly string[] FoodTextures =
    [
        Assets.Images.AnimalRabbit,
        Assets.Images.AnimalFrog,
        Assets.Images.AnimalChick,
        Assets.Images.AnimalPig,
        Assets.Images.AnimalDuck,
        Assets.Images.AnimalPenguin,
    ];

    private readonly GameSession _session;

    private readonly GameActions _actions;

    private readonly GameSounds _sounds;

    private readonly IAssetLoader _assets;

    private readonly ISceneManager _sceneManager;

    private readonly UICanvas _hud;

    // The rules of the game. The scene mirrors its state into entities.
    private readonly SnakeBoard _board = new(BoardLayout.Columns, BoardLayout.Rows, Random.Shared);

    // Turns the player has asked for that the snake has not made yet, oldest first.
    private readonly Queue<Direction> _queuedTurns = new();

    // Head first, matching SnakeBoard.Segments (minus the head, which has its own entity).
    private readonly List<Entity> _body = [];

    private UILabel _scoreLabel = null!;

    private UILabel _highScoreLabel = null!;

    private UILabel _messageLabel = null!;

    private Entity _head = null!;

    private Entity _food = null!;

    private GameState _state = GameState.Ready;

    // Seconds accumulated towards the next snake step.
    private float _stepTimer;

    // Seconds since the game ended, so the game over screen can ignore input at first.
    private float _gameOverTimer;

    public GameScene(
        GameSession session,
        GameActions actions,
        GameSounds sounds,
        IAssetLoader assets,
        ISceneManager sceneManager,
        UICanvas hud)
    {
        _session = session;
        _actions = actions;
        _sounds = sounds;
        _assets = assets;
        _sceneManager = sceneManager;
        _hud = hud;
    }

    // Load everything the scene needs before OnEnter runs, so the first bite never stutters.
    protected override async Task OnLoadAsync(CancellationToken ct, IProgress<float>? progress = null)
    {
        await _assets.PreloadAsync(_sounds, cancellationToken: ct);
    }

    protected override void OnEnter()
    {
        BuildHud();

        World.AddSystem<BoardRenderSystem>();
        World.AddSystem<GridPositionSystem>();

        // The board starts with the head and two body segments laid out behind it.
        _head = CreateGridEntity("Head", _board.Head, Assets.Images.AnimalSnake, AnimalTextureWidth, orderInLayer: 2);

        for (var i = 1; i < _board.Segments.Count; i++)
        {
            _body.Add(CreateBodySegment(_board.Segments[i]));
        }

        _food = CreateFood();
    }

    protected override void OnUpdate(GameTime gameTime)
    {
        var dt = (float)gameTime.DeltaTime;

        _hud.Update(dt);
        _scoreLabel.Text = $"SCORE: {_session.Score}";
        _highScoreLabel.Text = $"BEST: {_session.HighScore}";

        if (Input.IsKeyPressed(Key.Escape))
        {
            _sceneManager.LoadScene<TitleScene>();

            return;
        }

        switch (_state)
        {
            case GameState.Ready:
                _messageLabel.Text = "PRESS A DIRECTION TO START";

                // Any direction starts the game, even one QueueTurn rejects: pressing
                // "right" while already facing right should just mean "go".
                if (QueueTurns())
                {
                    _state = GameState.Playing;
                }

                break;

            case GameState.Playing:
                _messageLabel.Text = string.Empty;

                if (_actions.Pause.IsPressed(Input))
                {
                    _state = GameState.Paused;
                    Audio.PlaySound(_sounds.Pause.Value);

                    break;
                }

                QueueTurns();
                Advance(dt);

                break;

            case GameState.Paused:
                _messageLabel.Text = "PAUSED";

                if (_actions.Pause.IsPressed(Input))
                {
                    Audio.PlaySound(_sounds.Pause.Value);
                    _state = GameState.Playing;
                }

                break;

            case GameState.GameOver:
                _gameOverTimer += dt;

                if (_gameOverTimer >= GameOverInputDelay
                    && (Input.IsAnyKeyPressed() || Input.IsAnyGamepadButtonPressedOnAny(out _)))
                {
                    _sceneManager.LoadScene<GameScene>();
                }

                break;
        }
    }

    protected override Task OnUnloadAsync(CancellationToken ct)
    {
        _assets.Unload(_sounds);

        return Task.CompletedTask;
    }

    // Collects direction presses as they happen, not just when a step is due, so a
    // quick tap between two steps is never lost. Returns whether any direction was
    // pressed, whether or not it was a legal turn.
    private bool QueueTurns()
    {
        var pressed = false;

        pressed |= TryQueueTurn(_actions.Up, Direction.Up);
        pressed |= TryQueueTurn(_actions.Down, Direction.Down);
        pressed |= TryQueueTurn(_actions.Left, Direction.Left);
        pressed |= TryQueueTurn(_actions.Right, Direction.Right);

        return pressed;
    }

    private bool TryQueueTurn(InputAction action, Direction direction)
    {
        if (!action.IsPressed(Input))
        {
            return false;
        }

        QueueTurn(direction);

        return true;
    }

    private void QueueTurn(Direction direction)
    {
        if (_queuedTurns.Count >= MaxQueuedTurns)
        {
            return;
        }

        // Judge the turn against the last one queued, not the current heading: when
        // "up" is already waiting, a following "down" would be a reversal. (SnakeBoard
        // applies the same rule to the heading when the turn is finally made.)
        var reference = _queuedTurns.Count > 0 ? _queuedTurns.Last() : _board.Heading;

        if (direction == reference || direction == reference.Opposite())
        {
            return;
        }

        _queuedTurns.Enqueue(direction);
    }

    // Steps the board once per StepInterval. Time is accumulated instead of reset so
    // a slow frame doesn't slow the snake down, and the loop catches up if needed.
    private void Advance(float dt)
    {
        _stepTimer += dt;

        while (_stepTimer >= _session.StepInterval && _state == GameState.Playing)
        {
            _stepTimer -= _session.StepInterval;
            Step();
        }
    }

    // Takes one step on the board and brings the entities in line with the result.
    private void Step()
    {
        var direction = _queuedTurns.Count > 0 ? _queuedTurns.Dequeue() : _board.Heading;
        var previousHead = _board.Head;

        if (direction != _board.Heading)
        {
            Audio.PlaySound(_sounds.Turn.Value, volume: 0.4f);
        }

        var outcome = _board.Step(direction);

        switch (outcome)
        {
            case StepOutcome.Moved:
                MoveBody(previousHead);

                break;

            case StepOutcome.Ate:
            case StepOutcome.Won:
                GrowBody(previousHead);
                _session.RecordFoodEaten();
                Audio.PlaySound(_sounds.Eat.Value, volume: 0.7f, pitch: 0.9f + (Random.Shared.NextSingle() * 0.3f));
                _food.Destroy();

                if (outcome == StepOutcome.Won)
                {
                    EndGame("YOU FILLED THE BOARD!", won: true);
                }
                else
                {
                    _food = CreateFood();
                }

                break;

            case StepOutcome.Died:
                // The head stays where it was, and turns red to show what went wrong.
                _head.GetRequiredComponent<SpriteComponent>().Tint = new Color(255, 120, 120);
                EndGame("GAME OVER", won: false);

                break;
        }

        // A dead snake never moved, so only the other outcomes update the head.
        if (outcome is StepOutcome.Moved or StepOutcome.Ate or StepOutcome.Won)
        {
            _head.GetRequiredComponent<GridPositionComponent>().Cell = _board.Head;
        }
    }

    // Moving without growing: instead of shifting every segment one place, the tail
    // entity jumps to where the head just was. The result looks identical, and it
    // costs one move per step however long the snake gets.
    private void MoveBody(GridPoint previousHead)
    {
        var tail = _body[^1];

        _body.RemoveAt(_body.Count - 1);
        tail.GetRequiredComponent<GridPositionComponent>().Cell = previousHead;
        _body.Insert(0, tail);
    }

    // Growing: the tail stays put and a new segment appears where the head just was.
    private void GrowBody(GridPoint previousHead)
        => _body.Insert(0, CreateBodySegment(previousHead));

    private void EndGame(string message, bool won)
    {
        _state = GameState.GameOver;
        _gameOverTimer = 0f;

        var isNewRecord = _session.SaveHighScore();

        _messageLabel.Text = isNewRecord ? $"{message}  NEW BEST!" : message;

        // One sound, not two: a record or a win gets the jingle, anything else the sad note.
        Audio.PlaySound((isNewRecord || won ? _sounds.NewRecord : _sounds.Die).Value);
    }

    private Entity CreateBodySegment(GridPoint cell)
        => CreateGridEntity("Body", cell, Assets.Images.ElementGreenSquareGlossy, SquareTextureWidth, orderInLayer: 1);

    // Picks a random animal for each piece of food, so the board stays interesting.
    private Entity CreateFood()
    {
        var texture = FoodTextures[Random.Shared.Next(FoodTextures.Length)];

        return CreateGridEntity("Food", _board.Food, texture, AnimalTextureWidth, orderInLayer: 1);
    }

    // Every snake piece and the food is a sprite on a grid cell. The transform is set
    // up front too, so a new entity never flashes at the screen origin for a frame
    // before GridPositionSystem places it. OrderInLayer keeps the head above the body.
    private Entity CreateGridEntity(string name, GridPoint cell, string texture, float textureWidth, int orderInLayer)
    {
        var scale = SpriteSize / textureWidth;

        return World.CreateEntity(name)
            .AddComponent<GridPositionComponent>(g => g.Cell = cell)
            .AddComponent<TransformComponent>(t => t.Position = BoardLayout.CellCenter(cell.X, cell.Y))
            .AddComponent<SpriteComponent>(s =>
            {
                s.TexturePath = texture;
                s.Scale = new Vector2(scale, scale);
                s.OrderInLayer = orderInLayer;
            });
    }

    private void BuildHud()
    {
        _hud.ScreenSize = new Vector2(BoardLayout.Width, BoardLayout.Height);

        _scoreLabel = new UILabel("SCORE: 0")
        {
            Anchor = UIAnchor.TopLeft,
            AnchorOffset = new Vector2(16, 28),
            Color = Color.White
        };

        _highScoreLabel = new UILabel("BEST: 0")
        {
            Anchor = UIAnchor.TopRight,
            AnchorOffset = new Vector2(-16, 28),
            Color = Color.White
        };

        // Shared by every state (start prompt, pause, game over), so the scene only
        // has to change its text.
        _messageLabel = new UILabel(string.Empty)
        {
            Anchor = UIAnchor.MiddleCenter,
            Color = Color.White
        };

        _hud.Add(_scoreLabel);
        _hud.Add(_highScoreLabel);
        _hud.Add(_messageLabel);
        World.AddSystem(new UICanvasRenderSystem(_hud));
    }
}
