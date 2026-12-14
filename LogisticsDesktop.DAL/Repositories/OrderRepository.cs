using LogisticsDesktop.DAL.Database;
using LogisticsDesktop.DAL.Interfaces;
using LogisticsDesktop.DTO.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace LogisticsDesktop.DAL.Repositories;

public sealed partial class OrderRepository : IOrderRepository
{
    private const string SelectColumns = """
        SELECT o.OrderID, o.OrderCode, o.CustomerID, c.CustomerName,
               o.DriverID, d.FullName AS DriverName, o.OrderDate,
               o.PickupAddress, o.DeliveryAddress, o.RecipientName, o.RecipientPhone,
               o.WeightKg, o.ShippingFee, o.ServiceType, o.Status,
               COALESCE(latestPayment.PaymentStatus, N'Unpaid') AS PaymentStatus
        FROM dbo.Orders AS o
        INNER JOIN dbo.Customers AS c ON c.CustomerID = o.CustomerID
        LEFT JOIN dbo.Drivers AS d ON d.DriverID = o.DriverID
        OUTER APPLY
        (
            SELECT TOP (1) p.PaymentStatus
            FROM dbo.Payments AS p
            WHERE p.OrderID = o.OrderID
            ORDER BY p.PaymentID DESC
        ) AS latestPayment
        """;

    private readonly DbConnectionFactory _connectionFactory;

    public OrderRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
    }

    public IReadOnlyList<Order> GetAll()
    {
        var orders = new List<Order>();
        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand($"{SelectColumns} ORDER BY o.OrderDate DESC, o.OrderID DESC;", connection);
        connection.Open();

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            orders.Add(MapOrder(reader));
        }

        return orders.AsReadOnly();
    }

    public IReadOnlyList<Order> GetPage(string? keyword, int offset, int pageSize)
    {
        ValidatePaging(offset, pageSize);
        const string filter = """
            WHERE @Keyword = N'' OR o.OrderCode LIKE @Pattern OR c.CustomerName LIKE @Pattern
                OR o.RecipientName LIKE @Pattern OR o.RecipientPhone LIKE @Pattern
                OR o.DeliveryAddress LIKE @Pattern OR o.Status LIKE @Pattern
                OR d.FullName LIKE @Pattern
            """;

        var normalizedKeyword = NormalizeSearchKeyword(keyword);
        var orders = new List<Order>();
        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(
            $"""
            {SelectColumns}
            {filter}
            ORDER BY o.OrderDate DESC, o.OrderID DESC
            OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;
            """,
            connection);
        AddOrderSearchParameters(command, normalizedKeyword);
        command.Parameters.Add("@Offset", SqlDbType.Int).Value = offset;
        command.Parameters.Add("@PageSize", SqlDbType.Int).Value = pageSize;
        connection.Open();

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            orders.Add(MapOrder(reader));
        }

        return orders.AsReadOnly();
    }

    public int GetCount(string? keyword)
    {
        const string sql = """
            SELECT COUNT(1)
            FROM dbo.Orders AS o
            INNER JOIN dbo.Customers AS c ON c.CustomerID = o.CustomerID
            LEFT JOIN dbo.Drivers AS d ON d.DriverID = o.DriverID
            WHERE @Keyword = N'' OR o.OrderCode LIKE @Pattern OR c.CustomerName LIKE @Pattern
                OR o.RecipientName LIKE @Pattern OR o.RecipientPhone LIKE @Pattern
                OR o.DeliveryAddress LIKE @Pattern OR o.Status LIKE @Pattern
                OR d.FullName LIKE @Pattern;
            """;

        var normalizedKeyword = NormalizeSearchKeyword(keyword);
        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(sql, connection);
        AddOrderSearchParameters(command, normalizedKeyword);
        connection.Open();
        return Convert.ToInt32(command.ExecuteScalar());
    }

    /// <summary>Lấy riêng một đơn để BLL không phải tải toàn bộ danh sách khi bắt đầu thanh toán.</summary>
    public Order? GetById(int orderId)
    {
        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand($"{SelectColumns} WHERE o.OrderID = @OrderID;", connection);
        command.Parameters.Add("@OrderID", SqlDbType.Int).Value = orderId;
        connection.Open();
        using var reader = command.ExecuteReader();
        return reader.Read() ? MapOrder(reader) : null;
    }

    public IReadOnlyList<Order> Search(string keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword))
        {
            return GetAll();
        }

        const string filter = """
            WHERE @Keyword = N'' OR o.OrderCode LIKE @Pattern OR c.CustomerName LIKE @Pattern
                OR o.RecipientName LIKE @Pattern OR o.RecipientPhone LIKE @Pattern
                OR o.DeliveryAddress LIKE @Pattern OR o.Status LIKE @Pattern
                OR d.FullName LIKE @Pattern
            """;
        var orders = new List<Order>();
        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand($"{SelectColumns} {filter} ORDER BY o.OrderDate DESC, o.OrderID DESC;", connection);
        AddOrderSearchParameters(command, NormalizeSearchKeyword(keyword));
        connection.Open();

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            orders.Add(MapOrder(reader));
        }

        return orders.AsReadOnly();
    }

}
