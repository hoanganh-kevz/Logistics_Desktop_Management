using System.Data;
using LogisticsDesktop.DAL.Database;
using LogisticsDesktop.DAL.Interfaces;
using LogisticsDesktop.DAL.Models;
using LogisticsDesktop.DTO.Models;
using Microsoft.Data.SqlClient;

namespace LogisticsDesktop.DAL.Repositories;

public sealed partial class UserAccountRepository : IUserAccountRepository
{
    private readonly DbConnectionFactory _connectionFactory;

    public UserAccountRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
    }

    /// <summary>Đếm số tài khoản hiện có.</summary>
    public int Count()
    {
        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand("SELECT COUNT(1) FROM dbo.UserAccounts;", connection);
        connection.Open();
        return Convert.ToInt32(command.ExecuteScalar());
    }

    /// <summary>Lấy thông tin xác thực theo tên đăng nhập.</summary>
    public UserCredentialRecord? GetCredentialByUsername(string username)
    {
        const string sql = """
            SELECT UserID, Username, DisplayName, PasswordHash, PasswordSalt,
                   PasswordIterations, Role, DriverID, IsActive, MustChangePassword,
                   CreatedAt, LastLoginAt, FailedLoginCount, LockedUntil
            FROM dbo.UserAccounts
            WHERE Username = @Username;
            """;

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = username;
        connection.Open();

        using var reader = command.ExecuteReader();
        return reader.Read() ? MapCredential(reader) : null;
    }

    /// <summary>Lấy thông tin xác thực theo mã tài khoản.</summary>
    public UserCredentialRecord? GetCredentialById(int userId)
    {
        const string sql = """
            SELECT UserID, Username, DisplayName, PasswordHash, PasswordSalt,
                   PasswordIterations, Role, DriverID, IsActive, MustChangePassword,
                   CreatedAt, LastLoginAt, FailedLoginCount, LockedUntil
            FROM dbo.UserAccounts
            WHERE UserID = @UserID;
            """;

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@UserID", SqlDbType.Int).Value = userId;
        connection.Open();

        using var reader = command.ExecuteReader();
        return reader.Read() ? MapCredential(reader) : null;
    }

    /// <summary>Lấy toàn bộ tài khoản để tra cứu.</summary>
    public IReadOnlyList<UserAccount> GetAll()
    {
        const string sql = """
            SELECT UserID, Username, DisplayName, Role, DriverID, IsActive,
                   MustChangePassword, CreatedAt, LastLoginAt
            FROM dbo.UserAccounts
            ORDER BY Username;
            """;

        var accounts = new List<UserAccount>();
        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(sql, connection);
        connection.Open();

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            accounts.Add(MapAccount(reader));
        }

        return accounts.AsReadOnly();
    }

    /// <summary>Lưu tài khoản mới; trả về mã được cấp.</summary>
    public UserAccount Add(UserAccount account, byte[] passwordHash, byte[] passwordSalt, int passwordIterations)
    {
        using var connection = _connectionFactory.CreateConnection();
        connection.Open();
        return InsertAccount(connection, null, account, passwordHash, passwordSalt, passwordIterations);
    }

    /// <summary>Lưu quản trị viên đầu tiên khi chưa có tài khoản.</summary>
    public UserAccount AddInitialAdministrator(UserAccount account, byte[] passwordHash, byte[] passwordSalt, int passwordIterations)
    {
        if (account.Role != UserRole.Administrator || account.DriverId is not null)
        {
            throw new ArgumentException("Tài khoản khởi tạo phải là quản trị viên và không gắn với tài xế.", nameof(account));
        }

        using var connection = _connectionFactory.CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);
        using (var countCommand = new SqlCommand(
                   "SELECT COUNT(1) FROM dbo.UserAccounts WITH (TABLOCKX, HOLDLOCK);",
                   connection,
                   transaction))
        {
            if (Convert.ToInt32(countCommand.ExecuteScalar()) != 0)
            {
                throw new InvalidOperationException("Tài khoản quản trị ban đầu đã được tạo.");
            }
        }

        var created = InsertAccount(connection, transaction, account, passwordHash, passwordSalt, passwordIterations);
        transaction.Commit();
        return created;
    }

    private static UserAccount InsertAccount(
        SqlConnection connection,
        SqlTransaction? transaction,
        UserAccount account,
        byte[] passwordHash,
        byte[] passwordSalt,
        int passwordIterations)
    {
        const string sql = """
            INSERT INTO dbo.UserAccounts
                (Username, DisplayName, PasswordHash, PasswordSalt, PasswordIterations,
                 Role, DriverID, IsActive, MustChangePassword)
            OUTPUT INSERTED.UserID, INSERTED.CreatedAt
            VALUES
                (@Username, @DisplayName, @PasswordHash, @PasswordSalt, @PasswordIterations,
                 @Role, @DriverID, @IsActive, @MustChangePassword);
            """;

        using var command = new SqlCommand(sql, connection, transaction);
        AddAccountParameters(command, account);
        command.Parameters.Add("@PasswordHash", SqlDbType.VarBinary, 32).Value = passwordHash;
        command.Parameters.Add("@PasswordSalt", SqlDbType.VarBinary, 16).Value = passwordSalt;
        command.Parameters.Add("@PasswordIterations", SqlDbType.Int).Value = passwordIterations;
        using var reader = command.ExecuteReader();
        if (!reader.Read())
        {
            throw new InvalidOperationException("Không thể tạo tài khoản.");
        }

        account.Id = reader.GetInt32(0);
        account.CreatedAt = reader.GetDateTime(1);
        return account;
    }

}
