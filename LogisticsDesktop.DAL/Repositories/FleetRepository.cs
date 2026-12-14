using System.Data;
using LogisticsDesktop.DAL.Database;
using LogisticsDesktop.DAL.Interfaces;
using LogisticsDesktop.DTO.Models;
using Microsoft.Data.SqlClient;

namespace LogisticsDesktop.DAL.Repositories;

public sealed class FleetRepository : IFleetRepository
{
    private readonly DbConnectionFactory _connectionFactory;

    public FleetRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
    }

    public IReadOnlyList<Vehicle> GetVehicles(string? keyword = null)
    {
        const string sql = """
            SELECT v.VehicleID, v.VehicleCode, v.LicensePlate, v.VehicleType, v.MakeModel,
                   v.CapacityKg, v.OdometerKm, v.Status, v.Notes, COALESCE(d.FullName, N'') AS CurrentDriverName
            FROM dbo.Vehicles AS v
            LEFT JOIN dbo.DriverVehicleAssignments AS a
              ON a.VehicleID = v.VehicleID AND a.ReleasedAt IS NULL
            LEFT JOIN dbo.Drivers AS d ON d.DriverID = a.DriverID
            WHERE @Keyword = N'' OR v.VehicleCode LIKE @Pattern OR v.LicensePlate LIKE @Pattern
               OR v.VehicleType LIKE @Pattern OR v.MakeModel LIKE @Pattern OR d.FullName LIKE @Pattern
            ORDER BY v.VehicleCode;
            """;

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(sql, connection);
        AddKeyword(command, keyword);
        connection.Open();

        using var reader = command.ExecuteReader();
        var result = new List<Vehicle>();
        while (reader.Read()) result.Add(MapVehicle(reader));
        return result.AsReadOnly();
    }

    public int AddVehicle(Vehicle vehicle)
    {
        const string sql = """
            INSERT INTO dbo.Vehicles
                (VehicleCode, LicensePlate, VehicleType, MakeModel, CapacityKg, OdometerKm, Status, Notes)
            OUTPUT INSERTED.VehicleID
            VALUES (@VehicleCode, @LicensePlate, @VehicleType, @MakeModel, @CapacityKg, @OdometerKm, @Status, @Notes);
            """;

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(sql, connection);
        AddVehicleParameters(command, vehicle);
        connection.Open();
        return Convert.ToInt32(command.ExecuteScalar());
    }

    public void UpdateVehicle(Vehicle vehicle)
    {
        using var connection = _connectionFactory.CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);

        try
        {
            const string vehicleLockSql = "SELECT OdometerKm FROM dbo.Vehicles WITH (UPDLOCK, HOLDLOCK) WHERE VehicleID = @VehicleID;";
            decimal currentOdometer;
            using (var vehicleLock = new SqlCommand(vehicleLockSql, connection, transaction))
            {
                vehicleLock.Parameters.Add("@VehicleID", SqlDbType.Int).Value = vehicle.Id;
                var value = vehicleLock.ExecuteScalar();
                if (value is null or DBNull)
                    throw new KeyNotFoundException($"Không tìm thấy phương tiện có mã {vehicle.Id}.");
                currentOdometer = Convert.ToDecimal(value);
            }

            if (vehicle.OdometerKm < currentOdometer)
                throw new InvalidOperationException("Số km đã đi không thể thấp hơn số km đã ghi nhận trước đó.");

            const string assignmentSql = """
                SELECT COUNT(1) FROM dbo.DriverVehicleAssignments WITH (UPDLOCK, HOLDLOCK)
                WHERE VehicleID = @VehicleID AND ReleasedAt IS NULL;
                """;
            using (var assignment = new SqlCommand(assignmentSql, connection, transaction))
            {
                assignment.Parameters.Add("@VehicleID", SqlDbType.Int).Value = vehicle.Id;
                if (Convert.ToInt32(assignment.ExecuteScalar()) > 0 && vehicle.Status != VehicleStatus.Available)
                    throw new InvalidOperationException("Hãy thu hồi phân công tài xế trước khi đưa xe vào bảo trì hoặc ngừng hoạt động.");
            }

            const string maintenanceSql = """
                SELECT COUNT(1) FROM dbo.VehicleMaintenances WITH (UPDLOCK, HOLDLOCK)
                WHERE VehicleID = @VehicleID AND Status = N'Scheduled';
                """;
            using (var maintenance = new SqlCommand(maintenanceSql, connection, transaction))
            {
                maintenance.Parameters.Add("@VehicleID", SqlDbType.Int).Value = vehicle.Id;
                if (Convert.ToInt32(maintenance.ExecuteScalar()) > 0 && vehicle.Status != VehicleStatus.Maintenance)
                    throw new InvalidOperationException("Xe còn phiếu bảo trì đang chờ. Hãy hoàn tất bảo trì trước khi đổi trạng thái xe.");
            }

            const string sql = """
                UPDATE dbo.Vehicles
                SET VehicleCode = @VehicleCode,
                    LicensePlate = @LicensePlate,
                    VehicleType = @VehicleType,
                    MakeModel = @MakeModel,
                    CapacityKg = @CapacityKg,
                    OdometerKm = @OdometerKm,
                    Status = @Status,
                    Notes = @Notes
                WHERE VehicleID = @VehicleID;
                """;
            using var command = new SqlCommand(sql, connection, transaction);
            AddVehicleParameters(command, vehicle);
            command.Parameters.Add("@VehicleID", SqlDbType.Int).Value = vehicle.Id;
            if (command.ExecuteNonQuery() == 0)
                throw new KeyNotFoundException($"Không tìm thấy phương tiện có mã {vehicle.Id}.");

            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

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

    public IReadOnlyList<VehicleMaintenance> GetMaintenance(int? vehicleId = null)
    {
        const string sql = """
            SELECT TOP (1000) m.MaintenanceID, m.VehicleID, v.VehicleCode, v.LicensePlate,
                   m.MaintenanceType, m.Description, m.ServiceDate, m.OdometerKm, m.Cost,
                   m.NextServiceDate, m.Status, m.RecordedBy, m.CompletedAt, m.Note
            FROM dbo.VehicleMaintenances AS m
            INNER JOIN dbo.Vehicles AS v ON v.VehicleID = m.VehicleID
            WHERE @VehicleID IS NULL OR m.VehicleID = @VehicleID
            ORDER BY m.ServiceDate DESC, m.MaintenanceID DESC;
            """;

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@VehicleID", SqlDbType.Int).Value = (object?)vehicleId ?? DBNull.Value;
        connection.Open();

        using var reader = command.ExecuteReader();
        var result = new List<VehicleMaintenance>();
        while (reader.Read())
        {
            result.Add(new VehicleMaintenance
            {
                Id = reader.GetInt32(0),
                VehicleId = reader.GetInt32(1),
                VehicleCode = reader.GetString(2),
                LicensePlate = reader.GetString(3),
                Type = Enum.Parse<VehicleMaintenanceType>(reader.GetString(4), ignoreCase: false),
                Description = reader.GetString(5),
                ServiceDate = reader.GetDateTime(6),
                OdometerKm = reader.GetDecimal(7),
                Cost = reader.GetDecimal(8),
                NextServiceDate = reader.IsDBNull(9) ? null : reader.GetDateTime(9),
                Status = Enum.Parse<VehicleMaintenanceStatus>(reader.GetString(10), ignoreCase: false),
                RecordedBy = reader.GetString(11),
                CompletedAt = reader.IsDBNull(12) ? null : reader.GetDateTime(12),
                Note = reader.GetString(13)
            });
        }

        return result.AsReadOnly();
    }

    public int AddMaintenance(VehicleMaintenance maintenance)
    {
        using var connection = _connectionFactory.CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);

        try
        {
            const string vehicleSql = "SELECT Status FROM dbo.Vehicles WITH (UPDLOCK, HOLDLOCK) WHERE VehicleID = @VehicleID;";
            using (var vehicle = new SqlCommand(vehicleSql, connection, transaction))
            {
                vehicle.Parameters.Add("@VehicleID", SqlDbType.Int).Value = maintenance.VehicleId;
                var vehicleStatus = vehicle.ExecuteScalar() as string
                    ?? throw new KeyNotFoundException($"Không tìm thấy phương tiện có mã {maintenance.VehicleId}.");
                if (vehicleStatus == nameof(VehicleStatus.Inactive))
                    throw new InvalidOperationException("Không thể ghi bảo trì cho phương tiện đã ngừng hoạt động.");
            }

            if (maintenance.Status == VehicleMaintenanceStatus.Scheduled)
            {
                const string assignmentSql = """
                    SELECT COUNT(1) FROM dbo.DriverVehicleAssignments WITH (UPDLOCK, HOLDLOCK)
                    WHERE VehicleID = @VehicleID AND ReleasedAt IS NULL;
                    """;
                using var assignment = new SqlCommand(assignmentSql, connection, transaction);
                assignment.Parameters.Add("@VehicleID", SqlDbType.Int).Value = maintenance.VehicleId;
                if (Convert.ToInt32(assignment.ExecuteScalar()) > 0)
                    throw new InvalidOperationException("Hãy thu hồi phân công tài xế trước khi lên lịch bảo trì.");
            }

            const string insertSql = """
                INSERT INTO dbo.VehicleMaintenances
                    (VehicleID, MaintenanceType, Description, ServiceDate, OdometerKm, Cost,
                     NextServiceDate, Status, RecordedBy, CompletedAt, Note)
                OUTPUT INSERTED.MaintenanceID
                VALUES
                    (@VehicleID, @Type, @Description, @ServiceDate, @OdometerKm, @Cost,
                     @NextServiceDate, @Status, @RecordedBy, @CompletedAt, @Note);
                """;
            using var insert = new SqlCommand(insertSql, connection, transaction);
            AddMaintenanceParameters(insert, maintenance);
            var maintenanceId = Convert.ToInt32(insert.ExecuteScalar());

            if (maintenance.Status == VehicleMaintenanceStatus.Scheduled)
            {
                const string statusSql = "UPDATE dbo.Vehicles SET Status = N'Maintenance' WHERE VehicleID = @VehicleID;";
                using var status = new SqlCommand(statusSql, connection, transaction);
                status.Parameters.Add("@VehicleID", SqlDbType.Int).Value = maintenance.VehicleId;
                status.ExecuteNonQuery();
            }
            else
            {
                UpdateVehicleOdometer(connection, transaction, maintenance.VehicleId, maintenance.OdometerKm);

                const string pendingMaintenanceSql = """
                    SELECT COUNT(1) FROM dbo.VehicleMaintenances
                    WHERE VehicleID = @VehicleID AND Status = N'Scheduled';
                    """;
                using var pendingMaintenance = new SqlCommand(pendingMaintenanceSql, connection, transaction);
                pendingMaintenance.Parameters.Add("@VehicleID", SqlDbType.Int).Value = maintenance.VehicleId;
                if (Convert.ToInt32(pendingMaintenance.ExecuteScalar()) == 0)
                {
                    const string availableSql = """
                        UPDATE dbo.Vehicles SET Status = N'Available'
                        WHERE VehicleID = @VehicleID AND Status = N'Maintenance';
                        """;
                    using var available = new SqlCommand(availableSql, connection, transaction);
                    available.Parameters.Add("@VehicleID", SqlDbType.Int).Value = maintenance.VehicleId;
                    available.ExecuteNonQuery();
                }
            }

            transaction.Commit();
            return maintenanceId;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public void CompleteMaintenance(int maintenanceId)
    {
        using var connection = _connectionFactory.CreateConnection();
        connection.Open();

        const string vehicleLookupSql = "SELECT VehicleID FROM dbo.VehicleMaintenances WHERE MaintenanceID = @MaintenanceID;";
        int vehicleId;
        using (var vehicleLookup = new SqlCommand(vehicleLookupSql, connection))
        {
            vehicleLookup.Parameters.Add("@MaintenanceID", SqlDbType.Int).Value = maintenanceId;
            var value = vehicleLookup.ExecuteScalar();
            if (value is null or DBNull)
                throw new KeyNotFoundException($"Không tìm thấy phiếu bảo trì có mã {maintenanceId}.");
            vehicleId = Convert.ToInt32(value);
        }

        using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);

        try
        {
            const string vehicleLockSql = "SELECT VehicleID FROM dbo.Vehicles WITH (UPDLOCK, HOLDLOCK) WHERE VehicleID = @VehicleID;";
            using (var vehicleLock = new SqlCommand(vehicleLockSql, connection, transaction))
            {
                vehicleLock.Parameters.Add("@VehicleID", SqlDbType.Int).Value = vehicleId;
                if (vehicleLock.ExecuteScalar() is null)
                    throw new KeyNotFoundException($"Không tìm thấy phương tiện có mã {vehicleId}.");
            }

            const string lockSql = """
                SELECT VehicleID, OdometerKm, Status
                FROM dbo.VehicleMaintenances WITH (UPDLOCK, HOLDLOCK)
                WHERE MaintenanceID = @MaintenanceID;
                """;
            decimal odometer;
            using (var command = new SqlCommand(lockSql, connection, transaction))
            {
                command.Parameters.Add("@MaintenanceID", SqlDbType.Int).Value = maintenanceId;
                using var reader = command.ExecuteReader();
                if (!reader.Read()) throw new KeyNotFoundException($"Không tìm thấy phiếu bảo trì có mã {maintenanceId}.");
                if (reader.GetInt32(0) != vehicleId)
                    throw new InvalidOperationException("Phiếu bảo trì đã được thay đổi. Hãy tải lại danh sách.");
                odometer = reader.GetDecimal(1);
                if (reader.GetString(2) != nameof(VehicleMaintenanceStatus.Scheduled))
                    throw new InvalidOperationException("Chỉ phiếu bảo trì đang lên lịch mới được hoàn tất.");
            }

            const string completeSql = """
                UPDATE dbo.VehicleMaintenances
                SET Status = N'Completed', CompletedAt = SYSUTCDATETIME()
                WHERE MaintenanceID = @MaintenanceID AND Status = N'Scheduled';
                """;
            using (var complete = new SqlCommand(completeSql, connection, transaction))
            {
                complete.Parameters.Add("@MaintenanceID", SqlDbType.Int).Value = maintenanceId;
                complete.ExecuteNonQuery();
            }

            UpdateVehicleOdometer(connection, transaction, vehicleId, odometer);

            const string pendingSql = """
                SELECT COUNT(1) FROM dbo.VehicleMaintenances WITH (UPDLOCK, HOLDLOCK)
                WHERE VehicleID = @VehicleID AND Status = N'Scheduled';
                """;
            using (var pending = new SqlCommand(pendingSql, connection, transaction))
            {
                pending.Parameters.Add("@VehicleID", SqlDbType.Int).Value = vehicleId;
                if (Convert.ToInt32(pending.ExecuteScalar()) == 0)
                {
                    const string vehicleSql = """
                        UPDATE dbo.Vehicles SET Status = N'Available'
                        WHERE VehicleID = @VehicleID AND Status = N'Maintenance';
                        """;
                    using var vehicle = new SqlCommand(vehicleSql, connection, transaction);
                    vehicle.Parameters.Add("@VehicleID", SqlDbType.Int).Value = vehicleId;
                    vehicle.ExecuteNonQuery();
                }
            }

            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    private static void UpdateVehicleOdometer(
        SqlConnection connection, SqlTransaction transaction, int vehicleId, decimal odometer)
    {
        const string sql = """
            UPDATE dbo.Vehicles
            SET OdometerKm = CASE WHEN OdometerKm < @OdometerKm THEN @OdometerKm ELSE OdometerKm END
            WHERE VehicleID = @VehicleID;
            """;
        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.Add("@VehicleID", SqlDbType.Int).Value = vehicleId;
        AddDecimal(command, "@OdometerKm", 12, 2, odometer);
        command.ExecuteNonQuery();
    }

    private static Vehicle MapVehicle(SqlDataReader reader) => new()
    {
        Id = reader.GetInt32(0),
        Code = reader.GetString(1),
        LicensePlate = reader.GetString(2),
        Type = Enum.Parse<VehicleType>(reader.GetString(3), ignoreCase: false),
        MakeModel = reader.GetString(4),
        CapacityKg = reader.GetDecimal(5),
        OdometerKm = reader.GetDecimal(6),
        Status = Enum.Parse<VehicleStatus>(reader.GetString(7), ignoreCase: false),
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
