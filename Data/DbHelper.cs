using EventMgmtRegn.Interfaces;
using Microsoft.Data.SqlClient;
using System.Data;

namespace EventMgmtRegn.Data;

public class DbHelper : IDbHelper
{
    private readonly string _connectionString;

    public DbHelper(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is missing.");
    }

    public async Task<List<T>> QueryAsync<T>(string procedure, Func<SqlDataReader, T> map, params SqlParameter[] parameters)
    {
        await using var con = new SqlConnection(_connectionString);
        await using var cmd = CreateCommand(con, procedure, parameters);
        await con.OpenAsync();

        var list = new List<T>();
        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
            list.Add(map(reader));
        return list;
    }

    public async Task<T?> ScalarAsync<T>(string procedure, params SqlParameter[] parameters)
    {
        await using var con = new SqlConnection(_connectionString);
        await using var cmd = CreateCommand(con, procedure, parameters);
        await con.OpenAsync();

        var result = await cmd.ExecuteScalarAsync();
        if (result is null || result == DBNull.Value) return default;
        return (T)Convert.ChangeType(result, typeof(T));
    }

    public async Task<int> ExecuteAsync(string procedure, params SqlParameter[] parameters)
    {
        await using var con = new SqlConnection(_connectionString);
        await using var cmd = CreateCommand(con, procedure, parameters);
        await con.OpenAsync();
        return await cmd.ExecuteNonQueryAsync();
    }

    /// Null value ko DBNull me badalta hai, warna SqlParameter error deta hai.
    public static SqlParameter Param(string name, object? value) =>
        new(name, value ?? DBNull.Value);

    private static SqlCommand CreateCommand(SqlConnection con, string procedure, SqlParameter[] parameters)
    {
        var cmd = new SqlCommand(procedure, con) { CommandType = CommandType.StoredProcedure };
        cmd.Parameters.AddRange(parameters);
        return cmd;
    }
}