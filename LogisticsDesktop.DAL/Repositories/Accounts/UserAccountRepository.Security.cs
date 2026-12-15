using System.Data;
using LogisticsDesktop.DAL.Database;
using LogisticsDesktop.DAL.Interfaces;
using LogisticsDesktop.DAL.Models;
using LogisticsDesktop.DTO.Models;
using Microsoft.Data.SqlClient;

namespace LogisticsDesktop.DAL.Repositories;

public sealed partial class UserAccountRepository
{
    /// <summary>Lưu số lần đăng nhập sai, thời hạn khóa và lần đăng nhập gần nhất.</summary>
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

    /// <summary>Lưu mật khẩu đã băm, salt và yêu cầu đổi mật khẩu.</summary>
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

    /// <summary>Cập nhật trạng thái hoạt động của tài khoản.</summary>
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
