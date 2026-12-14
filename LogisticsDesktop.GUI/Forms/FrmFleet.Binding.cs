using System.ComponentModel;
using LogisticsDesktop.BLL.Interfaces;
using LogisticsDesktop.DTO.Models;

namespace LogisticsDesktop.GUI.Forms;

public partial class FrmFleet
{
    private void ConfigureGrids()
    {
        ConfigureGrid(dgvVehicles);
        ConfigureGrid(dgvAssignments);
        ConfigureGrid(dgvMaintenance);
        colVehicleId.DataPropertyName = nameof(Vehicle.Id);
        colVehicleCode.DataPropertyName = nameof(Vehicle.Code);
        colLicensePlate.DataPropertyName = nameof(Vehicle.LicensePlate);
        colVehicleType.DataPropertyName = nameof(Vehicle.TypeName);
        colMakeModel.DataPropertyName = nameof(Vehicle.MakeModel);
        colCapacity.DataPropertyName = nameof(Vehicle.CapacityKg);
        colOdometer.DataPropertyName = nameof(Vehicle.OdometerKm);
        colVehicleStatus.DataPropertyName = nameof(Vehicle.StatusName);
        colCurrentDriver.DataPropertyName = nameof(Vehicle.CurrentDriverName);
        colAssignmentVehicle.DataPropertyName = nameof(VehicleAssignment.VehicleCode);
        colAssignmentPlate.DataPropertyName = nameof(VehicleAssignment.LicensePlate);
        colAssignmentDriver.DataPropertyName = nameof(VehicleAssignment.DriverName);
        colAssignedAt.DataPropertyName = nameof(VehicleAssignment.AssignedAt);
        colAssignedBy.DataPropertyName = nameof(VehicleAssignment.AssignedBy);
        colAssignmentStatus.DataPropertyName = nameof(VehicleAssignment.AssignmentStatus);
        colReleasedAt.DataPropertyName = nameof(VehicleAssignment.ReleasedAt);
        colMaintenanceVehicle.DataPropertyName = nameof(VehicleMaintenance.VehicleCode);
        colMaintenancePlate.DataPropertyName = nameof(VehicleMaintenance.LicensePlate);
        colMaintenanceType.DataPropertyName = nameof(VehicleMaintenance.TypeName);
        colMaintenanceDescription.DataPropertyName = nameof(VehicleMaintenance.Description);
        colServiceDate.DataPropertyName = nameof(VehicleMaintenance.ServiceDate);
        colMaintenanceOdometer.DataPropertyName = nameof(VehicleMaintenance.OdometerKm);
        colMaintenanceCost.DataPropertyName = nameof(VehicleMaintenance.Cost);
        colNextServiceDate.DataPropertyName = nameof(VehicleMaintenance.NextServiceDate);
        colMaintenanceStatus.DataPropertyName = nameof(VehicleMaintenance.StatusName);
        colMaintenanceRecordedBy.DataPropertyName = nameof(VehicleMaintenance.RecordedBy);
    }

    private static void ConfigureGrid(DataGridView grid)
    {
        grid.AutoGenerateColumns = false;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.ReadOnly = true;
        grid.MultiSelect = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.BackgroundColor = Color.White;
        grid.RowHeadersVisible = false;
    }

    private static void Bind<T>(DataGridView grid, IEnumerable<T> rows)
    {
        grid.DataSource = null;
        grid.DataSource = rows.ToList();
    }

    private static void BindCombo<T>(ComboBox combo, IReadOnlyList<T> rows, string displayMember, string valueMember)
    {
        combo.DataSource = null;
        combo.DisplayMember = displayMember;
        combo.ValueMember = valueMember;
        combo.DataSource = rows.ToList();
    }

