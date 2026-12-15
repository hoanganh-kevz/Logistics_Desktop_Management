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

    /// <summary>Nạp dữ liệu ban đầu cho màn hình điều phối.</summary>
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

    /// <summary>Tìm các đơn đủ điều kiện đưa vào tuyến.</summary>
    private void btnSearchOrders_Click(object? sender, EventArgs e) => RunSafely(LoadCandidates);

    private void txtOrderSearch_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter) return;
        e.SuppressKeyPress = true;
        btnSearchOrders.PerformClick();
    }

    /// <summary>Thêm đơn được chọn vào tuyến đang soạn.</summary>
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

    /// <summary>Bỏ đơn được chọn khỏi tuyến đang soạn.</summary>
    private void btnRemoveStop_Click(object? sender, EventArgs e)
    {
        if (dgvPlannedStops.CurrentRow?.DataBoundItem is not PlannedOrderRow row) return;
        _plannedOrders.RemoveAll(order => order.Id == row.OrderId);
        BindPlannedOrders();
    }

    /// <summary>Đưa điểm giao lên trước một vị trí.</summary>
    private void btnMoveStopUp_Click(object? sender, EventArgs e) => MovePlannedStop(-1);

    /// <summary>Đưa điểm giao xuống sau một vị trí.</summary>
    private void btnMoveStopDown_Click(object? sender, EventArgs e) => MovePlannedStop(1);

    /// <summary>Kiểm tra dữ liệu và tạo tuyến giao.</summary>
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

    /// <summary>Tải lại danh sách tuyến và điểm giao.</summary>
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

    /// <summary>Bắt đầu tuyến đang chọn.</summary>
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

}
