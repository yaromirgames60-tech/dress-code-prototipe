using Microsoft.Extensions.Options;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;
using SvoyStil.Api.Configuration;

namespace SvoyStil.Api.StorageProviders;

public sealed record StoredImageResult(string OriginalUrl, string ThumbnailUrl);

public interface IStorageProvider
{
    Task<StoredImageResult> SaveImageAsync(IFormFile file, string folder, CancellationToken ct);
    Task DeleteAsync(string relativeUrl, CancellationToken ct);
}

public sealed class LocalFileStorageProvider : IStorageProvider
{
    private static readonly HashSet<string> AllowedMimeTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "image/jpeg", "image/png", "image/webp"
    };

    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg", ".jpeg", ".png", ".webp"
    };

    private readonly StorageOptions _options;
    private readonly ILogger<LocalFileStorageProvider> _logger;

    public LocalFileStorageProvider(IOptions<StorageOptions> options, ILogger<LocalFileStorageProvider> logger)
    {
        _options = options.Value;
        _logger = logger;
    }

    public async Task<StoredImageResult> SaveImageAsync(IFormFile file, string folder, CancellationToken ct)
    {
        if (file == null || file.Length == 0)
            throw new ArgumentException("Файл изображения не передан.");

        if (file.Length > _options.MaxFileSizeBytes)
            throw new ArgumentException($"Размер файла превышает лимит ({_options.MaxFileSizeBytes / (1024 * 1024)} МБ).");

        var ext = Path.GetExtension(file.FileName);
        if (!AllowedMimeTypes.Contains(file.ContentType) || !AllowedExtensions.Contains(ext))
            throw new ArgumentException("Поддерживаются только изображения JPG, PNG и WebP.");

        // Validate real image header via ImageSharp (blocks renamed executables/scripts)
        await using var stream = file.OpenReadStream();
        using var image = await Image.LoadAsync(stream, ct);

        var safeFolder = Path.GetFileName(folder);
        var targetDir = Path.Combine(_options.LocalRootPath, safeFolder);
        Directory.CreateDirectory(targetDir);

        var id = Guid.NewGuid().ToString("N");
        var origFile = $"{id}.jpg";
        var thumbFile = $"{id}_thumb.jpg";

        var origPath = Path.Combine(targetDir, origFile);
        var thumbPath = Path.Combine(targetDir, thumbFile);

        await image.SaveAsJpegAsync(origPath, ct);

        image.Mutate(x => x.Resize(new ResizeOptions
        {
            Size = new Size(420, 420),
            Mode = ResizeMode.Max
        }));
        await image.SaveAsJpegAsync(thumbPath, ct);

        _logger.LogInformation("Stored image {ImageId} in folder {Folder} (content omitted from logs).", id, safeFolder);

        return new StoredImageResult(
            $"/uploads/{safeFolder}/{origFile}",
            $"/uploads/{safeFolder}/{thumbFile}"
        );
    }

    public Task DeleteAsync(string relativeUrl, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(relativeUrl) || relativeUrl.StartsWith("/demo/", StringComparison.OrdinalIgnoreCase))
            return Task.CompletedTask;

        var trimmed = relativeUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
        var fullPath = Path.GetFullPath(Path.Combine("wwwroot", trimmed));
        var uploadsRoot = Path.GetFullPath(_options.LocalRootPath);

        if (fullPath.StartsWith(uploadsRoot, StringComparison.OrdinalIgnoreCase) && File.Exists(fullPath))
        {
            File.Delete(fullPath);
            _logger.LogInformation("Deleted stored file from uploads.");
        }
        return Task.CompletedTask;
    }
}

/// <summary>
/// S3-compatible storage adapter skeleton (AWS S3 / MinIO / Yandex Object Storage).
/// Replace SaveImageAsync/DeleteAsync with AWSSDK.S3 PutObject/DeleteObject calls when moving to cloud storage.
/// </summary>
public sealed class S3StorageProvider : IStorageProvider
{
    public Task<StoredImageResult> SaveImageAsync(IFormFile file, string folder, CancellationToken ct)
        => throw new NotImplementedException("Подключите AWSSDK.S3 и настройте Storage:S3Bucket для работы с S3.");

    public Task DeleteAsync(string relativeUrl, CancellationToken ct)
        => Task.CompletedTask;
}
