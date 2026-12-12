using System.ComponentModel.DataAnnotations;

namespace SvoyStil.Api.DTOs;

public sealed record UserProfileDto(
    Guid Id,
    string Name,
    int? Height,
    int? Weight,
    List<string> PreferredStyles,
    List<string> FavoriteColors,
    List<string> DislikedColors,
    string PreferredFit,
    string PreferredSilhouettes,
    string Lifestyle,
    List<string> Events,
    string StylePreferences,
    bool AiProcessingConsent,
    bool IsDemoMode,
    string ActiveAiProvider,
    string ActiveTryOnProvider
);

public sealed class UpdateProfileRequest
{
    [Required, MaxLength(120)]
    public string Name { get; set; } = string.Empty;
    [Range(100, 240)]
    public int? Height { get; set; }
    [Range(30, 250)]
    public int? Weight { get; set; }
    public List<string> PreferredStyles { get; set; } = new();
    public List<string> FavoriteColors { get; set; } = new();
    public List<string> DislikedColors { get; set; } = new();
    [MaxLength(80)]
    public string PreferredFit { get; set; } = string.Empty;
    [MaxLength(120)]
    public string PreferredSilhouettes { get; set; } = string.Empty;
    [MaxLength(120)]
    public string Lifestyle { get; set; } = string.Empty;
    public List<string> Events { get; set; } = new();
    [MaxLength(500)]
    public string StylePreferences { get; set; } = string.Empty;
    public bool AiProcessingConsent { get; set; }
}

public sealed record WardrobeItemDto(
    Guid Id,
    string Name,
    string Category,
    string Color,
    string Season,
    string Material,
    string Fit,
    List<string> StyleTags,
    string Description,
    string ImageUrl,
    string ThumbnailUrl,
    DateTime CreatedAt
);

public sealed class CreateWardrobeItemRequest
{
    [Required, MaxLength(160)]
    public string Name { get; set; } = string.Empty;
    [Required, MaxLength(80)]
    public string Category { get; set; } = string.Empty;
    [Required, MaxLength(80)]
    public string Color { get; set; } = string.Empty;
    [MaxLength(80)]
    public string Season { get; set; } = "Демисезон";
    [MaxLength(80)]
    public string Material { get; set; } = "Хлопок";
    [MaxLength(80)]
    public string Fit { get; set; } = "Свободный";
    public List<string> StyleTags { get; set; } = new();
    [MaxLength(500)]
    public string Description { get; set; } = string.Empty;
    public string? ImagePath { get; set; }
}

public sealed record ImageAnalysisResultDto(
    string SuggestedName,
    string Category,
    string Color,
    string Season,
    string Material,
    string Fit,
    List<string> StyleTags,
    string Description,
    bool IsDemoMode
);

public sealed record OutfitDto(
    Guid Id,
    string Name,
    string Description,
    string Style,
    List<Guid> ItemIds,
    List<WardrobeItemDto> Items,
    string CompatibilityExplanation,
    int MatchScore,
    List<string> MissingCategories,
    DateTime CreatedAt,
    bool IsFavorite
);

public sealed class GenerateOutfitRequest
{
    [MaxLength(400)]
    public string? Prompt { get; set; }
    [MaxLength(80)]
    public string? PreferredStyle { get; set; }
    public List<Guid>? ExcludeOutfitItemIds { get; set; }
}

public sealed class StylistChatRequest
{
    [Required, MinLength(1), MaxLength(1200)]
    public string Message { get; set; } = string.Empty;
}

public sealed record ChatMessageDto(
    Guid Id,
    string Role,
    string Content,
    OutfitDto? SuggestedOutfit,
    DateTime CreatedAt,
    bool IsDemoMode
);

public sealed record TryOnResponseDto(
    Guid Id,
    Guid OutfitId,
    string OriginalPhotoUrl,
    string? ResultImageUrl,
    string Status,
    string Message,
    bool IsDemoMode,
    DateTime CreatedAt
);

public sealed record HistoryResponseDto(
    List<OutfitDto> Outfits,
    List<ChatMessageDto> RecentMessages,
    int TotalOutfits,
    int FavoriteCount
);
