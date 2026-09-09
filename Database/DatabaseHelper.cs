using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace SMS.App.Database;

public class DatabaseHelper
{
    private readonly string _connectionString;

    public DatabaseHelper(IConfiguration config)
    {
        _connectionString = config.GetConnectionString("PrestonDB")
            ?? throw new InvalidOperationException("Connection string 'PrestonDB' not found!");
    }

    public async Task<SqlConnection> GetOpenConnectionAsync()
    {
        var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();
        return connection;
    }

    public async Task<bool> TestConnectionAsync()
    {
        try
        {
            await using var conn = await GetOpenConnectionAsync();
            return conn.State == System.Data.ConnectionState.Open;
        }
        catch
        {
            return false;
        }
    }
}