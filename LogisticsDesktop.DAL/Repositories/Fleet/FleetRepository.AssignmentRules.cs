using System.Data;
using LogisticsDesktop.DTO.Models;
using Microsoft.Data.SqlClient;

namespace LogisticsDesktop.DAL.Repositories;

public sealed partial class FleetRepository
{
    private static void EnsureVehicleAvailable(SqlConnection connection, SqlTransaction transaction, int vehicleId)
    {
        const string sql = "SELECT Status FROM dbo.Vehicles WITH (UPDLOCK, HOLDLOCK) WHERE VehicleID = @VehicleID;";
        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.Add("@VehicleID", SqlDbType.Int).Value = vehicleId;
        var status = command.ExecuteScalar() as string
            ?? throw new KeyNotFoundException($"Không tìm thấy phương tiện có mã {vehicleId}.");
        if (!string.Equals(status, nameof(VehicleStatus.Available), StringComparison.Ordinal))
            throw new InvalidOperationException("Chỉ xe ở trạng thái sẵn sàng mới được phân công.");
    }

    private static void EnsureDriverActive(SqlConnection connection, SqlTransaction transaction, int driverId)
    {
        const string sql = "SELECT IsActive FROM dbo.Drivers WITH (UPDLOCK, HOLDLOCK) WHERE DriverID = @DriverID;";
        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.Add("@DriverID", SqlDbType.Int).Value = driverId;
        var isActive = command.ExecuteScalar();
        if (isActive is null or DBNull)
            throw new KeyNotFoundException($"Không tìm thấy tài xế có mã {driverId}.");
        if (!Convert.ToBoolean(isActive))
            throw new InvalidOperationException("Không thể phân công tài xế đã ngừng hoạt động.");
    }

    private static void EnsureNoOpenAssignment(SqlConnection connection, SqlTransaction transaction,
        int vehicleId, int driverId)
    {
        const string sql = """
            SELECT COUNT(1) FROM dbo.DriverVehicleAssignments WITH (UPDLOCK, HOLDLOCK)
            WHERE ReleasedAt IS NULL AND (VehicleID = @VehicleID OR DriverID = @DriverID);
            """;
        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.Add("@VehicleID", SqlDbType.Int).Value = vehicleId;
        command.Parameters.Add("@DriverID", SqlDbType.Int).Value = driverId;
        if (Convert.ToInt32(command.ExecuteScalar()) > 0)
            throw new InvalidOperationException("Xe hoặc tài xế đã có một phân công đang hiệu lực.");
    }

    private static int InsertAssignment(SqlConnection connection, SqlTransaction transaction,
        int vehicleId, int driverId, string assignedBy, string note)
    {
        const string sql = """
            INSERT INTO dbo.DriverVehicleAssignments (VehicleID, DriverID, AssignedBy, AssignmentNote)
            OUTPUT INSERTED.AssignmentID
            VALUES (@VehicleID, @DriverID, @AssignedBy, @Note);
            """;
        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.Add("@VehicleID", SqlDbType.Int).Value = vehicleId;
        command.Parameters.Add("@DriverID", SqlDbType.Int).Value = driverId;
        command.Parameters.Add("@AssignedBy", SqlDbType.NVarChar, 100).Value = assignedBy;
        command.Parameters.Add("@Note", SqlDbType.NVarChar, 500).Value = note;
        return Convert.ToInt32(command.ExecuteScalar());
    }

    private static void EnsureActiveAssignment(SqlConnection connection, SqlTransaction transaction, int assignmentId)
    {
        const string sql = """
            SELECT AssignmentID FROM dbo.DriverVehicleAssignments WITH (UPDLOCK, HOLDLOCK)
            WHERE AssignmentID = @AssignmentID AND ReleasedAt IS NULL;
            """;
        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.Add("@AssignmentID", SqlDbType.Int).Value = assignmentId;
        if (command.ExecuteScalar() is null)
            throw new InvalidOperationException("Phân công không tồn tại hoặc đã được thu hồi.");
    }

    private static void EnsureAssignmentHasNoActiveRoutes(
        SqlConnection connection, SqlTransaction transaction, int assignmentId)
    {
        const string sql = """
            SELECT COUNT(1) FROM dbo.DeliveryRoutes WITH (UPDLOCK, HOLDLOCK)
            WHERE AssignmentID = @AssignmentID AND Status IN (N'Planned', N'InProgress');
            """;
        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.Add("@AssignmentID", SqlDbType.Int).Value = assignmentId;
        if (Convert.ToInt32(command.ExecuteScalar()) > 0)
            throw new InvalidOperationException("Không thể thu hồi xe khi còn tuyến đã lên kế hoạch hoặc đang thực hiện.");
    }

    private static void ReleaseAssignmentRow(SqlConnection connection, SqlTransaction transaction,
        int assignmentId, string releasedBy, string note)
    {
        const string sql = """
            UPDATE dbo.DriverVehicleAssignments
            SET ReleasedAt = SYSUTCDATETIME(), ReleasedBy = @ReleasedBy, ReleaseNote = @Note
            WHERE AssignmentID = @AssignmentID AND ReleasedAt IS NULL;
            """;
        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.Add("@ReleasedBy", SqlDbType.NVarChar, 100).Value = releasedBy;
        command.Parameters.Add("@Note", SqlDbType.NVarChar, 500).Value = note;
        command.Parameters.Add("@AssignmentID", SqlDbType.Int).Value = assignmentId;
        if (command.ExecuteNonQuery() == 0)
            throw new InvalidOperationException("Phân công không tồn tại hoặc đã được thu hồi.");
    }
}
