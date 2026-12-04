namespace LogisticsDesktop.GUI.Forms;

partial class FrmPaymentReport
{
    private Label lblFrom = null!;
    private Label lblThrough = null!;
    private Label lblOrderCode = null!;
    private DateTimePicker dtpFrom = null!;
    private DateTimePicker dtpThrough = null!;
    private TextBox txtOrderCode = null!;
    private Button btnFilter = null!;
    private DataGridView dgvPayments = null!;
    private DataGridViewTextBoxColumn colOrderCode = null!;
    private DataGridViewTextBoxColumn colAmount = null!;
    private DataGridViewTextBoxColumn colPaidAt = null!;
    private DataGridViewTextBoxColumn colTransactionId = null!;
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
        dgvPayments = new DataGridView();
        colOrderCode = new DataGridViewTextBoxColumn();
        colAmount = new DataGridViewTextBoxColumn();
        colPaidAt = new DataGridViewTextBoxColumn();
        colTransactionId = new DataGridViewTextBoxColumn();
        lblSummary = new Label();
        ((System.ComponentModel.ISupportInitialize)dgvPayments).BeginInit();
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
        colOrderCode.HeaderText = "Mã vận đơn";
        colAmount.Name = "colAmount";
        colAmount.HeaderText = "Phí đã thu (VNĐ)";
        colAmount.DefaultCellStyle.Format = "N0";
        colAmount.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        colPaidAt.Name = "colPaidAt";
        colPaidAt.HeaderText = "Thời điểm xác nhận";
        colPaidAt.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm:ss";
        colTransactionId.Name = "colTransactionId";
        colTransactionId.HeaderText = "Mã giao dịch MoMo";

        dgvPayments.Name = "dgvPayments";
        dgvPayments.Location = new Point(20, 84);
        dgvPayments.Size = new Size(800, 320);
        dgvPayments.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvPayments.ReadOnly = true;
        dgvPayments.AllowUserToAddRows = false;
        dgvPayments.AllowUserToDeleteRows = false;
        dgvPayments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvPayments.RowHeadersVisible = false;
        dgvPayments.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvPayments.Columns.AddRange(new DataGridViewColumn[] { colOrderCode, colAmount, colPaidAt, colTransactionId });
        dgvPayments.TabIndex = 4;

        lblSummary.Name = "lblSummary";
        lblSummary.AutoSize = true;
        lblSummary.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
        lblSummary.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblSummary.Location = new Point(20, 423);
        lblSummary.Text = "Giao dịch: 0     Tổng phí đã thu: 0 VNĐ";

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
        Controls.Add(dgvPayments);
        Controls.Add(lblSummary);
        Name = "FrmPaymentReport";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Đối soát phí vận chuyển MoMo";
        ((System.ComponentModel.ISupportInitialize)dgvPayments).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
