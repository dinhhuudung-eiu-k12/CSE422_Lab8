namespace FitnessCenter.Domain.CleanCode;

public enum MembershipTier
{
    Basic = 1,
    Standard = 2,
    Vip = 3
}

public sealed class MembershipFeeCalculator
{
    private const decimal BasicMonthlyRate = 500_000m;
    private const decimal StandardMonthlyRate = 800_000m;
    private const decimal VipMonthlyRate = 1_500_000m;

    private const int ThreeMonthThreshold = 3;
    private const int SixMonthThreshold = 6;
    private const int TwelveMonthThreshold = 12;

    private const decimal ThreeToFiveMonthsDiscountRate = 0.05m;
    private const decimal SixToElevenMonthsDiscountRate = 0.10m;
    private const decimal TwelveOrMoreMonthsDiscountRate = 0.15m;

    private readonly List<string> _memberNames = new();

    public IReadOnlyList<string> MemberNames => _memberNames.AsReadOnly();

    public void AddMemberName(string memberName)
    {
        if (string.IsNullOrWhiteSpace(memberName))
        {
            throw new ArgumentException("Member name cannot be empty.", nameof(memberName));
        }

        _memberNames.Add(memberName.Trim());
    }

    public decimal CalculateTotalFee(MembershipTier tier, int durationMonths)
    {
        if (durationMonths <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(durationMonths), "Duration must be at least 1 month.");
        }

        decimal monthlyRate = GetMonthlyRate(tier);
        decimal baseFee = monthlyRate * durationMonths;
        decimal discountRate = GetDiscountRate(durationMonths);

        return baseFee * (1m - discountRate);
    }

    private static decimal GetMonthlyRate(MembershipTier tier)
    {
        return tier switch
        {
            MembershipTier.Basic => BasicMonthlyRate,
            MembershipTier.Standard => StandardMonthlyRate,
            MembershipTier.Vip => VipMonthlyRate,
            _ => throw new ArgumentOutOfRangeException(nameof(tier), "Unsupported membership tier.")
        };
    }

    private static decimal GetDiscountRate(int durationMonths)
    {
        return durationMonths switch
        {
            >= TwelveMonthThreshold => TwelveOrMoreMonthsDiscountRate,
            >= SixMonthThreshold => SixToElevenMonthsDiscountRate,
            >= ThreeMonthThreshold => ThreeToFiveMonthsDiscountRate,
            _ => 0m
        };
    }
}
