#nullable enable

namespace LogisticsDesktop.GUI.Forms;

partial class FrmMain
{
    private System.ComponentModel.IContainer? components = null;
    private Panel panelHeader = null!;
    private Panel panelSidebar = null!;
    private Panel panelContent = null!;
    private TableLayoutPanel tableLayoutWelcome = null!;
    private Label lblAppTitle = null!;
    private Label lblSubtitle = null!;
    private Label lblMenuTitle = null!;
    private Label lblWelcome = null!;
    private Label lblDescription = null!;
    private Button btnCustomer = null!;
    private Button btnOrder = null!;
    private Button btnPaymentReport = null!;
    private Button btnPayrollReport = null!;
    private Button btnReports = null!;
    private Button btnAccounts = null!;
    private Button btnInventory = null!;
    private Button btnFleet = null!;
    private Button btnDispatch = null!;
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
        panelHeader = new Panel();
        lblSubtitle = new Label();
        lblAppTitle = new Label();
        panelSidebar = new Panel();
        btnDispatch = new Button();
        btnFleet = new Button();
        btnInventory = new Button();
        btnDriver = new Button();
        btnReports = new Button();
        btnPayrollReport = new Button();
        btnPaymentReport = new Button();
        btnAccounts = new Button();
        btnExit = new Button();
        btnOrder = new Button();
        btnCustomer = new Button();
        btnHome = new Button();
        lblMenuTitle = new Label();
        panelContent = new Panel();
        tableLayoutWelcome = new TableLayoutPanel();
        lblDescription = new Label();
        lblWelcome = new Label();
        panelHeader.SuspendLayout();
        panelSidebar.SuspendLayout();
        panelContent.SuspendLayout();
        tableLayoutWelcome.SuspendLayout();
        SuspendLayout();
        //
        // panelHeader
        //
        panelHeader.BackColor = Color.FromArgb(31, 58, 95);
        panelHeader.Controls.Add(lblSubtitle);
        panelHeader.Controls.Add(lblAppTitle);
        panelHeader.Dock = DockStyle.Top;
        panelHeader.Location = new Point(0, 0);
        panelHeader.Margin = new Padding(3, 4, 3, 4);
        panelHeader.Name = "panelHeader";
        panelHeader.Size = new Size(1429, 128);
        panelHeader.TabIndex = 0;
        //
        // lblSubtitle
        //
        lblSubtitle.AutoSize = true;
        lblSubtitle.Font = new Font("Segoe UI", 10F);
        lblSubtitle.ForeColor = Color.FromArgb(220, 230, 242);
        lblSubtitle.Location = new Point(35, 76);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.Size = new Size(336, 23);
        lblSubtitle.TabIndex = 1;
        lblSubtitle.Text = "Hệ thống quản lý vận chuyển và đơn hàng";
        //
        // lblAppTitle
        //
        lblAppTitle.AutoSize = true;
        lblAppTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        lblAppTitle.ForeColor = Color.White;
        lblAppTitle.Location = new Point(32, 16);
        lblAppTitle.Name = "lblAppTitle";
        lblAppTitle.Size = new Size(346, 46);
        lblAppTitle.TabIndex = 0;
        lblAppTitle.Text = "LOGISTICS DESKTOP";
        //
        // panelSidebar
        //
        panelSidebar.BackColor = Color.FromArgb(239, 243, 248);
        panelSidebar.Controls.Add(btnPaymentReport);
        panelSidebar.Controls.Add(btnPayrollReport);
        panelSidebar.Controls.Add(btnAccounts);
        panelSidebar.Controls.Add(btnReports);
        panelSidebar.Controls.Add(btnDispatch);
        panelSidebar.Controls.Add(btnFleet);
        panelSidebar.Controls.Add(btnInventory);
        panelSidebar.Controls.Add(btnDriver);
        panelSidebar.Controls.Add(btnExit);
        panelSidebar.Controls.Add(btnOrder);
        panelSidebar.Controls.Add(btnCustomer);
        panelSidebar.Controls.Add(btnHome);
        panelSidebar.Controls.Add(lblMenuTitle);
        panelSidebar.Dock = DockStyle.Left;
        panelSidebar.Location = new Point(0, 128);
        panelSidebar.Margin = new Padding(3, 4, 3, 4);
        panelSidebar.Name = "panelSidebar";
        panelSidebar.Padding = new Padding(18, 24, 18, 21);
        panelSidebar.Size = new Size(286, 743);
        panelSidebar.TabIndex = 1;
        //
        // btnDispatch
        //
        btnDispatch.BackColor = Color.White;
        btnDispatch.Dock = DockStyle.Top;
        btnDispatch.FlatAppearance.BorderColor = Color.FromArgb(218, 226, 236);
        btnDispatch.FlatStyle = FlatStyle.Flat;
        btnDispatch.Font = new Font("Segoe UI", 10F);
        btnDispatch.Name = "btnDispatch";
        btnDispatch.Padding = new Padding(5, 0, 0, 0);
        btnDispatch.Size = new Size(250, 50);
        btnDispatch.TabIndex = 11;
        btnDispatch.Text = "Điều phối và theo dõi";
        btnDispatch.TextAlign = ContentAlignment.MiddleLeft;
        btnDispatch.UseVisualStyleBackColor = false;
        btnDispatch.Click += btnDispatch_Click;
        //
        // btnFleet
        //
        btnFleet.BackColor = Color.White;
        btnFleet.Dock = DockStyle.Top;
        btnFleet.FlatAppearance.BorderColor = Color.FromArgb(218, 226, 236);
        btnFleet.FlatStyle = FlatStyle.Flat;
        btnFleet.Font = new Font("Segoe UI", 10F);
        btnFleet.Name = "btnFleet";
        btnFleet.Padding = new Padding(5, 0, 0, 0);
        btnFleet.Size = new Size(250, 50);
        btnFleet.TabIndex = 10;
        btnFleet.Text = "Quản lý đội xe";
        btnFleet.TextAlign = ContentAlignment.MiddleLeft;
        btnFleet.UseVisualStyleBackColor = false;
        btnFleet.Click += btnFleet_Click;
        //
        // btnInventory
        //
        btnInventory.BackColor = Color.White;
        btnInventory.Dock = DockStyle.Top;
        btnInventory.FlatAppearance.BorderColor = Color.FromArgb(218, 226, 236);
        btnInventory.FlatStyle = FlatStyle.Flat;
        btnInventory.Font = new Font("Segoe UI", 10F);
        btnInventory.Name = "btnInventory";
        btnInventory.Padding = new Padding(5, 0, 0, 0);
        btnInventory.Size = new Size(250, 50);
        btnInventory.TabIndex = 9;
        btnInventory.Text = "Quản lý kho";
        btnInventory.TextAlign = ContentAlignment.MiddleLeft;
        btnInventory.UseVisualStyleBackColor = false;
        btnInventory.Click += btnInventory_Click;
        //
        // btnDriver
        //
        btnDriver.Dock = DockStyle.Top;
        btnDriver.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
        btnDriver.Location = new Point(18, 267);
        btnDriver.Name = "btnDriver";
        btnDriver.Padding = new Padding(5, 0, 0, 0);
        btnDriver.Size = new Size(250, 50);
        btnDriver.TabIndex = 5;
        btnDriver.Text = "Quản lý tài xế";
        btnDriver.TextAlign = ContentAlignment.MiddleLeft;
        btnDriver.UseVisualStyleBackColor = true;
        btnDriver.Click += btnDriver_Click;
        //
        // btnPaymentReport
        //
        btnPaymentReport.Dock = DockStyle.Top;
        btnPaymentReport.Font = new Font("Segoe UI", 10F);
        btnPaymentReport.Name = "btnPaymentReport";
        btnPaymentReport.Padding = new Padding(5, 0, 0, 0);
        btnPaymentReport.Size = new Size(250, 50);
        btnPaymentReport.TabIndex = 6;
        btnPaymentReport.Text = "Đối soát MoMo";
        btnPaymentReport.TextAlign = ContentAlignment.MiddleLeft;
        btnPaymentReport.UseVisualStyleBackColor = true;
        btnPaymentReport.Click += btnPaymentReport_Click;
        //
        // btnAccounts
        //
        btnAccounts.BackColor = Color.White;
        btnAccounts.Dock = DockStyle.Top;
        btnAccounts.FlatAppearance.BorderColor = Color.FromArgb(218, 226, 236);
        btnAccounts.FlatStyle = FlatStyle.Flat;
        btnAccounts.Font = new Font("Segoe UI", 10F);
        btnAccounts.Name = "btnAccounts";
        btnAccounts.Padding = new Padding(5, 0, 0, 0);
        btnAccounts.Size = new Size(250, 50);
        btnAccounts.TabIndex = 8;
        btnAccounts.Text = "Quản lý tài khoản";
        btnAccounts.TextAlign = ContentAlignment.MiddleLeft;
        btnAccounts.UseVisualStyleBackColor = false;
        btnAccounts.Click += btnAccounts_Click;
        //
        // btnReports
        //
        btnReports.Dock = DockStyle.Top;
        btnReports.Font = new Font("Segoe UI", 10F);
        btnReports.Name = "btnReports";
        btnReports.Padding = new Padding(5, 0, 0, 0);
        btnReports.Size = new Size(250, 50);
        btnReports.TabIndex = 7;
        btnReports.Text = "Báo cáo hoạt động";
        btnReports.TextAlign = ContentAlignment.MiddleLeft;
        btnReports.UseVisualStyleBackColor = true;
        btnReports.Click += btnReports_Click;
        //
        // btnPayrollReport
        //
        btnPayrollReport.BackColor = Color.White;
        btnPayrollReport.Dock = DockStyle.Top;
        btnPayrollReport.FlatAppearance.BorderColor = Color.FromArgb(218, 226, 236);
        btnPayrollReport.FlatStyle = FlatStyle.Flat;
        btnPayrollReport.Font = new Font("Segoe UI", 10F);
        btnPayrollReport.Name = "btnPayrollReport";
        btnPayrollReport.Padding = new Padding(5, 0, 0, 0);
        btnPayrollReport.Size = new Size(250, 50);
        btnPayrollReport.TabIndex = 12;
        btnPayrollReport.Text = "Bảng lương tài xế";
        btnPayrollReport.TextAlign = ContentAlignment.MiddleLeft;
        btnPayrollReport.UseVisualStyleBackColor = false;
        btnPayrollReport.Click += btnPayrollReport_Click;
        //
        // btnExit
        //
        btnExit.BackColor = Color.White;
        btnExit.Dock = DockStyle.Bottom;
        btnExit.FlatAppearance.BorderColor = Color.FromArgb(218, 226, 236);
        btnExit.FlatStyle = FlatStyle.Flat;
        btnExit.Font = new Font("Segoe UI", 10F);
        btnExit.Location = new Point(18, 658);
        btnExit.Margin = new Padding(3, 4, 3, 4);
        btnExit.Name = "btnExit";
        btnExit.Size = new Size(250, 50);
        btnExit.TabIndex = 3;
        btnExit.Text = "Thoát";
        btnExit.TextAlign = ContentAlignment.MiddleLeft;
        btnExit.UseVisualStyleBackColor = false;
        btnExit.Click += btnExit_Click;
        //
        // btnOrder
        //
        btnOrder.BackColor = Color.White;
        btnOrder.Dock = DockStyle.Top;
        btnOrder.FlatAppearance.BorderColor = Color.FromArgb(218, 226, 236);
        btnOrder.FlatStyle = FlatStyle.Flat;
        btnOrder.Font = new Font("Segoe UI", 10F);
        btnOrder.Location = new Point(18, 203);
        btnOrder.Margin = new Padding(3, 4, 3, 4);
        btnOrder.Name = "btnOrder";
        btnOrder.Padding = new Padding(5, 0, 0, 0);
        btnOrder.Size = new Size(250, 50);
        btnOrder.TabIndex = 2;
        btnOrder.Text = "Quản lý đơn hàng";
        btnOrder.TextAlign = ContentAlignment.MiddleLeft;
        btnOrder.UseVisualStyleBackColor = false;
        btnOrder.Click += btnOrder_Click;
        //
        // btnCustomer
        //
        btnCustomer.BackColor = Color.White;
        btnCustomer.Dock = DockStyle.Top;
        btnCustomer.FlatAppearance.BorderColor = Color.FromArgb(218, 226, 236);
        btnCustomer.FlatStyle = FlatStyle.Flat;
        btnCustomer.Font = new Font("Segoe UI", 10F);
        btnCustomer.Location = new Point(18, 139);
        btnCustomer.Margin = new Padding(3, 4, 3, 4);
        btnCustomer.Name = "btnCustomer";
        btnCustomer.Padding = new Padding(5, 0, 0, 0);
        btnCustomer.Size = new Size(250, 50);
        btnCustomer.TabIndex = 1;
        btnCustomer.Text = "Quản lý khách hàng";
        btnCustomer.TextAlign = ContentAlignment.MiddleLeft;
        btnCustomer.UseVisualStyleBackColor = false;
        btnCustomer.Click += btnCustomer_Click;
        //
        // btnHome
        //
        btnHome.Dock = DockStyle.Top;
        btnHome.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
        btnHome.Location = new Point(18, 75);
        btnHome.Name = "btnHome";
        btnHome.Padding = new Padding(5, 0, 0, 0);
        btnHome.Size = new Size(250, 50);
        btnHome.TabIndex = 4;
        btnHome.Text = "Trang chủ";
        btnHome.TextAlign = ContentAlignment.MiddleLeft;
        btnHome.UseVisualStyleBackColor = true;
        //
        // lblMenuTitle
        //
        lblMenuTitle.Dock = DockStyle.Top;
        lblMenuTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblMenuTitle.ForeColor = Color.FromArgb(91, 105, 122);
        lblMenuTitle.Location = new Point(18, 24);
        lblMenuTitle.Name = "lblMenuTitle";
        lblMenuTitle.Size = new Size(250, 51);
        lblMenuTitle.TabIndex = 0;
        lblMenuTitle.Text = "DANH MỤC";
        lblMenuTitle.TextAlign = ContentAlignment.MiddleLeft;
        //
        // panelContent
        //
        panelContent.BackColor = Color.FromArgb(248, 250, 252);
        panelContent.Controls.Add(tableLayoutWelcome);
        panelContent.Dock = DockStyle.Fill;
        panelContent.Location = new Point(286, 128);
        panelContent.Margin = new Padding(3, 4, 3, 4);
        panelContent.Name = "panelContent";
        panelContent.Padding = new Padding(55, 64, 55, 64);
        panelContent.Size = new Size(1143, 743);
        panelContent.TabIndex = 2;
        //
        // tableLayoutWelcome
        //
        tableLayoutWelcome.ColumnCount = 1;
        tableLayoutWelcome.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tableLayoutWelcome.Controls.Add(lblWelcome, 0, 0);
        tableLayoutWelcome.Controls.Add(lblDescription, 0, 1);
        tableLayoutWelcome.Dock = DockStyle.Fill;
        tableLayoutWelcome.Location = new Point(55, 64);
        tableLayoutWelcome.Name = "tableLayoutWelcome";
        tableLayoutWelcome.RowCount = 2;
        tableLayoutWelcome.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        tableLayoutWelcome.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        tableLayoutWelcome.Size = new Size(1033, 615);
        tableLayoutWelcome.TabIndex = 0;
        //
        // lblDescription
        //
        lblDescription.Dock = DockStyle.Fill;
        lblDescription.Font = new Font("Segoe UI", 12F);
        lblDescription.ForeColor = Color.FromArgb(91, 105, 122);
        lblDescription.Location = new Point(3, 307);
        lblDescription.Name = "lblDescription";
        lblDescription.Padding = new Padding(0, 10, 0, 0);
        lblDescription.Size = new Size(1027, 308);
        lblDescription.TabIndex = 1;
        lblDescription.Text = "Chọn một chức năng trong danh mục để quản lý khách hàng hoặc đơn hàng.";
        lblDescription.TextAlign = ContentAlignment.TopCenter;
        //
        // lblWelcome
        //
        lblWelcome.Dock = DockStyle.Fill;
        lblWelcome.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
        lblWelcome.ForeColor = Color.FromArgb(31, 58, 95);
        lblWelcome.Location = new Point(3, 3);
        lblWelcome.Name = "lblWelcome";
        lblWelcome.Padding = new Padding(0, 0, 0, 10);
        lblWelcome.Size = new Size(1027, 301);
        lblWelcome.TabIndex = 0;
        lblWelcome.Text = "Chào mừng đến Logistics Desktop";
        lblWelcome.TextAlign = ContentAlignment.BottomCenter;
        //
        // FrmMain
        //
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1429, 871);
        Controls.Add(panelContent);
        Controls.Add(panelSidebar);
        Controls.Add(panelHeader);
        Margin = new Padding(3, 4, 3, 4);
        MinimumSize = new Size(1050, 780);
        Name = "FrmMain";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Logistics Desktop - Trang chủ";
        panelHeader.ResumeLayout(false);
        panelHeader.PerformLayout();
        panelSidebar.ResumeLayout(false);
        tableLayoutWelcome.ResumeLayout(false);
        panelContent.ResumeLayout(false);
        panelContent.PerformLayout();
        ResumeLayout(false);
    }
    private Button btnDriver = null!;
    private Button btnHome = null!;
}
