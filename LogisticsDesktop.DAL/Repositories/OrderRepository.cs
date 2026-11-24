using LogisticsDesktop.DAL.Database;
using LogisticsDesktop.DAL.Interfaces;
using LogisticsDesktop.DTO.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace LogisticsDesktop.DAL.Repositories;

public sealed class OrderRepository : IOrderRepository
{
    private const string SelectColumns = """
        SELECT o.OrderID, o.OrderCode, o.CustomerID, c.CustomerName, o.OrderDate,
               o.PickupAddress, o.DeliveryAddress, o.RecipientName, o.RecipientPhone,
               o.WeightKg, o.ShippingFee, o.Status
        FROM dbo.Orders AS o
        INNER JOIN dbo.Customers AS c ON c.CustomerID = o.CustomerID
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

    public IReadOnlyList<Order> Search(string keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword))
        {
            return GetAll();
        }

        const string filter = """
            WHERE o.OrderCode LIKE @Keyword OR c.CustomerName LIKE @Keyword
                OR o.RecipientName LIKE @Keyword OR o.RecipientPhone LIKE @Keyword
                OR o.DeliveryAddress LIKE @Keyword OR o.Status LIKE @Keyword
            """;
        var orders = new List<Order>();
        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand($"{SelectColumns} {filter} ORDER BY o.OrderDate DESC, o.OrderID DESC;", connection);
        command.Parameters.Add("@Keyword", SqlDbType.NVarChar, 255).Value = $"%{keyword.Trim()}%";
        connection.Open();

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            orders.Add(MapOrder(reader));
        }

        return orders.AsReadOnly();
    }

    public int Add(Order order)
    {
        const string sql = """
            INSERT INTO dbo.Orders
                (OrderCode, CustomerID, OrderDate, PickupAddress, DeliveryAddress,
                 RecipientName, RecipientPhone, WeightKg, ShippingFee, Status)
            OUTPUT INSERTED.OrderID
            VALUES
                (@OrderCode, @CustomerID, @OrderDate, @PickupAddress, @DeliveryAddress,
                 @RecipientName, @RecipientPhone, @WeightKg, @ShippingFee, @Status);
            """;

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(sql, connection);
        AddOrderParameters(command, order);
        connection.Open();

        return Convert.ToInt32(command.ExecuteScalar());
    }

    public void Update(Order order)
    {
        const string sql = """
            UPDATE dbo.Orders
            SET CustomerID = @CustomerID, OrderDate = @OrderDate, PickupAddress = @PickupAddress,
                DeliveryAddress = @DeliveryAddress, RecipientName = @RecipientName,
                RecipientPhone = @RecipientPhone, WeightKg = @WeightKg,
                ShippingFee = @ShippingFee, Status = @Status
            WHERE OrderID = @OrderID;
            """;

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(sql, connection);
        AddOrderParameters(command, order);
        command.Parameters.Add("@OrderID", SqlDbType.Int).Value = order.Id;
        connection.Open();

        if (command.ExecuteNonQuery() == 0)
        {
            throw new KeyNotFoundException($"Không tìm thấy đơn hàng có mã {order.Id}.");
        }
    }

    public void Delete(int orderId)
    {
        const string sql = "DELETE FROM dbo.Orders WHERE OrderID = @OrderID;";
        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@OrderID", SqlDbType.Int).Value = orderId;
        connection.Open();

        if (command.ExecuteNonQuery() == 0)
        {
            throw new KeyNotFoundException($"Không tìm thấy đơn hàng có mã {orderId}.");
        }
    }

    private static void AddOrderParameters(SqlCommand command, Order order)
    {
        command.Parameters.Add("@OrderCode", SqlDbType.NVarChar, 50).Value = order.OrderCode;
        command.Parameters.Add("@CustomerID", SqlDbType.Int).Value = order.CustomerId;
        command.Parameters.Add("@OrderDate", SqlDbType.DateTime2).Value = order.OrderDate;
        command.Parameters.Add("@PickupAddress", SqlDbType.NVarChar, 255).Value = order.PickupAddress.Trim();
        command.Parameters.Add("@DeliveryAddress", SqlDbType.NVarChar, 255).Value = order.DeliveryAddress.Trim();
        command.Parameters.Add("@RecipientName", SqlDbType.NVarChar, 100).Value = order.RecipientName.Trim();
        command.Parameters.Add("@RecipientPhone", SqlDbType.NVarChar, 20).Value = order.RecipientPhone.Trim();
        var weightParameter = command.Parameters.Add("@WeightKg", SqlDbType.Decimal);
        weightParameter.Precision = 12;
        weightParameter.Scale = 3;
        weightParameter.Value = order.WeightKg.HasValue ? order.WeightKg.Value : DBNull.Value;
        var shippingFeeParameter = command.Parameters.Add("@ShippingFee", SqlDbType.Decimal);
        shippingFeeParameter.Precision = 18;
        shippingFeeParameter.Scale = 2;
        shippingFeeParameter.Value = order.ShippingFee;
        command.Parameters.Add("@Status", SqlDbType.NVarChar, 20).Value = order.Status.ToString();
    }

    private static Order MapOrder(SqlDataReader reader)
    {
        var statusValue = reader.GetString(reader.GetOrdinal("Status"));
        var status = Enum.TryParse<OrderStatus>(statusValue, ignoreCase: true, out var parsedStatus)
            ? parsedStatus
            : OrderStatus.Pending;
        var weightOrdinal = reader.GetOrdinal("WeightKg");

        return new Order
        {
            Id = reader.GetInt32(reader.GetOrdinal("OrderID")),
            OrderCode = reader.GetString(reader.GetOrdinal("OrderCode")),
            CustomerId = reader.GetInt32(reader.GetOrdinal("CustomerID")),
            CustomerName = reader.GetString(reader.GetOrdinal("CustomerName")),
            OrderDate = reader.GetDateTime(reader.GetOrdinal("OrderDate")),
            PickupAddress = reader.GetString(reader.GetOrdinal("PickupAddress")),
            DeliveryAddress = reader.GetString(reader.GetOrdinal("DeliveryAddress")),
            RecipientName = reader.GetString(reader.GetOrdinal("RecipientName")),
            RecipientPhone = reader.GetString(reader.GetOrdinal("RecipientPhone")),
            WeightKg = reader.IsDBNull(weightOrdinal) ? null : reader.GetDecimal(weightOrdinal),
            ShippingFee = reader.GetDecimal(reader.GetOrdinal("ShippingFee")),
            Status = status
        };
    }
}
