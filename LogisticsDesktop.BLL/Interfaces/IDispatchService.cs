using LogisticsDesktop.DTO.Models;

namespace LogisticsDesktop.BLL.Interfaces;

public interface IDispatchService
{
    IReadOnlyList<DispatchOrderCandidate> GetDispatchableOrders(UserAccount actor, string? keyword = null);

    IReadOnlyList<DeliveryRoute> GetRoutes(UserAccount actor);

    IReadOnlyList<DeliveryRouteStop> GetStops(UserAccount actor, int routeId);

    IReadOnlyList<string> ValidateRoute(
        UserAccount? actor, int assignmentId, DateTime plannedStart, IReadOnlyList<int>? orderIds, string? notes);

    int CreateRoute(
        UserAccount actor, int assignmentId, DateTime plannedStart,
        IReadOnlyList<int> orderIds, string? notes);

    void StartRoute(UserAccount actor, int routeId);

    void BeginStop(UserAccount actor, int stopId);

    IReadOnlyList<string> ValidateStopOutcome(UserAccount? actor, int stopId, DeliveryStopStatus outcome, string? note);

    void CompleteStop(UserAccount actor, int stopId, DeliveryStopStatus outcome, string? note);

    void CancelRoute(UserAccount actor, int routeId, string? note);
}
