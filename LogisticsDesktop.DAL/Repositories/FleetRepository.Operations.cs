using System.Data;
using LogisticsDesktop.DAL.Database;
using LogisticsDesktop.DAL.Interfaces;
using LogisticsDesktop.DTO.Models;
using Microsoft.Data.SqlClient;

namespace LogisticsDesktop.DAL.Repositories;

public sealed partial class FleetRepository
{
    public IReadOnlyList<VehicleAssignment> GetAssignments(bool activeOnly = false)
    {
        const string sql = """
            SELECT TOP (1000) a.AssignmentID, a.VehicleID, v.VehicleCode, v.LicensePlate,
                   a.DriverID, d.FullName, v.CapacityKg, v.Status, d.IsActive,
                   a.AssignedAt, a.AssignedBy, a.AssignmentNote,
                   a.ReleasedAt, COALESCE(a.ReleasedBy, N''), COALESCE(a.ReleaseNote, N'')
            FROM dbo.DriverVehicleAssignments AS a
            INNER JOIN dbo.Vehicles AS v ON v.VehicleID = a.VehicleID
            INNER JOIN dbo.Drivers AS d ON d.DriverID = a.DriverID
            WHERE @ActiveOnly = 0 OR a.ReleasedAt IS NULL
            ORDER BY a.AssignedAt DESC, a.AssignmentID DESC;
            """;

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@ActiveOnly", SqlDbType.Bit).Value = activeOnly;
        connection.Open();

        using var reader = command.ExecuteReader();
        var result = new List<VehicleAssignment>();
        while (reader.Read())
        {
            result.Add(new VehicleAssignment
            {
                Id = reader.GetInt32(0),
                VehicleId = reader.GetInt32(1),
                VehicleCode = reader.GetString(2),
                LicensePlate = reader.GetString(3),
                DriverId = reader.GetInt32(4),
                DriverName = reader.GetString(5),
                CapacityKg = reader.GetDecimal(6),
                VehicleStatus = Enum.Parse<VehicleStatus>(reader.GetString(7), ignoreCase: false),
                IsDriverActive = reader.GetBoolean(8),
                AssignedAt = reader.GetDateTime(9),
                AssignedBy = reader.GetString(10),
                AssignmentNote = reader.GetString(11),
                ReleasedAt = reader.IsDBNull(12) ? null : reader.GetDateTime(12),
                ReleasedBy = reader.GetString(13),
                ReleaseNote = reader.GetString(14)
            });
        }

        return result.AsReadOnly();
    }

    public int AssignDriver(int vehicleId, int driverId, string assignedBy, string note)
    {
        using var connection = _connectionFactory.CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);

