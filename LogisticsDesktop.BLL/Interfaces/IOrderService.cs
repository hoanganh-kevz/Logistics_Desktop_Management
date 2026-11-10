using LogisticsDesktop.DTO.Models;

namespace LogisticsDesktop.BLL.Interfaces;

public interface IOrderService
{
    IReadOnlyList<string> Validate(Order? order);
}
