using Microsoft.EntityFrameworkCore;
using SvoyStil.Api.AiProviders.Adapters;
using SvoyStil.Api.AiProviders.Gemini;
using SvoyStil.Api.AiProviders.Interfaces;
using SvoyStil.Api.AiProviders.Mock;
using SvoyStil.Api.Configuration;
using SvoyStil.Api.Data;
using SvoyStil.Api.Middleware;
using SvoyStil.Api.Repositories;
using SvoyStil.Api.Services;
using SvoyStil.Api.StorageProviders;

var builder = WebApplication.CreateBuilder(args);

// Bind environment variables cleanly over appsettings
builder.Services.Configure<AiProviderOptions>(opts =>
{
    builder.Configuration.GetSection(AiProviderOptions.SectionName).Bind(opts);
    opts.ActiveStylistProvider = Environment.GetEnvironmentVariable("AI_PROVIDER") ?? opts.ActiveStylistProvider;
    opts.ActiveTryOnProvider = Environment.GetEnvironmentVariable("TRYON_PROVIDER") ?? opts.ActiveTryOnProvider;
    opts.GeminiApiKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY") ?? opts.GeminiApiKey;
    opts.GeminiModel = Environment.GetEnvironmentVariable("GEMINI_MODEL") ?? opts.GeminiModel;
    opts.OpenRouterApiKey = Environment.GetEnvironmentVariable("OPENROUTER_API_KEY") ?? opts.OpenRouterApiKey;
    opts.OpenRouterModel = Environment.GetEnvironmentVariable("OPENROUTER_MODEL") ?? opts.OpenRouterModel;
    opts.BigModelApiKey = Environment.GetEnvironmentVariable("BIGMODEL_API_KEY") ?? opts.BigModelApiKey;
    opts.BigModelModel = Environment.GetEnvironmentVariable("BIGMODEL_MODEL") ?? opts.BigModelModel;
    opts.CloudflareAccountId = Environment.GetEnvironmentVariable("CLOUDFLARE_ACCOUNT_ID") ?? opts.CloudflareAccountId;
    opts.CloudflareApiToken = Environment.GetEnvironmentVariable("CLOUDFLARE_API_TOKEN") ?? opts.CloudflareApiToken;
    opts.FashnApiKey = Environment.GetEnvironmentVariable("FASHN_API_KEY") ?? opts.FashnApiKey;
});
builder.Services.Configure<StorageOptions>(builder.Configuration.GetSection(StorageOptions.SectionName));

// Database: SQLite by default, switchable to PostgreSQL via DATABASE_PROVIDER=postgresql
var dbProvider = Environment.GetEnvironmentVariable("DATABASE_PROVIDER") ?? builder.Configuration["Database:Provider"] ?? "sqlite";
var connStr = Environment.GetEnvironmentVariable("CONNECTION_STRING") ?? builder.Configuration["Database:ConnectionString"] ?? "Data Source=svoy_stil.db";

builder.Services.AddDbContext<AppDbContext>(options =>
{
    if (string.Equals(dbProvider, "postgresql", StringComparison.OrdinalIgnoreCase))
        options.UseNpgsql(connStr);
    else
        options.UseSqlite(connStr);
});

// Repositories & Storage
builder.Services.AddScoped<IProfileRepository, ProfileRepository>();
builder.Services.AddScoped<IWardrobeRepository, WardrobeRepository>();
builder.Services.AddScoped<IOutfitRepository, OutfitRepository>();
builder.Services.AddScoped<IChatRepository, ChatRepository>();
builder.Services.AddScoped<ITryOnRepository, TryOnRepository>();
builder.Services.AddScoped<IStorageProvider, LocalFileStorageProvider>();

// AI Providers (independent & swappable)
builder.Services.AddHttpClient();
builder.Services.AddSingleton<DemoStylistProvider>();
builder.Services.AddSingleton<DemoImageUnderstandingProvider>();
builder.Services.AddSingleton<IEmbeddingProvider, DemoEmbeddingProvider>();

var activeProvider = (Environment.GetEnvironmentVariable("AI_PROVIDER") ?? builder.Configuration["AiProviders:ActiveStylistProvider"] ?? "mock").ToLowerInvariant();
switch (activeProvider)
{
    case "gemini":
        builder.Services.AddScoped<IStylistProvider, GeminiStylistProvider>();
        builder.Services.AddScoped<IImageUnderstandingProvider, GeminiImageUnderstandingProvider>();
        break;
    case "openrouter":
        builder.Services.AddScoped<IStylistProvider, OpenRouterStylistProvider>();
        builder.Services.AddScoped<IImageUnderstandingProvider, DemoImageUnderstandingProvider>();
        break;
    case "bigmodel":
        builder.Services.AddScoped<IStylistProvider, BigModelStylistProvider>();
        builder.Services.AddScoped<IImageUnderstandingProvider, DemoImageUnderstandingProvider>();
        break;
    default:
        builder.Services.AddScoped<IStylistProvider, DemoStylistProvider>();
        builder.Services.AddScoped<IImageUnderstandingProvider, DemoImageUnderstandingProvider>();
        break;
}

var activeTryOn = (Environment.GetEnvironmentVariable("TRYON_PROVIDER") ?? builder.Configuration["AiProviders:ActiveTryOnProvider"] ?? "mock").ToLowerInvariant();
if (activeTryOn is "fashn" or "fashn_local")
    builder.Services.AddScoped<IVirtualTryOnProvider, FashnVirtualTryOnProvider>();
else
    builder.Services.AddScoped<IVirtualTryOnProvider, DemoVirtualTryOnProvider>();

// Application Services
builder.Services.AddScoped<ProfileService>();
builder.Services.AddScoped<WardrobeService>();
builder.Services.AddScoped<OutfitService>();
builder.Services.AddScoped<StylistService>();
builder.Services.AddScoped<TryOnService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(opts =>
{
    opts.AddDefaultPolicy(p => p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseCors();
app.UseStaticFiles();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.EnsureCreatedAsync();
    await DbSeeder.SeedAsync(db);
}

app.MapControllers();
app.Run();
