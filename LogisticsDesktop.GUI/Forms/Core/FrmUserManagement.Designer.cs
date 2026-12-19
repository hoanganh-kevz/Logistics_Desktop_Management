#nullable enable

namespace LogisticsDesktop.GUI.Forms;

partial class FrmUserManagement
{
    private System.ComponentModel.IContainer? components = null;
    private DataGridView dgvAccounts = null!;
    private Label lblUsername = null!;
    private TextBox txtUsername = null!;
    private Label lblDisplayName = null!;
    private TextBox txtDisplayName = null!;
    private Label lblRole = null!;
    private ComboBox cboRole = null!;
    private Label lblDriver = null!;
    private ComboBox cboDriver = null!;
    private Label lblTemporaryPassword = null!;
    private TextBox txtTemporaryPassword = null!;
    private Button btnCreate = null!;
    private Button btnToggleActive = null!;
    private Button btnResetPassword = null!;
    private Button btnRefresh = null!;
    private Button btnClose = null!;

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
        dgvAccounts = new DataGridView();
        lblUsername = new Label();
        txtUsername = new TextBox();
        lblDisplayName = new Label();
        txtDisplayName = new TextBox();
        lblRole = new Label();
        cboRole = new ComboBox();
        lblDriver = new Label();
        cboDriver = new ComboBox();
        lblTemporaryPassword = new Label();
        txtTemporaryPassword = new TextBox();
        btnCreate = new Button();
        btnToggleActive = new Button();
        btnResetPassword = new Button();
        btnRefresh = new Button();
        btnClose = new Button();
        ((System.ComponentModel.ISupportInitialize)dgvAccounts).BeginInit();
        SuspendLayout();
        //
        // dgvAccounts
        //
        dgvAccounts.AllowUserToAddRows = false;
        dgvAccounts.AllowUserToDeleteRows = false;
        dgvAccounts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvAccounts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvAccounts.Location = new Point(18, 18);
        dgvAccounts.MultiSelect = false;
        dgvAccounts.Name = "dgvAccounts";
        dgvAccounts.ReadOnly = true;
        dgvAccounts.RowHeadersWidth = 51;
        dgvAccounts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvAccounts.Size = new Size(1105, 300);
        dgvAccounts.TabIndex = 0;
        //
        // lblUsername
        //
        lblUsername.AutoSize = true;
        lblUsername.Location = new Point(22, 340);
        lblUsername.Name = "lblUsername";
        lblUsername.Size = new Size(98, 20);
        lblUsername.TabIndex = 1;
        lblUsername.Text = "Tên đăng nhập";
        //
        // txtUsername
        //
        txtUsername.Location = new Point(22, 364);
        txtUsername.Name = "txtUsername";
        txtUsername.Size = new Size(250, 27);
        txtUsername.TabIndex = 1;
        //
        // lblDisplayName
        //
        lblDisplayName.AutoSize = true;
        lblDisplayName.Location = new Point(292, 340);
        lblDisplayName.Name = "lblDisplayName";
        lblDisplayName.Size = new Size(78, 20);
        lblDisplayName.TabIndex = 3;
        lblDisplayName.Text = "Tên hiển thị";
        //
        // txtDisplayName
        //
        txtDisplayName.Location = new Point(292, 364);
        txtDisplayName.Name = "txtDisplayName";
        txtDisplayName.Size = new Size(250, 27);
        txtDisplayName.TabIndex = 2;
        //
        // lblRole
        //
        lblRole.AutoSize = true;
        lblRole.Location = new Point(562, 340);
        lblRole.Name = "lblRole";
        lblRole.Size = new Size(49, 20);
        lblRole.TabIndex = 5;
        lblRole.Text = "Vai trò";
        //
        // cboRole
        //
        cboRole.DropDownStyle = ComboBoxStyle.DropDownList;
        cboRole.FormattingEnabled = true;
        cboRole.Location = new Point(562, 364);
        cboRole.Name = "cboRole";
        cboRole.Size = new Size(250, 28);
        cboRole.TabIndex = 3;
        cboRole.SelectedIndexChanged += cboRole_SelectedIndexChanged;
        //
        // lblDriver
        //
        lblDriver.AutoSize = true;
        lblDriver.Location = new Point(832, 340);
        lblDriver.Name = "lblDriver";
        lblDriver.Size = new Size(76, 20);
        lblDriver.TabIndex = 7;
        lblDriver.Text = "Hồ sơ tài xế";
        lblDriver.Visible = false;
        //
        // cboDriver
        //
        cboDriver.DropDownStyle = ComboBoxStyle.DropDownList;
        cboDriver.FormattingEnabled = true;
        cboDriver.Location = new Point(832, 364);
        cboDriver.Name = "cboDriver";
        cboDriver.Size = new Size(291, 28);
        cboDriver.TabIndex = 4;
        cboDriver.Visible = false;
        //
        // lblTemporaryPassword
        //
        lblTemporaryPassword.AutoSize = true;
        lblTemporaryPassword.Location = new Point(22, 408);
        lblTemporaryPassword.Name = "lblTemporaryPassword";
        lblTemporaryPassword.Size = new Size(248, 20);
        lblTemporaryPassword.TabIndex = 9;
        lblTemporaryPassword.Text = "Mật khẩu tạm (10–128 ký tự, có chữ và số)";
        //
        // txtTemporaryPassword
        //
        txtTemporaryPassword.Location = new Point(22, 432);
        txtTemporaryPassword.Name = "txtTemporaryPassword";
        txtTemporaryPassword.PasswordChar = '●';
        txtTemporaryPassword.Size = new Size(520, 27);
        txtTemporaryPassword.TabIndex = 5;
        //
        // btnCreate
        //
        btnCreate.Location = new Point(562, 424);
        btnCreate.Name = "btnCreate";
        btnCreate.Size = new Size(180, 42);
        btnCreate.TabIndex = 6;
        btnCreate.Text = "Tạo tài khoản";
        btnCreate.UseVisualStyleBackColor = true;
        btnCreate.Click += btnCreate_Click;
        //
        // btnToggleActive
        //
        btnToggleActive.Location = new Point(22, 486);
        btnToggleActive.Name = "btnToggleActive";
        btnToggleActive.Size = new System.Drawing.Size(188, 27);
        btnToggleActive.TabIndex = 7;
        btnToggleActive.Text = "Khóa / mở tài khoản đã chọn";
        btnToggleActive.UseVisualStyleBackColor = true;
        btnToggleActive.Click += btnToggleActive_Click;
        //
        // btnResetPassword
        //
        btnResetPassword.Location = new System.Drawing.Point(219, 486);
        btnResetPassword.Name = "btnResetPassword";
        btnResetPassword.Size = new System.Drawing.Size(188, 27);
        btnResetPassword.TabIndex = 8;
        btnResetPassword.Text = "Đặt lại mật khẩu đã chọn";
        btnResetPassword.UseVisualStyleBackColor = true;
        btnResetPassword.Click += btnResetPassword_Click;
        //
        // btnRefresh
        //
        btnRefresh.Location = new System.Drawing.Point(422, 486);
        btnRefresh.Name = "btnRefresh";
        btnRefresh.Size = new System.Drawing.Size(135, 27);
        btnRefresh.TabIndex = 9;
        btnRefresh.Text = "Làm mới";
        btnRefresh.UseVisualStyleBackColor = true;
        btnRefresh.Click += btnRefresh_Click;
        //
        // btnClose
        //
        btnClose.DialogResult = DialogResult.Cancel;
        btnClose.Location = new Point(1003, 486);
        btnClose.Name = "btnClose";
        btnClose.Size = new Size(120, 42);
        btnClose.TabIndex = 10;
        btnClose.Text = "Đóng";
        btnClose.UseVisualStyleBackColor = true;
        //
        // FrmUserManagement
        //
        AcceptButton = btnCreate;
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1180, 600);
        Controls.Add(btnClose);
        Controls.Add(btnRefresh);
        Controls.Add(btnResetPassword);
        Controls.Add(btnToggleActive);
        Controls.Add(btnCreate);
        Controls.Add(txtTemporaryPassword);
        Controls.Add(lblTemporaryPassword);
        Controls.Add(cboDriver);
        Controls.Add(lblDriver);
        Controls.Add(cboRole);
        Controls.Add(lblRole);
        Controls.Add(txtDisplayName);
        Controls.Add(lblDisplayName);
        Controls.Add(txtUsername);
        Controls.Add(lblUsername);
        Controls.Add(dgvAccounts);
        MinimumSize = new Size(1160, 595);
        Name = "FrmUserManagement";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Quản lý tài khoản";
        dgvAccounts.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lblUsername.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        txtUsername.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        lblDisplayName.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        txtDisplayName.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        lblRole.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        cboRole.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        lblTemporaryPassword.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        txtTemporaryPassword.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnCreate.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnToggleActive.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnResetPassword.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnRefresh.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        lblDriver.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        cboDriver.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnClose.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        ((System.ComponentModel.ISupportInitialize)dgvAccounts).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
