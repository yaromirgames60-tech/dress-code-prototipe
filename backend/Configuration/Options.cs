namespace SvoyStil.Api.Configuration;

public sealed class AiProviderOptions
{
    public const string SectionName = "AiProviders";

    public string ActiveStylistProvider { get; set; } = "mock";
    public string ActiveTryOnProvider { get; set; } = "mock";

    public string? GeminiApiKey { get; set; }
    public string GeminiModel { get; set; } = "gemini-2.5-flash";

    public string? OpenRouterApiKey { get; set; }
    public string OpenRouterModel { get; set; } = "google/gemini-2.5-flash";

    public string? BigModelApiKey { get; set; }
    public string BigModelModel { get; set; } = "glm-4v-flash";

    public string? CloudflareAccountId { get; set; }
    public string? CloudflareApiToken { get; set; }

    public string? FashnApiKey { get; set; }
    public string FashnLocalUrl { get; set; } = "http://localhost:8005/try-on";

    public bool IsDemoMode =>
        string.Equals(ActiveStylistProvider, "mock", StringComparison.OrdinalIgnoreCase)
        || (string.Equals(ActiveStylistProvider, "gemini", StringComparison.OrdinalIgnoreCase) && string.IsNullOrWhiteSpace(GeminiApiKey))
        || (string.Equals(ActiveStylistProvider, "openrouter", StringComparison.OrdinalIgnoreCase) && string.IsNullOrWhiteSpace(OpenRouterApiKey))
        || (string.Equals(ActiveStylistProvider, "bigmodel", StringComparison.OrdinalIgnoreCase) && string.IsNullOrWhiteSpace(BigModelApiKey));
}

public sealed class StorageOptions
{
    public const string SectionName = "Storage";

    public string Provider { get; set; } = "local";
    public string LocalRootPath { get; set; } = "wwwroot/uploads";
    public long MaxFileSizeBytes { get; set; } = 8 * 1024 * 1024;
    public string? S3Bucket { get; set; }
    public string? S3Region { get; set; }
    public string? S3Endpoint { get; set; }
}
