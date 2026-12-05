namespace UniSpace.Services;

public sealed record ProfileImageSaveResult(bool Succeeded, string? RelativePath = null, string? ErrorMessage = null);

public interface IProfileImageService
{
    Task<ProfileImageSaveResult> SaveAsync(IFormFile file, CancellationToken cancellationToken = default);
    Task DeleteAsync(string? relativePath, CancellationToken cancellationToken = default);
    bool Exists(string? relativePath);
}
