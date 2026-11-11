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
        this.lblTitle = new Label();
        this.grpThongTin = new GroupBox();
        this.lblKhachHang = new Label();
        this.cboKhachHang = new ComboBox();
        this.lblNguoiNhan = new Label();
        this.txtNguoiNhan = new TextBox();
        this.lblSDT = new Label();
        this.txtSDT = new TextBox();
        this.lblTrangThai = new Label();
        this.cboTrangThai = new ComboBox();
        this.lblDiaChiGiao = new Label();
        this.txtDiaChiGiao = new TextBox();
        this.lblTrongLuong = new Label();
        this.nudTrongLuong = new NumericUpDown();
        this.btnThem = new Button();
        this.btnSua = new Button();
        this.btnXoa = new Button();
        this.txtTimKiem = new TextBox();
        this.btnTimKiem = new Button();
        this.btnLamMoi = new Button();
        this.dgvDonHang = new DataGridView();
        this.grpThongTin.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)this.nudTrongLuong).BeginInit();
        ((System.ComponentModel.ISupportInitialize)this.dgvDonHang).BeginInit();
        this.SuspendLayout();
        //
        // lblTitle
        //
        this.lblTitle.BackColor = Color.FromArgb(31, 58, 95);
        this.lblTitle.Dock = DockStyle.Top;
        this.lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point);
        this.lblTitle.ForeColor = Color.White;
        this.lblTitle.Location = new Point(0, 0);
        this.lblTitle.Name = "lblTitle";
        this.lblTitle.Padding = new Padding(20, 0, 0, 0);
        this.lblTitle.Size = new Size(1120, 58);
        this.lblTitle.TabIndex = 0;
        this.lblTitle.Text = "QUẢN LÝ ĐƠN HÀNG";
        this.lblTitle.TextAlign = ContentAlignment.MiddleLeft;
        //
        // grpThongTin
        //
        this.grpThongTin.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        this.grpThongTin.Controls.Add(this.lblKhachHang);
        this.grpThongTin.Controls.Add(this.cboKhachHang);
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
        this.grpThongTin.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
        this.grpThongTin.Location = new Point(20, 72);
        this.grpThongTin.Name = "grpThongTin";
        this.grpThongTin.Size = new Size(1080, 280);
        this.grpThongTin.TabIndex = 1;
        this.grpThongTin.TabStop = false;
        this.grpThongTin.Text = "Thông tin đơn hàng";
        //
        // lblKhachHang
        //
        this.lblKhachHang.AutoSize = true;
        this.lblKhachHang.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        this.lblKhachHang.Location = new Point(20, 39);
        this.lblKhachHang.Name = "lblKhachHang";
        this.lblKhachHang.Size = new Size(70, 15);
        this.lblKhachHang.TabIndex = 0;
        this.lblKhachHang.Text = "Khách hàng:";
        //
        // cboKhachHang
        //
        this.cboKhachHang.DropDownStyle = ComboBoxStyle.DropDownList;
        this.cboKhachHang.FormattingEnabled = true;
        this.cboKhachHang.Location = new Point(155, 34);
        this.cboKhachHang.Name = "cboKhachHang";
        this.cboKhachHang.Size = new Size(340, 23);
        this.cboKhachHang.TabIndex = 1;
        //
        // lblNguoiNhan
        //
        this.lblNguoiNhan.AutoSize = true;
        this.lblNguoiNhan.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        this.lblNguoiNhan.Location = new Point(530, 39);
        this.lblNguoiNhan.Name = "lblNguoiNhan";
        this.lblNguoiNhan.Size = new Size(66, 15);
        this.lblNguoiNhan.TabIndex = 2;
        this.lblNguoiNhan.Text = "Người nhận:";
        //
        // txtNguoiNhan
        //
        this.txtNguoiNhan.Location = new Point(650, 34);
        this.txtNguoiNhan.MaxLength = 100;
        this.txtNguoiNhan.Name = "txtNguoiNhan";
        this.txtNguoiNhan.Size = new Size(390, 23);
        this.txtNguoiNhan.TabIndex = 3;
        //
        // lblSDT
        //
        this.lblSDT.AutoSize = true;
        this.lblSDT.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        this.lblSDT.Location = new Point(20, 84);
        this.lblSDT.Name = "lblSDT";
        this.lblSDT.Size = new Size(32, 15);
        this.lblSDT.TabIndex = 4;
        this.lblSDT.Text = "SĐT:";
        //
        // txtSDT
        //
        this.txtSDT.Location = new Point(155, 79);
        this.txtSDT.MaxLength = 20;
        this.txtSDT.Name = "txtSDT";
        this.txtSDT.Size = new Size(340, 23);
        this.txtSDT.TabIndex = 5;
        //
        // lblTrangThai
        //
        this.lblTrangThai.AutoSize = true;
        this.lblTrangThai.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        this.lblTrangThai.Location = new Point(530, 84);
        this.lblTrangThai.Name = "lblTrangThai";
        this.lblTrangThai.Size = new Size(60, 15);
        this.lblTrangThai.TabIndex = 6;
        this.lblTrangThai.Text = "Trạng thái:";
        //
        // cboTrangThai
        //
        this.cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
        this.cboTrangThai.FormattingEnabled = true;
        this.cboTrangThai.Location = new Point(650, 79);
        this.cboTrangThai.Name = "cboTrangThai";
        this.cboTrangThai.Size = new Size(390, 23);
        this.cboTrangThai.TabIndex = 7;
        //
        // lblDiaChiGiao
        //
        this.lblDiaChiGiao.AutoSize = true;
        this.lblDiaChiGiao.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        this.lblDiaChiGiao.Location = new Point(20, 125);
        this.lblDiaChiGiao.Name = "lblDiaChiGiao";
        this.lblDiaChiGiao.Size = new Size(85, 15);
        this.lblDiaChiGiao.TabIndex = 8;
        this.lblDiaChiGiao.Text = "Địa chỉ giao hàng:";
        //
        // txtDiaChiGiao
        //
        this.txtDiaChiGiao.Location = new Point(155, 120);
        this.txtDiaChiGiao.MaxLength = 255;
        this.txtDiaChiGiao.Multiline = true;
        this.txtDiaChiGiao.Name = "txtDiaChiGiao";
        this.txtDiaChiGiao.ScrollBars = ScrollBars.Vertical;
        this.txtDiaChiGiao.Size = new Size(885, 70);
        this.txtDiaChiGiao.TabIndex = 9;
        //
        // lblTrongLuong
        //
        this.lblTrongLuong.AutoSize = true;
        this.lblTrongLuong.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        this.lblTrongLuong.Location = new Point(20, 229);
        this.lblTrongLuong.Name = "lblTrongLuong";
        this.lblTrongLuong.Size = new Size(94, 15);
        this.lblTrongLuong.TabIndex = 10;
        this.lblTrongLuong.Text = "Trọng lượng (kg):";
        //
        // nudTrongLuong
        //
        this.nudTrongLuong.DecimalPlaces = 3;
        this.nudTrongLuong.Increment = 0.5M;
        this.nudTrongLuong.Location = new Point(155, 224);
        this.nudTrongLuong.Maximum = 1000000M;
        this.nudTrongLuong.Name = "nudTrongLuong";
        this.nudTrongLuong.Size = new Size(170, 23);
        this.nudTrongLuong.TabIndex = 11;
        //
        // btnThem
        //
        this.btnThem.BackColor = Color.FromArgb(31, 120, 80);
        this.btnThem.FlatStyle = FlatStyle.Flat;
        this.btnThem.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        this.btnThem.ForeColor = Color.White;
        this.btnThem.Location = new Point(355, 218);
        this.btnThem.Name = "btnThem";
        this.btnThem.Size = new Size(80, 34);
        this.btnThem.TabIndex = 12;
        this.btnThem.Text = "Thêm";
        this.btnThem.UseVisualStyleBackColor = false;
        this.btnThem.Click += this.btnThem_Click;
        //
        // btnSua
        //
        this.btnSua.BackColor = Color.FromArgb(218, 151, 45);
        this.btnSua.FlatStyle = FlatStyle.Flat;
        this.btnSua.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        this.btnSua.ForeColor = Color.White;
        this.btnSua.Location = new Point(443, 218);
        this.btnSua.Name = "btnSua";
        this.btnSua.Size = new Size(80, 34);
        this.btnSua.TabIndex = 13;
        this.btnSua.Text = "Sửa";
        this.btnSua.UseVisualStyleBackColor = false;
        this.btnSua.Click += this.btnSua_Click;
        //
        // btnXoa
        //
        this.btnXoa.BackColor = Color.FromArgb(185, 55, 55);
        this.btnXoa.FlatStyle = FlatStyle.Flat;
        this.btnXoa.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        this.btnXoa.ForeColor = Color.White;
        this.btnXoa.Location = new Point(531, 218);
        this.btnXoa.Name = "btnXoa";
        this.btnXoa.Size = new Size(80, 34);
        this.btnXoa.TabIndex = 14;
        this.btnXoa.Text = "Xóa";
        this.btnXoa.UseVisualStyleBackColor = false;
        this.btnXoa.Click += this.btnXoa_Click;
        //
        // txtTimKiem
        //
        this.txtTimKiem.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        this.txtTimKiem.Location = new Point(630, 223);
        this.txtTimKiem.MaxLength = 100;
        this.txtTimKiem.Name = "txtTimKiem";
        this.txtTimKiem.PlaceholderText = "Mã đơn, khách hàng, người nhận...";
        this.txtTimKiem.Size = new Size(240, 23);
        this.txtTimKiem.TabIndex = 15;
        //
        // btnTimKiem
        //
        this.btnTimKiem.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        this.btnTimKiem.Location = new Point(878, 218);
        this.btnTimKiem.Name = "btnTimKiem";
        this.btnTimKiem.Size = new Size(78, 34);
        this.btnTimKiem.TabIndex = 16;
        this.btnTimKiem.Text = "Tìm";
        this.btnTimKiem.UseVisualStyleBackColor = true;
        this.btnTimKiem.Click += this.btnTimKiem_Click;
        //
        // btnLamMoi
        //
        this.btnLamMoi.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        this.btnLamMoi.Location = new Point(964, 218);
        this.btnLamMoi.Name = "btnLamMoi";
        this.btnLamMoi.Size = new Size(76, 34);
        this.btnLamMoi.TabIndex = 17;
        this.btnLamMoi.Text = "Làm mới";
        this.btnLamMoi.UseVisualStyleBackColor = true;
        this.btnLamMoi.Click += this.btnLamMoi_Click;
        //
        // dgvDonHang
        //
        this.dgvDonHang.AllowUserToAddRows = false;
        this.dgvDonHang.AllowUserToDeleteRows = false;
        this.dgvDonHang.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        this.dgvDonHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        this.dgvDonHang.BackgroundColor = Color.White;
        this.dgvDonHang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        this.dgvDonHang.Location = new Point(20, 365);
        this.dgvDonHang.MultiSelect = false;
        this.dgvDonHang.Name = "dgvDonHang";
        this.dgvDonHang.ReadOnly = true;
        this.dgvDonHang.RowHeadersVisible = false;
        this.dgvDonHang.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        this.dgvDonHang.Size = new Size(1080, 380);
        this.dgvDonHang.TabIndex = 2;
        this.dgvDonHang.CellClick += this.dgvDonHang_CellClick;
        //
        // FrmOrder
        //
        this.AutoScaleDimensions = new SizeF(7F, 15F);
        this.AutoScaleMode = AutoScaleMode.Font;
        this.ClientSize = new Size(1120, 770);
        this.Controls.Add(this.dgvDonHang);
        this.Controls.Add(this.grpThongTin);
        this.Controls.Add(this.lblTitle);
        this.MinimumSize = new Size(1000, 700);
        this.Name = "FrmOrder";
        this.StartPosition = FormStartPosition.CenterParent;
        this.Text = "Quản lý đơn hàng";
        this.grpThongTin.ResumeLayout(false);
        this.grpThongTin.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)this.nudTrongLuong).EndInit();
        ((System.ComponentModel.ISupportInitialize)this.dgvDonHang).EndInit();
        this.ResumeLayout(false);
    }
}
