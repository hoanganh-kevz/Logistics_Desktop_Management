using System.Data;
using LogisticsDesktop.DAL.Database;
using LogisticsDesktop.DAL.Interfaces;
using LogisticsDesktop.DTO.Models;
using Microsoft.Data.SqlClient;

namespace LogisticsDesktop.DAL.Repositories;

public sealed partial class InventoryRepository
{
    /// <summary>Lấy số dư tồn kho của một kho theo từ khóa mặt hàng.</summary>
    public IReadOnlyList<InventoryBalance> GetBalances(int warehouseId, string? keyword = null)
    {
        const string sql = """
            SELECT w.WarehouseID, w.WarehouseCode, w.WarehouseName,
                   i.ItemID, i.SKU, i.ItemName, i.Category, i.Unit,
                   COALESCE(s.Quantity, 0) AS Quantity, i.ReorderLevel
            FROM dbo.Warehouses AS w
            CROSS JOIN dbo.InventoryItems AS i
            LEFT JOIN dbo.WarehouseInventory AS s
              ON s.WarehouseID = w.WarehouseID AND s.ItemID = i.ItemID
            WHERE w.WarehouseID = @WarehouseID
              AND (@Keyword = N'' OR i.SKU LIKE @Pattern OR i.ItemName LIKE @Pattern OR i.Category LIKE @Pattern)
            ORDER BY i.SKU;
            """;

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@WarehouseID", SqlDbType.Int).Value = warehouseId;
        AddKeyword(command, keyword);
        connection.Open();

        using var reader = command.ExecuteReader();
        var result = new List<InventoryBalance>();
        while (reader.Read())
        {
            result.Add(new InventoryBalance
            {
                WarehouseId = reader.GetInt32(0),
                WarehouseCode = reader.GetString(1),
                WarehouseName = reader.GetString(2),
                ItemId = reader.GetInt32(3),
                SKU = reader.GetString(4),
                ItemName = reader.GetString(5),
                Category = reader.GetString(6),
                Unit = reader.GetString(7),
                Quantity = reader.GetDecimal(8),
                ReorderLevel = reader.GetDecimal(9)
            });
        }

        return result.AsReadOnly();
    }

    /// <summary>Lấy lịch sử nhập xuất, có thể lọc theo kho và mặt hàng.</summary>
    public IReadOnlyList<InventoryMovement> GetMovements(int? warehouseId = null, int? itemId = null)
    {
        const string sql = """
            SELECT TOP (500) m.MovementID, m.ReferenceNumber, m.WarehouseID, w.WarehouseName,
                   m.ItemID, i.SKU, i.ItemName, m.MovementType, m.Quantity, m.UnitCost,
                   m.Note, m.CreatedBy, m.CreatedAt
            FROM dbo.InventoryMovements AS m
            INNER JOIN dbo.Warehouses AS w ON w.WarehouseID = m.WarehouseID
            INNER JOIN dbo.InventoryItems AS i ON i.ItemID = m.ItemID
            WHERE (@WarehouseID IS NULL OR m.WarehouseID = @WarehouseID)
              AND (@ItemID IS NULL OR m.ItemID = @ItemID)
            ORDER BY m.CreatedAt DESC, m.MovementID DESC;
            """;

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@WarehouseID", SqlDbType.Int).Value = (object?)warehouseId ?? DBNull.Value;
        command.Parameters.Add("@ItemID", SqlDbType.Int).Value = (object?)itemId ?? DBNull.Value;
        connection.Open();

        using var reader = command.ExecuteReader();
        var result = new List<InventoryMovement>();
        while (reader.Read())
        {
            result.Add(MapMovement(reader));
        }

        return result.AsReadOnly();
    }

}
