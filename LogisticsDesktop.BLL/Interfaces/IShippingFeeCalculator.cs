using LogisticsDesktop.DTO.Models;

namespace LogisticsDesktop.BLL.Interfaces;

public interface IShippingFeeCalculator
{
    decimal CalculateFee(Order order, IReadOnlyCollection<Package> packages);
}
