using System.Security.Cryptography;
using System.Text;
using SvoyStil.Api.AiProviders.Interfaces;
using SvoyStil.Api.DTOs;
using SvoyStil.Api.Models;

namespace SvoyStil.Api.AiProviders.Mock;

public sealed class DemoImageUnderstandingProvider : IImageUnderstandingProvider
{
    public string ProviderName => "mock";

    public Task<ImageAnalysisResultDto> AnalyzeClothingImageAsync(byte[] imageBytes, string mimeType, string fileName, CancellationToken ct)
    {
        var lower = fileName.ToLowerInvariant();
        if (lower.Contains("trench") || lower.Contains("coat") || lower.Contains("курт") || lower.Contains("пальт"))
        {
            return Task.FromResult(new ImageAnalysisResultDto(
                "Свободный тренч", "Верхняя одежда", "Бежевый", "Демисезон", "Плотный хлопок", "Оверсайз",
                new() { "Minimalism", "Smart Casual", "Classic" },
                "Распознано в Demo Mode: базовая верхняя одежда спокойного оттенка. Вы можете скорректировать детали.",
                true));
        }
        if (lower.Contains("shoe") || lower.Contains("sneak") || lower.Contains("кед") || lower.Contains("кросс"))
        {
            return Task.FromResult(new ImageAnalysisResultDto(
                "Минималистичные кеды", "Обувь", "Белый", "Весна-Осень", "Гладкая кожа", "Классический",
                new() { "Minimalism", "Casual", "Streetwear" },
                "Распознано в Demo Mode: лаконичная пара обуви на каждый день.",
                true));
        }
        if (lower.Contains("jean") || lower.Contains("pant") || lower.Contains("брюк") || lower.Contains("джинс"))
        {
            return Task.FromResult(new ImageAnalysisResultDto(
                "Прямые брюки / джинсы", "Брюки и джинсы", "Графитовый", "Всесезон", "Плотный хлопок", "Прямой",
                new() { "Casual", "Minimalism", "Smart Casual" },
                "Распознано в Demo Mode: прямой силуэт низа для универсальных сочетаний.",
                true));
        }

        return Task.FromResult(new ImageAnalysisResultDto(
            "Базовый верх свободного кроя", "Футболки и рубашки", "Молочный", "Всесезон", "Хлопок", "Свободный",
            new() { "Minimalism", "Casual" },
            "Распознано в Demo Mode: универсальная базовая вещь. При необходимости поправьте категорию и цвет.",
            true));
    }
}

public sealed class DemoStylistProvider : IStylistProvider
{
    public string ProviderName => "mock";
    public bool IsDemoMode => true;

    public Task<StylistOutfitProposal> GenerateOutfitAsync(
        UserProfile profile,
        IReadOnlyList<WardrobeItem> wardrobe,
        string? prompt,
        string? preferredStyle,
        IReadOnlyList<Guid>? excludeIds,
        CancellationToken ct)
    {
        var query = $"{prompt} {preferredStyle}".ToLowerInvariant();
        var targetStyle = DetectTargetStyle(query, profile);
        var excludeSet = excludeIds?.ToHashSet() ?? new HashSet<Guid>();

        WardrobeItem? Pick(string[] categories)
        {
            var candidates = wardrobe
                .Where(w => categories.Contains(w.Category))
                .OrderByDescending(w => ScoreItem(w, targetStyle, profile, excludeSet))
                .ToList();
            return candidates.FirstOrDefault();
        }

        var top = Pick(new[] { "Футболки и рубашки", "Свитера и худи" });
        var bottom = Pick(new[] { "Брюки и джинсы" });
        var shoes = Pick(new[] { "Обувь" });
        var outer = Pick(new[] { "Верхняя одежда" });
        var acc = Pick(new[] { "Аксессуары" });

        var selected = new List<WardrobeItem>();
        if (outer != null && (!query.Contains("лето") || selected.Count < 3)) selected.Add(outer);
        if (top != null) selected.Add(top);
        if (bottom != null) selected.Add(bottom);
        if (shoes != null) selected.Add(shoes);
        if (acc != null) selected.Add(acc);

        var missing = new List<string>();
        if (top == null) missing.Add("Верх (футболка, рубашка или свитер)");
        if (bottom == null) missing.Add("Низ (брюки или джинсы)");
        if (shoes == null) missing.Add("Обувь");

        var explanation = BuildExplanation(selected, missing, targetStyle, profile);
        var matchScore = missing.Count == 0 ? 94 : Math.Max(68, 90 - missing.Count * 10);

        var proposal = new StylistOutfitProposal(
            Name: BuildTitle(targetStyle, query),
            Description: $"Комплект в направлении {targetStyle}, собранный строго из вещей твоего гардероба (Demo Mode).",
            Style: targetStyle,
            ItemIds: selected.Select(x => x.Id).ToList(),
            CompatibilityExplanation: explanation,
            MatchScore: matchScore,
            MissingCategories: missing
        );

        return Task.FromResult(proposal);
    }

