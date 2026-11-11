using System.Data;

namespace LogisticsDesktop.GUI.Forms;

public partial class FrmOrder : Form
{
    // Dữ liệu tạm (chưa kết nối CSDL)
    private DataTable dtOrders = new DataTable();
    private int nextId = 1;

    public FrmOrder()
    {
        InitializeComponent();
        Load += FrmOrder_Load;
    }

    private void FrmOrder_Load(object? sender, EventArgs e)
    {
        InitData();
        LoadCombos();
        dgvDonHang.DataSource = dtOrders;
        ClearInput();
    }

    // ---------- Khởi tạo ----------
    private void InitData()
    {
        dtOrders = new DataTable();
        dtOrders.Columns.Add("Mã đơn", typeof(int));
        dtOrders.Columns.Add("Khách hàng", typeof(string));
        dtOrders.Columns.Add("Người nhận", typeof(string));
        dtOrders.Columns.Add("SĐT", typeof(string));
        dtOrders.Columns.Add("Địa chỉ giao", typeof(string));
        dtOrders.Columns.Add("Trọng lượng (kg)", typeof(decimal));
        dtOrders.Columns.Add("Trạng thái", typeof(string));
    }

    private void LoadCombos()
    {
        if (cboKhachHang.Items.Count == 0)
            cboKhachHang.Items.AddRange(new object[] { "Công ty ABC", "Công ty XYZ", "Nguyễn Văn A" });

        if (cboTrangThai.Items.Count == 0)
            cboTrangThai.Items.AddRange(new object[] { "Chờ xử lý", "Đang giao", "Đã giao", "Đã hủy" });
    }

    private void ClearInput()
    {
        cboKhachHang.SelectedIndex = -1;
        cboTrangThai.SelectedIndex = 0;
        txtNguoiNhan.Clear();
        txtSDT.Clear();
        txtDiaChiGiao.Clear();
        nudTrongLuong.Value = 0;
        txtTimKiem.Clear();
        cboKhachHang.Focus();
    }

    private bool ValidateInput()
    {
        if (cboKhachHang.SelectedIndex < 0)
        {
            MessageBox.Show("Vui lòng chọn khách hàng.", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            cboKhachHang.Focus();
            return false;
        }
        if (string.IsNullOrWhiteSpace(txtNguoiNhan.Text))
        {
            MessageBox.Show("Vui lòng nhập tên người nhận.", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtNguoiNhan.Focus();
            return false;
        }
        if (string.IsNullOrWhiteSpace(txtSDT.Text))
        {
            MessageBox.Show("Vui lòng nhập số điện thoại.", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtSDT.Focus();
            return false;
        }
        if (string.IsNullOrWhiteSpace(txtDiaChiGiao.Text))
        {
            MessageBox.Show("Vui lòng nhập địa chỉ giao hàng.", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtDiaChiGiao.Focus();
            return false;
        }
        if (nudTrongLuong.Value <= 0)
        {
            MessageBox.Show("Trọng lượng phải lớn hơn 0.", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            nudTrongLuong.Focus();
            return false;
        }
        return true;
    }

    // ---------- Các nút ----------
    private void btnThem_Click(object? sender, EventArgs e)
    {
        if (!ValidateInput()) return;

        dtOrders.Rows.Add(nextId++, cboKhachHang.Text, txtNguoiNhan.Text.Trim(),
            txtSDT.Text.Trim(), txtDiaChiGiao.Text.Trim(),
            nudTrongLuong.Value, cboTrangThai.Text);

        ClearInput();
    }

    private void btnSua_Click(object? sender, EventArgs e)
    {
        if (dgvDonHang.CurrentRow?.DataBoundItem is not DataRowView row)
        {
            MessageBox.Show("Vui lòng chọn đơn cần sửa.", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        if (!ValidateInput()) return;

        row["Khách hàng"] = cboKhachHang.Text;
        row["Người nhận"] = txtNguoiNhan.Text.Trim();
        row["SĐT"] = txtSDT.Text.Trim();
        row["Địa chỉ giao"] = txtDiaChiGiao.Text.Trim();
        row["Trọng lượng (kg)"] = nudTrongLuong.Value;
        row["Trạng thái"] = cboTrangThai.Text;

        ClearInput();
    }

    private void btnXoa_Click(object? sender, EventArgs e)
    {
        if (dgvDonHang.CurrentRow?.DataBoundItem is not DataRowView row)
        {
            MessageBox.Show("Vui lòng chọn đơn cần xóa.", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var confirm = MessageBox.Show("Bạn có chắc muốn xóa đơn này?", "Xác nhận",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);

        if (confirm == DialogResult.Yes)
        {
            row.Delete();
            ClearInput();
        }
    }

    private void btnTimKiem_Click(object? sender, EventArgs e)
    {
        string keyword = txtTimKiem.Text.Trim().Replace("'", "''");

        if (string.IsNullOrEmpty(keyword))
        {
            dtOrders.DefaultView.RowFilter = "";
            return;
        }

        dtOrders.DefaultView.RowFilter =
            $"[Người nhận] LIKE '%{keyword}%' OR [Khách hàng] LIKE '%{keyword}%' " +
            $"OR [SĐT] LIKE '%{keyword}%' OR [Địa chỉ giao] LIKE '%{keyword}%'";
    }

    private void btnLamMoi_Click(object? sender, EventArgs e)
    {
        dtOrders.DefaultView.RowFilter = "";
        ClearInput();
        dgvDonHang.ClearSelection();
    }

    // Click vào dòng → đổ dữ liệu lên các ô nhập
    private void dgvDonHang_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;

        DataGridViewRow r = dgvDonHang.Rows[e.RowIndex];
        cboKhachHang.Text = r.Cells["Khách hàng"].Value?.ToString();
        txtNguoiNhan.Text = r.Cells["Người nhận"].Value?.ToString();
        txtSDT.Text = r.Cells["SĐT"].Value?.ToString();
        txtDiaChiGiao.Text = r.Cells["Địa chỉ giao"].Value?.ToString();
        nudTrongLuong.Value = Convert.ToDecimal(r.Cells["Trọng lượng (kg)"].Value);
        cboTrangThai.Text = r.Cells["Trạng thái"].Value?.ToString();
    }
}
