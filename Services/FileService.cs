using LedgerX.Services.Interfaces;

namespace LedgerX.Services;

public class FileService : IFileService
{
    private readonly IWebHostEnvironment _env;
    private readonly IConfiguration _config;

    public FileService(IWebHostEnvironment env, IConfiguration config)
    {
        _env = env;
        _config = config;
    }

    public async Task<string> SaveReceiptAsync(IFormFile file, string userId)
    {
        var allowedExtensions = _config.GetSection("FileUpload:AllowedExtensions").Get<string[]>() ?? new[] { ".jpg", ".jpeg", ".png", ".webp" };
        var maxSize = _config.GetValue<long>("FileUpload:MaxSizeBytes", 5242880);

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!allowedExtensions.Contains(extension))
            throw new InvalidOperationException("ไฟล์ประเภทนี้ไม่รองรับ");

        if (file.Length > maxSize)
            throw new InvalidOperationException("ไฟล์มีขนาดใหญ่เกินไป");

        var uploadDir = Path.Combine(_env.WebRootPath, "uploads", "receipts", userId);
        Directory.CreateDirectory(uploadDir);

        var fileName = $"{Guid.NewGuid()}{extension}";
        var filePath = Path.Combine(uploadDir, fileName);

        using var stream = new FileStream(filePath, FileMode.Create);
        await file.CopyToAsync(stream);

        return $"/uploads/receipts/{userId}/{fileName}";
    }

    public void DeleteReceipt(string path)
    {
        if (string.IsNullOrEmpty(path)) return;
        var fullPath = Path.Combine(_env.WebRootPath, path.TrimStart('/'));
        if (File.Exists(fullPath))
            File.Delete(fullPath);
    }
}
