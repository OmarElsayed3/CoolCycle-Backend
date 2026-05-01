namespace CoolCycle_Backend.Application.Abstractions.Services;

public interface IFileService
{
    string? GetFileUrl(string? filePath);
    Task<string> UploadFileAsync(Stream fileStream, string fileName, CancellationToken cancellationToken = default);
    Task<bool> DeleteFileAsync(string filePath, CancellationToken cancellationToken = default);
}

