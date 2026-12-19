using LogisticsDesktop.BLL.Interfaces;
using LogisticsDesktop.DAL.Interfaces;
using LogisticsDesktop.DTO.Models;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace LogisticsDesktop.BLL.Services;

public sealed class DriverService : IDriverService
{
    private const int MaxNameLength = 100;
    private const int MaxPhoneLength = 20;
    private const int MaxLicenseLength = 50;

    private readonly IDriverRepository _driverRepository;

    public DriverService(IDriverRepository driverRepository)
    {
        _driverRepository = driverRepository
            ?? throw new ArgumentNullException(nameof(driverRepository));
    }

    /// <summary>Lấy toàn bộ tài xế để tra cứu.</summary>
    public IReadOnlyList<Driver> GetAll() => _driverRepository.GetAll();

    /// <summary>Tìm tài xế theo từ khóa.</summary>
    public IReadOnlyList<Driver> Search(string keyword) =>
        _driverRepository.Search(keyword ?? string.Empty);

    /// <summary>Kiểm tra rồi tạo tài xế mới; trả về mã được cấp.</summary>
    public int Add(Driver driver)
    {
        EnsureValid(driver);
        return _driverRepository.Add(driver);
    }

    /// <summary>Kiểm tra rồi cập nhật tài xế.</summary>
    public void Update(Driver driver)
    {
        EnsureValid(driver);
        if (driver.Id <= 0)
        {
            throw new ValidationException("Mã tài xế phải lớn hơn 0 khi cập nhật.");
        }

        _driverRepository.Update(driver);
    }

    /// <summary>Xóa tài xế theo mã khi các ràng buộc cho phép.</summary>
    public void Delete(int driverId)
    {
        if (driverId <= 0)
        {
            throw new ValidationException("Mã tài xế phải lớn hơn 0 khi xóa.");
        }

        _driverRepository.Delete(driverId);
    }

    /// <summary>Kiểm tra dữ liệu đầu vào và trả về danh sách lỗi để giao diện hiển thị.</summary>
    public IReadOnlyList<string> Validate(Driver? driver)
    {
        var errors = new List<string>();

        if (driver is null)
        {
            errors.Add("Thông tin tài xế không được để trống.");
            return errors.AsReadOnly();
        }

        ValidateName(driver.FullName, errors);
        ValidatePhone(driver.PhoneNumber, errors);
        ValidateLicense(driver.LicenseNumber, errors);
        return errors.AsReadOnly();
    }

    private static void ValidateName(string? name, List<string> errors)
    {
        var fullName = name?.Trim();
        if (fullName is null || fullName.Length == 0)
        {
            errors.Add("Tên tài xế là bắt buộc.");
        }
        else if (fullName.Length > MaxNameLength)
        {
            errors.Add($"Tên tài xế không được vượt quá {MaxNameLength} ký tự.");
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
            var validFormat = Regex.IsMatch(
                phoneNumber,
                @"^\+?[\d\s().-]+$",
                RegexOptions.CultureInvariant);

            if (!validFormat || digitCount is < 8 or > 15)
            {
                errors.Add("Số điện thoại phải có từ 8 đến 15 chữ số và chỉ chứa các dấu phân cách hợp lệ.");
            }

            if (phoneNumber.Length > MaxPhoneLength)
            {
                errors.Add($"Số điện thoại không được vượt quá {MaxPhoneLength} ký tự.");
            }
        }
    }

    private static void ValidateLicense(string? license, List<string> errors)
    {
        var licenseNumber = license?.Trim();
        if (licenseNumber is null || licenseNumber.Length == 0)
        {
            errors.Add("Số bằng lái là bắt buộc.");
        }
        else if (licenseNumber.Length > MaxLicenseLength)
        {
            errors.Add($"Số bằng lái không được vượt quá {MaxLicenseLength} ký tự.");
        }
    }

    private void EnsureValid(Driver driver)
    {
        var errors = Validate(driver);
        if (errors.Count > 0)
        {
            throw new ValidationException(string.Join(Environment.NewLine, errors));
        }
    }
}
