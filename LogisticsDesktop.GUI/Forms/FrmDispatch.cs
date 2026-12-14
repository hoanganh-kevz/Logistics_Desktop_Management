using System.ComponentModel;
using LogisticsDesktop.BLL.Interfaces;
using LogisticsDesktop.BLL.Services;
using LogisticsDesktop.DTO.Models;

namespace LogisticsDesktop.GUI.Forms;

public partial class FrmDispatch : Form
{
    private readonly IDispatchService? _dispatchService;
    private readonly IFleetService? _fleetService;
    private readonly UserAccount? _currentUser;
    private readonly List<DispatchOrderCandidate> _plannedOrders = [];

    // Constructor mặc định dành cho Windows Forms Designer.
    public FrmDispatch()
    {
        InitializeComponent();
        if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
        {
            var now = DateTime.Now;
            dtpPlannedStart.Value = new DateTime(now.Year, now.Month, now.Day, now.Hour, now.Minute, 0).AddHours(1);
        }
        ConfigureGrids();
    }

    public FrmDispatch(IDispatchService dispatchService, IFleetService fleetService, UserAccount currentUser)
        : this()
    {
        _dispatchService = dispatchService ?? throw new ArgumentNullException(nameof(dispatchService));
        _fleetService = fleetService ?? throw new ArgumentNullException(nameof(fleetService));
        _currentUser = currentUser ?? throw new ArgumentNullException(nameof(currentUser));
    }

    private bool IsDesignTime => DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime;

    private IDispatchService Dispatch =>
        _dispatchService ?? throw new InvalidOperationException("FrmDispatch chưa được cung cấp IDispatchService.");

    private UserAccount Actor =>
        _currentUser ?? throw new InvalidOperationException("FrmDispatch chưa có tài khoản hiện tại.");

    private bool CanPlan => _currentUser is not null &&
                            AuthorizationService.CanAccess(_currentUser, AppPermission.ManageDispatch);

    private bool CanTrack => _currentUser is not null &&
                             AuthorizationService.CanAccess(_currentUser, AppPermission.UpdateRouteProgress);

    private void FrmDispatch_Load(object? sender, EventArgs e)
    {
        if (IsDesignTime || _dispatchService is null || _fleetService is null || _currentUser is null) return;

        if (!CanPlan)
        {
            tabMain.TabPages.Remove(tabPlan);
            tabMain.SelectedTab = tabMonitor;
        }

        RunSafely(LoadData);
    }

    private void btnSearchOrders_Click(object? sender, EventArgs e) => RunSafely(LoadCandidates);

