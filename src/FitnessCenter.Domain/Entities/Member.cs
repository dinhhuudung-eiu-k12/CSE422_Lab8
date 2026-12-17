using FitnessCenter.Domain.Enums;
using FitnessCenter.Domain.Exceptions;

namespace FitnessCenter.Domain.Entities;

public sealed class Member : Person
{
    public string MemberCode { get; private set; } = string.Empty;
    public PlanType PlanType { get; private set; }
    public DateTime MembershipStartDate { get; private set; }
    public DateTime MembershipEndDate { get; private set; }
    public bool IsActive { get; private set; }

    public ICollection<Booking> Bookings { get; private set; } = new List<Booking>();
    public ICollection<Payment> Payments { get; private set; } = new List<Payment>();

    private Member()
    {
    }

    public Member(
        string memberCode,
        string fullName,
        string email,
        string phoneNumber,
        PlanType planType,
        DateTime membershipStartDate,
        int durationMonths,
        bool isActive = true)
        : base(fullName, email, phoneNumber)
    {
        SetMemberCode(memberCode);
        UpdateMembership(planType, membershipStartDate, durationMonths, isActive);
    }

    public void SetMemberCode(string memberCode)
    {
        if (string.IsNullOrWhiteSpace(memberCode))
        {
            throw new DomainValidationException("Member code is required.");
        }

        MemberCode = memberCode.Trim().ToUpperInvariant();
    }

    public void UpdateMembership(PlanType planType, DateTime membershipStartDate, int durationMonths, bool isActive)
    {
        if (!Enum.IsDefined(planType))
        {
            throw new DomainValidationException("Invalid membership plan type.");
        }

        if (durationMonths <= 0)
        {
            throw new DomainValidationException("Membership duration must be at least 1 month.");
        }

        PlanType = planType;
        MembershipStartDate = membershipStartDate.Date;
        MembershipEndDate = membershipStartDate.Date.AddMonths(durationMonths);
        IsActive = isActive;
    }

    public void UpdateMembershipDates(PlanType planType, DateTime startDate, DateTime endDate, bool isActive)
    {
        if (!Enum.IsDefined(planType))
        {
            throw new DomainValidationException("Invalid membership plan type.");
        }

        if (endDate <= startDate)
        {
            throw new DomainValidationException("Membership end date must be after start date.");
        }

        PlanType = planType;
        MembershipStartDate = startDate.Date;
        MembershipEndDate = endDate.Date;
        IsActive = isActive;
    }

    public bool IsMembershipActiveOn(DateTime date)
    {
        return IsActive && date.Date >= MembershipStartDate.Date && date.Date <= MembershipEndDate.Date;
    }

    public void Deactivate()
    {
        IsActive = false;
    }

    public void Activate()
    {
        IsActive = true;
    }
}
