using System.ComponentModel.DataAnnotations;
using LogisticsDesktop.BLL.Interfaces;
using LogisticsDesktop.DTO.Models;

namespace LogisticsDesktop.BLL.Services;

public sealed class StandardShippingFeeStrategy : IShippingFeeStrategy
{
    /// <summary>Tính phí tiêu chuẩn theo phí cơ bản và trọng lượng tính cước.</summary>
    public decimal CalculateFee(Order order, IReadOnlyCollection<Package> packages)
    {
        var chargeableWeight = ShippingFeeCalculation.GetChargeableWeight(order, packages);
        return ShippingFeeCalculation.RoundToThousand(ShippingFeeCalculation.BaseFee + chargeableWeight * ShippingFeeCalculation.RatePerKg);
    }
}

public sealed class ExpressShippingFeeStrategy : IShippingFeeStrategy
{
    /// <summary>Tính phí nhanh với hệ số và phụ thu kiện nặng.</summary>
    public decimal CalculateFee(Order order, IReadOnlyCollection<Package> packages)
    {
        var chargeableWeight = ShippingFeeCalculation.GetChargeableWeight(order, packages);
        var baseFee = (ShippingFeeCalculation.BaseFee + chargeableWeight * ShippingFeeCalculation.RatePerKg) * 1.5m;
        var heavyPackageCount = ShippingFeeCalculation.GetHeavyPackageCount(order, packages, thresholdKg: 10m);
        return ShippingFeeCalculation.RoundToThousand(baseFee + (heavyPackageCount * 10_000m));
    }
}

public sealed class InstantShippingFeeStrategy : IShippingFeeStrategy
{
    /// <summary>Tính phí hỏa tốc với hệ số và phụ thu kiện nặng.</summary>
    public decimal CalculateFee(Order order, IReadOnlyCollection<Package> packages)
    {
        var chargeableWeight = ShippingFeeCalculation.GetChargeableWeight(order, packages);
        var baseFee = (ShippingFeeCalculation.BaseFee + chargeableWeight * ShippingFeeCalculation.RatePerKg) * 2m;
        var heavyPackageCount = ShippingFeeCalculation.GetHeavyPackageCount(order, packages, thresholdKg: 5m);
        return ShippingFeeCalculation.RoundToThousand(baseFee + (heavyPackageCount * 20_000m));
    }
}

public sealed class ShippingFeeCalculator : IShippingFeeCalculator
{
    private readonly IReadOnlyDictionary<ShippingServiceType, IShippingFeeStrategy> _strategies;

    public ShippingFeeCalculator()
        : this(new StandardShippingFeeStrategy(), new ExpressShippingFeeStrategy(), new InstantShippingFeeStrategy())
    {
    }

    public ShippingFeeCalculator(
        IShippingFeeStrategy standard,
        IShippingFeeStrategy express,
        IShippingFeeStrategy instant)
    {
        _strategies = new Dictionary<ShippingServiceType, IShippingFeeStrategy>
        {
            [ShippingServiceType.Standard] = standard ?? throw new ArgumentNullException(nameof(standard)),
            [ShippingServiceType.Express] = express ?? throw new ArgumentNullException(nameof(express)),
            [ShippingServiceType.Instant] = instant ?? throw new ArgumentNullException(nameof(instant))
        };
    }

    /// <summary>Chọn chiến lược theo loại dịch vụ của đơn rồi tính phí.</summary>
    public decimal CalculateFee(Order order, IReadOnlyCollection<Package> packages)
    {
        if (order is null) throw new ArgumentNullException(nameof(order));
        if (packages is null) throw new ArgumentNullException(nameof(packages));

        if (!_strategies.TryGetValue(order.ServiceType, out var strategy))
        {
            throw new ValidationException("Loại dịch vụ vận chuyển không hợp lệ.");
        }

        return strategy.CalculateFee(order, packages);
    }
}

internal static class ShippingFeeCalculation
{
    internal const decimal BaseFee = 4_500m;
    internal const decimal RatePerKg = 2_500m;

    /// <summary>Ưu tiên tổng trọng lượng kiện; dùng trọng lượng đơn khi chưa có kiện.</summary>
    internal static decimal GetChargeableWeight(Order order, IReadOnlyCollection<Package> packages)
    {
        var weight = packages.Count > 0
            ? packages.Sum(package => package.ChargeableWeightKg)
            : order.WeightKg ?? 0m;

        if (weight <= 0m)
        {
            throw new ValidationException("Cần có trọng lượng dương hoặc ít nhất một kiện hàng để tính phí.");
        }

        return weight;
    }

    /// <summary>Đếm kiện vượt ngưỡng để tính phụ thu; đơn chưa có kiện được xem là một kiện.</summary>
    internal static int GetHeavyPackageCount(Order order, IReadOnlyCollection<Package> packages, decimal thresholdKg)
    {
        if (packages.Count > 0)
        {
            return packages.Count(package => package.ChargeableWeightKg > thresholdKg);
        }

        return order.WeightKg > thresholdKg ? 1 : 0;
    }

    /// <summary>Làm tròn phí lên nghìn đồng gần nhất.</summary>
    internal static decimal RoundToThousand(decimal amount) =>
        Math.Ceiling(amount / 1_000m) * 1_000m;
}
