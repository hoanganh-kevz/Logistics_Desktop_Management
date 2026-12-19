using System.ComponentModel.DataAnnotations;
using LogisticsDesktop.BLL.Interfaces;
using LogisticsDesktop.DAL.Interfaces;
using LogisticsDesktop.DTO.Models;

namespace LogisticsDesktop.BLL.Services;

public sealed class DispatchService : IDispatchService
{
    private const int MaxStopsPerRoute = 100;
    private readonly IDispatchRepository _repository;

    public DispatchService(IDispatchRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    /// <summary>Lấy những đơn đủ điều kiện đưa vào tuyến giao.</summary>
    public IReadOnlyList<DispatchOrderCandidate> GetDispatchableOrders(UserAccount actor, string? keyword = null)
    {
        EnsurePermission(actor, AppPermission.ManageDispatch);
        return _repository.GetDispatchableOrders(keyword);
    }

    /// <summary>Lấy danh sách tuyến; bộ lọc tài xế hoặc quyền người dùng được áp dụng nếu có.</summary>
    public IReadOnlyList<DeliveryRoute> GetRoutes(UserAccount actor)
    {
        EnsureRouteAccess(actor);
        return _repository.GetRoutes(GetDriverScope(actor));
    }

    /// <summary>Lấy các điểm giao của tuyến; giới hạn theo tài xế nếu có.</summary>
    public IReadOnlyList<DeliveryRouteStop> GetStops(UserAccount actor, int routeId)
    {
        EnsureRouteAccess(actor);
        if (routeId <= 0) throw new ValidationException("Mã tuyến không hợp lệ.");
        return _repository.GetStops(routeId, GetDriverScope(actor));
    }

    /// <summary>Kiểm tra phân công xe, thời gian và danh sách đơn trước khi lập tuyến.</summary>
    public IReadOnlyList<string> ValidateRoute(
        UserAccount? actor, int assignmentId, DateTime plannedStart, IReadOnlyList<int>? orderIds, string? notes)
    {
        var errors = new List<string>();
        if (actor is null || !AuthorizationService.CanAccess(actor, AppPermission.ManageDispatch))
            errors.Add("Tài khoản không có quyền lập tuyến giao hàng.");
        if (assignmentId <= 0) errors.Add("Vui lòng chọn phân công xe và tài xế đang hiệu lực.");
        if (plannedStart == default) errors.Add("Thời gian dự kiến khởi hành không hợp lệ.");
        else if (plannedStart < DateTime.Now) errors.Add("Thời gian dự kiến khởi hành không thể nằm trong quá khứ.");
        if (orderIds is null || orderIds.Count == 0)
            errors.Add("Chọn ít nhất một đơn hàng để đưa vào tuyến.");
        else
        {
            if (orderIds.Count > MaxStopsPerRoute)
                errors.Add($"Một tuyến không được vượt quá {MaxStopsPerRoute} điểm giao.");
            if (orderIds.Any(id => id <= 0)) errors.Add("Danh sách có mã đơn hàng không hợp lệ.");
            if (orderIds.Distinct().Count() != orderIds.Count) errors.Add("Danh sách đơn hàng đang có mã bị trùng.");
        }
        if ((notes?.Length ?? 0) > 500) errors.Add("Ghi chú tuyến không được vượt quá 500 ký tự.");
        if (actor is not null && string.IsNullOrWhiteSpace(actor.DisplayName))
            errors.Add("Tài khoản chưa có tên hiển thị để ghi nhận người lập tuyến.");
        return errors.AsReadOnly();
    }

    /// <summary>Lập tuyến từ các đơn đã chọn và trả về mã tuyến mới.</summary>
    public int CreateRoute(
        UserAccount actor, int assignmentId, DateTime plannedStart,
        IReadOnlyList<int> orderIds, string? notes)
    {
        EnsureValid(ValidateRoute(actor, assignmentId, plannedStart, orderIds, notes));
        var route = new DeliveryRoute
        {
            Code = $"RT-{DateTime.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid():N}".Substring(0, 40),
            AssignmentId = assignmentId,
            PlannedStart = plannedStart,
            Status = DeliveryRouteStatus.Planned,
            CreatedBy = actor.DisplayName.Trim(),
            Notes = notes?.Trim() ?? string.Empty
        };
        return _repository.CreateRoute(route, orderIds);
    }

    /// <summary>Bắt đầu tuyến và cập nhật trạng thái các đơn liên quan.</summary>
    public void StartRoute(UserAccount actor, int routeId)
    {
        EnsureRouteProgressPermission(actor);
        if (routeId <= 0) throw new ValidationException("Mã tuyến không hợp lệ.");
        _repository.StartRoute(routeId, actor.DisplayName.Trim(), GetDriverScope(actor));
    }

    /// <summary>Đánh dấu điểm giao đã bắt đầu xử lý.</summary>
    public void BeginStop(UserAccount actor, int stopId)
    {
        EnsureRouteProgressPermission(actor);
        if (stopId <= 0) throw new ValidationException("Mã điểm giao không hợp lệ.");
        _repository.BeginStop(stopId, actor.DisplayName.Trim(), GetDriverScope(actor));
    }

    /// <summary>Kiểm tra kết quả giao và ghi chú trước khi lưu.</summary>
    public IReadOnlyList<string> ValidateStopOutcome(
        UserAccount? actor, int stopId, DeliveryStopStatus outcome, string? note)
    {
        var errors = new List<string>();
        if (actor is null || !AuthorizationService.CanAccess(actor, AppPermission.UpdateRouteProgress))
            errors.Add("Tài khoản không có quyền cập nhật tiến độ giao hàng.");
        if (stopId <= 0) errors.Add("Mã điểm giao không hợp lệ.");
        if (outcome is not (DeliveryStopStatus.Delivered or DeliveryStopStatus.Failed))
            errors.Add("Kết quả điểm giao chỉ có thể là đã giao hoặc giao thất bại.");
        if (outcome == DeliveryStopStatus.Failed && string.IsNullOrWhiteSpace(note))
            errors.Add("Hãy ghi lý do giao hàng thất bại.");
        if ((note?.Length ?? 0) > 500) errors.Add("Ghi chú điểm giao không được vượt quá 500 ký tự.");
        return errors.AsReadOnly();
    }

    /// <summary>Lưu kết quả điểm giao và đồng bộ trạng thái liên quan.</summary>
    public void CompleteStop(UserAccount actor, int stopId, DeliveryStopStatus outcome, string? note)
    {
        EnsureValid(ValidateStopOutcome(actor, stopId, outcome, note));
        _repository.CompleteStop(stopId, outcome, note?.Trim() ?? string.Empty,
            actor.DisplayName.Trim(), GetDriverScope(actor));
    }

    /// <summary>Hủy tuyến khi các ràng buộc nghiệp vụ cho phép.</summary>
    public void CancelRoute(UserAccount actor, int routeId, string? note)
    {
        EnsurePermission(actor, AppPermission.ManageDispatch);
        if (routeId <= 0) throw new ValidationException("Mã tuyến không hợp lệ.");
        if ((note?.Length ?? 0) > 500) throw new ValidationException("Lý do hủy tuyến không được vượt quá 500 ký tự.");
        _repository.CancelRoute(routeId, actor.DisplayName.Trim(), note?.Trim() ?? string.Empty);
    }

    private static void EnsureRouteAccess(UserAccount actor)
    {
        if (!AuthorizationService.CanAccess(actor, AppPermission.ManageDispatch) &&
            !AuthorizationService.CanAccess(actor, AppPermission.UpdateRouteProgress))
            throw new UnauthorizedAccessException("Tài khoản không có quyền xem lộ trình giao hàng.");

        if (actor.Role == UserRole.Driver && actor.DriverId is not > 0)
            throw new UnauthorizedAccessException("Tài khoản tài xế chưa được liên kết với hồ sơ tài xế.");
    }

    private static void EnsureRouteProgressPermission(UserAccount actor)
    {
        EnsurePermission(actor, AppPermission.UpdateRouteProgress);
        if (actor.Role == UserRole.Driver && actor.DriverId is not > 0)
            throw new UnauthorizedAccessException("Tài khoản tài xế chưa được liên kết với hồ sơ tài xế.");
    }

    private static void EnsurePermission(UserAccount actor, AppPermission permission)
    {
        if (!AuthorizationService.CanAccess(actor, permission))
            throw new UnauthorizedAccessException("Tài khoản không có quyền thực hiện chức năng này.");
    }

    private static int? GetDriverScope(UserAccount actor) =>
        actor.Role == UserRole.Driver ? actor.DriverId : null;

    private static void EnsureValid(IReadOnlyList<string> errors)
    {
        if (errors.Count > 0)
            throw new ValidationException(string.Join(Environment.NewLine, errors));
    }
}
