using FitnessCenter.Application.Interfaces;
using FitnessCenter.Application.Patterns.Factory;
using FitnessCenter.Domain.Enums;
using FitnessCenter.Domain.Plans;
using FitnessCenter.Domain.Records;

namespace FitnessCenter.Application.Patterns.Strategy;

public interface IDiscountStrategy
{
    string Name { get; }
    decimal CalculateDiscountRate(MembershipPlan plan, int durationMonths);
}

public sealed class StandardDurationDiscountStrategy : IDiscountStrategy
{
    public string Name => "Standard";

    public decimal CalculateDiscountRate(MembershipPlan plan, int durationMonths)
    {
        return durationMonths switch
        {
            >= 12 => 0.15m,
            >= 6 => 0.10m,
            >= 3 => 0.05m,
            _ => 0m
        };
    }
}

public sealed class SeasonalPromotionDiscountStrategy : IDiscountStrategy
{
    private readonly StandardDurationDiscountStrategy _standardStrategy = new();

    public string Name => "SeasonalPromo";

    public decimal CalculateDiscountRate(MembershipPlan plan, int durationMonths)
    {
        decimal baseDiscount = _standardStrategy.CalculateDiscountRate(plan, durationMonths);
        decimal promotionalBonus = durationMonths >= 3 ? 0.05m : 0.02m;
        return Math.Min(0.25m, baseDiscount + promotionalBonus);
    }
}

public sealed class NoDiscountStrategy : IDiscountStrategy
{
    public string Name => "None";

    public decimal CalculateDiscountRate(MembershipPlan plan, int durationMonths)
    {
        return 0m;
    }
}

public sealed class FeeCalculationService : IFeeCalculationService
{
    private readonly IMembershipPlanFactory _planFactory;
    private readonly Dictionary<string, IDiscountStrategy> _strategies;

    public FeeCalculationService(IMembershipPlanFactory planFactory, IEnumerable<IDiscountStrategy> strategies)
    {
        _planFactory = planFactory;
        _strategies = strategies.ToDictionary(s => s.Name, StringComparer.OrdinalIgnoreCase);
    }

    public FeeBreakdown CalculateFee(PlanType planType, int durationMonths, string? discountStrategyName = null)
    {
        if (durationMonths <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(durationMonths), "Duration must be at least 1 month.");
        }

        MembershipPlan plan = _planFactory.Create(planType);
        string selectedKey = string.IsNullOrWhiteSpace(discountStrategyName) ? "Standard" : discountStrategyName.Trim();

        if (!_strategies.TryGetValue(selectedKey, out IDiscountStrategy? strategy))
        {
            throw new ArgumentException($"Discount strategy '{selectedKey}' is not registered.", nameof(discountStrategyName));
        }

        decimal baseAmount = plan.CalculateBaseFee(durationMonths);
        decimal discountRate = strategy.CalculateDiscountRate(plan, durationMonths);
        decimal discountAmount = baseAmount * discountRate;
        decimal finalAmount = baseAmount - discountAmount;

        return new FeeBreakdown(baseAmount, discountRate, discountAmount, finalAmount, strategy.Name);
    }

    public IReadOnlyList<string> GetAvailableStrategyNames()
    {
        return _strategies.Keys.OrderBy(k => k).ToList();
    }
}
