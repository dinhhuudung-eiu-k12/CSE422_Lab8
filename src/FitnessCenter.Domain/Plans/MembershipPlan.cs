using FitnessCenter.Domain.Enums;

namespace FitnessCenter.Domain.Plans;

public abstract class MembershipPlan
{
    public abstract PlanType PlanType { get; }
    public abstract string Name { get; }
    public abstract decimal MonthlyFee { get; }
    public abstract int? MaxClassesPerMonth { get; }

    public virtual bool CanBookAdditionalClass(int activeMonthlyBookings)
    {
        if (MaxClassesPerMonth is null)
        {
            return true;
        }

        return activeMonthlyBookings < MaxClassesPerMonth.Value;
    }

    public virtual decimal CalculateBaseFee(int durationMonths)
    {
        if (durationMonths <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(durationMonths), "Duration must be at least 1 month.");
        }

        return MonthlyFee * durationMonths;
    }
}

public sealed class BasicPlan : MembershipPlan
{
    public override PlanType PlanType => PlanType.Basic;
    public override string Name => "Basic";
    public override decimal MonthlyFee => 500_000m;
    public override int? MaxClassesPerMonth => 8;
}

public sealed class StandardPlan : MembershipPlan
{
    public override PlanType PlanType => PlanType.Standard;
    public override string Name => "Standard";
    public override decimal MonthlyFee => 800_000m;
    public override int? MaxClassesPerMonth => 16;
}

public sealed class VipPlan : MembershipPlan
{
    public override PlanType PlanType => PlanType.Vip;
    public override string Name => "VIP";
    public override decimal MonthlyFee => 1_500_000m;
    public override int? MaxClassesPerMonth => null;

    public override bool CanBookAdditionalClass(int activeMonthlyBookings)
    {
        return true;
    }
}
