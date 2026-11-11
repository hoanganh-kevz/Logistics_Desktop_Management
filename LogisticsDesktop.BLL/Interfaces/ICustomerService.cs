using LogisticsDesktop.DTO.Models;

namespace LogisticsDesktop.BLL.Interfaces;

public interface ICustomerService
{
    IReadOnlyList<string> Validate(Customer? customer);

    IReadOnlyList<Customer> GetAll();

    IReadOnlyList<Customer> Search(string keyword);

    int Add(Customer customer);

    void Update(Customer customer);

    void Delete(int customerId);
}
