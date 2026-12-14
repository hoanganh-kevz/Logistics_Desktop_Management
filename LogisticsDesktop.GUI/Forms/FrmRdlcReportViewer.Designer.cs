#nullable enable

namespace LogisticsDesktop.GUI.Forms;

partial class FrmRdlcReportViewer
{
    private System.ComponentModel.IContainer? components = null;
    private Panel pnlReport = null!;
    private Panel pnlDesignerPreview = null!;
    private Label lblDesignerTitle = null!;
    private Label lblDesignerPeriod = null!;
    private DataGridView dgvDesignerPreview = null!;
    private DataGridViewTextBoxColumn colPreview1 = null!;
    private DataGridViewTextBoxColumn colPreview2 = null!;
    private DataGridViewTextBoxColumn colPreview3 = null!;
    private DataGridViewTextBoxColumn colPreview4 = null!;
    private DataGridViewTextBoxColumn colPreview5 = null!;
    private DataGridViewTextBoxColumn colPreview6 = null!;
    private DataGridViewTextBoxColumn colPreview7 = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
            _reportDataSet?.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        pnlReport = new Panel();
        pnlDesignerPreview = new Panel();
        lblDesignerTitle = new Label();
        lblDesignerPeriod = new Label();
        dgvDesignerPreview = new DataGridView();
        colPreview1 = new DataGridViewTextBoxColumn();
        colPreview2 = new DataGridViewTextBoxColumn();
        colPreview3 = new DataGridViewTextBoxColumn();
        colPreview4 = new DataGridViewTextBoxColumn();
        colPreview5 = new DataGridViewTextBoxColumn();
        colPreview6 = new DataGridViewTextBoxColumn();
        colPreview7 = new DataGridViewTextBoxColumn();
        ((System.ComponentModel.ISupportInitialize)dgvDesignerPreview).BeginInit();
        pnlDesignerPreview.SuspendLayout();
        SuspendLayout();
        //
        // pnlReport
        //
        pnlReport.Dock = DockStyle.Fill;
        pnlReport.Location = new Point(0, 0);
        pnlReport.Name = "pnlReport";
        pnlReport.Size = new Size(1100, 700);
        pnlReport.TabIndex = 0;
        pnlReport.Controls.Add(pnlDesignerPreview);
        //
        // pnlDesignerPreview
        //
        pnlDesignerPreview.BackColor = Color.White;
        pnlDesignerPreview.Controls.Add(dgvDesignerPreview);
        pnlDesignerPreview.Controls.Add(lblDesignerPeriod);
        pnlDesignerPreview.Controls.Add(lblDesignerTitle);
        pnlDesignerPreview.Dock = DockStyle.Fill;
        pnlDesignerPreview.Location = new Point(0, 0);
        pnlDesignerPreview.Name = "pnlDesignerPreview";
        pnlDesignerPreview.Padding = new Padding(24);
        pnlDesignerPreview.Size = new Size(1100, 700);
        pnlDesignerPreview.TabIndex = 0;
        //
        // lblDesignerTitle
        //
        lblDesignerTitle.Dock = DockStyle.Top;
        lblDesignerTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        lblDesignerTitle.ForeColor = Color.FromArgb(31, 58, 95);
        lblDesignerTitle.Location = new Point(24, 24);
        lblDesignerTitle.Name = "lblDesignerTitle";
        lblDesignerTitle.Size = new Size(1052, 44);
        lblDesignerTitle.TabIndex = 0;
        lblDesignerTitle.Text = "BÁO CÁO LOGISTICS";
        lblDesignerTitle.TextAlign = ContentAlignment.MiddleCenter;
        //
        // lblDesignerPeriod
        //
        lblDesignerPeriod.Dock = DockStyle.Top;
        lblDesignerPeriod.ForeColor = Color.FromArgb(91, 105, 122);
        lblDesignerPeriod.Location = new Point(24, 68);
        lblDesignerPeriod.Name = "lblDesignerPeriod";
        lblDesignerPeriod.Size = new Size(1052, 34);
        lblDesignerPeriod.TabIndex = 1;
        lblDesignerPeriod.Text = "Khoảng thời gian báo cáo";
        lblDesignerPeriod.TextAlign = ContentAlignment.MiddleCenter;
        //
        // dgvDesignerPreview
        //
        dgvDesignerPreview.AllowUserToAddRows = false;
        dgvDesignerPreview.AllowUserToDeleteRows = false;
        dgvDesignerPreview.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvDesignerPreview.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvDesignerPreview.BackgroundColor = Color.White;
        dgvDesignerPreview.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvDesignerPreview.Columns.AddRange(new DataGridViewColumn[]
        {
            colPreview1,
            colPreview2,
            colPreview3,
            colPreview4,
            colPreview5,
            colPreview6,
            colPreview7
        });
        dgvDesignerPreview.Location = new Point(24, 116);
        dgvDesignerPreview.Name = "dgvDesignerPreview";
        dgvDesignerPreview.ReadOnly = true;
        dgvDesignerPreview.RowHeadersVisible = false;
        dgvDesignerPreview.Size = new Size(1052, 560);
        dgvDesignerPreview.TabIndex = 2;
        colPreview1.HeaderText = "Cột 1";
        colPreview1.Name = "colPreview1";
        colPreview1.ReadOnly = true;
        colPreview2.HeaderText = "Cột 2";
        colPreview2.Name = "colPreview2";
        colPreview2.ReadOnly = true;
        colPreview3.HeaderText = "Cột 3";
        colPreview3.Name = "colPreview3";
        colPreview3.ReadOnly = true;
        colPreview4.HeaderText = "Cột 4";
        colPreview4.Name = "colPreview4";
        colPreview4.ReadOnly = true;
        colPreview5.HeaderText = "Cột 5";
        colPreview5.Name = "colPreview5";
        colPreview5.ReadOnly = true;
        colPreview6.HeaderText = "Cột 6";
        colPreview6.Name = "colPreview6";
        colPreview6.ReadOnly = true;
        colPreview7.HeaderText = "Cột 7";
        colPreview7.Name = "colPreview7";
        colPreview7.ReadOnly = true;
        //
        // FrmRdlcReportViewer
        //
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1100, 700);
        Controls.Add(pnlReport);
        MinimumSize = new Size(800, 550);
        Name = "FrmRdlcReportViewer";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Xem và in báo cáo";
        Load += FrmRdlcReportViewer_Load;
        ((System.ComponentModel.ISupportInitialize)dgvDesignerPreview).EndInit();
        pnlDesignerPreview.ResumeLayout(false);
        ResumeLayout(false);
    }
}
