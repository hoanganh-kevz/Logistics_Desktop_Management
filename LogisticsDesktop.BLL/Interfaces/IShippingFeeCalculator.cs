using LogisticsDesktop.DTO.Models;

namespace LogisticsDesktop.BLL.Interfaces;

public interface IShippingFeeCalculator
{
    /// <summary>Chọn quy tắc theo loại dịch vụ rồi tính phí cho đơn và các kiện.</summary>
    decimal CalculateFee(Order order, IReadOnlyCollection<Package> packages);
}
