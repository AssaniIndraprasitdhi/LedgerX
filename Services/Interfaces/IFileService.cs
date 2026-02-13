namespace LedgerX.Services.Interfaces;

public interface IFileService
{
    Task<string> SaveReceiptAsync(IFormFile file, string userId);
    void DeleteReceipt(string path);
}
