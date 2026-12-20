// The entry point and composition root. It configures the window, sets up physics
// and letterboxing, registers the game's services with the DI container and then
// starts on the title screen.
//
// Lifetimes are the main thing to get right here:
//   AddSingleton - one instance for the whole run (input bindings, best score).
//   AddScoped    - one instance per scene, so every new game starts clean.

using SpaceRocks.Common;
using SpaceRocks.Controls;
using SpaceRocks.Scenes;
using SpaceRocks.Services;
using Microsoft.Extensions.DependencyInjection;

var builder = GameApplication.CreateBuilder(args);

builder.Configure(options =>
{
    options.Window.Title = "Space Rocks";
    options.Window.Width = DesignResolution.Width;
    options.Window.Height = DesignResolution.Height;
    options.Window.Resizable = true;
});

// The game is laid out for one fixed resolution; the window scales it with black bars.
builder.Services.AddPostProcessing();
builder.Services.AddLetterbox(DesignResolution.Width, DesignResolution.Height);
builder.Services.AddTextureAtlasing(); // for GameSprites

// Space has no gravity.
builder.Services
    .AddPhysics(options => options.Gravity = Vector2.Zero)
    .AddPhysicsLayers(CollisionLayers.Register);

// Live as long as the game.
builder.Services.AddSingleton<GameActions>();
builder.Services.AddSingleton<HighScores>();

// Live as long as one scene.
builder.Services.AddScoped<GameAssets>();
builder.Services.AddScoped<GameSprites>();
builder.Services.AddScoped<GameSession>();
builder.Services.AddScoped<EffectsService>();
builder.Services.AddScoped<RockFactory>();
builder.Services.AddScoped<CombatService>();
builder.Services.AddScoped<ShotFactory>();
builder.Services.AddScoped<ShipFactory>();
builder.Services.AddScoped<SaucerFactory>();

builder.AddScene<TitleScene>();
builder.AddScene<GameScene>();

await using var game = builder.Build();
await game.RunAsync<TitleScene>();
