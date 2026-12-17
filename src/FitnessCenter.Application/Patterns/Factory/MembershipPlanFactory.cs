using FitnessCenter.Domain.Enums;
using FitnessCenter.Domain.Plans;

namespace FitnessCenter.Application.Patterns.Factory;

public abstract class MembershipPlanCreator
{
    public abstract PlanType SupportedPlanType { get; }
    public abstract MembershipPlan CreatePlan();
}

public sealed class BasicPlanCreator : MembershipPlanCreator
{
    public override PlanType SupportedPlanType => PlanType.Basic;
    public override MembershipPlan CreatePlan() => new BasicPlan();
}

public sealed class StandardPlanCreator : MembershipPlanCreator
{
    public override PlanType SupportedPlanType => PlanType.Standard;
    public override MembershipPlan CreatePlan() => new StandardPlan();
}

public sealed class VipPlanCreator : MembershipPlanCreator
{
    public override PlanType SupportedPlanType => PlanType.Vip;
    public override MembershipPlan CreatePlan() => new VipPlan();
}

public interface IMembershipPlanFactory
{
    MembershipPlan Create(PlanType planType);
    IReadOnlyList<MembershipPlan> CreateAll();
}

public sealed class MembershipPlanFactory : IMembershipPlanFactory
{
    private readonly Dictionary<PlanType, MembershipPlanCreator> _creators;

    public MembershipPlanFactory(IEnumerable<MembershipPlanCreator> creators)
    {
        _creators = creators.ToDictionary(c => c.SupportedPlanType);
    }

    public MembershipPlan Create(PlanType planType)
    {
        if (!_creators.TryGetValue(planType, out MembershipPlanCreator? creator))
        {
            throw new ArgumentOutOfRangeException(nameof(planType), $"No creator registered for plan type '{planType}'.");
        }

        return creator.CreatePlan();
    }

    public IReadOnlyList<MembershipPlan> CreateAll()
    {
        return _creators.Values.Select(c => c.CreatePlan()).ToList();
    }
}
