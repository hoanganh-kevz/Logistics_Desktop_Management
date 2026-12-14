using System.Data;
using LogisticsDesktop.DAL.Database;
using LogisticsDesktop.DAL.Interfaces;
using LogisticsDesktop.DTO.Models;
using Microsoft.Data.SqlClient;

namespace LogisticsDesktop.DAL.Repositories;

public sealed partial class InventoryRepository
{
    public int RecordMovement(InventoryMovement movement)
    {
        using var connection = _connectionFactory.CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);

        try
        {
            EnsureActiveWarehouseAndItem(connection, transaction, movement.WarehouseId, movement.ItemId);

            decimal? currentQuantity = GetLockedQuantity(
                connection, transaction, movement.WarehouseId, movement.ItemId);

            if (currentQuantity is null)
            {
                if (movement.Type == InventoryMovementType.Outbound)
                    throw new InvalidOperationException("Mặt hàng chưa có tồn kho tại kho này, không thể xuất.");

                const string insertStockSql = """
                    INSERT INTO dbo.WarehouseInventory (WarehouseID, ItemID, Quantity, UpdatedAt)
                    VALUES (@WarehouseID, @ItemID, @Quantity, SYSUTCDATETIME());
                    """;
                using var insertStock = new SqlCommand(insertStockSql, connection, transaction);
                AddStockParameters(insertStock, movement);
                insertStock.ExecuteNonQuery();
            }
            else
            {
                var newQuantity = movement.Type == InventoryMovementType.Inbound
                    ? currentQuantity.Value + movement.Quantity
                    : currentQuantity.Value - movement.Quantity;

                if (newQuantity < 0)
                    throw new InvalidOperationException($"Tồn kho hiện tại chỉ còn {currentQuantity.Value:N3}; không đủ để xuất {movement.Quantity:N3}.");

                const string updateStockSql = """
                    UPDATE dbo.WarehouseInventory
                    SET Quantity = @Quantity, UpdatedAt = SYSUTCDATETIME()
                    WHERE WarehouseID = @WarehouseID AND ItemID = @ItemID;
                    """;
                using var updateStock = new SqlCommand(updateStockSql, connection, transaction);
                AddStockParameters(updateStock, movement, newQuantity);
                updateStock.ExecuteNonQuery();
            }

            const string insertMovementSql = """
                INSERT INTO dbo.InventoryMovements
                    (ReferenceNumber, WarehouseID, ItemID, MovementType, Quantity, UnitCost, Note, CreatedBy)
                OUTPUT INSERTED.MovementID
                VALUES
                    (@ReferenceNumber, @WarehouseID, @ItemID, @MovementType, @Quantity, @UnitCost, @Note, @CreatedBy);
                """;
            using var insertMovement = new SqlCommand(insertMovementSql, connection, transaction);
            AddMovementParameters(insertMovement, movement);
            var movementId = Convert.ToInt32(insertMovement.ExecuteScalar());

            transaction.Commit();
            return movementId;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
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
