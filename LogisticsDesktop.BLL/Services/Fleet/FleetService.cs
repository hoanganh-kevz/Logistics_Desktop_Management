using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using LogisticsDesktop.BLL.Interfaces;
using LogisticsDesktop.DAL.Interfaces;
using LogisticsDesktop.DTO.Models;

namespace LogisticsDesktop.BLL.Services;

public sealed class FleetService : IFleetService
{
    private readonly IFleetRepository _repository;

    public FleetService(IFleetRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    /// <summary>Lấy danh sách xe, có thể lọc theo từ khóa.</summary>
    public IReadOnlyList<Vehicle> GetVehicles(string? keyword = null) => _repository.GetVehicles(keyword);

    /// <summary>Tạo xe mới và trả về mã được cấp.</summary>
    public int AddVehicle(Vehicle vehicle)
    {
        EnsureValid(ValidateVehicle(vehicle));
        NormalizeVehicle(vehicle);
        return _repository.AddVehicle(vehicle);
    }

    /// <summary>Cập nhật thông tin phương tiện.</summary>
    public void UpdateVehicle(Vehicle vehicle)
    {
        EnsureValid(ValidateVehicle(vehicle));
        if (vehicle.Id <= 0)
            throw new ValidationException("Mã phương tiện phải lớn hơn 0 khi cập nhật.");

        NormalizeVehicle(vehicle);
        _repository.UpdateVehicle(vehicle);
    }

    /// <summary>Kiểm tra dữ liệu phương tiện trước khi lưu.</summary>
    public IReadOnlyList<string> ValidateVehicle(Vehicle? vehicle)
    {
        var errors = new List<string>();
        if (vehicle is null)
            return new[] { "Thông tin phương tiện không được để trống." };

        ValidateRequired(vehicle.Code, "Mã phương tiện", 20, errors);
        if (!string.IsNullOrWhiteSpace(vehicle.Code) &&
            !Regex.IsMatch(vehicle.Code.Trim(), @"^[\p{L}\p{N}_-]+$", RegexOptions.CultureInvariant))
            errors.Add("Mã phương tiện chỉ được chứa chữ, số, dấu gạch ngang hoặc gạch dưới.");

        ValidateRequired(vehicle.LicensePlate, "Biển số xe", 15, errors);
        if (!string.IsNullOrWhiteSpace(vehicle.LicensePlate) &&
            !Regex.IsMatch(vehicle.LicensePlate.Trim(), @"^[\p{L}\p{N} .-]+$", RegexOptions.CultureInvariant))
            errors.Add("Biển số xe chứa ký tự không hợp lệ.");

        if (!Enum.IsDefined(typeof(VehicleType), vehicle.Type))
            errors.Add("Loại phương tiện không hợp lệ.");
        if (!Enum.IsDefined(typeof(VehicleStatus), vehicle.Status))
            errors.Add("Trạng thái phương tiện không hợp lệ.");
        if ((vehicle.MakeModel?.Trim().Length ?? 0) > 100)
            errors.Add("Hãng và mẫu xe không được vượt quá 100 ký tự.");
        if (vehicle.CapacityKg <= 0 || vehicle.CapacityKg > 999_999_999.999m ||
            decimal.Round(vehicle.CapacityKg, 3) != vehicle.CapacityKg)
            errors.Add("Tải trọng phải lớn hơn 0 và có tối đa 3 chữ số thập phân.");
        if (vehicle.OdometerKm < 0 || vehicle.OdometerKm > 9_999_999_999.99m ||
            decimal.Round(vehicle.OdometerKm, 2) != vehicle.OdometerKm)
            errors.Add("Số km đã đi phải không âm và có tối đa 2 chữ số thập phân.");
        if ((vehicle.Notes?.Length ?? 0) > 500)
            errors.Add("Ghi chú xe không được vượt quá 500 ký tự.");

        return errors.AsReadOnly();
    }

    /// <summary>Lấy phân công xe và tài xế; activeOnly chỉ lấy phân công còn hiệu lực.</summary>
    public IReadOnlyList<VehicleAssignment> GetAssignments(bool activeOnly = false) =>
        _repository.GetAssignments(activeOnly);

    /// <summary>Kiểm tra xe và tài xế có thể được phân công.</summary>
    public IReadOnlyList<string> ValidateAssignment(int vehicleId, int driverId, string? assignedBy, string? note)
    {
        var errors = new List<string>();
        if (vehicleId <= 0) errors.Add("Vui lòng chọn phương tiện.");
        if (driverId <= 0) errors.Add("Vui lòng chọn tài xế.");
        if (assignedBy is null || assignedBy.Trim().Length == 0 || assignedBy.Trim().Length > 100)
            errors.Add("Tên người phân công là bắt buộc và không quá 100 ký tự.");
        if ((note?.Length ?? 0) > 500) errors.Add("Ghi chú phân công không được vượt quá 500 ký tự.");
        return errors.AsReadOnly();
    }

    /// <summary>Phân công tài xế cho xe và trả về mã phân công.</summary>
    public int AssignDriver(int vehicleId, int driverId, string assignedBy, string? note)
    {
        EnsureValid(ValidateAssignment(vehicleId, driverId, assignedBy, note));
        return _repository.AssignDriver(vehicleId, driverId, assignedBy.Trim(), note?.Trim() ?? string.Empty);
    }

    /// <summary>Thu hồi phân công khi không còn tuyến đang sử dụng.</summary>
    public void ReleaseAssignment(int assignmentId, string releasedBy, string? note)
    {
        if (assignmentId <= 0)
            throw new ValidationException("Mã phân công không hợp lệ.");
        if (string.IsNullOrWhiteSpace(releasedBy) || releasedBy.Trim().Length > 100)
            throw new ValidationException("Tên người thu hồi phân công là bắt buộc.");
        if ((note?.Length ?? 0) > 500)
            throw new ValidationException("Ghi chú thu hồi không được vượt quá 500 ký tự.");

        _repository.ReleaseAssignment(assignmentId, releasedBy.Trim(), note?.Trim() ?? string.Empty);
    }

    /// <summary>Lấy lịch bảo trì, có thể lọc theo xe.</summary>
    public IReadOnlyList<VehicleMaintenance> GetMaintenance(int? vehicleId = null)
    {
        if (vehicleId is <= 0)
            throw new ValidationException("Mã phương tiện lọc không hợp lệ.");
        return _repository.GetMaintenance(vehicleId);
    }

    /// <summary>Ghi đợt bảo trì mới và trả về mã được cấp.</summary>
    public int AddMaintenance(VehicleMaintenance maintenance)
    {
        EnsureValid(ValidateMaintenance(maintenance));
        maintenance.Description = maintenance.Description.Trim();
        maintenance.Note = maintenance.Note?.Trim() ?? string.Empty;
        maintenance.RecordedBy = maintenance.RecordedBy.Trim();
        return _repository.AddMaintenance(maintenance);
    }

    /// <summary>Kiểm tra thông tin đợt bảo trì trước khi lưu.</summary>
    public IReadOnlyList<string> ValidateMaintenance(VehicleMaintenance? maintenance)
    {
        var errors = new List<string>();
        if (maintenance is null)
            return new[] { "Thông tin bảo trì không được để trống." };

        if (maintenance.VehicleId <= 0) errors.Add("Vui lòng chọn phương tiện cần bảo trì.");
        if (!Enum.IsDefined(typeof(VehicleMaintenanceType), maintenance.Type)) errors.Add("Loại bảo trì không hợp lệ.");
        if (!Enum.IsDefined(typeof(VehicleMaintenanceStatus), maintenance.Status)) errors.Add("Trạng thái bảo trì không hợp lệ.");
        ValidateRequired(maintenance.Description, "Nội dung bảo trì", 250, errors);
        if (maintenance.OdometerKm < 0 || maintenance.OdometerKm > 9_999_999_999.99m ||
            decimal.Round(maintenance.OdometerKm, 2) != maintenance.OdometerKm)
            errors.Add("Số km tại thời điểm bảo trì phải không âm và có tối đa 2 chữ số thập phân.");
        if (maintenance.Cost < 0 || maintenance.Cost > 9_999_999_999_999_999.99m ||
            decimal.Round(maintenance.Cost, 2) != maintenance.Cost)
            errors.Add("Chi phí bảo trì phải không âm và có tối đa 2 chữ số thập phân.");
        if (maintenance.NextServiceDate.HasValue && maintenance.NextServiceDate.Value.Date < maintenance.ServiceDate.Date)
            errors.Add("Ngày bảo dưỡng tiếp theo không thể trước ngày bảo trì hiện tại.");
        if (maintenance.Status == VehicleMaintenanceStatus.Completed && maintenance.ServiceDate.Date > DateTime.Today)
            errors.Add("Phiếu bảo trì đã hoàn tất không thể có ngày bảo trì trong tương lai.");
        if (maintenance.RecordedBy is null || maintenance.RecordedBy.Trim().Length == 0 || maintenance.RecordedBy.Trim().Length > 100)
            errors.Add("Tên nhân viên ghi nhận là bắt buộc và không quá 100 ký tự.");
        if ((maintenance.Note?.Length ?? 0) > 500)
            errors.Add("Ghi chú bảo trì không được vượt quá 500 ký tự.");

        return errors.AsReadOnly();
    }

    /// <summary>Đánh dấu đợt bảo trì đã hoàn tất.</summary>
    public void CompleteMaintenance(int maintenanceId)
    {
        if (maintenanceId <= 0)
            throw new ValidationException("Mã phiếu bảo trì không hợp lệ.");
        _repository.CompleteMaintenance(maintenanceId);
    }

    private static void NormalizeVehicle(Vehicle vehicle)
    {
        vehicle.Code = vehicle.Code.Trim().ToUpperInvariant();
        vehicle.LicensePlate = vehicle.LicensePlate.Trim().ToUpperInvariant();
        vehicle.MakeModel = vehicle.MakeModel?.Trim() ?? string.Empty;
        vehicle.Notes = vehicle.Notes?.Trim() ?? string.Empty;
    }

    private static void ValidateRequired(string? value, string name, int maxLength, ICollection<string> errors)
    {
        if (value is null || value.Trim().Length == 0) errors.Add($"{name} là bắt buộc.");
        else if (value.Trim().Length > maxLength) errors.Add($"{name} không được vượt quá {maxLength} ký tự.");
    }

    private static void EnsureValid(IReadOnlyList<string> errors)
    {
        if (errors.Count > 0)
            throw new ValidationException(string.Join(Environment.NewLine, errors));
    }
}
