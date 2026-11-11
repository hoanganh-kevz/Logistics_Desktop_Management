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

    public IReadOnlyList<Customer> Search(string keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword))
        {
            return GetAll();
        }

        const string sql = """
            SELECT CustomerID, CustomerName, Phone, Email, Address
            FROM dbo.Customers
            WHERE CustomerName LIKE @Keyword OR Phone LIKE @Keyword OR Email LIKE @Keyword OR Address LIKE @Keyword
            ORDER BY CustomerName;
            """;
        var customers = new List<Customer>();

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@Keyword", SqlDbType.NVarChar, 255).Value = $"%{keyword.Trim()}%";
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
