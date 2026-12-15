using System.ComponentModel;
using LogisticsDesktop.BLL.Interfaces;
using LogisticsDesktop.BLL.Services;
using LogisticsDesktop.DTO.Models;

namespace LogisticsDesktop.GUI.Forms;

public partial class FrmDispatch
{
    /// <summary>Hủy tuyến đang chọn và nạp lại danh sách.</summary>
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

    /// <summary>Đánh dấu điểm giao đã bắt đầu xử lý.</summary>
    private void btnBeginStop_Click(object? sender, EventArgs e)
    {
        if (SelectedStop is not { } stop) return;
        RunSafely(() =>
        {
            Dispatch.BeginStop(Actor, stop.Id);
            LoadRoutes(stop.RouteId);
        });
    }

    /// <summary>Ghi nhận giao hàng thành công.</summary>
    private void btnDeliverStop_Click(object? sender, EventArgs e) => CompleteSelectedStop(DeliveryStopStatus.Delivered);

    /// <summary>Ghi nhận giao hàng thất bại cùng ghi chú.</summary>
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

    /// <summary>Cập nhật thông tin tuyến khi chọn phân công xe khác.</summary>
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

}
