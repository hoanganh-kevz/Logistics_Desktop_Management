using LogisticsDesktop.DAL.Database;
using LogisticsDesktop.DAL.Interfaces;
using LogisticsDesktop.DTO.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace LogisticsDesktop.DAL.Repositories;

public sealed class OrderRepository : IOrderRepository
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

    public IReadOnlyList<OrderStatusHistory> GetStatusHistory(int orderId)
    {
        const string sql = """
            SELECT HistoryID, OrderID, PreviousStatus, NewStatus, ChangedAt, Note
            FROM dbo.OrderStatusHistory
            WHERE OrderID = @OrderID
            ORDER BY ChangedAt, HistoryID;
            """;

        var history = new List<OrderStatusHistory>();
        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@OrderID", SqlDbType.Int).Value = orderId;
        connection.Open();

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            history.Add(MapStatusHistory(reader));
        }

        return history.AsReadOnly();
    }

    public int Add(Order order)
    {
        const string sql = """
            INSERT INTO dbo.Orders
                (OrderCode, CustomerID, DriverID, OrderDate, PickupAddress, DeliveryAddress,
                 RecipientName, RecipientPhone, WeightKg, ShippingFee, ServiceType, Status)
            OUTPUT INSERTED.OrderID
            VALUES
                (@OrderCode, @CustomerID, @DriverID, @OrderDate, @PickupAddress, @DeliveryAddress,
                 @RecipientName, @RecipientPhone, @WeightKg, @ShippingFee, @ServiceType, @Status);
            """;

        using var connection = _connectionFactory.CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction();
        using var command = new SqlCommand(sql, connection, transaction);
        AddOrderParameters(command, order);
        var orderId = Convert.ToInt32(command.ExecuteScalar());

        InsertStatusHistory(
            connection,
            transaction,
            orderId,
            previousStatus: null,
            order.Status,
            "Ghi nhận trạng thái khi tạo đơn hàng.");

        transaction.Commit();
        return orderId;
    }

    public void Update(Order order, string? statusChangeNote = null)
    {
        const string sql = """
            UPDATE dbo.Orders
            SET CustomerID = @CustomerID, DriverID = @DriverID,
                OrderDate = @OrderDate, PickupAddress = @PickupAddress,
                DeliveryAddress = @DeliveryAddress, RecipientName = @RecipientName,
                RecipientPhone = @RecipientPhone, WeightKg = @WeightKg,
                ShippingFee = @ShippingFee, ServiceType = @ServiceType, Status = @Status
            WHERE OrderID = @OrderID;
            """;

        using var connection = _connectionFactory.CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction();

        const string previousStatusSql = """
            SELECT Status, DriverID
            FROM dbo.Orders WITH (UPDLOCK, HOLDLOCK)
            WHERE OrderID = @OrderID;
            """;
        using var previousStatusCommand = new SqlCommand(previousStatusSql, connection, transaction);
        previousStatusCommand.Parameters.Add("@OrderID", SqlDbType.Int).Value = order.Id;
        OrderStatus previousStatus;
        int? previousDriverId;
        using (var reader = previousStatusCommand.ExecuteReader())
        {
            if (!reader.Read())
                throw new KeyNotFoundException($"Không tìm thấy đơn hàng có mã {order.Id}.");
            previousStatus = ParseStatus(reader.GetString(0));
            previousDriverId = reader.IsDBNull(1) ? null : reader.GetInt32(1);
        }

        const string activeRouteSql = """
            SELECT COUNT(1)
            FROM dbo.RouteStops WITH (UPDLOCK, HOLDLOCK)
            WHERE OrderID = @OrderID AND IsOpen = 1;
            """;
        using (var routeCommand = new SqlCommand(activeRouteSql, connection, transaction))
        {
            routeCommand.Parameters.Add("@OrderID", SqlDbType.Int).Value = order.Id;
            if (Convert.ToInt32(routeCommand.ExecuteScalar()) > 0 &&
                (previousStatus != order.Status || previousDriverId != order.DriverId))
            {
                throw new InvalidOperationException(
                    "Đơn đang nằm trong tuyến chưa hoàn tất. Hãy cập nhật tiến độ hoặc hủy tuyến trước khi đổi trạng thái/tài xế.");
            }
        }

        // Đơn hàng đã giữ khóa cập nhật; việc kiểm tra trong cùng transaction ngăn đổi phí
        // đúng lúc một yêu cầu MoMo đang được tạo ở máy khác.
        const string paymentAmountSql = """
            SELECT TOP (1) PaymentStatus, Amount
            FROM dbo.Payments
            WHERE OrderID = @OrderID
            ORDER BY PaymentID DESC;
            """;
        using (var paymentCommand = new SqlCommand(paymentAmountSql, connection, transaction))
        {
            paymentCommand.Parameters.Add("@OrderID", SqlDbType.Int).Value = order.Id;
            using var paymentReader = paymentCommand.ExecuteReader();
            if (paymentReader.Read())
            {
                var paymentStatus = paymentReader.GetString(0);
                var paidAmount = paymentReader.GetDecimal(1);
                if (paymentStatus is "Pending" or "Paid" && paidAmount != order.ShippingFee)
                {
                    throw new InvalidOperationException(
                        "Không thể đổi phí vận chuyển khi đơn đang có thanh toán MoMo chờ xử lý hoặc đã hoàn tất.");
                }
            }
        }

        using var command = new SqlCommand(sql, connection, transaction);
        AddOrderParameters(command, order);
        command.Parameters.Add("@OrderID", SqlDbType.Int).Value = order.Id;

        if (command.ExecuteNonQuery() == 0)
        {
            throw new KeyNotFoundException($"Không tìm thấy đơn hàng có mã {order.Id}.");
        }

        if (previousStatus != order.Status)
        {
            var note = string.IsNullOrWhiteSpace(statusChangeNote)
                ? "Cập nhật trạng thái đơn hàng."
                : statusChangeNote.Trim();
            InsertStatusHistory(connection, transaction, order.Id, previousStatus, order.Status, note);
        }

        transaction.Commit();
    }

    public void Delete(int orderId)
    {
        const string deleteHistorySql = "DELETE FROM dbo.OrderStatusHistory WHERE OrderID = @OrderID;";
        const string deleteOrderSql = "DELETE FROM dbo.Orders WHERE OrderID = @OrderID;";
        using var connection = _connectionFactory.CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction();

        // Khóa đơn trước khi đọc payment để không xóa đơn đồng thời với lúc tạo QR mới.
        using (var orderLock = new SqlCommand(
                   "SELECT OrderID FROM dbo.Orders WITH (UPDLOCK, HOLDLOCK) WHERE OrderID = @OrderID;",
                   connection, transaction))
        {
            orderLock.Parameters.Add("@OrderID", SqlDbType.Int).Value = orderId;
            if (orderLock.ExecuteScalar() is null)
            {
                throw new KeyNotFoundException($"Không tìm thấy đơn hàng có mã {orderId}.");
            }
        }

        const string routeHistorySql = "SELECT COUNT(1) FROM dbo.RouteStops WITH (UPDLOCK, HOLDLOCK) WHERE OrderID = @OrderID;";
        using (var routeHistory = new SqlCommand(routeHistorySql, connection, transaction))
        {
            routeHistory.Parameters.Add("@OrderID", SqlDbType.Int).Value = orderId;
            if (Convert.ToInt32(routeHistory.ExecuteScalar()) > 0)
                throw new InvalidOperationException("Không thể xóa đơn đã có lịch sử điều phối; dữ liệu này được giữ để đối chiếu tuyến giao.");
        }

        const string activePaymentSql = """
            SELECT TOP (1) PaymentStatus
            FROM dbo.Payments
            WHERE OrderID = @OrderID AND PaymentStatus IN (N'Pending', N'Paid')
            ORDER BY PaymentID DESC;
            """;
        using (var paymentCommand = new SqlCommand(activePaymentSql, connection, transaction))
        {
            paymentCommand.Parameters.Add("@OrderID", SqlDbType.Int).Value = orderId;
            if (paymentCommand.ExecuteScalar() is string)
            {
                throw new InvalidOperationException(
                    "Không thể xóa đơn đang có giao dịch MoMo chờ xử lý hoặc đã thanh toán.");
            }
        }

        using (var historyCommand = new SqlCommand(deleteHistorySql, connection, transaction))
        {
            historyCommand.Parameters.Add("@OrderID", SqlDbType.Int).Value = orderId;
            historyCommand.ExecuteNonQuery();
        }

        using var orderCommand = new SqlCommand(deleteOrderSql, connection, transaction);
        orderCommand.Parameters.Add("@OrderID", SqlDbType.Int).Value = orderId;

        if (orderCommand.ExecuteNonQuery() == 0)
        {
            throw new KeyNotFoundException($"Không tìm thấy đơn hàng có mã {orderId}.");
        }

        transaction.Commit();
    }

    private static void InsertStatusHistory(
        SqlConnection connection,
        SqlTransaction transaction,
        int orderId,
        OrderStatus? previousStatus,
        OrderStatus newStatus,
        string note)
    {
        const string sql = """
            INSERT INTO dbo.OrderStatusHistory
                (OrderID, PreviousStatus, NewStatus, Note)
            VALUES
                (@OrderID, @PreviousStatus, @NewStatus, @Note);
            """;

        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.Add("@OrderID", SqlDbType.Int).Value = orderId;
        command.Parameters.Add("@PreviousStatus", SqlDbType.NVarChar, 20).Value =
            (object?)previousStatus?.ToString() ?? DBNull.Value;
        command.Parameters.Add("@NewStatus", SqlDbType.NVarChar, 20).Value = newStatus.ToString();
        command.Parameters.Add("@Note", SqlDbType.NVarChar, 500).Value = note;
        command.ExecuteNonQuery();
    }

    private static OrderStatus ParseStatus(string statusValue)
    {
        if (!Enum.TryParse<OrderStatus>(statusValue, ignoreCase: true, out var status)
            || !Enum.IsDefined(status))
        {
            throw new InvalidOperationException($"Trạng thái đơn hàng '{statusValue}' không hợp lệ trong cơ sở dữ liệu.");
        }

        return status;
    }

    private static PaymentStatus ParsePaymentStatus(string statusValue)
    {
        if (!Enum.TryParse<PaymentStatus>(statusValue, ignoreCase: true, out var status)
            || !Enum.IsDefined(status))
        {
            throw new InvalidOperationException($"Trạng thái thanh toán '{statusValue}' không hợp lệ trong cơ sở dữ liệu.");
        }

        return status;
    }

    private static OrderStatusHistory MapStatusHistory(SqlDataReader reader)
    {
        var previousStatusOrdinal = reader.GetOrdinal("PreviousStatus");
        var noteOrdinal = reader.GetOrdinal("Note");

        return new OrderStatusHistory
        {
            Id = reader.GetInt32(reader.GetOrdinal("HistoryID")),
            OrderId = reader.GetInt32(reader.GetOrdinal("OrderID")),
            PreviousStatus = reader.IsDBNull(previousStatusOrdinal)
                ? null
                : ParseStatus(reader.GetString(previousStatusOrdinal)),
            NewStatus = ParseStatus(reader.GetString(reader.GetOrdinal("NewStatus"))),
            ChangedAt = reader.GetDateTime(reader.GetOrdinal("ChangedAt")),
            Note = reader.IsDBNull(noteOrdinal) ? null : reader.GetString(noteOrdinal)
        };
    }

    private static void AddOrderParameters(SqlCommand command, Order order)
    {
        command.Parameters.Add("@OrderCode", SqlDbType.NVarChar, 50).Value = order.OrderCode;
        command.Parameters.Add("@CustomerID", SqlDbType.Int).Value = order.CustomerId;
        command.Parameters.Add("@DriverID", SqlDbType.Int).Value = order.DriverId.HasValue
            ? order.DriverId.Value
            : DBNull.Value;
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
        command.Parameters.Add("@ServiceType", SqlDbType.NVarChar, 20).Value = order.ServiceType.ToString();
    }

    private static void AddOrderSearchParameters(SqlCommand command, string keyword)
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
            DriverId = reader.IsDBNull(reader.GetOrdinal("DriverID"))
                ? null
                : reader.GetInt32(reader.GetOrdinal("DriverID")),
            DriverName = reader.IsDBNull(reader.GetOrdinal("DriverName"))
                ? string.Empty
                : reader.GetString(reader.GetOrdinal("DriverName")),
            OrderDate = reader.GetDateTime(reader.GetOrdinal("OrderDate")),
            PickupAddress = reader.GetString(reader.GetOrdinal("PickupAddress")),
            DeliveryAddress = reader.GetString(reader.GetOrdinal("DeliveryAddress")),
            RecipientName = reader.GetString(reader.GetOrdinal("RecipientName")),
            RecipientPhone = reader.GetString(reader.GetOrdinal("RecipientPhone")),
            WeightKg = reader.IsDBNull(weightOrdinal) ? null : reader.GetDecimal(weightOrdinal),
            ShippingFee = reader.GetDecimal(reader.GetOrdinal("ShippingFee")),
            ServiceType = ParseServiceType(reader.GetString(reader.GetOrdinal("ServiceType"))),
            Status = status,
            PaymentStatus = ParsePaymentStatus(reader.GetString(reader.GetOrdinal("PaymentStatus")))
        };
    }

    private static ShippingServiceType ParseServiceType(string serviceTypeValue)
    {
        if (!Enum.TryParse<ShippingServiceType>(serviceTypeValue, ignoreCase: true, out var serviceType) ||
            !Enum.IsDefined(serviceType))
        {
            throw new InvalidOperationException($"Loại dịch vụ '{serviceTypeValue}' không hợp lệ trong cơ sở dữ liệu.");
        }

        return serviceType;
    }
}
