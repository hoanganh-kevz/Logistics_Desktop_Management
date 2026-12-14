namespace LogisticsDesktop.DTO.Reports;

public sealed class DriverWorkloadReportRow
{
    public int DriverId { get; set; }

    public string DriverName { get; set; } = string.Empty;

    public string PhoneNumber { get; set; } = string.Empty;

    public int AssignedOrders { get; set; }

    public int InProgressOrders { get; set; }

    public int DeliveredOrders { get; set; }

    public int CancelledOrders { get; set; }
}
