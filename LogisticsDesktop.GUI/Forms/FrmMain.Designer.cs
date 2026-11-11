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
        panel1 = new Panel();
        panel2 = new Panel();
        btnExit = new Button();
        btnOrder = new Button();
        btnCustomer = new Button();
        panel2.SuspendLayout();
        SuspendLayout();
        // 
        // panel1
        // 
        panel1.BackColor = Color.MidnightBlue;
        panel1.Dock = DockStyle.Top;
        panel1.Location = new Point(0, 0);
        panel1.Name = "panel1";
        panel1.Size = new Size(1237, 125);
        panel1.TabIndex = 0;
        // 
        // panel2
        // 
        panel2.BackColor = SystemColors.ControlDarkDark;
        panel2.Controls.Add(btnExit);
        panel2.Controls.Add(btnOrder);
        panel2.Controls.Add(btnCustomer);
        panel2.Dock = DockStyle.Left;
        panel2.Location = new Point(0, 125);
        panel2.Name = "panel2";
        panel2.Size = new Size(250, 746);
        panel2.TabIndex = 1;
        // 
        // btnExit
        // 
        btnExit.Dock = DockStyle.Top;
        btnExit.Location = new Point(0, 58);
        btnExit.Name = "btnExit";
        btnExit.Size = new Size(250, 29);
        btnExit.TabIndex = 2;
        btnExit.Text = "Thoát";
        btnExit.UseVisualStyleBackColor = true;
        btnExit.Click += btnExit_Click;
        // 
        // btnOrder
        // 
        btnOrder.Dock = DockStyle.Top;
        btnOrder.Location = new Point(0, 29);
        btnOrder.Name = "btnOrder";
        btnOrder.Size = new Size(250, 29);
        btnOrder.TabIndex = 1;
        btnOrder.Text = "Quản lý đơn hàng";
        btnOrder.UseVisualStyleBackColor = true;
        btnOrder.Click += btnOrder_Click;
        // 
        // btnCustomer
        // 
        btnCustomer.Dock = DockStyle.Top;
        btnCustomer.Location = new Point(0, 0);
        btnCustomer.Name = "btnCustomer";
        btnCustomer.Size = new Size(250, 29);
        btnCustomer.TabIndex = 0;
        btnCustomer.Text = "Quản lý khách hàng";
        btnCustomer.UseVisualStyleBackColor = true;
        btnCustomer.Click += btnCustomer_Click;
        // 
        // FrmMain
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1237, 871);
        Controls.Add(panel2);
        Controls.Add(panel1);
        Margin = new Padding(3, 4, 3, 4);
        Name = "FrmMain";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Logistics Desktop - Trang chủ";
        panel2.ResumeLayout(false);
        ResumeLayout(false);
    }
    private Panel panel1;
    private Panel panel2;
    private Button btnExit;
    private Button btnOrder;
    private Button btnCustomer;
}
