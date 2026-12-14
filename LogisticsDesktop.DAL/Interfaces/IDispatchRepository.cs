using LogisticsDesktop.DTO.Models;

namespace LogisticsDesktop.DAL.Interfaces;

public interface IDispatchRepository
{
    IReadOnlyList<DispatchOrderCandidate> GetDispatchableOrders(string? keyword = null);

    IReadOnlyList<DeliveryRoute> GetRoutes(int? driverId = null);

    IReadOnlyList<DeliveryRouteStop> GetStops(int routeId, int? driverId = null);

    int CreateRoute(DeliveryRoute route, IReadOnlyList<int> orderIds);

    void StartRoute(int routeId, string actedBy, int? driverId);

    void BeginStop(int stopId, string actedBy, int? driverId);

    void CompleteStop(int stopId, DeliveryStopStatus outcome, string note, string actedBy, int? driverId);

    void CancelRoute(int routeId, string cancelledBy, string note);
}
