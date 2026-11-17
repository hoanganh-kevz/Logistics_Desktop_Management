using Microsoft.Data.SqlClient;

namespace LogisticsDesktop.DAL.Database;

public sealed class DbConnectionFactory
{
    public const string ConnectionStringEnvironmentVariable = "LOGISTICS_SQLSERVER_CONNECTION_STRING";

    private const string DefaultConnectionString =
        @"Server=DESKTOP-L4339V4\SQLEXPRESS;Database=LogisticsDesktopDB;Integrated Security=True;TrustServerCertificate=True;";

    public SqlConnection CreateConnection()
    {
        var configuredConnectionString = Environment.GetEnvironmentVariable(ConnectionStringEnvironmentVariable);
        var connectionString = string.IsNullOrWhiteSpace(configuredConnectionString)
            ? DefaultConnectionString
            : configuredConnectionString;

        return new SqlConnection(connectionString);
    }
}
