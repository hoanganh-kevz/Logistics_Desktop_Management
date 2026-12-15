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

    /// <summary>Nạp dữ liệu ban đầu cho màn hình tài xế.</summary>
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

    /// <summary>Đọc Form, gọi service thêm tài xế và tải lại danh sách.</summary>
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

    /// <summary>Cập nhật tài xế đang chọn sau khi kiểm tra đầu vào.</summary>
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

    /// <summary>Xóa tài xế đang chọn sau khi xác nhận.</summary>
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

    /// <summary>Tìm tài xế theo từ khóa đang nhập.</summary>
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

    /// <summary>Xóa bộ lọc và tải lại danh sách tài xế.</summary>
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

}
