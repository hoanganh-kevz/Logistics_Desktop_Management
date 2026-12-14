using LogisticsDesktop.DAL.Database;
using LogisticsDesktop.DAL.Interfaces;
using LogisticsDesktop.DTO.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace LogisticsDesktop.DAL.Repositories;

public sealed class CustomerRepository : ICustomerRepository
{
    private readonly DbConnectionFactory _connectionFactory;

    public CustomerRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
    }

    public IReadOnlyList<Customer> GetAll()
    {
        const string sql = "SELECT CustomerID, CustomerName, Phone, Email, Address FROM dbo.Customers ORDER BY CustomerName;";
        var customers = new List<Customer>();

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(sql, connection);
        connection.Open();

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            customers.Add(MapCustomer(reader));
        }

        return customers.AsReadOnly();
    }

    public IReadOnlyList<Customer> GetPage(string? keyword, int offset, int pageSize)
    {
        ValidatePaging(offset, pageSize);
        const string sql = """
            SELECT CustomerID, CustomerName, Phone, Email, Address
            FROM dbo.Customers
            WHERE @Keyword = N'' OR CustomerName LIKE @Pattern OR Phone LIKE @Pattern
               OR Email LIKE @Pattern OR Address LIKE @Pattern
            ORDER BY CustomerName, CustomerID
            OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;
            """;

        var normalizedKeyword = NormalizeSearchKeyword(keyword);
        var customers = new List<Customer>();
        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(sql, connection);
        AddCustomerSearchParameters(command, normalizedKeyword);
        command.Parameters.Add("@Offset", SqlDbType.Int).Value = offset;
        command.Parameters.Add("@PageSize", SqlDbType.Int).Value = pageSize;
        connection.Open();

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            customers.Add(MapCustomer(reader));
        }

        return customers.AsReadOnly();
    }

    public int GetCount(string? keyword)
    {
        const string sql = """
            SELECT COUNT(1)
            FROM dbo.Customers
            WHERE @Keyword = N'' OR CustomerName LIKE @Pattern OR Phone LIKE @Pattern
               OR Email LIKE @Pattern OR Address LIKE @Pattern;
            """;

        var normalizedKeyword = NormalizeSearchKeyword(keyword);
        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(sql, connection);
        AddCustomerSearchParameters(command, normalizedKeyword);
        connection.Open();
        return Convert.ToInt32(command.ExecuteScalar());
    }

    public IReadOnlyList<Customer> Search(string keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword))
        {
            return GetAll();
        }

        const string sql = """
            SELECT CustomerID, CustomerName, Phone, Email, Address
            FROM dbo.Customers
            WHERE @Keyword = N'' OR CustomerName LIKE @Pattern OR Phone LIKE @Pattern
               OR Email LIKE @Pattern OR Address LIKE @Pattern
            ORDER BY CustomerName, CustomerID;
            """;
        var customers = new List<Customer>();

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(sql, connection);
        AddCustomerSearchParameters(command, NormalizeSearchKeyword(keyword));
        connection.Open();

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            customers.Add(MapCustomer(reader));
        }

        return customers.AsReadOnly();
    }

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
            string.IsNullOrWhiteSpace(customer.Email) ? DBNull.Value : customer.Email.Trim();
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
