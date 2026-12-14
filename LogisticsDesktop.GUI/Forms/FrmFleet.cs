using System.ComponentModel;
using LogisticsDesktop.BLL.Interfaces;
using LogisticsDesktop.DTO.Models;

namespace LogisticsDesktop.GUI.Forms;

public partial class FrmFleet : Form
{
    private readonly IFleetService? _fleetService;
    private readonly IDriverService? _driverService;
    private readonly UserAccount? _currentUser;
    private int? _selectedMaintenanceId;

    // Constructor mặc định dành cho Windows Forms Designer.
    public FrmFleet()
    {
        InitializeComponent();
        ConfigureGrids();
        BindVehicleOptions();
        BindMaintenanceOptions();
        BindMaintenanceStatuses();
    }

    public FrmFleet(IFleetService fleetService, IDriverService driverService, UserAccount currentUser)
        : this()
    {
        _fleetService = fleetService ?? throw new ArgumentNullException(nameof(fleetService));
        _driverService = driverService ?? throw new ArgumentNullException(nameof(driverService));
        _currentUser = currentUser ?? throw new ArgumentNullException(nameof(currentUser));
    }

    private bool IsDesignTime => DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime;

    private IFleetService Fleet =>
        _fleetService ?? throw new InvalidOperationException("FrmFleet chưa được cung cấp IFleetService.");

    private IDriverService Drivers =>
        _driverService ?? throw new InvalidOperationException("FrmFleet chưa được cung cấp IDriverService.");

    private void FrmFleet_Load(object? sender, EventArgs e)
    {
        if (IsDesignTime || _fleetService is null || _driverService is null) return;
        RunSafely(LoadAllData);
    }

    private void btnVehicleSearch_Click(object? sender, EventArgs e) => RunSafely(LoadVehicles);

    private void btnVehicleRefresh_Click(object? sender, EventArgs e)
    {
        txtVehicleSearch.Clear();
        RunSafely(LoadAllData);
    }

    private void btnVehicleAdd_Click(object? sender, EventArgs e)
    {
        var vehicle = BuildVehicle();
        if (ShowValidationErrors(Fleet.ValidateVehicle(vehicle))) return;
        RunSafely(() =>
        {
            Fleet.AddVehicle(vehicle);
            LoadAllData();
            ClearVehicleInputs();
            ShowSuccess("Đã thêm phương tiện.");
        });
    }

    private void btnVehicleUpdate_Click(object? sender, EventArgs e)
    {
        if (!int.TryParse(txtVehicleId.Text, out var vehicleId) || vehicleId <= 0)
        {
            ShowInputMessage("Chọn phương tiện cần cập nhật trong danh sách.");
            return;
        }

        var vehicle = BuildVehicle();
        vehicle.Id = vehicleId;
        if (ShowValidationErrors(Fleet.ValidateVehicle(vehicle))) return;
        RunSafely(() =>
        {
            Fleet.UpdateVehicle(vehicle);
            LoadAllData();
            SelectVehicle(vehicleId);
            ShowSuccess("Đã cập nhật phương tiện.");
        });
    }

    private void btnVehicleClear_Click(object? sender, EventArgs e) => ClearVehicleInputs();

    private void dgvVehicles_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || dgvVehicles.Rows[e.RowIndex].DataBoundItem is not Vehicle vehicle) return;
        txtVehicleId.Text = vehicle.Id.ToString();
        txtVehicleCode.Text = vehicle.Code;
        txtLicensePlate.Text = vehicle.LicensePlate;
        cboVehicleType.SelectedValue = vehicle.Type;
        txtMakeModel.Text = vehicle.MakeModel;
        numCapacity.Value = Math.Min(numCapacity.Maximum, vehicle.CapacityKg);
        numOdometer.Value = Math.Min(numOdometer.Maximum, vehicle.OdometerKm);
        cboVehicleStatus.SelectedValue = vehicle.Status;
        txtVehicleNotes.Text = vehicle.Notes;
    }

    private void btnAssignDriver_Click(object? sender, EventArgs e)
    {
        var vehicleId = SelectedId(cboAssignmentVehicle);
        var driverId = SelectedId(cboAssignmentDriver);
        var assignedBy = _currentUser?.DisplayName ?? string.Empty;
        if (ShowValidationErrors(Fleet.ValidateAssignment(vehicleId, driverId, assignedBy, txtAssignmentNote.Text))) return;

        RunSafely(() =>
        {
            Fleet.AssignDriver(vehicleId, driverId, assignedBy, txtAssignmentNote.Text);
            txtAssignmentNote.Clear();
            LoadAllData();
            ShowSuccess("Đã phân công tài xế cho phương tiện.");
        });
    }

    private void btnReleaseAssignment_Click(object? sender, EventArgs e)
    {
        if (dgvAssignments.CurrentRow?.DataBoundItem is not VehicleAssignment assignment || !assignment.IsActive)
        {
            ShowInputMessage("Chọn phân công đang hiệu lực cần thu hồi.");
            return;
        }

        if (MessageBox.Show(this,
                $"Thu hồi xe {assignment.VehicleCode} khỏi tài xế {assignment.DriverName}?",
                "Xác nhận thu hồi", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        RunSafely(() =>
        {
            Fleet.ReleaseAssignment(assignment.Id, _currentUser?.DisplayName ?? string.Empty, txtAssignmentNote.Text);
            txtAssignmentNote.Clear();
            LoadAllData();
            ShowSuccess("Đã thu hồi phân công. Lịch sử vẫn được lưu.");
        });
    }

    private void chkShowAssignmentHistory_CheckedChanged(object? sender, EventArgs e)
    {
        if (!IsDesignTime && _fleetService is not null) RunSafely(LoadAssignments);
    }

    private void dgvAssignments_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        btnReleaseAssignment.Enabled = e.RowIndex >= 0 &&
            dgvAssignments.Rows[e.RowIndex].DataBoundItem is VehicleAssignment assignment && assignment.IsActive;
    }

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

    private void btnMaintenanceRefresh_Click(object? sender, EventArgs e) => RunSafely(LoadMaintenance);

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
