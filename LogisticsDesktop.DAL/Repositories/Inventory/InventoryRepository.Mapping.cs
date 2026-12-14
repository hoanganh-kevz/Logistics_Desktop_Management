using System.Data;
using LogisticsDesktop.DAL.Database;
using LogisticsDesktop.DAL.Interfaces;
using LogisticsDesktop.DTO.Models;
using Microsoft.Data.SqlClient;

namespace LogisticsDesktop.DAL.Repositories;

public sealed partial class InventoryRepository
{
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
