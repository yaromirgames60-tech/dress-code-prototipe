using System.ComponentModel.DataAnnotations;

namespace SvoyStil.Api.Models;

public sealed class UserProfile
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    [MaxLength(120)]
    public string Name { get; set; } = "Алиса";
    public int? Height { get; set; }
    public int? Weight { get; set; }
    public List<string> PreferredStyles { get; set; } = new() { "Minimalism", "Smart Casual" };
    public List<string> FavoriteColors { get; set; } = new() { "Молочный", "Графитовый", "Бежевый", "Пыльно-розовый" };
    public List<string> DislikedColors { get; set; } = new() { "Неоново-зелёный" };
    [MaxLength(80)]
    public string PreferredFit { get; set; } = "Свободная (Relaxed)";
    [MaxLength(120)]
    public string PreferredSilhouettes { get; set; } = "Прямой и расслабленный";
    [MaxLength(120)]
    public string Lifestyle { get; set; } = "Гибридная работа, прогулки и встречи в городе";
    public List<string> Events { get; set; } = new() { "Работа и встречи", "Прогулки", "Кафе и выставки" };
    [MaxLength(500)]
    public string StylePreferences { get; set; } = "Люблю комфорт, чистые линии и один спокойный цветовой акцент.";
    public bool AiProcessingConsent { get; set; } = false;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<WardrobeItem> WardrobeItems { get; set; } = new List<WardrobeItem>();
    public ICollection<Outfit> Outfits { get; set; } = new List<Outfit>();
    public ICollection<ChatMessage> ChatMessages { get; set; } = new List<ChatMessage>();
    public ICollection<TryOnResult> TryOnResults { get; set; } = new List<TryOnResult>();
}

public sealed class WardrobeItem
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    [MaxLength(400)]
    public string ImagePath { get; set; } = string.Empty;
    [MaxLength(400)]
    public string? ThumbnailPath { get; set; }
    [MaxLength(160)]
    public string Name { get; set; } = string.Empty;
    [MaxLength(80)]
    public string Category { get; set; } = string.Empty;
    [MaxLength(80)]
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
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public UserProfile? User { get; set; }
}

public sealed class Outfit
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    [MaxLength(180)]
    public string Name { get; set; } = string.Empty;
    [MaxLength(500)]
    public string Description { get; set; } = string.Empty;
    [MaxLength(80)]
    public string Style { get; set; } = string.Empty;
    public List<Guid> ItemIds { get; set; } = new();
    [MaxLength(1500)]
    public string CompatibilityExplanation { get; set; } = string.Empty;
    public int MatchScore { get; set; } = 92;
    public List<string> MissingCategories { get; set; } = new();
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsFavorite { get; set; }

    public UserProfile? User { get; set; }
    public ICollection<TryOnResult> TryOnResults { get; set; } = new List<TryOnResult>();
}

public sealed class ChatMessage
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    [MaxLength(24)]
    public string Role { get; set; } = "user"; // user | assistant
    [MaxLength(4000)]
    public string Content { get; set; } = string.Empty;
    public Guid? SuggestedOutfitId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public UserProfile? User { get; set; }
}

public sealed class TryOnResult
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public Guid OutfitId { get; set; }
    [MaxLength(400)]
    public string OriginalPhotoPath { get; set; } = string.Empty;
    [MaxLength(400)]
    public string? ResultImagePath { get; set; }
    [MaxLength(40)]
    public string Status { get; set; } = "UnavailableInDemo"; // Pending | Completed | UnavailableInDemo | Failed
    [MaxLength(600)]
    public string? Message { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public UserProfile? User { get; set; }
    public Outfit? Outfit { get; set; }
}
