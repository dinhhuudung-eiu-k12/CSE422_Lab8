using FitnessCenter.Domain.Enums;
using FitnessCenter.Domain.Exceptions;

namespace FitnessCenter.Domain.Entities;

public sealed class Payment : BaseEntity
{
    public int MemberId { get; private set; }
    public Member? Member { get; private set; }
    public PlanType PlanType { get; private set; }
    public int DurationMonths { get; private set; }
    public decimal BaseAmount { get; private set; }
    public decimal DiscountAmount { get; private set; }
    public decimal FinalAmount { get; private set; }
    public string AppliedRule { get; private set; } = string.Empty;
    public DateTime PaidAtUtc { get; private set; }
    public PaymentStatus Status { get; private set; }

    private Payment()
    {
    }

    public Payment(
        int memberId,
        PlanType planType,
        int durationMonths,
        decimal baseAmount,
        decimal discountAmount,
        decimal finalAmount,
        string appliedRule)
    {
        if (memberId <= 0)
        {
            throw new DomainValidationException("A valid member is required for payment.");
        }

        if (durationMonths <= 0)
        {
            throw new DomainValidationException("Payment duration must be at least 1 month.");
        }

        if (baseAmount < 0 || discountAmount < 0 || finalAmount < 0)
        {
            throw new DomainValidationException("Payment amounts cannot be negative.");
        }

        MemberId = memberId;
        PlanType = planType;
        DurationMonths = durationMonths;
        BaseAmount = baseAmount;
        DiscountAmount = discountAmount;
        FinalAmount = finalAmount;
        AppliedRule = string.IsNullOrWhiteSpace(appliedRule) ? "Standard" : appliedRule.Trim();
        PaidAtUtc = DateTime.UtcNow;
        Status = PaymentStatus.Completed;
    }

    public void MarkFailed()
    {
        Status = PaymentStatus.Failed;
    }

    public void MarkCompleted()
    {
        Status = PaymentStatus.Completed;
        PaidAtUtc = DateTime.UtcNow;
    }
}
