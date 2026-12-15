using LogisticsDesktop.DTO.Models;

namespace LogisticsDesktop.BLL.Interfaces;

public interface IFleetService
{
    /// <summary>Lấy danh sách xe, có thể lọc theo từ khóa.</summary>
    IReadOnlyList<Vehicle> GetVehicles(string? keyword = null);

    /// <summary>Kiểm tra dữ liệu phương tiện trước khi lưu.</summary>
    IReadOnlyList<string> ValidateVehicle(Vehicle? vehicle);

    /// <summary>Tạo xe mới và trả về mã được cấp.</summary>
    int AddVehicle(Vehicle vehicle);

    /// <summary>Cập nhật thông tin phương tiện.</summary>
    void UpdateVehicle(Vehicle vehicle);

    /// <summary>Lấy phân công xe và tài xế; activeOnly chỉ lấy phân công còn hiệu lực.</summary>
    IReadOnlyList<VehicleAssignment> GetAssignments(bool activeOnly = false);

    /// <summary>Kiểm tra xe và tài xế có thể được phân công.</summary>
    IReadOnlyList<string> ValidateAssignment(int vehicleId, int driverId, string? assignedBy, string? note);

    /// <summary>Phân công tài xế cho xe và trả về mã phân công.</summary>
    int AssignDriver(int vehicleId, int driverId, string assignedBy, string? note);

    /// <summary>Thu hồi phân công khi không còn tuyến đang sử dụng.</summary>
    void ReleaseAssignment(int assignmentId, string releasedBy, string? note);

    /// <summary>Lấy lịch bảo trì, có thể lọc theo xe.</summary>
    IReadOnlyList<VehicleMaintenance> GetMaintenance(int? vehicleId = null);

    /// <summary>Kiểm tra thông tin đợt bảo trì trước khi lưu.</summary>
    IReadOnlyList<string> ValidateMaintenance(VehicleMaintenance? maintenance);

    /// <summary>Ghi đợt bảo trì mới và trả về mã được cấp.</summary>
    int AddMaintenance(VehicleMaintenance maintenance);

    /// <summary>Đánh dấu đợt bảo trì đã hoàn tất.</summary>
    void CompleteMaintenance(int maintenanceId);
}
