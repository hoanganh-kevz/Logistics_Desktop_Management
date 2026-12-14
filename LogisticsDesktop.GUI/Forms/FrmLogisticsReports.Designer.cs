#nullable enable

namespace LogisticsDesktop.GUI.Forms;

partial class FrmLogisticsReports
{
    private System.ComponentModel.IContainer? components = null;
    private Label lblTitle = null!;
    private Label lblReportType = null!;
    private ComboBox cboReportType = null!;
    private Label lblFrom = null!;
    private DateTimePicker dtpFrom = null!;
    private Label lblThrough = null!;
    private DateTimePicker dtpThrough = null!;
    private Label lblKeyword = null!;
    private TextBox txtKeyword = null!;
    private Button btnViewRdlc = null!;
    private Button btnLoad = null!;
    private Button btnExport = null!;
    private Label lblSummary = null!;
    private DataGridView dgvReport = null!;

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
        lblReportType = new Label();
        cboReportType = new ComboBox();
        lblFrom = new Label();
        dtpFrom = new DateTimePicker();
        lblThrough = new Label();
        dtpThrough = new DateTimePicker();
        lblKeyword = new Label();
        txtKeyword = new TextBox();
        btnViewRdlc = new Button();
        btnLoad = new Button();
        btnExport = new Button();
        lblSummary = new Label();
        dgvReport = new DataGridView();
        ((System.ComponentModel.ISupportInitialize)dgvReport).BeginInit();
        SuspendLayout();
        //
        // lblTitle
        //
        lblTitle.BackColor = Color.FromArgb(31, 58, 95);
        lblTitle.Dock = DockStyle.Top;
        lblTitle.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
        lblTitle.ForeColor = Color.White;
        lblTitle.Location = new Point(0, 0);
        lblTitle.Name = "lblTitle";
        lblTitle.Padding = new Padding(24, 0, 0, 0);
        lblTitle.Size = new Size(1320, 68);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "BÁO CÁO HOẠT ĐỘNG LOGISTICS";
        lblTitle.TextAlign = ContentAlignment.MiddleLeft;
        //
        // lblReportType
        //
        lblReportType.AutoSize = true;
        lblReportType.Location = new Point(28, 98);
        lblReportType.Name = "lblReportType";
        lblReportType.Size = new Size(73, 20);
        lblReportType.TabIndex = 1;
        lblReportType.Text = "Loại báo cáo:";
        //
        // cboReportType
        //
        cboReportType.DropDownStyle = ComboBoxStyle.DropDownList;
        cboReportType.FormattingEnabled = true;
        cboReportType.Location = new Point(126, 94);
        cboReportType.Name = "cboReportType";
        cboReportType.Size = new Size(300, 28);
        cboReportType.TabIndex = 2;
        //
        // lblFrom
        //
        lblFrom.AutoSize = true;
        lblFrom.Location = new Point(454, 98);
        lblFrom.Name = "lblFrom";
        lblFrom.Size = new Size(70, 20);
        lblFrom.TabIndex = 3;
        lblFrom.Text = "Từ ngày:";
        //
        // dtpFrom
        //
        dtpFrom.Format = DateTimePickerFormat.Short;
        dtpFrom.Location = new Point(530, 94);
        dtpFrom.Name = "dtpFrom";
        dtpFrom.Size = new Size(150, 27);
        dtpFrom.TabIndex = 4;
        //
        // lblThrough
        //
        lblThrough.AutoSize = true;
        lblThrough.Location = new Point(700, 98);
        lblThrough.Name = "lblThrough";
        lblThrough.Size = new Size(78, 20);
        lblThrough.TabIndex = 5;
        lblThrough.Text = "Đến ngày:";
        //
        // dtpThrough
        //
        dtpThrough.Format = DateTimePickerFormat.Short;
        dtpThrough.Location = new Point(784, 94);
        dtpThrough.Name = "dtpThrough";
        dtpThrough.Size = new Size(150, 27);
        dtpThrough.TabIndex = 6;
        //
        // lblKeyword
        //
        lblKeyword.AutoSize = true;
        lblKeyword.Location = new Point(28, 145);
        lblKeyword.Name = "lblKeyword";
        lblKeyword.Size = new Size(71, 20);
        lblKeyword.TabIndex = 7;
        lblKeyword.Text = "Từ khóa:";
        //
        // txtKeyword
        //
        txtKeyword.Location = new Point(126, 141);
        txtKeyword.MaxLength = 100;
        txtKeyword.Name = "txtKeyword";
        txtKeyword.PlaceholderText = "Nhập từ khóa tìm kiếm";
        txtKeyword.Size = new Size(300, 27);
        txtKeyword.TabIndex = 8;
        txtKeyword.KeyDown += txtKeyword_KeyDown;
        //
        // btnLoad
        //
        btnLoad.BackColor = Color.FromArgb(41, 128, 185);
        btnLoad.FlatStyle = FlatStyle.Flat;
        btnLoad.ForeColor = Color.White;
        btnLoad.Location = new System.Drawing.Point(627, 137);
        btnLoad.Name = "btnLoad";
        btnLoad.Size = new Size(135, 36);
        btnLoad.TabIndex = 9;
        btnLoad.Text = "Xem báo cáo";
        btnLoad.UseVisualStyleBackColor = false;
        btnLoad.Click += btnLoad_Click;
        //
        // btnExport
        //
        btnExport.Enabled = false;
        btnExport.Location = new System.Drawing.Point(794, 137);
        btnExport.Name = "btnExport";
        btnExport.Size = new Size(140, 36);
        btnExport.TabIndex = 10;
        btnExport.Text = "Xuất CSV";
        btnExport.UseVisualStyleBackColor = true;
        btnExport.Click += btnExport_Click;
        //
        // btnViewRdlc
        //
        btnViewRdlc.Enabled = false;
        btnViewRdlc.Location = new System.Drawing.Point(454, 137);
        btnViewRdlc.Name = "btnViewRdlc";
        btnViewRdlc.Size = new Size(140, 36);
        btnViewRdlc.TabIndex = 11;
        btnViewRdlc.Text = "Xem/in RDLC";
        btnViewRdlc.UseVisualStyleBackColor = true;
        btnViewRdlc.Click += btnViewRdlc_Click;
        //
        // lblSummary
        //
        lblSummary.AutoSize = true;
        lblSummary.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblSummary.ForeColor = Color.FromArgb(31, 58, 95);
        lblSummary.Location = new Point(28, 192);
        lblSummary.Name = "lblSummary";
        lblSummary.Size = new Size(120, 23);
        lblSummary.TabIndex = 11;
        lblSummary.Text = "Chưa có dữ liệu";
        //
        // dgvReport
        //
        dgvReport.AllowUserToAddRows = false;
        dgvReport.AllowUserToDeleteRows = false;
        dgvReport.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvReport.BackgroundColor = Color.White;
        dgvReport.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvReport.Location = new Point(28, 228);
        dgvReport.MultiSelect = false;
        dgvReport.Name = "dgvReport";
        dgvReport.ReadOnly = true;
        dgvReport.RowHeadersVisible = false;
        dgvReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvReport.Size = new System.Drawing.Size(997, 536);
        dgvReport.TabIndex = 12;
        //
        // FrmLogisticsReports
        //
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(959, 800);
        Controls.Add(dgvReport);
        Controls.Add(lblSummary);
        Controls.Add(btnExport);
        Controls.Add(btnLoad);
        Controls.Add(btnViewRdlc);
        Controls.Add(txtKeyword);
        Controls.Add(lblKeyword);
        Controls.Add(dtpThrough);
        Controls.Add(lblThrough);
        Controls.Add(dtpFrom);
        Controls.Add(lblFrom);
        Controls.Add(cboReportType);
        Controls.Add(lblReportType);
        Controls.Add(lblTitle);
        MinimumSize = new Size(1080, 650);
        Name = "FrmLogisticsReports";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Báo cáo Logistics";
        Load += FrmLogisticsReports_Load;
        ((System.ComponentModel.ISupportInitialize)dgvReport).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
