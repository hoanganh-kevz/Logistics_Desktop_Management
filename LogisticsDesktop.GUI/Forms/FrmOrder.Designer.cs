#nullable enable

namespace LogisticsDesktop.GUI.Forms;

partial class FrmOrder
{
    private System.ComponentModel.IContainer? components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblTitle = new Label();
        grpThongTin = new GroupBox();
        txtTimKiem = new TextBox();
        btnLamMoi = new Button();
        btnTimKiem = new Button();
        btnXoa = new Button();
        btnSua = new Button();
        btnThem = new Button();
        cboTrangThai = new ComboBox();
        lblTrangThai = new Label();
        nudTrongLuong = new NumericUpDown();
        lblTrongLuong = new Label();
        txtDiaChiGiao = new TextBox();
        lblDiaChiGiao = new Label();
        txtSDT = new TextBox();
        lblSDT = new Label();
        txtNguoiNhan = new TextBox();
        lblNguoiNhan = new Label();
        cboKhachHang = new ComboBox();
        lblKhachHang = new Label();
        dgvDonHang = new DataGridView();
        grpThongTin.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)nudTrongLuong).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvDonHang).BeginInit();
        SuspendLayout();
        // 
        // lblTitle
        // 
        lblTitle.AutoSize = true;
        lblTitle.Location = new Point(12, 20);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(244, 32);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "QUẢN LÝ ĐƠN HÀNG";
        // 
        // grpThongTin
        // 
        grpThongTin.Controls.Add(txtTimKiem);
        grpThongTin.Controls.Add(btnLamMoi);
        grpThongTin.Controls.Add(btnTimKiem);
        grpThongTin.Controls.Add(btnXoa);
        grpThongTin.Controls.Add(btnSua);
        grpThongTin.Controls.Add(btnThem);
        grpThongTin.Controls.Add(cboTrangThai);
        grpThongTin.Controls.Add(lblTrangThai);
        grpThongTin.Controls.Add(nudTrongLuong);
        grpThongTin.Controls.Add(lblTrongLuong);
        grpThongTin.Controls.Add(txtDiaChiGiao);
        grpThongTin.Controls.Add(lblDiaChiGiao);
        grpThongTin.Controls.Add(txtSDT);
        grpThongTin.Controls.Add(lblSDT);
        grpThongTin.Controls.Add(txtNguoiNhan);
        grpThongTin.Controls.Add(lblNguoiNhan);
        grpThongTin.Controls.Add(cboKhachHang);
        grpThongTin.Controls.Add(lblKhachHang);
        grpThongTin.Location = new Point(12, 55);
        grpThongTin.Name = "grpThongTin";
        grpThongTin.Size = new Size(1350, 417);
        grpThongTin.TabIndex = 1;
        grpThongTin.TabStop = false;
        grpThongTin.Text = "Thông tin đơn hàng";
        // 
        // txtTimKiem
        // 
        txtTimKiem.Location = new Point(801, 341);
        txtTimKiem.Name = "txtTimKiem";
        txtTimKiem.Size = new Size(200, 39);
        txtTimKiem.TabIndex = 17;
        // 
        // btnLamMoi
        // 
        btnLamMoi.BackColor = SystemColors.ActiveBorder;
        btnLamMoi.Location = new Point(489, 337);
        btnLamMoi.Name = "btnLamMoi";
        btnLamMoi.Size = new Size(150, 46);
        btnLamMoi.TabIndex = 16;
        btnLamMoi.Text = "Làm mới";
        btnLamMoi.UseVisualStyleBackColor = false;
        btnLamMoi.Click += btnLamMoi_Click;
        // 
        // btnTimKiem
        // 
        btnTimKiem.BackColor = SystemColors.ActiveBorder;
        btnTimKiem.Location = new Point(645, 337);
        btnTimKiem.Name = "btnTimKiem";
        btnTimKiem.Size = new Size(150, 46);
        btnTimKiem.TabIndex = 15;
        btnTimKiem.Text = "Tìm kiếm";
        btnTimKiem.UseVisualStyleBackColor = false;
        btnTimKiem.Click += btnTimKiem_Click;
        // 
        // btnXoa
        // 
        btnXoa.BackColor = SystemColors.ActiveBorder;
        btnXoa.Location = new Point(333, 337);
        btnXoa.Name = "btnXoa";
        btnXoa.Size = new Size(150, 46);
        btnXoa.TabIndex = 14;
        btnXoa.Text = "Xóa";
        btnXoa.UseVisualStyleBackColor = false;
        btnXoa.Click += btnXoa_Click;
        // 
        // btnSua
        // 
        btnSua.BackColor = SystemColors.ActiveBorder;
        btnSua.Location = new Point(177, 337);
        btnSua.Name = "btnSua";
        btnSua.Size = new Size(150, 46);
        btnSua.TabIndex = 13;
        btnSua.Text = "Sửa";
        btnSua.UseVisualStyleBackColor = false;
        btnSua.Click += btnSua_Click;
        // 
        // btnThem
        // 
        btnThem.BackColor = SystemColors.ActiveBorder;
        btnThem.Location = new Point(21, 337);
        btnThem.Name = "btnThem";
        btnThem.Size = new Size(150, 46);
        btnThem.TabIndex = 12;
        btnThem.Text = "Thêm";
        btnThem.UseVisualStyleBackColor = false;
        btnThem.Click += btnThem_Click;
        // 
        // cboTrangThai
        // 
        cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
        cboTrangThai.FormattingEnabled = true;
        cboTrangThai.Location = new Point(624, 43);
        cboTrangThai.Name = "cboTrangThai";
        cboTrangThai.Size = new Size(242, 40);
        cboTrangThai.TabIndex = 11;
        // 
        // lblTrangThai
        // 
        lblTrangThai.AutoSize = true;
        lblTrangThai.Location = new Point(493, 46);
        lblTrangThai.Name = "lblTrangThai";
        lblTrangThai.Size = new Size(125, 32);
        lblTrangThai.TabIndex = 10;
        lblTrangThai.Text = "Trạng thái:";
        // 
        // nudTrongLuong
        // 
        nudTrongLuong.DecimalPlaces = 2;
        nudTrongLuong.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
        nudTrongLuong.Location = new Point(227, 252);
        nudTrongLuong.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
        nudTrongLuong.Name = "nudTrongLuong";
        nudTrongLuong.Size = new Size(240, 39);
        nudTrongLuong.TabIndex = 9;
        // 
        // lblTrongLuong
        // 
        lblTrongLuong.AutoSize = true;
        lblTrongLuong.Location = new Point(16, 252);
        lblTrongLuong.Name = "lblTrongLuong";
        lblTrongLuong.Size = new Size(196, 32);
        lblTrongLuong.TabIndex = 8;
        lblTrongLuong.Text = "Trọng lượng (kg):";
        // 
        // txtDiaChiGiao
        // 
        txtDiaChiGiao.Location = new Point(228, 157);
        txtDiaChiGiao.Multiline = true;
        txtDiaChiGiao.Name = "txtDiaChiGiao";
        txtDiaChiGiao.Size = new Size(242, 78);
        txtDiaChiGiao.TabIndex = 7;
        // 
        // lblDiaChiGiao
        // 
        lblDiaChiGiao.AutoSize = true;
        lblDiaChiGiao.Location = new Point(16, 160);
        lblDiaChiGiao.Name = "lblDiaChiGiao";
        lblDiaChiGiao.Size = new Size(206, 32);
        lblDiaChiGiao.TabIndex = 6;
        lblDiaChiGiao.Text = "Địa chỉ giao hàng:";
        // 
        // txtSDT
        // 
        txtSDT.Location = new Point(624, 90);
        txtSDT.MaxLength = 11;
        txtSDT.Name = "txtSDT";
        txtSDT.Size = new Size(242, 39);
        txtSDT.TabIndex = 5;
        // 
        // lblSDT
        // 
        lblSDT.AutoSize = true;
        lblSDT.Location = new Point(499, 97);
        lblSDT.Name = "lblSDT";
        lblSDT.Size = new Size(62, 32);
        lblSDT.TabIndex = 4;
        lblSDT.Text = "SĐT:";
        // 
        // txtNguoiNhan
        // 
        txtNguoiNhan.Location = new Point(227, 90);
        txtNguoiNhan.Name = "txtNguoiNhan";
        txtNguoiNhan.Size = new Size(242, 39);
        txtNguoiNhan.TabIndex = 3;
        // 
        // lblNguoiNhan
        // 
        lblNguoiNhan.AutoSize = true;
        lblNguoiNhan.Location = new Point(16, 97);
        lblNguoiNhan.Name = "lblNguoiNhan";
        lblNguoiNhan.Size = new Size(146, 32);
        lblNguoiNhan.TabIndex = 2;
        lblNguoiNhan.Text = "Người nhận:";
        // 
        // cboKhachHang
        // 
        cboKhachHang.DropDownStyle = ComboBoxStyle.DropDownList;
        cboKhachHang.FormattingEnabled = true;
        cboKhachHang.Location = new Point(227, 43);
        cboKhachHang.Name = "cboKhachHang";
        cboKhachHang.Size = new Size(242, 40);
        cboKhachHang.TabIndex = 1;
        // 
        // lblKhachHang
        // 
        lblKhachHang.AutoSize = true;
        lblKhachHang.Location = new Point(16, 43);
        lblKhachHang.Name = "lblKhachHang";
        lblKhachHang.Size = new Size(145, 32);
        lblKhachHang.TabIndex = 0;
        lblKhachHang.Text = "Khách hàng:";
        // 
        // dgvDonHang
        // 
        dgvDonHang.AllowUserToAddRows = false;
        dgvDonHang.AllowUserToDeleteRows = false;
        dgvDonHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvDonHang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvDonHang.Dock = DockStyle.Bottom;
        dgvDonHang.Location = new Point(0, 935);
        dgvDonHang.MultiSelect = false;
        dgvDonHang.Name = "dgvDonHang";
        dgvDonHang.ReadOnly = true;
        dgvDonHang.RowHeadersVisible = false;
        dgvDonHang.RowHeadersWidth = 82;
        dgvDonHang.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvDonHang.Size = new Size(1809, 300);
        dgvDonHang.TabIndex = 2;
        dgvDonHang.CellClick += dgvDonHang_CellClick;
        // 
        // FrmOrder
        // 
        AutoScaleDimensions = new SizeF(13F, 32F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1809, 1235);
        Controls.Add(dgvDonHang);
        Controls.Add(grpThongTin);
        Controls.Add(lblTitle);
        Margin = new Padding(6);
        Name = "FrmOrder";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Quản lý đơn hàng";
        grpThongTin.ResumeLayout(false);
        grpThongTin.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)nudTrongLuong).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvDonHang).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
    private Label lblTitle;
    private GroupBox grpThongTin;
    private ComboBox cboKhachHang;
    private Label lblKhachHang;
    private Label lblSDT;
    private TextBox txtNguoiNhan;
    private Label lblNguoiNhan;
    private Label lblDiaChiGiao;
    private TextBox txtSDT;
    private Label lblTrongLuong;
    private TextBox txtDiaChiGiao;
    private ComboBox cboTrangThai;
    private Label lblTrangThai;
    private NumericUpDown nudTrongLuong;
    private Button btnLamMoi;
    private Button btnTimKiem;
    private Button btnXoa;
    private Button btnSua;
    private Button btnThem;
    private TextBox txtTimKiem;
    private DataGridView dgvDonHang;
}
