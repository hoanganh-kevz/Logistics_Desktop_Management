#nullable enable

namespace LogisticsDesktop.GUI.Forms;

partial class FrmChangePassword
{
    private System.ComponentModel.IContainer? components = null;
    private Label lblTitle = null!;
    private Label lblInformation = null!;
    private Label lblCurrentPassword = null!;
    private TextBox txtCurrentPassword = null!;
    private Label lblNewPassword = null!;
    private TextBox txtNewPassword = null!;
    private Label lblConfirmPassword = null!;
    private TextBox txtConfirmPassword = null!;
    private Label lblMessage = null!;
    private Button btnSave = null!;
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
        lblInformation = new Label();
        lblCurrentPassword = new Label();
        txtCurrentPassword = new TextBox();
        lblNewPassword = new Label();
        txtNewPassword = new TextBox();
        lblConfirmPassword = new Label();
        txtConfirmPassword = new TextBox();
        lblMessage = new Label();
        btnSave = new Button();
        btnCancel = new Button();
        SuspendLayout();
        //
        // lblTitle
        //
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(31, 58, 95);
        lblTitle.Location = new Point(28, 22);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(213, 37);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Đổi mật khẩu";
        //
        // lblInformation
        //
        lblInformation.Location = new Point(31, 68);
        lblInformation.Name = "lblInformation";
        lblInformation.Size = new Size(420, 42);
        lblInformation.TabIndex = 1;
        lblInformation.Text = "Nhập mật khẩu hiện tại và mật khẩu mới.";
        //
        // lblCurrentPassword
        //
        lblCurrentPassword.AutoSize = true;
        lblCurrentPassword.Location = new Point(31, 120);
        lblCurrentPassword.Name = "lblCurrentPassword";
        lblCurrentPassword.Size = new Size(118, 20);
        lblCurrentPassword.TabIndex = 2;
        lblCurrentPassword.Text = "Mật khẩu hiện tại";
        //
        // txtCurrentPassword
        //
        txtCurrentPassword.Location = new Point(31, 144);
        txtCurrentPassword.Name = "txtCurrentPassword";
        txtCurrentPassword.PasswordChar = '●';
        txtCurrentPassword.Size = new Size(420, 27);
        txtCurrentPassword.TabIndex = 0;
        //
        // lblNewPassword
        //
        lblNewPassword.AutoSize = true;
        lblNewPassword.Location = new Point(31, 185);
        lblNewPassword.Name = "lblNewPassword";
        lblNewPassword.Size = new Size(91, 20);
        lblNewPassword.TabIndex = 4;
        lblNewPassword.Text = "Mật khẩu mới";
        //
        // txtNewPassword
        //
        txtNewPassword.Location = new Point(31, 209);
        txtNewPassword.Name = "txtNewPassword";
        txtNewPassword.PasswordChar = '●';
        txtNewPassword.Size = new Size(420, 27);
        txtNewPassword.TabIndex = 1;
        //
        // lblConfirmPassword
        //
        lblConfirmPassword.AutoSize = true;
        lblConfirmPassword.Location = new Point(31, 250);
        lblConfirmPassword.Name = "lblConfirmPassword";
        lblConfirmPassword.Size = new Size(118, 20);
        lblConfirmPassword.TabIndex = 6;
        lblConfirmPassword.Text = "Xác nhận mật khẩu";
        //
        // txtConfirmPassword
        //
        txtConfirmPassword.Location = new Point(31, 274);
        txtConfirmPassword.Name = "txtConfirmPassword";
        txtConfirmPassword.PasswordChar = '●';
        txtConfirmPassword.Size = new Size(420, 27);
        txtConfirmPassword.TabIndex = 2;
        //
        // lblMessage
        //
        lblMessage.ForeColor = Color.Firebrick;
        lblMessage.Location = new Point(31, 316);
        lblMessage.Name = "lblMessage";
        lblMessage.Size = new Size(420, 48);
        lblMessage.TabIndex = 8;
        //
        // btnSave
        //
        btnSave.BackColor = Color.FromArgb(31, 58, 95);
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.ForeColor = Color.White;
        btnSave.Location = new Point(31, 371);
        btnSave.Name = "btnSave";
        btnSave.Size = new Size(250, 42);
        btnSave.TabIndex = 3;
        btnSave.Text = "Lưu mật khẩu mới";
        btnSave.UseVisualStyleBackColor = false;
        btnSave.Click += btnSave_Click;
        //
        // btnCancel
        //
        btnCancel.DialogResult = DialogResult.Cancel;
        btnCancel.Location = new Point(309, 371);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(142, 42);
        btnCancel.TabIndex = 4;
        btnCancel.Text = "Hủy";
        btnCancel.UseVisualStyleBackColor = true;
        btnCancel.Click += btnCancel_Click;
        //
        // FrmChangePassword
        //
        AcceptButton = btnSave;
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.White;
        CancelButton = btnCancel;
        ClientSize = new Size(482, 440);
        Controls.Add(btnCancel);
        Controls.Add(btnSave);
        Controls.Add(lblMessage);
        Controls.Add(txtConfirmPassword);
        Controls.Add(lblConfirmPassword);
        Controls.Add(txtNewPassword);
        Controls.Add(lblNewPassword);
        Controls.Add(txtCurrentPassword);
        Controls.Add(lblCurrentPassword);
        Controls.Add(lblInformation);
        Controls.Add(lblTitle);
        FormBorderStyle = FormBorderStyle.Sizable;
        MinimumSize = new Size(482, 480);
        lblInformation.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtCurrentPassword.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtNewPassword.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtConfirmPassword.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblMessage.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        btnSave.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "FrmChangePassword";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Đổi mật khẩu";
        ResumeLayout(false);
        PerformLayout();
    }
}
