using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using SvoyStil.Api.Models;

namespace SvoyStil.Api.Data;

public sealed class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<UserProfile> UserProfiles => Set<UserProfile>();
    public DbSet<WardrobeItem> WardrobeItems => Set<WardrobeItem>();
    public DbSet<Outfit> Outfits => Set<Outfit>();
    public DbSet<ChatMessage> ChatMessages => Set<ChatMessage>();
    public DbSet<TryOnResult> TryOnResults => Set<TryOnResult>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var jsonOpts = new JsonSerializerOptions(JsonSerializerDefaults.Web);

        var strListComparer = new ValueComparer<List<string>>(
            (c1, c2) => c1 != null && c2 != null && c1.SequenceEqual(c2),
            c => c.Aggregate(0, (a, v) => HashCode.Combine(a, v.GetHashCode())),
            c => c.ToList());

        var guidListComparer = new ValueComparer<List<Guid>>(
            (c1, c2) => c1 != null && c2 != null && c1.SequenceEqual(c2),
            c => c.Aggregate(0, (a, v) => HashCode.Combine(a, v.GetHashCode())),
            c => c.ToList());

        modelBuilder.Entity<UserProfile>(e =>
        {
            e.Property(x => x.PreferredStyles)
                .HasConversion(v => JsonSerializer.Serialize(v, jsonOpts), v => JsonSerializer.Deserialize<List<string>>(v, jsonOpts) ?? new())
                .Metadata.SetValueComparer(strListComparer);
            e.Property(x => x.FavoriteColors)
                .HasConversion(v => JsonSerializer.Serialize(v, jsonOpts), v => JsonSerializer.Deserialize<List<string>>(v, jsonOpts) ?? new())
                .Metadata.SetValueComparer(strListComparer);
            e.Property(x => x.DislikedColors)
                .HasConversion(v => JsonSerializer.Serialize(v, jsonOpts), v => JsonSerializer.Deserialize<List<string>>(v, jsonOpts) ?? new())
                .Metadata.SetValueComparer(strListComparer);
            e.Property(x => x.Events)
                .HasConversion(v => JsonSerializer.Serialize(v, jsonOpts), v => JsonSerializer.Deserialize<List<string>>(v, jsonOpts) ?? new())
                .Metadata.SetValueComparer(strListComparer);
        });

        modelBuilder.Entity<WardrobeItem>(e =>
        {
            e.Property(x => x.StyleTags)
                .HasConversion(v => JsonSerializer.Serialize(v, jsonOpts), v => JsonSerializer.Deserialize<List<string>>(v, jsonOpts) ?? new())
                .Metadata.SetValueComparer(strListComparer);
            e.HasOne(x => x.User).WithMany(u => u.WardrobeItems).HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Outfit>(e =>
        {
            e.Property(x => x.ItemIds)
                .HasConversion(v => JsonSerializer.Serialize(v, jsonOpts), v => JsonSerializer.Deserialize<List<Guid>>(v, jsonOpts) ?? new())
                .Metadata.SetValueComparer(guidListComparer);
            e.Property(x => x.MissingCategories)
                .HasConversion(v => JsonSerializer.Serialize(v, jsonOpts), v => JsonSerializer.Deserialize<List<string>>(v, jsonOpts) ?? new())
                .Metadata.SetValueComparer(strListComparer);
            e.HasOne(x => x.User).WithMany(u => u.Outfits).HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ChatMessage>(e =>
        {
            e.HasOne(x => x.User).WithMany(u => u.ChatMessages).HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<TryOnResult>(e =>
        {
            e.HasOne(x => x.User).WithMany(u => u.TryOnResults).HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Outfit).WithMany(o => o.TryOnResults).HasForeignKey(x => x.OutfitId).OnDelete(DeleteBehavior.Cascade);
        });
    }
}
