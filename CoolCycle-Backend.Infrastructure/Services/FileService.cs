using CoolCycle_Backend.Application.Abstractions.Services;
using Infrastructure.Settings;
using Microsoft.AspNetCore.Hosting;

namespace CoolCycle_Backend.Infrastructure.Services;

public class FileService(ServerSetting serverSetting, IWebHostEnvironment hostEnvironment) : IFileService
{
    private const string UploadsFolder = "uploads";

    public string? GetFileUrl(string? filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            return null;

        // If it's already a full URL with the base URL, return as is
        if (filePath.StartsWith("http://") || filePath.StartsWith("https://"))
            return filePath;

        // Construct the URL from base URL and file path
        var baseUrl = serverSetting.BaseUrl.TrimEnd('/');
        var path = filePath.TrimStart('/');
        
        return $"{baseUrl}/{UploadsFolder}/{path}";
    }

    public async Task<string> UploadFileAsync(Stream fileStream, string fileName, CancellationToken cancellationToken = default)
    {
        try
        {
            string webRoot = hostEnvironment.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
            string uploadDir = Path.Combine(webRoot, UploadsFolder);
            if (!Directory.Exists(uploadDir))
            {
                Directory.CreateDirectory(uploadDir);
            }

            // Generate unique file name to avoid conflicts
            string uniqueFileName = $"{Guid.NewGuid()}_{fileName}";
            string filePath = Path.Combine(uploadDir, uniqueFileName);

            // Save file to disk
            await using (var stream = File.Create(filePath))
            {
                await fileStream.CopyToAsync(stream, cancellationToken);
            }

            // Return relative path for storage in database
            return uniqueFileName;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Error uploading file: {fileName}", ex);
        }
    }

    public async Task<bool> DeleteFileAsync(string filePath, CancellationToken cancellationToken = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(filePath))
                return false;

            string webRoot = hostEnvironment.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
            string uploadDir = Path.Combine(webRoot, UploadsFolder);
            string fullPath = Path.Combine(uploadDir, Path.GetFileName(filePath));

            if (File.Exists(fullPath))
            {
                // Use Task.Run to make the deletion async-friendly
                await Task.Run(() => File.Delete(fullPath), cancellationToken);
                return true;
            }

            return false;
        }
        catch
        {
            return false;
        }
    }
}
