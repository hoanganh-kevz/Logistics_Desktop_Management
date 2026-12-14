using System.ComponentModel.DataAnnotations;
using LogisticsDesktop.BLL.Interfaces;
using LogisticsDesktop.DTO.Models;

namespace LogisticsDesktop.BLL.Services;

public sealed class StandardShippingFeeStrategy : IShippingFeeStrategy
{
    public decimal CalculateFee(Order order, IReadOnlyCollection<Package> packages)
    {
        var chargeableWeight = ShippingFeeCalculation.GetChargeableWeight(order, packages);
        return ShippingFeeCalculation.RoundToThousand(ShippingFeeCalculation.BaseFee + chargeableWeight * ShippingFeeCalculation.RatePerKg);
    }
}

public sealed class ExpressShippingFeeStrategy : IShippingFeeStrategy
{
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

    public decimal CalculateFee(Order order, IReadOnlyCollection<Package> packages)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(packages);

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

    internal static int GetHeavyPackageCount(Order order, IReadOnlyCollection<Package> packages, decimal thresholdKg)
    {
        if (packages.Count > 0)
        {
            return packages.Count(package => package.ChargeableWeightKg > thresholdKg);
        }

        return order.WeightKg > thresholdKg ? 1 : 0;
    }

    internal static decimal RoundToThousand(decimal amount) =>
        Math.Ceiling(amount / 1_000m) * 1_000m;
}
