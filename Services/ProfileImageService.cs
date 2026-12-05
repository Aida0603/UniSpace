using SkiaSharp;

namespace UniSpace.Services;

public sealed class ProfileImageService(IWebHostEnvironment environment, ILogger<ProfileImageService> logger)
    : IProfileImageService
{
    public const long MaxFileSize = 2_097_152;
    private const int MaxWidth = 4096;
    private const int MaxHeight = 4096;
    private const long MaxPixels = 20_000_000;
    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase) { ".jpg", ".jpeg", ".png" };
    private static readonly HashSet<string> AllowedMimeTypes = new(StringComparer.OrdinalIgnoreCase) { "image/jpeg", "image/png" };
    private readonly string _uploadRoot = Path.GetFullPath(Path.Combine(environment.WebRootPath, "uploads", "students"));

    public async Task<ProfileImageSaveResult> SaveAsync(IFormFile file, CancellationToken cancellationToken = default)
    {
        if (file.Length == 0)
            return Failed("Бос файлды жүктеуге болмайды.");
        if (file.Length > MaxFileSize)
            return Failed("Суреттің өлшемі 2 МБ-тан аспауы керек.");

        var suppliedExtension = Path.GetExtension(file.FileName);
        if (!AllowedExtensions.Contains(suppliedExtension) || !AllowedMimeTypes.Contains(file.ContentType))
            return Failed("Тек JPEG және PNG форматындағы суреттерге рұқсат етіледі.");

        await using var input = file.OpenReadStream();
        var signature = new byte[8];
        var read = await input.ReadAsync(signature, cancellationToken);
        input.Position = 0;
        var signatureFormat = DetectSignature(signature.AsSpan(0, read));
        if (signatureFormat is null || !MimeAndExtensionMatch(signatureFormat, file.ContentType, suppliedExtension))
            return Failed("Таңдалған файлдың түрі мен мазмұны сәйкес емес.");

        string? createdFullPath = null;
        try
        {
            using var codec = SKCodec.Create(input);
            if (codec is null)
                return Failed("Таңдалған файл жарамды сурет емес.");
            var info = codec.Info;
            if (info.Width > MaxWidth || info.Height > MaxHeight || (long)info.Width * info.Height > MaxPixels)
                return Failed("Суреттің пиксель өлшемдері тым үлкен.");
            var decodedFormat = codec.EncodedFormat == SKEncodedImageFormat.Png ? "PNG" :
                codec.EncodedFormat == SKEncodedImageFormat.Jpeg ? "JPEG" : null;
            if (decodedFormat is null || !string.Equals(decodedFormat, signatureFormat, StringComparison.OrdinalIgnoreCase))
                return Failed("Таңдалған файл жарамды сурет емес.");

            input.Position = 0;
            using var bitmap = SKBitmap.Decode(input);
            if (bitmap is null)
                return Failed("Сурет бүлінген немесе жарамсыз.");

            Directory.CreateDirectory(_uploadRoot);
            var outputExtension = signatureFormat == "PNG" ? ".png" : ".jpg";
            var fileName = $"{Guid.NewGuid():N}{outputExtension}";
            var fullPath = GetSafeFullPath(fileName);

            using var encoded = bitmap.Encode(signatureFormat == "PNG" ? SKEncodedImageFormat.Png : SKEncodedImageFormat.Jpeg, signatureFormat == "PNG" ? 100 : 88);
            if (encoded is null) return Failed("Суретті сақтау кезінде қате пайда болды.");
            createdFullPath = fullPath;
            await using var output = new FileStream(fullPath, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, true);
            encoded.SaveTo(output);
            await output.FlushAsync(cancellationToken);

            return new(true, $"/uploads/students/{fileName}");
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            if (createdFullPath is not null)
            {
                try { if (File.Exists(createdFullPath)) File.Delete(createdFullPath); }
                catch (Exception cleanupEx) { logger.LogError(cleanupEx, "Жартылай сақталған профиль суретін тазарту мүмкін болмады."); }
            }
            logger.LogError(ex, "Профиль суретін сақтау кезінде қате пайда болды.");
            return Failed("Суретті сақтау кезінде қате пайда болды.");
        }
    }

    public Task DeleteAsync(string? relativePath, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(relativePath)) return Task.CompletedTask;
        try
        {
            var prefix = "/uploads/students/";
            if (!relativePath.StartsWith(prefix, StringComparison.Ordinal))
            {
                logger.LogWarning("Рұқсат етілмеген файл жолын жою әрекеті қабылданбады.");
                return Task.CompletedTask;
            }

            var fileName = Path.GetFileName(relativePath);
            var fullPath = GetSafeFullPath(fileName);
            if (File.Exists(fullPath)) File.Delete(fullPath);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
        {
            logger.LogError(ex, "Ескі профиль суретін жою мүмкін болмады.");
        }
        return Task.CompletedTask;
    }

    public bool Exists(string? relativePath)
    {
        if (string.IsNullOrWhiteSpace(relativePath) || !relativePath.StartsWith("/uploads/students/", StringComparison.Ordinal)) return false;
        try { return File.Exists(GetSafeFullPath(Path.GetFileName(relativePath))); }
        catch (ArgumentException) { return false; }
    }

    private string GetSafeFullPath(string fileName)
    {
        if (fileName != Path.GetFileName(fileName)) throw new ArgumentException("Қауіпті файл жолы.", nameof(fileName));
        var fullPath = Path.GetFullPath(Path.Combine(_uploadRoot, fileName));
        if (!fullPath.StartsWith(_uploadRoot + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Файл жүктеу бумасынан тыс орналасқан.", nameof(fileName));
        return fullPath;
    }

    private static string? DetectSignature(ReadOnlySpan<byte> bytes)
    {
        if (bytes.Length >= 3 && bytes[0] == 0xFF && bytes[1] == 0xD8 && bytes[2] == 0xFF) return "JPEG";
        ReadOnlySpan<byte> png = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];
        if (bytes.Length >= png.Length && bytes[..png.Length].SequenceEqual(png)) return "PNG";
        return null;
    }

    private static bool MimeAndExtensionMatch(string format, string mime, string extension) => format switch
    {
        "JPEG" => mime.Equals("image/jpeg", StringComparison.OrdinalIgnoreCase) &&
                  (extension.Equals(".jpg", StringComparison.OrdinalIgnoreCase) || extension.Equals(".jpeg", StringComparison.OrdinalIgnoreCase)),
        "PNG" => mime.Equals("image/png", StringComparison.OrdinalIgnoreCase) && extension.Equals(".png", StringComparison.OrdinalIgnoreCase),
        _ => false
    };

    private static ProfileImageSaveResult Failed(string message) => new(false, ErrorMessage: message);
}
