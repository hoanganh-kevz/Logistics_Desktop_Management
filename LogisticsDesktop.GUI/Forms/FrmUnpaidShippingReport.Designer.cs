namespace LogisticsDesktop.GUI.Forms;

partial class FrmUnpaidShippingReport
{
    private Label lblFrom = null!;
    private Label lblThrough = null!;
    private Label lblOrderCode = null!;
    private DateTimePicker dtpFrom = null!;
    private DateTimePicker dtpThrough = null!;
    private TextBox txtOrderCode = null!;
    private Button btnFilter = null!;
    private DataGridView dgvReport = null!;
    private DataGridViewTextBoxColumn colOrderCode = null!;
    private DataGridViewTextBoxColumn colCustomerName = null!;
    private DataGridViewTextBoxColumn colShippingFee = null!;
    private DataGridViewTextBoxColumn colPaymentStatus = null!;
    private Label lblSummary = null!;

    private void InitializeComponent()
    {
        lblFrom = new Label();
        lblThrough = new Label();
        lblOrderCode = new Label();
        dtpFrom = new DateTimePicker();
        dtpThrough = new DateTimePicker();
        txtOrderCode = new TextBox();
        btnFilter = new Button();
        dgvReport = new DataGridView();
        colOrderCode = new DataGridViewTextBoxColumn();
        colCustomerName = new DataGridViewTextBoxColumn();
        colShippingFee = new DataGridViewTextBoxColumn();
        colPaymentStatus = new DataGridViewTextBoxColumn();
        lblSummary = new Label();
        ((System.ComponentModel.ISupportInitialize)dgvReport).BeginInit();
        SuspendLayout();

        lblFrom.AutoSize = true;
        lblFrom.Location = new Point(20, 18);
        lblFrom.Name = "lblFrom";
        lblFrom.Text = "Từ ngày";

        dtpFrom.Name = "dtpFrom";
        dtpFrom.Format = DateTimePickerFormat.Custom;
        dtpFrom.CustomFormat = "dd/MM/yyyy";
        dtpFrom.Location = new Point(20, 40);
        dtpFrom.Size = new Size(140, 23);
        dtpFrom.TabIndex = 0;

        lblThrough.AutoSize = true;
        lblThrough.Location = new Point(176, 18);
        lblThrough.Name = "lblThrough";
        lblThrough.Text = "Đến ngày";

        dtpThrough.Name = "dtpThrough";
        dtpThrough.Format = DateTimePickerFormat.Custom;
        dtpThrough.CustomFormat = "dd/MM/yyyy";
        dtpThrough.Location = new Point(176, 40);
        dtpThrough.Size = new Size(140, 23);
        dtpThrough.TabIndex = 1;

        lblOrderCode.AutoSize = true;
        lblOrderCode.Location = new Point(332, 18);
        lblOrderCode.Name = "lblOrderCode";
        lblOrderCode.Text = "Mã vận đơn";

        txtOrderCode.Name = "txtOrderCode";
        txtOrderCode.Location = new Point(332, 40);
        txtOrderCode.Size = new Size(190, 23);
        txtOrderCode.MaxLength = 50;
        txtOrderCode.TabIndex = 2;

        btnFilter.Name = "btnFilter";
        btnFilter.Location = new Point(538, 37);
        btnFilter.Size = new Size(110, 29);
        btnFilter.TabIndex = 3;
        btnFilter.Text = "Xem báo cáo";
        btnFilter.Click += btnFilter_Click;

        colOrderCode.Name = "colOrderCode";
        colOrderCode.HeaderText = "Mã đơn";
        colOrderCode.DataPropertyName = "OrderCode";

        colCustomerName.Name = "colCustomerName";
        colCustomerName.HeaderText = "Khách hàng";
        colCustomerName.DataPropertyName = "CustomerName";

        colShippingFee.Name = "colShippingFee";
        colShippingFee.HeaderText = "Phí vận chuyển (VNĐ)";
        colShippingFee.DataPropertyName = "ShippingFee";
        colShippingFee.DefaultCellStyle.Format = "N0";
        colShippingFee.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

        colPaymentStatus.Name = "colPaymentStatus";
        colPaymentStatus.HeaderText = "Trạng thái thanh toán";
        colPaymentStatus.DataPropertyName = "PaymentStatusText";

        dgvReport.Name = "dgvReport";
        dgvReport.Location = new Point(20, 84);
        dgvReport.Size = new Size(800, 320);
        dgvReport.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvReport.AutoGenerateColumns = false;
        dgvReport.ReadOnly = true;
        dgvReport.AllowUserToAddRows = false;
        dgvReport.AllowUserToDeleteRows = false;
        dgvReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvReport.RowHeadersVisible = false;
        dgvReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvReport.Columns.AddRange(new DataGridViewColumn[]
        {
            colOrderCode,
            colCustomerName,
            colShippingFee,
            colPaymentStatus
        });
        dgvReport.TabIndex = 4;

        lblSummary.Name = "lblSummary";
        lblSummary.AutoSize = true;
        lblSummary.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
        lblSummary.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblSummary.Location = new Point(20, 423);
        lblSummary.Text = "Số đơn còn phí: 0     Tổng phí cần thu: 0 VNĐ";

        AcceptButton = btnFilter;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(840, 465);
        MinimumSize = new Size(700, 330);
        Controls.Add(lblFrom);
        Controls.Add(lblThrough);
        Controls.Add(lblOrderCode);
        Controls.Add(dtpFrom);
        Controls.Add(dtpThrough);
        Controls.Add(txtOrderCode);
        Controls.Add(btnFilter);
        Controls.Add(dgvReport);
        Controls.Add(lblSummary);
        Name = "FrmUnpaidShippingReport";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Báo cáo đơn còn phí vận chuyển";
        Load += FrmUnpaidShippingReport_Load;
        ((System.ComponentModel.ISupportInitialize)dgvReport).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
