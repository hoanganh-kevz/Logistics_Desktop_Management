using LogisticsDesktop.DTO.Reports;

namespace LogisticsDesktop.GUI.Forms;

partial class FrmPayrollReport
{
    private Label lblMonth = null!;
    private DateTimePicker dtpMonth = null!;
    private Button btnLoad = null!;
    private Button btnViewRdlc = null!;
    private DataGridView dgvPayroll = null!;
    private DataGridViewTextBoxColumn colDriverId = null!;
    private DataGridViewTextBoxColumn colFullName = null!;
    private DataGridViewTextBoxColumn colLicense = null!;
    private DataGridViewTextBoxColumn colDeliveries = null!;
    private DataGridViewTextBoxColumn colBaseSalary = null!;
    private DataGridViewTextBoxColumn colFuelAllowance = null!;
    private DataGridViewTextBoxColumn colDeliveryBonus = null!;
    private DataGridViewTextBoxColumn colTotalSalary = null!;
    private Label lblSummary = null!;

    private void InitializeComponent()
    {
        lblMonth = new Label();
        dtpMonth = new DateTimePicker();
        btnLoad = new Button();
        btnViewRdlc = new Button();
        dgvPayroll = new DataGridView();
        colDriverId = new DataGridViewTextBoxColumn();
        colFullName = new DataGridViewTextBoxColumn();
        colLicense = new DataGridViewTextBoxColumn();
        colDeliveries = new DataGridViewTextBoxColumn();
        colBaseSalary = new DataGridViewTextBoxColumn();
        colFuelAllowance = new DataGridViewTextBoxColumn();
        colDeliveryBonus = new DataGridViewTextBoxColumn();
        colTotalSalary = new DataGridViewTextBoxColumn();
        lblSummary = new Label();
        ((System.ComponentModel.ISupportInitialize)dgvPayroll).BeginInit();
        SuspendLayout();

        lblMonth.AutoSize = true;
        lblMonth.Location = new Point(20, 18);
        lblMonth.Name = "lblMonth";
        lblMonth.Size = new Size(82, 20);
        lblMonth.Text = "Kỳ lương";

        dtpMonth.Name = "dtpMonth";
        dtpMonth.Format = DateTimePickerFormat.Custom;
        dtpMonth.CustomFormat = "MM/yyyy";
        dtpMonth.Location = new Point(20, 43);
        dtpMonth.Size = new Size(150, 27);
        dtpMonth.TabIndex = 0;

        btnLoad.Name = "btnLoad";
        btnLoad.Location = new Point(190, 40);
        btnLoad.Size = new Size(130, 32);
        btnLoad.TabIndex = 1;
        btnLoad.Text = "Xem bảng lương";
        btnLoad.UseVisualStyleBackColor = true;
        btnLoad.Click += btnLoad_Click;

        btnViewRdlc.Name = "btnViewRdlc";
        btnViewRdlc.Location = new Point(340, 40);
        btnViewRdlc.Size = new Size(130, 32);
        btnViewRdlc.TabIndex = 2;
        btnViewRdlc.Text = "Xem/in RDLC";
        btnViewRdlc.UseVisualStyleBackColor = true;
        btnViewRdlc.Enabled = false;
        btnViewRdlc.Click += btnViewRdlc_Click;

        colDriverId.Name = "colDriverId";
        colDriverId.HeaderText = "Mã tài xế";
        colDriverId.DataPropertyName = nameof(DriverPayrollRow.DriverId);
        colDriverId.FillWeight = 65F;
        colFullName.Name = "colFullName";
        colFullName.HeaderText = "Họ và tên";
        colFullName.DataPropertyName = nameof(DriverPayrollRow.FullName);
        colLicense.Name = "colLicense";
        colLicense.HeaderText = "Số bằng lái";
        colLicense.DataPropertyName = nameof(DriverPayrollRow.LicenseNumber);
        colDeliveries.Name = "colDeliveries";
        colDeliveries.HeaderText = "Đơn giao thành công";
        colDeliveries.DataPropertyName = nameof(DriverPayrollRow.CompletedDeliveryCount);
        colDeliveries.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        colBaseSalary.Name = "colBaseSalary";
        colBaseSalary.HeaderText = "Lương cơ bản (VNĐ)";
        colBaseSalary.DataPropertyName = nameof(DriverPayrollRow.BaseSalary);
        colFuelAllowance.Name = "colFuelAllowance";
        colFuelAllowance.HeaderText = "Phụ cấp nhiên liệu (VNĐ)";
        colFuelAllowance.DataPropertyName = nameof(DriverPayrollRow.FuelAllowance);
        colDeliveryBonus.Name = "colDeliveryBonus";
        colDeliveryBonus.HeaderText = "Thưởng giao hàng (VNĐ)";
        colDeliveryBonus.DataPropertyName = nameof(DriverPayrollRow.DeliveryBonus);
        colTotalSalary.Name = "colTotalSalary";
        colTotalSalary.HeaderText = "Tổng lương (VNĐ)";
        colTotalSalary.DataPropertyName = nameof(DriverPayrollRow.TotalSalary);
        colTotalSalary.DefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

        colBaseSalary.DefaultCellStyle.Format = "N0";
        colBaseSalary.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        colFuelAllowance.DefaultCellStyle.Format = "N0";
        colFuelAllowance.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        colDeliveryBonus.DefaultCellStyle.Format = "N0";
        colDeliveryBonus.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        colTotalSalary.DefaultCellStyle.Format = "N0";
        colTotalSalary.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

        dgvPayroll.Name = "dgvPayroll";
        dgvPayroll.Location = new Point(20, 90);
        dgvPayroll.Size = new Size(1050, 430);
        dgvPayroll.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvPayroll.ReadOnly = true;
        dgvPayroll.AllowUserToAddRows = false;
        dgvPayroll.AllowUserToDeleteRows = false;
        dgvPayroll.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvPayroll.RowHeadersVisible = false;
        dgvPayroll.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvPayroll.Columns.AddRange(new DataGridViewColumn[]
        {
            colDriverId, colFullName, colLicense, colDeliveries, colBaseSalary,
            colFuelAllowance, colDeliveryBonus, colTotalSalary
        });
        dgvPayroll.TabIndex = 2;

        lblSummary.Name = "lblSummary";
        lblSummary.AutoSize = true;
        lblSummary.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
        lblSummary.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblSummary.Location = new Point(20, 540);
        lblSummary.Text = "Tài xế: 0     Tổng lương kỳ này: 0 VNĐ";

        AcceptButton = btnLoad;
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1090, 580);
        MinimumSize = new Size(850, 400);
        Controls.Add(lblMonth);
        Controls.Add(dtpMonth);
        Controls.Add(btnLoad);
        Controls.Add(btnViewRdlc);
        Controls.Add(dgvPayroll);
        Controls.Add(lblSummary);
        Name = "FrmPayrollReport";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Bảng lương tài xế";
        ((System.ComponentModel.ISupportInitialize)dgvPayroll).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
