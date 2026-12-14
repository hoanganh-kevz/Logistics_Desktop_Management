#nullable enable

namespace LogisticsDesktop.GUI.Forms;

partial class FrmOrder
{
    private System.ComponentModel.IContainer? components = null;
    private Label lblTitle = null!;
    private GroupBox grpThongTin = null!;
    private ComboBox cboKhachHang = null!;
    private ComboBox cboTaiXe = null!;
    private ComboBox cboServiceType = null!;
    private Label lblKhachHang = null!;
    private Label lblTaiXe = null!;
    private Label lblServiceType = null!;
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
    private Button btnXemLichSu = null!;
    private Button btnThanhToanMomo = null!;
    private Button btnManagePackages = null!;
    private Button btnCalculateFee = null!;
    private Label lblGhiChuTrangThai = null!;
    private TextBox txtGhiChuTrangThai = null!;
    private TextBox txtTimKiem = null!;
    private DataGridView dgvDonHang = null!;
    private Panel pnlOrderPaging = null!;
    private Button btnPreviousOrderPage = null!;
    private Label lblOrderPageInfo = null!;
    private Button btnNextOrderPage = null!;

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
        lblKhachHang = new Label();
        cboKhachHang = new ComboBox();
        lblNguoiNhan = new Label();
        txtNguoiNhan = new TextBox();
        lblTaiXe = new Label();
        cboTaiXe = new ComboBox();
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
        btnXemLichSu = new Button();
        btnThanhToanMomo = new Button();
        btnManagePackages = new Button();
        btnCalculateFee = new Button();
        lblServiceType = new Label();
        cboServiceType = new ComboBox();
        lblGhiChuTrangThai = new Label();
        txtGhiChuTrangThai = new TextBox();
        dgvDonHang = new DataGridView();
        pnlOrderPaging = new Panel();
        btnPreviousOrderPage = new Button();
        lblOrderPageInfo = new Label();
        btnNextOrderPage = new Button();
        colMaVanDon = new DataGridViewTextBoxColumn();
        colKhachHang = new DataGridViewTextBoxColumn();
        colNguoiNhan = new DataGridViewTextBoxColumn();
        colSDT = new DataGridViewTextBoxColumn();
        colDiaChi = new DataGridViewTextBoxColumn();
        colKhoiLuong = new DataGridViewTextBoxColumn();
        colPhiVanChuyen = new DataGridViewTextBoxColumn();
        colServiceType = new DataGridViewTextBoxColumn();
        colTrangThai = new DataGridViewTextBoxColumn();
        colTrangThaiThanhToan = new DataGridViewTextBoxColumn();
        colTaiXe = new DataGridViewTextBoxColumn();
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
        lblTitle.Size = new Size(1120, 60);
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
        grpThongTin.Controls.Add(lblKhachHang);
        grpThongTin.Controls.Add(cboKhachHang);
        grpThongTin.Controls.Add(lblTaiXe);
        grpThongTin.Controls.Add(cboTaiXe);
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
        grpThongTin.Controls.Add(btnXemLichSu);
        grpThongTin.Controls.Add(lblGhiChuTrangThai);
        grpThongTin.Controls.Add(txtGhiChuTrangThai);
        grpThongTin.Controls.Add(btnThanhToanMomo);
        grpThongTin.Controls.Add(btnManagePackages);
        grpThongTin.Controls.Add(btnCalculateFee);
        grpThongTin.Controls.Add(lblServiceType);
        grpThongTin.Controls.Add(cboServiceType);
        grpThongTin.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        grpThongTin.Location = new Point(20, 80);
        grpThongTin.Margin = new Padding(6);
        grpThongTin.Name = "grpThongTin";
        grpThongTin.Padding = new Padding(6);
        grpThongTin.Size = new Size(1080, 400);
        grpThongTin.TabIndex = 1;
        grpThongTin.TabStop = false;
        grpThongTin.Text = "Thông tin đơn hàng";
        // 
        // nudPhiVanChuyen
        // 
        nudPhiVanChuyen.Location = new Point(470, 192);
        nudPhiVanChuyen.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
        nudPhiVanChuyen.Name = "nudPhiVanChuyen";
        nudPhiVanChuyen.Size = new Size(150, 28);
        nudPhiVanChuyen.TabIndex = 22;
        nudPhiVanChuyen.ThousandsSeparator = true;
        // 
        // lblPhiVanChuyen
        // 
        lblPhiVanChuyen.AutoSize = true;
        lblPhiVanChuyen.Font = new Font("Segoe UI", 9F);
        lblPhiVanChuyen.Location = new Point(310, 198);
        lblPhiVanChuyen.Margin = new Padding(6, 0, 6, 0);
        lblPhiVanChuyen.Name = "lblPhiVanChuyen";
        lblPhiVanChuyen.Size = new Size(150, 24);
        lblPhiVanChuyen.TabIndex = 20;
        lblPhiVanChuyen.Text = "Phí vận chuyển (VNĐ):";
        // 
        // lblMaVanDon
        // 
        lblMaVanDon.AutoSize = true;
        lblMaVanDon.Font = new Font("Segoe UI", 9F);
        lblMaVanDon.Location = new Point(650, 198);
        lblMaVanDon.Margin = new Padding(6, 0, 6, 0);
        lblMaVanDon.Name = "lblMaVanDon";
        lblMaVanDon.Size = new Size(160, 24);
        lblMaVanDon.TabIndex = 19;
        lblMaVanDon.Text = "Mã vận đơn (tự tạo):";
        // 
        // txtMaVanDon
        // 
        txtMaVanDon.BackColor = SystemColors.HighlightText;
        txtMaVanDon.Location = new System.Drawing.Point(777, 195);
        txtMaVanDon.Name = "txtMaVanDon";
        txtMaVanDon.ReadOnly = true;
        txtMaVanDon.Size = new System.Drawing.Size(282, 23);
        txtMaVanDon.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtMaVanDon.TabIndex = 19;
        txtMaVanDon.TabStop = false;
        txtMaVanDon.PlaceholderText = "Tự tạo khi thêm đơn hàng";
        // 
        // 
        // lblKhachHang
        // 
        lblKhachHang.AutoSize = true;
        lblKhachHang.Font = new Font("Segoe UI", 9F);
        lblKhachHang.Location = new Point(24, 43);
        lblKhachHang.Margin = new Padding(6, 0, 6, 0);
        lblKhachHang.Name = "lblKhachHang";
        lblKhachHang.Size = new Size(110, 24);
        lblKhachHang.TabIndex = 0;
        lblKhachHang.Text = "Khách hàng:";
        // 
        // cboKhachHang
        // 
        cboKhachHang.DropDownStyle = ComboBoxStyle.DropDownList;
        cboKhachHang.FormattingEnabled = true;
        cboKhachHang.Location = new Point(140, 37);
        cboKhachHang.Margin = new Padding(6);
        cboKhachHang.Name = "cboKhachHang";
        cboKhachHang.Size = new Size(360, 28);
        cboKhachHang.TabIndex = 1;
        //
        // lblTaiXe
        //
        lblTaiXe.AutoSize = true;
        lblTaiXe.Font = new Font("Segoe UI", 9F);
        lblTaiXe.Location = new Point(540, 243);
        lblTaiXe.Name = "lblTaiXe";
        lblTaiXe.Size = new Size(58, 20);
        lblTaiXe.TabIndex = 22;
        lblTaiXe.Text = "Tài xế:";
        //
        // cboTaiXe
        //
        cboTaiXe.DropDownStyle = ComboBoxStyle.DropDownList;
        cboTaiXe.FormattingEnabled = true;
        cboTaiXe.Location = new Point(650, 239);
        cboTaiXe.Name = "cboTaiXe";
        cboTaiXe.Size = new Size(409, 28);
        cboTaiXe.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        //
        // lblServiceType
        //
        lblServiceType.AutoSize = true;
        lblServiceType.Font = new Font("Segoe UI", 9F);
        lblServiceType.Location = new Point(24, 243);
        lblServiceType.Name = "lblServiceType";
        lblServiceType.Size = new Size(86, 20);
        lblServiceType.TabIndex = 24;
        lblServiceType.Text = "Dịch vụ:";
        //
        // cboServiceType
        //
        cboServiceType.DropDownStyle = ComboBoxStyle.DropDownList;
        cboServiceType.FormattingEnabled = true;
        cboServiceType.Location = new Point(140, 238);
        cboServiceType.Name = "cboServiceType";
        cboServiceType.Size = new Size(180, 28);
        cboServiceType.TabIndex = 25;
        //
        // btnCalculateFee
        //
        btnCalculateFee.Location = new Point(340, 234);
        btnCalculateFee.Name = "btnCalculateFee";
        btnCalculateFee.Size = new Size(150, 36);
        btnCalculateFee.TabIndex = 26;
        btnCalculateFee.Text = "Tính phí";
        btnCalculateFee.UseVisualStyleBackColor = true;
        btnCalculateFee.Click += btnCalculateFee_Click;
        cboTaiXe.TabIndex = 23;
        // 
        // lblNguoiNhan
        // 
        lblNguoiNhan.AutoSize = true;
        lblNguoiNhan.Font = new Font("Segoe UI", 9F);
        lblNguoiNhan.Location = new Point(540, 43);
        lblNguoiNhan.Margin = new Padding(6, 0, 6, 0);
        lblNguoiNhan.Name = "lblNguoiNhan";
        lblNguoiNhan.Size = new Size(100, 24);
        lblNguoiNhan.TabIndex = 2;
        lblNguoiNhan.Text = "Người nhận:";
        // 
        // txtNguoiNhan
        // 
        txtNguoiNhan.Location = new Point(650, 37);
        txtNguoiNhan.Margin = new Padding(6);
        txtNguoiNhan.MaxLength = 100;
        txtNguoiNhan.Name = "txtNguoiNhan";
        txtNguoiNhan.Size = new System.Drawing.Size(409, 23);
        txtNguoiNhan.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtNguoiNhan.TabIndex = 3;
        // 
        // lblSDT
        // 
        lblSDT.AutoSize = true;
        lblSDT.Font = new Font("Segoe UI", 9F);
        lblSDT.Location = new Point(24, 85);
        lblSDT.Margin = new Padding(6, 0, 6, 0);
        lblSDT.Name = "lblSDT";
        lblSDT.Size = new Size(70, 24);
        lblSDT.TabIndex = 4;
        lblSDT.Text = "SĐT:";
        // 
        // txtSDT
        // 
        txtSDT.Location = new Point(140, 79);
        txtSDT.Margin = new Padding(6);
        txtSDT.MaxLength = 20;
        txtSDT.Name = "txtSDT";
        txtSDT.Size = new Size(360, 28);
        txtSDT.TabIndex = 5;
        // 
        // lblTrangThai
        // 
        lblTrangThai.AutoSize = true;
        lblTrangThai.Font = new Font("Segoe UI", 9F);
        lblTrangThai.Location = new Point(540, 85);
        lblTrangThai.Margin = new Padding(6, 0, 6, 0);
        lblTrangThai.Name = "lblTrangThai";
        lblTrangThai.Size = new Size(100, 24);
        lblTrangThai.TabIndex = 6;
        lblTrangThai.Text = "Trạng thái:";
        // 
        // cboTrangThai
        // 
        cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
        cboTrangThai.FormattingEnabled = true;
        cboTrangThai.Location = new Point(650, 79);
        cboTrangThai.Margin = new Padding(6);
        cboTrangThai.Name = "cboTrangThai";
        cboTrangThai.Size = new System.Drawing.Size(409, 23);
        cboTrangThai.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        cboTrangThai.TabIndex = 7;
        // 
        // lblDiaChiGiao
        // 
        lblDiaChiGiao.AutoSize = true;
        lblDiaChiGiao.Font = new Font("Segoe UI", 9F);
        lblDiaChiGiao.Location = new Point(24, 137);
        lblDiaChiGiao.Margin = new Padding(6, 0, 6, 0);
        lblDiaChiGiao.Name = "lblDiaChiGiao";
        lblDiaChiGiao.Size = new Size(110, 24);
        lblDiaChiGiao.TabIndex = 8;
        lblDiaChiGiao.Text = "Địa chỉ giao hàng:";
        // 
        // txtDiaChiGiao
        // 
        txtDiaChiGiao.Location = new Point(140, 128);
        txtDiaChiGiao.Margin = new Padding(6);
        txtDiaChiGiao.MaxLength = 255;
        txtDiaChiGiao.Multiline = true;
        txtDiaChiGiao.Name = "txtDiaChiGiao";
        txtDiaChiGiao.ScrollBars = ScrollBars.Vertical;
        txtDiaChiGiao.Size = new System.Drawing.Size(919, 58);
        txtDiaChiGiao.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtDiaChiGiao.TabIndex = 9;
        // 
        // lblTrongLuong
        // 
        lblTrongLuong.AutoSize = true;
        lblTrongLuong.Font = new Font("Segoe UI", 9F);
        lblTrongLuong.Location = new Point(24, 198);
        lblTrongLuong.Margin = new Padding(6, 0, 6, 0);
        lblTrongLuong.Name = "lblTrongLuong";
        lblTrongLuong.Size = new Size(110, 24);
        lblTrongLuong.TabIndex = 10;
        lblTrongLuong.Text = "Trọng lượng (kg):";
        // 
        // nudTrongLuong
        // 
        nudTrongLuong.DecimalPlaces = 3;
        nudTrongLuong.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
        nudTrongLuong.Location = new Point(140, 192);
        nudTrongLuong.Margin = new Padding(6);
        nudTrongLuong.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
        nudTrongLuong.Name = "nudTrongLuong";
        nudTrongLuong.Size = new Size(150, 28);
        nudTrongLuong.TabIndex = 11;
        // 
        // btnThem
        // 
        btnThem.BackColor = Color.FromArgb(31, 120, 80);
        btnThem.FlatStyle = FlatStyle.Flat;
        btnThem.Font = new Font("Segoe UI", 9F);
        btnThem.ForeColor = Color.White;
        btnThem.Location = new Point(24, 282);
        btnThem.Margin = new Padding(6);
        btnThem.Name = "btnThem";
        btnThem.Size = new Size(94, 36);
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
        btnSua.Location = new Point(128, 282);
        btnSua.Margin = new Padding(6);
        btnSua.Name = "btnSua";
        btnSua.Size = new Size(94, 36);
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
        btnXoa.Location = new Point(232, 282);
        btnXoa.Margin = new Padding(6);
        btnXoa.Name = "btnXoa";
        btnXoa.Size = new Size(94, 36);
        btnXoa.TabIndex = 14;
        btnXoa.Text = "Xóa";
        btnXoa.UseVisualStyleBackColor = false;
        btnXoa.Click += btnXoa_Click;
        // 
        // txtTimKiem
        // 
        txtTimKiem.Font = new Font("Segoe UI", 9F);
        txtTimKiem.Location = new System.Drawing.Point(470, 286);
        txtTimKiem.Margin = new Padding(6);
        txtTimKiem.MaxLength = 100;
        txtTimKiem.Name = "txtTimKiem";
        txtTimKiem.PlaceholderText = "Mã đơn, khách hàng, người nhận...";
        txtTimKiem.Size = new System.Drawing.Size(431, 23);
        txtTimKiem.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtTimKiem.TabIndex = 15;
        // 
        // btnTimKiem
        // 
        btnTimKiem.Font = new Font("Segoe UI", 9F);
        btnTimKiem.Location = new System.Drawing.Point(934, 278);
        btnTimKiem.Margin = new Padding(6);
        btnTimKiem.Name = "btnTimKiem";
        btnTimKiem.Size = new Size(125, 36);
        btnTimKiem.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnTimKiem.TabIndex = 16;
        btnTimKiem.Text = "Tìm";
        btnTimKiem.UseVisualStyleBackColor = true;
        btnTimKiem.Click += btnTimKiem_Click;
        // 
        // btnLamMoi
        // 
        btnLamMoi.Font = new Font("Segoe UI", 9F);
        btnLamMoi.Location = new System.Drawing.Point(340, 282);
        btnLamMoi.Margin = new Padding(6);
        btnLamMoi.Name = "btnLamMoi";
        btnLamMoi.Size = new Size(94, 36);
        btnLamMoi.TabIndex = 17;
        btnLamMoi.Text = "Làm mới";
        btnLamMoi.UseVisualStyleBackColor = true;
        btnLamMoi.Click += btnLamMoi_Click;
        //
        // btnXemLichSu
        //
        btnXemLichSu.Font = new Font("Segoe UI", 9F);
        btnXemLichSu.Location = new Point(24, 358);
        btnXemLichSu.Margin = new Padding(6);
        btnXemLichSu.Name = "btnXemLichSu";
        btnXemLichSu.Size = new System.Drawing.Size(180, 32);
        btnXemLichSu.TabIndex = 18;
        btnXemLichSu.Text = "Lịch sử trạng thái";
        btnXemLichSu.UseVisualStyleBackColor = true;
        btnXemLichSu.Click += btnXemLichSu_Click;
        //
        // lblGhiChuTrangThai
        //
        lblGhiChuTrangThai.AutoSize = true;
        lblGhiChuTrangThai.Font = new Font("Segoe UI", 9F);
        lblGhiChuTrangThai.Location = new System.Drawing.Point(232, 330);
        lblGhiChuTrangThai.Name = "lblGhiChuTrangThai";
        lblGhiChuTrangThai.Size = new Size(148, 15);
        lblGhiChuTrangThai.TabIndex = 19;
        lblGhiChuTrangThai.Text = "Ghi chú khi đổi trạng thái:";
        //
        // txtGhiChuTrangThai
        //
        txtGhiChuTrangThai.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtGhiChuTrangThai.Font = new Font("Segoe UI", 9F);
        txtGhiChuTrangThai.Location = new System.Drawing.Point(470, 324);
        txtGhiChuTrangThai.MaxLength = 500;
        txtGhiChuTrangThai.Name = "txtGhiChuTrangThai";
        txtGhiChuTrangThai.PlaceholderText = "Ghi chú lưu cùng lịch sử khi đổi trạng thái";
        txtGhiChuTrangThai.Size = new System.Drawing.Size(589, 23);
        txtGhiChuTrangThai.TabIndex = 20;
        //
        // btnThanhToanMomo
        //
        btnThanhToanMomo.BackColor = Color.FromArgb(160, 30, 90);
        btnThanhToanMomo.FlatStyle = FlatStyle.Flat;
        btnThanhToanMomo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnThanhToanMomo.ForeColor = Color.White;
        btnThanhToanMomo.Location = new Point(216, 358);
        btnThanhToanMomo.Name = "btnThanhToanMomo";
        btnThanhToanMomo.Size = new Size(180, 32);
        btnThanhToanMomo.TabIndex = 21;
        btnThanhToanMomo.Text = "Thanh toán MoMo";
        btnThanhToanMomo.UseVisualStyleBackColor = false;
        btnThanhToanMomo.Click += btnThanhToanMomo_Click;
        //
        // btnManagePackages
        //
        btnManagePackages.Location = new Point(408, 358);
        btnManagePackages.Name = "btnManagePackages";
        btnManagePackages.Size = new Size(180, 32);
        btnManagePackages.TabIndex = 27;
        btnManagePackages.Text = "Kiện hàng / hàng hóa";
        btnManagePackages.UseVisualStyleBackColor = true;
        btnManagePackages.Click += btnManagePackages_Click;
        //
        // dgvDonHang
        // 
        dgvDonHang.AllowUserToAddRows = false;
        dgvDonHang.AllowUserToDeleteRows = false;
        dgvDonHang.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvDonHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvDonHang.BackgroundColor = Color.White;
        dgvDonHang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvDonHang.Columns.AddRange(new DataGridViewColumn[] { colMaVanDon, colKhachHang, colTaiXe, colNguoiNhan, colSDT, colDiaChi, colKhoiLuong, colServiceType, colPhiVanChuyen, colTrangThai, colTrangThaiThanhToan });
        dgvDonHang.Location = new Point(20, 500);
        dgvDonHang.Margin = new Padding(6);
        dgvDonHang.MultiSelect = false;
        dgvDonHang.Name = "dgvDonHang";
        dgvDonHang.ReadOnly = true;
        dgvDonHang.RowHeadersVisible = false;
        dgvDonHang.RowHeadersWidth = 82;
        dgvDonHang.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvDonHang.Size = new Size(1080, 170);
        dgvDonHang.TabIndex = 2;
        dgvDonHang.CellClick += dgvDonHang_CellClick;
        dgvDonHang.CellFormatting += dgvDonHang_CellFormatting;
        //
        // pnlOrderPaging
        //
        pnlOrderPaging.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        pnlOrderPaging.Controls.Add(btnPreviousOrderPage);
        pnlOrderPaging.Controls.Add(lblOrderPageInfo);
        pnlOrderPaging.Controls.Add(btnNextOrderPage);
        pnlOrderPaging.Location = new Point(20, 680);
        pnlOrderPaging.Name = "pnlOrderPaging";
        pnlOrderPaging.Size = new Size(1080, 30);
        pnlOrderPaging.TabIndex = 3;
        //
        // btnPreviousOrderPage
        //
        btnPreviousOrderPage.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnPreviousOrderPage.Location = new Point(890, 0);
        btnPreviousOrderPage.Name = "btnPreviousOrderPage";
        btnPreviousOrderPage.Size = new Size(80, 28);
        btnPreviousOrderPage.TabIndex = 0;
        btnPreviousOrderPage.Text = "Trước";
        btnPreviousOrderPage.UseVisualStyleBackColor = true;
        btnPreviousOrderPage.Click += btnPreviousOrderPage_Click;
        //
        // lblOrderPageInfo
        //
        lblOrderPageInfo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblOrderPageInfo.Location = new Point(690, 0);
        lblOrderPageInfo.Name = "lblOrderPageInfo";
        lblOrderPageInfo.Size = new Size(190, 28);
        lblOrderPageInfo.TabIndex = 1;
        lblOrderPageInfo.Text = "Trang 1/1 · 0 đơn hàng";
        lblOrderPageInfo.TextAlign = ContentAlignment.MiddleRight;
        //
        // btnNextOrderPage
        //
        btnNextOrderPage.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnNextOrderPage.Location = new Point(980, 0);
        btnNextOrderPage.Name = "btnNextOrderPage";
        btnNextOrderPage.Size = new Size(80, 28);
        btnNextOrderPage.TabIndex = 2;
        btnNextOrderPage.Text = "Sau";
        btnNextOrderPage.UseVisualStyleBackColor = true;
        btnNextOrderPage.Click += btnNextOrderPage_Click;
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
        // colTaiXe
        //
        colTaiXe.DataPropertyName = "DriverName";
        colTaiXe.HeaderText = "Tài xế";
        colTaiXe.MinimumWidth = 10;
        colTaiXe.Name = "colTaiXe";
        colTaiXe.ReadOnly = true;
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
        // colServiceType
        //
        colServiceType.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colServiceType.DataPropertyName = "ServiceType";
        colServiceType.HeaderText = "Dịch vụ";
        colServiceType.MinimumWidth = 10;
        colServiceType.Name = "colServiceType";
        colServiceType.ReadOnly = true;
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
        // colTrangThaiThanhToan
        //
        colTrangThaiThanhToan.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colTrangThaiThanhToan.DataPropertyName = "PaymentStatus";
        colTrangThaiThanhToan.HeaderText = "Thanh toán";
        colTrangThaiThanhToan.MinimumWidth = 10;
        colTrangThaiThanhToan.Name = "colTrangThaiThanhToan";
        colTrangThaiThanhToan.ReadOnly = true;
        // 
        // FrmOrder
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1120, 720);
        Controls.Add(pnlOrderPaging);
        Controls.Add(dgvDonHang);
        Controls.Add(grpThongTin);
        Controls.Add(lblTitle);
        Margin = new Padding(6);
        MinimumSize = new Size(980, 640);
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
    private DataGridViewTextBoxColumn colServiceType = null!;
    private DataGridViewTextBoxColumn colTrangThai = null!;
    private DataGridViewTextBoxColumn colTrangThaiThanhToan = null!;
    private DataGridViewTextBoxColumn colTaiXe = null!;
}
