using LogisticsDesktop.BLL.Interfaces;
using LogisticsDesktop.DAL.Interfaces;
using LogisticsDesktop.DTO.Models;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace LogisticsDesktop.BLL.Services;

public sealed class CustomerService : ICustomerService
{
    // Định nghĩa các hằng số để giới hạn độ dài của các trường thông tin khách hàng.
    private const int MaxNameLength = 100;
    private const int MaxAddressLength = 250;
    private const int MaxSearchLength = 255;
    private const int MaxPageSize = 100;

    // Repository cung cấp các thao tác truy cập dữ liệu khách hàng.
    private readonly ICustomerRepository _customerRepository;

    // Khởi tạo một đối tượng CustomerService với một đối tượng ICustomerRepository được cung cấp. Nếu đối tượng repository là null, sẽ ném ra ArgumentNullException.
    public CustomerService(ICustomerRepository customerRepository)
    {
        _customerRepository = customerRepository ?? throw new ArgumentNullException(nameof(customerRepository));
    }

    // Lấy danh sách tất cả khách hàng từ cơ sở dữ liệu thông qua repository.
    public IReadOnlyList<Customer> GetAll() => _customerRepository.GetAll();

    public IReadOnlyList<Customer> GetPage(string? keyword, int pageNumber, int pageSize)
    {
        ValidatePaging(pageNumber, pageSize);
        var normalizedKeyword = NormalizeSearchKeyword(keyword);
        var offset = checked((pageNumber - 1) * pageSize);
        return _customerRepository.GetPage(normalizedKeyword, offset, pageSize);
    }

    public int GetCount(string? keyword) => _customerRepository.GetCount(NormalizeSearchKeyword(keyword));

    // Tìm kiếm khách hàng dựa trên từ khóa. Nếu từ khóa là null, sẽ được thay thế bằng chuỗi rỗng để tránh lỗi.
    public IReadOnlyList<Customer> Search(string keyword) => _customerRepository.Search(NormalizeSearchKeyword(keyword));

    // Thêm khách hàng sau khi kiểm tra dữ liệu đầu vào.
    public int Add(Customer customer)
    {
        EnsureValid(customer);
        return _customerRepository.Add(customer);
    }

    // Cập nhật khách hàng sau khi kiểm tra dữ liệu đầu vào.
    public void Update(Customer customer)
    {
        EnsureValid(customer);
        if (customer.Id <= 0)
        {
            throw new ValidationException("Mã khách hàng phải lớn hơn 0 khi cập nhật.");
        }

        _customerRepository.Update(customer);
    }

    // Xóa khách hàng theo mã.
    public void Delete(int customerId)
    {
        if (customerId <= 0)
        {
            throw new ValidationException("Mã khách hàng phải lớn hơn 0 khi xóa.");
        }

        _customerRepository.Delete(customerId);
    }

    // Kiểm tra dữ liệu khách hàng và trả về danh sách lỗi nếu dữ liệu chưa hợp lệ.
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

    private static string NormalizeSearchKeyword(string? keyword)
    {
        var normalizedKeyword = keyword?.Trim() ?? string.Empty;
        if (normalizedKeyword.Length > MaxSearchLength)
        {
            throw new ValidationException($"Từ khóa tìm kiếm không được vượt quá {MaxSearchLength} ký tự.");
        }

        return normalizedKeyword;
    }

    private static void ValidatePaging(int pageNumber, int pageSize)
    {
        if (pageNumber < 1)
        {
            throw new ValidationException("Số trang phải lớn hơn hoặc bằng 1.");
        }

        if (pageSize is < 1 or > MaxPageSize)
        {
            throw new ValidationException($"Kích thước trang phải từ 1 đến {MaxPageSize} bản ghi.");
        }
    }

    // Đảm bảo rằng thông tin khách hàng hợp lệ. Nếu không hợp lệ, sẽ ném ra ValidationException với danh sách lỗi.
    private void EnsureValid(Customer customer)
    {
        var errors = Validate(customer);
        if (errors.Count > 0)
        {
            throw new ValidationException(string.Join(Environment.NewLine, errors));
        }
    }
}
