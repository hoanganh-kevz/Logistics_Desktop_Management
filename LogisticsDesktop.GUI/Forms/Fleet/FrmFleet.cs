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

    /// <summary>Nạp dữ liệu ban đầu cho màn hình đội xe.</summary>
    private void FrmFleet_Load(object? sender, EventArgs e)
    {
        if (IsDesignTime || _fleetService is null || _driverService is null) return;
        RunSafely(LoadAllData);
    }

    /// <summary>Tìm phương tiện theo từ khóa.</summary>
    private void btnVehicleSearch_Click(object? sender, EventArgs e) => RunSafely(LoadVehicles);

    /// <summary>Tải lại danh sách phương tiện.</summary>
    private void btnVehicleRefresh_Click(object? sender, EventArgs e)
    {
        txtVehicleSearch.Clear();
        RunSafely(LoadAllData);
    }

    /// <summary>Tạo phương tiện mới từ dữ liệu trên Form.</summary>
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

    /// <summary>Cập nhật phương tiện đang chọn.</summary>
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

    /// <summary>Xóa các ô nhập thông tin phương tiện.</summary>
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

    /// <summary>Phân công tài xế cho xe đang chọn.</summary>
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

    /// <summary>Thu hồi phân công xe và tài xế.</summary>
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

    private void txtVehicleNotes_TextChanged(object sender, EventArgs e)
    {

    }

    private void lblMakeModel_Click(object sender, EventArgs e)
    {

    }

    private void lblVehicleStatus_Click(object sender, EventArgs e)
    {

    }

    private void txtAssignmentNote_TextChanged(object sender, EventArgs e)
    {

    }

    private void btnReleaseAssignment_Click_1(object sender, EventArgs e)
    {

    }

    private void btnAssignDriver_Click_1(object sender, EventArgs e)
    {

    }

    private void lblMaintenanceType_Click(object sender, EventArgs e)
    {

    }
}
