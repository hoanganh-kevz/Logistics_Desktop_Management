using LogisticsDesktop.BLL.Interfaces;
using LogisticsDesktop.DTO.Models;
using System.ComponentModel;

namespace LogisticsDesktop.GUI.Forms;

public partial class FrmDriver : Form
{
    private readonly IDriverService? _driverService;

    // Constructor mặc định: chỉ dùng cho Windows Forms Designer.
    // Không tạo service và không kết nối database.
    public FrmDriver()
    {
        InitializeComponent();
        ConfigureGrid();
    }

    // Constructor dùng khi chạy thật: nhận IDriverService từ nơi mở Form (ví dụ FrmMain).
    public FrmDriver(IDriverService driverService)
        : this()
    {
        _driverService = driverService ?? throw new ArgumentNullException(nameof(driverService));
    }

    private bool IsDesignTime => DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime;

    private IDriverService Service =>
        _driverService ?? throw new InvalidOperationException("FrmDriver chưa được cung cấp IDriverService.");

    private void FrmDriver_Load(object? sender, EventArgs e)
    {
        if (IsDesignTime)
        {
            return;
        }

        if (_driverService is null)
        {
            SetActionsEnabled(false);
            return;
        }

        RunSafely(() =>
        {
            LoadDrivers();
            ClearInputs();
        });
    }

    private void btnAdd_Click(object? sender, EventArgs e)
    {
        var driver = BuildDriver();
        if (ShowValidationErrors(Service.Validate(driver)))
        {
            return;
        }

        RunSafely(() =>
        {
            var driverId = Service.Add(driver);
            LoadDrivers();
            ClearInputs();
            MessageBox.Show($"Đã thêm tài xế mã {driverId}.", "Thành công",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        });
    }

    private void btnEdit_Click(object? sender, EventArgs e)
    {
        if (!int.TryParse(txtDriverId.Text, out var driverId) || driverId <= 0)
        {
            ShowInputMessage("Chọn tài xế cần sửa trong danh sách.");
            return;
        }

        var driver = BuildDriver();
        driver.Id = driverId;
        if (ShowValidationErrors(Service.Validate(driver)))
        {
            return;
        }

        RunSafely(() =>
        {
            Service.Update(driver);
            LoadDrivers();
            ClearInputs();
            MessageBox.Show("Đã cập nhật tài xế.", "Thành công",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        });
    }

    private void btnDelete_Click(object? sender, EventArgs e)
    {
        if (!int.TryParse(txtDriverId.Text, out var driverId) || driverId <= 0)
        {
            ShowInputMessage("Chọn tài xế cần xóa trong danh sách.");
            return;
        }

        var result = MessageBox.Show(
            "Bạn có chắc muốn xóa tài xế này?",
            "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
        if (result != DialogResult.Yes)
        {
            return;
        }

        RunSafely(() =>
        {
            Service.Delete(driverId);
            LoadDrivers();
            ClearInputs();
            MessageBox.Show("Đã xóa tài xế.", "Thành công",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        });
    }

    private void btnSearch_Click(object? sender, EventArgs e)
    {
        RunSafely(() => BindDrivers(Service.Search(txtSearch.Text.Trim())));
    }

    private void txtSearch_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter)
        {
            return;
        }

        e.SuppressKeyPress = true;
        btnSearch.PerformClick();
    }

    private void btnRefresh_Click(object? sender, EventArgs e)
    {
        RunSafely(() =>
        {
            txtSearch.Clear();
            LoadDrivers();
            dgvDrivers.ClearSelection();
            ClearInputs();
        });
    }

    private void dgvDrivers_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || dgvDrivers.Rows[e.RowIndex].DataBoundItem is not Driver driver)
        {
            return;
        }

        txtDriverId.Text = driver.Id.ToString();
        txtFullName.Text = driver.FullName;
        txtPhoneNumber.Text = driver.PhoneNumber;
        txtLicenseNumber.Text = driver.LicenseNumber;
        chkIsActive.Checked = driver.IsActive;
    }

    // Hiển thị cột trạng thái bằng chữ thay vì True/False.
    private void dgvDrivers_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || dgvDrivers.Columns[e.ColumnIndex] != colStatus)
        {
            return;
        }

        if (e.Value is bool isActive)
        {
            e.Value = isActive ? "Đang hoạt động" : "Ngừng hoạt động";
            e.FormattingApplied = true;
        }
    }

    private Driver BuildDriver()
    {
        return new Driver
        {
            FullName = txtFullName.Text.Trim(),
            PhoneNumber = txtPhoneNumber.Text.Trim(),
            LicenseNumber = txtLicenseNumber.Text.Trim(),
            IsActive = chkIsActive.Checked
        };
    }

    private void ConfigureGrid()
    {
        txtDriverId.ReadOnly = true;
        dgvDrivers.AutoGenerateColumns = false;
        dgvDrivers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvDrivers.MultiSelect = false;
        dgvDrivers.ReadOnly = true;
        dgvDrivers.AllowUserToAddRows = false;
        dgvDrivers.AllowUserToDeleteRows = false;
        colDriverId.DataPropertyName = nameof(Driver.Id);
        colFullName.DataPropertyName = nameof(Driver.FullName);
        colPhoneNumber.DataPropertyName = nameof(Driver.PhoneNumber);
        colLicenseNumber.DataPropertyName = nameof(Driver.LicenseNumber);
        colStatus.DataPropertyName = nameof(Driver.IsActive);
    }

    private void LoadDrivers() => BindDrivers(Service.GetAll());

    private void BindDrivers(IReadOnlyList<Driver> drivers)
    {
        dgvDrivers.DataSource = null;
        dgvDrivers.DataSource = drivers.ToList();
    }

    private void ClearInputs()
    {
        txtDriverId.Clear();
        txtFullName.Clear();
        txtPhoneNumber.Clear();
        txtLicenseNumber.Clear();
        chkIsActive.Checked = true;
        txtDriverId.ReadOnly = true;
    }

    private void SetActionsEnabled(bool enabled)
    {
        btnAdd.Enabled = enabled;
        btnEdit.Enabled = enabled;
        btnDelete.Enabled = enabled;
        btnSearch.Enabled = enabled;
        btnRefresh.Enabled = enabled;
    }

    private bool ShowValidationErrors(IReadOnlyList<string> errors)
    {
        if (errors.Count == 0)
        {
            return false;
        }

        MessageBox.Show(string.Join(Environment.NewLine, errors), "Dữ liệu chưa hợp lệ",
            MessageBoxButtons.OK, MessageBoxIcon.Warning);
        return true;
    }

    private void RunSafely(Action action)
    {
        try
        {
            action();
        }
        catch (Exception exception)
        {
            MessageBox.Show(exception.Message, "Không thể hoàn tất thao tác",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ShowInputMessage(string message)
    {
        MessageBox.Show(message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
