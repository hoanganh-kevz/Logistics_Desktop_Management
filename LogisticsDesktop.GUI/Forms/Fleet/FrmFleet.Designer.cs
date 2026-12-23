#nullable enable

namespace LogisticsDesktop.GUI.Forms;

partial class FrmFleet
{
    private System.ComponentModel.IContainer? components = null;
    private TabControl tabMain = null!;
    private TabPage tabVehicles = null!;
    private TabPage tabAssignments = null!;
    private TabPage tabMaintenance = null!;
    private TableLayoutPanel layoutVehicles = null!;
    private TableLayoutPanel layoutAssignments = null!;
    private TableLayoutPanel layoutMaintenance = null!;
    private Panel panelVehicleEditor = null!;
    private Panel panelAssignmentEditor = null!;
    private Panel panelMaintenanceEditor = null!;
    private TextBox txtVehicleSearch = null!;
    private Button btnVehicleSearch = null!;
    private Button btnVehicleRefresh = null!;
    private TextBox txtVehicleId = null!;
    private TextBox txtVehicleCode = null!;
    private TextBox txtLicensePlate = null!;
    private ComboBox cboVehicleType = null!;
    private TextBox txtMakeModel = null!;
    private NumericUpDown numCapacity = null!;
    private NumericUpDown numOdometer = null!;
    private ComboBox cboVehicleStatus = null!;
    private TextBox txtVehicleNotes = null!;
    private Button btnVehicleAdd = null!;
    private Button btnVehicleUpdate = null!;
    private Button btnVehicleClear = null!;
    private ComboBox cboAssignmentVehicle = null!;
    private ComboBox cboAssignmentDriver = null!;
    private TextBox txtAssignmentNote = null!;
    private Button btnAssignDriver = null!;
    private Button btnReleaseAssignment = null!;
    private CheckBox chkShowAssignmentHistory = null!;
    private ComboBox cboMaintenanceVehicle = null!;
    private ComboBox cboMaintenanceType = null!;
    private ComboBox cboMaintenanceStatus = null!;
    private DateTimePicker dtpServiceDate = null!;
    private DateTimePicker dtpNextServiceDate = null!;
    private NumericUpDown numMaintenanceOdometer = null!;
    private NumericUpDown numMaintenanceCost = null!;
    private TextBox txtMaintenanceDescription = null!;
    private TextBox txtMaintenanceNote = null!;
    private Button btnMaintenanceAdd = null!;
    private Button btnMaintenanceComplete = null!;
    private Button btnMaintenanceRefresh = null!;
    private DataGridView dgvVehicles = null!;
    private DataGridView dgvAssignments = null!;
    private DataGridView dgvMaintenance = null!;
    private DataGridViewTextBoxColumn colVehicleId = null!;
    private DataGridViewTextBoxColumn colVehicleCode = null!;
    private DataGridViewTextBoxColumn colLicensePlate = null!;
    private DataGridViewTextBoxColumn colVehicleType = null!;
    private DataGridViewTextBoxColumn colMakeModel = null!;
    private DataGridViewTextBoxColumn colCapacity = null!;
    private DataGridViewTextBoxColumn colOdometer = null!;
    private DataGridViewTextBoxColumn colVehicleStatus = null!;
    private DataGridViewTextBoxColumn colCurrentDriver = null!;
    private DataGridViewTextBoxColumn colAssignmentVehicle = null!;
    private DataGridViewTextBoxColumn colAssignmentPlate = null!;
    private DataGridViewTextBoxColumn colAssignmentDriver = null!;
    private DataGridViewTextBoxColumn colAssignedAt = null!;
    private DataGridViewTextBoxColumn colAssignedBy = null!;
    private DataGridViewTextBoxColumn colAssignmentStatus = null!;
    private DataGridViewTextBoxColumn colReleasedAt = null!;
    private DataGridViewTextBoxColumn colMaintenanceVehicle = null!;
    private DataGridViewTextBoxColumn colMaintenancePlate = null!;
    private DataGridViewTextBoxColumn colMaintenanceType = null!;
    private DataGridViewTextBoxColumn colMaintenanceDescription = null!;
    private DataGridViewTextBoxColumn colServiceDate = null!;
    private DataGridViewTextBoxColumn colMaintenanceOdometer = null!;
    private DataGridViewTextBoxColumn colMaintenanceCost = null!;
    private DataGridViewTextBoxColumn colNextServiceDate = null!;
    private DataGridViewTextBoxColumn colMaintenanceStatus = null!;
    private DataGridViewTextBoxColumn colMaintenanceRecordedBy = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle105 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle106 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle107 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle108 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle109 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle110 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle111 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle112 = new System.Windows.Forms.DataGridViewCellStyle();
            this.tabMain = new System.Windows.Forms.TabControl();
            this.tabVehicles = new System.Windows.Forms.TabPage();
            this.layoutVehicles = new System.Windows.Forms.TableLayoutPanel();
            this.panelVehicleEditor = new System.Windows.Forms.Panel();
            this.txtVehicleSearch = new System.Windows.Forms.TextBox();
            this.btnVehicleSearch = new System.Windows.Forms.Button();
            this.btnVehicleRefresh = new System.Windows.Forms.Button();
            this.txtVehicleId = new System.Windows.Forms.TextBox();
            this.txtVehicleCode = new System.Windows.Forms.TextBox();
            this.txtLicensePlate = new System.Windows.Forms.TextBox();
            this.cboVehicleType = new System.Windows.Forms.ComboBox();
            this.txtMakeModel = new System.Windows.Forms.TextBox();
            this.numCapacity = new System.Windows.Forms.NumericUpDown();
            this.numOdometer = new System.Windows.Forms.NumericUpDown();
            this.cboVehicleStatus = new System.Windows.Forms.ComboBox();
            this.txtVehicleNotes = new System.Windows.Forms.TextBox();
            this.btnVehicleAdd = new System.Windows.Forms.Button();
            this.btnVehicleUpdate = new System.Windows.Forms.Button();
            this.btnVehicleClear = new System.Windows.Forms.Button();
            this.lblVehicleSearch = new System.Windows.Forms.Label();
            this.lblVehicleId = new System.Windows.Forms.Label();
            this.lblVehicleCode = new System.Windows.Forms.Label();
            this.lblLicensePlate = new System.Windows.Forms.Label();
            this.lblVehicleType = new System.Windows.Forms.Label();
            this.lblMakeModel = new System.Windows.Forms.Label();
            this.lblCapacity = new System.Windows.Forms.Label();
            this.lblOdometer = new System.Windows.Forms.Label();
            this.lblVehicleStatus = new System.Windows.Forms.Label();
            this.lblVehicleNotes = new System.Windows.Forms.Label();
            this.dgvVehicles = new System.Windows.Forms.DataGridView();
            this.colVehicleId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVehicleCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLicensePlate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVehicleType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMakeModel = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCapacity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOdometer = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVehicleStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCurrentDriver = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tabAssignments = new System.Windows.Forms.TabPage();
            this.layoutAssignments = new System.Windows.Forms.TableLayoutPanel();
            this.panelAssignmentEditor = new System.Windows.Forms.Panel();
            this.lblAssignmentVehicle = new System.Windows.Forms.Label();
            this.cboAssignmentVehicle = new System.Windows.Forms.ComboBox();
            this.lblAssignmentDriver = new System.Windows.Forms.Label();
            this.cboAssignmentDriver = new System.Windows.Forms.ComboBox();
            this.lblAssignmentNote = new System.Windows.Forms.Label();
            this.txtAssignmentNote = new System.Windows.Forms.TextBox();
            this.btnAssignDriver = new System.Windows.Forms.Button();
            this.btnReleaseAssignment = new System.Windows.Forms.Button();
            this.chkShowAssignmentHistory = new System.Windows.Forms.CheckBox();
            this.dgvAssignments = new System.Windows.Forms.DataGridView();
            this.colAssignmentVehicle = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAssignmentPlate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAssignmentDriver = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAssignedAt = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAssignedBy = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAssignmentStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colReleasedAt = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tabMaintenance = new System.Windows.Forms.TabPage();
            this.layoutMaintenance = new System.Windows.Forms.TableLayoutPanel();
            this.panelMaintenanceEditor = new System.Windows.Forms.Panel();
            this.lblMaintenanceVehicle = new System.Windows.Forms.Label();
            this.cboMaintenanceVehicle = new System.Windows.Forms.ComboBox();
            this.lblMaintenanceType = new System.Windows.Forms.Label();
            this.cboMaintenanceType = new System.Windows.Forms.ComboBox();
            this.lblMaintenanceStatus = new System.Windows.Forms.Label();
            this.cboMaintenanceStatus = new System.Windows.Forms.ComboBox();
            this.lblServiceDate = new System.Windows.Forms.Label();
            this.dtpServiceDate = new System.Windows.Forms.DateTimePicker();
            this.lblNextServiceDate = new System.Windows.Forms.Label();
            this.dtpNextServiceDate = new System.Windows.Forms.DateTimePicker();
            this.lblMaintenanceOdometer = new System.Windows.Forms.Label();
            this.numMaintenanceOdometer = new System.Windows.Forms.NumericUpDown();
            this.lblMaintenanceDescription = new System.Windows.Forms.Label();
            this.txtMaintenanceDescription = new System.Windows.Forms.TextBox();
            this.lblMaintenanceCost = new System.Windows.Forms.Label();
            this.numMaintenanceCost = new System.Windows.Forms.NumericUpDown();
            this.lblMaintenanceNote = new System.Windows.Forms.Label();
            this.txtMaintenanceNote = new System.Windows.Forms.TextBox();
            this.btnMaintenanceAdd = new System.Windows.Forms.Button();
            this.btnMaintenanceComplete = new System.Windows.Forms.Button();
            this.btnMaintenanceRefresh = new System.Windows.Forms.Button();
            this.dgvMaintenance = new System.Windows.Forms.DataGridView();
            this.colMaintenanceVehicle = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMaintenancePlate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMaintenanceType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMaintenanceDescription = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colServiceDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMaintenanceOdometer = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMaintenanceCost = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNextServiceDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMaintenanceStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMaintenanceRecordedBy = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tabMain.SuspendLayout();
            this.tabVehicles.SuspendLayout();
            this.layoutVehicles.SuspendLayout();
            this.panelVehicleEditor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCapacity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numOdometer)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVehicles)).BeginInit();
            this.tabAssignments.SuspendLayout();
            this.layoutAssignments.SuspendLayout();
            this.panelAssignmentEditor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAssignments)).BeginInit();
            this.tabMaintenance.SuspendLayout();
            this.layoutMaintenance.SuspendLayout();
            this.panelMaintenanceEditor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numMaintenanceOdometer)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMaintenanceCost)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMaintenance)).BeginInit();
            this.SuspendLayout();
            // 
            // tabMain
            // 
            this.tabMain.Controls.Add(this.tabVehicles);
            this.tabMain.Controls.Add(this.tabAssignments);
            this.tabMain.Controls.Add(this.tabMaintenance);
            this.tabMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabMain.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.tabMain.Location = new System.Drawing.Point(0, 0);
            this.tabMain.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tabMain.Name = "tabMain";
            this.tabMain.SelectedIndex = 0;
            this.tabMain.Size = new System.Drawing.Size(986, 468);
            this.tabMain.TabIndex = 0;
            // 
            // tabVehicles
            // 
            this.tabVehicles.Controls.Add(this.layoutVehicles);
            this.tabVehicles.Location = new System.Drawing.Point(4, 26);
            this.tabVehicles.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tabVehicles.Name = "tabVehicles";
            this.tabVehicles.Padding = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.tabVehicles.Size = new System.Drawing.Size(978, 438);
            this.tabVehicles.TabIndex = 0;
            this.tabVehicles.Text = "Phương tiện";
            this.tabVehicles.UseVisualStyleBackColor = true;
            // 
            // layoutVehicles
            // 
            this.layoutVehicles.ColumnCount = 1;
            this.layoutVehicles.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutVehicles.Controls.Add(this.panelVehicleEditor, 0, 0);
            this.layoutVehicles.Controls.Add(this.dgvVehicles, 0, 1);
            this.layoutVehicles.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutVehicles.Location = new System.Drawing.Point(6, 5);
            this.layoutVehicles.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.layoutVehicles.Name = "layoutVehicles";
            this.layoutVehicles.RowCount = 2;
            this.layoutVehicles.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 133F));
            this.layoutVehicles.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutVehicles.Size = new System.Drawing.Size(966, 428);
            this.layoutVehicles.TabIndex = 0;
            // 
            // panelVehicleEditor
            // 
            this.panelVehicleEditor.Controls.Add(this.txtVehicleSearch);
            this.panelVehicleEditor.Controls.Add(this.btnVehicleSearch);
            this.panelVehicleEditor.Controls.Add(this.btnVehicleRefresh);
            this.panelVehicleEditor.Controls.Add(this.txtVehicleId);
            this.panelVehicleEditor.Controls.Add(this.txtVehicleCode);
            this.panelVehicleEditor.Controls.Add(this.txtLicensePlate);
            this.panelVehicleEditor.Controls.Add(this.cboVehicleType);
            this.panelVehicleEditor.Controls.Add(this.txtMakeModel);
            this.panelVehicleEditor.Controls.Add(this.numCapacity);
            this.panelVehicleEditor.Controls.Add(this.numOdometer);
            this.panelVehicleEditor.Controls.Add(this.cboVehicleStatus);
            this.panelVehicleEditor.Controls.Add(this.txtVehicleNotes);
            this.panelVehicleEditor.Controls.Add(this.btnVehicleAdd);
            this.panelVehicleEditor.Controls.Add(this.btnVehicleUpdate);
            this.panelVehicleEditor.Controls.Add(this.btnVehicleClear);
            this.panelVehicleEditor.Controls.Add(this.lblVehicleSearch);
            this.panelVehicleEditor.Controls.Add(this.lblVehicleId);
            this.panelVehicleEditor.Controls.Add(this.lblVehicleCode);
            this.panelVehicleEditor.Controls.Add(this.lblLicensePlate);
            this.panelVehicleEditor.Controls.Add(this.lblVehicleType);
            this.panelVehicleEditor.Controls.Add(this.lblMakeModel);
            this.panelVehicleEditor.Controls.Add(this.lblCapacity);
            this.panelVehicleEditor.Controls.Add(this.lblOdometer);
            this.panelVehicleEditor.Controls.Add(this.lblVehicleStatus);
            this.panelVehicleEditor.Controls.Add(this.lblVehicleNotes);
            this.panelVehicleEditor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelVehicleEditor.Location = new System.Drawing.Point(2, 2);
            this.panelVehicleEditor.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panelVehicleEditor.Name = "panelVehicleEditor";
            this.panelVehicleEditor.Size = new System.Drawing.Size(962, 129);
            this.panelVehicleEditor.TabIndex = 0;
            // 
            // txtVehicleSearch
            // 
            this.txtVehicleSearch.Location = new System.Drawing.Point(209, 1);
            this.txtVehicleSearch.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtVehicleSearch.Name = "txtVehicleSearch";
            this.txtVehicleSearch.Size = new System.Drawing.Size(221, 25);
            this.txtVehicleSearch.TabIndex = 0;
            // 
            // btnVehicleSearch
            // 
            this.btnVehicleSearch.Location = new System.Drawing.Point(442, 0);
            this.btnVehicleSearch.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnVehicleSearch.Name = "btnVehicleSearch";
            this.btnVehicleSearch.Size = new System.Drawing.Size(140, 25);
            this.btnVehicleSearch.TabIndex = 1;
            this.btnVehicleSearch.Text = "Tìm kiếm";
            this.btnVehicleSearch.Click += new System.EventHandler(this.btnVehicleSearch_Click);
            // 
            // btnVehicleRefresh
            // 
            this.btnVehicleRefresh.Location = new System.Drawing.Point(590, -1);
            this.btnVehicleRefresh.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnVehicleRefresh.Name = "btnVehicleRefresh";
            this.btnVehicleRefresh.Size = new System.Drawing.Size(101, 28);
            this.btnVehicleRefresh.TabIndex = 2;
            this.btnVehicleRefresh.Text = "Làm mới";
            this.btnVehicleRefresh.Click += new System.EventHandler(this.btnVehicleRefresh_Click);
            // 
            // txtVehicleId
            // 
            this.txtVehicleId.Location = new System.Drawing.Point(12, 55);
            this.txtVehicleId.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtVehicleId.Name = "txtVehicleId";
            this.txtVehicleId.ReadOnly = true;
            this.txtVehicleId.Size = new System.Drawing.Size(54, 25);
            this.txtVehicleId.TabIndex = 3;
            // 
            // txtVehicleCode
            // 
            this.txtVehicleCode.Location = new System.Drawing.Point(74, 55);
            this.txtVehicleCode.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtVehicleCode.Name = "txtVehicleCode";
            this.txtVehicleCode.Size = new System.Drawing.Size(110, 25);
            this.txtVehicleCode.TabIndex = 4;
            // 
            // txtLicensePlate
            // 
            this.txtLicensePlate.Location = new System.Drawing.Point(191, 55);
            this.txtLicensePlate.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtLicensePlate.Name = "txtLicensePlate";
            this.txtLicensePlate.Size = new System.Drawing.Size(110, 25);
            this.txtLicensePlate.TabIndex = 5;
            // 
            // cboVehicleType
            // 
            this.cboVehicleType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboVehicleType.Location = new System.Drawing.Point(309, 55);
            this.cboVehicleType.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cboVehicleType.Name = "cboVehicleType";
            this.cboVehicleType.Size = new System.Drawing.Size(121, 25);
            this.cboVehicleType.TabIndex = 6;
            // 
            // txtMakeModel
            // 
            this.txtMakeModel.Location = new System.Drawing.Point(438, 55);
            this.txtMakeModel.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtMakeModel.Name = "txtMakeModel";
            this.txtMakeModel.Size = new System.Drawing.Size(144, 25);
            this.txtMakeModel.TabIndex = 7;
            // 
            // numCapacity
            // 
            this.numCapacity.DecimalPlaces = 3;
            this.numCapacity.Location = new System.Drawing.Point(590, 55);
            this.numCapacity.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.numCapacity.Maximum = new decimal(new int[] {
            -727379969,
            232,
            0,
            196608});
            this.numCapacity.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            196608});
            this.numCapacity.Name = "numCapacity";
            this.numCapacity.Size = new System.Drawing.Size(101, 25);
            this.numCapacity.TabIndex = 8;
            this.numCapacity.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // numOdometer
            // 
            this.numOdometer.DecimalPlaces = 2;
            this.numOdometer.Location = new System.Drawing.Point(700, 55);
            this.numOdometer.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.numOdometer.Maximum = new decimal(new int[] {
            -727379969,
            232,
            0,
            131072});
            this.numOdometer.Name = "numOdometer";
            this.numOdometer.Size = new System.Drawing.Size(105, 25);
            this.numOdometer.TabIndex = 9;
            // 
            // cboVehicleStatus
            // 
            this.cboVehicleStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboVehicleStatus.Location = new System.Drawing.Point(814, 55);
            this.cboVehicleStatus.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cboVehicleStatus.Name = "cboVehicleStatus";
            this.cboVehicleStatus.Size = new System.Drawing.Size(125, 25);
            this.cboVehicleStatus.TabIndex = 10;
            // 
            // txtVehicleNotes
            // 
            this.txtVehicleNotes.Location = new System.Drawing.Point(12, 102);
            this.txtVehicleNotes.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtVehicleNotes.Name = "txtVehicleNotes";
            this.txtVehicleNotes.Size = new System.Drawing.Size(418, 25);
            this.txtVehicleNotes.TabIndex = 11;
            // 
            // btnVehicleAdd
            // 
            this.btnVehicleAdd.Location = new System.Drawing.Point(440, 101);
            this.btnVehicleAdd.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnVehicleAdd.Name = "btnVehicleAdd";
            this.btnVehicleAdd.Size = new System.Drawing.Size(140, 25);
            this.btnVehicleAdd.TabIndex = 12;
            this.btnVehicleAdd.Text = "Thêm phương tiện";
            this.btnVehicleAdd.Click += new System.EventHandler(this.btnVehicleAdd_Click);
            // 
            // btnVehicleUpdate
            // 
            this.btnVehicleUpdate.Location = new System.Drawing.Point(590, 101);
            this.btnVehicleUpdate.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnVehicleUpdate.Name = "btnVehicleUpdate";
            this.btnVehicleUpdate.Size = new System.Drawing.Size(101, 25);
            this.btnVehicleUpdate.TabIndex = 13;
            this.btnVehicleUpdate.Text = "Cập nhật";
            this.btnVehicleUpdate.Click += new System.EventHandler(this.btnVehicleUpdate_Click);
            // 
            // btnVehicleClear
            // 
            this.btnVehicleClear.Location = new System.Drawing.Point(700, 101);
            this.btnVehicleClear.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnVehicleClear.Name = "btnVehicleClear";
            this.btnVehicleClear.Size = new System.Drawing.Size(105, 25);
            this.btnVehicleClear.TabIndex = 14;
            this.btnVehicleClear.Text = "Xóa nhập";
            this.btnVehicleClear.Click += new System.EventHandler(this.btnVehicleClear_Click);
            // 
            // lblVehicleSearch
            // 
            this.lblVehicleSearch.AutoSize = true;
            this.lblVehicleSearch.Location = new System.Drawing.Point(12, 5);
            this.lblVehicleSearch.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblVehicleSearch.Name = "lblVehicleSearch";
            this.lblVehicleSearch.Size = new System.Drawing.Size(193, 19);
            this.lblVehicleSearch.TabIndex = 15;
            this.lblVehicleSearch.Text = "Tìm xe theo mã, biển số, tài xế";
            // 
            // lblVehicleId
            // 
            this.lblVehicleId.Location = new System.Drawing.Point(12, 32);
            this.lblVehicleId.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblVehicleId.Name = "lblVehicleId";
            this.lblVehicleId.Size = new System.Drawing.Size(52, 21);
            this.lblVehicleId.TabIndex = 16;
            this.lblVehicleId.Text = "ID";
            // 
            // lblVehicleCode
            // 
            this.lblVehicleCode.Location = new System.Drawing.Point(75, 32);
            this.lblVehicleCode.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblVehicleCode.Name = "lblVehicleCode";
            this.lblVehicleCode.Size = new System.Drawing.Size(109, 21);
            this.lblVehicleCode.TabIndex = 17;
            this.lblVehicleCode.Text = "Mã phương tiện";
            // 
            // lblLicensePlate
            // 
            this.lblLicensePlate.Location = new System.Drawing.Point(192, 32);
            this.lblLicensePlate.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblLicensePlate.Name = "lblLicensePlate";
            this.lblLicensePlate.Size = new System.Drawing.Size(109, 21);
            this.lblLicensePlate.TabIndex = 18;
            this.lblLicensePlate.Text = "Biển số xe";
            // 
            // lblVehicleType
            // 
            this.lblVehicleType.Location = new System.Drawing.Point(310, 32);
            this.lblVehicleType.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblVehicleType.Name = "lblVehicleType";
            this.lblVehicleType.Size = new System.Drawing.Size(120, 21);
            this.lblVehicleType.TabIndex = 19;
            this.lblVehicleType.Text = "Loại xe";
            // 
            // lblMakeModel
            // 
            this.lblMakeModel.Location = new System.Drawing.Point(438, 32);
            this.lblMakeModel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblMakeModel.Name = "lblMakeModel";
            this.lblMakeModel.Size = new System.Drawing.Size(142, 21);
            this.lblMakeModel.TabIndex = 20;
            this.lblMakeModel.Text = "Hãng / mẫu xe";
            // 
            // lblCapacity
            // 
            this.lblCapacity.Location = new System.Drawing.Point(590, 32);
            this.lblCapacity.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblCapacity.Name = "lblCapacity";
            this.lblCapacity.Size = new System.Drawing.Size(101, 21);
            this.lblCapacity.TabIndex = 21;
            this.lblCapacity.Text = "Tải trọng (kg)";
            // 
            // lblOdometer
            // 
            this.lblOdometer.Location = new System.Drawing.Point(700, 32);
            this.lblOdometer.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblOdometer.Name = "lblOdometer";
            this.lblOdometer.Size = new System.Drawing.Size(105, 21);
            this.lblOdometer.TabIndex = 22;
            this.lblOdometer.Text = "Số km đã đi";
            // 
            // lblVehicleStatus
            // 
            this.lblVehicleStatus.Location = new System.Drawing.Point(814, 32);
            this.lblVehicleStatus.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblVehicleStatus.Name = "lblVehicleStatus";
            this.lblVehicleStatus.Size = new System.Drawing.Size(124, 21);
            this.lblVehicleStatus.TabIndex = 23;
            this.lblVehicleStatus.Text = "Trạng thái";
            // 
            // lblVehicleNotes
            // 
            this.lblVehicleNotes.Location = new System.Drawing.Point(12, 82);
            this.lblVehicleNotes.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblVehicleNotes.Name = "lblVehicleNotes";
            this.lblVehicleNotes.Size = new System.Drawing.Size(225, 27);
            this.lblVehicleNotes.TabIndex = 24;
            this.lblVehicleNotes.Text = "Ghi chú";
            // 
            // dgvVehicles
            // 
            this.dgvVehicles.AllowUserToAddRows = false;
            this.dgvVehicles.AllowUserToDeleteRows = false;
            this.dgvVehicles.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvVehicles.BackgroundColor = System.Drawing.Color.White;
            this.dgvVehicles.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvVehicles.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colVehicleId,
            this.colVehicleCode,
            this.colLicensePlate,
            this.colVehicleType,
            this.colMakeModel,
            this.colCapacity,
            this.colOdometer,
            this.colVehicleStatus,
            this.colCurrentDriver});
            this.dgvVehicles.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvVehicles.Location = new System.Drawing.Point(2, 135);
            this.dgvVehicles.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dgvVehicles.Name = "dgvVehicles";
            this.dgvVehicles.Size = new System.Drawing.Size(962, 291);
            this.dgvVehicles.TabIndex = 1;
            this.dgvVehicles.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvVehicles_CellClick);
            // 
            // colVehicleId
            // 
            this.colVehicleId.HeaderText = "ID";
            this.colVehicleId.Name = "colVehicleId";
            // 
            // colVehicleCode
            // 
            this.colVehicleCode.HeaderText = "Mã xe";
            this.colVehicleCode.Name = "colVehicleCode";
            // 
            // colLicensePlate
            // 
            this.colLicensePlate.HeaderText = "Biển số";
            this.colLicensePlate.Name = "colLicensePlate";
            // 
            // colVehicleType
            // 
            this.colVehicleType.HeaderText = "Loại xe";
            this.colVehicleType.Name = "colVehicleType";
            // 
            // colMakeModel
            // 
            this.colMakeModel.HeaderText = "Hãng / mẫu";
            this.colMakeModel.Name = "colMakeModel";
            // 
            // colCapacity
            // 
            dataGridViewCellStyle105.Format = "N3";
            this.colCapacity.DefaultCellStyle = dataGridViewCellStyle105;
            this.colCapacity.HeaderText = "Tải trọng (kg)";
            this.colCapacity.Name = "colCapacity";
            // 
            // colOdometer
            // 
            dataGridViewCellStyle106.Format = "N2";
            this.colOdometer.DefaultCellStyle = dataGridViewCellStyle106;
            this.colOdometer.HeaderText = "Số km";
            this.colOdometer.Name = "colOdometer";
            // 
            // colVehicleStatus
            // 
            this.colVehicleStatus.HeaderText = "Trạng thái";
            this.colVehicleStatus.Name = "colVehicleStatus";
            // 
            // colCurrentDriver
            // 
            this.colCurrentDriver.HeaderText = "Tài xế hiện tại";
            this.colCurrentDriver.Name = "colCurrentDriver";
            // 
            // tabAssignments
            // 
            this.tabAssignments.Controls.Add(this.layoutAssignments);
            this.tabAssignments.Location = new System.Drawing.Point(4, 26);
            this.tabAssignments.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tabAssignments.Name = "tabAssignments";
            this.tabAssignments.Padding = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.tabAssignments.Size = new System.Drawing.Size(1015, 438);
            this.tabAssignments.TabIndex = 1;
            this.tabAssignments.Text = "Phân công tài xế";
            this.tabAssignments.UseVisualStyleBackColor = true;
            // 
            // layoutAssignments
            // 
            this.layoutAssignments.ColumnCount = 1;
            this.layoutAssignments.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutAssignments.Controls.Add(this.panelAssignmentEditor, 0, 0);
            this.layoutAssignments.Controls.Add(this.dgvAssignments, 0, 1);
            this.layoutAssignments.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutAssignments.Location = new System.Drawing.Point(6, 5);
            this.layoutAssignments.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.layoutAssignments.Name = "layoutAssignments";
            this.layoutAssignments.RowCount = 2;
            this.layoutAssignments.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 94F));
            this.layoutAssignments.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutAssignments.Size = new System.Drawing.Size(1003, 428);
            this.layoutAssignments.TabIndex = 0;
            // 
            // panelAssignmentEditor
            // 
            this.panelAssignmentEditor.Controls.Add(this.lblAssignmentVehicle);
            this.panelAssignmentEditor.Controls.Add(this.cboAssignmentVehicle);
            this.panelAssignmentEditor.Controls.Add(this.lblAssignmentDriver);
            this.panelAssignmentEditor.Controls.Add(this.cboAssignmentDriver);
            this.panelAssignmentEditor.Controls.Add(this.lblAssignmentNote);
            this.panelAssignmentEditor.Controls.Add(this.txtAssignmentNote);
            this.panelAssignmentEditor.Controls.Add(this.btnAssignDriver);
            this.panelAssignmentEditor.Controls.Add(this.btnReleaseAssignment);
            this.panelAssignmentEditor.Controls.Add(this.chkShowAssignmentHistory);
            this.panelAssignmentEditor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelAssignmentEditor.Location = new System.Drawing.Point(2, 2);
            this.panelAssignmentEditor.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panelAssignmentEditor.Name = "panelAssignmentEditor";
            this.panelAssignmentEditor.Size = new System.Drawing.Size(999, 90);
            this.panelAssignmentEditor.TabIndex = 0;
            // 
            // lblAssignmentVehicle
            // 
            this.lblAssignmentVehicle.Location = new System.Drawing.Point(9, 4);
            this.lblAssignmentVehicle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAssignmentVehicle.Name = "lblAssignmentVehicle";
            this.lblAssignmentVehicle.Size = new System.Drawing.Size(158, 22);
            this.lblAssignmentVehicle.TabIndex = 0;
            this.lblAssignmentVehicle.Text = "Phương tiện sẵn sàng";
            // 
            // cboAssignmentVehicle
            // 
            this.cboAssignmentVehicle.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboAssignmentVehicle.Location = new System.Drawing.Point(12, 28);
            this.cboAssignmentVehicle.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cboAssignmentVehicle.Name = "cboAssignmentVehicle";
            this.cboAssignmentVehicle.Size = new System.Drawing.Size(211, 25);
            this.cboAssignmentVehicle.TabIndex = 1;
            // 
            // lblAssignmentDriver
            // 
            this.lblAssignmentDriver.Location = new System.Drawing.Point(236, 6);
            this.lblAssignmentDriver.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAssignmentDriver.Name = "lblAssignmentDriver";
            this.lblAssignmentDriver.Size = new System.Drawing.Size(158, 20);
            this.lblAssignmentDriver.TabIndex = 2;
            this.lblAssignmentDriver.Text = "Tài xế đang hoạt động";
            // 
            // cboAssignmentDriver
            // 
            this.cboAssignmentDriver.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboAssignmentDriver.Location = new System.Drawing.Point(240, 28);
            this.cboAssignmentDriver.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cboAssignmentDriver.Name = "cboAssignmentDriver";
            this.cboAssignmentDriver.Size = new System.Drawing.Size(211, 25);
            this.cboAssignmentDriver.TabIndex = 3;
            // 
            // lblAssignmentNote
            // 
            this.lblAssignmentNote.Location = new System.Drawing.Point(461, 6);
            this.lblAssignmentNote.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAssignmentNote.Name = "lblAssignmentNote";
            this.lblAssignmentNote.Size = new System.Drawing.Size(169, 20);
            this.lblAssignmentNote.TabIndex = 4;
            this.lblAssignmentNote.Text = "Ghi chú phân công / thu hồi";
            // 
            // txtAssignmentNote
            // 
            this.txtAssignmentNote.Location = new System.Drawing.Point(465, 28);
            this.txtAssignmentNote.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtAssignmentNote.Name = "txtAssignmentNote";
            this.txtAssignmentNote.Size = new System.Drawing.Size(248, 25);
            this.txtAssignmentNote.TabIndex = 5;
            // 
            // btnAssignDriver
            // 
            this.btnAssignDriver.Location = new System.Drawing.Point(735, 28);
            this.btnAssignDriver.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnAssignDriver.Name = "btnAssignDriver";
            this.btnAssignDriver.Size = new System.Drawing.Size(93, 27);
            this.btnAssignDriver.TabIndex = 6;
            this.btnAssignDriver.Text = "Phân công xe";
            this.btnAssignDriver.Click += new System.EventHandler(this.btnAssignDriver_Click);
            // 
            // btnReleaseAssignment
            // 
            this.btnReleaseAssignment.Enabled = false;
            this.btnReleaseAssignment.Location = new System.Drawing.Point(850, 28);
            this.btnReleaseAssignment.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnReleaseAssignment.Name = "btnReleaseAssignment";
            this.btnReleaseAssignment.Size = new System.Drawing.Size(135, 27);
            this.btnReleaseAssignment.TabIndex = 7;
            this.btnReleaseAssignment.Text = "Thu hồi phân công";
            this.btnReleaseAssignment.Click += new System.EventHandler(this.btnReleaseAssignment_Click);
            // 
            // chkShowAssignmentHistory
            // 
            this.chkShowAssignmentHistory.AutoSize = true;
            this.chkShowAssignmentHistory.Location = new System.Drawing.Point(12, 57);
            this.chkShowAssignmentHistory.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.chkShowAssignmentHistory.Name = "chkShowAssignmentHistory";
            this.chkShowAssignmentHistory.Size = new System.Drawing.Size(114, 23);
            this.chkShowAssignmentHistory.TabIndex = 8;
            this.chkShowAssignmentHistory.Text = "Xem cả lịch sử";
            this.chkShowAssignmentHistory.CheckedChanged += new System.EventHandler(this.chkShowAssignmentHistory_CheckedChanged);
            // 
            // dgvAssignments
            // 
            this.dgvAssignments.AllowUserToAddRows = false;
            this.dgvAssignments.AllowUserToDeleteRows = false;
            this.dgvAssignments.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAssignments.BackgroundColor = System.Drawing.Color.White;
            this.dgvAssignments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAssignments.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colAssignmentVehicle,
            this.colAssignmentPlate,
            this.colAssignmentDriver,
            this.colAssignedAt,
            this.colAssignedBy,
            this.colAssignmentStatus,
            this.colReleasedAt});
            this.dgvAssignments.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvAssignments.Location = new System.Drawing.Point(2, 96);
            this.dgvAssignments.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dgvAssignments.Name = "dgvAssignments";
            this.dgvAssignments.Size = new System.Drawing.Size(999, 330);
            this.dgvAssignments.TabIndex = 1;
            this.dgvAssignments.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvAssignments_CellClick);
            // 
            // colAssignmentVehicle
            // 
            this.colAssignmentVehicle.HeaderText = "Mã xe";
            this.colAssignmentVehicle.Name = "colAssignmentVehicle";
            // 
            // colAssignmentPlate
            // 
            this.colAssignmentPlate.HeaderText = "Biển số";
            this.colAssignmentPlate.Name = "colAssignmentPlate";
            // 
            // colAssignmentDriver
            // 
            this.colAssignmentDriver.HeaderText = "Tài xế";
            this.colAssignmentDriver.Name = "colAssignmentDriver";
            // 
            // colAssignedAt
            // 
            dataGridViewCellStyle107.Format = "dd/MM/yyyy HH:mm";
            this.colAssignedAt.DefaultCellStyle = dataGridViewCellStyle107;
            this.colAssignedAt.HeaderText = "Thời điểm phân công";
            this.colAssignedAt.Name = "colAssignedAt";
            // 
            // colAssignedBy
            // 
            this.colAssignedBy.HeaderText = "Người phân công";
            this.colAssignedBy.Name = "colAssignedBy";
            // 
            // colAssignmentStatus
            // 
            this.colAssignmentStatus.HeaderText = "Trạng thái";
            this.colAssignmentStatus.Name = "colAssignmentStatus";
            // 
            // colReleasedAt
            // 
            dataGridViewCellStyle108.Format = "dd/MM/yyyy HH:mm";
            this.colReleasedAt.DefaultCellStyle = dataGridViewCellStyle108;
            this.colReleasedAt.HeaderText = "Thời điểm thu hồi";
            this.colReleasedAt.Name = "colReleasedAt";
            // 
            // tabMaintenance
            // 
            this.tabMaintenance.Controls.Add(this.layoutMaintenance);
            this.tabMaintenance.Location = new System.Drawing.Point(4, 26);
            this.tabMaintenance.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tabMaintenance.Name = "tabMaintenance";
            this.tabMaintenance.Padding = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.tabMaintenance.Size = new System.Drawing.Size(978, 438);
            this.tabMaintenance.TabIndex = 2;
            this.tabMaintenance.Text = "Bảo trì";
            this.tabMaintenance.UseVisualStyleBackColor = true;
            // 
            // layoutMaintenance
            // 
            this.layoutMaintenance.ColumnCount = 1;
            this.layoutMaintenance.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutMaintenance.Controls.Add(this.panelMaintenanceEditor, 0, 0);
            this.layoutMaintenance.Controls.Add(this.dgvMaintenance, 0, 1);
            this.layoutMaintenance.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutMaintenance.Location = new System.Drawing.Point(6, 5);
            this.layoutMaintenance.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.layoutMaintenance.Name = "layoutMaintenance";
            this.layoutMaintenance.RowCount = 2;
            this.layoutMaintenance.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 142F));
            this.layoutMaintenance.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutMaintenance.Size = new System.Drawing.Size(966, 428);
            this.layoutMaintenance.TabIndex = 0;
            // 
            // panelMaintenanceEditor
            // 
            this.panelMaintenanceEditor.Controls.Add(this.lblMaintenanceVehicle);
            this.panelMaintenanceEditor.Controls.Add(this.cboMaintenanceVehicle);
            this.panelMaintenanceEditor.Controls.Add(this.lblMaintenanceType);
            this.panelMaintenanceEditor.Controls.Add(this.cboMaintenanceType);
            this.panelMaintenanceEditor.Controls.Add(this.lblMaintenanceStatus);
            this.panelMaintenanceEditor.Controls.Add(this.cboMaintenanceStatus);
            this.panelMaintenanceEditor.Controls.Add(this.lblServiceDate);
            this.panelMaintenanceEditor.Controls.Add(this.dtpServiceDate);
            this.panelMaintenanceEditor.Controls.Add(this.lblNextServiceDate);
            this.panelMaintenanceEditor.Controls.Add(this.dtpNextServiceDate);
            this.panelMaintenanceEditor.Controls.Add(this.lblMaintenanceOdometer);
            this.panelMaintenanceEditor.Controls.Add(this.numMaintenanceOdometer);
            this.panelMaintenanceEditor.Controls.Add(this.lblMaintenanceDescription);
            this.panelMaintenanceEditor.Controls.Add(this.txtMaintenanceDescription);
            this.panelMaintenanceEditor.Controls.Add(this.lblMaintenanceCost);
            this.panelMaintenanceEditor.Controls.Add(this.numMaintenanceCost);
            this.panelMaintenanceEditor.Controls.Add(this.lblMaintenanceNote);
            this.panelMaintenanceEditor.Controls.Add(this.txtMaintenanceNote);
            this.panelMaintenanceEditor.Controls.Add(this.btnMaintenanceAdd);
            this.panelMaintenanceEditor.Controls.Add(this.btnMaintenanceComplete);
            this.panelMaintenanceEditor.Controls.Add(this.btnMaintenanceRefresh);
            this.panelMaintenanceEditor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMaintenanceEditor.Location = new System.Drawing.Point(2, 2);
            this.panelMaintenanceEditor.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panelMaintenanceEditor.Name = "panelMaintenanceEditor";
            this.panelMaintenanceEditor.Size = new System.Drawing.Size(962, 138);
            this.panelMaintenanceEditor.TabIndex = 0;
            // 
            // lblMaintenanceVehicle
            // 
            this.lblMaintenanceVehicle.Location = new System.Drawing.Point(12, 1);
            this.lblMaintenanceVehicle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblMaintenanceVehicle.Name = "lblMaintenanceVehicle";
            this.lblMaintenanceVehicle.Size = new System.Drawing.Size(138, 19);
            this.lblMaintenanceVehicle.TabIndex = 0;
            this.lblMaintenanceVehicle.Text = "Phương tiện";
            // 
            // cboMaintenanceVehicle
            // 
            this.cboMaintenanceVehicle.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMaintenanceVehicle.Location = new System.Drawing.Point(16, 22);
            this.cboMaintenanceVehicle.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cboMaintenanceVehicle.Name = "cboMaintenanceVehicle";
            this.cboMaintenanceVehicle.Size = new System.Drawing.Size(185, 25);
            this.cboMaintenanceVehicle.TabIndex = 1;
            this.cboMaintenanceVehicle.SelectedIndexChanged += new System.EventHandler(this.cboMaintenanceVehicle_SelectedIndexChanged);
            // 
            // lblMaintenanceType
            // 
            this.lblMaintenanceType.Location = new System.Drawing.Point(204, 1);
            this.lblMaintenanceType.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblMaintenanceType.Name = "lblMaintenanceType";
            this.lblMaintenanceType.Size = new System.Drawing.Size(118, 19);
            this.lblMaintenanceType.TabIndex = 2;
            this.lblMaintenanceType.Text = "Loại bảo trì";
            // 
            // cboMaintenanceType
            // 
            this.cboMaintenanceType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMaintenanceType.Location = new System.Drawing.Point(208, 22);
            this.cboMaintenanceType.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cboMaintenanceType.Name = "cboMaintenanceType";
            this.cboMaintenanceType.Size = new System.Drawing.Size(158, 25);
            this.cboMaintenanceType.TabIndex = 3;
            // 
            // lblMaintenanceStatus
            // 
            this.lblMaintenanceStatus.Location = new System.Drawing.Point(370, 0);
            this.lblMaintenanceStatus.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblMaintenanceStatus.Name = "lblMaintenanceStatus";
            this.lblMaintenanceStatus.Size = new System.Drawing.Size(106, 20);
            this.lblMaintenanceStatus.TabIndex = 4;
            this.lblMaintenanceStatus.Text = "Trạng thái phiếu";
            // 
            // cboMaintenanceStatus
            // 
            this.cboMaintenanceStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMaintenanceStatus.Location = new System.Drawing.Point(374, 22);
            this.cboMaintenanceStatus.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cboMaintenanceStatus.Name = "cboMaintenanceStatus";
            this.cboMaintenanceStatus.Size = new System.Drawing.Size(144, 25);
            this.cboMaintenanceStatus.TabIndex = 5;
            // 
            // lblServiceDate
            // 
            this.lblServiceDate.Location = new System.Drawing.Point(522, 1);
            this.lblServiceDate.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblServiceDate.Name = "lblServiceDate";
            this.lblServiceDate.Size = new System.Drawing.Size(90, 19);
            this.lblServiceDate.TabIndex = 6;
            this.lblServiceDate.Text = "Ngày bảo trì";
            // 
            // dtpServiceDate
            // 
            this.dtpServiceDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpServiceDate.Location = new System.Drawing.Point(526, 22);
            this.dtpServiceDate.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dtpServiceDate.Name = "dtpServiceDate";
            this.dtpServiceDate.Size = new System.Drawing.Size(121, 25);
            this.dtpServiceDate.TabIndex = 7;
            // 
            // lblNextServiceDate
            // 
            this.lblNextServiceDate.Location = new System.Drawing.Point(651, 0);
            this.lblNextServiceDate.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblNextServiceDate.Name = "lblNextServiceDate";
            this.lblNextServiceDate.Size = new System.Drawing.Size(106, 20);
            this.lblNextServiceDate.TabIndex = 8;
            this.lblNextServiceDate.Text = "Lần bảo trì tiếp theo";
            // 
            // dtpNextServiceDate
            // 
            this.dtpNextServiceDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpNextServiceDate.Location = new System.Drawing.Point(655, 22);
            this.dtpNextServiceDate.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dtpNextServiceDate.Name = "dtpNextServiceDate";
            this.dtpNextServiceDate.ShowCheckBox = true;
            this.dtpNextServiceDate.Size = new System.Drawing.Size(144, 25);
            this.dtpNextServiceDate.TabIndex = 9;
            // 
            // lblMaintenanceOdometer
            // 
            this.lblMaintenanceOdometer.Location = new System.Drawing.Point(804, 1);
            this.lblMaintenanceOdometer.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblMaintenanceOdometer.Name = "lblMaintenanceOdometer";
            this.lblMaintenanceOdometer.Size = new System.Drawing.Size(96, 19);
            this.lblMaintenanceOdometer.TabIndex = 10;
            this.lblMaintenanceOdometer.Text = "Số km tại thời điểm";
            // 
            // numMaintenanceOdometer
            // 
            this.numMaintenanceOdometer.DecimalPlaces = 2;
            this.numMaintenanceOdometer.Location = new System.Drawing.Point(808, 22);
            this.numMaintenanceOdometer.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.numMaintenanceOdometer.Maximum = new decimal(new int[] {
            -727379969,
            232,
            0,
            131072});
            this.numMaintenanceOdometer.Name = "numMaintenanceOdometer";
            this.numMaintenanceOdometer.Size = new System.Drawing.Size(128, 25);
            this.numMaintenanceOdometer.TabIndex = 11;
            // 
            // lblMaintenanceDescription
            // 
            this.lblMaintenanceDescription.Location = new System.Drawing.Point(12, 49);
            this.lblMaintenanceDescription.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblMaintenanceDescription.Name = "lblMaintenanceDescription";
            this.lblMaintenanceDescription.Size = new System.Drawing.Size(191, 24);
            this.lblMaintenanceDescription.TabIndex = 12;
            this.lblMaintenanceDescription.Text = "Nội dung bảo trì";
            // 
            // txtMaintenanceDescription
            // 
            this.txtMaintenanceDescription.Location = new System.Drawing.Point(16, 75);
            this.txtMaintenanceDescription.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtMaintenanceDescription.Name = "txtMaintenanceDescription";
            this.txtMaintenanceDescription.Size = new System.Drawing.Size(286, 25);
            this.txtMaintenanceDescription.TabIndex = 13;
            // 
            // lblMaintenanceCost
            // 
            this.lblMaintenanceCost.Location = new System.Drawing.Point(309, 49);
            this.lblMaintenanceCost.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblMaintenanceCost.Name = "lblMaintenanceCost";
            this.lblMaintenanceCost.Size = new System.Drawing.Size(101, 24);
            this.lblMaintenanceCost.TabIndex = 14;
            this.lblMaintenanceCost.Text = "Chi phí (VNĐ)";
            // 
            // numMaintenanceCost
            // 
            this.numMaintenanceCost.DecimalPlaces = 2;
            this.numMaintenanceCost.Location = new System.Drawing.Point(313, 75);
            this.numMaintenanceCost.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.numMaintenanceCost.Maximum = new decimal(new int[] {
            -1486618625,
            232830643,
            0,
            131072});
            this.numMaintenanceCost.Name = "numMaintenanceCost";
            this.numMaintenanceCost.Size = new System.Drawing.Size(124, 25);
            this.numMaintenanceCost.TabIndex = 15;
            this.numMaintenanceCost.ThousandsSeparator = true;
            // 
            // lblMaintenanceNote
            // 
            this.lblMaintenanceNote.Location = new System.Drawing.Point(445, 49);
            this.lblMaintenanceNote.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblMaintenanceNote.Name = "lblMaintenanceNote";
            this.lblMaintenanceNote.Size = new System.Drawing.Size(186, 24);
            this.lblMaintenanceNote.TabIndex = 16;
            this.lblMaintenanceNote.Text = "Ghi chú";
            // 
            // txtMaintenanceNote
            // 
            this.txtMaintenanceNote.Location = new System.Drawing.Point(449, 75);
            this.txtMaintenanceNote.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtMaintenanceNote.Name = "txtMaintenanceNote";
            this.txtMaintenanceNote.Size = new System.Drawing.Size(198, 25);
            this.txtMaintenanceNote.TabIndex = 17;
            // 
            // btnMaintenanceAdd
            // 
            this.btnMaintenanceAdd.Location = new System.Drawing.Point(655, 75);
            this.btnMaintenanceAdd.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnMaintenanceAdd.Name = "btnMaintenanceAdd";
            this.btnMaintenanceAdd.Size = new System.Drawing.Size(144, 26);
            this.btnMaintenanceAdd.TabIndex = 18;
            this.btnMaintenanceAdd.Text = "Ghi phiếu bảo trì";
            this.btnMaintenanceAdd.Click += new System.EventHandler(this.btnMaintenanceAdd_Click);
            // 
            // btnMaintenanceComplete
            // 
            this.btnMaintenanceComplete.Enabled = false;
            this.btnMaintenanceComplete.Location = new System.Drawing.Point(808, 75);
            this.btnMaintenanceComplete.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnMaintenanceComplete.Name = "btnMaintenanceComplete";
            this.btnMaintenanceComplete.Size = new System.Drawing.Size(128, 26);
            this.btnMaintenanceComplete.TabIndex = 19;
            this.btnMaintenanceComplete.Text = "Hoàn tất phiếu";
            this.btnMaintenanceComplete.Click += new System.EventHandler(this.btnMaintenanceComplete_Click);
            // 
            // btnMaintenanceRefresh
            // 
            this.btnMaintenanceRefresh.Location = new System.Drawing.Point(808, 113);
            this.btnMaintenanceRefresh.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnMaintenanceRefresh.Name = "btnMaintenanceRefresh";
            this.btnMaintenanceRefresh.Size = new System.Drawing.Size(128, 25);
            this.btnMaintenanceRefresh.TabIndex = 20;
            this.btnMaintenanceRefresh.Text = "Làm mới lịch sử";
            this.btnMaintenanceRefresh.Click += new System.EventHandler(this.btnMaintenanceRefresh_Click);
            // 
            // dgvMaintenance
            // 
            this.dgvMaintenance.AllowUserToAddRows = false;
            this.dgvMaintenance.AllowUserToDeleteRows = false;
            this.dgvMaintenance.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMaintenance.BackgroundColor = System.Drawing.Color.White;
            this.dgvMaintenance.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMaintenance.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMaintenanceVehicle,
            this.colMaintenancePlate,
            this.colMaintenanceType,
            this.colMaintenanceDescription,
            this.colServiceDate,
            this.colMaintenanceOdometer,
            this.colMaintenanceCost,
            this.colNextServiceDate,
            this.colMaintenanceStatus,
            this.colMaintenanceRecordedBy});
            this.dgvMaintenance.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvMaintenance.Location = new System.Drawing.Point(2, 144);
            this.dgvMaintenance.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dgvMaintenance.Name = "dgvMaintenance";
            this.dgvMaintenance.Size = new System.Drawing.Size(962, 282);
            this.dgvMaintenance.TabIndex = 1;
            this.dgvMaintenance.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMaintenance_CellClick);
            // 
            // colMaintenanceVehicle
            // 
            this.colMaintenanceVehicle.HeaderText = "Mã xe";
            this.colMaintenanceVehicle.Name = "colMaintenanceVehicle";
            // 
            // colMaintenancePlate
            // 
            this.colMaintenancePlate.HeaderText = "Biển số";
            this.colMaintenancePlate.Name = "colMaintenancePlate";
            // 
            // colMaintenanceType
            // 
            this.colMaintenanceType.HeaderText = "Loại";
            this.colMaintenanceType.Name = "colMaintenanceType";
            // 
            // colMaintenanceDescription
            // 
            this.colMaintenanceDescription.HeaderText = "Nội dung";
            this.colMaintenanceDescription.Name = "colMaintenanceDescription";
            // 
            // colServiceDate
            // 
            dataGridViewCellStyle109.Format = "dd/MM/yyyy";
            this.colServiceDate.DefaultCellStyle = dataGridViewCellStyle109;
            this.colServiceDate.HeaderText = "Ngày bảo trì";
            this.colServiceDate.Name = "colServiceDate";
            // 
            // colMaintenanceOdometer
            // 
            dataGridViewCellStyle110.Format = "N2";
            this.colMaintenanceOdometer.DefaultCellStyle = dataGridViewCellStyle110;
            this.colMaintenanceOdometer.HeaderText = "Số km";
            this.colMaintenanceOdometer.Name = "colMaintenanceOdometer";
            // 
            // colMaintenanceCost
            // 
            dataGridViewCellStyle111.Format = "N0";
            this.colMaintenanceCost.DefaultCellStyle = dataGridViewCellStyle111;
            this.colMaintenanceCost.HeaderText = "Chi phí";
            this.colMaintenanceCost.Name = "colMaintenanceCost";
            // 
            // colNextServiceDate
            // 
            dataGridViewCellStyle112.Format = "dd/MM/yyyy";
            this.colNextServiceDate.DefaultCellStyle = dataGridViewCellStyle112;
            this.colNextServiceDate.HeaderText = "Lần tiếp theo";
            this.colNextServiceDate.Name = "colNextServiceDate";
            // 
            // colMaintenanceStatus
            // 
            this.colMaintenanceStatus.HeaderText = "Trạng thái";
            this.colMaintenanceStatus.Name = "colMaintenanceStatus";
            // 
            // colMaintenanceRecordedBy
            // 
            this.colMaintenanceRecordedBy.HeaderText = "Người ghi nhận";
            this.colMaintenanceRecordedBy.Name = "colMaintenanceRecordedBy";
            // 
            // FrmFleet
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1028, 468);
            this.Controls.Add(this.tabMain);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.MinimumSize = new System.Drawing.Size(964, 482);
            this.Name = "FrmFleet";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Quản lý đội xe";
            this.Load += new System.EventHandler(this.FrmFleet_Load);
            this.tabMain.ResumeLayout(false);
            this.tabVehicles.ResumeLayout(false);
            this.layoutVehicles.ResumeLayout(false);
            this.panelVehicleEditor.ResumeLayout(false);
            this.panelVehicleEditor.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCapacity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numOdometer)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVehicles)).EndInit();
            this.tabAssignments.ResumeLayout(false);
            this.layoutAssignments.ResumeLayout(false);
            this.panelAssignmentEditor.ResumeLayout(false);
            this.panelAssignmentEditor.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAssignments)).EndInit();
            this.tabMaintenance.ResumeLayout(false);
            this.layoutMaintenance.ResumeLayout(false);
            this.panelMaintenanceEditor.ResumeLayout(false);
            this.panelMaintenanceEditor.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numMaintenanceOdometer)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMaintenanceCost)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMaintenance)).EndInit();
            this.ResumeLayout(false);

    }

    private Label lblVehicleSearch = null!;
    private Label lblVehicleId = null!;
    private Label lblVehicleCode = null!;
    private Label lblLicensePlate = null!;
    private Label lblVehicleType = null!;
    private Label lblMakeModel = null!;
    private Label lblCapacity = null!;
    private Label lblOdometer = null!;
    private Label lblVehicleStatus = null!;
    private Label lblVehicleNotes = null!;
    private Label lblAssignmentVehicle = null!;
    private Label lblAssignmentDriver = null!;
    private Label lblAssignmentNote = null!;
    private Label lblMaintenanceVehicle = null!;
    private Label lblMaintenanceType = null!;
    private Label lblMaintenanceStatus = null!;
    private Label lblServiceDate = null!;
    private Label lblNextServiceDate = null!;
    private Label lblMaintenanceOdometer = null!;
    private Label lblMaintenanceDescription = null!;
    private Label lblMaintenanceCost = null!;
    private Label lblMaintenanceNote = null!;
}
