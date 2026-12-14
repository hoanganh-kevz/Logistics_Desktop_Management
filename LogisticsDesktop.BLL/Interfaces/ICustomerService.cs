using LogisticsDesktop.DTO.Models;

namespace LogisticsDesktop.BLL.Interfaces;

// Khai báo các thao tác quản lý khách hàng mà lớp dịch vụ cung cấp.
public interface ICustomerService
{
    IReadOnlyList<string> Validate(Customer? customer);

    IReadOnlyList<Customer> GetAll();

    IReadOnlyList<Customer> GetPage(string? keyword, int pageNumber, int pageSize);

    int GetCount(string? keyword);

    IReadOnlyList<Customer> Search(string keyword);

    int Add(Customer customer);

    void Update(Customer customer);

    void Delete(int customerId);
}
