// The entry point and composition root. It configures the window, adds letterboxing,
// and registers the game's services with the DI container: scoped services with
// AddScoped (one instance per scene) and long-lived ones with AddSingleton. Then it
// registers the scenes and starts on TitleScene. Snake is grid-based, so it needs
// no physics.

using Microsoft.Extensions.DependencyInjection;
using Snake.Common;
using Snake.Controls;
using Snake.Scenes;
using Snake.Services;

var builder = GameApplication.CreateBuilder(args);

builder.Configure(options =>
{
    options.Window.Title = "Snake";
    options.Window.Width = BoardLayout.Width;
    options.Window.Height = BoardLayout.Height;
    options.Window.Resizable = true;
});

builder.Services.AddPostProcessing();
builder.Services.AddLetterbox(BoardLayout.Width, BoardLayout.Height);

builder.Services.AddScoped<GameSession>();
builder.Services.AddScoped<GameSounds>();
builder.Services.AddSingleton<GameActions>();
builder.Services.AddSingleton<IHighScoreStore, FileHighScoreStore>();

builder.AddScene<TitleScene>();
builder.AddScene<GameScene>();

await using var game = builder.Build();
await game.RunAsync<TitleScene>();
