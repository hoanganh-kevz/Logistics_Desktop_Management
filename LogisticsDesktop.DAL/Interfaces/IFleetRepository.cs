using LogisticsDesktop.DTO.Models;

namespace LogisticsDesktop.DAL.Interfaces;

public interface IFleetRepository
{
    IReadOnlyList<Vehicle> GetVehicles(string? keyword = null);

    int AddVehicle(Vehicle vehicle);

    void UpdateVehicle(Vehicle vehicle);

    IReadOnlyList<VehicleAssignment> GetAssignments(bool activeOnly = false);

    int AssignDriver(int vehicleId, int driverId, string assignedBy, string note);

    void ReleaseAssignment(int assignmentId, string releasedBy, string note);

    IReadOnlyList<VehicleMaintenance> GetMaintenance(int? vehicleId = null);

    int AddMaintenance(VehicleMaintenance maintenance);

    void CompleteMaintenance(int maintenanceId);
}
