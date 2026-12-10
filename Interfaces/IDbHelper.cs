using Microsoft.Data.SqlClient;

namespace EventMgmtRegn.Interfaces;

public interface IDbHelper
{
    /// Stored procedure chalata hai, har row ko map function se object me badal kar list deta hai.
    Task<List<T>> QueryAsync<T>(string procedure, Func<SqlDataReader, T> map, params SqlParameter[] parameters);

    /// Stored procedure chalata hai, pehli row ki pehli column wapas deta hai.
    Task<T?> ScalarAsync<T>(string procedure, params SqlParameter[] parameters);

    /// Insert/Update/Delete ke liye, affected rows wapas deta hai.
    Task<int> ExecuteAsync(string procedure, params SqlParameter[] parameters);
}