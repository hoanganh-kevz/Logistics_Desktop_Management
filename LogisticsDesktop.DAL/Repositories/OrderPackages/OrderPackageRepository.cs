using System.Data;
using LogisticsDesktop.DAL.Database;
using LogisticsDesktop.DAL.Interfaces;
using LogisticsDesktop.DTO.Models;
using Microsoft.Data.SqlClient;

namespace LogisticsDesktop.DAL.Repositories;

public sealed partial class OrderPackageRepository : IOrderPackageRepository
{
    private readonly DbConnectionFactory _connectionFactory;

    public OrderPackageRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
    }

    /// <summary>Lấy các kiện thuộc một đơn hàng.</summary>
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

    /// <summary>Kiểm tra đơn còn nằm trên tuyến chưa hoàn tất hay không.</summary>
    public bool HasOpenRoute(int orderId)
    {
        const string sql = "SELECT COUNT(1) FROM dbo.RouteStops WHERE OrderID = @OrderID AND IsOpen = 1;";
        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@OrderID", SqlDbType.Int).Value = orderId;
        connection.Open();
        return Convert.ToInt32(command.ExecuteScalar()) > 0;
    }

    /// <summary>Lấy các dòng hàng hóa thuộc một đơn hàng.</summary>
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

    /// <summary>Thêm kiện vào đơn và trả về mã kiện.</summary>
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

        return ExecuteForEditableOrder(package.OrderId, (connection, transaction) =>
        {
            using var command = new SqlCommand(sql, connection, transaction);
            AddPackageParameters(command, package);
            using var reader = command.ExecuteReader();
            if (!reader.Read())
                throw new InvalidOperationException("Không thể tạo kiện hàng.");

            package.Id = reader.GetInt32(0);
            package.CreatedAt = reader.GetDateTime(1);
            return package.Id;
        });
    }

    /// <summary>Cập nhật thông tin kiện.</summary>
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

        ExecuteForEditableOrder(package.OrderId, (connection, transaction) =>
        {
            using var command = new SqlCommand(sql, connection, transaction);
            AddPackageParameters(command, package);
            command.Parameters.Add("@PackageID", SqlDbType.Int).Value = package.Id;
            if (command.ExecuteNonQuery() == 0)
                throw new KeyNotFoundException("Không tìm thấy kiện hàng trong đơn đã chọn.");
        });
    }

    /// <summary>Xóa kiện khỏi đơn nếu các ràng buộc cho phép.</summary>
    public void DeletePackage(int orderId, int packageId)
    {
        const string sql = "DELETE FROM dbo.Packages WHERE OrderID = @OrderID AND PackageID = @PackageID;";
        ExecuteForEditableOrder(orderId, (connection, transaction) =>
        {
            using var command = new SqlCommand(sql, connection, transaction);
            command.Parameters.Add("@OrderID", SqlDbType.Int).Value = orderId;
            command.Parameters.Add("@PackageID", SqlDbType.Int).Value = packageId;
            if (command.ExecuteNonQuery() == 0)
                throw new KeyNotFoundException("Không tìm thấy kiện hàng cần xóa.");
        });
    }

}
