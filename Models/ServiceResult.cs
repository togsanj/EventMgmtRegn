namespace EventMgmtRegn.Models;

public record ServiceResult(bool Success, string? Error = null, int Id = 0, bool NotFound = false)
{
    public static ServiceResult Ok(int id = 0) => new(true, Id: id);
    public static ServiceResult Fail(string error) => new(false, error);
    public static ServiceResult Missing() => new(false, "Not found.", NotFound: true);
}