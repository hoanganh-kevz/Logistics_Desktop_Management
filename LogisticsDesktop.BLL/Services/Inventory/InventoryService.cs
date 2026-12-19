using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using LogisticsDesktop.BLL.Interfaces;
using LogisticsDesktop.DAL.Interfaces;
using LogisticsDesktop.DTO.Models;

namespace LogisticsDesktop.BLL.Services;

public sealed class InventoryService : IInventoryService
{
    private readonly IInventoryRepository _repository;

    public InventoryService(IInventoryRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    /// <summary>Lấy danh sách kho; activeOnly chỉ lấy kho đang hoạt động.</summary>
    public IReadOnlyList<Warehouse> GetWarehouses(bool activeOnly = false) =>
        _repository.GetWarehouses(activeOnly);

    /// <summary>Tạo kho và trả về mã được cấp.</summary>
    public int AddWarehouse(Warehouse warehouse)
    {
        EnsureValid(ValidateWarehouse(warehouse));
        warehouse.Code = warehouse.Code.Trim().ToUpperInvariant();
        warehouse.Name = warehouse.Name.Trim();
        warehouse.Address = warehouse.Address.Trim();
        return _repository.AddWarehouse(warehouse);
    }

    /// <summary>Cập nhật thông tin kho.</summary>
    public void UpdateWarehouse(Warehouse warehouse)
    {
        EnsureValid(ValidateWarehouse(warehouse));
        if (warehouse.Id <= 0)
            throw new ValidationException("Mã kho phải lớn hơn 0 khi cập nhật.");

        warehouse.Code = warehouse.Code.Trim().ToUpperInvariant();
        warehouse.Name = warehouse.Name.Trim();
        warehouse.Address = warehouse.Address.Trim();
        _repository.UpdateWarehouse(warehouse);
    }

    /// <summary>Kiểm tra thông tin kho trước khi lưu.</summary>
    public IReadOnlyList<string> ValidateWarehouse(Warehouse? warehouse)
    {
        var errors = new List<string>();
        if (warehouse is null)
            return new[] { "Thông tin kho không được để trống." };

        ValidateRequiredLength(warehouse.Code, "Mã kho", 20, errors);
        if (!string.IsNullOrWhiteSpace(warehouse.Code) &&
            !Regex.IsMatch(warehouse.Code.Trim(), @"^[\p{L}\p{N}_-]+$", RegexOptions.CultureInvariant))
            errors.Add("Mã kho chỉ được chứa chữ, số, dấu gạch ngang hoặc gạch dưới.");

        ValidateRequiredLength(warehouse.Name, "Tên kho", 100, errors);
        ValidateRequiredLength(warehouse.Address, "Địa chỉ kho", 255, errors);
        return errors.AsReadOnly();
    }

    /// <summary>Lấy mặt hàng theo từ khóa và trạng thái hoạt động.</summary>
    public IReadOnlyList<InventoryItem> GetItems(string? keyword = null, bool activeOnly = false) =>
        _repository.GetItems(keyword, activeOnly);

    /// <summary>Tạo mặt hàng và trả về mã được cấp.</summary>
    public int AddItem(InventoryItem item)
    {
        EnsureValid(ValidateItem(item));
        NormalizeItem(item);
        return _repository.AddItem(item);
    }

    /// <summary>Cập nhật thông tin mặt hàng.</summary>
    public void UpdateItem(InventoryItem item)
    {
        EnsureValid(ValidateItem(item));
        if (item.Id <= 0)
            throw new ValidationException("Mã mặt hàng phải lớn hơn 0 khi cập nhật.");

        NormalizeItem(item);
        _repository.UpdateItem(item);
    }

    /// <summary>Kiểm tra thông tin mặt hàng trước khi lưu.</summary>
    public IReadOnlyList<string> ValidateItem(InventoryItem? item)
    {
        var errors = new List<string>();
        if (item is null)
            return new[] { "Thông tin mặt hàng không được để trống." };

        ValidateRequiredLength(item.SKU, "SKU", 50, errors);
        if (!string.IsNullOrWhiteSpace(item.SKU) &&
            !Regex.IsMatch(item.SKU.Trim(), @"^[\p{L}\p{N}._-]+$", RegexOptions.CultureInvariant))
            errors.Add("SKU chỉ được chứa chữ, số, dấu chấm, gạch ngang hoặc gạch dưới.");

        ValidateRequiredLength(item.Name, "Tên mặt hàng", 150, errors);
        ValidateOptionalLength(item.Category, "Nhóm hàng", 100, errors);
        ValidateRequiredLength(item.Unit, "Đơn vị tính", 20, errors);
        if (item.ReorderLevel < 0 ||
            item.ReorderLevel > 999_999_999_999_999.999m ||
            decimal.Round(item.ReorderLevel, 3) != item.ReorderLevel)
            errors.Add("Mức tồn tối thiểu phải nằm trong khoảng từ 0 đến 999.999.999.999.999,999.");

        return errors.AsReadOnly();
    }

    /// <summary>Lấy số dư tồn kho của một kho theo từ khóa mặt hàng.</summary>
    public IReadOnlyList<InventoryBalance> GetBalances(int warehouseId, string? keyword = null)
    {
        if (warehouseId <= 0)
            throw new ValidationException("Vui lòng chọn kho hợp lệ.");
        return _repository.GetBalances(warehouseId, keyword);
    }

    /// <summary>Lấy lịch sử nhập xuất, có thể lọc theo kho và mặt hàng.</summary>
    public IReadOnlyList<InventoryMovement> GetMovements(int? warehouseId = null, int? itemId = null)
    {
        if (warehouseId is <= 0 || itemId is <= 0)
            throw new ValidationException("Bộ lọc kho hoặc mặt hàng không hợp lệ.");
        return _repository.GetMovements(warehouseId, itemId);
    }

    /// <summary>Ghi phiếu nhập xuất và cập nhật số dư tồn kho.</summary>
    public int RecordMovement(InventoryMovement movement)
    {
        EnsureValid(ValidateMovement(movement));
        movement.ReferenceNumber = $"INV-{DateTime.UtcNow:yyyyMMddHHmmssfff}-{Guid.NewGuid():N}";
        movement.Note = movement.Note?.Trim() ?? string.Empty;
        movement.CreatedBy = movement.CreatedBy.Trim();
        return _repository.RecordMovement(movement);
    }

    /// <summary>Kiểm tra phiếu nhập xuất và số lượng trước khi ghi.</summary>
    public IReadOnlyList<string> ValidateMovement(InventoryMovement? movement)
    {
        var errors = new List<string>();
        if (movement is null)
            return new[] { "Thông tin phiếu kho không được để trống." };

        if (movement.WarehouseId <= 0)
            errors.Add("Vui lòng chọn kho.");
        if (movement.ItemId <= 0)
            errors.Add("Vui lòng chọn mặt hàng.");
        if (!Enum.IsDefined(typeof(InventoryMovementType), movement.Type))
            errors.Add("Loại giao dịch kho không hợp lệ.");
        if (movement.Quantity <= 0 ||
            movement.Quantity > 999_999_999_999_999.999m ||
            decimal.Round(movement.Quantity, 3) != movement.Quantity)
            errors.Add("Số lượng phải lớn hơn 0 và không vượt giới hạn lưu trữ.");
        if (movement.UnitCost < 0 ||
            movement.UnitCost > 9_999_999_999_999_999.99m ||
            decimal.Round(movement.UnitCost, 2) != movement.UnitCost)
            errors.Add("Đơn giá nhập phải từ 0 trở lên và không vượt giới hạn lưu trữ.");
        if ((movement.Note?.Length ?? 0) > 500)
            errors.Add("Ghi chú không được vượt quá 500 ký tự.");
        if (string.IsNullOrWhiteSpace(movement.CreatedBy) || movement.CreatedBy.Trim().Length > 100)
            errors.Add("Tên nhân viên thực hiện là bắt buộc và không quá 100 ký tự.");

        return errors.AsReadOnly();
    }

    private static void NormalizeItem(InventoryItem item)
    {
        item.SKU = item.SKU.Trim().ToUpperInvariant();
        item.Name = item.Name.Trim();
        item.Category = item.Category?.Trim() ?? string.Empty;
        item.Unit = item.Unit.Trim();
    }

    private static void ValidateRequiredLength(string? value, string label, int maxLength, ICollection<string> errors)
    {
        if (value is null || value.Trim().Length == 0)
            errors.Add($"{label} là bắt buộc.");
        else if (value.Trim().Length > maxLength)
            errors.Add($"{label} không được vượt quá {maxLength} ký tự.");
    }

    private static void ValidateOptionalLength(string? value, string label, int maxLength, ICollection<string> errors)
    {
        if ((value?.Trim().Length ?? 0) > maxLength)
            errors.Add($"{label} không được vượt quá {maxLength} ký tự.");
    }

    private static void EnsureValid(IReadOnlyList<string> errors)
    {
        if (errors.Count > 0)
            throw new ValidationException(string.Join(Environment.NewLine, errors));
    }
}
