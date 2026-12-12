using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Options;
using SvoyStil.Api.AiProviders.Interfaces;
using SvoyStil.Api.AiProviders.Mock;
using SvoyStil.Api.Configuration;
using SvoyStil.Api.DTOs;
using SvoyStil.Api.Models;

namespace SvoyStil.Api.AiProviders.Gemini;

/// <summary>
/// Real Google Gemini REST API provider (generateContent / embedContent).
/// Uses official endpoint: https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent
/// Automatically guards against hallucinated wardrobe IDs by validating returned GUIDs against DB items.
/// </summary>
public sealed class GeminiStylistProvider(
    HttpClient http,
    IOptions<AiProviderOptions> options,
    DemoStylistProvider fallback,
    ILogger<GeminiStylistProvider> logger) : IStylistProvider
{
    private readonly AiProviderOptions _opts = options.Value;
    public string ProviderName => "gemini";
    public bool IsDemoMode => string.IsNullOrWhiteSpace(_opts.GeminiApiKey);

    public async Task<StylistOutfitProposal> GenerateOutfitAsync(
        UserProfile profile,
        IReadOnlyList<WardrobeItem> wardrobe,
        string? prompt,
        string? preferredStyle,
        IReadOnlyList<Guid>? excludeIds,
        CancellationToken ct)
    {
        if (IsDemoMode || wardrobe.Count == 0)
            return await fallback.GenerateOutfitAsync(profile, wardrobe, prompt, preferredStyle, excludeIds, ct);

        var wardrobeJson = JsonSerializer.Serialize(wardrobe.Select(w => new
        {
            w.Id, w.Name, w.Category, w.Color, w.Season, w.Material, w.Fit, w.StyleTags
        }));

        var systemPrompt = """
        Ты персональный AI-стилист «Свой стиль». Архетип: Творец + Герой. Общайся на «ты», дружелюбно, уверенно, без осуждения.
        КРИТИЧЕСКОЕ ПРАВИЛО: используй ТОЛЬКО реальные Id вещей из переданного JSON гардероба. Не придумывай вещи.
        Если не хватает категории (например, обуви), укажи её в missingCategories.
        Верни строго JSON: {"name":"","description":"","style":"","itemIds":["guid"],"compatibilityExplanation":"","matchScore":90,"missingCategories":[]}
        """;

        var userText = $"Профиль: стили={string.Join(",", profile.PreferredStyles)}, любимые цвета={string.Join(",", profile.FavoriteColors)}, нелюбимые={string.Join(",", profile.DislikedColors)}, посадка={profile.PreferredFit}. Запрос: {prompt ?? "Собери гармоничный образ"} (стиль: {preferredStyle ?? "по профилю"}). Гардероб: {wardrobeJson}";

        try
        {
            var url = $"https://generativelanguage.googleapis.com/v1beta/models/{_opts.GeminiModel}:generateContent?key={_opts.GeminiApiKey}";
            var payload = new
            {
                systemInstruction = new { parts = new[] { new { text = systemPrompt } } },
                contents = new[] { new { role = "user", parts = new[] { new { text = userText } } } },
                generationConfig = new { responseMimeType = "application/json", temperature = 0.6 }
            };

            using var resp = await http.PostAsJsonAsync(url, payload, ct);
            resp.EnsureSuccessStatusCode();
            using var doc = await JsonDocument.ParseAsync(await resp.Content.ReadAsStreamAsync(ct), cancellationToken: ct);
            var raw = doc.RootElement.GetProperty("candidates")[0].GetProperty("content").GetProperty("parts")[0].GetProperty("text").GetString();

            var parsed = JsonSerializer.Deserialize<StylistOutfitProposal>(raw ?? "{}", new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            if (parsed == null)
                return await fallback.GenerateOutfitAsync(profile, wardrobe, prompt, preferredStyle, excludeIds, ct);

            // Strict validation: filter only real wardrobe IDs
            var validIds = wardrobe.Select(w => w.Id).ToHashSet();
            var verifiedIds = parsed.ItemIds.Where(id => validIds.Contains(id)).Distinct().ToList();
            if (verifiedIds.Count == 0)
                return await fallback.GenerateOutfitAsync(profile, wardrobe, prompt, preferredStyle, excludeIds, ct);

            return parsed with { ItemIds = verifiedIds };
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Gemini stylist call failed, falling back to DemoStylistProvider.");
            return await fallback.GenerateOutfitAsync(profile, wardrobe, prompt, preferredStyle, excludeIds, ct);
        }
    }

    public async Task<StylistChatReply> ChatAsync(
        UserProfile profile,
        IReadOnlyList<WardrobeItem> wardrobe,
        IReadOnlyList<ChatMessage> history,
        string userMessage,
        CancellationToken ct)
    {
        if (IsDemoMode)
            return await fallback.ChatAsync(profile, wardrobe, history, userMessage, ct);

        var proposal = await GenerateOutfitAsync(profile, wardrobe, userMessage, null, null, ct);
        return new StylistChatReply(
            $"Собрал для тебя «{proposal.Name}»! {proposal.CompatibilityExplanation}",
            proposal,
            false);
    }
}

public sealed class GeminiImageUnderstandingProvider(
    HttpClient http,
    IOptions<AiProviderOptions> options,
    DemoImageUnderstandingProvider fallback,
    ILogger<GeminiImageUnderstandingProvider> logger) : IImageUnderstandingProvider
{
    private readonly AiProviderOptions _opts = options.Value;
    public string ProviderName => "gemini";

    public async Task<ImageAnalysisResultDto> AnalyzeClothingImageAsync(byte[] imageBytes, string mimeType, string fileName, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(_opts.GeminiApiKey))
            return await fallback.AnalyzeClothingImageAsync(imageBytes, mimeType, fileName, ct);

        try
        {
            var url = $"https://generativelanguage.googleapis.com/v1beta/models/{_opts.GeminiModel}:generateContent?key={_opts.GeminiApiKey}";
            var payload = new
            {
                contents = new[]
                {
                    new
                    {
                        parts = new object[]
                        {
                            new { text = """Определи вещь на фото. Верни строго JSON: {"suggestedName":"","category":"Верхняя одежда|Футболки и рубашки|Свитера и худи|Брюки и джинсы|Обувь|Аксессуары","color":"","season":"","material":"","fit":"","styleTags":[""],"description":""}""" },
                            new { inline_data = new { mime_type = mimeType, data = Convert.ToBase64String(imageBytes) } }
                        }
                    }
                },
                generationConfig = new { responseMimeType = "application/json" }
            };

            using var resp = await http.PostAsJsonAsync(url, payload, ct);
            resp.EnsureSuccessStatusCode();
            using var doc = await JsonDocument.ParseAsync(await resp.Content.ReadAsStreamAsync(ct), cancellationToken: ct);
            var raw = doc.RootElement.GetProperty("candidates")[0].GetProperty("content").GetProperty("parts")[0].GetProperty("text").GetString();
            var parsed = JsonSerializer.Deserialize<ImageAnalysisResultDto>(raw ?? "{}", new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            return parsed != null ? parsed with { IsDemoMode = false } : await fallback.AnalyzeClothingImageAsync(imageBytes, mimeType, fileName, ct);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Gemini image analysis failed, using demo fallback.");
            return await fallback.AnalyzeClothingImageAsync(imageBytes, mimeType, fileName, ct);
        }
    }
}
