using System.Data;
using LogisticsDesktop.DAL.Database;
using LogisticsDesktop.DAL.Interfaces;
using LogisticsDesktop.DTO.Models;
using System.Data.SqlClient;

namespace LogisticsDesktop.DAL.Repositories;

public sealed partial class OrderPackageRepository
{
    private static Package MapPackage(SqlDataReader reader)
    {
        if (!Enum.TryParse<PackageStatus>(reader.GetString(reader.GetOrdinal("Status")), true, out var status) ||
            !Enum.IsDefined(typeof(PackageStatus), status))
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
