#nullable enable

namespace LogisticsDesktop.GUI.Forms;

partial class FrmRdlcReportViewer
{
    private System.ComponentModel.IContainer? components = null;
    private Panel pnlReport = null!;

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
        SuspendLayout();
        //
        // pnlReport
        //
        pnlReport.Dock = DockStyle.Fill;
        pnlReport.Location = new Point(0, 0);
        pnlReport.Name = "pnlReport";
        pnlReport.Size = new Size(1100, 700);
        pnlReport.TabIndex = 0;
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
        ResumeLayout(false);
    }
}
