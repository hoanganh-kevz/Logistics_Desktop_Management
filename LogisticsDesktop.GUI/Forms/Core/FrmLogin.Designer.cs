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
    private Label lblMessage = null!;
    private Button btnPrimary = null!;
    private LinkLabel linkForgotPassword = null!;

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
        lblMessage = new Label();
        btnPrimary = new Button();
        linkForgotPassword = new LinkLabel();
        SuspendLayout();
        //
        // lblTitle
        //
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(31, 58, 95);
        lblTitle.Location = new Point(50, 25);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(341, 46);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "LOGISTICS DESKTOP";
        //
        // lblMode
        //
        lblMode.AutoSize = true;
        lblMode.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblMode.Location = new Point(50, 82);
        lblMode.Name = "lblMode";
        lblMode.Size = new Size(174, 25);
        lblMode.TabIndex = 1;
        lblMode.Text = "Đăng nhập để tiếp tục";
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
        lblUsername.Location = new Point(50, 128);
        lblUsername.Name = "lblUsername";
        lblUsername.Size = new Size(98, 20);
        lblUsername.TabIndex = 3;
        lblUsername.Text = "Tên đăng nhập";
        //
        // txtUsername
        //
        txtUsername.Location = new Point(50, 152);
        txtUsername.Name = "txtUsername";
        txtUsername.Size = new Size(410, 27);
        txtUsername.TabIndex = 1;
        //
        // lblPassword
        //
        lblPassword.AutoSize = true;
        lblPassword.Location = new Point(50, 193);
        lblPassword.Name = "lblPassword";
        lblPassword.Size = new Size(70, 20);
        lblPassword.TabIndex = 5;
        lblPassword.Text = "Mật khẩu";
        //
        // txtPassword
        //
        txtPassword.Location = new Point(50, 217);
        txtPassword.Name = "txtPassword";
        txtPassword.PasswordChar = '●';
        txtPassword.Size = new Size(410, 27);
        txtPassword.TabIndex = 2;
        //
        // lblMessage
        //
        lblMessage.ForeColor = Color.Firebrick;
        lblMessage.Location = new Point(50, 260);
        lblMessage.Name = "lblMessage";
        lblMessage.Size = new Size(410, 52);
        lblMessage.TabIndex = 7;
        //
        // btnPrimary
        //
        btnPrimary.BackColor = Color.FromArgb(31, 58, 95);
        btnPrimary.FlatStyle = FlatStyle.Flat;
        btnPrimary.ForeColor = Color.White;
        btnPrimary.Location = new Point(50, 320);
        btnPrimary.Name = "btnPrimary";
        btnPrimary.Size = new Size(410, 42);
        btnPrimary.TabIndex = 3;
        btnPrimary.Text = "Đăng nhập";
        btnPrimary.UseVisualStyleBackColor = false;
        btnPrimary.Click += btnPrimary_Click;
        //
        // linkForgotPassword
        //
        linkForgotPassword.Location = new Point(50, 367);
        linkForgotPassword.Name = "linkForgotPassword";
        linkForgotPassword.Size = new Size(410, 24);
        linkForgotPassword.TabIndex = 4;
        linkForgotPassword.TabStop = true;
        linkForgotPassword.Text = "Quên mật khẩu? Liên hệ quản trị viên";
        linkForgotPassword.TextAlign = ContentAlignment.MiddleCenter;
        linkForgotPassword.LinkClicked += linkForgotPassword_LinkClicked;
        //
        // FrmLogin
        //
        AcceptButton = btnPrimary;
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.White;
        ClientSize = new Size(510, 410);
        Controls.Add(linkForgotPassword);
        Controls.Add(btnPrimary);
        Controls.Add(lblMessage);
        Controls.Add(txtPassword);
        Controls.Add(lblPassword);
        Controls.Add(txtUsername);
        Controls.Add(lblUsername);
        Controls.Add(txtDisplayName);
        Controls.Add(lblDisplayName);
        Controls.Add(lblMode);
        Controls.Add(lblTitle);
        FormBorderStyle = FormBorderStyle.Sizable;
        MinimumSize = new Size(510, 450);
        MinimizeBox = false;
        Name = "FrmLogin";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Đăng nhập - Logistics Desktop";
        txtDisplayName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtUsername.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtPassword.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblMessage.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        btnPrimary.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        linkForgotPassword.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        ResumeLayout(false);
        PerformLayout();
    }
}
