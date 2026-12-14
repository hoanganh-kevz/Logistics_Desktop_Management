using LogisticsDesktop.DTO.Models;

namespace LogisticsDesktop.DAL.Interfaces;

public interface ICustomerRepository
{
    IReadOnlyList<Customer> GetAll();

    IReadOnlyList<Customer> GetPage(string? keyword, int offset, int pageSize);

    int GetCount(string? keyword);

    IReadOnlyList<Customer> Search(string keyword);

    int Add(Customer customer);

    void Update(Customer customer);

    void Delete(int customerId);
}
