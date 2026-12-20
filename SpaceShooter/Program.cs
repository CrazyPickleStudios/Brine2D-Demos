// The entry point and composition root. It configures the window, adds physics and
// post-processing, and registers every game service with the DI container: scoped
// services with AddScoped (one instance per scope) and long-lived ones with
// AddSingleton. Then it registers the scenes and starts on TitleScene.

using Microsoft.Extensions.DependencyInjection;

var builder = GameApplication.CreateBuilder(args);

builder.Configure(options =>
{
    options.Window.Title = "Space Shooter";
    options.Window.Width = DesignResolution.Width;
    options.Window.Height = DesignResolution.Height;
    options.Window.Resizable = true;
});

builder.Services.AddPostProcessing();
builder.Services.AddLetterbox(DesignResolution.Width, DesignResolution.Height);

builder.Services.AddPhysics(opts => opts.Gravity = Vector2.Zero)
    .AddPhysicsLayers(layers =>
    {
        layers.Register("Default", 0);
        layers.Register("Player", 1);
        layers.Register("Enemy", 2);
        layers.Register("PlayerBullet", 3);
        layers.Register("EnemyBullet", 4);
    });

builder.Services.AddScoped<BulletSpawnerService>();
builder.Services.AddScoped<ScoreService>();
builder.Services.AddScoped<ExplosionService>();
builder.Services.AddScoped<FormationManagerService>();
builder.Services.AddScoped<PlayerStateService>();
builder.Services.AddScoped<PlayerLifecycleService>();
builder.Services.AddScoped<WaveDirectorService>();
builder.Services.AddScoped<EnemyBulletSpawnerService>();
builder.Services.AddScoped<CaptureOrbSpawnerService>();

builder.Services.AddSingleton<PlayerActions>();
builder.Services.AddSingleton<IHighScoreStore, FileHighScoreStore>();

builder.AddScene<TitleScene>();
builder.AddScene<GameScene>();

await using var game = builder.Build();
await game.RunAsync<TitleScene>();
