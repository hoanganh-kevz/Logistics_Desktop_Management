using LogisticsDesktop.DTO.Models;

namespace LogisticsDesktop.DAL.Interfaces;

public interface ICustomerRepository
{
    IReadOnlyList<Customer> GetAll();

    IReadOnlyList<Customer> Search(string keyword);

    int Add(Customer customer);

    void Update(Customer customer);

    void Delete(int customerId);
}
