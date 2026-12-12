using Microsoft.Extensions.Options;
using SvoyStil.Api.AiProviders.Interfaces;
using SvoyStil.Api.Configuration;
using SvoyStil.Api.DTOs;
using SvoyStil.Api.Models;
using SvoyStil.Api.Repositories;
using SvoyStil.Api.StorageProviders;

namespace SvoyStil.Api.Services;

public sealed class ProfileService(
    IProfileRepository profiles,
    IOptions<AiProviderOptions> aiOpts)
{
    public async Task<UserProfileDto> GetAsync(CancellationToken ct)
    {
        var p = await profiles.GetDefaultAsync(ct);
        return ToDto(p, aiOpts.Value);
    }

    public async Task<UserProfileDto> UpdateAsync(UpdateProfileRequest req, CancellationToken ct)
    {
        var p = await profiles.GetDefaultAsync(ct);
        p.Name = req.Name.Trim();
        p.Height = req.Height;
        p.Weight = req.Weight;
        p.PreferredStyles = req.PreferredStyles.Distinct().ToList();
        p.FavoriteColors = req.FavoriteColors.Distinct().ToList();
        p.DislikedColors = req.DislikedColors.Distinct().ToList();
        p.PreferredFit = req.PreferredFit;
        p.PreferredSilhouettes = req.PreferredSilhouettes;
        p.Lifestyle = req.Lifestyle;
        p.Events = req.Events.Distinct().ToList();
        p.StylePreferences = req.StylePreferences;
        p.AiProcessingConsent = req.AiProcessingConsent;
        p.UpdatedAt = DateTime.UtcNow;

        await profiles.SaveChangesAsync(ct);
        return ToDto(p, aiOpts.Value);
    }

    private static UserProfileDto ToDto(UserProfile p, AiProviderOptions opts) => new(
        p.Id, p.Name, p.Height, p.Weight, p.PreferredStyles, p.FavoriteColors, p.DislikedColors,
        p.PreferredFit, p.PreferredSilhouettes, p.Lifestyle, p.Events, p.StylePreferences,
        p.AiProcessingConsent, opts.IsDemoMode, opts.ActiveStylistProvider, opts.ActiveTryOnProvider);
}

public sealed class WardrobeService(
    IProfileRepository profiles,
    IWardrobeRepository wardrobe,
    IStorageProvider storage,
    IImageUnderstandingProvider imageAi)
{
    public async Task<List<WardrobeItemDto>> ListAsync(string? category, CancellationToken ct)
    {
        var user = await profiles.GetDefaultAsync(ct);
        var items = await wardrobe.GetAllByUserAsync(user.Id, category, ct);
        return items.Select(ToDto).ToList();
    }

    public async Task<WardrobeItemDto> CreateAsync(CreateWardrobeItemRequest req, IFormFile? image, CancellationToken ct)
    {
        var user = await profiles.GetDefaultAsync(ct);
        string origUrl = req.ImagePath ?? "/demo/shirt_white.jpg";
        string thumbUrl = origUrl;

        if (image != null)
        {
            var stored = await storage.SaveImageAsync(image, "wardrobe", ct);
            origUrl = stored.OriginalUrl;
            thumbUrl = stored.ThumbnailUrl;
        }

        var item = new WardrobeItem
        {
            UserId = user.Id,
            Name = req.Name.Trim(),
            Category = req.Category,
            Color = req.Color,
            Season = req.Season,
            Material = req.Material,
            Fit = req.Fit,
            StyleTags = req.StyleTags.Distinct().ToList(),
            Description = req.Description,
            ImagePath = origUrl,
            ThumbnailPath = thumbUrl
        };

        await wardrobe.AddAsync(item, ct);
        return ToDto(item);
    }

    public async Task<WardrobeItemDto?> UpdateAsync(Guid id, CreateWardrobeItemRequest req, CancellationToken ct)
    {
        var item = await wardrobe.GetByIdAsync(id, ct);
        if (item == null) return null;

        item.Name = req.Name.Trim();
        item.Category = req.Category;
        item.Color = req.Color;
        item.Season = req.Season;
        item.Material = req.Material;
        item.Fit = req.Fit;
        item.StyleTags = req.StyleTags.Distinct().ToList();
        item.Description = req.Description;

        await wardrobe.SaveChangesAsync(ct);
        return ToDto(item);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken ct)
    {
        var item = await wardrobe.GetByIdAsync(id, ct);
        if (item == null) return false;

        await storage.DeleteAsync(item.ImagePath, ct);
        if (!string.IsNullOrWhiteSpace(item.ThumbnailPath))
            await storage.DeleteAsync(item.ThumbnailPath, ct);

        await wardrobe.DeleteAsync(item, ct);
        return true;
    }

    public async Task<ImageAnalysisResultDto> AnalyzeImageAsync(IFormFile file, CancellationToken ct)
    {
        if (file == null || file.Length == 0)
            throw new ArgumentException("Загрузите фотографию одежды для анализа.");

        using var ms = new MemoryStream();
        await file.CopyToAsync(ms, ct);
        return await imageAi.AnalyzeClothingImageAsync(ms.ToArray(), file.ContentType, file.FileName, ct);
    }

    public static WardrobeItemDto ToDto(WardrobeItem x) => new(
        x.Id, x.Name, x.Category, x.Color, x.Season, x.Material, x.Fit,
        x.StyleTags, x.Description, x.ImagePath, x.ThumbnailPath ?? x.ImagePath, x.CreatedAt);
}

