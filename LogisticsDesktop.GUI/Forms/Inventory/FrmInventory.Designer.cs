#nullable enable

namespace LogisticsDesktop.GUI.Forms;

partial class FrmInventory
{
    private System.ComponentModel.IContainer? components = null;
    private TabControl tabMain = null!;
    private TabPage tabBalances = null!;
    private TabPage tabWarehouses = null!;
    private TabPage tabItems = null!;
    private TabPage tabMovements = null!;
    private TableLayoutPanel layoutBalances = null!;
    private TableLayoutPanel layoutWarehouses = null!;
    private TableLayoutPanel layoutItems = null!;
    private TableLayoutPanel layoutMovements = null!;
    private Panel panelBalanceFilters = null!;
    private Panel panelWarehouseEditor = null!;
    private Panel panelItemEditor = null!;
    private Panel panelMovementEditor = null!;
    private Label lblBalanceWarehouse = null!;
    private Label lblBalanceSearch = null!;
    private Label lblWarehouseId = null!;
    private Label lblWarehouseCode = null!;
    private Label lblWarehouseName = null!;
    private Label lblWarehouseAddress = null!;
    private Label lblItemId = null!;
    private Label lblSku = null!;
    private Label lblItemName = null!;
    private Label lblCategory = null!;
    private Label lblUnit = null!;
    private Label lblReorderLevel = null!;
    private Label lblMovementWarehouse = null!;
    private Label lblMovementItem = null!;
    private Label lblMovementType = null!;
    private Label lblMovementQuantity = null!;
    private Label lblMovementUnitCost = null!;
    private Label lblMovementNote = null!;
    private ComboBox cboBalanceWarehouse = null!;
    private TextBox txtBalanceSearch = null!;
    private Button btnBalanceSearch = null!;
    private Button btnBalanceRefresh = null!;
    private TextBox txtWarehouseId = null!;
    private TextBox txtWarehouseCode = null!;
    private TextBox txtWarehouseName = null!;
    private TextBox txtWarehouseAddress = null!;
    private CheckBox chkWarehouseActive = null!;
    private Button btnWarehouseAdd = null!;
    private Button btnWarehouseUpdate = null!;
    private Button btnWarehouseClear = null!;
    private TextBox txtItemId = null!;
    private TextBox txtSku = null!;
    private TextBox txtItemName = null!;
    private TextBox txtCategory = null!;
    private TextBox txtUnit = null!;
    private NumericUpDown numReorderLevel = null!;
    private CheckBox chkItemActive = null!;
    private Button btnItemAdd = null!;
    private Button btnItemUpdate = null!;
    private Button btnItemClear = null!;
    private ComboBox cboMovementWarehouse = null!;
    private ComboBox cboMovementItem = null!;
    private ComboBox cboMovementType = null!;
    private NumericUpDown numMovementQuantity = null!;
    private NumericUpDown numMovementUnitCost = null!;
    private TextBox txtMovementNote = null!;
    private Button btnMovementRecord = null!;
    private Button btnMovementRefresh = null!;
    private DataGridView dgvBalances = null!;
    private DataGridView dgvWarehouses = null!;
    private DataGridView dgvItems = null!;
    private DataGridView dgvMovements = null!;
    private DataGridViewTextBoxColumn colWarehouseId = null!;
    private DataGridViewTextBoxColumn colWarehouseCode = null!;
    private DataGridViewTextBoxColumn colWarehouseName = null!;
    private DataGridViewTextBoxColumn colWarehouseAddress = null!;
    private DataGridViewCheckBoxColumn colWarehouseActive = null!;
    private DataGridViewTextBoxColumn colItemId = null!;
    private DataGridViewTextBoxColumn colSku = null!;
    private DataGridViewTextBoxColumn colItemName = null!;
    private DataGridViewTextBoxColumn colCategory = null!;
    private DataGridViewTextBoxColumn colUnit = null!;
    private DataGridViewTextBoxColumn colReorder = null!;
    private DataGridViewCheckBoxColumn colItemActive = null!;
    private DataGridViewTextBoxColumn colBalanceSku = null!;
    private DataGridViewTextBoxColumn colBalanceName = null!;
    private DataGridViewTextBoxColumn colBalanceCategory = null!;
    private DataGridViewTextBoxColumn colBalanceUnit = null!;
    private DataGridViewTextBoxColumn colBalanceQuantity = null!;
    private DataGridViewTextBoxColumn colBalanceReorder = null!;
    private DataGridViewTextBoxColumn colBalanceStatus = null!;
    private DataGridViewTextBoxColumn colMovementReference = null!;
    private DataGridViewTextBoxColumn colMovementItem = null!;
    private DataGridViewTextBoxColumn colMovementWarehouse = null!;
    private DataGridViewTextBoxColumn colMovementType = null!;
    private DataGridViewTextBoxColumn colMovementQuantity = null!;
    private DataGridViewTextBoxColumn colMovementCost = null!;
    private DataGridViewTextBoxColumn colMovementCreatedBy = null!;
    private DataGridViewTextBoxColumn colMovementCreatedAt = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle25 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle26 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle27 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle28 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle29 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle30 = new System.Windows.Forms.DataGridViewCellStyle();
            this.tabMain = new System.Windows.Forms.TabControl();
            this.tabBalances = new System.Windows.Forms.TabPage();
            this.layoutBalances = new System.Windows.Forms.TableLayoutPanel();
            this.panelBalanceFilters = new System.Windows.Forms.Panel();
            this.cboBalanceWarehouse = new System.Windows.Forms.ComboBox();
            this.txtBalanceSearch = new System.Windows.Forms.TextBox();
            this.btnBalanceSearch = new System.Windows.Forms.Button();
            this.btnBalanceRefresh = new System.Windows.Forms.Button();
            this.lblBalanceWarehouse = new System.Windows.Forms.Label();
            this.lblBalanceSearch = new System.Windows.Forms.Label();
            this.dgvBalances = new System.Windows.Forms.DataGridView();
            this.colBalanceSku = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBalanceName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBalanceCategory = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBalanceUnit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBalanceQuantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBalanceReorder = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBalanceStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tabWarehouses = new System.Windows.Forms.TabPage();
            this.layoutWarehouses = new System.Windows.Forms.TableLayoutPanel();
            this.panelWarehouseEditor = new System.Windows.Forms.Panel();
            this.lblWarehouseId = new System.Windows.Forms.Label();
            this.txtWarehouseId = new System.Windows.Forms.TextBox();
            this.lblWarehouseCode = new System.Windows.Forms.Label();
            this.txtWarehouseCode = new System.Windows.Forms.TextBox();
            this.lblWarehouseName = new System.Windows.Forms.Label();
            this.txtWarehouseName = new System.Windows.Forms.TextBox();
            this.lblWarehouseAddress = new System.Windows.Forms.Label();
            this.txtWarehouseAddress = new System.Windows.Forms.TextBox();
            this.chkWarehouseActive = new System.Windows.Forms.CheckBox();
            this.btnWarehouseAdd = new System.Windows.Forms.Button();
            this.btnWarehouseUpdate = new System.Windows.Forms.Button();
            this.btnWarehouseClear = new System.Windows.Forms.Button();
            this.dgvWarehouses = new System.Windows.Forms.DataGridView();
            this.colWarehouseId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colWarehouseCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colWarehouseName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colWarehouseAddress = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colWarehouseActive = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.tabItems = new System.Windows.Forms.TabPage();
            this.layoutItems = new System.Windows.Forms.TableLayoutPanel();
            this.panelItemEditor = new System.Windows.Forms.Panel();
            this.lblItemId = new System.Windows.Forms.Label();
            this.txtItemId = new System.Windows.Forms.TextBox();
            this.lblSku = new System.Windows.Forms.Label();
            this.txtSku = new System.Windows.Forms.TextBox();
            this.lblItemName = new System.Windows.Forms.Label();
            this.txtItemName = new System.Windows.Forms.TextBox();
            this.lblCategory = new System.Windows.Forms.Label();
            this.txtCategory = new System.Windows.Forms.TextBox();
            this.lblUnit = new System.Windows.Forms.Label();
            this.txtUnit = new System.Windows.Forms.TextBox();
            this.lblReorderLevel = new System.Windows.Forms.Label();
            this.numReorderLevel = new System.Windows.Forms.NumericUpDown();
            this.chkItemActive = new System.Windows.Forms.CheckBox();
            this.btnItemAdd = new System.Windows.Forms.Button();
            this.btnItemUpdate = new System.Windows.Forms.Button();
            this.btnItemClear = new System.Windows.Forms.Button();
            this.dgvItems = new System.Windows.Forms.DataGridView();
            this.colItemId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSku = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colItemName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCategory = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUnit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colReorder = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colItemActive = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.tabMovements = new System.Windows.Forms.TabPage();
            this.layoutMovements = new System.Windows.Forms.TableLayoutPanel();
            this.panelMovementEditor = new System.Windows.Forms.Panel();
            this.lblMovementWarehouse = new System.Windows.Forms.Label();
            this.cboMovementWarehouse = new System.Windows.Forms.ComboBox();
            this.lblMovementItem = new System.Windows.Forms.Label();
            this.cboMovementItem = new System.Windows.Forms.ComboBox();
            this.lblMovementType = new System.Windows.Forms.Label();
            this.cboMovementType = new System.Windows.Forms.ComboBox();
            this.lblMovementQuantity = new System.Windows.Forms.Label();
            this.numMovementQuantity = new System.Windows.Forms.NumericUpDown();
            this.lblMovementUnitCost = new System.Windows.Forms.Label();
            this.numMovementUnitCost = new System.Windows.Forms.NumericUpDown();
            this.lblMovementNote = new System.Windows.Forms.Label();
            this.txtMovementNote = new System.Windows.Forms.TextBox();
            this.btnMovementRecord = new System.Windows.Forms.Button();
            this.btnMovementRefresh = new System.Windows.Forms.Button();
            this.dgvMovements = new System.Windows.Forms.DataGridView();
            this.colMovementReference = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMovementItem = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMovementWarehouse = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMovementType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMovementQuantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMovementCost = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMovementCreatedBy = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMovementCreatedAt = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tabMain.SuspendLayout();
            this.tabBalances.SuspendLayout();
            this.layoutBalances.SuspendLayout();
            this.panelBalanceFilters.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBalances)).BeginInit();
            this.tabWarehouses.SuspendLayout();
            this.layoutWarehouses.SuspendLayout();
            this.panelWarehouseEditor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvWarehouses)).BeginInit();
            this.tabItems.SuspendLayout();
            this.layoutItems.SuspendLayout();
            this.panelItemEditor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numReorderLevel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItems)).BeginInit();
            this.tabMovements.SuspendLayout();
            this.layoutMovements.SuspendLayout();
            this.panelMovementEditor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numMovementQuantity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMovementUnitCost)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMovements)).BeginInit();
            this.SuspendLayout();
            // 
            // tabMain
            // 
            this.tabMain.Controls.Add(this.tabBalances);
            this.tabMain.Controls.Add(this.tabWarehouses);
            this.tabMain.Controls.Add(this.tabItems);
            this.tabMain.Controls.Add(this.tabMovements);
            this.tabMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabMain.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.tabMain.Location = new System.Drawing.Point(9, 8);
            this.tabMain.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tabMain.Name = "tabMain";
            this.tabMain.SelectedIndex = 0;
            this.tabMain.Size = new System.Drawing.Size(862, 452);
            this.tabMain.TabIndex = 0;
            // 
            // tabBalances
            // 
            this.tabBalances.Controls.Add(this.layoutBalances);
            this.tabBalances.Location = new System.Drawing.Point(4, 26);
            this.tabBalances.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tabBalances.Name = "tabBalances";
            this.tabBalances.Padding = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.tabBalances.Size = new System.Drawing.Size(832, 422);
            this.tabBalances.TabIndex = 0;
            this.tabBalances.Text = "Tồn kho";
            this.tabBalances.UseVisualStyleBackColor = true;
            // 
            // layoutBalances
            // 
            this.layoutBalances.ColumnCount = 1;
            this.layoutBalances.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutBalances.Controls.Add(this.panelBalanceFilters, 0, 0);
            this.layoutBalances.Controls.Add(this.dgvBalances, 0, 1);
            this.layoutBalances.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutBalances.Location = new System.Drawing.Point(6, 5);
            this.layoutBalances.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.layoutBalances.Name = "layoutBalances";
            this.layoutBalances.RowCount = 2;
            this.layoutBalances.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 53F));
            this.layoutBalances.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutBalances.Size = new System.Drawing.Size(820, 412);
            this.layoutBalances.TabIndex = 0;
            // 
            // panelBalanceFilters
            // 
            this.panelBalanceFilters.Controls.Add(this.cboBalanceWarehouse);
            this.panelBalanceFilters.Controls.Add(this.txtBalanceSearch);
            this.panelBalanceFilters.Controls.Add(this.btnBalanceSearch);
            this.panelBalanceFilters.Controls.Add(this.btnBalanceRefresh);
            this.panelBalanceFilters.Controls.Add(this.lblBalanceWarehouse);
            this.panelBalanceFilters.Controls.Add(this.lblBalanceSearch);
            this.panelBalanceFilters.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBalanceFilters.Location = new System.Drawing.Point(2, 2);
            this.panelBalanceFilters.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panelBalanceFilters.Name = "panelBalanceFilters";
            this.panelBalanceFilters.Size = new System.Drawing.Size(816, 49);
            this.panelBalanceFilters.TabIndex = 0;
            // 
            // cboBalanceWarehouse
            // 
            this.cboBalanceWarehouse.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboBalanceWarehouse.Location = new System.Drawing.Point(10, 24);
            this.cboBalanceWarehouse.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cboBalanceWarehouse.Name = "cboBalanceWarehouse";
            this.cboBalanceWarehouse.Size = new System.Drawing.Size(196, 25);
            this.cboBalanceWarehouse.TabIndex = 0;
            this.cboBalanceWarehouse.SelectedIndexChanged += new System.EventHandler(this.cboBalanceWarehouse_SelectedIndexChanged);
            // 
            // txtBalanceSearch
            // 
            this.txtBalanceSearch.Location = new System.Drawing.Point(221, 24);
            this.txtBalanceSearch.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtBalanceSearch.Name = "txtBalanceSearch";
            this.txtBalanceSearch.Size = new System.Drawing.Size(264, 25);
            this.txtBalanceSearch.TabIndex = 1;
            // 
            // btnBalanceSearch
            // 
            this.btnBalanceSearch.Location = new System.Drawing.Point(496, 23);
            this.btnBalanceSearch.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnBalanceSearch.Name = "btnBalanceSearch";
            this.btnBalanceSearch.Size = new System.Drawing.Size(75, 26);
            this.btnBalanceSearch.TabIndex = 2;
            this.btnBalanceSearch.Text = "Tìm kiếm";
            this.btnBalanceSearch.Click += new System.EventHandler(this.btnBalanceSearch_Click);
            // 
            // btnBalanceRefresh
            // 
            this.btnBalanceRefresh.Location = new System.Drawing.Point(590, 23);
            this.btnBalanceRefresh.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnBalanceRefresh.Name = "btnBalanceRefresh";
            this.btnBalanceRefresh.Size = new System.Drawing.Size(71, 26);
            this.btnBalanceRefresh.TabIndex = 3;
            this.btnBalanceRefresh.Text = "Làm mới";
            this.btnBalanceRefresh.Click += new System.EventHandler(this.btnBalanceRefresh_Click);
            // 
            // lblBalanceWarehouse
            // 
            this.lblBalanceWarehouse.Location = new System.Drawing.Point(6, 2);
            this.lblBalanceWarehouse.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblBalanceWarehouse.Name = "lblBalanceWarehouse";
            this.lblBalanceWarehouse.Size = new System.Drawing.Size(52, 16);
            this.lblBalanceWarehouse.TabIndex = 4;
            this.lblBalanceWarehouse.Text = "Kho";
            // 
            // lblBalanceSearch
            // 
            this.lblBalanceSearch.AutoSize = true;
            this.lblBalanceSearch.Location = new System.Drawing.Point(217, 2);
            this.lblBalanceSearch.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblBalanceSearch.Name = "lblBalanceSearch";
            this.lblBalanceSearch.Size = new System.Drawing.Size(227, 19);
            this.lblBalanceSearch.TabIndex = 5;
            this.lblBalanceSearch.Text = "Tìm theo SKU, tên hoặc nhóm hàng";
            // 
            // dgvBalances
            // 
            this.dgvBalances.BackgroundColor = System.Drawing.Color.White;
            this.dgvBalances.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBalances.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colBalanceSku,
            this.colBalanceName,
            this.colBalanceCategory,
            this.colBalanceUnit,
            this.colBalanceQuantity,
            this.colBalanceReorder,
            this.colBalanceStatus});
            this.dgvBalances.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvBalances.Location = new System.Drawing.Point(2, 55);
            this.dgvBalances.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dgvBalances.Name = "dgvBalances";
            this.dgvBalances.Size = new System.Drawing.Size(816, 355);
            this.dgvBalances.TabIndex = 1;
            this.dgvBalances.RowPrePaint += new System.Windows.Forms.DataGridViewRowPrePaintEventHandler(this.dgvBalances_RowPrePaint);
            // 
            // colBalanceSku
            // 
            this.colBalanceSku.HeaderText = "SKU";
            this.colBalanceSku.Name = "colBalanceSku";
            // 
            // colBalanceName
            // 
            this.colBalanceName.HeaderText = "Mặt hàng";
            this.colBalanceName.Name = "colBalanceName";
            // 
            // colBalanceCategory
            // 
            this.colBalanceCategory.HeaderText = "Nhóm hàng";
            this.colBalanceCategory.Name = "colBalanceCategory";
            // 
            // colBalanceUnit
            // 
            this.colBalanceUnit.HeaderText = "Đơn vị";
            this.colBalanceUnit.Name = "colBalanceUnit";
            // 
            // colBalanceQuantity
            // 
            dataGridViewCellStyle25.Format = "N3";
            this.colBalanceQuantity.DefaultCellStyle = dataGridViewCellStyle25;
            this.colBalanceQuantity.HeaderText = "Tồn hiện tại";
            this.colBalanceQuantity.Name = "colBalanceQuantity";
            // 
            // colBalanceReorder
            // 
            dataGridViewCellStyle26.Format = "N3";
            this.colBalanceReorder.DefaultCellStyle = dataGridViewCellStyle26;
            this.colBalanceReorder.HeaderText = "Mức tồn tối thiểu";
            this.colBalanceReorder.Name = "colBalanceReorder";
            // 
            // colBalanceStatus
            // 
            this.colBalanceStatus.HeaderText = "Tình trạng";
            this.colBalanceStatus.Name = "colBalanceStatus";
            // 
            // tabWarehouses
            // 
            this.tabWarehouses.Controls.Add(this.layoutWarehouses);
            this.tabWarehouses.Location = new System.Drawing.Point(4, 26);
            this.tabWarehouses.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tabWarehouses.Name = "tabWarehouses";
            this.tabWarehouses.Padding = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.tabWarehouses.Size = new System.Drawing.Size(832, 422);
            this.tabWarehouses.TabIndex = 1;
            this.tabWarehouses.Text = "Danh mục kho";
            this.tabWarehouses.UseVisualStyleBackColor = true;
            // 
            // layoutWarehouses
            // 
            this.layoutWarehouses.ColumnCount = 1;
            this.layoutWarehouses.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutWarehouses.Controls.Add(this.panelWarehouseEditor, 0, 0);
            this.layoutWarehouses.Controls.Add(this.dgvWarehouses, 0, 1);
            this.layoutWarehouses.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutWarehouses.Location = new System.Drawing.Point(6, 5);
            this.layoutWarehouses.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.layoutWarehouses.Name = "layoutWarehouses";
            this.layoutWarehouses.RowCount = 2;
            this.layoutWarehouses.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 103F));
            this.layoutWarehouses.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutWarehouses.Size = new System.Drawing.Size(820, 412);
            this.layoutWarehouses.TabIndex = 0;
            // 
            // panelWarehouseEditor
            // 
            this.panelWarehouseEditor.Controls.Add(this.lblWarehouseId);
            this.panelWarehouseEditor.Controls.Add(this.txtWarehouseId);
            this.panelWarehouseEditor.Controls.Add(this.lblWarehouseCode);
            this.panelWarehouseEditor.Controls.Add(this.txtWarehouseCode);
            this.panelWarehouseEditor.Controls.Add(this.lblWarehouseName);
            this.panelWarehouseEditor.Controls.Add(this.txtWarehouseName);
            this.panelWarehouseEditor.Controls.Add(this.lblWarehouseAddress);
            this.panelWarehouseEditor.Controls.Add(this.txtWarehouseAddress);
            this.panelWarehouseEditor.Controls.Add(this.chkWarehouseActive);
            this.panelWarehouseEditor.Controls.Add(this.btnWarehouseAdd);
            this.panelWarehouseEditor.Controls.Add(this.btnWarehouseUpdate);
            this.panelWarehouseEditor.Controls.Add(this.btnWarehouseClear);
            this.panelWarehouseEditor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelWarehouseEditor.Location = new System.Drawing.Point(2, 2);
            this.panelWarehouseEditor.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panelWarehouseEditor.Name = "panelWarehouseEditor";
            this.panelWarehouseEditor.Size = new System.Drawing.Size(816, 99);
            this.panelWarehouseEditor.TabIndex = 0;
            // 
            // lblWarehouseId
            // 
            this.lblWarehouseId.Location = new System.Drawing.Point(12, 5);
            this.lblWarehouseId.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblWarehouseId.Name = "lblWarehouseId";
            this.lblWarehouseId.Size = new System.Drawing.Size(60, 16);
            this.lblWarehouseId.TabIndex = 0;
            this.lblWarehouseId.Text = "ID";
            // 
            // txtWarehouseId
            // 
            this.txtWarehouseId.Location = new System.Drawing.Point(12, 22);
            this.txtWarehouseId.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtWarehouseId.Name = "txtWarehouseId";
            this.txtWarehouseId.ReadOnly = true;
            this.txtWarehouseId.Size = new System.Drawing.Size(68, 25);
            this.txtWarehouseId.TabIndex = 1;
            // 
            // lblWarehouseCode
            // 
            this.lblWarehouseCode.Location = new System.Drawing.Point(93, 5);
            this.lblWarehouseCode.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblWarehouseCode.Name = "lblWarehouseCode";
            this.lblWarehouseCode.Size = new System.Drawing.Size(120, 16);
            this.lblWarehouseCode.TabIndex = 2;
            this.lblWarehouseCode.Text = "Mã kho";
            // 
            // txtWarehouseCode
            // 
            this.txtWarehouseCode.Location = new System.Drawing.Point(93, 22);
            this.txtWarehouseCode.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtWarehouseCode.Name = "txtWarehouseCode";
            this.txtWarehouseCode.Size = new System.Drawing.Size(147, 25);
            this.txtWarehouseCode.TabIndex = 3;
            // 
            // lblWarehouseName
            // 
            this.lblWarehouseName.Location = new System.Drawing.Point(255, 5);
            this.lblWarehouseName.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblWarehouseName.Name = "lblWarehouseName";
            this.lblWarehouseName.Size = new System.Drawing.Size(188, 16);
            this.lblWarehouseName.TabIndex = 4;
            this.lblWarehouseName.Text = "Tên kho";
            // 
            // txtWarehouseName
            // 
            this.txtWarehouseName.Location = new System.Drawing.Point(255, 22);
            this.txtWarehouseName.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtWarehouseName.Name = "txtWarehouseName";
            this.txtWarehouseName.Size = new System.Drawing.Size(192, 25);
            this.txtWarehouseName.TabIndex = 5;
            // 
            // lblWarehouseAddress
            // 
            this.lblWarehouseAddress.Location = new System.Drawing.Point(465, 5);
            this.lblWarehouseAddress.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblWarehouseAddress.Name = "lblWarehouseAddress";
            this.lblWarehouseAddress.Size = new System.Drawing.Size(322, 16);
            this.lblWarehouseAddress.TabIndex = 6;
            this.lblWarehouseAddress.Text = "Địa chỉ";
            // 
            // txtWarehouseAddress
            // 
            this.txtWarehouseAddress.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtWarehouseAddress.Location = new System.Drawing.Point(465, 22);
            this.txtWarehouseAddress.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtWarehouseAddress.Name = "txtWarehouseAddress";
            this.txtWarehouseAddress.Size = new System.Drawing.Size(361, 25);
            this.txtWarehouseAddress.TabIndex = 7;
            // 
            // chkWarehouseActive
            // 
            this.chkWarehouseActive.AutoSize = true;
            this.chkWarehouseActive.Checked = true;
            this.chkWarehouseActive.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkWarehouseActive.Location = new System.Drawing.Point(327, 64);
            this.chkWarehouseActive.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.chkWarehouseActive.Name = "chkWarehouseActive";
            this.chkWarehouseActive.Size = new System.Drawing.Size(129, 23);
            this.chkWarehouseActive.TabIndex = 8;
            this.chkWarehouseActive.Text = "Đang hoạt động";
            // 
            // btnWarehouseAdd
            // 
            this.btnWarehouseAdd.Location = new System.Drawing.Point(12, 61);
            this.btnWarehouseAdd.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnWarehouseAdd.Name = "btnWarehouseAdd";
            this.btnWarehouseAdd.Size = new System.Drawing.Size(82, 26);
            this.btnWarehouseAdd.TabIndex = 9;
            this.btnWarehouseAdd.Text = "Thêm kho";
            this.btnWarehouseAdd.Click += new System.EventHandler(this.btnWarehouseAdd_Click);
            // 
            // btnWarehouseUpdate
            // 
            this.btnWarehouseUpdate.Location = new System.Drawing.Point(112, 61);
            this.btnWarehouseUpdate.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnWarehouseUpdate.Name = "btnWarehouseUpdate";
            this.btnWarehouseUpdate.Size = new System.Drawing.Size(101, 26);
            this.btnWarehouseUpdate.TabIndex = 10;
            this.btnWarehouseUpdate.Text = "Cập nhật kho";
            this.btnWarehouseUpdate.Click += new System.EventHandler(this.btnWarehouseUpdate_Click);
            // 
            // btnWarehouseClear
            // 
            this.btnWarehouseClear.Location = new System.Drawing.Point(229, 61);
            this.btnWarehouseClear.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnWarehouseClear.Name = "btnWarehouseClear";
            this.btnWarehouseClear.Size = new System.Drawing.Size(82, 26);
            this.btnWarehouseClear.TabIndex = 11;
            this.btnWarehouseClear.Text = "Xóa nhập";
            this.btnWarehouseClear.Click += new System.EventHandler(this.btnWarehouseClear_Click);
            // 
            // dgvWarehouses
            // 
            this.dgvWarehouses.BackgroundColor = System.Drawing.Color.White;
            this.dgvWarehouses.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvWarehouses.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colWarehouseId,
            this.colWarehouseCode,
            this.colWarehouseName,
            this.colWarehouseAddress,
            this.colWarehouseActive});
            this.dgvWarehouses.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvWarehouses.Location = new System.Drawing.Point(2, 105);
            this.dgvWarehouses.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dgvWarehouses.Name = "dgvWarehouses";
            this.dgvWarehouses.Size = new System.Drawing.Size(816, 305);
            this.dgvWarehouses.TabIndex = 1;
            this.dgvWarehouses.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvWarehouses_CellClick);
            // 
            // colWarehouseId
            // 
            this.colWarehouseId.HeaderText = "ID";
            this.colWarehouseId.Name = "colWarehouseId";
            // 
            // colWarehouseCode
            // 
            this.colWarehouseCode.HeaderText = "Mã kho";
            this.colWarehouseCode.Name = "colWarehouseCode";
            // 
            // colWarehouseName
            // 
            this.colWarehouseName.HeaderText = "Tên kho";
            this.colWarehouseName.Name = "colWarehouseName";
            // 
            // colWarehouseAddress
            // 
            this.colWarehouseAddress.HeaderText = "Địa chỉ";
            this.colWarehouseAddress.Name = "colWarehouseAddress";
            // 
            // colWarehouseActive
            // 
            this.colWarehouseActive.HeaderText = "Hoạt động";
            this.colWarehouseActive.Name = "colWarehouseActive";
            // 
            // tabItems
            // 
            this.tabItems.Controls.Add(this.layoutItems);
            this.tabItems.Location = new System.Drawing.Point(4, 26);
            this.tabItems.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tabItems.Name = "tabItems";
            this.tabItems.Padding = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.tabItems.Size = new System.Drawing.Size(854, 422);
            this.tabItems.TabIndex = 2;
            this.tabItems.Text = "Danh mục hàng hóa";
            this.tabItems.UseVisualStyleBackColor = true;
            // 
            // layoutItems
            // 
            this.layoutItems.ColumnCount = 1;
            this.layoutItems.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutItems.Controls.Add(this.panelItemEditor, 0, 0);
            this.layoutItems.Controls.Add(this.dgvItems, 0, 1);
            this.layoutItems.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutItems.Location = new System.Drawing.Point(6, 5);
            this.layoutItems.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.layoutItems.Name = "layoutItems";
            this.layoutItems.RowCount = 2;
            this.layoutItems.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 114F));
            this.layoutItems.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutItems.Size = new System.Drawing.Size(842, 412);
            this.layoutItems.TabIndex = 0;
            // 
            // panelItemEditor
            // 
            this.panelItemEditor.Controls.Add(this.lblItemId);
            this.panelItemEditor.Controls.Add(this.txtItemId);
            this.panelItemEditor.Controls.Add(this.lblSku);
            this.panelItemEditor.Controls.Add(this.txtSku);
            this.panelItemEditor.Controls.Add(this.lblItemName);
            this.panelItemEditor.Controls.Add(this.txtItemName);
            this.panelItemEditor.Controls.Add(this.lblCategory);
            this.panelItemEditor.Controls.Add(this.txtCategory);
            this.panelItemEditor.Controls.Add(this.lblUnit);
            this.panelItemEditor.Controls.Add(this.txtUnit);
            this.panelItemEditor.Controls.Add(this.lblReorderLevel);
            this.panelItemEditor.Controls.Add(this.numReorderLevel);
            this.panelItemEditor.Controls.Add(this.chkItemActive);
            this.panelItemEditor.Controls.Add(this.btnItemAdd);
            this.panelItemEditor.Controls.Add(this.btnItemUpdate);
            this.panelItemEditor.Controls.Add(this.btnItemClear);
            this.panelItemEditor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelItemEditor.Location = new System.Drawing.Point(2, 2);
            this.panelItemEditor.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panelItemEditor.Name = "panelItemEditor";
            this.panelItemEditor.Size = new System.Drawing.Size(838, 110);
            this.panelItemEditor.TabIndex = 0;
            // 
            // lblItemId
            // 
            this.lblItemId.Location = new System.Drawing.Point(8, 0);
            this.lblItemId.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblItemId.Name = "lblItemId";
            this.lblItemId.Size = new System.Drawing.Size(52, 20);
            this.lblItemId.TabIndex = 0;
            this.lblItemId.Text = "ID";
            // 
            // txtItemId
            // 
            this.txtItemId.Location = new System.Drawing.Point(12, 22);
            this.txtItemId.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtItemId.Name = "txtItemId";
            this.txtItemId.ReadOnly = true;
            this.txtItemId.Size = new System.Drawing.Size(61, 25);
            this.txtItemId.TabIndex = 1;
            // 
            // lblSku
            // 
            this.lblSku.Location = new System.Drawing.Point(86, 0);
            this.lblSku.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSku.Name = "lblSku";
            this.lblSku.Size = new System.Drawing.Size(128, 21);
            this.lblSku.TabIndex = 2;
            this.lblSku.Text = "SKU";
            // 
            // txtSku
            // 
            this.txtSku.Location = new System.Drawing.Point(86, 22);
            this.txtSku.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtSku.Name = "txtSku";
            this.txtSku.Size = new System.Drawing.Size(128, 25);
            this.txtSku.TabIndex = 3;
            // 
            // lblItemName
            // 
            this.lblItemName.Location = new System.Drawing.Point(225, 0);
            this.lblItemName.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblItemName.Name = "lblItemName";
            this.lblItemName.Size = new System.Drawing.Size(172, 20);
            this.lblItemName.TabIndex = 4;
            this.lblItemName.Text = "Tên mặt hàng";
            // 
            // txtItemName
            // 
            this.txtItemName.Location = new System.Drawing.Point(229, 22);
            this.txtItemName.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtItemName.Name = "txtItemName";
            this.txtItemName.Size = new System.Drawing.Size(174, 25);
            this.txtItemName.TabIndex = 5;
            // 
            // lblCategory
            // 
            this.lblCategory.Location = new System.Drawing.Point(412, -2);
            this.lblCategory.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Size = new System.Drawing.Size(142, 23);
            this.lblCategory.TabIndex = 6;
            this.lblCategory.Text = "Nhóm hàng";
            // 
            // txtCategory
            // 
            this.txtCategory.Location = new System.Drawing.Point(416, 22);
            this.txtCategory.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtCategory.Name = "txtCategory";
            this.txtCategory.Size = new System.Drawing.Size(144, 25);
            this.txtCategory.TabIndex = 7;
            // 
            // lblUnit
            // 
            this.lblUnit.Location = new System.Drawing.Point(570, 0);
            this.lblUnit.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblUnit.Name = "lblUnit";
            this.lblUnit.Size = new System.Drawing.Size(112, 21);
            this.lblUnit.TabIndex = 8;
            this.lblUnit.Text = "Đơn vị";
            // 
            // txtUnit
            // 
            this.txtUnit.Location = new System.Drawing.Point(574, 22);
            this.txtUnit.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtUnit.Name = "txtUnit";
            this.txtUnit.Size = new System.Drawing.Size(114, 25);
            this.txtUnit.TabIndex = 9;
            // 
            // lblReorderLevel
            // 
            this.lblReorderLevel.Location = new System.Drawing.Point(697, 0);
            this.lblReorderLevel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblReorderLevel.Name = "lblReorderLevel";
            this.lblReorderLevel.Size = new System.Drawing.Size(135, 21);
            this.lblReorderLevel.TabIndex = 10;
            this.lblReorderLevel.Text = "Mức tồn tối thiểu";
            // 
            // numReorderLevel
            // 
            this.numReorderLevel.DecimalPlaces = 3;
            this.numReorderLevel.Location = new System.Drawing.Point(701, 22);
            this.numReorderLevel.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.numReorderLevel.Maximum = new decimal(new int[] {
            -1486618625,
            232830643,
            0,
            196608});
            this.numReorderLevel.Name = "numReorderLevel";
            this.numReorderLevel.Size = new System.Drawing.Size(124, 25);
            this.numReorderLevel.TabIndex = 11;
            // 
            // chkItemActive
            // 
            this.chkItemActive.AutoSize = true;
            this.chkItemActive.Checked = true;
            this.chkItemActive.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkItemActive.Location = new System.Drawing.Point(390, 62);
            this.chkItemActive.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.chkItemActive.Name = "chkItemActive";
            this.chkItemActive.Size = new System.Drawing.Size(129, 23);
            this.chkItemActive.TabIndex = 12;
            this.chkItemActive.Text = "Đang hoạt động";
            // 
            // btnItemAdd
            // 
            this.btnItemAdd.Location = new System.Drawing.Point(12, 59);
            this.btnItemAdd.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnItemAdd.Name = "btnItemAdd";
            this.btnItemAdd.Size = new System.Drawing.Size(116, 26);
            this.btnItemAdd.TabIndex = 13;
            this.btnItemAdd.Text = "Thêm mặt hàng";
            this.btnItemAdd.Click += new System.EventHandler(this.btnItemAdd_Click);
            // 
            // btnItemUpdate
            // 
            this.btnItemUpdate.Location = new System.Drawing.Point(136, 59);
            this.btnItemUpdate.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnItemUpdate.Name = "btnItemUpdate";
            this.btnItemUpdate.Size = new System.Drawing.Size(139, 26);
            this.btnItemUpdate.TabIndex = 14;
            this.btnItemUpdate.Text = "Cập nhật mặt hàng";
            this.btnItemUpdate.Click += new System.EventHandler(this.btnItemUpdate_Click);
            // 
            // btnItemClear
            // 
            this.btnItemClear.Location = new System.Drawing.Point(282, 59);
            this.btnItemClear.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnItemClear.Name = "btnItemClear";
            this.btnItemClear.Size = new System.Drawing.Size(90, 26);
            this.btnItemClear.TabIndex = 15;
            this.btnItemClear.Text = "Xóa nhập";
            this.btnItemClear.Click += new System.EventHandler(this.btnItemClear_Click);
            // 
            // dgvItems
            // 
            this.dgvItems.BackgroundColor = System.Drawing.Color.White;
            this.dgvItems.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvItems.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colItemId,
            this.colSku,
            this.colItemName,
            this.colCategory,
            this.colUnit,
            this.colReorder,
            this.colItemActive});
            this.dgvItems.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvItems.Location = new System.Drawing.Point(2, 116);
            this.dgvItems.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dgvItems.Name = "dgvItems";
            this.dgvItems.Size = new System.Drawing.Size(838, 294);
            this.dgvItems.TabIndex = 1;
            this.dgvItems.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvItems_CellClick);
            // 
            // colItemId
            // 
            this.colItemId.HeaderText = "ID";
            this.colItemId.Name = "colItemId";
            // 
            // colSku
            // 
            this.colSku.HeaderText = "SKU";
            this.colSku.Name = "colSku";
            // 
            // colItemName
            // 
            this.colItemName.HeaderText = "Tên mặt hàng";
            this.colItemName.Name = "colItemName";
            // 
            // colCategory
            // 
            this.colCategory.HeaderText = "Nhóm hàng";
            this.colCategory.Name = "colCategory";
            // 
            // colUnit
            // 
            this.colUnit.HeaderText = "Đơn vị";
            this.colUnit.Name = "colUnit";
            // 
            // colReorder
            // 
            dataGridViewCellStyle27.Format = "N3";
            this.colReorder.DefaultCellStyle = dataGridViewCellStyle27;
            this.colReorder.HeaderText = "Mức tồn tối thiểu";
            this.colReorder.Name = "colReorder";
            // 
            // colItemActive
            // 
            this.colItemActive.HeaderText = "Hoạt động";
            this.colItemActive.Name = "colItemActive";
            // 
            // tabMovements
            // 
            this.tabMovements.Controls.Add(this.layoutMovements);
            this.tabMovements.Location = new System.Drawing.Point(4, 26);
            this.tabMovements.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tabMovements.Name = "tabMovements";
            this.tabMovements.Padding = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.tabMovements.Size = new System.Drawing.Size(854, 422);
            this.tabMovements.TabIndex = 3;
            this.tabMovements.Text = "Phiếu nhập / xuất";
            this.tabMovements.UseVisualStyleBackColor = true;
            // 
            // layoutMovements
            // 
            this.layoutMovements.ColumnCount = 1;
            this.layoutMovements.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutMovements.Controls.Add(this.panelMovementEditor, 0, 0);
            this.layoutMovements.Controls.Add(this.dgvMovements, 0, 1);
            this.layoutMovements.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutMovements.Location = new System.Drawing.Point(6, 5);
            this.layoutMovements.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.layoutMovements.Name = "layoutMovements";
            this.layoutMovements.RowCount = 2;
            this.layoutMovements.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 127F));
            this.layoutMovements.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutMovements.Size = new System.Drawing.Size(842, 412);
            this.layoutMovements.TabIndex = 0;
            // 
            // panelMovementEditor
            // 
            this.panelMovementEditor.Controls.Add(this.lblMovementWarehouse);
            this.panelMovementEditor.Controls.Add(this.cboMovementWarehouse);
            this.panelMovementEditor.Controls.Add(this.lblMovementItem);
            this.panelMovementEditor.Controls.Add(this.cboMovementItem);
            this.panelMovementEditor.Controls.Add(this.lblMovementType);
            this.panelMovementEditor.Controls.Add(this.cboMovementType);
            this.panelMovementEditor.Controls.Add(this.lblMovementQuantity);
            this.panelMovementEditor.Controls.Add(this.numMovementQuantity);
            this.panelMovementEditor.Controls.Add(this.lblMovementUnitCost);
            this.panelMovementEditor.Controls.Add(this.numMovementUnitCost);
            this.panelMovementEditor.Controls.Add(this.lblMovementNote);
            this.panelMovementEditor.Controls.Add(this.txtMovementNote);
            this.panelMovementEditor.Controls.Add(this.btnMovementRecord);
            this.panelMovementEditor.Controls.Add(this.btnMovementRefresh);
            this.panelMovementEditor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMovementEditor.Location = new System.Drawing.Point(2, 2);
            this.panelMovementEditor.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panelMovementEditor.Name = "panelMovementEditor";
            this.panelMovementEditor.Size = new System.Drawing.Size(838, 123);
            this.panelMovementEditor.TabIndex = 0;
            // 
            // lblMovementWarehouse
            // 
            this.lblMovementWarehouse.Location = new System.Drawing.Point(8, -2);
            this.lblMovementWarehouse.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblMovementWarehouse.Name = "lblMovementWarehouse";
            this.lblMovementWarehouse.Size = new System.Drawing.Size(113, 22);
            this.lblMovementWarehouse.TabIndex = 0;
            this.lblMovementWarehouse.Text = "Kho";
            // 
            // cboMovementWarehouse
            // 
            this.cboMovementWarehouse.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMovementWarehouse.Location = new System.Drawing.Point(12, 20);
            this.cboMovementWarehouse.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cboMovementWarehouse.Name = "cboMovementWarehouse";
            this.cboMovementWarehouse.Size = new System.Drawing.Size(196, 25);
            this.cboMovementWarehouse.TabIndex = 1;
            this.cboMovementWarehouse.SelectedIndexChanged += new System.EventHandler(this.cboMovementWarehouse_SelectedIndexChanged);
            // 
            // lblMovementItem
            // 
            this.lblMovementItem.Location = new System.Drawing.Point(221, 0);
            this.lblMovementItem.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblMovementItem.Name = "lblMovementItem";
            this.lblMovementItem.Size = new System.Drawing.Size(130, 20);
            this.lblMovementItem.TabIndex = 2;
            this.lblMovementItem.Text = "Mặt hàng";
            // 
            // cboMovementItem
            // 
            this.cboMovementItem.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMovementItem.Location = new System.Drawing.Point(225, 20);
            this.cboMovementItem.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cboMovementItem.Name = "cboMovementItem";
            this.cboMovementItem.Size = new System.Drawing.Size(226, 25);
            this.cboMovementItem.TabIndex = 3;
            // 
            // lblMovementType
            // 
            this.lblMovementType.Location = new System.Drawing.Point(8, 59);
            this.lblMovementType.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblMovementType.Name = "lblMovementType";
            this.lblMovementType.Size = new System.Drawing.Size(135, 20);
            this.lblMovementType.TabIndex = 4;
            this.lblMovementType.Text = "Loại giao dịch";
            // 
            // cboMovementType
            // 
            this.cboMovementType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMovementType.Location = new System.Drawing.Point(12, 81);
            this.cboMovementType.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cboMovementType.Name = "cboMovementType";
            this.cboMovementType.Size = new System.Drawing.Size(136, 25);
            this.cboMovementType.TabIndex = 5;
            this.cboMovementType.SelectedIndexChanged += new System.EventHandler(this.cboMovementType_SelectedIndexChanged);
            // 
            // lblMovementQuantity
            // 
            this.lblMovementQuantity.Location = new System.Drawing.Point(161, 59);
            this.lblMovementQuantity.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblMovementQuantity.Name = "lblMovementQuantity";
            this.lblMovementQuantity.Size = new System.Drawing.Size(112, 22);
            this.lblMovementQuantity.TabIndex = 6;
            this.lblMovementQuantity.Text = "Số lượng";
            // 
            // numMovementQuantity
            // 
            this.numMovementQuantity.DecimalPlaces = 3;
            this.numMovementQuantity.Location = new System.Drawing.Point(165, 81);
            this.numMovementQuantity.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.numMovementQuantity.Maximum = new decimal(new int[] {
            -1486618625,
            232830643,
            0,
            196608});
            this.numMovementQuantity.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            196608});
            this.numMovementQuantity.Name = "numMovementQuantity";
            this.numMovementQuantity.Size = new System.Drawing.Size(112, 25);
            this.numMovementQuantity.TabIndex = 7;
            this.numMovementQuantity.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // lblMovementUnitCost
            // 
            this.lblMovementUnitCost.Location = new System.Drawing.Point(288, 59);
            this.lblMovementUnitCost.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblMovementUnitCost.Name = "lblMovementUnitCost";
            this.lblMovementUnitCost.Size = new System.Drawing.Size(165, 22);
            this.lblMovementUnitCost.TabIndex = 8;
            this.lblMovementUnitCost.Text = "Đơn giá nhập (VNĐ)";
            // 
            // numMovementUnitCost
            // 
            this.numMovementUnitCost.Location = new System.Drawing.Point(292, 81);
            this.numMovementUnitCost.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.numMovementUnitCost.Maximum = new decimal(new int[] {
            -1486618625,
            232830643,
            0,
            131072});
            this.numMovementUnitCost.Name = "numMovementUnitCost";
            this.numMovementUnitCost.Size = new System.Drawing.Size(159, 25);
            this.numMovementUnitCost.TabIndex = 9;
            this.numMovementUnitCost.ThousandsSeparator = true;
            // 
            // lblMovementNote
            // 
            this.lblMovementNote.Location = new System.Drawing.Point(476, 61);
            this.lblMovementNote.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblMovementNote.Name = "lblMovementNote";
            this.lblMovementNote.Size = new System.Drawing.Size(58, 20);
            this.lblMovementNote.TabIndex = 10;
            this.lblMovementNote.Text = "Ghi chú";
            // 
            // txtMovementNote
            // 
            this.txtMovementNote.Location = new System.Drawing.Point(480, 81);
            this.txtMovementNote.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtMovementNote.Name = "txtMovementNote";
            this.txtMovementNote.Size = new System.Drawing.Size(312, 25);
            this.txtMovementNote.TabIndex = 11;
            // 
            // btnMovementRecord
            // 
            this.btnMovementRecord.Location = new System.Drawing.Point(480, 20);
            this.btnMovementRecord.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnMovementRecord.Name = "btnMovementRecord";
            this.btnMovementRecord.Size = new System.Drawing.Size(157, 25);
            this.btnMovementRecord.TabIndex = 12;
            this.btnMovementRecord.Text = "Ghi phiếu nhập / xuất";
            this.btnMovementRecord.Click += new System.EventHandler(this.btnMovementRecord_Click);
            // 
            // btnMovementRefresh
            // 
            this.btnMovementRefresh.Location = new System.Drawing.Point(668, 20);
            this.btnMovementRefresh.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnMovementRefresh.Name = "btnMovementRefresh";
            this.btnMovementRefresh.Size = new System.Drawing.Size(124, 25);
            this.btnMovementRefresh.TabIndex = 13;
            this.btnMovementRefresh.Text = "Làm mới lịch sử";
            this.btnMovementRefresh.Click += new System.EventHandler(this.btnMovementRefresh_Click);
            // 
            // dgvMovements
            // 
            this.dgvMovements.BackgroundColor = System.Drawing.Color.White;
            this.dgvMovements.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMovements.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMovementReference,
            this.colMovementItem,
            this.colMovementWarehouse,
            this.colMovementType,
            this.colMovementQuantity,
            this.colMovementCost,
            this.colMovementCreatedBy,
            this.colMovementCreatedAt});
            this.dgvMovements.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvMovements.Location = new System.Drawing.Point(2, 129);
            this.dgvMovements.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dgvMovements.Name = "dgvMovements";
            this.dgvMovements.Size = new System.Drawing.Size(838, 281);
            this.dgvMovements.TabIndex = 1;
            // 
            // colMovementReference
            // 
            this.colMovementReference.HeaderText = "Số phiếu";
            this.colMovementReference.Name = "colMovementReference";
            // 
            // colMovementItem
            // 
            this.colMovementItem.HeaderText = "Mặt hàng";
            this.colMovementItem.Name = "colMovementItem";
            // 
            // colMovementWarehouse
            // 
            this.colMovementWarehouse.HeaderText = "Kho";
            this.colMovementWarehouse.Name = "colMovementWarehouse";
            // 
            // colMovementType
            // 
            this.colMovementType.HeaderText = "Nhập / xuất";
            this.colMovementType.Name = "colMovementType";
            // 
            // colMovementQuantity
            // 
            dataGridViewCellStyle28.Format = "N3";
            this.colMovementQuantity.DefaultCellStyle = dataGridViewCellStyle28;
            this.colMovementQuantity.HeaderText = "Số lượng";
            this.colMovementQuantity.Name = "colMovementQuantity";
            // 
            // colMovementCost
            // 
            dataGridViewCellStyle29.Format = "N0";
            this.colMovementCost.DefaultCellStyle = dataGridViewCellStyle29;
            this.colMovementCost.HeaderText = "Đơn giá nhập";
            this.colMovementCost.Name = "colMovementCost";
            // 
            // colMovementCreatedBy
            // 
            this.colMovementCreatedBy.HeaderText = "Nhân viên";
            this.colMovementCreatedBy.Name = "colMovementCreatedBy";
            // 
            // colMovementCreatedAt
            // 
            dataGridViewCellStyle30.Format = "dd/MM/yyyy HH:mm";
            this.colMovementCreatedAt.DefaultCellStyle = dataGridViewCellStyle30;
            this.colMovementCreatedAt.HeaderText = "Thời gian";
            this.colMovementCreatedAt.Name = "colMovementCreatedAt";
            // 
            // FrmInventory
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(880, 468);
            this.Controls.Add(this.tabMain);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.MinimumSize = new System.Drawing.Size(874, 482);
            this.Name = "FrmInventory";
            this.Padding = new System.Windows.Forms.Padding(9, 8, 9, 8);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Quản lý kho và tồn kho";
            this.Load += new System.EventHandler(this.FrmInventory_Load);
            this.tabMain.ResumeLayout(false);
            this.tabBalances.ResumeLayout(false);
            this.layoutBalances.ResumeLayout(false);
            this.panelBalanceFilters.ResumeLayout(false);
            this.panelBalanceFilters.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBalances)).EndInit();
            this.tabWarehouses.ResumeLayout(false);
            this.layoutWarehouses.ResumeLayout(false);
            this.panelWarehouseEditor.ResumeLayout(false);
            this.panelWarehouseEditor.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvWarehouses)).EndInit();
            this.tabItems.ResumeLayout(false);
            this.layoutItems.ResumeLayout(false);
            this.panelItemEditor.ResumeLayout(false);
            this.panelItemEditor.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numReorderLevel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItems)).EndInit();
            this.tabMovements.ResumeLayout(false);
            this.layoutMovements.ResumeLayout(false);
            this.panelMovementEditor.ResumeLayout(false);
            this.panelMovementEditor.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numMovementQuantity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMovementUnitCost)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMovements)).EndInit();
            this.ResumeLayout(false);

    }

}
