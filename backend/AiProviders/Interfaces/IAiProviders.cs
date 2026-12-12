using SvoyStil.Api.DTOs;
using SvoyStil.Api.Models;

namespace SvoyStil.Api.AiProviders.Interfaces;

public sealed record StylistOutfitProposal(
    string Name,
    string Description,
    string Style,
    List<Guid> ItemIds,
    string CompatibilityExplanation,
    int MatchScore,
    List<string> MissingCategories
);

public sealed record StylistChatReply(
    string ReplyText,
    StylistOutfitProposal? ProposedOutfit,
    bool IsDemoMode
);

public interface IImageUnderstandingProvider
{
    string ProviderName { get; }
    Task<ImageAnalysisResultDto> AnalyzeClothingImageAsync(byte[] imageBytes, string mimeType, string fileName, CancellationToken ct);
}

public interface IStylistProvider
{
    string ProviderName { get; }
    bool IsDemoMode { get; }
    Task<StylistOutfitProposal> GenerateOutfitAsync(UserProfile profile, IReadOnlyList<WardrobeItem> wardrobe, string? prompt, string? preferredStyle, IReadOnlyList<Guid>? excludeIds, CancellationToken ct);
    Task<StylistChatReply> ChatAsync(UserProfile profile, IReadOnlyList<WardrobeItem> wardrobe, IReadOnlyList<ChatMessage> history, string userMessage, CancellationToken ct);
}

public interface IVirtualTryOnProvider
{
    string ProviderName { get; }
    bool IsAvailable { get; }
    Task<(string Status, string? ResultUrl, string Message)> GenerateTryOnAsync(string userPhotoUrl, IReadOnlyList<WardrobeItem> outfitItems, CancellationToken ct);
}

public interface IEmbeddingProvider
{
    string ProviderName { get; }
    Task<float[]> GetEmbeddingAsync(string text, CancellationToken ct);
}
