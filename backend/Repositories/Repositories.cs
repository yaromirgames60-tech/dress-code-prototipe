using Microsoft.EntityFrameworkCore;
using SvoyStil.Api.Data;
using SvoyStil.Api.Models;

namespace SvoyStil.Api.Repositories;

public interface IProfileRepository
{
    Task<UserProfile> GetDefaultAsync(CancellationToken ct);
    Task SaveChangesAsync(CancellationToken ct);
}

public interface IWardrobeRepository
{
    Task<List<WardrobeItem>> GetAllByUserAsync(Guid userId, string? category, CancellationToken ct);
    Task<WardrobeItem?> GetByIdAsync(Guid id, CancellationToken ct);
    Task AddAsync(WardrobeItem item, CancellationToken ct);
    Task DeleteAsync(WardrobeItem item, CancellationToken ct);
    Task SaveChangesAsync(CancellationToken ct);
}

public interface IOutfitRepository
{
    Task<List<Outfit>> GetAllByUserAsync(Guid userId, bool favoritesOnly, CancellationToken ct);
    Task<Outfit?> GetByIdAsync(Guid id, CancellationToken ct);
    Task AddAsync(Outfit outfit, CancellationToken ct);
    Task DeleteAsync(Outfit outfit, CancellationToken ct);
    Task SaveChangesAsync(CancellationToken ct);
}

public interface IChatRepository
{
    Task<List<ChatMessage>> GetRecentAsync(Guid userId, int take, CancellationToken ct);
    Task AddAsync(ChatMessage message, CancellationToken ct);
    Task SaveChangesAsync(CancellationToken ct);
}

public interface ITryOnRepository
{
    Task<List<TryOnResult>> GetByUserAsync(Guid userId, CancellationToken ct);
    Task AddAsync(TryOnResult result, CancellationToken ct);
    Task SaveChangesAsync(CancellationToken ct);
}

public sealed class ProfileRepository(AppDbContext db) : IProfileRepository
{
    public async Task<UserProfile> GetDefaultAsync(CancellationToken ct)
    {
        var profile = await db.UserProfiles.FirstOrDefaultAsync(ct);
        if (profile != null) return profile;
        profile = new UserProfile { Id = DbSeeder.DemoUserId };
        db.UserProfiles.Add(profile);
        await db.SaveChangesAsync(ct);
        return profile;
    }

    public Task SaveChangesAsync(CancellationToken ct) => db.SaveChangesAsync(ct);
}

public sealed class WardrobeRepository(AppDbContext db) : IWardrobeRepository
{
    public async Task<List<WardrobeItem>> GetAllByUserAsync(Guid userId, string? category, CancellationToken ct)
    {
        var query = db.WardrobeItems.Where(x => x.UserId == userId);
        if (!string.IsNullOrWhiteSpace(category) && category != "Все")
            query = query.Where(x => x.Category == category);
        return await query.OrderByDescending(x => x.CreatedAt).ToListAsync(ct);
    }

    public Task<WardrobeItem?> GetByIdAsync(Guid id, CancellationToken ct)
        => db.WardrobeItems.FirstOrDefaultAsync(x => x.Id == id, ct);

    public async Task AddAsync(WardrobeItem item, CancellationToken ct)
    {
        db.WardrobeItems.Add(item);
        await db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(WardrobeItem item, CancellationToken ct)
    {
        db.WardrobeItems.Remove(item);
        await db.SaveChangesAsync(ct);
    }

    public Task SaveChangesAsync(CancellationToken ct) => db.SaveChangesAsync(ct);
}

public sealed class OutfitRepository(AppDbContext db) : IOutfitRepository
{
    public async Task<List<Outfit>> GetAllByUserAsync(Guid userId, bool favoritesOnly, CancellationToken ct)
    {
        var query = db.Outfits.Where(x => x.UserId == userId);
        if (favoritesOnly) query = query.Where(x => x.IsFavorite);
        return await query.OrderByDescending(x => x.CreatedAt).ToListAsync(ct);
    }

    public Task<Outfit?> GetByIdAsync(Guid id, CancellationToken ct)
        => db.Outfits.FirstOrDefaultAsync(x => x.Id == id, ct);

    public async Task AddAsync(Outfit outfit, CancellationToken ct)
    {
        db.Outfits.Add(outfit);
        await db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Outfit outfit, CancellationToken ct)
    {
        db.Outfits.Remove(outfit);
        await db.SaveChangesAsync(ct);
    }

    public Task SaveChangesAsync(CancellationToken ct) => db.SaveChangesAsync(ct);
}

public sealed class ChatRepository(AppDbContext db) : IChatRepository
{
    public async Task<List<ChatMessage>> GetRecentAsync(Guid userId, int take, CancellationToken ct)
        => await db.ChatMessages
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.CreatedAt)
            .Take(take)
            .OrderBy(x => x.CreatedAt)
            .ToListAsync(ct);

    public async Task AddAsync(ChatMessage message, CancellationToken ct)
    {
        db.ChatMessages.Add(message);
        await db.SaveChangesAsync(ct);
    }

    public Task SaveChangesAsync(CancellationToken ct) => db.SaveChangesAsync(ct);
}

public sealed class TryOnRepository(AppDbContext db) : ITryOnRepository
{
    public Task<List<TryOnResult>> GetByUserAsync(Guid userId, CancellationToken ct)
        => db.TryOnResults.Where(x => x.UserId == userId).OrderByDescending(x => x.CreatedAt).ToListAsync(ct);

    public async Task AddAsync(TryOnResult result, CancellationToken ct)
    {
        db.TryOnResults.Add(result);
        await db.SaveChangesAsync(ct);
    }

    public Task SaveChangesAsync(CancellationToken ct) => db.SaveChangesAsync(ct);
}
