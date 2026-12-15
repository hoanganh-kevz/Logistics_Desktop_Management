using LogisticsDesktop.DAL.Database;
using LogisticsDesktop.DAL.Interfaces;
using LogisticsDesktop.DTO.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace LogisticsDesktop.DAL.Repositories;

public sealed partial class CustomerRepository : ICustomerRepository
{
    private readonly DbConnectionFactory _connectionFactory;

    public CustomerRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
    }

    /// <summary>Lấy toàn bộ khách hàng để tra cứu.</summary>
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

    /// <summary>Truy vấn trang khách hàng theo từ khóa; offset là số dòng bỏ qua.</summary>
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

    /// <summary>Đếm bản ghi khớp từ khóa để tính số trang.</summary>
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

    /// <summary>Tìm khách hàng theo từ khóa.</summary>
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

}
