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
            this.lblTitle = new System.Windows.Forms.Label();
            this.grpThongTin = new System.Windows.Forms.GroupBox();
            this.nudPhiVanChuyen = new System.Windows.Forms.NumericUpDown();
            this.lblPhiVanChuyen = new System.Windows.Forms.Label();
            this.lblMaVanDon = new System.Windows.Forms.Label();
            this.txtMaVanDon = new System.Windows.Forms.TextBox();
            this.lblKhachHang = new System.Windows.Forms.Label();
            this.cboKhachHang = new System.Windows.Forms.ComboBox();
            this.lblTaiXe = new System.Windows.Forms.Label();
            this.cboTaiXe = new System.Windows.Forms.ComboBox();
            this.lblNguoiNhan = new System.Windows.Forms.Label();
            this.txtNguoiNhan = new System.Windows.Forms.TextBox();
            this.lblSDT = new System.Windows.Forms.Label();
            this.txtSDT = new System.Windows.Forms.TextBox();
            this.lblTrangThai = new System.Windows.Forms.Label();
            this.cboTrangThai = new System.Windows.Forms.ComboBox();
            this.lblDiaChiGiao = new System.Windows.Forms.Label();
            this.txtDiaChiGiao = new System.Windows.Forms.TextBox();
            this.lblTrongLuong = new System.Windows.Forms.Label();
            this.nudTrongLuong = new System.Windows.Forms.NumericUpDown();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.txtTimKiem = new System.Windows.Forms.TextBox();
            this.btnTimKiem = new System.Windows.Forms.Button();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.btnXemLichSu = new System.Windows.Forms.Button();
            this.lblGhiChuTrangThai = new System.Windows.Forms.Label();
            this.txtGhiChuTrangThai = new System.Windows.Forms.TextBox();
            this.btnManagePackages = new System.Windows.Forms.Button();
            this.btnCalculateFee = new System.Windows.Forms.Button();
            this.lblServiceType = new System.Windows.Forms.Label();
            this.cboServiceType = new System.Windows.Forms.ComboBox();
            this.dgvDonHang = new System.Windows.Forms.DataGridView();
            this.colMaVanDon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colKhachHang = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTaiXe = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNguoiNhan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSDT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDiaChi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colKhoiLuong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colServiceType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPhiVanChuyen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTrangThai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlOrderPaging = new System.Windows.Forms.Panel();
            this.btnPreviousOrderPage = new System.Windows.Forms.Button();
            this.lblOrderPageInfo = new System.Windows.Forms.Label();
            this.btnNextOrderPage = new System.Windows.Forms.Button();
            this.grpThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPhiVanChuyen)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTrongLuong)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDonHang)).BeginInit();
            this.pnlOrderPaging.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(95)))));
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Padding = new System.Windows.Forms.Padding(32, 0, 0, 0);
            this.lblTitle.Size = new System.Drawing.Size(1055, 52);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "QUẢN LÝ ĐƠN HÀNG";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // grpThongTin
            // 
            this.grpThongTin.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpThongTin.Controls.Add(this.nudPhiVanChuyen);
            this.grpThongTin.Controls.Add(this.lblPhiVanChuyen);
            this.grpThongTin.Controls.Add(this.lblMaVanDon);
            this.grpThongTin.Controls.Add(this.txtMaVanDon);
            this.grpThongTin.Controls.Add(this.lblKhachHang);
            this.grpThongTin.Controls.Add(this.cboKhachHang);
            this.grpThongTin.Controls.Add(this.lblTaiXe);
            this.grpThongTin.Controls.Add(this.cboTaiXe);
            this.grpThongTin.Controls.Add(this.lblNguoiNhan);
            this.grpThongTin.Controls.Add(this.txtNguoiNhan);
            this.grpThongTin.Controls.Add(this.lblSDT);
            this.grpThongTin.Controls.Add(this.txtSDT);
            this.grpThongTin.Controls.Add(this.lblTrangThai);
            this.grpThongTin.Controls.Add(this.cboTrangThai);
            this.grpThongTin.Controls.Add(this.lblDiaChiGiao);
            this.grpThongTin.Controls.Add(this.txtDiaChiGiao);
            this.grpThongTin.Controls.Add(this.lblTrongLuong);
            this.grpThongTin.Controls.Add(this.nudTrongLuong);
            this.grpThongTin.Controls.Add(this.btnThem);
            this.grpThongTin.Controls.Add(this.btnSua);
            this.grpThongTin.Controls.Add(this.btnXoa);
            this.grpThongTin.Controls.Add(this.txtTimKiem);
            this.grpThongTin.Controls.Add(this.btnTimKiem);
            this.grpThongTin.Controls.Add(this.btnLamMoi);
            this.grpThongTin.Controls.Add(this.btnXemLichSu);
            this.grpThongTin.Controls.Add(this.lblGhiChuTrangThai);
            this.grpThongTin.Controls.Add(this.txtGhiChuTrangThai);
            this.grpThongTin.Controls.Add(this.btnManagePackages);
            this.grpThongTin.Controls.Add(this.btnCalculateFee);
            this.grpThongTin.Controls.Add(this.lblServiceType);
            this.grpThongTin.Controls.Add(this.cboServiceType);
            this.grpThongTin.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpThongTin.Location = new System.Drawing.Point(17, 69);
            this.grpThongTin.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.grpThongTin.Name = "grpThongTin";
            this.grpThongTin.Padding = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.grpThongTin.Size = new System.Drawing.Size(884, 347);
            this.grpThongTin.TabIndex = 1;
            this.grpThongTin.TabStop = false;
            this.grpThongTin.Text = "Thông tin đơn hàng";
            // 
            // nudPhiVanChuyen
            // 
            this.nudPhiVanChuyen.Location = new System.Drawing.Point(403, 166);
            this.nudPhiVanChuyen.Maximum = new decimal(new int[] {
            1000000000,
            0,
            0,
            0});
            this.nudPhiVanChuyen.Name = "nudPhiVanChuyen";
            this.nudPhiVanChuyen.Size = new System.Drawing.Size(129, 23);
            this.nudPhiVanChuyen.TabIndex = 22;
            this.nudPhiVanChuyen.ThousandsSeparator = true;
            // 
            // lblPhiVanChuyen
            // 
            this.lblPhiVanChuyen.AutoSize = true;
            this.lblPhiVanChuyen.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPhiVanChuyen.Location = new System.Drawing.Point(266, 172);
            this.lblPhiVanChuyen.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.lblPhiVanChuyen.Name = "lblPhiVanChuyen";
            this.lblPhiVanChuyen.Size = new System.Drawing.Size(126, 15);
            this.lblPhiVanChuyen.TabIndex = 20;
            this.lblPhiVanChuyen.Text = "Phí vận chuyển (VNĐ):";
            // 
            // lblMaVanDon
            // 
            this.lblMaVanDon.AutoSize = true;
            this.lblMaVanDon.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblMaVanDon.Location = new System.Drawing.Point(557, 172);
            this.lblMaVanDon.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.lblMaVanDon.Name = "lblMaVanDon";
            this.lblMaVanDon.Size = new System.Drawing.Size(115, 15);
            this.lblMaVanDon.TabIndex = 19;
            this.lblMaVanDon.Text = "Mã vận đơn (tự tạo):";
            // 
            // txtMaVanDon
            // 
            this.txtMaVanDon.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtMaVanDon.BackColor = System.Drawing.SystemColors.HighlightText;
            this.txtMaVanDon.Location = new System.Drawing.Point(699, 169);
            this.txtMaVanDon.Name = "txtMaVanDon";
            this.txtMaVanDon.ReadOnly = true;
            this.txtMaVanDon.Size = new System.Drawing.Size(168, 23);
            this.txtMaVanDon.TabIndex = 19;
            this.txtMaVanDon.TabStop = false;
            // 
            // lblKhachHang
            // 
            this.lblKhachHang.AutoSize = true;
            this.lblKhachHang.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblKhachHang.Location = new System.Drawing.Point(21, 37);
            this.lblKhachHang.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.lblKhachHang.Name = "lblKhachHang";
            this.lblKhachHang.Size = new System.Drawing.Size(73, 15);
            this.lblKhachHang.TabIndex = 0;
            this.lblKhachHang.Text = "Khách hàng:";
            // 
            // cboKhachHang
            // 
            this.cboKhachHang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboKhachHang.FormattingEnabled = true;
            this.cboKhachHang.Location = new System.Drawing.Point(120, 32);
            this.cboKhachHang.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.cboKhachHang.Name = "cboKhachHang";
            this.cboKhachHang.Size = new System.Drawing.Size(309, 23);
            this.cboKhachHang.TabIndex = 1;
            // 
            // lblTaiXe
            // 
            this.lblTaiXe.AutoSize = true;
            this.lblTaiXe.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTaiXe.Location = new System.Drawing.Point(463, 211);
            this.lblTaiXe.Name = "lblTaiXe";
            this.lblTaiXe.Size = new System.Drawing.Size(39, 15);
            this.lblTaiXe.TabIndex = 22;
            this.lblTaiXe.Text = "Tài xế:";
            // 
            // cboTaiXe
            // 
            this.cboTaiXe.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cboTaiXe.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTaiXe.FormattingEnabled = true;
            this.cboTaiXe.Location = new System.Drawing.Point(557, 207);
            this.cboTaiXe.Name = "cboTaiXe";
            this.cboTaiXe.Size = new System.Drawing.Size(309, 23);
            this.cboTaiXe.TabIndex = 23;
            // 
            // lblNguoiNhan
            // 
            this.lblNguoiNhan.AutoSize = true;
            this.lblNguoiNhan.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNguoiNhan.Location = new System.Drawing.Point(463, 37);
            this.lblNguoiNhan.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.lblNguoiNhan.Name = "lblNguoiNhan";
            this.lblNguoiNhan.Size = new System.Drawing.Size(73, 15);
            this.lblNguoiNhan.TabIndex = 2;
            this.lblNguoiNhan.Text = "Người nhận:";
            // 
            // txtNguoiNhan
            // 
            this.txtNguoiNhan.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtNguoiNhan.Location = new System.Drawing.Point(557, 32);
            this.txtNguoiNhan.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.txtNguoiNhan.MaxLength = 100;
            this.txtNguoiNhan.Name = "txtNguoiNhan";
            this.txtNguoiNhan.Size = new System.Drawing.Size(309, 23);
            this.txtNguoiNhan.TabIndex = 3;
            // 
            // lblSDT
            // 
            this.lblSDT.AutoSize = true;
            this.lblSDT.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSDT.Location = new System.Drawing.Point(21, 74);
            this.lblSDT.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.lblSDT.Name = "lblSDT";
            this.lblSDT.Size = new System.Drawing.Size(31, 15);
            this.lblSDT.TabIndex = 4;
            this.lblSDT.Text = "SĐT:";
            // 
            // txtSDT
            // 
            this.txtSDT.Location = new System.Drawing.Point(120, 68);
            this.txtSDT.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.txtSDT.MaxLength = 20;
            this.txtSDT.Name = "txtSDT";
            this.txtSDT.Size = new System.Drawing.Size(309, 23);
            this.txtSDT.TabIndex = 5;
            // 
            // lblTrangThai
            // 
            this.lblTrangThai.AutoSize = true;
            this.lblTrangThai.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTrangThai.Location = new System.Drawing.Point(463, 74);
            this.lblTrangThai.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.lblTrangThai.Name = "lblTrangThai";
            this.lblTrangThai.Size = new System.Drawing.Size(63, 15);
            this.lblTrangThai.TabIndex = 6;
            this.lblTrangThai.Text = "Trạng thái:";
            // 
            // cboTrangThai
            // 
            this.cboTrangThai.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cboTrangThai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTrangThai.FormattingEnabled = true;
            this.cboTrangThai.Location = new System.Drawing.Point(557, 68);
            this.cboTrangThai.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.cboTrangThai.Name = "cboTrangThai";
            this.cboTrangThai.Size = new System.Drawing.Size(309, 23);
            this.cboTrangThai.TabIndex = 7;
            // 
            // lblDiaChiGiao
            // 
            this.lblDiaChiGiao.AutoSize = true;
            this.lblDiaChiGiao.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDiaChiGiao.Location = new System.Drawing.Point(21, 119);
            this.lblDiaChiGiao.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.lblDiaChiGiao.Name = "lblDiaChiGiao";
            this.lblDiaChiGiao.Size = new System.Drawing.Size(102, 15);
            this.lblDiaChiGiao.TabIndex = 8;
            this.lblDiaChiGiao.Text = "Địa chỉ giao hàng:";
            // 
            // txtDiaChiGiao
            // 
            this.txtDiaChiGiao.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDiaChiGiao.Location = new System.Drawing.Point(120, 111);
            this.txtDiaChiGiao.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.txtDiaChiGiao.MaxLength = 255;
            this.txtDiaChiGiao.Multiline = true;
            this.txtDiaChiGiao.Name = "txtDiaChiGiao";
            this.txtDiaChiGiao.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDiaChiGiao.Size = new System.Drawing.Size(746, 51);
            this.txtDiaChiGiao.TabIndex = 9;
            // 
            // lblTrongLuong
            // 
            this.lblTrongLuong.AutoSize = true;
            this.lblTrongLuong.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTrongLuong.Location = new System.Drawing.Point(21, 172);
            this.lblTrongLuong.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.lblTrongLuong.Name = "lblTrongLuong";
            this.lblTrongLuong.Size = new System.Drawing.Size(99, 15);
            this.lblTrongLuong.TabIndex = 10;
            this.lblTrongLuong.Text = "Trọng lượng (kg):";
            // 
            // nudTrongLuong
            // 
            this.nudTrongLuong.DecimalPlaces = 3;
            this.nudTrongLuong.Increment = new decimal(new int[] {
            5,
            0,
            0,
            65536});
            this.nudTrongLuong.Location = new System.Drawing.Point(120, 166);
            this.nudTrongLuong.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.nudTrongLuong.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.nudTrongLuong.Name = "nudTrongLuong";
            this.nudTrongLuong.Size = new System.Drawing.Size(129, 23);
            this.nudTrongLuong.TabIndex = 11;
            // 
            // btnThem
            // 
            this.btnThem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(120)))), ((int)(((byte)(80)))));
            this.btnThem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThem.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnThem.ForeColor = System.Drawing.Color.White;
            this.btnThem.Location = new System.Drawing.Point(21, 244);
            this.btnThem.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(81, 31);
            this.btnThem.TabIndex = 12;
            this.btnThem.Text = "Thêm";
            this.btnThem.UseVisualStyleBackColor = false;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // btnSua
            // 
            this.btnSua.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(151)))), ((int)(((byte)(45)))));
            this.btnSua.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSua.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnSua.ForeColor = System.Drawing.Color.White;
            this.btnSua.Location = new System.Drawing.Point(110, 244);
            this.btnSua.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(81, 31);
            this.btnSua.TabIndex = 13;
            this.btnSua.Text = "Sửa";
            this.btnSua.UseVisualStyleBackColor = false;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            this.btnXoa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoa.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnXoa.ForeColor = System.Drawing.Color.White;
            this.btnXoa.Location = new System.Drawing.Point(199, 244);
            this.btnXoa.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(81, 31);
            this.btnXoa.TabIndex = 14;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.UseVisualStyleBackColor = false;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // txtTimKiem
            // 
            this.txtTimKiem.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTimKiem.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtTimKiem.Location = new System.Drawing.Point(403, 248);
            this.txtTimKiem.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.txtTimKiem.MaxLength = 100;
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.Size = new System.Drawing.Size(328, 23);
            this.txtTimKiem.TabIndex = 15;
            // 
            // btnTimKiem
            // 
            this.btnTimKiem.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnTimKiem.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnTimKiem.Location = new System.Drawing.Point(759, 241);
            this.btnTimKiem.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Size = new System.Drawing.Size(107, 31);
            this.btnTimKiem.TabIndex = 16;
            this.btnTimKiem.Text = "Tìm";
            this.btnTimKiem.UseVisualStyleBackColor = true;
            this.btnTimKiem.Click += new System.EventHandler(this.btnTimKiem_Click);
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnLamMoi.Location = new System.Drawing.Point(291, 244);
            this.btnLamMoi.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(81, 31);
            this.btnLamMoi.TabIndex = 17;
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.UseVisualStyleBackColor = true;
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            // 
            // btnXemLichSu
            // 
            this.btnXemLichSu.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnXemLichSu.Location = new System.Drawing.Point(21, 310);
            this.btnXemLichSu.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.btnXemLichSu.Name = "btnXemLichSu";
            this.btnXemLichSu.Size = new System.Drawing.Size(170, 27);
            this.btnXemLichSu.TabIndex = 18;
            this.btnXemLichSu.Text = "Lịch sử trạng thái";
            this.btnXemLichSu.UseVisualStyleBackColor = true;
            this.btnXemLichSu.Click += new System.EventHandler(this.btnXemLichSu_Click);
            // 
            // lblGhiChuTrangThai
            // 
            this.lblGhiChuTrangThai.AutoSize = true;
            this.lblGhiChuTrangThai.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblGhiChuTrangThai.Location = new System.Drawing.Point(228, 284);
            this.lblGhiChuTrangThai.Name = "lblGhiChuTrangThai";
            this.lblGhiChuTrangThai.Size = new System.Drawing.Size(144, 15);
            this.lblGhiChuTrangThai.TabIndex = 19;
            this.lblGhiChuTrangThai.Text = "Ghi chú khi đổi trạng thái:";
            // 
            // txtGhiChuTrangThai
            // 
            this.txtGhiChuTrangThai.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtGhiChuTrangThai.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtGhiChuTrangThai.Location = new System.Drawing.Point(403, 281);
            this.txtGhiChuTrangThai.MaxLength = 500;
            this.txtGhiChuTrangThai.Name = "txtGhiChuTrangThai";
            this.txtGhiChuTrangThai.Size = new System.Drawing.Size(463, 23);
            this.txtGhiChuTrangThai.TabIndex = 20;
            // 
            // btnManagePackages
            // 
            this.btnManagePackages.Location = new System.Drawing.Point(199, 309);
            this.btnManagePackages.Name = "btnManagePackages";
            this.btnManagePackages.Size = new System.Drawing.Size(173, 28);
            this.btnManagePackages.TabIndex = 27;
            this.btnManagePackages.Text = "Kiện hàng / hàng hóa";
            this.btnManagePackages.UseVisualStyleBackColor = true;
            this.btnManagePackages.Click += new System.EventHandler(this.btnManagePackages_Click);
            // 
            // btnCalculateFee
            // 
            this.btnCalculateFee.Location = new System.Drawing.Point(291, 203);
            this.btnCalculateFee.Name = "btnCalculateFee";
            this.btnCalculateFee.Size = new System.Drawing.Size(129, 31);
            this.btnCalculateFee.TabIndex = 26;
            this.btnCalculateFee.Text = "Tính phí";
            this.btnCalculateFee.UseVisualStyleBackColor = true;
            this.btnCalculateFee.Click += new System.EventHandler(this.btnCalculateFee_Click);
            // 
            // lblServiceType
            // 
            this.lblServiceType.AutoSize = true;
            this.lblServiceType.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblServiceType.Location = new System.Drawing.Point(21, 211);
            this.lblServiceType.Name = "lblServiceType";
            this.lblServiceType.Size = new System.Drawing.Size(50, 15);
            this.lblServiceType.TabIndex = 24;
            this.lblServiceType.Text = "Dịch vụ:";
            // 
            // cboServiceType
            // 
            this.cboServiceType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboServiceType.FormattingEnabled = true;
            this.cboServiceType.Location = new System.Drawing.Point(120, 206);
            this.cboServiceType.Name = "cboServiceType";
            this.cboServiceType.Size = new System.Drawing.Size(155, 23);
            this.cboServiceType.TabIndex = 25;
            // 
            // dgvDonHang
            // 
            this.dgvDonHang.AllowUserToAddRows = false;
            this.dgvDonHang.AllowUserToDeleteRows = false;
            this.dgvDonHang.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvDonHang.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDonHang.BackgroundColor = System.Drawing.Color.White;
            this.dgvDonHang.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDonHang.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMaVanDon,
            this.colKhachHang,
            this.colTaiXe,
            this.colNguoiNhan,
            this.colSDT,
            this.colDiaChi,
            this.colKhoiLuong,
            this.colServiceType,
            this.colPhiVanChuyen,
            this.colTrangThai});
            this.dgvDonHang.Location = new System.Drawing.Point(17, 433);
            this.dgvDonHang.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.dgvDonHang.MultiSelect = false;
            this.dgvDonHang.Name = "dgvDonHang";
            this.dgvDonHang.ReadOnly = true;
            this.dgvDonHang.RowHeadersVisible = false;
            this.dgvDonHang.RowHeadersWidth = 82;
            this.dgvDonHang.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDonHang.Size = new System.Drawing.Size(884, 147);
            this.dgvDonHang.TabIndex = 2;
            this.dgvDonHang.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDonHang_CellClick);
            this.dgvDonHang.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvDonHang_CellFormatting);
            // 
            // colMaVanDon
            // 
            this.colMaVanDon.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colMaVanDon.DataPropertyName = "OrderCode";
            this.colMaVanDon.HeaderText = "Mã Vận Đơn";
            this.colMaVanDon.MinimumWidth = 90;
            this.colMaVanDon.Name = "colMaVanDon";
            this.colMaVanDon.ReadOnly = true;
            // 
            // colKhachHang
            // 
            this.colKhachHang.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colKhachHang.DataPropertyName = "CustomerName";
            this.colKhachHang.HeaderText = "Khách hàng";
            this.colKhachHang.MinimumWidth = 100;
            this.colKhachHang.Name = "colKhachHang";
            this.colKhachHang.ReadOnly = true;
            // 
            // colTaiXe
            // 
            this.colTaiXe.DataPropertyName = "DriverName";
            this.colTaiXe.HeaderText = "Tài xế";
            this.colTaiXe.MinimumWidth = 85;
            this.colTaiXe.Name = "colTaiXe";
            this.colTaiXe.ReadOnly = true;
            // 
            // colNguoiNhan
            // 
            this.colNguoiNhan.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colNguoiNhan.DataPropertyName = "RecipientName";
            this.colNguoiNhan.HeaderText = "Người nhận";
            this.colNguoiNhan.MinimumWidth = 95;
            this.colNguoiNhan.Name = "colNguoiNhan";
            this.colNguoiNhan.ReadOnly = true;
            // 
            // colSDT
            // 
            this.colSDT.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colSDT.DataPropertyName = "RecipientPhone";
            this.colSDT.HeaderText = "SĐT";
            this.colSDT.MinimumWidth = 85;
            this.colSDT.Name = "colSDT";
            this.colSDT.ReadOnly = true;
            // 
            // colDiaChi
            // 
            this.colDiaChi.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colDiaChi.DataPropertyName = "DeliveryAddress";
            this.colDiaChi.HeaderText = "Địa chỉ ";
            this.colDiaChi.MinimumWidth = 110;
            this.colDiaChi.Name = "colDiaChi";
            this.colDiaChi.ReadOnly = true;
            // 
            // colKhoiLuong
            // 
            this.colKhoiLuong.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colKhoiLuong.DataPropertyName = "WeightKg";
            this.colKhoiLuong.HeaderText = "Khối lượng (kg)";
            this.colKhoiLuong.MinimumWidth = 90;
            this.colKhoiLuong.Name = "colKhoiLuong";
            this.colKhoiLuong.ReadOnly = true;
            // 
            // colServiceType
            // 
            this.colServiceType.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colServiceType.DataPropertyName = "ServiceType";
            this.colServiceType.HeaderText = "Dịch vụ";
            this.colServiceType.MinimumWidth = 75;
            this.colServiceType.Name = "colServiceType";
            this.colServiceType.ReadOnly = true;
            // 
            // colPhiVanChuyen
            // 
            this.colPhiVanChuyen.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colPhiVanChuyen.DataPropertyName = "ShippingFee";
            this.colPhiVanChuyen.HeaderText = "Phí vận chuyển";
            this.colPhiVanChuyen.MinimumWidth = 100;
            this.colPhiVanChuyen.Name = "colPhiVanChuyen";
            this.colPhiVanChuyen.ReadOnly = true;
            // 
            // colTrangThai
            // 
            this.colTrangThai.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colTrangThai.DataPropertyName = "Status";
            this.colTrangThai.HeaderText = "Trạng thái";
            this.colTrangThai.MinimumWidth = 90;
            this.colTrangThai.Name = "colTrangThai";
            this.colTrangThai.ReadOnly = true;
            // 
            // pnlOrderPaging
            // 
            this.pnlOrderPaging.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlOrderPaging.Controls.Add(this.btnPreviousOrderPage);
            this.pnlOrderPaging.Controls.Add(this.lblOrderPageInfo);
            this.pnlOrderPaging.Controls.Add(this.btnNextOrderPage);
            this.pnlOrderPaging.Location = new System.Drawing.Point(17, 589);
            this.pnlOrderPaging.Name = "pnlOrderPaging";
            this.pnlOrderPaging.Size = new System.Drawing.Size(884, 26);
            this.pnlOrderPaging.TabIndex = 3;
            // 
            // btnPreviousOrderPage
            // 
            this.btnPreviousOrderPage.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnPreviousOrderPage.Location = new System.Drawing.Point(1475, 0);
            this.btnPreviousOrderPage.Name = "btnPreviousOrderPage";
            this.btnPreviousOrderPage.Size = new System.Drawing.Size(69, 24);
            this.btnPreviousOrderPage.TabIndex = 0;
            this.btnPreviousOrderPage.Text = "Trước";
            this.btnPreviousOrderPage.UseVisualStyleBackColor = true;
            this.btnPreviousOrderPage.Click += new System.EventHandler(this.btnPreviousOrderPage_Click);
            // 
            // lblOrderPageInfo
            // 
            this.lblOrderPageInfo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblOrderPageInfo.Location = new System.Drawing.Point(1304, 0);
            this.lblOrderPageInfo.Name = "lblOrderPageInfo";
            this.lblOrderPageInfo.Size = new System.Drawing.Size(163, 24);
            this.lblOrderPageInfo.TabIndex = 1;
            this.lblOrderPageInfo.Text = "Trang 1/1 · 0 đơn hàng";
            this.lblOrderPageInfo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btnNextOrderPage
            // 
            this.btnNextOrderPage.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnNextOrderPage.Location = new System.Drawing.Point(1552, 0);
            this.btnNextOrderPage.Name = "btnNextOrderPage";
            this.btnNextOrderPage.Size = new System.Drawing.Size(69, 24);
            this.btnNextOrderPage.TabIndex = 2;
            this.btnNextOrderPage.Text = "Sau";
            this.btnNextOrderPage.UseVisualStyleBackColor = true;
            this.btnNextOrderPage.Click += new System.EventHandler(this.btnNextOrderPage_Click);
            // 
            // FrmOrder
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1055, 624);
            this.Controls.Add(this.pnlOrderPaging);
            this.Controls.Add(this.dgvDonHang);
            this.Controls.Add(this.grpThongTin);
            this.Controls.Add(this.lblTitle);
            this.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.MinimumSize = new System.Drawing.Size(962, 629);
            this.Name = "FrmOrder";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Quản lý đơn hàng";
            this.grpThongTin.ResumeLayout(false);
            this.grpThongTin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPhiVanChuyen)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTrongLuong)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDonHang)).EndInit();
            this.pnlOrderPaging.ResumeLayout(false);
            this.ResumeLayout(false);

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
    private DataGridViewTextBoxColumn colTaiXe = null!;
}
