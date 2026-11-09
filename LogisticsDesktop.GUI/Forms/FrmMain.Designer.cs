#nullable enable

namespace LogisticsDesktop.GUI.Forms;

partial class FrmMain
{
    private System.ComponentModel.IContainer? components = null;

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
        this.SuspendLayout();
        //
        // FrmMain
        //
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.Name = "FrmMain";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Logistics Desktop - Trang chủ";
        this.Size = new System.Drawing.Size(1100, 700);
        this.ResumeLayout(false);
    }
}
