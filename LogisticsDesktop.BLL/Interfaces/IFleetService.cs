using LogisticsDesktop.DTO.Models;

namespace LogisticsDesktop.BLL.Interfaces;

public interface IFleetService
{
    IReadOnlyList<Vehicle> GetVehicles(string? keyword = null);

    IReadOnlyList<string> ValidateVehicle(Vehicle? vehicle);

    int AddVehicle(Vehicle vehicle);

    void UpdateVehicle(Vehicle vehicle);

    IReadOnlyList<VehicleAssignment> GetAssignments(bool activeOnly = false);

    IReadOnlyList<string> ValidateAssignment(int vehicleId, int driverId, string? assignedBy, string? note);

    int AssignDriver(int vehicleId, int driverId, string assignedBy, string? note);

    void ReleaseAssignment(int assignmentId, string releasedBy, string? note);

    IReadOnlyList<VehicleMaintenance> GetMaintenance(int? vehicleId = null);

    IReadOnlyList<string> ValidateMaintenance(VehicleMaintenance? maintenance);

    int AddMaintenance(VehicleMaintenance maintenance);

    void CompleteMaintenance(int maintenanceId);
}
