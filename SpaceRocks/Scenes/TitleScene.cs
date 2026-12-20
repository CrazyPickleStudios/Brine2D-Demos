// The title screen: a few rocks drifting behind the instructions. A scene owns its
// world, so these rocks and their physics bodies vanish when the game starts.

using SpaceRocks.Common;
using SpaceRocks.Components;
using SpaceRocks.Controls;
using SpaceRocks.Rendering;
using SpaceRocks.Services;
using SpaceRocks.Systems;
using SpaceRocks.UI;

namespace SpaceRocks.Scenes;

public class TitleScene : Scene
{
    private const int DecorativeRocks = 7;

    private readonly ISceneManager _scenes;
    private readonly IAssetLoader _loader;
    private readonly GameAssets _assets;
    private readonly GameSprites _sprites;
    private readonly GameActions _actions;
    private readonly HighScores _highScores;
    private readonly RockFactory _rocks;
    private readonly UICanvas _canvas;

    private bool _leaving;

    public TitleScene(
        ISceneManager scenes,
        IAssetLoader loader,
        GameAssets assets,
        GameSprites sprites,
        GameActions actions,
        HighScores highScores,
        RockFactory rocks,
        UICanvas canvas)
    {
        _scenes = scenes;
        _loader = loader;
        _assets = assets;
        _sprites = sprites;
        _actions = actions;
        _highScores = highScores;
        _rocks = rocks;
        _canvas = canvas;
    }

    protected override async Task OnLoadAsync(CancellationToken ct, IProgress<float>? progress = null)
    {
        await _loader.PreloadAsync(_assets, cancellationToken: ct);
        await _sprites.LoadAsync(ct);
    }

    protected override void OnEnter()
    {
        World.AddSystem(new StarfieldRenderSystem(_assets));
        World.AddSystem<ScreenWrapSystem>();

        for (var i = 0; i < DecorativeRocks; i++)
        {
            var position = new Vector2(
                Random.Shared.NextSingle() * DesignResolution.Width,
                Random.Shared.NextSingle() * DesignResolution.Height);
            _rocks.Spawn(World, i < 3 ? RockSize.Large : RockSize.Medium, position);
        }

        _canvas.ScreenSize = DesignResolution.Size;
        AddLine("S P A C E   R O C K S", -120f, Color.Yellow);
        AddLine("PRESS ENTER OR START", -30f, Color.White);
        AddLine("TURN: LEFT / RIGHT or A / D", 70f, Color.White);
        AddLine("THRUST: UP or W        FIRE: SPACE", 100f, Color.White);
        AddLine("GAMEPAD: LEFT STICK, A TO THRUST, X TO FIRE", 130f, Color.White);
        AddLine($"BEST: {_highScores.Best}", 200f, Color.Yellow);
        World.AddSystem(new UICanvasRenderSystem(_canvas));
    }

    protected override void OnUpdate(GameTime gameTime)
    {
        _canvas.Update((float)gameTime.DeltaTime);

        if (_leaving)
        {
            return;
        }

        if (_actions.Confirm.IsPressed(Input))
        {
            _leaving = true;
            _scenes.LoadScene<GameScene>(new FadeTransition(0.5f));
        }
        else if (_actions.Back.IsPressed(Input))
        {
            Game.RequestExit();
        }
    }

    protected override Task OnUnloadAsync(CancellationToken ct)
    {
        _loader.Unload(_assets);
        return Task.CompletedTask;
    }

    private void AddLine(string text, float offsetY, Color color)
    {
        _canvas.Add(new UILabel(text)
        {
            Anchor = UIAnchor.MiddleCenter,
            AnchorOffset = new Vector2(0f, offsetY),
            Color = color
        });
    }
}