        try
        {
            const string vehicleSql = "SELECT Status FROM dbo.Vehicles WITH (UPDLOCK, HOLDLOCK) WHERE VehicleID = @VehicleID;";
            using (var vehicleCommand = new SqlCommand(vehicleSql, connection, transaction))
            {
                vehicleCommand.Parameters.Add("@VehicleID", SqlDbType.Int).Value = vehicleId;
                var status = vehicleCommand.ExecuteScalar() as string
                    ?? throw new KeyNotFoundException($"Không tìm thấy phương tiện có mã {vehicleId}.");
                if (!string.Equals(status, nameof(VehicleStatus.Available), StringComparison.Ordinal))
                    throw new InvalidOperationException("Chỉ xe ở trạng thái sẵn sàng mới được phân công.");
            }

            const string driverSql = "SELECT IsActive FROM dbo.Drivers WITH (UPDLOCK, HOLDLOCK) WHERE DriverID = @DriverID;";
            using (var driverCommand = new SqlCommand(driverSql, connection, transaction))
            {
                driverCommand.Parameters.Add("@DriverID", SqlDbType.Int).Value = driverId;
                var isActive = driverCommand.ExecuteScalar();
                if (isActive is null or DBNull)
                    throw new KeyNotFoundException($"Không tìm thấy tài xế có mã {driverId}.");
                if (!Convert.ToBoolean(isActive))
                    throw new InvalidOperationException("Không thể phân công tài xế đã ngừng hoạt động.");
            }

            const string duplicateSql = """
                SELECT COUNT(1)
                FROM dbo.DriverVehicleAssignments WITH (UPDLOCK, HOLDLOCK)
                WHERE ReleasedAt IS NULL AND (VehicleID = @VehicleID OR DriverID = @DriverID);
                """;
            using (var duplicateCommand = new SqlCommand(duplicateSql, connection, transaction))
            {
                duplicateCommand.Parameters.Add("@VehicleID", SqlDbType.Int).Value = vehicleId;
                duplicateCommand.Parameters.Add("@DriverID", SqlDbType.Int).Value = driverId;
                if (Convert.ToInt32(duplicateCommand.ExecuteScalar()) > 0)
                    throw new InvalidOperationException("Xe hoặc tài xế đã có một phân công đang hiệu lực.");
            }

            const string insertSql = """
                INSERT INTO dbo.DriverVehicleAssignments (VehicleID, DriverID, AssignedBy, AssignmentNote)
                OUTPUT INSERTED.AssignmentID
                VALUES (@VehicleID, @DriverID, @AssignedBy, @Note);
                """;
            using var insert = new SqlCommand(insertSql, connection, transaction);
            insert.Parameters.Add("@VehicleID", SqlDbType.Int).Value = vehicleId;
            insert.Parameters.Add("@DriverID", SqlDbType.Int).Value = driverId;
            insert.Parameters.Add("@AssignedBy", SqlDbType.NVarChar, 100).Value = assignedBy;
            insert.Parameters.Add("@Note", SqlDbType.NVarChar, 500).Value = note;
            var assignmentId = Convert.ToInt32(insert.ExecuteScalar());
            transaction.Commit();
            return assignmentId;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public void ReleaseAssignment(int assignmentId, string releasedBy, string note)
    {
        using var connection = _connectionFactory.CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);

        try
        {
            const string lockSql = """
                SELECT AssignmentID FROM dbo.DriverVehicleAssignments WITH (UPDLOCK, HOLDLOCK)
                WHERE AssignmentID = @AssignmentID AND ReleasedAt IS NULL;
                """;
            using (var assignmentLock = new SqlCommand(lockSql, connection, transaction))
            {
                assignmentLock.Parameters.Add("@AssignmentID", SqlDbType.Int).Value = assignmentId;
                if (assignmentLock.ExecuteScalar() is null)
                    throw new InvalidOperationException("Phân công không tồn tại hoặc đã được thu hồi.");
            }

            const string activeRouteSql = """
                SELECT COUNT(1) FROM dbo.DeliveryRoutes WITH (UPDLOCK, HOLDLOCK)
                WHERE AssignmentID = @AssignmentID AND Status IN (N'Planned', N'InProgress');
                """;
            using (var activeRoutes = new SqlCommand(activeRouteSql, connection, transaction))
            {
                activeRoutes.Parameters.Add("@AssignmentID", SqlDbType.Int).Value = assignmentId;
                if (Convert.ToInt32(activeRoutes.ExecuteScalar()) > 0)
                    throw new InvalidOperationException("Không thể thu hồi xe khi còn tuyến đã lên kế hoạch hoặc đang thực hiện.");
            }

            const string updateSql = """
                UPDATE dbo.DriverVehicleAssignments
                SET ReleasedAt = SYSUTCDATETIME(), ReleasedBy = @ReleasedBy, ReleaseNote = @Note
                WHERE AssignmentID = @AssignmentID AND ReleasedAt IS NULL;
                """;
            using var update = new SqlCommand(updateSql, connection, transaction);
            update.Parameters.Add("@ReleasedBy", SqlDbType.NVarChar, 100).Value = releasedBy;
            update.Parameters.Add("@Note", SqlDbType.NVarChar, 500).Value = note;
            update.Parameters.Add("@AssignmentID", SqlDbType.Int).Value = assignmentId;
            if (update.ExecuteNonQuery() == 0)
                throw new InvalidOperationException("Phân công không tồn tại hoặc đã được thu hồi.");

            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

}
