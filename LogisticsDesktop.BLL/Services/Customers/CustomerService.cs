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
    private const int MaxSearchLength = 255;
    private const int MaxPageSize = 100;
    private readonly ICustomerRepository _customerRepository;

    public CustomerService(ICustomerRepository customerRepository)
    {
        _customerRepository = customerRepository ?? throw new ArgumentNullException(nameof(customerRepository));
    }

    /// <summary>Lấy toàn bộ khách hàng để tra cứu.</summary>
    public IReadOnlyList<Customer> GetAll() => _customerRepository.GetAll();

    /// <summary>Lấy trang khách hàng theo từ khóa; pageNumber bắt đầu từ 1.</summary>
    public IReadOnlyList<Customer> GetPage(string? keyword, int pageNumber, int pageSize)
    {
        ValidatePaging(pageNumber, pageSize);
        var normalizedKeyword = NormalizeSearchKeyword(keyword);
        var offset = checked((pageNumber - 1) * pageSize);
        return _customerRepository.GetPage(normalizedKeyword, offset, pageSize);
    }

    /// <summary>Đếm bản ghi khớp từ khóa để tính số trang.</summary>
    public int GetCount(string? keyword) => _customerRepository.GetCount(NormalizeSearchKeyword(keyword));

    /// <summary>Tìm khách hàng theo từ khóa.</summary>
    public IReadOnlyList<Customer> Search(string keyword) => _customerRepository.Search(NormalizeSearchKeyword(keyword));

    /// <summary>Kiểm tra rồi tạo khách hàng mới; trả về mã được cấp.</summary>
    public int Add(Customer customer)
    {
        EnsureValid(customer);
        return _customerRepository.Add(customer);
    }

    /// <summary>Kiểm tra rồi cập nhật khách hàng.</summary>
    public void Update(Customer customer)
    {
        EnsureValid(customer);
        if (customer.Id <= 0)
        {
            throw new ValidationException("Mã khách hàng phải lớn hơn 0 khi cập nhật.");
        }

        _customerRepository.Update(customer);
    }

    /// <summary>Xóa khách hàng theo mã khi các ràng buộc cho phép.</summary>
    public void Delete(int customerId)
    {
        if (customerId <= 0)
        {
            throw new ValidationException("Mã khách hàng phải lớn hơn 0 khi xóa.");
        }

        _customerRepository.Delete(customerId);
    }

    /// <summary>Trả về lỗi dữ liệu khách hàng để Form hiển thị trước khi lưu.</summary>
    public IReadOnlyList<string> Validate(Customer? customer)
    {
        var errors = new List<string>();

        if (customer is null)
        {
            errors.Add("Thông tin khách hàng không được để trống.");
            return errors.AsReadOnly();
        }

        ValidateName(customer.FullName, errors);
        ValidatePhone(customer.PhoneNumber, errors);
        ValidateEmail(customer.Email, errors);
        ValidateAddress(customer.Address, errors);
        return errors.AsReadOnly();
    }

    private static void ValidateName(string? name, List<string> errors)
    {
        var fullName = name?.Trim();
        if (fullName is null || fullName.Length == 0)
        {
            errors.Add("Tên khách hàng là bắt buộc.");
        }
        else if (fullName.Length > MaxNameLength)
        {
            errors.Add($"Tên khách hàng không được vượt quá {MaxNameLength} ký tự.");
        }
    }

    private static void ValidatePhone(string? phone, List<string> errors)
    {
        var phoneNumber = phone?.Trim();
        if (phoneNumber is null || phoneNumber.Length == 0)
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
    }

    private static void ValidateEmail(string? value, List<string> errors)
    {
        var email = value?.Trim();
        if (email is { Length: > 0 } && !new EmailAddressAttribute().IsValid(email))
        {
            errors.Add("Địa chỉ email không hợp lệ.");
        }
    }

    private static void ValidateAddress(string? value, List<string> errors)
    {
        var address = value?.Trim();
        if (address is null || address.Length == 0)
        {
            errors.Add("Địa chỉ khách hàng là bắt buộc.");
        }
        else if (address.Length > MaxAddressLength)
        {
            errors.Add($"Địa chỉ khách hàng không được vượt quá {MaxAddressLength} ký tự.");
        }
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

    private void EnsureValid(Customer customer)
    {
        var errors = Validate(customer);
        if (errors.Count > 0)
        {
            throw new ValidationException(string.Join(Environment.NewLine, errors));
        }
    }
}
