#nullable enable

namespace LogisticsDesktop.GUI.Forms;

partial class FrmLogin
{
    private System.ComponentModel.IContainer? components = null;
    private Label lblTitle = null!;
    private Label lblMode = null!;
    private Label lblDisplayName = null!;
    private TextBox txtDisplayName = null!;
    private Label lblUsername = null!;
    private TextBox txtUsername = null!;
    private Label lblPassword = null!;
    private TextBox txtPassword = null!;
    private Label lblConfirmPassword = null!;
    private TextBox txtConfirmPassword = null!;
    private Label lblMessage = null!;
    private Button btnPrimary = null!;
    private Button btnCancel = null!;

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
        lblMode = new Label();
        lblDisplayName = new Label();
        txtDisplayName = new TextBox();
        lblUsername = new Label();
        txtUsername = new TextBox();
        lblPassword = new Label();
        txtPassword = new TextBox();
        lblConfirmPassword = new Label();
        txtConfirmPassword = new TextBox();
        lblMessage = new Label();
        btnPrimary = new Button();
        btnCancel = new Button();
        SuspendLayout();
        //
        // lblTitle
        //
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(31, 58, 95);
        lblTitle.Location = new Point(46, 28);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(341, 46);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "LOGISTICS DESKTOP";
        //
        // lblMode
        //
        lblMode.AutoSize = true;
        lblMode.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblMode.Location = new Point(49, 83);
        lblMode.Name = "lblMode";
        lblMode.Size = new Size(174, 25);
        lblMode.TabIndex = 1;
        lblMode.Text = "Đang kiểm tra hệ thống...";
        //
        // lblDisplayName
        //
        lblDisplayName.AutoSize = true;
        lblDisplayName.Location = new Point(50, 128);
        lblDisplayName.Name = "lblDisplayName";
        lblDisplayName.Size = new Size(78, 20);
        lblDisplayName.TabIndex = 2;
        lblDisplayName.Text = "Tên hiển thị";
        lblDisplayName.Visible = false;
        //
        // txtDisplayName
        //
        txtDisplayName.Location = new Point(50, 152);
        txtDisplayName.Name = "txtDisplayName";
        txtDisplayName.Size = new Size(410, 27);
        txtDisplayName.TabIndex = 0;
        txtDisplayName.Visible = false;
        //
        // lblUsername
        //
        lblUsername.AutoSize = true;
        lblUsername.Location = new Point(50, 193);
        lblUsername.Name = "lblUsername";
        lblUsername.Size = new Size(98, 20);
        lblUsername.TabIndex = 4;
        lblUsername.Text = "Tên đăng nhập";
        //
        // txtUsername
        //
        txtUsername.Location = new Point(50, 217);
        txtUsername.Name = "txtUsername";
        txtUsername.Size = new Size(410, 27);
        txtUsername.TabIndex = 1;
        //
        // lblPassword
        //
        lblPassword.AutoSize = true;
        lblPassword.Location = new Point(50, 258);
        lblPassword.Name = "lblPassword";
        lblPassword.Size = new Size(70, 20);
        lblPassword.TabIndex = 6;
        lblPassword.Text = "Mật khẩu";
        //
        // txtPassword
        //
        txtPassword.Location = new Point(50, 282);
        txtPassword.Name = "txtPassword";
        txtPassword.PasswordChar = '●';
        txtPassword.Size = new Size(410, 27);
        txtPassword.TabIndex = 2;
        //
        // lblConfirmPassword
        //
        lblConfirmPassword.AutoSize = true;
        lblConfirmPassword.Location = new Point(50, 323);
        lblConfirmPassword.Name = "lblConfirmPassword";
        lblConfirmPassword.Size = new Size(118, 20);
        lblConfirmPassword.TabIndex = 8;
        lblConfirmPassword.Text = "Xác nhận mật khẩu";
        lblConfirmPassword.Visible = false;
        //
        // txtConfirmPassword
        //
        txtConfirmPassword.Location = new Point(50, 347);
        txtConfirmPassword.Name = "txtConfirmPassword";
        txtConfirmPassword.PasswordChar = '●';
        txtConfirmPassword.Size = new Size(410, 27);
        txtConfirmPassword.TabIndex = 3;
        txtConfirmPassword.Visible = false;
        //
        // lblMessage
        //
        lblMessage.ForeColor = Color.Firebrick;
        lblMessage.Location = new Point(50, 386);
        lblMessage.Name = "lblMessage";
        lblMessage.Size = new Size(410, 58);
        lblMessage.TabIndex = 10;
        //
        // btnPrimary
        //
        btnPrimary.BackColor = Color.FromArgb(31, 58, 95);
        btnPrimary.FlatStyle = FlatStyle.Flat;
        btnPrimary.ForeColor = Color.White;
        btnPrimary.Location = new Point(50, 452);
        btnPrimary.Name = "btnPrimary";
        btnPrimary.Size = new Size(250, 42);
        btnPrimary.TabIndex = 4;
        btnPrimary.Text = "Đăng nhập";
        btnPrimary.UseVisualStyleBackColor = false;
        btnPrimary.Click += btnPrimary_Click;
        //
        // btnCancel
        //
        btnCancel.DialogResult = DialogResult.Cancel;
        btnCancel.Location = new Point(318, 452);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(142, 42);
        btnCancel.TabIndex = 5;
        btnCancel.Text = "Thoát";
        btnCancel.UseVisualStyleBackColor = true;
        btnCancel.Click += btnCancel_Click;
        //
        // FrmLogin
        //
        AcceptButton = btnPrimary;
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.White;
        CancelButton = btnCancel;
        ClientSize = new Size(510, 525);
        Controls.Add(btnCancel);
        Controls.Add(btnPrimary);
        Controls.Add(lblMessage);
        Controls.Add(txtConfirmPassword);
        Controls.Add(lblConfirmPassword);
        Controls.Add(txtPassword);
        Controls.Add(lblPassword);
        Controls.Add(txtUsername);
        Controls.Add(lblUsername);
        Controls.Add(txtDisplayName);
        Controls.Add(lblDisplayName);
        Controls.Add(lblMode);
        Controls.Add(lblTitle);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "FrmLogin";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Đăng nhập - Logistics Desktop";
        ResumeLayout(false);
        PerformLayout();
    }
}
