using Microsoft.AspNetCore.Mvc;

namespace Lesiba.TrainingSolution.Services;

public class LocalFileStorageService(IWebHostEnvironment environment) : IFileStorageService
{
    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
        { ".pdf", ".jpg", ".jpeg", ".png" };
    private const long MaxFileSize = 10 * 1024 * 1024;

    public async Task<StoredFile> SaveAsync(IFormFile file, CancellationToken cancellationToken = default)
    {
        if (file.Length is <= 0 or > MaxFileSize)
            throw new InvalidOperationException("Files must be between 1 byte and 10 MB.");
        var extension = Path.GetExtension(Path.GetFileName(file.FileName));
        if (!AllowedExtensions.Contains(extension))
            throw new InvalidOperationException("Only PDF, JPG and PNG documents are accepted.");

        var folder = Path.Combine(environment.ContentRootPath, "App_Data", "uploads");
        Directory.CreateDirectory(folder);
        var storedName = $"{Guid.NewGuid():N}{extension.ToLowerInvariant()}";
        var destination = Path.Combine(folder, storedName);
        await using var stream = new FileStream(destination, FileMode.CreateNew, FileAccess.Write, FileShare.None);
        await file.CopyToAsync(stream, cancellationToken);
        return new StoredFile(Path.GetFileName(file.FileName), storedName, file.ContentType, file.Length);
    }

    public string GetPath(string storedFileName)
    {
        var safeName = Path.GetFileName(storedFileName);
        return Path.Combine(environment.ContentRootPath, "App_Data", "uploads", safeName);
    }
}