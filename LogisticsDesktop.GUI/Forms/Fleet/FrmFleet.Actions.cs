using System.ComponentModel;
using LogisticsDesktop.BLL.Interfaces;
using LogisticsDesktop.DTO.Models;

namespace LogisticsDesktop.GUI.Forms;

public partial class FrmFleet
{
    /// <summary>Ghi lịch bảo trì mới cho xe.</summary>
    private void btnMaintenanceAdd_Click(object? sender, EventArgs e)
    {
        var maintenance = BuildMaintenance();
        if (ShowValidationErrors(Fleet.ValidateMaintenance(maintenance))) return;

        RunSafely(() =>
        {
            Fleet.AddMaintenance(maintenance);
            LoadAllData();
            ShowSuccess(maintenance.Status == VehicleMaintenanceStatus.Scheduled
                ? "Đã lên lịch bảo trì. Xe được chuyển sang trạng thái đang bảo trì."
                : "Đã lưu lịch sử bảo trì hoàn tất.");
        });
    }

    /// <summary>Đánh dấu đợt bảo trì hoàn tất.</summary>
    private void btnMaintenanceComplete_Click(object? sender, EventArgs e)
    {
        if (!_selectedMaintenanceId.HasValue)
        {
            ShowInputMessage("Chọn phiếu bảo trì đang lên lịch trong danh sách.");
            return;
        }

        RunSafely(() =>
        {
            Fleet.CompleteMaintenance(_selectedMaintenanceId.Value);
            _selectedMaintenanceId = null;
            btnMaintenanceComplete.Enabled = false;
            LoadAllData();
            ShowSuccess("Đã hoàn tất bảo trì. Nếu xe không còn lịch bảo trì khác, xe được đưa về trạng thái sẵn sàng.");
        });
    }

    /// <summary>Tải lại danh sách bảo trì.</summary>
    private void btnMaintenanceRefresh_Click(object? sender, EventArgs e) => RunSafely(LoadMaintenance);

    /// <summary>Lọc lịch bảo trì theo xe được chọn.</summary>
    private void cboMaintenanceVehicle_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!IsDesignTime && _fleetService is not null) RunSafely(LoadMaintenance);
    }

    private void dgvMaintenance_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || dgvMaintenance.Rows[e.RowIndex].DataBoundItem is not VehicleMaintenance maintenance)
        {
            _selectedMaintenanceId = null;
            btnMaintenanceComplete.Enabled = false;
            return;
        }

        _selectedMaintenanceId = maintenance.Status == VehicleMaintenanceStatus.Scheduled ? maintenance.Id : null;
        btnMaintenanceComplete.Enabled = _selectedMaintenanceId.HasValue;
    }

    private Vehicle BuildVehicle() => new()
    {
        Code = txtVehicleCode.Text,
        LicensePlate = txtLicensePlate.Text,
        Type = cboVehicleType.SelectedValue is VehicleType type ? type : VehicleType.Van,
        MakeModel = txtMakeModel.Text,
        CapacityKg = numCapacity.Value,
        OdometerKm = numOdometer.Value,
        Status = cboVehicleStatus.SelectedValue is VehicleStatus status ? status : VehicleStatus.Available,
        Notes = txtVehicleNotes.Text
    };

    private VehicleMaintenance BuildMaintenance() => new()
    {
        VehicleId = SelectedId(cboMaintenanceVehicle),
        Type = cboMaintenanceType.SelectedValue is VehicleMaintenanceType type ? type : VehicleMaintenanceType.Other,
        Description = txtMaintenanceDescription.Text,
        ServiceDate = dtpServiceDate.Value.Date,
        OdometerKm = numMaintenanceOdometer.Value,
        Cost = numMaintenanceCost.Value,
        NextServiceDate = dtpNextServiceDate.Checked ? dtpNextServiceDate.Value.Date : null,
        Status = cboMaintenanceStatus.SelectedValue is VehicleMaintenanceStatus status
            ? status : VehicleMaintenanceStatus.Scheduled,
        RecordedBy = _currentUser?.DisplayName ?? string.Empty,
        Note = txtMaintenanceNote.Text
    };

    private void LoadAllData()
    {
        var vehicles = Fleet.GetVehicles();
        var drivers = Drivers.GetAll().Where(driver => driver.IsActive).ToList();
        Bind(dgvVehicles, Fleet.GetVehicles(txtVehicleSearch.Text));
        BindCombo(cboAssignmentVehicle,
            vehicles.Where(vehicle => vehicle.Status == VehicleStatus.Available && string.IsNullOrWhiteSpace(vehicle.CurrentDriverName)).ToList(),
            nameof(Vehicle.Code), nameof(Vehicle.Id));
        BindCombo(cboAssignmentDriver, drivers, nameof(Driver.FullName), nameof(Driver.Id));
        BindCombo(cboMaintenanceVehicle,
            vehicles.Where(vehicle => vehicle.Status != VehicleStatus.Inactive).ToList(),
            nameof(Vehicle.Code), nameof(Vehicle.Id));
        LoadAssignments();
        LoadMaintenance();
    }

    private void LoadVehicles() => Bind(dgvVehicles, Fleet.GetVehicles(txtVehicleSearch.Text));

    private void LoadAssignments() => Bind(dgvAssignments, Fleet.GetAssignments(activeOnly: !chkShowAssignmentHistory.Checked));

    private void LoadMaintenance()
    {
        _selectedMaintenanceId = null;
        btnMaintenanceComplete.Enabled = false;
        var vehicleId = SelectedId(cboMaintenanceVehicle);
        Bind(dgvMaintenance, Fleet.GetMaintenance(vehicleId > 0 ? vehicleId : null));
    }

}