public sealed class OutfitService(
    IProfileRepository profiles,
    IWardrobeRepository wardrobe,
    IOutfitRepository outfits,
    IStylistProvider stylist)
{
    public async Task<List<OutfitDto>> ListAsync(bool favoritesOnly, CancellationToken ct)
    {
        var user = await profiles.GetDefaultAsync(ct);
        var items = await wardrobe.GetAllByUserAsync(user.Id, null, ct);
        var list = await outfits.GetAllByUserAsync(user.Id, favoritesOnly, ct);
        return list.Select(o => Hydrate(o, items)).ToList();
    }

    public async Task<OutfitDto?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        var outfit = await outfits.GetByIdAsync(id, ct);
        if (outfit == null) return null;
        var items = await wardrobe.GetAllByUserAsync(outfit.UserId, null, ct);
        return Hydrate(outfit, items);
    }

    public async Task<OutfitDto> GenerateAsync(GenerateOutfitRequest req, CancellationToken ct)
    {
        var user = await profiles.GetDefaultAsync(ct);
        var items = await wardrobe.GetAllByUserAsync(user.Id, null, ct);
        if (items.Count == 0)
            throw new InvalidOperationException("Добавь хотя бы одну вещь в гардероб, чтобы собрать комплект.");

        var proposal = await stylist.GenerateOutfitAsync(user, items, req.Prompt, req.PreferredStyle, req.ExcludeOutfitItemIds, ct);

        // Enforce strict real-ID invariant
        var validIds = items.Select(x => x.Id).ToHashSet();
        var verifiedIds = proposal.ItemIds.Where(id => validIds.Contains(id)).Distinct().ToList();

        var entity = new Outfit
        {
            UserId = user.Id,
            Name = proposal.Name,
            Description = proposal.Description,
            Style = proposal.Style,
            ItemIds = verifiedIds,
            CompatibilityExplanation = proposal.CompatibilityExplanation,
            MatchScore = proposal.MatchScore,
            MissingCategories = proposal.MissingCategories,
            IsFavorite = false
        };

        await outfits.AddAsync(entity, ct);
        return Hydrate(entity, items);
    }

    public async Task<OutfitDto?> ToggleFavoriteAsync(Guid id, CancellationToken ct)
    {
        var outfit = await outfits.GetByIdAsync(id, ct);
        if (outfit == null) return null;
        outfit.IsFavorite = !outfit.IsFavorite;
        await outfits.SaveChangesAsync(ct);
        var items = await wardrobe.GetAllByUserAsync(outfit.UserId, null, ct);
        return Hydrate(outfit, items);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken ct)
    {
        var outfit = await outfits.GetByIdAsync(id, ct);
        if (outfit == null) return false;
        await outfits.DeleteAsync(outfit, ct);
        return true;
    }

    public static OutfitDto Hydrate(Outfit o, IReadOnlyList<WardrobeItem> wardrobeItems)
    {
        var map = wardrobeItems.ToDictionary(x => x.Id);
        var matched = o.ItemIds.Where(map.ContainsKey).Select(id => WardrobeService.ToDto(map[id])).ToList();
        return new OutfitDto(o.Id, o.Name, o.Description, o.Style, o.ItemIds, matched,
            o.CompatibilityExplanation, o.MatchScore, o.MissingCategories, o.CreatedAt, o.IsFavorite);
    }
}

