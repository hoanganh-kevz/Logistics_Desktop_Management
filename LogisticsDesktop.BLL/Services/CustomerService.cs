using LogisticsDesktop.BLL.Interfaces;
using LogisticsDesktop.DAL.Interfaces;
using LogisticsDesktop.DTO.Models;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace LogisticsDesktop.BLL.Services;

public sealed class CustomerService : ICustomerService
{
    private const int MaxNameLength = 100;
    private const int MaxAddressLength = 250;
    private readonly ICustomerRepository _customerRepository;

    public CustomerService(ICustomerRepository customerRepository)
    {
        _customerRepository = customerRepository ?? throw new ArgumentNullException(nameof(customerRepository));
    }

    public IReadOnlyList<Customer> GetAll() => _customerRepository.GetAll();

    public IReadOnlyList<Customer> Search(string keyword) => _customerRepository.Search(keyword ?? string.Empty);

    public int Add(Customer customer)
    {
        EnsureValid(customer);
        return _customerRepository.Add(customer);
    }

    public void Update(Customer customer)
    {
        EnsureValid(customer);
        if (customer.Id <= 0)
        {
            throw new ValidationException("Mã khách hàng phải lớn hơn 0 khi cập nhật.");
        }

        _customerRepository.Update(customer);
    }

    public void Delete(int customerId)
    {
        if (customerId <= 0)
        {
            throw new ValidationException("Mã khách hàng phải lớn hơn 0 khi xóa.");
        }

        _customerRepository.Delete(customerId);
    }

    public IReadOnlyList<string> Validate(Customer? customer)
    {
        var errors = new List<string>();

        if (customer is null)
        {
            errors.Add("Thông tin khách hàng không được để trống.");
            return errors.AsReadOnly();
        }

        var fullName = customer.FullName?.Trim();
        if (string.IsNullOrWhiteSpace(fullName))
        {
            errors.Add("Tên khách hàng là bắt buộc.");
        }
        else if (fullName.Length > MaxNameLength)
        {
            errors.Add($"Tên khách hàng không được vượt quá {MaxNameLength} ký tự.");
        }

        var phoneNumber = customer.PhoneNumber?.Trim();
        if (string.IsNullOrWhiteSpace(phoneNumber))
        {
            errors.Add("Số điện thoại là bắt buộc.");
        }
        else
        {
            var digitCount = phoneNumber.Count(char.IsDigit);
            var hasValidFormat = Regex.IsMatch(phoneNumber, @"^\+?[\d\s().-]+$", RegexOptions.CultureInvariant);
            if (!hasValidFormat || digitCount is < 8 or > 15)
            {
                errors.Add("Số điện thoại chỉ được chứa chữ số và dấu phân cách hợp lệ, gồm từ 8 đến 15 chữ số.");
            }
        }

        var email = customer.Email?.Trim();
        if (!string.IsNullOrWhiteSpace(email) && !new EmailAddressAttribute().IsValid(email))
        {
            errors.Add("Địa chỉ email không hợp lệ.");
        }

        var address = customer.Address?.Trim();
        if (string.IsNullOrWhiteSpace(address))
        {
            errors.Add("Địa chỉ khách hàng là bắt buộc.");
        }
        else if (address.Length > MaxAddressLength)
        {
            errors.Add($"Địa chỉ khách hàng không được vượt quá {MaxAddressLength} ký tự.");
        }

        return errors.AsReadOnly();
    }

    private void EnsureValid(Customer customer)
    {
        var errors = Validate(customer);
        if (errors.Count > 0)
        {
            throw new ValidationException(string.Join(Environment.NewLine, errors));
        }
    }
}
