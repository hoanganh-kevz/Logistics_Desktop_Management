using System.Data;
using LogisticsDesktop.DAL.Database;
using LogisticsDesktop.DAL.Interfaces;
using LogisticsDesktop.DTO.Models;
using Microsoft.Data.SqlClient;

namespace LogisticsDesktop.DAL.Repositories;

public sealed partial class InventoryRepository
{
    /// <summary>Ghi phiếu nhập xuất và cập nhật số dư tồn kho.</summary>
    public int RecordMovement(InventoryMovement movement)
    {
        using var connection = _connectionFactory.CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);

        try
        {
            EnsureActiveWarehouseAndItem(connection, transaction, movement.WarehouseId, movement.ItemId);
            UpdateStockQuantity(connection, transaction, movement);
            var movementId = InsertMovement(connection, transaction, movement);
            transaction.Commit();
            return movementId;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    private static void UpdateStockQuantity(SqlConnection connection, SqlTransaction transaction,
        InventoryMovement movement)
    {
        var current = GetLockedQuantity(connection, transaction, movement.WarehouseId, movement.ItemId);
        if (current is null)
        {
            if (movement.Type == InventoryMovementType.Outbound)
                throw new InvalidOperationException("Mặt hàng chưa có tồn kho tại kho này, không thể xuất.");
            InsertStock(connection, transaction, movement);
            return;
        }

        var newQuantity = movement.Type == InventoryMovementType.Inbound
            ? current.Value + movement.Quantity : current.Value - movement.Quantity;
        if (newQuantity < 0)
            throw new InvalidOperationException(
                $"Tồn kho hiện tại chỉ còn {current.Value:N3}; không đủ để xuất {movement.Quantity:N3}.");
        SetStockQuantity(connection, transaction, movement, newQuantity);
    }

    private static void InsertStock(SqlConnection connection, SqlTransaction transaction, InventoryMovement movement)
    {
        const string sql = """
            INSERT INTO dbo.WarehouseInventory (WarehouseID, ItemID, Quantity, UpdatedAt)
            VALUES (@WarehouseID, @ItemID, @Quantity, SYSUTCDATETIME());
            """;
        using var command = new SqlCommand(sql, connection, transaction);
        AddStockParameters(command, movement);
        command.ExecuteNonQuery();
    }

    private static void SetStockQuantity(SqlConnection connection, SqlTransaction transaction,
        InventoryMovement movement, decimal newQuantity)
    {
        const string sql = """
            UPDATE dbo.WarehouseInventory SET Quantity = @Quantity, UpdatedAt = SYSUTCDATETIME()
            WHERE WarehouseID = @WarehouseID AND ItemID = @ItemID;
            """;
        using var command = new SqlCommand(sql, connection, transaction);
        AddStockParameters(command, movement, newQuantity);
        command.ExecuteNonQuery();
    }

    private static int InsertMovement(SqlConnection connection, SqlTransaction transaction, InventoryMovement movement)
    {
        const string sql = """
            INSERT INTO dbo.InventoryMovements
                (ReferenceNumber, WarehouseID, ItemID, MovementType, Quantity, UnitCost, Note, CreatedBy)
            OUTPUT INSERTED.MovementID
            VALUES
                (@ReferenceNumber, @WarehouseID, @ItemID, @MovementType, @Quantity, @UnitCost, @Note, @CreatedBy);
            """;
        using var command = new SqlCommand(sql, connection, transaction);
        AddMovementParameters(command, movement);
        return Convert.ToInt32(command.ExecuteScalar());
    }

    private static void EnsureActiveWarehouseAndItem(
        SqlConnection connection, SqlTransaction transaction, int warehouseId, int itemId)
    {
        const string sql = """
            SELECT COUNT(1)
            FROM dbo.Warehouses AS w
            CROSS JOIN dbo.InventoryItems AS i
            WHERE w.WarehouseID = @WarehouseID AND w.IsActive = 1
              AND i.ItemID = @ItemID AND i.IsActive = 1;
            """;
        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.Add("@WarehouseID", SqlDbType.Int).Value = warehouseId;
        command.Parameters.Add("@ItemID", SqlDbType.Int).Value = itemId;
        if (Convert.ToInt32(command.ExecuteScalar()) == 0)
            throw new InvalidOperationException("Kho hoặc mặt hàng không tồn tại hay đã ngừng hoạt động.");
    }

    private static decimal? GetLockedQuantity(
        SqlConnection connection, SqlTransaction transaction, int warehouseId, int itemId)
    {
        const string sql = """
            SELECT Quantity
            FROM dbo.WarehouseInventory WITH (UPDLOCK, HOLDLOCK)
            WHERE WarehouseID = @WarehouseID AND ItemID = @ItemID;
            """;
        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.Add("@WarehouseID", SqlDbType.Int).Value = warehouseId;
        command.Parameters.Add("@ItemID", SqlDbType.Int).Value = itemId;
        var value = command.ExecuteScalar();
        return value is null or DBNull ? null : Convert.ToDecimal(value);
    }

}