public sealed class StylistService(
    IProfileRepository profiles,
    IWardrobeRepository wardrobe,
    IOutfitRepository outfits,
    IChatRepository chats,
    IStylistProvider stylist)
{
    public async Task<List<ChatMessageDto>> GetHistoryAsync(CancellationToken ct)
    {
        var user = await profiles.GetDefaultAsync(ct);
        var items = await wardrobe.GetAllByUserAsync(user.Id, null, ct);
        var allOutfits = (await outfits.GetAllByUserAsync(user.Id, false, ct)).ToDictionary(x => x.Id);
        var msgs = await chats.GetRecentAsync(user.Id, 40, ct);

        return msgs.Select(m => new ChatMessageDto(
            m.Id, m.Role, m.Content,
            m.SuggestedOutfitId.HasValue && allOutfits.TryGetValue(m.SuggestedOutfitId.Value, out var o) ? OutfitService.Hydrate(o, items) : null,
            m.CreatedAt, stylist.IsDemoMode)).ToList();
    }

    public async Task<ChatMessageDto> SendMessageAsync(StylistChatRequest req, CancellationToken ct)
    {
        var user = await profiles.GetDefaultAsync(ct);
        var items = await wardrobe.GetAllByUserAsync(user.Id, null, ct);
        var history = await chats.GetRecentAsync(user.Id, 12, ct);

        var userMsg = new ChatMessage { UserId = user.Id, Role = "user", Content = req.Message.Trim() };
        await chats.AddAsync(userMsg, ct);

        var reply = await stylist.ChatAsync(user, items, history, req.Message.Trim(), ct);
        OutfitDto? savedOutfitDto = null;
        Guid? savedOutfitId = null;

        if (reply.ProposedOutfit != null && reply.ProposedOutfit.ItemIds.Count > 0)
        {
            var validIds = items.Select(x => x.Id).ToHashSet();
            var verifiedIds = reply.ProposedOutfit.ItemIds.Where(id => validIds.Contains(id)).Distinct().ToList();
            if (verifiedIds.Count > 0)
            {
                var outfitEntity = new Outfit
                {
                    UserId = user.Id,
                    Name = reply.ProposedOutfit.Name,
                    Description = reply.ProposedOutfit.Description,
                    Style = reply.ProposedOutfit.Style,
                    ItemIds = verifiedIds,
                    CompatibilityExplanation = reply.ProposedOutfit.CompatibilityExplanation,
                    MatchScore = reply.ProposedOutfit.MatchScore,
                    MissingCategories = reply.ProposedOutfit.MissingCategories
                };
                await outfits.AddAsync(outfitEntity, ct);
                savedOutfitId = outfitEntity.Id;
                savedOutfitDto = OutfitService.Hydrate(outfitEntity, items);
            }
        }

        var assistantMsg = new ChatMessage
        {
            UserId = user.Id,
            Role = "assistant",
            Content = reply.ReplyText,
            SuggestedOutfitId = savedOutfitId
        };
        await chats.AddAsync(assistantMsg, ct);

        return new ChatMessageDto(assistantMsg.Id, assistantMsg.Role, assistantMsg.Content, savedOutfitDto, assistantMsg.CreatedAt, reply.IsDemoMode);
    }
}

public sealed class TryOnService(
    IProfileRepository profiles,
    IWardrobeRepository wardrobe,
    IOutfitRepository outfits,
    ITryOnRepository tryOns,
    IStorageProvider storage,
    IVirtualTryOnProvider tryOnProvider)
{
    public async Task<TryOnResponseDto> RunTryOnAsync(Guid outfitId, IFormFile userPhoto, bool consentGiven, CancellationToken ct)
    {
        if (!consentGiven)
            throw new ArgumentException("Необходимо подтвердить согласие на обработку фотографии перед отправкой в сервис примерки.");

        var user = await profiles.GetDefaultAsync(ct);
        var outfit = await outfits.GetByIdAsync(outfitId, ct)
            ?? throw new KeyNotFoundException("Выбранный комплект не найден.");

        var stored = await storage.SaveImageAsync(userPhoto, "tryon", ct);
        var allItems = await wardrobe.GetAllByUserAsync(user.Id, null, ct);
        var outfitItems = allItems.Where(i => outfit.ItemIds.Contains(i.Id)).ToList();

        var (status, resultUrl, message) = await tryOnProvider.GenerateTryOnAsync(stored.OriginalUrl, outfitItems, ct);

        var record = new TryOnResult
        {
            UserId = user.Id,
            OutfitId = outfit.Id,
            OriginalPhotoPath = stored.OriginalUrl,
            ResultImagePath = resultUrl,
            Status = status,
            Message = message
        };
        await tryOns.AddAsync(record, ct);

        return new TryOnResponseDto(record.Id, record.OutfitId, record.OriginalPhotoPath, record.ResultImagePath,
            record.Status, message, !tryOnProvider.IsAvailable, record.CreatedAt);
    }
}
