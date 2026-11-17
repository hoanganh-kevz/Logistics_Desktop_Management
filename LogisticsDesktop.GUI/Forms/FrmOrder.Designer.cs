#nullable enable

namespace LogisticsDesktop.GUI.Forms;

partial class FrmOrder
{
    private System.ComponentModel.IContainer? components = null;
    private Label lblTitle = null!;
    private GroupBox grpThongTin = null!;
    private ComboBox cboKhachHang = null!;
    private Label lblKhachHang = null!;
    private Label lblSDT = null!;
    private TextBox txtNguoiNhan = null!;
    private Label lblNguoiNhan = null!;
    private Label lblDiaChiGiao = null!;
    private TextBox txtSDT = null!;
    private Label lblTrongLuong = null!;
    private TextBox txtDiaChiGiao = null!;
    private ComboBox cboTrangThai = null!;
    private Label lblTrangThai = null!;
    private NumericUpDown nudTrongLuong = null!;
    private Button btnLamMoi = null!;
    private Button btnTimKiem = null!;
    private Button btnXoa = null!;
    private Button btnSua = null!;
    private Button btnThem = null!;
    private TextBox txtTimKiem = null!;
    private DataGridView dgvDonHang = null!;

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
        nudPhiVanChuyen = new NumericUpDown();
        lblPhiVanChuyen = new Label();
        lblMaVanDon = new Label();
        txtMaVanDon = new TextBox();
        label1 = new Label();
        lblKhachHang = new Label();
        cboKhachHang = new ComboBox();
        lblNguoiNhan = new Label();
        txtNguoiNhan = new TextBox();
        lblSDT = new Label();
        txtSDT = new TextBox();
        lblTrangThai = new Label();
        cboTrangThai = new ComboBox();
        lblDiaChiGiao = new Label();
        txtDiaChiGiao = new TextBox();
        lblTrongLuong = new Label();
        nudTrongLuong = new NumericUpDown();
        btnThem = new Button();
        btnSua = new Button();
        btnXoa = new Button();
        txtTimKiem = new TextBox();
        btnTimKiem = new Button();
        btnLamMoi = new Button();
        dgvDonHang = new DataGridView();
        colMaVanDon = new DataGridViewTextBoxColumn();
        colKhachHang = new DataGridViewTextBoxColumn();
        colNguoiNhan = new DataGridViewTextBoxColumn();
        colSDT = new DataGridViewTextBoxColumn();
        colDiaChi = new DataGridViewTextBoxColumn();
        colKhoiLuong = new DataGridViewTextBoxColumn();
        colPhiVanChuyen = new DataGridViewTextBoxColumn();
        colTrangThai = new DataGridViewTextBoxColumn();
        grpThongTin.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)nudPhiVanChuyen).BeginInit();
        ((System.ComponentModel.ISupportInitialize)nudTrongLuong).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvDonHang).BeginInit();
        SuspendLayout();
        // 
        // lblTitle
        // 
        lblTitle.BackColor = Color.FromArgb(31, 58, 95);
        lblTitle.Dock = DockStyle.Top;
        lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblTitle.ForeColor = Color.White;
        lblTitle.Location = new Point(0, 0);
        lblTitle.Margin = new Padding(6, 0, 6, 0);
        lblTitle.Name = "lblTitle";
        lblTitle.Padding = new Padding(37, 0, 0, 0);
        lblTitle.Size = new Size(2080, 124);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "QUẢN LÝ ĐƠN HÀNG";
        lblTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // grpThongTin
        // 
        grpThongTin.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        grpThongTin.Controls.Add(nudPhiVanChuyen);
        grpThongTin.Controls.Add(lblPhiVanChuyen);
        grpThongTin.Controls.Add(lblMaVanDon);
        grpThongTin.Controls.Add(txtMaVanDon);
        grpThongTin.Controls.Add(label1);
        grpThongTin.Controls.Add(lblKhachHang);
        grpThongTin.Controls.Add(cboKhachHang);
        grpThongTin.Controls.Add(lblNguoiNhan);
        grpThongTin.Controls.Add(txtNguoiNhan);
        grpThongTin.Controls.Add(lblSDT);
        grpThongTin.Controls.Add(txtSDT);
        grpThongTin.Controls.Add(lblTrangThai);
        grpThongTin.Controls.Add(cboTrangThai);
        grpThongTin.Controls.Add(lblDiaChiGiao);
        grpThongTin.Controls.Add(txtDiaChiGiao);
        grpThongTin.Controls.Add(lblTrongLuong);
        grpThongTin.Controls.Add(nudTrongLuong);
        grpThongTin.Controls.Add(btnThem);
        grpThongTin.Controls.Add(btnSua);
        grpThongTin.Controls.Add(btnXoa);
        grpThongTin.Controls.Add(txtTimKiem);
        grpThongTin.Controls.Add(btnTimKiem);
        grpThongTin.Controls.Add(btnLamMoi);
        grpThongTin.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        grpThongTin.Location = new Point(37, 154);
        grpThongTin.Margin = new Padding(6);
        grpThongTin.Name = "grpThongTin";
        grpThongTin.Padding = new Padding(6);
        grpThongTin.Size = new Size(2006, 720);
        grpThongTin.TabIndex = 1;
        grpThongTin.TabStop = false;
        grpThongTin.Text = "Thông tin đơn hàng";
        // 
        // nudPhiVanChuyen
        // 
        nudPhiVanChuyen.Location = new Point(288, 656);
        nudPhiVanChuyen.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
        nudPhiVanChuyen.Name = "nudPhiVanChuyen";
        nudPhiVanChuyen.Size = new Size(240, 39);
        nudPhiVanChuyen.TabIndex = 22;
        nudPhiVanChuyen.ThousandsSeparator = true;
        // 
        // lblPhiVanChuyen
        // 
        lblPhiVanChuyen.AutoSize = true;
        lblPhiVanChuyen.Font = new Font("Segoe UI", 9F);
        lblPhiVanChuyen.Location = new Point(37, 658);
        lblPhiVanChuyen.Margin = new Padding(6, 0, 6, 0);
        lblPhiVanChuyen.Name = "lblPhiVanChuyen";
        lblPhiVanChuyen.Size = new Size(253, 32);
        lblPhiVanChuyen.TabIndex = 20;
        lblPhiVanChuyen.Text = "Phí vận chuyển (VNĐ):";
        // 
        // lblMaVanDon
        // 
        lblMaVanDon.AutoSize = true;
        lblMaVanDon.Font = new Font("Segoe UI", 9F);
        lblMaVanDon.Location = new Point(43, 573);
        lblMaVanDon.Margin = new Padding(6, 0, 6, 0);
        lblMaVanDon.Name = "lblMaVanDon";
        lblMaVanDon.Size = new Size(147, 32);
        lblMaVanDon.TabIndex = 19;
        lblMaVanDon.Text = "Mã vận đơn:";
        lblMaVanDon.Click += label2_Click;
        // 
        // txtMaVanDon
        // 
        txtMaVanDon.BackColor = SystemColors.HighlightText;
        txtMaVanDon.Location = new Point(288, 573);
        txtMaVanDon.Name = "txtMaVanDon";
        txtMaVanDon.ReadOnly = true;
        txtMaVanDon.Size = new Size(200, 39);
        txtMaVanDon.TabIndex = 19;
        txtMaVanDon.TabStop = false;
        // 
        // label1
        // 
        label1.AutoSize = true;
        label1.Location = new Point(43, 127);
        label1.Name = "label1";
        label1.Size = new Size(0, 32);
        label1.TabIndex = 18;
        // 
        // lblKhachHang
        // 
        lblKhachHang.AutoSize = true;
        lblKhachHang.Font = new Font("Segoe UI", 9F);
        lblKhachHang.Location = new Point(37, 83);
        lblKhachHang.Margin = new Padding(6, 0, 6, 0);
        lblKhachHang.Name = "lblKhachHang";
        lblKhachHang.Size = new Size(145, 32);
        lblKhachHang.TabIndex = 0;
        lblKhachHang.Text = "Khách hàng:";
        // 
        // cboKhachHang
        // 
        cboKhachHang.DropDownStyle = ComboBoxStyle.DropDownList;
        cboKhachHang.FormattingEnabled = true;
        cboKhachHang.Location = new Point(288, 73);
        cboKhachHang.Margin = new Padding(6);
        cboKhachHang.Name = "cboKhachHang";
        cboKhachHang.Size = new Size(628, 40);
        cboKhachHang.TabIndex = 1;
        // 
        // lblNguoiNhan
        // 
        lblNguoiNhan.AutoSize = true;
        lblNguoiNhan.Font = new Font("Segoe UI", 9F);
        lblNguoiNhan.Location = new Point(984, 83);
        lblNguoiNhan.Margin = new Padding(6, 0, 6, 0);
        lblNguoiNhan.Name = "lblNguoiNhan";
        lblNguoiNhan.Size = new Size(146, 32);
        lblNguoiNhan.TabIndex = 2;
        lblNguoiNhan.Text = "Người nhận:";
        // 
        // txtNguoiNhan
        // 
        txtNguoiNhan.Location = new Point(1207, 73);
        txtNguoiNhan.Margin = new Padding(6);
        txtNguoiNhan.MaxLength = 100;
        txtNguoiNhan.Name = "txtNguoiNhan";
        txtNguoiNhan.Size = new Size(721, 39);
        txtNguoiNhan.TabIndex = 3;
        // 
        // lblSDT
        // 
        lblSDT.AutoSize = true;
        lblSDT.Font = new Font("Segoe UI", 9F);
        lblSDT.Location = new Point(37, 179);
        lblSDT.Margin = new Padding(6, 0, 6, 0);
        lblSDT.Name = "lblSDT";
        lblSDT.Size = new Size(62, 32);
        lblSDT.TabIndex = 4;
        lblSDT.Text = "SĐT:";
        // 
        // txtSDT
        // 
        txtSDT.Location = new Point(288, 169);
        txtSDT.Margin = new Padding(6);
        txtSDT.MaxLength = 20;
        txtSDT.Name = "txtSDT";
        txtSDT.Size = new Size(628, 39);
        txtSDT.TabIndex = 5;
        // 
        // lblTrangThai
        // 
        lblTrangThai.AutoSize = true;
        lblTrangThai.Font = new Font("Segoe UI", 9F);
        lblTrangThai.Location = new Point(984, 179);
        lblTrangThai.Margin = new Padding(6, 0, 6, 0);
        lblTrangThai.Name = "lblTrangThai";
        lblTrangThai.Size = new Size(125, 32);
        lblTrangThai.TabIndex = 6;
        lblTrangThai.Text = "Trạng thái:";
        // 
        // cboTrangThai
        // 
        cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
        cboTrangThai.FormattingEnabled = true;
        cboTrangThai.Location = new Point(1207, 169);
        cboTrangThai.Margin = new Padding(6);
        cboTrangThai.Name = "cboTrangThai";
        cboTrangThai.Size = new Size(721, 40);
        cboTrangThai.TabIndex = 7;
        // 
        // lblDiaChiGiao
        // 
        lblDiaChiGiao.AutoSize = true;
        lblDiaChiGiao.Font = new Font("Segoe UI", 9F);
        lblDiaChiGiao.Location = new Point(37, 267);
        lblDiaChiGiao.Margin = new Padding(6, 0, 6, 0);
        lblDiaChiGiao.Name = "lblDiaChiGiao";
        lblDiaChiGiao.Size = new Size(206, 32);
        lblDiaChiGiao.TabIndex = 8;
        lblDiaChiGiao.Text = "Địa chỉ giao hàng:";
        // 
        // txtDiaChiGiao
        // 
        txtDiaChiGiao.Location = new Point(288, 256);
        txtDiaChiGiao.Margin = new Padding(6);
        txtDiaChiGiao.MaxLength = 255;
        txtDiaChiGiao.Multiline = true;
        txtDiaChiGiao.Name = "txtDiaChiGiao";
        txtDiaChiGiao.ScrollBars = ScrollBars.Vertical;
        txtDiaChiGiao.Size = new Size(1640, 145);
        txtDiaChiGiao.TabIndex = 9;
        // 
        // lblTrongLuong
        // 
        lblTrongLuong.AutoSize = true;
        lblTrongLuong.Font = new Font("Segoe UI", 9F);
        lblTrongLuong.Location = new Point(37, 489);
        lblTrongLuong.Margin = new Padding(6, 0, 6, 0);
        lblTrongLuong.Name = "lblTrongLuong";
        lblTrongLuong.Size = new Size(196, 32);
        lblTrongLuong.TabIndex = 10;
        lblTrongLuong.Text = "Trọng lượng (kg):";
        // 
        // nudTrongLuong
        // 
        nudTrongLuong.DecimalPlaces = 3;
        nudTrongLuong.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
        nudTrongLuong.Location = new Point(288, 478);
        nudTrongLuong.Margin = new Padding(6);
        nudTrongLuong.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
        nudTrongLuong.Name = "nudTrongLuong";
        nudTrongLuong.Size = new Size(316, 39);
        nudTrongLuong.TabIndex = 11;
        // 
        // btnThem
        // 
        btnThem.BackColor = Color.FromArgb(31, 120, 80);
        btnThem.FlatStyle = FlatStyle.Flat;
        btnThem.Font = new Font("Segoe UI", 9F);
        btnThem.ForeColor = Color.White;
        btnThem.Location = new Point(659, 465);
        btnThem.Margin = new Padding(6);
        btnThem.Name = "btnThem";
        btnThem.Size = new Size(149, 73);
        btnThem.TabIndex = 12;
        btnThem.Text = "Thêm";
        btnThem.UseVisualStyleBackColor = false;
        btnThem.Click += btnThem_Click;
        // 
        // btnSua
        // 
        btnSua.BackColor = Color.FromArgb(218, 151, 45);
        btnSua.FlatStyle = FlatStyle.Flat;
        btnSua.Font = new Font("Segoe UI", 9F);
        btnSua.ForeColor = Color.White;
        btnSua.Location = new Point(823, 465);
        btnSua.Margin = new Padding(6);
        btnSua.Name = "btnSua";
        btnSua.Size = new Size(149, 73);
        btnSua.TabIndex = 13;
        btnSua.Text = "Sửa";
        btnSua.UseVisualStyleBackColor = false;
        btnSua.Click += btnSua_Click;
        // 
        // btnXoa
        // 
        btnXoa.BackColor = Color.FromArgb(185, 55, 55);
        btnXoa.FlatStyle = FlatStyle.Flat;
        btnXoa.Font = new Font("Segoe UI", 9F);
        btnXoa.ForeColor = Color.White;
        btnXoa.Location = new Point(986, 465);
        btnXoa.Margin = new Padding(6);
        btnXoa.Name = "btnXoa";
        btnXoa.Size = new Size(149, 73);
        btnXoa.TabIndex = 14;
        btnXoa.Text = "Xóa";
        btnXoa.UseVisualStyleBackColor = false;
        btnXoa.Click += btnXoa_Click;
        // 
        // txtTimKiem
        // 
        txtTimKiem.Font = new Font("Segoe UI", 9F);
        txtTimKiem.Location = new Point(1170, 476);
        txtTimKiem.Margin = new Padding(6);
        txtTimKiem.MaxLength = 100;
        txtTimKiem.Name = "txtTimKiem";
        txtTimKiem.PlaceholderText = "Mã đơn, khách hàng, người nhận...";
        txtTimKiem.Size = new Size(442, 39);
        txtTimKiem.TabIndex = 15;
        // 
        // btnTimKiem
        // 
        btnTimKiem.Font = new Font("Segoe UI", 9F);
        btnTimKiem.Location = new Point(1631, 465);
        btnTimKiem.Margin = new Padding(6);
        btnTimKiem.Name = "btnTimKiem";
        btnTimKiem.Size = new Size(145, 73);
        btnTimKiem.TabIndex = 16;
        btnTimKiem.Text = "Tìm";
        btnTimKiem.UseVisualStyleBackColor = true;
        btnTimKiem.Click += btnTimKiem_Click;
        // 
        // btnLamMoi
        // 
        btnLamMoi.Font = new Font("Segoe UI", 9F);
        btnLamMoi.Location = new Point(1790, 465);
        btnLamMoi.Margin = new Padding(6);
        btnLamMoi.Name = "btnLamMoi";
        btnLamMoi.Size = new Size(141, 73);
        btnLamMoi.TabIndex = 17;
        btnLamMoi.Text = "Làm mới";
        btnLamMoi.UseVisualStyleBackColor = true;
        btnLamMoi.Click += btnLamMoi_Click;
        // 
        // dgvDonHang
        // 
        dgvDonHang.AllowUserToAddRows = false;
        dgvDonHang.AllowUserToDeleteRows = false;
        dgvDonHang.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvDonHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvDonHang.BackgroundColor = Color.White;
        dgvDonHang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvDonHang.Columns.AddRange(new DataGridViewColumn[] { colMaVanDon, colKhachHang, colNguoiNhan, colSDT, colDiaChi, colKhoiLuong, colPhiVanChuyen, colTrangThai });
        dgvDonHang.Location = new Point(37, 900);
        dgvDonHang.Margin = new Padding(6);
        dgvDonHang.MultiSelect = false;
        dgvDonHang.Name = "dgvDonHang";
        dgvDonHang.ReadOnly = true;
        dgvDonHang.RowHeadersVisible = false;
        dgvDonHang.RowHeadersWidth = 82;
        dgvDonHang.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvDonHang.Size = new Size(2006, 728);
        dgvDonHang.TabIndex = 2;
        dgvDonHang.CellClick += dgvDonHang_CellClick;
        // 
        // colMaVanDon
        // 
        colMaVanDon.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colMaVanDon.DataPropertyName = "OrderCode";
        colMaVanDon.HeaderText = "Mã Vận Đơn";
        colMaVanDon.MinimumWidth = 10;
        colMaVanDon.Name = "colMaVanDon";
        colMaVanDon.ReadOnly = true;
        // 
        // colKhachHang
        // 
        colKhachHang.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colKhachHang.DataPropertyName = "CustomerName";
        colKhachHang.HeaderText = "Khách hàng";
        colKhachHang.MinimumWidth = 10;
        colKhachHang.Name = "colKhachHang";
        colKhachHang.ReadOnly = true;
        // 
        // colNguoiNhan
        // 
        colNguoiNhan.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colNguoiNhan.DataPropertyName = "RecipientName";
        colNguoiNhan.HeaderText = "Người nhận";
        colNguoiNhan.MinimumWidth = 10;
        colNguoiNhan.Name = "colNguoiNhan";
        colNguoiNhan.ReadOnly = true;
        // 
        // colSDT
        // 
        colSDT.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colSDT.DataPropertyName = "RecipientPhone";
        colSDT.HeaderText = "SĐT";
        colSDT.MinimumWidth = 10;
        colSDT.Name = "colSDT";
        colSDT.ReadOnly = true;
        // 
        // colDiaChi
        // 
        colDiaChi.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colDiaChi.DataPropertyName = "DeliveryAddress";
        colDiaChi.HeaderText = "Địa chỉ ";
        colDiaChi.MinimumWidth = 10;
        colDiaChi.Name = "colDiaChi";
        colDiaChi.ReadOnly = true;
        // 
        // colKhoiLuong
        // 
        colKhoiLuong.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colKhoiLuong.DataPropertyName = "WeightKg";
        colKhoiLuong.HeaderText = "Khối lượng (kg)";
        colKhoiLuong.MinimumWidth = 10;
        colKhoiLuong.Name = "colKhoiLuong";
        colKhoiLuong.ReadOnly = true;
        // 
        // colPhiVanChuyen
        // 
        colPhiVanChuyen.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colPhiVanChuyen.DataPropertyName = "ShippingFee";
        colPhiVanChuyen.HeaderText = "Phí vận chuyển";
        colPhiVanChuyen.MinimumWidth = 10;
        colPhiVanChuyen.Name = "colPhiVanChuyen";
        colPhiVanChuyen.ReadOnly = true;
        // 
        // colTrangThai
        // 
        colTrangThai.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colTrangThai.DataPropertyName = "Status";
        colTrangThai.HeaderText = "Trạng thái";
        colTrangThai.MinimumWidth = 10;
        colTrangThai.Name = "colTrangThai";
        colTrangThai.ReadOnly = true;
        // 
        // FrmOrder
        // 
        AutoScaleDimensions = new SizeF(13F, 32F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(2080, 1643);
        Controls.Add(dgvDonHang);
        Controls.Add(grpThongTin);
        Controls.Add(lblTitle);
        Margin = new Padding(6);
        MinimumSize = new Size(1835, 1413);
        Name = "FrmOrder";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Quản lý đơn hàng";
        grpThongTin.ResumeLayout(false);
        grpThongTin.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)nudPhiVanChuyen).EndInit();
        ((System.ComponentModel.ISupportInitialize)nudTrongLuong).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvDonHang).EndInit();
        ResumeLayout(false);
    }

    private Label lblMaVanDon = null!;
    private Label label1 = null!;
    private Label lblPhiVanChuyen = null!;
    private TextBox txtMaVanDon = null!;
    private NumericUpDown nudPhiVanChuyen = null!;
    private DataGridViewTextBoxColumn colMaVanDon = null!;
    private DataGridViewTextBoxColumn colKhachHang = null!;
    private DataGridViewTextBoxColumn colNguoiNhan = null!;
    private DataGridViewTextBoxColumn colSDT = null!;
    private DataGridViewTextBoxColumn colDiaChi = null!;
    private DataGridViewTextBoxColumn colKhoiLuong = null!;
    private DataGridViewTextBoxColumn colPhiVanChuyen = null!;
    private DataGridViewTextBoxColumn colTrangThai = null!;
}
