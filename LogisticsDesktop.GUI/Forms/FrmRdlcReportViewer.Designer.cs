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
        dgvDesignerPreview.Columns.AddRange(
            new DataGridViewTextBoxColumn { HeaderText = "Cột 1", Name = "colPreview1" },
            new DataGridViewTextBoxColumn { HeaderText = "Cột 2", Name = "colPreview2" },
            new DataGridViewTextBoxColumn { HeaderText = "Cột 3", Name = "colPreview3" },
            new DataGridViewTextBoxColumn { HeaderText = "Cột 4", Name = "colPreview4" },
            new DataGridViewTextBoxColumn { HeaderText = "Cột 5", Name = "colPreview5" },
            new DataGridViewTextBoxColumn { HeaderText = "Cột 6", Name = "colPreview6" },
            new DataGridViewTextBoxColumn { HeaderText = "Cột 7", Name = "colPreview7" });
        dgvDesignerPreview.Location = new Point(24, 116);
        dgvDesignerPreview.Name = "dgvDesignerPreview";
        dgvDesignerPreview.ReadOnly = true;
        dgvDesignerPreview.RowHeadersVisible = false;
        dgvDesignerPreview.Size = new Size(1052, 560);
        dgvDesignerPreview.TabIndex = 2;
        dgvDesignerPreview.Rows.Add("Dữ liệu mẫu", "", "", "", "", "", "");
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
