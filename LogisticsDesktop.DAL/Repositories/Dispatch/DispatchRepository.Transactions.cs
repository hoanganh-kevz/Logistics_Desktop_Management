using System.Data;
using LogisticsDesktop.DAL.Database;
using LogisticsDesktop.DAL.Interfaces;
using LogisticsDesktop.DTO.Models;
using Microsoft.Data.SqlClient;

namespace LogisticsDesktop.DAL.Repositories;

public sealed partial class DispatchRepository
{
    /// <summary>Bắt đầu tuyến và cập nhật trạng thái các đơn liên quan.</summary>
    public void StartRoute(int routeId, string actedBy, int? driverId)
    {
        using var connection = _connectionFactory.CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);

        try
        {
            var assignmentId = LookupAssignmentId(connection, transaction, routeId);
            EnsureAssignmentStillActive(connection, transaction, assignmentId);
            var routeDriverId = LockRoute(connection, transaction, routeId, DeliveryRouteStatus.Planned);
            EnsureDriverScope(routeDriverId, driverId);

            var orderIds = GetOpenRouteOrderIds(connection, transaction, routeId);
            if (orderIds.Count == 0) throw new InvalidOperationException("Tuyến chưa có điểm giao nào.");
            foreach (var orderId in orderIds)
                StartRouteOrder(connection, transaction, routeId, orderId);
            MarkRouteInProgress(connection, transaction, routeId, actedBy);
            MarkRoutePackagesOutForDelivery(connection, transaction, routeId);
            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    /// <summary>Đánh dấu điểm giao đã bắt đầu xử lý.</summary>
    public void BeginStop(int stopId, string actedBy, int? driverId)
    {
        using var connection = _connectionFactory.CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);

        try
        {
            var routeId = LookupRouteId(connection, transaction, stopId);
            LockAssignment(connection, transaction, LookupAssignmentId(connection, transaction, routeId));
            var routeDriverId = LockRoute(connection, transaction, routeId, DeliveryRouteStatus.InProgress);
            EnsureDriverScope(routeDriverId, driverId);
            var sequence = GetPendingStopSequence(connection, transaction, routeId, stopId);
            EnsureNoStopInProgress(connection, transaction, routeId);
            EnsureNextStopSequence(connection, transaction, routeId, sequence);
            MarkStopInProgress(connection, transaction, stopId, actedBy);
            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

}
