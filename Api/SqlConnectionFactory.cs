
using Microsoft.Data.SqlClient;
using ShopOrder.DAL;
using System.Data.Common;
using Npgsql;

namespace ShopOrder.Api;

public class DbConnectionFactory : IDbConnectionFactory
{
    private readonly string _connectionString;

    public DbConnectionFactory(string connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new ArgumentException("chuỗi kết nối không được để trống.", nameof(connectionString));
        _connectionString = connectionString;
    }

    public DbConnection CreateConnection()
    {
        return new NpgsqlConnection(_connectionString);
    }
}