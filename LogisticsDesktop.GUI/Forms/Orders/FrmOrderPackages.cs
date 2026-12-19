using System.ComponentModel;
using LogisticsDesktop.BLL.Interfaces;
using LogisticsDesktop.DTO.Models;
using LogisticsDesktop.GUI.Helpers;

namespace LogisticsDesktop.GUI.Forms;

public partial class FrmOrderPackages : Form
{
    private IOrderPackageService? _packageService;
    private Order? _order;
    private bool _hasChanges;

    public FrmOrderPackages()
    {
        InitializeComponent();
    }

    public FrmOrderPackages(Order order, IOrderPackageService packageService) : this()
    {
        _order = order ?? throw new ArgumentNullException(nameof(order));
        _packageService = packageService ?? throw new ArgumentNullException(nameof(packageService));
        lblOrder.Text = $"Đơn {order.OrderCode} · {order.CustomerName}";
        Load += FrmOrderPackages_Load;
        FormClosing += (_, _) =>
        {
            if (_hasChanges && DialogResult == DialogResult.None)
            {
                DialogResult = DialogResult.OK;
            }
        };
    }

    /// <summary>Nạp dữ liệu ban đầu cho màn hình kiện hàng.</summary>
    private void FrmOrderPackages_Load(object? sender, EventArgs e)
    {
        if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime ||
            _order is null || _packageService is null)
        {
            return;
        }

        ConfigureGrids();
        LoadPackages();
        LoadDetails();
        UpdateLineTotal();
    }

    private void ConfigureGrids()
    {
        foreach (var grid in new[] { dgvPackages, dgvDetails })
        {
            grid.AutoGenerateColumns = true;
            grid.ReadOnly = true;
            grid.MultiSelect = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
        }
    }

    private void LoadPackages()
    {
        if (_order is null || _packageService is null) return;
        var rows = _packageService.GetPackages(_order.Id).Select(package => new PackageGridRow(
            package.Id,
            package.Description,
            package.ActualWeightKg,
            package.Dimensions,
            package.VolumeWeightKg,
            package.ChargeableWeightKg,
            package.IsFragile ? "Có" : "Không",
            package.DeclaredValue,
            package.ItemCategory,
            package.StatusName)).ToList();

        dgvPackages.DataSource = rows;
        SetHeader(dgvPackages, nameof(PackageGridRow.Id), "Mã");
        SetHeader(dgvPackages, nameof(PackageGridRow.Description), "Kiện hàng");
        SetHeader(dgvPackages, nameof(PackageGridRow.ActualWeightKg), "Khối lượng thực (kg)");
        SetHeader(dgvPackages, nameof(PackageGridRow.Dimensions), "Kích thước");
        SetHeader(dgvPackages, nameof(PackageGridRow.VolumeWeightKg), "Khối lượng quy đổi");
        SetHeader(dgvPackages, nameof(PackageGridRow.ChargeableWeightKg), "Khối lượng tính cước");
        SetHeader(dgvPackages, nameof(PackageGridRow.Fragile), "Dễ vỡ");
        SetHeader(dgvPackages, nameof(PackageGridRow.DeclaredValue), "Giá trị khai báo");
        SetHeader(dgvPackages, nameof(PackageGridRow.ItemCategory), "Nhóm hàng");
        SetHeader(dgvPackages, nameof(PackageGridRow.Status), "Trạng thái");
    }

    private void LoadDetails()
    {
        if (_order is null || _packageService is null) return;
        var rows = _packageService.GetDetails(_order.Id).Select(detail => new DetailGridRow(
            detail.Id,
            detail.ProductName,
            detail.Quantity,
            detail.UnitPrice,
            detail.LineTotal)).ToList();

        dgvDetails.DataSource = rows;
        SetHeader(dgvDetails, nameof(DetailGridRow.Id), "Mã");
        SetHeader(dgvDetails, nameof(DetailGridRow.ProductName), "Hàng hóa");
        SetHeader(dgvDetails, nameof(DetailGridRow.Quantity), "Số lượng");
        SetHeader(dgvDetails, nameof(DetailGridRow.UnitPrice), "Đơn giá (VNĐ)");
        SetHeader(dgvDetails, nameof(DetailGridRow.LineTotal), "Thành tiền (VNĐ)");
    }

    private static void SetHeader(DataGridView grid, string columnName, string headerText)
    {
        if (grid.Columns[columnName] is DataGridViewColumn column)
        {
            column.HeaderText = headerText;
        }
    }

    private void dgvPackages_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || dgvPackages.Rows[e.RowIndex].DataBoundItem is not PackageGridRow row ||
            _order is null || _packageService is null)
        {
            return;
        }

        var package = _packageService.GetPackages(_order.Id).FirstOrDefault(item => item.Id == row.Id);
        if (package is null) return;

        txtPackageDescription.Text = package.Description;
        nudPackageWeight.Value = package.ActualWeightKg;
        nudLength.Value = package.LengthCm;
        nudWidth.Value = package.WidthCm;
        nudHeight.Value = package.HeightCm;
        chkFragile.Checked = package.IsFragile;
        nudDeclaredValue.Value = NumericRangeHelper.Clamp(package.DeclaredValue, nudDeclaredValue.Minimum, nudDeclaredValue.Maximum);
        txtCategory.Text = package.ItemCategory;
        txtHandling.Text = package.HandlingInstructions;
        txtPackageId.Text = package.Id.ToString();
    }

}
