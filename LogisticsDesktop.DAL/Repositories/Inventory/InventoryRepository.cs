using System.Data;
using LogisticsDesktop.DAL.Database;
using LogisticsDesktop.DAL.Interfaces;
using LogisticsDesktop.DTO.Models;
using Microsoft.Data.SqlClient;

namespace LogisticsDesktop.DAL.Repositories;

public sealed partial class InventoryRepository : IInventoryRepository
{
    private readonly DbConnectionFactory _connectionFactory;

    public InventoryRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
    }

    /// <summary>Lấy danh sách kho; activeOnly chỉ lấy kho đang hoạt động.</summary>
    public IReadOnlyList<Warehouse> GetWarehouses(bool activeOnly = false)
    {
        const string sql = """
            SELECT WarehouseID, WarehouseCode, WarehouseName, Address, IsActive
            FROM dbo.Warehouses
            WHERE @ActiveOnly = 0 OR IsActive = 1
            ORDER BY WarehouseCode;
            """;

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@ActiveOnly", SqlDbType.Bit).Value = activeOnly;
        connection.Open();

        using var reader = command.ExecuteReader();
        var result = new List<Warehouse>();
        while (reader.Read())
        {
            result.Add(new Warehouse
            {
                Id = reader.GetInt32(0),
                Code = reader.GetString(1),
                Name = reader.GetString(2),
                Address = reader.GetString(3),
                IsActive = reader.GetBoolean(4)
            });
        }

        return result.AsReadOnly();
    }

    /// <summary>Tạo kho và trả về mã được cấp.</summary>
    public int AddWarehouse(Warehouse warehouse)
    {
        const string sql = """
            INSERT INTO dbo.Warehouses (WarehouseCode, WarehouseName, Address, IsActive)
            OUTPUT INSERTED.WarehouseID
            VALUES (@Code, @Name, @Address, @IsActive);
            """;

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(sql, connection);
        AddWarehouseParameters(command, warehouse);
        connection.Open();
        return Convert.ToInt32(command.ExecuteScalar());
    }

    /// <summary>Cập nhật thông tin kho.</summary>
    public void UpdateWarehouse(Warehouse warehouse)
    {
        const string sql = """
            UPDATE dbo.Warehouses
            SET WarehouseCode = @Code,
                WarehouseName = @Name,
                Address = @Address,
                IsActive = @IsActive
            WHERE WarehouseID = @WarehouseID;
            """;

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(sql, connection);
        AddWarehouseParameters(command, warehouse);
        command.Parameters.Add("@WarehouseID", SqlDbType.Int).Value = warehouse.Id;
        connection.Open();
        if (command.ExecuteNonQuery() == 0)
            throw new KeyNotFoundException($"Không tìm thấy kho có mã {warehouse.Id}.");
    }

    /// <summary>Lấy mặt hàng theo từ khóa và trạng thái hoạt động.</summary>
    public IReadOnlyList<InventoryItem> GetItems(string? keyword = null, bool activeOnly = false)
    {
        const string sql = """
            SELECT ItemID, SKU, ItemName, Category, Unit, ReorderLevel, IsActive
            FROM dbo.InventoryItems
            WHERE (@ActiveOnly = 0 OR IsActive = 1)
              AND (@Keyword = N'' OR SKU LIKE @Pattern OR ItemName LIKE @Pattern OR Category LIKE @Pattern)
            ORDER BY SKU;
            """;

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@ActiveOnly", SqlDbType.Bit).Value = activeOnly;
        AddKeyword(command, keyword);
        connection.Open();

        using var reader = command.ExecuteReader();
        var result = new List<InventoryItem>();
        while (reader.Read())
        {
            result.Add(new InventoryItem
            {
                Id = reader.GetInt32(0),
                SKU = reader.GetString(1),
                Name = reader.GetString(2),
                Category = reader.GetString(3),
                Unit = reader.GetString(4),
                ReorderLevel = reader.GetDecimal(5),
                IsActive = reader.GetBoolean(6)
            });
        }

        return result.AsReadOnly();
    }

    /// <summary>Tạo mặt hàng và trả về mã được cấp.</summary>
    public int AddItem(InventoryItem item)
    {
        const string sql = """
            INSERT INTO dbo.InventoryItems (SKU, ItemName, Category, Unit, ReorderLevel, IsActive)
            OUTPUT INSERTED.ItemID
            VALUES (@SKU, @Name, @Category, @Unit, @ReorderLevel, @IsActive);
            """;

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(sql, connection);
        AddItemParameters(command, item);
        connection.Open();
        return Convert.ToInt32(command.ExecuteScalar());
    }

    /// <summary>Cập nhật thông tin mặt hàng.</summary>
    public void UpdateItem(InventoryItem item)
    {
        const string sql = """
            UPDATE dbo.InventoryItems
            SET SKU = @SKU,
                ItemName = @Name,
                Category = @Category,
                Unit = @Unit,
                ReorderLevel = @ReorderLevel,
                IsActive = @IsActive
            WHERE ItemID = @ItemID;
            """;

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(sql, connection);
        AddItemParameters(command, item);
        command.Parameters.Add("@ItemID", SqlDbType.Int).Value = item.Id;
        connection.Open();
        if (command.ExecuteNonQuery() == 0)
            throw new KeyNotFoundException($"Không tìm thấy mặt hàng có mã {item.Id}.");
    }

}
