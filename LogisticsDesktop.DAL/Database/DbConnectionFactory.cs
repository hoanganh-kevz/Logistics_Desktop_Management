using Microsoft.Data.SqlClient;

namespace LogisticsDesktop.DAL.Database;

public sealed class DbConnectionFactory
{
    public const string ConnectionStringEnvironmentVariable = "LOGISTICS_SQLSERVER_CONNECTION_STRING";

    private const string DefaultConnectionString =
        @"Server=(localdb)\MSSQLLocalDB;Database=LogisticsDesktopDB;Integrated Security=True;TrustServerCertificate=True;";

    /// <summary>Tạo kết nối theo biến môi trường, hoặc dùng LocalDB khi chưa cấu hình.</summary>
    public SqlConnection CreateConnection()
    {
        var configuredConnectionString = Environment.GetEnvironmentVariable(ConnectionStringEnvironmentVariable);
        if (string.IsNullOrWhiteSpace(configuredConnectionString))
        {
            // Visual Studio can keep an older process environment after the user changes Windows settings.
            configuredConnectionString = Environment.GetEnvironmentVariable(
                ConnectionStringEnvironmentVariable,
                EnvironmentVariableTarget.User);
        }
        var connectionString = string.IsNullOrWhiteSpace(configuredConnectionString)
            ? DefaultConnectionString
            : configuredConnectionString;

        return new SqlConnection(connectionString);
    }

    /// <summary>Thử mở kết nối để kiểm tra cấu hình SQL Server.</summary>
    public bool TestConnection()
    {
        using var connection = CreateConnection();
        connection.Open();
        return connection.State == System.Data.ConnectionState.Open;
    }
}
