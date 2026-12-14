using System.Data;
using LogisticsDesktop.DAL.Database;
using LogisticsDesktop.DAL.Interfaces;
using LogisticsDesktop.DTO.Models;
using Microsoft.Data.SqlClient;

namespace LogisticsDesktop.DAL.Repositories;

public sealed class InventoryRepository : IInventoryRepository
{
    private readonly DbConnectionFactory _connectionFactory;

    public InventoryRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
    }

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

    private static InventoryMovement MapMovement(SqlDataReader reader) => new()
    {
        Id = reader.GetInt32(0),
        ReferenceNumber = reader.GetString(1),
        WarehouseId = reader.GetInt32(2),
        WarehouseName = reader.GetString(3),
        ItemId = reader.GetInt32(4),
        SKU = reader.GetString(5),
        ItemName = reader.GetString(6),
        Type = reader.GetString(7) == "Inbound" ? InventoryMovementType.Inbound : InventoryMovementType.Outbound,
        Quantity = reader.GetDecimal(8),
        UnitCost = reader.GetDecimal(9),
        Note = reader.GetString(10),
        CreatedBy = reader.GetString(11),
        CreatedAt = reader.GetDateTime(12)
    };

    private static void AddWarehouseParameters(SqlCommand command, Warehouse warehouse)
    {
        command.Parameters.Add("@Code", SqlDbType.NVarChar, 20).Value = warehouse.Code;
        command.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = warehouse.Name;
        command.Parameters.Add("@Address", SqlDbType.NVarChar, 255).Value = warehouse.Address;
        command.Parameters.Add("@IsActive", SqlDbType.Bit).Value = warehouse.IsActive;
    }

    private static void AddItemParameters(SqlCommand command, InventoryItem item)
    {
        command.Parameters.Add("@SKU", SqlDbType.NVarChar, 50).Value = item.SKU;
        command.Parameters.Add("@Name", SqlDbType.NVarChar, 150).Value = item.Name;
        command.Parameters.Add("@Category", SqlDbType.NVarChar, 100).Value = item.Category;
        command.Parameters.Add("@Unit", SqlDbType.NVarChar, 20).Value = item.Unit;
        command.Parameters.Add("@ReorderLevel", SqlDbType.Decimal).SetPrecisionScale(18, 3).Value = item.ReorderLevel;
        command.Parameters.Add("@IsActive", SqlDbType.Bit).Value = item.IsActive;
    }

    private static void AddKeyword(SqlCommand command, string? keyword)
    {
        var trimmedKeyword = keyword?.Trim() ?? string.Empty;
        command.Parameters.Add("@Keyword", SqlDbType.NVarChar, 4000).Value = trimmedKeyword;
        command.Parameters.Add("@Pattern", SqlDbType.NVarChar, 4000).Value = $"%{trimmedKeyword}%";
    }

    private static void AddStockParameters(SqlCommand command, InventoryMovement movement, decimal? quantity = null)
    {
        command.Parameters.Add("@WarehouseID", SqlDbType.Int).Value = movement.WarehouseId;
        command.Parameters.Add("@ItemID", SqlDbType.Int).Value = movement.ItemId;
        var quantityParameter = command.Parameters.Add("@Quantity", SqlDbType.Decimal);
        quantityParameter.SetPrecisionScale(18, 3);
        quantityParameter.Value = quantity ?? movement.Quantity;
    }

    private static void AddMovementParameters(SqlCommand command, InventoryMovement movement)
    {
        command.Parameters.Add("@ReferenceNumber", SqlDbType.NVarChar, 60).Value = movement.ReferenceNumber;
        command.Parameters.Add("@WarehouseID", SqlDbType.Int).Value = movement.WarehouseId;
        command.Parameters.Add("@ItemID", SqlDbType.Int).Value = movement.ItemId;
        command.Parameters.Add("@MovementType", SqlDbType.NVarChar, 10).Value = movement.Type.ToString();
        var quantityParameter = command.Parameters.Add("@Quantity", SqlDbType.Decimal);
        quantityParameter.SetPrecisionScale(18, 3);
        quantityParameter.Value = movement.Quantity;
        var costParameter = command.Parameters.Add("@UnitCost", SqlDbType.Decimal);
        costParameter.SetPrecisionScale(18, 2);
        costParameter.Value = movement.UnitCost;
        command.Parameters.Add("@Note", SqlDbType.NVarChar, 500).Value = movement.Note;
        command.Parameters.Add("@CreatedBy", SqlDbType.NVarChar, 100).Value = movement.CreatedBy;
    }
}

internal static class SqlParameterPrecisionExtensions
{
    public static SqlParameter SetPrecisionScale(this SqlParameter parameter, byte precision, byte scale)
    {
        parameter.Precision = precision;
        parameter.Scale = scale;
        return parameter;
    }
}
