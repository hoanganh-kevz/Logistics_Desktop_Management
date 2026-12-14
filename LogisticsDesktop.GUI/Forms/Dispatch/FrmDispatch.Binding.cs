using System.ComponentModel;
using LogisticsDesktop.BLL.Interfaces;
using LogisticsDesktop.BLL.Services;
using LogisticsDesktop.DTO.Models;

namespace LogisticsDesktop.GUI.Forms;

public partial class FrmDispatch
{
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
