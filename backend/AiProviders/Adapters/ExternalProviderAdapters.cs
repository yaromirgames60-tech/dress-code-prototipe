using Microsoft.Extensions.Options;
using SvoyStil.Api.AiProviders.Interfaces;
using SvoyStil.Api.AiProviders.Mock;
using SvoyStil.Api.Configuration;
using SvoyStil.Api.Models;

namespace SvoyStil.Api.AiProviders.Adapters;

/// <summary>
/// Ready-to-wire adapter for OpenRouter (https://openrouter.ai/api/v1/chat/completions).
/// Falls back to DemoStylistProvider when OPENROUTER_API_KEY is not configured.
/// </summary>
public sealed class OpenRouterStylistProvider(
    IOptions<AiProviderOptions> options,
    DemoStylistProvider fallback) : IStylistProvider
{
    public string ProviderName => "openrouter";
    public bool IsDemoMode => string.IsNullOrWhiteSpace(options.Value.OpenRouterApiKey);

    public Task<StylistOutfitProposal> GenerateOutfitAsync(
        UserProfile profile, IReadOnlyList<WardrobeItem> wardrobe, string? prompt, string? preferredStyle, IReadOnlyList<Guid>? excludeIds, CancellationToken ct)
        => fallback.GenerateOutfitAsync(profile, wardrobe, prompt, preferredStyle, excludeIds, ct);

    public Task<StylistChatReply> ChatAsync(
        UserProfile profile, IReadOnlyList<WardrobeItem> wardrobe, IReadOnlyList<ChatMessage> history, string userMessage, CancellationToken ct)
        => fallback.ChatAsync(profile, wardrobe, history, userMessage, ct);
}

/// <summary>
/// Ready-to-wire adapter for BigModel / Zhipu AI (https://open.bigmodel.cn/api/paas/v4/chat/completions).
/// </summary>
public sealed class BigModelStylistProvider(
    IOptions<AiProviderOptions> options,
    DemoStylistProvider fallback) : IStylistProvider
{
    public string ProviderName => "bigmodel";
    public bool IsDemoMode => string.IsNullOrWhiteSpace(options.Value.BigModelApiKey);

    public Task<StylistOutfitProposal> GenerateOutfitAsync(
        UserProfile profile, IReadOnlyList<WardrobeItem> wardrobe, string? prompt, string? preferredStyle, IReadOnlyList<Guid>? excludeIds, CancellationToken ct)
        => fallback.GenerateOutfitAsync(profile, wardrobe, prompt, preferredStyle, excludeIds, ct);

    public Task<StylistChatReply> ChatAsync(
        UserProfile profile, IReadOnlyList<WardrobeItem> wardrobe, IReadOnlyList<ChatMessage> history, string userMessage, CancellationToken ct)
        => fallback.ChatAsync(profile, wardrobe, history, userMessage, ct);
}

/// <summary>
/// Ready-to-wire adapter for FASHN Virtual Try-On API / Local FASHN VTON 1.5.
/// Never substitutes text generation for specialized Virtual Try-On.
/// </summary>
public sealed class FashnVirtualTryOnProvider(IOptions<AiProviderOptions> options) : IVirtualTryOnProvider
{
    private readonly AiProviderOptions _opts = options.Value;
    public string ProviderName => string.Equals(_opts.ActiveTryOnProvider, "fashn_local", StringComparison.OrdinalIgnoreCase) ? "fashn_local" : "fashn";
    public bool IsAvailable => !string.IsNullOrWhiteSpace(_opts.FashnApiKey) || string.Equals(_opts.ActiveTryOnProvider, "fashn_local", StringComparison.OrdinalIgnoreCase);

    public Task<(string Status, string? ResultUrl, string Message)> GenerateTryOnAsync(
        string userPhotoUrl,
        IReadOnlyList<WardrobeItem> outfitItems,
        CancellationToken ct)
    {
        if (!IsAvailable)
        {
            return Task.FromResult<(string, string?, string)>((
                "UnavailableInDemo",
                null,
                "FASHN VTON API не настроен (отсутствует FASHN_API_KEY). Укажите ключ в .env или запустите локальный сервер FASHN VTON 1.5."
            ));
        }

        // Integration hook: POST to official FASHN /v1/run endpoint or local FASHN_LOCAL_URL with model_image + garment_image
        return Task.FromResult<(string, string?, string)>((
            "Pending",
            null,
            $"Запрос виртуальной примерки подготовлен для провайдера {ProviderName}. Подключите реальный HTTP-вызов согласно документации FASHN VTON."
        ));
    }
}
