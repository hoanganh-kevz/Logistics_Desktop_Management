using System.Data;
using LogisticsDesktop.DAL.Database;
using LogisticsDesktop.DAL.Interfaces;
using LogisticsDesktop.DTO.Models;
using System.Data.SqlClient;

namespace LogisticsDesktop.DAL.Repositories;

public sealed partial class FleetRepository
{
    private static Vehicle MapVehicle(SqlDataReader reader) => new()
    {
        Id = reader.GetInt32(0),
        Code = reader.GetString(1),
        LicensePlate = reader.GetString(2),
        Type = (VehicleType)Enum.Parse(typeof(VehicleType), reader.GetString(3), ignoreCase: false),
        MakeModel = reader.GetString(4),
        CapacityKg = reader.GetDecimal(5),
        OdometerKm = reader.GetDecimal(6),
        Status = (VehicleStatus)Enum.Parse(typeof(VehicleStatus), reader.GetString(7), ignoreCase: false),
        Notes = reader.GetString(8),
        CurrentDriverName = reader.GetString(9)
    };

    private static void AddVehicleParameters(SqlCommand command, Vehicle vehicle)
    {
        command.Parameters.Add("@VehicleCode", SqlDbType.NVarChar, 20).Value = vehicle.Code;
        command.Parameters.Add("@LicensePlate", SqlDbType.NVarChar, 15).Value = vehicle.LicensePlate;
        command.Parameters.Add("@VehicleType", SqlDbType.NVarChar, 30).Value = vehicle.Type.ToString();
        command.Parameters.Add("@MakeModel", SqlDbType.NVarChar, 100).Value = vehicle.MakeModel;
        AddDecimal(command, "@CapacityKg", 12, 3, vehicle.CapacityKg);
        AddDecimal(command, "@OdometerKm", 12, 2, vehicle.OdometerKm);
        command.Parameters.Add("@Status", SqlDbType.NVarChar, 20).Value = vehicle.Status.ToString();
        command.Parameters.Add("@Notes", SqlDbType.NVarChar, 500).Value = vehicle.Notes;
    }

    private static void AddMaintenanceParameters(SqlCommand command, VehicleMaintenance maintenance)
    {
        command.Parameters.Add("@VehicleID", SqlDbType.Int).Value = maintenance.VehicleId;
        command.Parameters.Add("@Type", SqlDbType.NVarChar, 20).Value = maintenance.Type.ToString();
        command.Parameters.Add("@Description", SqlDbType.NVarChar, 250).Value = maintenance.Description;
        command.Parameters.Add("@ServiceDate", SqlDbType.Date).Value = maintenance.ServiceDate.Date;
        AddDecimal(command, "@OdometerKm", 12, 2, maintenance.OdometerKm);
        AddDecimal(command, "@Cost", 18, 2, maintenance.Cost);
        command.Parameters.Add("@NextServiceDate", SqlDbType.Date).Value = maintenance.NextServiceDate.HasValue
            ? maintenance.NextServiceDate.Value.Date
            : DBNull.Value;
        command.Parameters.Add("@Status", SqlDbType.NVarChar, 20).Value = maintenance.Status.ToString();
        command.Parameters.Add("@RecordedBy", SqlDbType.NVarChar, 100).Value = maintenance.RecordedBy;
        command.Parameters.Add("@CompletedAt", SqlDbType.DateTime2).Value = maintenance.Status == VehicleMaintenanceStatus.Completed
            ? DateTime.UtcNow
            : DBNull.Value;
        command.Parameters.Add("@Note", SqlDbType.NVarChar, 500).Value = maintenance.Note;
    }

    private static void AddDecimal(SqlCommand command, string name, byte precision, byte scale, decimal value)
    {
        var parameter = command.Parameters.Add(name, SqlDbType.Decimal);
        parameter.Precision = precision;
        parameter.Scale = scale;
        parameter.Value = value;
    }

    private static void AddKeyword(SqlCommand command, string? keyword)
    {
        var value = keyword?.Trim() ?? string.Empty;
        command.Parameters.Add("@Keyword", SqlDbType.NVarChar, 4000).Value = value;
        command.Parameters.Add("@Pattern", SqlDbType.NVarChar, 4000).Value = $"%{value}%";
    }
}
