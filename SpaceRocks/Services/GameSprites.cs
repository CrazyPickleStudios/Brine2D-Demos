// The gameplay art, packed into one texture atlas at load time. The renderer starts
// a new batch whenever the texture changes, so sprites that share a texture are
// cheaper to draw than sprites that each have their own.
//
// The background is not in here: it is large and drawn on its own (see GameAssets).

using SpaceRocks.Components;
using Brine2D.Rendering.TextureAtlas;

namespace SpaceRocks.Services;

public sealed class GameSprites : IDisposable
{
    private static readonly string[] LargeRocks =
    [
        Assets.Images.MeteorBrownBig1, Assets.Images.MeteorBrownBig2,
        Assets.Images.MeteorBrownBig3, Assets.Images.MeteorBrownBig4,
        Assets.Images.MeteorGreyBig1, Assets.Images.MeteorGreyBig2,
        Assets.Images.MeteorGreyBig3, Assets.Images.MeteorGreyBig4,
    ];

    private static readonly string[] MediumRocks =
    [
        Assets.Images.MeteorBrownMed1, Assets.Images.MeteorBrownMed3,
        Assets.Images.MeteorGreyMed1, Assets.Images.MeteorGreyMed2,
    ];

    private static readonly string[] SmallRocks =
    [
        Assets.Images.MeteorBrownSmall1, Assets.Images.MeteorBrownSmall2,
        Assets.Images.MeteorGreySmall1, Assets.Images.MeteorGreySmall2,
    ];

    private readonly ITextureAtlasBuilder _builder;
    private ITextureAtlasCollection? _atlas;

    public GameSprites(ITextureAtlasBuilder builder) => _builder = builder;

    public AtlasRegion Ship => Region(Assets.Images.PlayerShip1Blue);
    public AtlasRegion Flame => Region(Assets.Images.Fire08);
    public AtlasRegion Shield => Region(Assets.Images.Shield3);
    public AtlasRegion LifeIcon => Region(Assets.Images.PlayerLife1Blue);
    public AtlasRegion Saucer => Region(Assets.Images.UfoRed);
    public AtlasRegion PlayerShot => Region(Assets.Images.LaserBlue01);
    public AtlasRegion SaucerShot => Region(Assets.Images.LaserRed01);

    /// <summary>The rock art available for a size. One is picked at random per rock.</summary>
    public AtlasRegion RandomRock(RockSize size)
    {
        var choices = size switch
        {
            RockSize.Large => LargeRocks,
            RockSize.Medium => MediumRocks,
            _ => SmallRocks,
        };

        return Region(choices[Random.Shared.Next(choices.Length)]);
    }

    /// <summary>Packs the atlas. Scenes call this from OnLoadAsync.</summary>
    public async Task LoadAsync(CancellationToken ct)
    {
        string[] paths =
        [
            Assets.Images.PlayerShip1Blue, Assets.Images.Fire08, Assets.Images.Shield3,
            Assets.Images.PlayerLife1Blue, Assets.Images.UfoRed,
            Assets.Images.LaserBlue01, Assets.Images.LaserRed01,
            .. LargeRocks, .. MediumRocks, .. SmallRocks,
        ];

        // Each region is named after its path, so the Assets.* constants look them up.
        foreach (var path in paths)
        {
            _builder.AddTexture(path, name: path);
        }

        // Linear filtering keeps rotated and scaled sprites smooth.
        _atlas = await _builder
            .WithName("Sprites")
            .WithScaleMode(TextureScaleMode.Linear)
            .BuildAsync(ct);
    }

    // The container disposes scoped services with their scene, which frees the texture.
    public void Dispose() => _atlas?.Dispose();

    private AtlasRegion Region(string name) => _atlas!.GetRegion(name);
}

public static class SpriteComponentExtensions
{
    /// <summary>Points a sprite at one image inside an atlas.</summary>
    public static void SetRegion(this SpriteComponent sprite, AtlasRegion region)
    {
        sprite.Texture = region.AtlasTexture;
        sprite.SourceRect = region.SourceRect;
    }
}
