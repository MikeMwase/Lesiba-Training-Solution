namespace Lesiba.TrainingSolution.Services;

public record StoredFile(string OriginalFileName, string StoredFileName, string ContentType, long Length);

public interface IFileStorageService
{
    Task<StoredFile> SaveAsync(IFormFile file, CancellationToken cancellationToken = default);
    string GetPath(string storedFileName);
}