    private void BindVehicleOptions()
    {
        cboVehicleType.DisplayMember = nameof(EnumOption<VehicleType>.Name);
        cboVehicleType.ValueMember = nameof(EnumOption<VehicleType>.Value);
        cboVehicleType.DataSource = new[]
        {
            new EnumOption<VehicleType>("Xe máy", VehicleType.Motorcycle),
            new EnumOption<VehicleType>("Xe van", VehicleType.Van),
            new EnumOption<VehicleType>("Xe tải", VehicleType.Truck),
            new EnumOption<VehicleType>("Xe đầu kéo / container", VehicleType.ContainerTruck),
            new EnumOption<VehicleType>("Khác", VehicleType.Other)
        };

        cboVehicleStatus.DisplayMember = nameof(EnumOption<VehicleStatus>.Name);
        cboVehicleStatus.ValueMember = nameof(EnumOption<VehicleStatus>.Value);
        cboVehicleStatus.DataSource = new[]
        {
            new EnumOption<VehicleStatus>("Sẵn sàng", VehicleStatus.Available),
            new EnumOption<VehicleStatus>("Đang bảo trì", VehicleStatus.Maintenance),
            new EnumOption<VehicleStatus>("Ngừng hoạt động", VehicleStatus.Inactive)
        };
    }

    private void BindMaintenanceOptions()
    {
        cboMaintenanceType.DisplayMember = nameof(EnumOption<VehicleMaintenanceType>.Name);
        cboMaintenanceType.ValueMember = nameof(EnumOption<VehicleMaintenanceType>.Value);
        cboMaintenanceType.DataSource = new[]
        {
            new EnumOption<VehicleMaintenanceType>("Bảo dưỡng định kỳ", VehicleMaintenanceType.Periodic),
            new EnumOption<VehicleMaintenanceType>("Sửa chữa", VehicleMaintenanceType.Repair),
            new EnumOption<VehicleMaintenanceType>("Kiểm định", VehicleMaintenanceType.Inspection),
            new EnumOption<VehicleMaintenanceType>("Lốp xe", VehicleMaintenanceType.Tires),
            new EnumOption<VehicleMaintenanceType>("Khác", VehicleMaintenanceType.Other)
        };
    }

    private void BindMaintenanceStatuses()
    {
        cboMaintenanceStatus.DisplayMember = nameof(EnumOption<VehicleMaintenanceStatus>.Name);
        cboMaintenanceStatus.ValueMember = nameof(EnumOption<VehicleMaintenanceStatus>.Value);
        cboMaintenanceStatus.DataSource = new[]
        {
            new EnumOption<VehicleMaintenanceStatus>("Lên lịch bảo trì", VehicleMaintenanceStatus.Scheduled),
            new EnumOption<VehicleMaintenanceStatus>("Đã hoàn tất", VehicleMaintenanceStatus.Completed)
        };
    }

    private void SelectVehicle(int id)
    {
        foreach (DataGridViewRow row in dgvVehicles.Rows)
        {
            if (row.DataBoundItem is Vehicle vehicle && vehicle.Id == id)
            {
                row.Selected = true;
                dgvVehicles.CurrentCell = row.Cells[0];
                break;
            }
        }
    }

    private void ClearVehicleInputs()
    {
        txtVehicleId.Clear();
        txtVehicleCode.Clear();
        txtLicensePlate.Clear();
        cboVehicleType.SelectedValue = VehicleType.Van;
        txtMakeModel.Clear();
        numCapacity.Value = 1;
        numOdometer.Value = 0;
        cboVehicleStatus.SelectedValue = VehicleStatus.Available;
        txtVehicleNotes.Clear();
        dgvVehicles.ClearSelection();
    }

    private static int SelectedId(ComboBox combo) =>
        combo.SelectedValue is null ? 0 : int.TryParse(combo.SelectedValue.ToString(), out var id) ? id : 0;

    private static bool ShowValidationErrors(IReadOnlyList<string> errors)
    {
        if (errors.Count == 0) return false;
        MessageBox.Show(string.Join(Environment.NewLine, errors), "Dữ liệu chưa hợp lệ",
            MessageBoxButtons.OK, MessageBoxIcon.Warning);
        return true;
    }

    private void RunSafely(Action action)
    {
        try { action(); }
        catch (Exception exception)
        {
            MessageBox.Show(this, exception.Message, "Không thể hoàn tất thao tác",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ShowSuccess(string message) =>
        MessageBox.Show(this, message, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

    private void ShowInputMessage(string message) =>
        MessageBox.Show(this, message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

    private sealed record EnumOption<TEnum>(string Name, TEnum Value) where TEnum : struct, Enum;
}
