#nullable disable

namespace LogisticsDesktop.GUI.Forms;

partial class FrmDriver
{
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null!;

    /// <summary>
    /// Clean up any resources being used.
    /// </summary>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        this.pnlHeader = new System.Windows.Forms.Panel();
        this.lblTitle = new System.Windows.Forms.Label();
        this.grpDriverInfo = new System.Windows.Forms.GroupBox();
        this.lblDriverId = new System.Windows.Forms.Label();
        this.txtDriverId = new System.Windows.Forms.TextBox();
        this.lblFullName = new System.Windows.Forms.Label();
        this.txtFullName = new System.Windows.Forms.TextBox();
        this.lblPhoneNumber = new System.Windows.Forms.Label();
        this.txtPhoneNumber = new System.Windows.Forms.TextBox();
        this.lblLicenseNumber = new System.Windows.Forms.Label();
        this.txtLicenseNumber = new System.Windows.Forms.TextBox();
        this.lblStatus = new System.Windows.Forms.Label();
        this.chkIsActive = new System.Windows.Forms.CheckBox();
        this.pnlActions = new System.Windows.Forms.Panel();
        this.btnAdd = new System.Windows.Forms.Button();
        this.btnEdit = new System.Windows.Forms.Button();
        this.btnDelete = new System.Windows.Forms.Button();
        this.btnRefresh = new System.Windows.Forms.Button();
        this.lblSearch = new System.Windows.Forms.Label();
        this.txtSearch = new System.Windows.Forms.TextBox();
        this.btnSearch = new System.Windows.Forms.Button();
        this.dgvDrivers = new System.Windows.Forms.DataGridView();
        this.colDriverId = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colFullName = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colPhoneNumber = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colLicenseNumber = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.pnlHeader.SuspendLayout();
        this.grpDriverInfo.SuspendLayout();
        this.pnlActions.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvDrivers)).BeginInit();
        this.SuspendLayout();
        // 
        // pnlHeader
        // 
        this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(95)))));
        this.pnlHeader.Controls.Add(this.lblTitle);
        this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
        this.pnlHeader.Location = new System.Drawing.Point(0, 0);
        this.pnlHeader.Name = "pnlHeader";
        this.pnlHeader.Size = new System.Drawing.Size(1000, 60);
        this.pnlHeader.TabIndex = 0;
        // 
        // lblTitle
        // 
        this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblTitle.ForeColor = System.Drawing.Color.White;
        this.lblTitle.Location = new System.Drawing.Point(0, 0);
        this.lblTitle.Name = "lblTitle";
        this.lblTitle.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
        this.lblTitle.Size = new System.Drawing.Size(1000, 60);
        this.lblTitle.TabIndex = 0;
        this.lblTitle.Text = "QUẢN LÝ TÀI XẾ";
        this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // grpDriverInfo
        // 
        this.grpDriverInfo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
        | System.Windows.Forms.AnchorStyles.Right)));
        this.grpDriverInfo.Controls.Add(this.lblDriverId);
        this.grpDriverInfo.Controls.Add(this.txtDriverId);
        this.grpDriverInfo.Controls.Add(this.lblFullName);
        this.grpDriverInfo.Controls.Add(this.txtFullName);
        this.grpDriverInfo.Controls.Add(this.lblPhoneNumber);
        this.grpDriverInfo.Controls.Add(this.txtPhoneNumber);
        this.grpDriverInfo.Controls.Add(this.lblLicenseNumber);
        this.grpDriverInfo.Controls.Add(this.txtLicenseNumber);
        this.grpDriverInfo.Controls.Add(this.lblStatus);
        this.grpDriverInfo.Controls.Add(this.chkIsActive);
        this.grpDriverInfo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.grpDriverInfo.Location = new System.Drawing.Point(20, 75);
        this.grpDriverInfo.Name = "grpDriverInfo";
        this.grpDriverInfo.Size = new System.Drawing.Size(960, 165);
        this.grpDriverInfo.TabIndex = 1;
        this.grpDriverInfo.TabStop = false;
        this.grpDriverInfo.Text = "Thông tin tài xế";
        // 
        // lblDriverId
        // 
        this.lblDriverId.AutoSize = true;
        this.lblDriverId.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblDriverId.Location = new System.Drawing.Point(20, 40);
        this.lblDriverId.Name = "lblDriverId";
        this.lblDriverId.Size = new System.Drawing.Size(60, 19);
        this.lblDriverId.TabIndex = 0;
        this.lblDriverId.Text = "Mã TX:";
        // 
        // txtDriverId
        // 
        this.txtDriverId.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.txtDriverId.Location = new System.Drawing.Point(110, 36);
        this.txtDriverId.MaxLength = 20;
        this.txtDriverId.Name = "txtDriverId";
        this.txtDriverId.ReadOnly = true;
        this.txtDriverId.Size = new System.Drawing.Size(300, 25);
        this.txtDriverId.TabIndex = 1;
        this.txtDriverId.TabStop = false;
        // 
        // lblFullName
        // 
        this.lblFullName.AutoSize = true;
        this.lblFullName.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblFullName.Location = new System.Drawing.Point(450, 40);
        this.lblFullName.Name = "lblFullName";
        this.lblFullName.Size = new System.Drawing.Size(66, 19);
        this.lblFullName.TabIndex = 2;
        this.lblFullName.Text = "Họ và tên:";
        // 
        // txtFullName
        // 
        this.txtFullName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
        | System.Windows.Forms.AnchorStyles.Right)));
        this.txtFullName.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.txtFullName.Location = new System.Drawing.Point(540, 36);
        this.txtFullName.MaxLength = 100;
        this.txtFullName.Name = "txtFullName";
        this.txtFullName.Size = new System.Drawing.Size(400, 25);
        this.txtFullName.TabIndex = 3;
        // 
        // lblPhoneNumber
        // 
        this.lblPhoneNumber.AutoSize = true;
        this.lblPhoneNumber.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblPhoneNumber.Location = new System.Drawing.Point(20, 80);
        this.lblPhoneNumber.Name = "lblPhoneNumber";
        this.lblPhoneNumber.Size = new System.Drawing.Size(36, 19);
        this.lblPhoneNumber.TabIndex = 4;
        this.lblPhoneNumber.Text = "SĐT:";
        // 
        // txtPhoneNumber
        // 
        this.txtPhoneNumber.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.txtPhoneNumber.Location = new System.Drawing.Point(110, 76);
        this.txtPhoneNumber.MaxLength = 20;
        this.txtPhoneNumber.Name = "txtPhoneNumber";
        this.txtPhoneNumber.Size = new System.Drawing.Size(300, 25);
        this.txtPhoneNumber.TabIndex = 5;
        // 
        // lblLicenseNumber
        // 
        this.lblLicenseNumber.AutoSize = true;
        this.lblLicenseNumber.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblLicenseNumber.Location = new System.Drawing.Point(450, 80);
        this.lblLicenseNumber.Name = "lblLicenseNumber";
        this.lblLicenseNumber.Size = new System.Drawing.Size(80, 19);
        this.lblLicenseNumber.TabIndex = 6;
        this.lblLicenseNumber.Text = "Số bằng lái:";
        // 
        // txtLicenseNumber
        // 
        this.txtLicenseNumber.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
        | System.Windows.Forms.AnchorStyles.Right)));
        this.txtLicenseNumber.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.txtLicenseNumber.Location = new System.Drawing.Point(540, 76);
        this.txtLicenseNumber.MaxLength = 30;
        this.txtLicenseNumber.Name = "txtLicenseNumber";
        this.txtLicenseNumber.Size = new System.Drawing.Size(400, 25);
        this.txtLicenseNumber.TabIndex = 7;
        // 
        // lblStatus
        // 
        this.lblStatus.AutoSize = true;
        this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblStatus.Location = new System.Drawing.Point(20, 120);
        this.lblStatus.Name = "lblStatus";
        this.lblStatus.Size = new System.Drawing.Size(72, 19);
        this.lblStatus.TabIndex = 8;
        this.lblStatus.Text = "Trạng thái:";
        // 
        // chkIsActive
        // 
        this.chkIsActive.AutoSize = true;
        this.chkIsActive.Checked = true;
        this.chkIsActive.CheckState = System.Windows.Forms.CheckState.Checked;
        this.chkIsActive.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.chkIsActive.Location = new System.Drawing.Point(110, 119);
        this.chkIsActive.Name = "chkIsActive";
        this.chkIsActive.Size = new System.Drawing.Size(130, 23);
        this.chkIsActive.TabIndex = 9;
        this.chkIsActive.Text = "Đang hoạt động";
        this.chkIsActive.UseVisualStyleBackColor = true;
        // 
        // pnlActions
        // 
        this.pnlActions.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
        | System.Windows.Forms.AnchorStyles.Right)));
        this.pnlActions.Controls.Add(this.btnAdd);
        this.pnlActions.Controls.Add(this.btnEdit);
        this.pnlActions.Controls.Add(this.btnDelete);
        this.pnlActions.Controls.Add(this.btnRefresh);
        this.pnlActions.Controls.Add(this.lblSearch);
        this.pnlActions.Controls.Add(this.txtSearch);
        this.pnlActions.Controls.Add(this.btnSearch);
        this.pnlActions.Location = new System.Drawing.Point(20, 250);
        this.pnlActions.Name = "pnlActions";
        this.pnlActions.Size = new System.Drawing.Size(960, 50);
        this.pnlActions.TabIndex = 2;
        // 
        // btnAdd
        // 
        this.btnAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
        this.btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnAdd.FlatAppearance.BorderSize = 0;
        this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnAdd.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.btnAdd.ForeColor = System.Drawing.Color.White;
        this.btnAdd.Location = new System.Drawing.Point(0, 6);
        this.btnAdd.Name = "btnAdd";
        this.btnAdd.Size = new System.Drawing.Size(100, 38);
        this.btnAdd.TabIndex = 0;
        this.btnAdd.Text = "Thêm";
        this.btnAdd.UseVisualStyleBackColor = false;
        this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
        // 
        // btnEdit
        // 
        this.btnEdit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(156)))), ((int)(((byte)(18)))));
        this.btnEdit.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnEdit.FlatAppearance.BorderSize = 0;
        this.btnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnEdit.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.btnEdit.ForeColor = System.Drawing.Color.White;
        this.btnEdit.Location = new System.Drawing.Point(110, 6);
        this.btnEdit.Name = "btnEdit";
        this.btnEdit.Size = new System.Drawing.Size(100, 38);
        this.btnEdit.TabIndex = 1;
        this.btnEdit.Text = "Sửa";
        this.btnEdit.UseVisualStyleBackColor = false;
        this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
        // 
        // btnDelete
        // 
        this.btnDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
        this.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnDelete.FlatAppearance.BorderSize = 0;
        this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnDelete.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.btnDelete.ForeColor = System.Drawing.Color.White;
        this.btnDelete.Location = new System.Drawing.Point(220, 6);
        this.btnDelete.Name = "btnDelete";
        this.btnDelete.Size = new System.Drawing.Size(100, 38);
        this.btnDelete.TabIndex = 2;
        this.btnDelete.Text = "Xóa";
        this.btnDelete.UseVisualStyleBackColor = false;
        this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
        // 
        // btnRefresh
        // 
        this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(140)))), ((int)(((byte)(141)))));
        this.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnRefresh.FlatAppearance.BorderSize = 0;
        this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.btnRefresh.ForeColor = System.Drawing.Color.White;
        this.btnRefresh.Location = new System.Drawing.Point(330, 6);
        this.btnRefresh.Name = "btnRefresh";
        this.btnRefresh.Size = new System.Drawing.Size(100, 38);
        this.btnRefresh.TabIndex = 3;
        this.btnRefresh.Text = "Làm mới";
        this.btnRefresh.UseVisualStyleBackColor = false;
        this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
        // 
        // lblSearch
        // 
        this.lblSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
        this.lblSearch.AutoSize = true;
        this.lblSearch.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblSearch.Location = new System.Drawing.Point(500, 15);
        this.lblSearch.Name = "lblSearch";
        this.lblSearch.Size = new System.Drawing.Size(66, 19);
        this.lblSearch.TabIndex = 4;
        this.lblSearch.Text = "Từ khóa:";
        // 
        // txtSearch
        // 
        this.txtSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
        this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.txtSearch.Location = new System.Drawing.Point(575, 12);
        this.txtSearch.Name = "txtSearch";
        this.txtSearch.Size = new System.Drawing.Size(235, 25);
        this.txtSearch.TabIndex = 5;
        this.txtSearch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtSearch_KeyDown);
        // 
        // btnSearch
        // 
        this.btnSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
        this.btnSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
        this.btnSearch.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnSearch.FlatAppearance.BorderSize = 0;
        this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnSearch.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.btnSearch.ForeColor = System.Drawing.Color.White;
        this.btnSearch.Location = new System.Drawing.Point(820, 6);
        this.btnSearch.Name = "btnSearch";
        this.btnSearch.Size = new System.Drawing.Size(120, 38);
        this.btnSearch.TabIndex = 6;
        this.btnSearch.Text = "Tìm kiếm";
        this.btnSearch.UseVisualStyleBackColor = false;
        this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
        // 
        // dgvDrivers
        // 
        this.dgvDrivers.AllowUserToAddRows = false;
        this.dgvDrivers.AllowUserToDeleteRows = false;
        this.dgvDrivers.AllowUserToResizeRows = false;
        this.dgvDrivers.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
        | System.Windows.Forms.AnchorStyles.Left) 
        | System.Windows.Forms.AnchorStyles.Right)));
        this.dgvDrivers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this.dgvDrivers.BackgroundColor = System.Drawing.Color.White;
        this.dgvDrivers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        this.dgvDrivers.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
        this.colDriverId,
        this.colFullName,
        this.colPhoneNumber,
        this.colLicenseNumber,
        this.colStatus});
        this.dgvDrivers.Location = new System.Drawing.Point(20, 310);
        this.dgvDrivers.MultiSelect = false;
        this.dgvDrivers.Name = "dgvDrivers";
        this.dgvDrivers.ReadOnly = true;
        this.dgvDrivers.RowHeadersVisible = false;
        this.dgvDrivers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.dgvDrivers.Size = new System.Drawing.Size(960, 330);
        this.dgvDrivers.TabIndex = 3;
        this.dgvDrivers.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDrivers_CellClick);
        this.dgvDrivers.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvDrivers_CellFormatting);
        // 
        // colDriverId
        // 
        this.colDriverId.FillWeight = 15F;
        this.colDriverId.HeaderText = "Mã TX";
        this.colDriverId.Name = "colDriverId";
        this.colDriverId.ReadOnly = true;
        // 
        // colFullName
        // 
        this.colFullName.FillWeight = 30F;
        this.colFullName.HeaderText = "Họ và tên";
        this.colFullName.Name = "colFullName";
        this.colFullName.ReadOnly = true;
        // 
        // colPhoneNumber
        // 
        this.colPhoneNumber.FillWeight = 18F;
        this.colPhoneNumber.HeaderText = "SĐT";
        this.colPhoneNumber.Name = "colPhoneNumber";
        this.colPhoneNumber.ReadOnly = true;
        // 
        // colLicenseNumber
        // 
        this.colLicenseNumber.FillWeight = 20F;
        this.colLicenseNumber.HeaderText = "Số bằng lái";
        this.colLicenseNumber.Name = "colLicenseNumber";
        this.colLicenseNumber.ReadOnly = true;
        // 
        // colStatus
        // 
        this.colStatus.FillWeight = 17F;
        this.colStatus.HeaderText = "Trạng thái";
        this.colStatus.Name = "colStatus";
        this.colStatus.ReadOnly = true;
        // 
        // FrmDriver
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.White;
        this.ClientSize = new System.Drawing.Size(1000, 660);
        this.Controls.Add(this.dgvDrivers);
        this.Controls.Add(this.pnlActions);
        this.Controls.Add(this.grpDriverInfo);
        this.Controls.Add(this.pnlHeader);
        this.MinimumSize = new System.Drawing.Size(1016, 699);
        this.Name = "FrmDriver";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Quản lý tài xế";
        this.Load += new System.EventHandler(this.FrmDriver_Load);
        this.pnlHeader.ResumeLayout(false);
        this.grpDriverInfo.ResumeLayout(false);
        this.grpDriverInfo.PerformLayout();
        this.pnlActions.ResumeLayout(false);
        this.pnlActions.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvDrivers)).EndInit();
        this.ResumeLayout(false);

    }

    #endregion

    private System.Windows.Forms.Panel pnlHeader;
    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.GroupBox grpDriverInfo;
    private System.Windows.Forms.Label lblDriverId;
    private System.Windows.Forms.TextBox txtDriverId;
    private System.Windows.Forms.Label lblFullName;
    private System.Windows.Forms.TextBox txtFullName;
    private System.Windows.Forms.Label lblPhoneNumber;
    private System.Windows.Forms.TextBox txtPhoneNumber;
    private System.Windows.Forms.Label lblLicenseNumber;
    private System.Windows.Forms.TextBox txtLicenseNumber;
    private System.Windows.Forms.Label lblStatus;
    private System.Windows.Forms.CheckBox chkIsActive;
    private System.Windows.Forms.Panel pnlActions;
    private System.Windows.Forms.Button btnAdd;
    private System.Windows.Forms.Button btnEdit;
    private System.Windows.Forms.Button btnDelete;
    private System.Windows.Forms.Button btnRefresh;
    private System.Windows.Forms.Label lblSearch;
    private System.Windows.Forms.TextBox txtSearch;
    private System.Windows.Forms.Button btnSearch;
    private System.Windows.Forms.DataGridView dgvDrivers;
    private System.Windows.Forms.DataGridViewTextBoxColumn colDriverId;
    private System.Windows.Forms.DataGridViewTextBoxColumn colFullName;
    private System.Windows.Forms.DataGridViewTextBoxColumn colPhoneNumber;
    private System.Windows.Forms.DataGridViewTextBoxColumn colLicenseNumber;
    private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
}
