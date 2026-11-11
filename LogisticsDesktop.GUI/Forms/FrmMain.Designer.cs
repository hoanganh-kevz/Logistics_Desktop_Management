#nullable enable

namespace LogisticsDesktop.GUI.Forms;

partial class FrmMain
{
    private System.ComponentModel.IContainer? components = null;
    private Panel panelHeader = null!;
    private Panel panelSidebar = null!;
    private Panel panelContent = null!;
    private Label lblAppTitle = null!;
    private Label lblSubtitle = null!;
    private Label lblMenuTitle = null!;
    private Label lblWelcome = null!;
    private Label lblDescription = null!;
    private Button btnCustomer = null!;
    private Button btnOrder = null!;
    private Button btnExit = null!;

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
        this.panelHeader = new Panel();
        this.lblAppTitle = new Label();
        this.lblSubtitle = new Label();
        this.panelSidebar = new Panel();
        this.lblMenuTitle = new Label();
        this.btnCustomer = new Button();
        this.btnOrder = new Button();
        this.btnExit = new Button();
        this.panelContent = new Panel();
        this.lblWelcome = new Label();
        this.lblDescription = new Label();
        this.panelHeader.SuspendLayout();
        this.panelSidebar.SuspendLayout();
        this.panelContent.SuspendLayout();
        this.SuspendLayout();
        //
        // panelHeader
        //
        this.panelHeader.BackColor = Color.FromArgb(31, 58, 95);
        this.panelHeader.Controls.Add(this.lblSubtitle);
        this.panelHeader.Controls.Add(this.lblAppTitle);
        this.panelHeader.Dock = DockStyle.Top;
        this.panelHeader.Location = new Point(0, 0);
        this.panelHeader.Name = "panelHeader";
        this.panelHeader.Size = new Size(1280, 96);
        this.panelHeader.TabIndex = 0;
        //
        // lblAppTitle
        //
        this.lblAppTitle.AutoSize = true;
        this.lblAppTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point);
        this.lblAppTitle.ForeColor = Color.White;
        this.lblAppTitle.Location = new Point(28, 12);
        this.lblAppTitle.Name = "lblAppTitle";
        this.lblAppTitle.Size = new Size(283, 37);
        this.lblAppTitle.TabIndex = 0;
        this.lblAppTitle.Text = "LOGISTICS DESKTOP";
        //
        // lblSubtitle
        //
        this.lblSubtitle.AutoSize = true;
        this.lblSubtitle.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
        this.lblSubtitle.ForeColor = Color.FromArgb(220, 230, 242);
        this.lblSubtitle.Location = new Point(31, 57);
        this.lblSubtitle.Name = "lblSubtitle";
        this.lblSubtitle.Size = new Size(253, 19);
        this.lblSubtitle.TabIndex = 1;
        this.lblSubtitle.Text = "Hệ thống quản lý vận chuyển và đơn hàng";
        //
        // panelSidebar
        //
        this.panelSidebar.BackColor = Color.FromArgb(239, 243, 248);
        this.panelSidebar.Controls.Add(this.btnExit);
        this.panelSidebar.Controls.Add(this.btnOrder);
        this.panelSidebar.Controls.Add(this.btnCustomer);
        this.panelSidebar.Controls.Add(this.lblMenuTitle);
        this.panelSidebar.Dock = DockStyle.Left;
        this.panelSidebar.Location = new Point(0, 96);
        this.panelSidebar.Name = "panelSidebar";
        this.panelSidebar.Padding = new Padding(16, 18, 16, 16);
        this.panelSidebar.Size = new Size(250, 664);
        this.panelSidebar.TabIndex = 1;
        //
        // lblMenuTitle
        //
        this.lblMenuTitle.Dock = DockStyle.Top;
        this.lblMenuTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
        this.lblMenuTitle.ForeColor = Color.FromArgb(91, 105, 122);
        this.lblMenuTitle.Location = new Point(16, 18);
        this.lblMenuTitle.Name = "lblMenuTitle";
        this.lblMenuTitle.Size = new Size(218, 38);
        this.lblMenuTitle.TabIndex = 0;
        this.lblMenuTitle.Text = "DANH MỤC";
        this.lblMenuTitle.TextAlign = ContentAlignment.MiddleLeft;
        //
        // btnCustomer
        //
        this.btnCustomer.BackColor = Color.White;
        this.btnCustomer.Dock = DockStyle.Top;
        this.btnCustomer.FlatAppearance.BorderColor = Color.FromArgb(218, 226, 236);
        this.btnCustomer.FlatStyle = FlatStyle.Flat;
        this.btnCustomer.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
        this.btnCustomer.Location = new Point(16, 56);
        this.btnCustomer.Name = "btnCustomer";
        this.btnCustomer.Size = new Size(218, 48);
        this.btnCustomer.TabIndex = 1;
        this.btnCustomer.Text = "Quản lý khách hàng";
        this.btnCustomer.TextAlign = ContentAlignment.MiddleLeft;
        this.btnCustomer.UseVisualStyleBackColor = false;
        this.btnCustomer.Click += this.btnCustomer_Click;
        //
        // btnOrder
        //
        this.btnOrder.BackColor = Color.White;
        this.btnOrder.Dock = DockStyle.Top;
        this.btnOrder.FlatAppearance.BorderColor = Color.FromArgb(218, 226, 236);
        this.btnOrder.FlatStyle = FlatStyle.Flat;
        this.btnOrder.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
        this.btnOrder.Location = new Point(16, 104);
        this.btnOrder.Name = "btnOrder";
        this.btnOrder.Size = new Size(218, 48);
        this.btnOrder.TabIndex = 2;
        this.btnOrder.Text = "Quản lý đơn hàng";
        this.btnOrder.TextAlign = ContentAlignment.MiddleLeft;
        this.btnOrder.UseVisualStyleBackColor = false;
        this.btnOrder.Click += this.btnOrder_Click;
        //
        // btnExit
        //
        this.btnExit.BackColor = Color.White;
        this.btnExit.Dock = DockStyle.Bottom;
        this.btnExit.FlatAppearance.BorderColor = Color.FromArgb(218, 226, 236);
        this.btnExit.FlatStyle = FlatStyle.Flat;
        this.btnExit.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
        this.btnExit.Location = new Point(16, 600);
        this.btnExit.Name = "btnExit";
        this.btnExit.Size = new Size(218, 48);
        this.btnExit.TabIndex = 3;
        this.btnExit.Text = "Thoát";
        this.btnExit.TextAlign = ContentAlignment.MiddleLeft;
        this.btnExit.UseVisualStyleBackColor = false;
        this.btnExit.Click += this.btnExit_Click;
        //
        // panelContent
        //
        this.panelContent.BackColor = Color.FromArgb(248, 250, 252);
        this.panelContent.Controls.Add(this.lblDescription);
        this.panelContent.Controls.Add(this.lblWelcome);
        this.panelContent.Dock = DockStyle.Fill;
        this.panelContent.Location = new Point(250, 96);
        this.panelContent.Name = "panelContent";
        this.panelContent.Padding = new Padding(48);
        this.panelContent.Size = new Size(1030, 664);
        this.panelContent.TabIndex = 2;
        //
        // lblWelcome
        //
        this.lblWelcome.AutoSize = true;
        this.lblWelcome.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point);
        this.lblWelcome.ForeColor = Color.FromArgb(31, 58, 95);
        this.lblWelcome.Location = new Point(56, 98);
        this.lblWelcome.Name = "lblWelcome";
        this.lblWelcome.Size = new Size(440, 45);
        this.lblWelcome.TabIndex = 0;
        this.lblWelcome.Text = "Chào mừng đến Logistics Desktop";
        //
        // lblDescription
        //
        this.lblDescription.AutoSize = true;
        this.lblDescription.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
        this.lblDescription.ForeColor = Color.FromArgb(91, 105, 122);
        this.lblDescription.Location = new Point(60, 160);
        this.lblDescription.Name = "lblDescription";
        this.lblDescription.Size = new Size(518, 21);
        this.lblDescription.TabIndex = 1;
        this.lblDescription.Text = "Chọn một chức năng trong danh mục để quản lý khách hàng hoặc đơn hàng.";
        //
        // FrmMain
        //
        this.AutoScaleDimensions = new SizeF(7F, 15F);
        this.AutoScaleMode = AutoScaleMode.Font;
        this.ClientSize = new Size(1280, 760);
        this.Controls.Add(this.panelContent);
        this.Controls.Add(this.panelSidebar);
        this.Controls.Add(this.panelHeader);
        this.MinimumSize = new Size(1100, 700);
        this.Name = "FrmMain";
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Text = "Logistics Desktop - Trang chủ";
        this.panelHeader.ResumeLayout(false);
        this.panelHeader.PerformLayout();
        this.panelSidebar.ResumeLayout(false);
        this.panelContent.ResumeLayout(false);
        this.panelContent.PerformLayout();
        this.ResumeLayout(false);
    }
}
