using LogisticsDesktop.DTO.Models;

namespace LogisticsDesktop.BLL.Interfaces;

public interface IDispatchService
{
    /// <summary>Lấy những đơn đủ điều kiện đưa vào tuyến giao.</summary>
    IReadOnlyList<DispatchOrderCandidate> GetDispatchableOrders(UserAccount actor, string? keyword = null);

    /// <summary>Lấy danh sách tuyến; bộ lọc tài xế hoặc quyền người dùng được áp dụng nếu có.</summary>
    IReadOnlyList<DeliveryRoute> GetRoutes(UserAccount actor);

    /// <summary>Lấy các điểm giao của tuyến; giới hạn theo tài xế nếu có.</summary>
    IReadOnlyList<DeliveryRouteStop> GetStops(UserAccount actor, int routeId);

    /// <summary>Kiểm tra phân công xe, thời gian và danh sách đơn trước khi lập tuyến.</summary>
    IReadOnlyList<string> ValidateRoute(
        UserAccount? actor, int assignmentId, DateTime plannedStart, IReadOnlyList<int>? orderIds, string? notes);

    /// <summary>Lập tuyến từ các đơn đã chọn và trả về mã tuyến mới.</summary>
    int CreateRoute(
        UserAccount actor, int assignmentId, DateTime plannedStart,
        IReadOnlyList<int> orderIds, string? notes);

    /// <summary>Bắt đầu tuyến và cập nhật trạng thái các đơn liên quan.</summary>
    void StartRoute(UserAccount actor, int routeId);

    /// <summary>Đánh dấu điểm giao đã bắt đầu xử lý.</summary>
    void BeginStop(UserAccount actor, int stopId);

    /// <summary>Kiểm tra kết quả giao và ghi chú trước khi lưu.</summary>
    IReadOnlyList<string> ValidateStopOutcome(UserAccount? actor, int stopId, DeliveryStopStatus outcome, string? note);

    /// <summary>Lưu kết quả điểm giao và đồng bộ trạng thái liên quan.</summary>
    void CompleteStop(UserAccount actor, int stopId, DeliveryStopStatus outcome, string? note);

    /// <summary>Hủy tuyến khi các ràng buộc nghiệp vụ cho phép.</summary>
    void CancelRoute(UserAccount actor, int routeId, string? note);
}