    public async Task<StylistChatReply> ChatAsync(
        UserProfile profile,
        IReadOnlyList<WardrobeItem> wardrobe,
        IReadOnlyList<ChatMessage> history,
        string userMessage,
        CancellationToken ct)
    {
        if (wardrobe.Count == 0)
        {
            return new StylistChatReply(
                "Смотри, в твоём гардеробе пока нет вещей — я не выдумываю одежду из воздуха, а работаю только с тем, что у тебя реально есть. Загрузи хотя бы верх, низ и обувь в разделе «Гардероб», и я сразу соберу персональный комплект!",
                null,
                true);
        }

        var lower = userMessage.ToLowerInvariant();
        if (lower.Contains("почему") && lower.Contains("сочета"))
        {
            return new StylistChatReply(
                "Секрет удачного комплекта — в балансе трёх вещей: пропорций (свободный верх + прямой низ), контраста оттенков (спокойная база + 1 мягкий акцент) и созвучия фактур. Хочешь, разберу конкретный образ из твоих вещей?",
                null,
                true);
        }

        var outfit = await GenerateOutfitAsync(profile, wardrobe, userMessage, null, null, ct);
        var reply = outfit.MissingCategories.Count > 0
            ? $"Я собрал для тебя основу образа «{outfit.Name}» из того, что уже есть в гардеробе. Честно предупрежу: для полной картины не хватает категории — {string.Join(", ", outfit.MissingCategories)}. {outfit.CompatibilityExplanation}"
            : $"Собрал для тебя «{outfit.Name}» из твоих реальных вещей! {outfit.CompatibilityExplanation} Если захочешь сделать комплект спокойнее или заменить любую вещь — просто напиши мне.";

        return new StylistChatReply(reply, outfit, true);
    }

    private static string DetectTargetStyle(string query, UserProfile profile)
    {
        if (query.Contains("streetwear") || query.Contains("стрит") || query.Contains("худи")) return "Streetwear";
        if (query.Contains("элегант") || query.Contains("офис") || query.Contains("делов") || query.Contains("classic")) return "Smart Casual";
        if (query.Contains("old money") || query.Contains("олд мани")) return "Old Money";
        if (query.Contains("прогул") || query.Contains("каждый день") || query.Contains("повседнев")) return "Casual";
        if (query.Contains("новое") || query.Contains("эксперимент")) return "Minimalism";
        return profile.PreferredStyles.FirstOrDefault() ?? "Smart Casual";
    }

    private static int ScoreItem(WardrobeItem item, string targetStyle, UserProfile profile, HashSet<Guid> exclude)
    {
        var score = 10;
        if (item.StyleTags.Any(t => t.Equals(targetStyle, StringComparison.OrdinalIgnoreCase))) score += 25;
        if (profile.FavoriteColors.Any(c => item.Color.Contains(c, StringComparison.OrdinalIgnoreCase))) score += 12;
        if (profile.DislikedColors.Any(c => item.Color.Contains(c, StringComparison.OrdinalIgnoreCase))) score -= 20;
        if (exclude.Contains(item.Id)) score -= 18;
        return score;
    }

    private static string BuildTitle(string style, string query)
    {
        if (query.Contains("прогул")) return $"Образ для прогулки ({style})";
        if (query.Contains("элегант")) return $"Элегантный {style}";
        if (query.Contains("новое")) return $"Свежий микс: {style}";
        return $"Твой {style} на каждый день";
    }

    private static string BuildExplanation(List<WardrobeItem> items, List<string> missing, string style, UserProfile profile)
    {
        if (items.Count == 0)
            return "В гардеробе пока недостаточно вещей для сборки комплекта.";

        var names = string.Join(" + ", items.Select(i => i.Name.ToLowerInvariant()));
        var baseText = $"Смотри, связка ({names}) работает на баланс силуэта и оттенков в духе {style}: " +
            $"спокойная база держит структуру, а посадка «{profile.PreferredFit}» сохраняет ощущение свободы и уверенности без перегруза.";

        if (missing.Count > 0)
            baseText += $" Обрати внимание: в твоём гардеробе сейчас нет категории «{string.Join(", ", missing)}», поэтому я не стал её додумывать.";

        return baseText;
    }
}

public sealed class DemoVirtualTryOnProvider : IVirtualTryOnProvider
{
    public string ProviderName => "mock";
    public bool IsAvailable => false;

    public Task<(string Status, string? ResultUrl, string Message)> GenerateTryOnAsync(
        string userPhotoUrl,
        IReadOnlyList<WardrobeItem> outfitItems,
        CancellationToken ct)
    {
        return Task.FromResult<(string, string?, string)>((
            "UnavailableInDemo",
            null,
            "Виртуальная примерка работает через FASHN VTON API или локальную FASHN VTON 1.5. Сейчас активен Demo Mode (TRYON_PROVIDER=mock) и ключ FASHN_API_KEY не настроен, поэтому генерация примерки недоступна. Все остальные функции AI-стилиста работают полностью."
        ));
    }
}

public sealed class DemoEmbeddingProvider : IEmbeddingProvider
{
    public string ProviderName => "mock";

    public Task<float[]> GetEmbeddingAsync(string text, CancellationToken ct)
    {
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(text.ToLowerInvariant()));
        var vec = new float[16];
        for (int i = 0; i < vec.Length; i++)
            vec[i] = (hash[i] / 255f) * 2f - 1f;
        return Task.FromResult(vec);
    }
}
