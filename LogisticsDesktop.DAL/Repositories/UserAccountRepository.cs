using System.Data;
using LogisticsDesktop.DAL.Database;
using LogisticsDesktop.DAL.Interfaces;
using LogisticsDesktop.DAL.Models;
using LogisticsDesktop.DTO.Models;
using Microsoft.Data.SqlClient;

namespace LogisticsDesktop.DAL.Repositories;

public sealed class UserAccountRepository : IUserAccountRepository
{
    private readonly DbConnectionFactory _connectionFactory;

    public UserAccountRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
    }

    public int Count()
    {
        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand("SELECT COUNT(1) FROM dbo.UserAccounts;", connection);
        connection.Open();
        return Convert.ToInt32(command.ExecuteScalar());
    }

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

    public UserAccount Add(UserAccount account, byte[] passwordHash, byte[] passwordSalt, int passwordIterations)
    {
        using var connection = _connectionFactory.CreateConnection();
        connection.Open();
        return InsertAccount(connection, null, account, passwordHash, passwordSalt, passwordIterations);
    }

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

    public void UpdateLoginState(int userId, int failedLoginCount, DateTime? lockedUntil, DateTime? lastLoginAt)
    {
        const string sql = """
            UPDATE dbo.UserAccounts
            SET FailedLoginCount = @FailedLoginCount,
                LockedUntil = @LockedUntil,
                LastLoginAt = COALESCE(@LastLoginAt, LastLoginAt)
            WHERE UserID = @UserID;
            """;

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@FailedLoginCount", SqlDbType.TinyInt).Value = failedLoginCount;
        command.Parameters.Add("@LockedUntil", SqlDbType.DateTime2).Value = (object?)lockedUntil ?? DBNull.Value;
        command.Parameters.Add("@LastLoginAt", SqlDbType.DateTime2).Value = (object?)lastLoginAt ?? DBNull.Value;
        command.Parameters.Add("@UserID", SqlDbType.Int).Value = userId;
        connection.Open();
        command.ExecuteNonQuery();
    }

    public void UpdatePassword(int userId, byte[] passwordHash, byte[] passwordSalt, int passwordIterations, bool mustChangePassword)
    {
        const string sql = """
            UPDATE dbo.UserAccounts
            SET PasswordHash = @PasswordHash,
                PasswordSalt = @PasswordSalt,
                PasswordIterations = @PasswordIterations,
                MustChangePassword = @MustChangePassword,
                FailedLoginCount = 0,
                LockedUntil = NULL
            WHERE UserID = @UserID;
            """;

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@PasswordHash", SqlDbType.VarBinary, 32).Value = passwordHash;
        command.Parameters.Add("@PasswordSalt", SqlDbType.VarBinary, 16).Value = passwordSalt;
        command.Parameters.Add("@PasswordIterations", SqlDbType.Int).Value = passwordIterations;
        command.Parameters.Add("@MustChangePassword", SqlDbType.Bit).Value = mustChangePassword;
        command.Parameters.Add("@UserID", SqlDbType.Int).Value = userId;
        connection.Open();
        if (command.ExecuteNonQuery() == 0)
        {
            throw new KeyNotFoundException("Không tìm thấy tài khoản cần đổi mật khẩu.");
        }
    }

    public void SetActive(int userId, bool isActive)
    {
        const string sql = """
            UPDATE dbo.UserAccounts
            SET IsActive = @IsActive,
                FailedLoginCount = 0,
                LockedUntil = NULL
            WHERE UserID = @UserID;
            """;

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@IsActive", SqlDbType.Bit).Value = isActive;
        command.Parameters.Add("@UserID", SqlDbType.Int).Value = userId;
        connection.Open();
        if (command.ExecuteNonQuery() == 0)
        {
            throw new KeyNotFoundException("Không tìm thấy tài khoản cần cập nhật.");
        }
    }

    private static void AddAccountParameters(SqlCommand command, UserAccount account)
    {
        command.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = account.Username;
        command.Parameters.Add("@DisplayName", SqlDbType.NVarChar, 100).Value = account.DisplayName;
        command.Parameters.Add("@Role", SqlDbType.NVarChar, 30).Value = account.Role.ToString();
        command.Parameters.Add("@DriverID", SqlDbType.Int).Value = (object?)account.DriverId ?? DBNull.Value;
        command.Parameters.Add("@IsActive", SqlDbType.Bit).Value = account.IsActive;
        command.Parameters.Add("@MustChangePassword", SqlDbType.Bit).Value = account.MustChangePassword;
    }

    private static UserCredentialRecord MapCredential(SqlDataReader reader)
    {
        return new UserCredentialRecord
        {
            Account = MapAccount(reader),
            PasswordHash = (byte[])reader["PasswordHash"],
            PasswordSalt = (byte[])reader["PasswordSalt"],
            PasswordIterations = reader.GetInt32(reader.GetOrdinal("PasswordIterations")),
            FailedLoginCount = reader.GetByte(reader.GetOrdinal("FailedLoginCount")),
            LockedUntil = reader.IsDBNull(reader.GetOrdinal("LockedUntil"))
                ? null
                : reader.GetDateTime(reader.GetOrdinal("LockedUntil"))
        };
    }

    private static UserAccount MapAccount(SqlDataReader reader)
    {
        if (!Enum.TryParse<UserRole>(reader.GetString(reader.GetOrdinal("Role")), out var role))
        {
            throw new InvalidOperationException("Vai trò tài khoản trong cơ sở dữ liệu không hợp lệ.");
        }

        var driverIdOrdinal = reader.GetOrdinal("DriverID");
        var lastLoginOrdinal = reader.GetOrdinal("LastLoginAt");
        return new UserAccount
        {
            Id = reader.GetInt32(reader.GetOrdinal("UserID")),
            Username = reader.GetString(reader.GetOrdinal("Username")),
            DisplayName = reader.GetString(reader.GetOrdinal("DisplayName")),
            Role = role,
            DriverId = reader.IsDBNull(driverIdOrdinal) ? null : reader.GetInt32(driverIdOrdinal),
            IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
            MustChangePassword = reader.GetBoolean(reader.GetOrdinal("MustChangePassword")),
            CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
            LastLoginAt = reader.IsDBNull(lastLoginOrdinal) ? null : reader.GetDateTime(lastLoginOrdinal)
        };
    }
}
