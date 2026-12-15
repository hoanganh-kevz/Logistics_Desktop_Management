using LogisticsDesktop.DTO.Models;

namespace LogisticsDesktop.BLL.Interfaces;

public interface IShippingFeeStrategy
{
    /// <summary>Tính phí vận chuyển theo quy tắc của loại dịch vụ.</summary>
    decimal CalculateFee(Order order, IReadOnlyCollection<Package> packages);
}
