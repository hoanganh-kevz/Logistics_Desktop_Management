#nullable enable

namespace LogisticsDesktop.GUI.Forms;

partial class FrmDispatch
{
    private System.ComponentModel.IContainer? components = null;
    private TabControl tabMain = null!;
    private TabPage tabPlan = null!;
    private TabPage tabMonitor = null!;
    private SplitContainer splitPlan = null!;
    private SplitContainer splitMonitor = null!;
    private Panel panelCandidateSearch = null!;
    private Panel panelPlannedActions = null!;
    private Panel panelRouteSetup = null!;
    private Panel panelRouteListHeader = null!;
    private Panel panelStopsHeader = null!;
    private Panel panelTrackingActions = null!;
    private Label lblCandidateTitle = null!;
    private Label lblPlannedTitle = null!;
    private Label lblRoutesTitle = null!;
    private Label lblStopsTitle = null!;
    private Label lblOrderSearch = null!;
    private Label lblAssignment = null!;
    private Label lblPlannedStart = null!;
    private Label lblRouteNotes = null!;
    private Label lblRouteLoad = null!;
    private Label lblProgressNote = null!;
    private TextBox txtOrderSearch = null!;
    private TextBox txtRouteNotes = null!;
    private TextBox txtProgressNote = null!;
    private ComboBox cboAssignments = null!;
    private DateTimePicker dtpPlannedStart = null!;
    private Button btnSearchOrders = null!;
    private Button btnAddStop = null!;
    private Button btnRemoveStop = null!;
    private Button btnMoveStopUp = null!;
    private Button btnMoveStopDown = null!;
    private Button btnCreateRoute = null!;
    private Button btnRefreshRoutes = null!;
    private Button btnStartRoute = null!;
    private Button btnCancelRoute = null!;
    private Button btnBeginStop = null!;
    private Button btnDeliverStop = null!;
    private Button btnFailStop = null!;
    private DataGridView dgvCandidates = null!;
    private DataGridView dgvPlannedStops = null!;
    private DataGridView dgvRoutes = null!;
    private DataGridView dgvStops = null!;
    private DataGridViewTextBoxColumn colCandidateCode = null!;
    private DataGridViewTextBoxColumn colCandidateCustomer = null!;
    private DataGridViewTextBoxColumn colCandidateRecipient = null!;
    private DataGridViewTextBoxColumn colCandidatePhone = null!;
    private DataGridViewTextBoxColumn colCandidateAddress = null!;
    private DataGridViewTextBoxColumn colCandidateWeight = null!;
    private DataGridViewTextBoxColumn colCandidateStatus = null!;
    private DataGridViewTextBoxColumn colPlannedSequence = null!;
    private DataGridViewTextBoxColumn colPlannedCode = null!;
    private DataGridViewTextBoxColumn colPlannedRecipient = null!;
    private DataGridViewTextBoxColumn colPlannedAddress = null!;
    private DataGridViewTextBoxColumn colPlannedStatus = null!;
    private DataGridViewTextBoxColumn colRouteCode = null!;
    private DataGridViewTextBoxColumn colRouteDriver = null!;
    private DataGridViewTextBoxColumn colRouteVehicle = null!;
    private DataGridViewTextBoxColumn colRoutePlate = null!;
    private DataGridViewTextBoxColumn colRoutePlannedStart = null!;
    private DataGridViewTextBoxColumn colRouteProgress = null!;
    private DataGridViewTextBoxColumn colRouteStopCount = null!;
    private DataGridViewTextBoxColumn colRouteDelivered = null!;
    private DataGridViewTextBoxColumn colStopSequence = null!;
    private DataGridViewTextBoxColumn colStopOrderCode = null!;
    private DataGridViewTextBoxColumn colStopRecipient = null!;
    private DataGridViewTextBoxColumn colStopPhone = null!;
    private DataGridViewTextBoxColumn colStopAddress = null!;
    private DataGridViewTextBoxColumn colStopStatus = null!;
    private DataGridViewTextBoxColumn colStopStartedAt = null!;
    private DataGridViewTextBoxColumn colStopCompletedAt = null!;
    private DataGridViewTextBoxColumn colStopNote = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        tabMain = new TabControl();
        tabPlan = new TabPage();
        tabMonitor = new TabPage();
        splitPlan = new SplitContainer();
        splitMonitor = new SplitContainer();
        panelCandidateSearch = new Panel();
        panelPlannedActions = new Panel();
        panelRouteSetup = new Panel();
        panelRouteListHeader = new Panel();
        panelStopsHeader = new Panel();
        panelTrackingActions = new Panel();
        lblCandidateTitle = new Label();
        lblPlannedTitle = new Label();
        lblRoutesTitle = new Label();
        lblStopsTitle = new Label();
        lblOrderSearch = new Label();
        lblAssignment = new Label();
        lblPlannedStart = new Label();
        lblRouteNotes = new Label();
        lblRouteLoad = new Label();
        lblProgressNote = new Label();
        txtOrderSearch = new TextBox();
        txtRouteNotes = new TextBox();
        txtProgressNote = new TextBox();
        cboAssignments = new ComboBox();
        dtpPlannedStart = new DateTimePicker();
        btnSearchOrders = new Button();
        btnAddStop = new Button();
        btnRemoveStop = new Button();
        btnMoveStopUp = new Button();
        btnMoveStopDown = new Button();
        btnCreateRoute = new Button();
        btnRefreshRoutes = new Button();
        btnStartRoute = new Button();
        btnCancelRoute = new Button();
        btnBeginStop = new Button();
        btnDeliverStop = new Button();
        btnFailStop = new Button();
        dgvCandidates = new DataGridView();
        dgvPlannedStops = new DataGridView();
        dgvRoutes = new DataGridView();
        dgvStops = new DataGridView();
        colCandidateCode = new DataGridViewTextBoxColumn();
        colCandidateCustomer = new DataGridViewTextBoxColumn();
        colCandidateRecipient = new DataGridViewTextBoxColumn();
        colCandidatePhone = new DataGridViewTextBoxColumn();
        colCandidateAddress = new DataGridViewTextBoxColumn();
        colCandidateWeight = new DataGridViewTextBoxColumn();
        colCandidateStatus = new DataGridViewTextBoxColumn();
        colPlannedSequence = new DataGridViewTextBoxColumn();
        colPlannedCode = new DataGridViewTextBoxColumn();
        colPlannedRecipient = new DataGridViewTextBoxColumn();
        colPlannedAddress = new DataGridViewTextBoxColumn();
        colPlannedStatus = new DataGridViewTextBoxColumn();
        colRouteCode = new DataGridViewTextBoxColumn();
        colRouteDriver = new DataGridViewTextBoxColumn();
        colRouteVehicle = new DataGridViewTextBoxColumn();
        colRoutePlate = new DataGridViewTextBoxColumn();
        colRoutePlannedStart = new DataGridViewTextBoxColumn();
        colRouteProgress = new DataGridViewTextBoxColumn();
        colRouteStopCount = new DataGridViewTextBoxColumn();
        colRouteDelivered = new DataGridViewTextBoxColumn();
        colStopSequence = new DataGridViewTextBoxColumn();
        colStopOrderCode = new DataGridViewTextBoxColumn();
        colStopRecipient = new DataGridViewTextBoxColumn();
        colStopPhone = new DataGridViewTextBoxColumn();
        colStopAddress = new DataGridViewTextBoxColumn();
        colStopStatus = new DataGridViewTextBoxColumn();
        colStopStartedAt = new DataGridViewTextBoxColumn();
        colStopCompletedAt = new DataGridViewTextBoxColumn();
        colStopNote = new DataGridViewTextBoxColumn();
        ((System.ComponentModel.ISupportInitialize)splitPlan).BeginInit();
        splitPlan.Panel1.SuspendLayout();
        splitPlan.Panel2.SuspendLayout();
        splitPlan.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)splitMonitor).BeginInit();
        splitMonitor.Panel1.SuspendLayout();
        splitMonitor.Panel2.SuspendLayout();
        splitMonitor.SuspendLayout();
        panelCandidateSearch.SuspendLayout();
        panelPlannedActions.SuspendLayout();
        panelRouteSetup.SuspendLayout();
        panelRouteListHeader.SuspendLayout();
        panelStopsHeader.SuspendLayout();
        panelTrackingActions.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvCandidates).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvPlannedStops).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvRoutes).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvStops).BeginInit();
        SuspendLayout();
        // 
        // tabMain
        // 
        tabMain.Controls.Add(tabPlan);
        tabMain.Controls.Add(tabMonitor);
        tabMain.Dock = DockStyle.Fill;
        tabMain.Font = new Font("Segoe UI", 9F);
        tabMain.Location = new Point(0, 0);
        tabMain.Name = "tabMain";
        tabMain.SelectedIndex = 0;
        tabMain.Size = new Size(1280, 800);
        tabMain.TabIndex = 0;
        // 
        // tabPlan
        // 
        tabPlan.Controls.Add(splitPlan);
        tabPlan.Location = new Point(4, 24);
        tabPlan.Name = "tabPlan";
        tabPlan.Padding = new Padding(8);
        tabPlan.Size = new Size(1272, 772);
        tabPlan.TabIndex = 0;
        tabPlan.Text = "Lập tuyến giao hàng";
        tabPlan.UseVisualStyleBackColor = true;
        // 
        // splitPlan
        // 
        splitPlan.Dock = DockStyle.Fill;
        splitPlan.Location = new Point(8, 8);
        splitPlan.Name = "splitPlan";
        splitPlan.Panel1.Controls.Add(dgvCandidates);
        splitPlan.Panel1.Controls.Add(panelCandidateSearch);
        splitPlan.Panel1.Controls.Add(lblCandidateTitle);
        splitPlan.Panel1.Controls.Add(btnAddStop);
        splitPlan.Panel1MinSize = 540;
        splitPlan.Panel2.Controls.Add(dgvPlannedStops);
        splitPlan.Panel2.Controls.Add(panelPlannedActions);
        splitPlan.Panel2.Controls.Add(panelRouteSetup);
        splitPlan.Panel2.Controls.Add(lblPlannedTitle);
        splitPlan.Panel2MinSize = 540;
        splitPlan.Size = new Size(1256, 756);
        splitPlan.SplitterDistance = 628;
        splitPlan.TabIndex = 0;
        // 
        // lblCandidateTitle
        // 
        lblCandidateTitle.Dock = DockStyle.Top;
        lblCandidateTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblCandidateTitle.Location = new Point(0, 0);
        lblCandidateTitle.Name = "lblCandidateTitle";
        lblCandidateTitle.Padding = new Padding(0, 0, 0, 4);
        lblCandidateTitle.Size = new Size(610, 30);
        lblCandidateTitle.TabIndex = 0;
        lblCandidateTitle.Text = "Đơn hàng có thể điều phối";
        lblCandidateTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // panelCandidateSearch
        // 
        panelCandidateSearch.Controls.Add(btnSearchOrders);
        panelCandidateSearch.Controls.Add(txtOrderSearch);
        panelCandidateSearch.Controls.Add(lblOrderSearch);
        panelCandidateSearch.Dock = DockStyle.Top;
        panelCandidateSearch.Location = new Point(0, 30);
        panelCandidateSearch.Name = "panelCandidateSearch";
        panelCandidateSearch.Size = new Size(610, 42);
        panelCandidateSearch.TabIndex = 1;
        // 
        // lblOrderSearch
        // 
        lblOrderSearch.AutoSize = true;
        lblOrderSearch.Location = new Point(3, 12);
        lblOrderSearch.Name = "lblOrderSearch";
        lblOrderSearch.Size = new Size(53, 15);
        lblOrderSearch.TabIndex = 0;
        lblOrderSearch.Text = "Từ khóa:";
        // 
        // txtOrderSearch
        // 
        txtOrderSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtOrderSearch.Location = new Point(64, 8);
        txtOrderSearch.Name = "txtOrderSearch";
        txtOrderSearch.Size = new Size(418, 23);
        txtOrderSearch.TabIndex = 1;
        txtOrderSearch.KeyDown += txtOrderSearch_KeyDown;
        // 
        // btnSearchOrders
        // 
        btnSearchOrders.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnSearchOrders.Location = new Point(488, 7);
        btnSearchOrders.Name = "btnSearchOrders";
        btnSearchOrders.Size = new Size(115, 26);
        btnSearchOrders.TabIndex = 2;
        btnSearchOrders.Text = "Tìm đơn hàng";
        btnSearchOrders.UseVisualStyleBackColor = true;
        btnSearchOrders.Click += btnSearchOrders_Click;
        // 
        // dgvCandidates
        // 
        dgvCandidates.AllowUserToAddRows = false;
        dgvCandidates.AllowUserToDeleteRows = false;
        dgvCandidates.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvCandidates.BackgroundColor = Color.White;
        dgvCandidates.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvCandidates.Columns.AddRange(new DataGridViewColumn[] { colCandidateCode, colCandidateCustomer, colCandidateRecipient, colCandidatePhone, colCandidateAddress, colCandidateWeight, colCandidateStatus });
        dgvCandidates.Location = new Point(0, 76);
        dgvCandidates.Name = "dgvCandidates";
        dgvCandidates.ReadOnly = true;
        dgvCandidates.RowHeadersVisible = false;
        dgvCandidates.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvCandidates.Size = new Size(610, 630);
        dgvCandidates.TabIndex = 2;
        // 
        // btnAddStop
        // 
        btnAddStop.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnAddStop.Location = new Point(455, 714);
        btnAddStop.Name = "btnAddStop";
        btnAddStop.Size = new Size(148, 34);
        btnAddStop.TabIndex = 3;
        btnAddStop.Text = "Thêm vào tuyến  →";
        btnAddStop.UseVisualStyleBackColor = true;
        btnAddStop.Click += btnAddStop_Click;
        // 
        // lblPlannedTitle
        // 
        lblPlannedTitle.Dock = DockStyle.Top;
        lblPlannedTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblPlannedTitle.Location = new Point(0, 0);
        lblPlannedTitle.Name = "lblPlannedTitle";
        lblPlannedTitle.Padding = new Padding(0, 0, 0, 4);
        lblPlannedTitle.Size = new Size(638, 30);
        lblPlannedTitle.TabIndex = 0;
        lblPlannedTitle.Text = "Thứ tự các điểm giao";
        lblPlannedTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // panelRouteSetup
        // 
        panelRouteSetup.Controls.Add(btnCreateRoute);
        panelRouteSetup.Controls.Add(lblRouteLoad);
        panelRouteSetup.Controls.Add(txtRouteNotes);
        panelRouteSetup.Controls.Add(lblRouteNotes);
        panelRouteSetup.Controls.Add(dtpPlannedStart);
        panelRouteSetup.Controls.Add(lblPlannedStart);
        panelRouteSetup.Controls.Add(cboAssignments);
        panelRouteSetup.Controls.Add(lblAssignment);
        panelRouteSetup.Dock = DockStyle.Top;
        panelRouteSetup.Location = new Point(0, 30);
        panelRouteSetup.Name = "panelRouteSetup";
        panelRouteSetup.Size = new Size(638, 164);
        panelRouteSetup.TabIndex = 1;
        // 
        // lblAssignment
        // 
        lblAssignment.AutoSize = true;
        lblAssignment.Location = new Point(4, 10);
        lblAssignment.Name = "lblAssignment";
        lblAssignment.Size = new Size(112, 15);
        lblAssignment.TabIndex = 0;
        lblAssignment.Text = "Xe và tài xế đang gán:";
        // 
        // cboAssignments
        // 
        cboAssignments.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        cboAssignments.DropDownStyle = ComboBoxStyle.DropDownList;
        cboAssignments.FormattingEnabled = true;
        cboAssignments.Location = new Point(165, 7);
        cboAssignments.Name = "cboAssignments";
        cboAssignments.Size = new Size(465, 23);
        cboAssignments.TabIndex = 1;
        cboAssignments.SelectedIndexChanged += cboAssignments_SelectedIndexChanged;
        // 
        // lblPlannedStart
        // 
        lblPlannedStart.AutoSize = true;
        lblPlannedStart.Location = new Point(4, 44);
        lblPlannedStart.Name = "lblPlannedStart";
        lblPlannedStart.Size = new Size(106, 15);
        lblPlannedStart.TabIndex = 2;
        lblPlannedStart.Text = "Giờ dự kiến đi giao:";
        // 
        // dtpPlannedStart
        // 
        dtpPlannedStart.CustomFormat = "dd/MM/yyyy HH:mm";
        dtpPlannedStart.Format = DateTimePickerFormat.Custom;
        dtpPlannedStart.Location = new Point(165, 40);
        dtpPlannedStart.Name = "dtpPlannedStart";
        dtpPlannedStart.Size = new Size(190, 23);
        dtpPlannedStart.TabIndex = 3;
        // 
        // lblRouteNotes
        // 
        lblRouteNotes.AutoSize = true;
        lblRouteNotes.Location = new Point(4, 78);
        lblRouteNotes.Name = "lblRouteNotes";
        lblRouteNotes.Size = new Size(53, 15);
        lblRouteNotes.TabIndex = 4;
        lblRouteNotes.Text = "Ghi chú:";
        // 
        // txtRouteNotes
        // 
        txtRouteNotes.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtRouteNotes.Location = new Point(165, 75);
        txtRouteNotes.Multiline = true;
        txtRouteNotes.Name = "txtRouteNotes";
        txtRouteNotes.ScrollBars = ScrollBars.Vertical;
        txtRouteNotes.Size = new Size(465, 44);
        txtRouteNotes.TabIndex = 5;
        // 
        // btnCreateRoute
        // 
        btnCreateRoute.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnCreateRoute.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnCreateRoute.Location = new Point(430, 126);
        btnCreateRoute.Name = "btnCreateRoute";
        btnCreateRoute.Size = new Size(200, 31);
        btnCreateRoute.TabIndex = 6;
        btnCreateRoute.Text = "Lập tuyến từ danh sách";
        btnCreateRoute.UseVisualStyleBackColor = true;
        btnCreateRoute.Click += btnCreateRoute_Click;
        // 
        // lblRouteLoad
        // 
        lblRouteLoad.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblRouteLoad.ForeColor = Color.FromArgb(55, 65, 81);
        lblRouteLoad.Location = new Point(126, 130);
        lblRouteLoad.Name = "lblRouteLoad";
        lblRouteLoad.Size = new Size(290, 25);
        lblRouteLoad.TabIndex = 7;
        lblRouteLoad.Text = "Tải dự kiến: chưa có đơn";
        lblRouteLoad.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // dgvPlannedStops
        // 
        dgvPlannedStops.AllowUserToAddRows = false;
        dgvPlannedStops.AllowUserToDeleteRows = false;
        dgvPlannedStops.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvPlannedStops.BackgroundColor = Color.White;
        dgvPlannedStops.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvPlannedStops.Columns.AddRange(new DataGridViewColumn[] { colPlannedSequence, colPlannedCode, colPlannedRecipient, colPlannedAddress, colPlannedStatus });
        dgvPlannedStops.Location = new Point(0, 194);
        dgvPlannedStops.Name = "dgvPlannedStops";
        dgvPlannedStops.ReadOnly = true;
        dgvPlannedStops.RowHeadersVisible = false;
        dgvPlannedStops.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvPlannedStops.Size = new Size(638, 460);
        dgvPlannedStops.TabIndex = 2;
        // 
        // panelPlannedActions
        // 
        panelPlannedActions.Controls.Add(btnMoveStopDown);
        panelPlannedActions.Controls.Add(btnMoveStopUp);
        panelPlannedActions.Controls.Add(btnRemoveStop);
        panelPlannedActions.Dock = DockStyle.Bottom;
        panelPlannedActions.Location = new Point(0, 654);
        panelPlannedActions.Name = "panelPlannedActions";
        panelPlannedActions.Size = new Size(638, 102);
        panelPlannedActions.TabIndex = 3;
        // 
        // btnRemoveStop
        // 
        btnRemoveStop.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnRemoveStop.Location = new Point(286, 13);
        btnRemoveStop.Name = "btnRemoveStop";
        btnRemoveStop.Size = new Size(170, 32);
        btnRemoveStop.TabIndex = 0;
        btnRemoveStop.Text = "Bỏ đơn khỏi tuyến";
        btnRemoveStop.UseVisualStyleBackColor = true;
        btnRemoveStop.Click += btnRemoveStop_Click;
        // 
        // btnMoveStopUp
        // 
        btnMoveStopUp.Location = new Point(4, 13);
        btnMoveStopUp.Name = "btnMoveStopUp";
        btnMoveStopUp.Size = new Size(135, 32);
        btnMoveStopUp.TabIndex = 1;
        btnMoveStopUp.Text = "↑ Lên trước";
        btnMoveStopUp.UseVisualStyleBackColor = true;
        btnMoveStopUp.Click += btnMoveStopUp_Click;
        // 
        // btnMoveStopDown
        // 
        btnMoveStopDown.Location = new Point(145, 13);
        btnMoveStopDown.Name = "btnMoveStopDown";
        btnMoveStopDown.Size = new Size(135, 32);
        btnMoveStopDown.TabIndex = 2;
        btnMoveStopDown.Text = "↓ Xuống sau";
        btnMoveStopDown.UseVisualStyleBackColor = true;
        btnMoveStopDown.Click += btnMoveStopDown_Click;
        // 
        // tabMonitor
        // 
        tabMonitor.Controls.Add(splitMonitor);
        tabMonitor.Location = new Point(4, 24);
        tabMonitor.Name = "tabMonitor";
        tabMonitor.Padding = new Padding(8);
        tabMonitor.Size = new Size(1272, 772);
        tabMonitor.TabIndex = 1;
        tabMonitor.Text = "Theo dõi tuyến";
        tabMonitor.UseVisualStyleBackColor = true;
        // 
        // splitMonitor
        // 
        splitMonitor.Dock = DockStyle.Fill;
        splitMonitor.Location = new Point(8, 8);
        splitMonitor.Name = "splitMonitor";
        splitMonitor.Orientation = Orientation.Horizontal;
        splitMonitor.Panel1.Controls.Add(dgvRoutes);
        splitMonitor.Panel1.Controls.Add(panelRouteListHeader);
        splitMonitor.Panel2.Controls.Add(dgvStops);
        splitMonitor.Panel2.Controls.Add(panelTrackingActions);
        splitMonitor.Panel2.Controls.Add(panelStopsHeader);
        splitMonitor.Panel1MinSize = 160;
        splitMonitor.Panel2MinSize = 220;
        splitMonitor.Size = new Size(1256, 756);
        splitMonitor.SplitterDistance = 300;
        splitMonitor.TabIndex = 0;
        // 
        // panelRouteListHeader
        // 
        panelRouteListHeader.Controls.Add(btnRefreshRoutes);
        panelRouteListHeader.Controls.Add(lblRoutesTitle);
        panelRouteListHeader.Dock = DockStyle.Top;
        panelRouteListHeader.Location = new Point(0, 0);
        panelRouteListHeader.Name = "panelRouteListHeader";
        panelRouteListHeader.Size = new Size(1256, 42);
        panelRouteListHeader.TabIndex = 0;
        // 
        // lblRoutesTitle
        // 
        lblRoutesTitle.Dock = DockStyle.Left;
        lblRoutesTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblRoutesTitle.Location = new Point(0, 0);
        lblRoutesTitle.Name = "lblRoutesTitle";
        lblRoutesTitle.Size = new Size(420, 42);
        lblRoutesTitle.TabIndex = 0;
        lblRoutesTitle.Text = "Các tuyến giao hàng";
        lblRoutesTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // btnRefreshRoutes
        // 
        btnRefreshRoutes.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnRefreshRoutes.Location = new Point(1137, 7);
        btnRefreshRoutes.Name = "btnRefreshRoutes";
        btnRefreshRoutes.Size = new Size(115, 28);
        btnRefreshRoutes.TabIndex = 1;
        btnRefreshRoutes.Text = "Làm mới";
        btnRefreshRoutes.UseVisualStyleBackColor = true;
        btnRefreshRoutes.Click += btnRefreshRoutes_Click;
        // 
        // dgvRoutes
        // 
        dgvRoutes.AllowUserToAddRows = false;
        dgvRoutes.AllowUserToDeleteRows = false;
        dgvRoutes.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvRoutes.BackgroundColor = Color.White;
        dgvRoutes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvRoutes.Columns.AddRange(new DataGridViewColumn[] { colRouteCode, colRouteDriver, colRouteVehicle, colRoutePlate, colRoutePlannedStart, colRouteProgress, colRouteStopCount, colRouteDelivered });
        dgvRoutes.Location = new Point(0, 42);
        dgvRoutes.Name = "dgvRoutes";
        dgvRoutes.ReadOnly = true;
        dgvRoutes.RowHeadersVisible = false;
        dgvRoutes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvRoutes.Size = new Size(1256, 258);
        dgvRoutes.TabIndex = 1;
        dgvRoutes.CellClick += dgvRoutes_CellClick;
        // 
        // panelStopsHeader
        // 
        panelStopsHeader.Controls.Add(lblStopsTitle);
        panelStopsHeader.Dock = DockStyle.Top;
        panelStopsHeader.Location = new Point(0, 0);
        panelStopsHeader.Name = "panelStopsHeader";
        panelStopsHeader.Size = new Size(1256, 38);
        panelStopsHeader.TabIndex = 0;
        // 
        // lblStopsTitle
        // 
        lblStopsTitle.Dock = DockStyle.Fill;
        lblStopsTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblStopsTitle.Location = new Point(0, 0);
        lblStopsTitle.Name = "lblStopsTitle";
        lblStopsTitle.Size = new Size(1256, 38);
        lblStopsTitle.TabIndex = 0;
        lblStopsTitle.Text = "Điểm giao của tuyến được chọn";
        lblStopsTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // dgvStops
        // 
        dgvStops.AllowUserToAddRows = false;
        dgvStops.AllowUserToDeleteRows = false;
        dgvStops.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvStops.BackgroundColor = Color.White;
        dgvStops.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvStops.Columns.AddRange(new DataGridViewColumn[] { colStopSequence, colStopOrderCode, colStopRecipient, colStopPhone, colStopAddress, colStopStatus, colStopStartedAt, colStopCompletedAt, colStopNote });
        dgvStops.Location = new Point(0, 38);
        dgvStops.Name = "dgvStops";
        dgvStops.ReadOnly = true;
        dgvStops.RowHeadersVisible = false;
        dgvStops.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvStops.Size = new Size(1256, 295);
        dgvStops.TabIndex = 1;
        dgvStops.CellClick += dgvStops_CellClick;
        // 
        // panelTrackingActions
        // 
        panelTrackingActions.Controls.Add(btnFailStop);
        panelTrackingActions.Controls.Add(btnDeliverStop);
        panelTrackingActions.Controls.Add(btnBeginStop);
        panelTrackingActions.Controls.Add(btnCancelRoute);
        panelTrackingActions.Controls.Add(btnStartRoute);
        panelTrackingActions.Controls.Add(txtProgressNote);
        panelTrackingActions.Controls.Add(lblProgressNote);
        panelTrackingActions.Dock = DockStyle.Bottom;
        panelTrackingActions.Location = new Point(0, 333);
        panelTrackingActions.Name = "panelTrackingActions";
        panelTrackingActions.Size = new Size(1256, 85);
        panelTrackingActions.TabIndex = 2;
        // 
        // lblProgressNote
        // 
        lblProgressNote.AutoSize = true;
        lblProgressNote.Location = new Point(4, 8);
        lblProgressNote.Name = "lblProgressNote";
        lblProgressNote.Size = new Size(105, 15);
        lblProgressNote.TabIndex = 0;
        lblProgressNote.Text = "Ghi chú / lý do:";
        // 
        // txtProgressNote
        // 
        txtProgressNote.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtProgressNote.Location = new Point(115, 5);
        txtProgressNote.Name = "txtProgressNote";
        txtProgressNote.Size = new Size(1137, 23);
        txtProgressNote.TabIndex = 1;
        // 
        // btnStartRoute
        // 
        btnStartRoute.Location = new Point(4, 42);
        btnStartRoute.Name = "btnStartRoute";
        btnStartRoute.Size = new Size(170, 32);
        btnStartRoute.TabIndex = 2;
        btnStartRoute.Text = "Bắt đầu tuyến";
        btnStartRoute.UseVisualStyleBackColor = true;
        btnStartRoute.Click += btnStartRoute_Click;
        // 
        // btnCancelRoute
        // 
        btnCancelRoute.Location = new Point(180, 42);
        btnCancelRoute.Name = "btnCancelRoute";
        btnCancelRoute.Size = new Size(150, 32);
        btnCancelRoute.TabIndex = 3;
        btnCancelRoute.Text = "Hủy tuyến";
        btnCancelRoute.UseVisualStyleBackColor = true;
        btnCancelRoute.Click += btnCancelRoute_Click;
        // 
        // btnBeginStop
        // 
        btnBeginStop.Location = new Point(336, 42);
        btnBeginStop.Name = "btnBeginStop";
        btnBeginStop.Size = new Size(170, 32);
        btnBeginStop.TabIndex = 4;
        btnBeginStop.Text = "Bắt đầu điểm giao";
        btnBeginStop.UseVisualStyleBackColor = true;
        btnBeginStop.Click += btnBeginStop_Click;
        // 
        // btnDeliverStop
        // 
        btnDeliverStop.Location = new Point(512, 42);
        btnDeliverStop.Name = "btnDeliverStop";
        btnDeliverStop.Size = new Size(170, 32);
        btnDeliverStop.TabIndex = 5;
        btnDeliverStop.Text = "Xác nhận đã giao";
        btnDeliverStop.UseVisualStyleBackColor = true;
        btnDeliverStop.Click += btnDeliverStop_Click;
        // 
        // btnFailStop
        // 
        btnFailStop.Location = new Point(688, 42);
        btnFailStop.Name = "btnFailStop";
        btnFailStop.Size = new Size(190, 32);
        btnFailStop.TabIndex = 6;
        btnFailStop.Text = "Ghi nhận giao thất bại";
        btnFailStop.UseVisualStyleBackColor = true;
        btnFailStop.Click += btnFailStop_Click;
        // 
        // DataGridView columns
        // 
        colCandidateCode.HeaderText = "Mã đơn"; colCandidateCode.Name = "colCandidateCode"; colCandidateCode.ReadOnly = true; colCandidateCode.FillWeight = 75F; colCandidateCode.MinimumWidth = 72;
        colCandidateCustomer.HeaderText = "Khách hàng"; colCandidateCustomer.Name = "colCandidateCustomer"; colCandidateCustomer.ReadOnly = true; colCandidateCustomer.FillWeight = 105F; colCandidateCustomer.MinimumWidth = 72;
        colCandidateRecipient.HeaderText = "Người nhận"; colCandidateRecipient.Name = "colCandidateRecipient"; colCandidateRecipient.ReadOnly = true; colCandidateRecipient.FillWeight = 100F; colCandidateRecipient.MinimumWidth = 75;
        colCandidatePhone.HeaderText = "SĐT"; colCandidatePhone.Name = "colCandidatePhone"; colCandidatePhone.ReadOnly = true; colCandidatePhone.FillWeight = 75F; colCandidatePhone.MinimumWidth = 58;
        colCandidateAddress.HeaderText = "Địa chỉ"; colCandidateAddress.Name = "colCandidateAddress"; colCandidateAddress.ReadOnly = true; colCandidateAddress.FillWeight = 145F; colCandidateAddress.MinimumWidth = 85;
        colCandidateWeight.HeaderText = "Tải (kg)"; colCandidateWeight.Name = "colCandidateWeight"; colCandidateWeight.ReadOnly = true; colCandidateWeight.FillWeight = 60F; colCandidateWeight.MinimumWidth = 52; colCandidateWeight.DefaultCellStyle.Format = "N2";
        colCandidateStatus.HeaderText = "Trạng thái"; colCandidateStatus.Name = "colCandidateStatus"; colCandidateStatus.ReadOnly = true; colCandidateStatus.FillWeight = 85F; colCandidateStatus.MinimumWidth = 66;
        colPlannedSequence.HeaderText = "Thứ tự"; colPlannedSequence.Name = "colPlannedSequence"; colPlannedSequence.ReadOnly = true; colPlannedSequence.FillWeight = 50F; colPlannedSequence.MinimumWidth = 48;
        colPlannedCode.HeaderText = "Mã đơn"; colPlannedCode.Name = "colPlannedCode"; colPlannedCode.ReadOnly = true; colPlannedCode.FillWeight = 75F; colPlannedCode.MinimumWidth = 62;
        colPlannedRecipient.HeaderText = "Người nhận"; colPlannedRecipient.Name = "colPlannedRecipient"; colPlannedRecipient.ReadOnly = true; colPlannedRecipient.FillWeight = 90F; colPlannedRecipient.MinimumWidth = 75;
        colPlannedAddress.HeaderText = "Địa chỉ giao"; colPlannedAddress.Name = "colPlannedAddress"; colPlannedAddress.ReadOnly = true; colPlannedAddress.FillWeight = 150F; colPlannedAddress.MinimumWidth = 100;
        colPlannedStatus.HeaderText = "Trạng thái"; colPlannedStatus.Name = "colPlannedStatus"; colPlannedStatus.ReadOnly = true; colPlannedStatus.FillWeight = 80F; colPlannedStatus.MinimumWidth = 65;
        colRouteCode.HeaderText = "Mã tuyến"; colRouteCode.Name = "colRouteCode"; colRouteCode.ReadOnly = true; colRouteCode.FillWeight = 85F;
        colRouteDriver.HeaderText = "Tài xế"; colRouteDriver.Name = "colRouteDriver"; colRouteDriver.ReadOnly = true; colRouteDriver.FillWeight = 105F;
        colRouteVehicle.HeaderText = "Mã xe"; colRouteVehicle.Name = "colRouteVehicle"; colRouteVehicle.ReadOnly = true; colRouteVehicle.FillWeight = 70F;
        colRoutePlate.HeaderText = "Biển số"; colRoutePlate.Name = "colRoutePlate"; colRoutePlate.ReadOnly = true; colRoutePlate.FillWeight = 80F;
        colRoutePlannedStart.HeaderText = "Dự kiến khởi hành"; colRoutePlannedStart.Name = "colRoutePlannedStart"; colRoutePlannedStart.ReadOnly = true; colRoutePlannedStart.FillWeight = 120F; colRoutePlannedStart.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
        colRouteProgress.HeaderText = "Tiến độ"; colRouteProgress.Name = "colRouteProgress"; colRouteProgress.ReadOnly = true; colRouteProgress.FillWeight = 100F;
        colRouteStopCount.HeaderText = "Số điểm"; colRouteStopCount.Name = "colRouteStopCount"; colRouteStopCount.ReadOnly = true; colRouteStopCount.FillWeight = 60F;
        colRouteDelivered.HeaderText = "Đã giao"; colRouteDelivered.Name = "colRouteDelivered"; colRouteDelivered.ReadOnly = true; colRouteDelivered.FillWeight = 60F;
        colStopSequence.HeaderText = "Thứ tự"; colStopSequence.Name = "colStopSequence"; colStopSequence.ReadOnly = true; colStopSequence.FillWeight = 50F;
        colStopOrderCode.HeaderText = "Mã đơn"; colStopOrderCode.Name = "colStopOrderCode"; colStopOrderCode.ReadOnly = true; colStopOrderCode.FillWeight = 75F;
        colStopRecipient.HeaderText = "Người nhận"; colStopRecipient.Name = "colStopRecipient"; colStopRecipient.ReadOnly = true; colStopRecipient.FillWeight = 95F;
        colStopPhone.HeaderText = "SĐT"; colStopPhone.Name = "colStopPhone"; colStopPhone.ReadOnly = true; colStopPhone.FillWeight = 75F;
        colStopAddress.HeaderText = "Địa chỉ"; colStopAddress.Name = "colStopAddress"; colStopAddress.ReadOnly = true; colStopAddress.FillWeight = 145F;
        colStopStatus.HeaderText = "Trạng thái"; colStopStatus.Name = "colStopStatus"; colStopStatus.ReadOnly = true; colStopStatus.FillWeight = 90F;
        colStopStartedAt.HeaderText = "Bắt đầu"; colStopStartedAt.Name = "colStopStartedAt"; colStopStartedAt.ReadOnly = true; colStopStartedAt.FillWeight = 95F; colStopStartedAt.DefaultCellStyle.Format = "dd/MM HH:mm";
        colStopCompletedAt.HeaderText = "Hoàn tất"; colStopCompletedAt.Name = "colStopCompletedAt"; colStopCompletedAt.ReadOnly = true; colStopCompletedAt.FillWeight = 95F; colStopCompletedAt.DefaultCellStyle.Format = "dd/MM HH:mm";
        colStopNote.HeaderText = "Ghi chú"; colStopNote.Name = "colStopNote"; colStopNote.ReadOnly = true; colStopNote.FillWeight = 130F;
        // 
        // FrmDispatch
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1280, 720);
        Controls.Add(tabMain);
        MinimumSize = new Size(1140, 700);
        Name = "FrmDispatch";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Điều phối và theo dõi giao hàng";
        Load += FrmDispatch_Load;
        ((System.ComponentModel.ISupportInitialize)splitPlan).EndInit();
        splitPlan.Panel1.ResumeLayout(false);
        splitPlan.Panel2.ResumeLayout(false);
        splitPlan.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitMonitor).EndInit();
        splitMonitor.Panel1.ResumeLayout(false);
        splitMonitor.Panel2.ResumeLayout(false);
        splitMonitor.ResumeLayout(false);
        panelCandidateSearch.ResumeLayout(false);
        panelCandidateSearch.PerformLayout();
        panelPlannedActions.ResumeLayout(false);
        panelRouteSetup.ResumeLayout(false);
        panelRouteSetup.PerformLayout();
        panelRouteListHeader.ResumeLayout(false);
        panelStopsHeader.ResumeLayout(false);
        panelTrackingActions.ResumeLayout(false);
        panelTrackingActions.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvCandidates).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvPlannedStops).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvRoutes).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvStops).EndInit();
        ResumeLayout(false);
    }
}
