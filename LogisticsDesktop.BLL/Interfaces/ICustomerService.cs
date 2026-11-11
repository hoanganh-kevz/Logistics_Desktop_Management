using LogisticsDesktop.DTO.Models;

namespace LogisticsDesktop.BLL.Interfaces;

public interface ICustomerService
{
    IReadOnlyList<string> Validate(Customer? customer);
}