    private void txtOrderSearch_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter) return;
        e.SuppressKeyPress = true;
        btnSearchOrders.PerformClick();
    }

    private void btnAddStop_Click(object? sender, EventArgs e)
    {
        if (dgvCandidates.CurrentRow?.DataBoundItem is not DispatchOrderCandidate candidate) return;
        if (_plannedOrders.Any(order => order.Id == candidate.Id))
        {
            ShowInputMessage("Đơn hàng này đã nằm trong danh sách tuyến.");
            return;
        }

        _plannedOrders.Add(candidate);
        BindPlannedOrders();
    }

    private void btnRemoveStop_Click(object? sender, EventArgs e)
    {
        if (dgvPlannedStops.CurrentRow?.DataBoundItem is not PlannedOrderRow row) return;
        _plannedOrders.RemoveAll(order => order.Id == row.OrderId);
        BindPlannedOrders();
    }

    private void btnMoveStopUp_Click(object? sender, EventArgs e) => MovePlannedStop(-1);

    private void btnMoveStopDown_Click(object? sender, EventArgs e) => MovePlannedStop(1);

    private void btnCreateRoute_Click(object? sender, EventArgs e)
    {
        var assignmentId = SelectedId(cboAssignments);
        var orderIds = _plannedOrders.Select(order => order.Id).ToList();
        if (ShowValidationErrors(Dispatch.ValidateRoute(Actor, assignmentId, dtpPlannedStart.Value,
                orderIds, txtRouteNotes.Text))) return;

        RunSafely(() =>
        {
            var routeId = Dispatch.CreateRoute(Actor, assignmentId, dtpPlannedStart.Value,
                orderIds, txtRouteNotes.Text);
            _plannedOrders.Clear();
            BindPlannedOrders();
            txtRouteNotes.Clear();
            LoadData();
            tabMain.SelectedTab = tabMonitor;
            SelectRoute(routeId);
            ShowSuccess("Đã lập tuyến, gán tài xế cho các đơn và ghi nhận lịch sử trạng thái.");
        });
    }

    private void btnRefreshRoutes_Click(object? sender, EventArgs e) => RunSafely(() => LoadRoutes());

    private void dgvRoutes_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || dgvRoutes.Rows[e.RowIndex].DataBoundItem is not DeliveryRoute route)
        {
            Bind(dgvStops, Array.Empty<DeliveryRouteStop>());
            UpdateTrackingButtons();
            return;
        }

        LoadStops(route.Id);
    }

    private void dgvStops_CellClick(object? sender, DataGridViewCellEventArgs e) => UpdateTrackingButtons();

    private void btnStartRoute_Click(object? sender, EventArgs e)
    {
        if (SelectedRoute is not { } route) return;
        RunSafely(() =>
        {
            Dispatch.StartRoute(Actor, route.Id);
            LoadRoutes(route.Id);
            ShowSuccess("Tuyến đã khởi hành. Các đơn đã được chuyển sang trạng thái đang giao.");
        });
    }

    private void btnCancelRoute_Click(object? sender, EventArgs e)
    {
        if (SelectedRoute is not { } route) return;
        if (MessageBox.Show(this, $"Hủy tuyến {route.Code}? Các đơn sẽ tiếp tục ở trạng thái đã xác nhận.",
                "Xác nhận hủy tuyến", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            return;

        RunSafely(() =>
        {
            Dispatch.CancelRoute(Actor, route.Id, txtProgressNote.Text);
            txtProgressNote.Clear();
            LoadRoutes(route.Id);
            ShowSuccess("Đã hủy tuyến. Lịch sử tuyến và các điểm giao được giữ lại.");
        });
    }

    private void btnBeginStop_Click(object? sender, EventArgs e)
    {
        if (SelectedStop is not { } stop) return;
        RunSafely(() =>
        {
            Dispatch.BeginStop(Actor, stop.Id);
            LoadRoutes(stop.RouteId);
        });
    }

    private void btnDeliverStop_Click(object? sender, EventArgs e) => CompleteSelectedStop(DeliveryStopStatus.Delivered);

    private void btnFailStop_Click(object? sender, EventArgs e) => CompleteSelectedStop(DeliveryStopStatus.Failed);

    private void CompleteSelectedStop(DeliveryStopStatus status)
    {
        if (SelectedStop is not { } stop) return;
        if (ShowValidationErrors(Dispatch.ValidateStopOutcome(Actor, stop.Id, status, txtProgressNote.Text))) return;

        RunSafely(() =>
        {
            Dispatch.CompleteStop(Actor, stop.Id, status, txtProgressNote.Text);
            txtProgressNote.Clear();
            LoadRoutes(stop.RouteId);
            ShowSuccess(status == DeliveryStopStatus.Delivered
                ? "Đã xác nhận giao thành công và cập nhật trạng thái đơn hàng."
                : "Đã ghi nhận giao thất bại. Đơn vẫn ở trạng thái đang giao để có thể điều phối lại.");
        });
    }

    private DeliveryRoute? SelectedRoute =>
        dgvRoutes.CurrentRow?.DataBoundItem as DeliveryRoute;

    private DeliveryRouteStop? SelectedStop =>
        dgvStops.CurrentRow?.DataBoundItem as DeliveryRouteStop;

    private void LoadData()
    {
        if (CanPlan)
        {
            LoadCandidates();
            BindAssignments();
        }
        LoadRoutes();
    }

    private void LoadCandidates() => Bind(dgvCandidates, Dispatch.GetDispatchableOrders(Actor, txtOrderSearch.Text));

    private void BindAssignments()
    {
        var assignments = _fleetService!.GetAssignments(activeOnly: true)
            .Where(assignment => assignment.CanDispatch)
            .ToList();
        cboAssignments.DataSource = null;
        cboAssignments.DisplayMember = nameof(VehicleAssignment.DisplayName);
        cboAssignments.ValueMember = nameof(VehicleAssignment.Id);
        cboAssignments.DataSource = assignments.ToList();
        UpdateRouteLoadSummary();
    }

    private void cboAssignments_SelectedIndexChanged(object? sender, EventArgs e) => UpdateRouteLoadSummary();

    private void LoadRoutes(int? preferredRouteId = null)
    {
        var routes = Dispatch.GetRoutes(Actor);
        Bind(dgvRoutes, routes);
        var selectedRoute = routes.FirstOrDefault(route => route.Id == preferredRouteId) ?? routes.FirstOrDefault();
        if (selectedRoute is null)
        {
            Bind(dgvStops, Array.Empty<DeliveryRouteStop>());
            UpdateTrackingButtons();
            return;
        }
        SelectRoute(selectedRoute.Id);
    }

    private void SelectRoute(int routeId)
    {
        foreach (DataGridViewRow row in dgvRoutes.Rows)
        {
            if (row.DataBoundItem is DeliveryRoute route && route.Id == routeId)
            {
                row.Selected = true;
                dgvRoutes.CurrentCell = row.Cells[0];
                LoadStops(routeId);
                return;
            }
        }
        Bind(dgvStops, Array.Empty<DeliveryRouteStop>());
        UpdateTrackingButtons();
    }

    private void LoadStops(int routeId)
    {
        Bind(dgvStops, Dispatch.GetStops(Actor, routeId));
        UpdateTrackingButtons();
    }

    private void BindPlannedOrders()
    {
        dgvPlannedStops.DataSource = null;
        dgvPlannedStops.DataSource = _plannedOrders
            .Select((order, index) => new PlannedOrderRow(
                index + 1, order.Id, order.OrderCode, order.RecipientName, order.DeliveryAddress, order.StatusName))
            .ToList();
        UpdateRouteLoadSummary();
    }

    private void UpdateRouteLoadSummary()
    {
        var assignment = cboAssignments.SelectedItem as VehicleAssignment;
        if (assignment is null)
        {
            lblRouteLoad.Text = "Chưa có phân công xe/tài xế sẵn sàng.";
            lblRouteLoad.ForeColor = Color.DarkOrange;
            btnCreateRoute.Enabled = false;
            return;
        }

        if (_plannedOrders.Count == 0)
        {
            lblRouteLoad.Text = "Tải dự kiến: chưa có đơn";
            lblRouteLoad.ForeColor = Color.FromArgb(55, 65, 81);
            btnCreateRoute.Enabled = false;
            return;
        }

        if (_plannedOrders.Any(order => order.WeightKg is not > 0))
        {
            lblRouteLoad.Text = "Có đơn chưa có trọng lượng hợp lệ.";
            lblRouteLoad.ForeColor = Color.Firebrick;
            btnCreateRoute.Enabled = false;
            return;
        }

        var totalWeightKg = _plannedOrders.Sum(order => order.WeightKg!.Value);
        lblRouteLoad.Text = totalWeightKg > assignment.CapacityKg
            ? $"Vượt tải: {totalWeightKg:N2} / {assignment.CapacityKg:N2} kg"
            : $"Tải dự kiến: {totalWeightKg:N2} / {assignment.CapacityKg:N2} kg · {_plannedOrders.Count} điểm";
        lblRouteLoad.ForeColor = totalWeightKg > assignment.CapacityKg ? Color.Firebrick : Color.DarkGreen;
        btnCreateRoute.Enabled = totalWeightKg <= assignment.CapacityKg;
    }

    private void MovePlannedStop(int offset)
    {
        if (dgvPlannedStops.CurrentRow?.DataBoundItem is not PlannedOrderRow selected) return;
        var index = _plannedOrders.FindIndex(order => order.Id == selected.OrderId);
        var target = index + offset;
        if (index < 0 || target < 0 || target >= _plannedOrders.Count) return;
        (_plannedOrders[index], _plannedOrders[target]) = (_plannedOrders[target], _plannedOrders[index]);
        BindPlannedOrders();
        if (target < dgvPlannedStops.Rows.Count)
        {
            dgvPlannedStops.Rows[target].Selected = true;
            dgvPlannedStops.CurrentCell = dgvPlannedStops.Rows[target].Cells[0];
        }
    }

    private void UpdateTrackingButtons()
    {
        var route = SelectedRoute;
        var stop = SelectedStop;
        var isPlanned = route?.Status == DeliveryRouteStatus.Planned;
        var isInProgress = route?.Status == DeliveryRouteStatus.InProgress;
        btnStartRoute.Enabled = isPlanned && CanTrack;
        btnCancelRoute.Enabled = isPlanned && CanPlan;
        btnBeginStop.Enabled = isInProgress && CanTrack && stop?.Status == DeliveryStopStatus.Pending;
        btnDeliverStop.Enabled = isInProgress && CanTrack && stop?.Status == DeliveryStopStatus.InProgress;
        btnFailStop.Enabled = isInProgress && CanTrack && stop?.Status == DeliveryStopStatus.InProgress;
    }

    private void ConfigureGrids()
    {
        ConfigureGrid(dgvCandidates);
        ConfigureGrid(dgvPlannedStops);
        ConfigureGrid(dgvRoutes);
        ConfigureGrid(dgvStops);
        colCandidateCode.DataPropertyName = nameof(DispatchOrderCandidate.OrderCode);
        colCandidateCustomer.DataPropertyName = nameof(DispatchOrderCandidate.CustomerName);
        colCandidateRecipient.DataPropertyName = nameof(DispatchOrderCandidate.RecipientName);
        colCandidatePhone.DataPropertyName = nameof(DispatchOrderCandidate.RecipientPhone);
        colCandidateAddress.DataPropertyName = nameof(DispatchOrderCandidate.DeliveryAddress);
        colCandidateWeight.DataPropertyName = nameof(DispatchOrderCandidate.WeightKg);
        colCandidateStatus.DataPropertyName = nameof(DispatchOrderCandidate.StatusName);
        colPlannedSequence.DataPropertyName = nameof(PlannedOrderRow.SequenceNumber);
        colPlannedCode.DataPropertyName = nameof(PlannedOrderRow.OrderCode);
        colPlannedRecipient.DataPropertyName = nameof(PlannedOrderRow.RecipientName);
        colPlannedAddress.DataPropertyName = nameof(PlannedOrderRow.DeliveryAddress);
        colPlannedStatus.DataPropertyName = nameof(PlannedOrderRow.StatusName);
        colRouteCode.DataPropertyName = nameof(DeliveryRoute.Code);
        colRouteDriver.DataPropertyName = nameof(DeliveryRoute.DriverName);
        colRouteVehicle.DataPropertyName = nameof(DeliveryRoute.VehicleCode);
        colRoutePlate.DataPropertyName = nameof(DeliveryRoute.LicensePlate);
        colRoutePlannedStart.DataPropertyName = nameof(DeliveryRoute.PlannedStart);
        colRouteProgress.DataPropertyName = nameof(DeliveryRoute.StatusName);
        colRouteStopCount.DataPropertyName = nameof(DeliveryRoute.StopCount);
        colRouteDelivered.DataPropertyName = nameof(DeliveryRoute.DeliveredCount);
        colStopSequence.DataPropertyName = nameof(DeliveryRouteStop.SequenceNumber);
        colStopOrderCode.DataPropertyName = nameof(DeliveryRouteStop.OrderCode);
        colStopRecipient.DataPropertyName = nameof(DeliveryRouteStop.RecipientName);
        colStopPhone.DataPropertyName = nameof(DeliveryRouteStop.RecipientPhone);
        colStopAddress.DataPropertyName = nameof(DeliveryRouteStop.DeliveryAddress);
        colStopStatus.DataPropertyName = nameof(DeliveryRouteStop.StatusName);
        colStopStartedAt.DataPropertyName = nameof(DeliveryRouteStop.StartedAt);
        colStopCompletedAt.DataPropertyName = nameof(DeliveryRouteStop.CompletedAt);
        colStopNote.DataPropertyName = nameof(DeliveryRouteStop.Note);
    }

    private static void ConfigureGrid(DataGridView grid)
    {
        grid.AutoGenerateColumns = false;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.ReadOnly = true;
        grid.MultiSelect = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
        grid.BackgroundColor = Color.White;
        grid.RowHeadersVisible = false;
    }

    private static void Bind<T>(DataGridView grid, IEnumerable<T> rows)
    {
        grid.DataSource = null;
        grid.DataSource = rows.ToList();
    }

    private static int SelectedId(ComboBox combo) =>
        combo.SelectedValue is null ? 0 : int.TryParse(combo.SelectedValue.ToString(), out var id) ? id : 0;

    private static bool ShowValidationErrors(IReadOnlyList<string> errors)
    {
        if (errors.Count == 0) return false;
        MessageBox.Show(string.Join(Environment.NewLine, errors), "Dữ liệu chưa hợp lệ",
            MessageBoxButtons.OK, MessageBoxIcon.Warning);
        return true;
    }

    private void RunSafely(Action action)
    {
        try { action(); }
        catch (Exception exception)
        {
            MessageBox.Show(this, exception.Message, "Không thể hoàn tất thao tác",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ShowSuccess(string message) =>
        MessageBox.Show(this, message, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

    private void ShowInputMessage(string message) =>
        MessageBox.Show(this, message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

    private sealed record PlannedOrderRow(
        int SequenceNumber, int OrderId, string OrderCode,
        string RecipientName, string DeliveryAddress, string StatusName);

    private void dgvPlannedStops_CellContentClick(object sender, System.Windows.Forms.DataGridViewCellEventArgs e)
    {
    }
}
