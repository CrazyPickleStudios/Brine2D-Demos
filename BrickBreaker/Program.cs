// The entry point and composition root. It configures the window, adds physics and
// letterboxing, and registers the game's services with the DI container: scoped
// services with AddScoped (one instance per scene) and long-lived ones with
// AddSingleton. Then it registers the scenes and starts on TitleScene.

using BrickBreaker.Common;
using BrickBreaker.Controls;
using BrickBreaker.Scenes;
using BrickBreaker.Services;
using Microsoft.Extensions.DependencyInjection;

var builder = GameApplication.CreateBuilder(args);

builder.Configure(options =>
{
    options.Window.Title = "Brick Breaker";
    options.Window.Width = DesignResolution.Width;
    options.Window.Height = DesignResolution.Height;
    options.Window.Resizable = true;
});

builder.Services.AddPostProcessing();
builder.Services.AddLetterbox(DesignResolution.Width, DesignResolution.Height);

// No gravity: the ball only moves because we launch it and things bounce it back.
builder.Services.AddPhysics(options => options.Gravity = Vector2.Zero);

builder.Services.AddScoped<GameSession>();
builder.Services.AddScoped<GameSounds>();
builder.Services.AddSingleton<GameActions>();

builder.AddScene<TitleScene>();
builder.AddScene<GameScene>();

await using var game = builder.Build();
await game.RunAsync<TitleScene>();
