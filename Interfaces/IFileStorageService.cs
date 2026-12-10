namespace EventMgmtRegn.Interfaces;

public interface IFileStorageService
{
    /// Image validate karke save karta hai, web path deta hai (jaise /uploads/logos/abc.png)
    Task<string> SaveImageAsync(IFormFile file, string folder);
    void Delete(string? relativePath);
}