using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using LogisticsDesktop.BLL.Interfaces;

namespace LogisticsDesktop.GUI.Forms;

public partial class FrmUnpaidShippingReport : Form
{
    private readonly IOrderService _orderService;

    public FrmUnpaidShippingReport(IOrderService orderService)
    {
        _orderService = orderService ?? throw new ArgumentNullException(nameof(orderService));
        InitializeComponent();
    }

    private void FrmUnpaidShippingReport_Load(object? sender, EventArgs e)
    {
        dtpThrough.Value = DateTime.Today;
        dtpFrom.Value = DateTime.Today.AddDays(-30);
        LoadReport();
    }

    private void btnFilter_Click(object? sender, EventArgs e)
    {
        LoadReport();
    }

    private void LoadReport()
    {
        if (dtpFrom.Value.Date > dtpThrough.Value.Date)
        {
            MessageBox.Show(
                "Ngày bắt đầu không được lớn hơn ngày kết thúc.",
                "Bộ lọc không hợp lệ",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            dtpFrom.Focus();
            return;
        }

        try
        {
            var rows = _orderService.GetUnpaidShippingReport(
                dtpFrom.Value.Date,
                dtpThrough.Value.Date,
                txtOrderCode.Text);

            dgvReport.DataSource = rows;

            var totalFee = rows.Sum(r => r.ShippingFee);
            lblSummary.Text = $"Số đơn còn phí: {rows.Count:N0}     Tổng phí cần thu: {totalFee:N0} VNĐ";
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Không thể tải báo cáo đơn còn phí vận chuyển.\n\nChi tiết: {ex.Message}",
                "Lỗi tải báo cáo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
