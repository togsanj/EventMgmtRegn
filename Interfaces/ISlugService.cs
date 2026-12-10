namespace EventMgmtRegn.Interfaces;

public interface ISlugService
{
    Task<string> GenerateUniqueAsync(string name);
}