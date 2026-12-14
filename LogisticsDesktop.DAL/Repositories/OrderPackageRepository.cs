using System.Data;
using LogisticsDesktop.DAL.Database;
using LogisticsDesktop.DAL.Interfaces;
using LogisticsDesktop.DTO.Models;
using Microsoft.Data.SqlClient;

namespace LogisticsDesktop.DAL.Repositories;

public sealed class OrderPackageRepository : IOrderPackageRepository
{
    private readonly DbConnectionFactory _connectionFactory;

    public OrderPackageRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
    }

    public IReadOnlyList<Package> GetPackages(int orderId)
    {
        const string sql = """
            SELECT PackageID, OrderID, Description, ActualWeightKg, LengthCm, WidthCm,
                   HeightCm, IsFragile, DeclaredValue, ItemCategory, HandlingInstructions,
                   Status, CreatedAt
            FROM dbo.Packages
            WHERE OrderID = @OrderID
            ORDER BY PackageID;
            """;

        var packages = new List<Package>();
        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@OrderID", SqlDbType.Int).Value = orderId;
        connection.Open();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            packages.Add(MapPackage(reader));
        }

        return packages.AsReadOnly();
    }

    public IReadOnlyList<OrderDetail> GetDetails(int orderId)
    {
        const string sql = """
            SELECT OrderDetailID, OrderID, ProductName, Quantity, UnitPrice
            FROM dbo.OrderDetails
            WHERE OrderID = @OrderID
            ORDER BY OrderDetailID;
            """;

        var details = new List<OrderDetail>();
        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@OrderID", SqlDbType.Int).Value = orderId;
        connection.Open();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            details.Add(MapDetail(reader));
        }

        return details.AsReadOnly();
    }

    public int AddPackage(Package package)
    {
        const string sql = """
            INSERT INTO dbo.Packages
                (OrderID, Description, ActualWeightKg, LengthCm, WidthCm, HeightCm,
                 IsFragile, DeclaredValue, ItemCategory, HandlingInstructions, Status)
            OUTPUT INSERTED.PackageID, INSERTED.CreatedAt
            VALUES
                (@OrderID, @Description, @ActualWeightKg, @LengthCm, @WidthCm, @HeightCm,
                 @IsFragile, @DeclaredValue, @ItemCategory, @HandlingInstructions, @Status);
            """;

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(sql, connection);
        AddPackageParameters(command, package);
        connection.Open();
        using var reader = command.ExecuteReader();
        if (!reader.Read())
        {
            throw new InvalidOperationException("Không thể tạo kiện hàng.");
        }

        package.Id = reader.GetInt32(0);
        package.CreatedAt = reader.GetDateTime(1);
        return package.Id;
    }

    public void UpdatePackage(Package package)
    {
        const string sql = """
            UPDATE dbo.Packages
            SET Description = @Description,
                ActualWeightKg = @ActualWeightKg,
                LengthCm = @LengthCm,
                WidthCm = @WidthCm,
                HeightCm = @HeightCm,
                IsFragile = @IsFragile,
                DeclaredValue = @DeclaredValue,
                ItemCategory = @ItemCategory,
                HandlingInstructions = @HandlingInstructions,
                Status = @Status
            WHERE PackageID = @PackageID AND OrderID = @OrderID;
            """;

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(sql, connection);
        AddPackageParameters(command, package);
        command.Parameters.Add("@PackageID", SqlDbType.Int).Value = package.Id;
        connection.Open();
        if (command.ExecuteNonQuery() == 0)
        {
            throw new KeyNotFoundException("Không tìm thấy kiện hàng trong đơn đã chọn.");
        }
    }

    public void DeletePackage(int orderId, int packageId)
    {
        const string sql = "DELETE FROM dbo.Packages WHERE OrderID = @OrderID AND PackageID = @PackageID;";
        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@OrderID", SqlDbType.Int).Value = orderId;
        command.Parameters.Add("@PackageID", SqlDbType.Int).Value = packageId;
        connection.Open();
        if (command.ExecuteNonQuery() == 0)
        {
            throw new KeyNotFoundException("Không tìm thấy kiện hàng cần xóa.");
        }
    }

    public int AddDetail(OrderDetail detail)
    {
        const string sql = """
            INSERT INTO dbo.OrderDetails (OrderID, ProductName, Quantity, UnitPrice)
            OUTPUT INSERTED.OrderDetailID
            VALUES (@OrderID, @ProductName, @Quantity, @UnitPrice);
            """;

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(sql, connection);
        AddDetailParameters(command, detail);
        connection.Open();
        detail.Id = Convert.ToInt32(command.ExecuteScalar());
        return detail.Id;
    }

    public void UpdateDetail(OrderDetail detail)
    {
        const string sql = """
            UPDATE dbo.OrderDetails
            SET ProductName = @ProductName, Quantity = @Quantity, UnitPrice = @UnitPrice
            WHERE OrderDetailID = @OrderDetailID AND OrderID = @OrderID;
            """;

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(sql, connection);
        AddDetailParameters(command, detail);
        command.Parameters.Add("@OrderDetailID", SqlDbType.Int).Value = detail.Id;
        connection.Open();
        if (command.ExecuteNonQuery() == 0)
        {
            throw new KeyNotFoundException("Không tìm thấy dòng hàng cần cập nhật.");
        }
    }

    public void DeleteDetail(int orderId, int detailId)
    {
        const string sql = "DELETE FROM dbo.OrderDetails WHERE OrderID = @OrderID AND OrderDetailID = @OrderDetailID;";
        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@OrderID", SqlDbType.Int).Value = orderId;
        command.Parameters.Add("@OrderDetailID", SqlDbType.Int).Value = detailId;
        connection.Open();
        if (command.ExecuteNonQuery() == 0)
        {
            throw new KeyNotFoundException("Không tìm thấy dòng hàng cần xóa.");
        }
    }

    private static Package MapPackage(SqlDataReader reader)
    {
        if (!Enum.TryParse<PackageStatus>(reader.GetString(reader.GetOrdinal("Status")), true, out var status) ||
            !Enum.IsDefined(status))
        {
            throw new InvalidOperationException("Trạng thái kiện hàng trong cơ sở dữ liệu không hợp lệ.");
        }

        return new Package
        {
            Id = reader.GetInt32(reader.GetOrdinal("PackageID")),
            OrderId = reader.GetInt32(reader.GetOrdinal("OrderID")),
            Description = reader.GetString(reader.GetOrdinal("Description")),
            ActualWeightKg = reader.GetDecimal(reader.GetOrdinal("ActualWeightKg")),
            LengthCm = reader.GetDecimal(reader.GetOrdinal("LengthCm")),
            WidthCm = reader.GetDecimal(reader.GetOrdinal("WidthCm")),
            HeightCm = reader.GetDecimal(reader.GetOrdinal("HeightCm")),
            IsFragile = reader.GetBoolean(reader.GetOrdinal("IsFragile")),
            DeclaredValue = reader.GetDecimal(reader.GetOrdinal("DeclaredValue")),
            ItemCategory = reader.GetString(reader.GetOrdinal("ItemCategory")),
            HandlingInstructions = reader.GetString(reader.GetOrdinal("HandlingInstructions")),
            Status = status,
            CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt"))
        };
    }

    private static OrderDetail MapDetail(SqlDataReader reader) => new()
    {
        Id = reader.GetInt32(reader.GetOrdinal("OrderDetailID")),
        OrderId = reader.GetInt32(reader.GetOrdinal("OrderID")),
        ProductName = reader.GetString(reader.GetOrdinal("ProductName")),
        Quantity = reader.GetInt32(reader.GetOrdinal("Quantity")),
        UnitPrice = reader.GetDecimal(reader.GetOrdinal("UnitPrice"))
    };

    private static void AddPackageParameters(SqlCommand command, Package package)
    {
        command.Parameters.Add("@OrderID", SqlDbType.Int).Value = package.OrderId;
        command.Parameters.Add("@Description", SqlDbType.NVarChar, 250).Value = package.Description.Trim();
        AddDecimal(command, "@ActualWeightKg", package.ActualWeightKg, 12, 3);
        AddDecimal(command, "@LengthCm", package.LengthCm, 10, 2);
        AddDecimal(command, "@WidthCm", package.WidthCm, 10, 2);
        AddDecimal(command, "@HeightCm", package.HeightCm, 10, 2);
        command.Parameters.Add("@IsFragile", SqlDbType.Bit).Value = package.IsFragile;
        AddDecimal(command, "@DeclaredValue", package.DeclaredValue, 18, 2);
        command.Parameters.Add("@ItemCategory", SqlDbType.NVarChar, 100).Value = package.ItemCategory.Trim();
        command.Parameters.Add("@HandlingInstructions", SqlDbType.NVarChar, 500).Value = package.HandlingInstructions.Trim();
        command.Parameters.Add("@Status", SqlDbType.NVarChar, 30).Value = package.Status.ToString();
    }

    private static void AddDetailParameters(SqlCommand command, OrderDetail detail)
    {
        command.Parameters.Add("@OrderID", SqlDbType.Int).Value = detail.OrderId;
        command.Parameters.Add("@ProductName", SqlDbType.NVarChar, 150).Value = detail.ProductName.Trim();
        command.Parameters.Add("@Quantity", SqlDbType.Int).Value = detail.Quantity;
        AddDecimal(command, "@UnitPrice", detail.UnitPrice, 18, 2);
    }

    private static void AddDecimal(SqlCommand command, string name, decimal value, byte precision, byte scale)
    {
        var parameter = command.Parameters.Add(name, SqlDbType.Decimal);
        parameter.Precision = precision;
        parameter.Scale = scale;
        parameter.Value = value;
    }
}
