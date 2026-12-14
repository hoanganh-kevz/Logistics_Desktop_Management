using LogisticsDesktop.DTO.Models;

namespace LogisticsDesktop.BLL.Interfaces;

public interface IShippingFeeStrategy
{
    decimal CalculateFee(Order order, IReadOnlyCollection<Package> packages);
}
