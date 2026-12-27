namespace GymManagement.Services;

public class AttachmentService : IAttachmentService
{
    private readonly IWebHostEnvironment _environment;
    private readonly ILogger<AttachmentService> _logger;
    private const long MaxFileSize = 5 * 1024 * 1024;

    public AttachmentService(IWebHostEnvironment environment,
        ILogger<AttachmentService> logger)
    {
        _environment = environment;
        _logger = logger;
    }

    private string GetFolderPath(string folder)
    {
        var safeFolder = Path.GetFileName(folder);
        return Path.Combine(_environment.ContentRootPath, "Uploads", safeFolder);
    }

    public async Task<string?> UploadAsync(Stream stream, string fileName,
        string folder, CancellationToken cancellationToken = default)
    {
        if (stream == null || !stream.CanRead || stream.Length == 0)
            return null;

        if (stream.Length > MaxFileSize)
            return null;

        var extension = Path.GetExtension(fileName).ToLowerInvariant();
        if (extension != ".jpg" && extension != ".jpeg" && extension != ".png")
            return null;

        try
        {
            var folderPath = GetFolderPath(folder);
            Directory.CreateDirectory(folderPath);

            var newFileName = Guid.NewGuid().ToString("N") + extension;
            var fullPath = Path.Combine(folderPath, newFileName);

            await using var fileStream = new FileStream(fullPath, FileMode.Create,
                FileAccess.Write, FileShare.None);
            await stream.CopyToAsync(fileStream, cancellationToken);

            return newFileName;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Could not upload attachment.");
            return null;
        }
    }

    public bool Delete(string fileName, string folder)
    {
        if (string.IsNullOrWhiteSpace(fileName) || string.IsNullOrWhiteSpace(folder))
            return false;

        try
        {
            var safeName = Path.GetFileName(fileName);
            var fullPath = Path.Combine(GetFolderPath(folder), safeName);

            if (!File.Exists(fullPath)) return false;
            File.Delete(fullPath);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Could not delete attachment.");
            return false;
        }
    }

    public (Stream Stream, string ContentType)? GetFile(string fileName, string folder)
    {
        if (string.IsNullOrWhiteSpace(fileName) || string.IsNullOrWhiteSpace(folder))
            return null;

        try
        {
            var safeName = Path.GetFileName(fileName);
            var fullPath = Path.Combine(GetFolderPath(folder), safeName);
            if (!File.Exists(fullPath)) return null;

            var extension = Path.GetExtension(safeName).ToLowerInvariant();
            var contentType = extension switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                _ => "application/octet-stream"
            };

            Stream stream = new FileStream(fullPath, FileMode.Open,
                FileAccess.Read, FileShare.Read);
            return (stream, contentType);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Could not read attachment.");
            return null;
        }
    }
}
