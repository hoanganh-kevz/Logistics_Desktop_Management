using LogisticsDesktop.DAL.Database;
using LogisticsDesktop.DAL.Interfaces;
using LogisticsDesktop.DTO.Models;
using System.Data.SqlClient;
using System.Data;

namespace LogisticsDesktop.DAL.Repositories;

public sealed partial class CustomerRepository
{
    /// <summary>Lưu khách hàng mới; trả về mã được cấp.</summary>
    public int Add(Customer customer)
    {
        const string sql = """
            INSERT INTO dbo.Customers (CustomerName, Phone, Email, Address)
            OUTPUT INSERTED.CustomerID
            VALUES (@CustomerName, @Phone, @Email, @Address);
            """;

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(sql, connection);
        AddCustomerParameters(command, customer);
        connection.Open();

        return Convert.ToInt32(command.ExecuteScalar());
    }

    /// <summary>Cập nhật khách hàng.</summary>
    public void Update(Customer customer)
    {
        const string sql = """
            UPDATE dbo.Customers
            SET CustomerName = @CustomerName, Phone = @Phone, Email = @Email, Address = @Address
            WHERE CustomerID = @CustomerID;
            """;

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(sql, connection);
        AddCustomerParameters(command, customer);
        command.Parameters.Add("@CustomerID", SqlDbType.Int).Value = customer.Id;
        connection.Open();

        if (command.ExecuteNonQuery() == 0)
        {
            throw new KeyNotFoundException($"Không tìm thấy khách hàng có mã {customer.Id}.");
        }
    }

    /// <summary>Xóa khách hàng theo mã khi các ràng buộc cho phép.</summary>
    public void Delete(int customerId)
    {
        const string sql = "DELETE FROM dbo.Customers WHERE CustomerID = @CustomerID;";

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@CustomerID", SqlDbType.Int).Value = customerId;
        connection.Open();

        if (command.ExecuteNonQuery() == 0)
        {
            throw new KeyNotFoundException($"Không tìm thấy khách hàng có mã {customerId}.");
        }
    }

    private static void AddCustomerParameters(SqlCommand command, Customer customer)
    {
        command.Parameters.Add("@CustomerName", SqlDbType.NVarChar, 100).Value = customer.FullName.Trim();
        command.Parameters.Add("@Phone", SqlDbType.NVarChar, 20).Value = customer.PhoneNumber.Trim();
        command.Parameters.Add("@Email", SqlDbType.NVarChar, 254).Value =
            customer.Email is null || customer.Email.Trim().Length == 0 ? DBNull.Value : customer.Email.Trim();
        command.Parameters.Add("@Address", SqlDbType.NVarChar, 255).Value = customer.Address.Trim();
    }

    private static void AddCustomerSearchParameters(SqlCommand command, string keyword)
    {
        command.Parameters.Add("@Keyword", SqlDbType.NVarChar, 255).Value = keyword;
        command.Parameters.Add("@Pattern", SqlDbType.NVarChar, 257).Value = $"%{keyword}%";
    }

    private static string NormalizeSearchKeyword(string? keyword)
    {
        var normalizedKeyword = keyword?.Trim() ?? string.Empty;
        if (normalizedKeyword.Length > 255)
        {
            throw new ArgumentOutOfRangeException(nameof(keyword), "Từ khóa tìm kiếm không được vượt quá 255 ký tự.");
        }

        return normalizedKeyword;
    }

    private static void ValidatePaging(int offset, int pageSize)
    {
        if (offset < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(offset), "Offset không được âm.");
        }

        if (pageSize is < 1 or > 100)
        {
            throw new ArgumentOutOfRangeException(nameof(pageSize), "Kích thước trang phải từ 1 đến 100 bản ghi.");
        }
    }

    private static Customer MapCustomer(SqlDataReader reader)
    {
        return new Customer
        {
            Id = reader.GetInt32(reader.GetOrdinal("CustomerID")),
            FullName = reader.GetString(reader.GetOrdinal("CustomerName")),
            PhoneNumber = reader.GetString(reader.GetOrdinal("Phone")),
            Email = reader.IsDBNull(reader.GetOrdinal("Email")) ? null : reader.GetString(reader.GetOrdinal("Email")),
            Address = reader.GetString(reader.GetOrdinal("Address"))
        };
    }
}
