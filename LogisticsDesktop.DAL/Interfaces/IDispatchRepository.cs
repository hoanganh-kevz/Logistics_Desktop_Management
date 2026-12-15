using LogisticsDesktop.DTO.Models;

namespace LogisticsDesktop.DAL.Interfaces;

public interface IDispatchRepository
{
    /// <summary>Lấy những đơn đủ điều kiện đưa vào tuyến giao.</summary>
    IReadOnlyList<DispatchOrderCandidate> GetDispatchableOrders(string? keyword = null);

    /// <summary>Lấy danh sách tuyến; bộ lọc tài xế hoặc quyền người dùng được áp dụng nếu có.</summary>
    IReadOnlyList<DeliveryRoute> GetRoutes(int? driverId = null);

    /// <summary>Lấy các điểm giao của tuyến; giới hạn theo tài xế nếu có.</summary>
    IReadOnlyList<DeliveryRouteStop> GetStops(int routeId, int? driverId = null);

    /// <summary>Lập tuyến từ các đơn đã chọn và trả về mã tuyến mới.</summary>
    int CreateRoute(DeliveryRoute route, IReadOnlyList<int> orderIds);

    /// <summary>Bắt đầu tuyến và cập nhật trạng thái các đơn liên quan.</summary>
    void StartRoute(int routeId, string actedBy, int? driverId);

    /// <summary>Đánh dấu điểm giao đã bắt đầu xử lý.</summary>
    void BeginStop(int stopId, string actedBy, int? driverId);

    /// <summary>Lưu kết quả điểm giao và đồng bộ trạng thái liên quan.</summary>
    void CompleteStop(int stopId, DeliveryStopStatus outcome, string note, string actedBy, int? driverId);

    /// <summary>Hủy tuyến khi các ràng buộc nghiệp vụ cho phép.</summary>
    void CancelRoute(int routeId, string cancelledBy, string note);
}
