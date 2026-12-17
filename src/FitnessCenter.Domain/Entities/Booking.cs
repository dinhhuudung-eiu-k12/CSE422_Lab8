using FitnessCenter.Domain.Enums;
using FitnessCenter.Domain.Exceptions;

namespace FitnessCenter.Domain.Entities;

public sealed class Booking : BaseEntity
{
    public int MemberId { get; private set; }
    public Member? Member { get; private set; }
    public int FitnessClassId { get; private set; }
    public FitnessClass? FitnessClass { get; private set; }
    public DateTime BookedAtUtc { get; private set; }
    public BookingStatus Status { get; private set; }

    private Booking()
    {
    }

    public Booking(int memberId, int fitnessClassId)
    {
        if (memberId <= 0)
        {
            throw new DomainValidationException("A valid member is required.");
        }

        if (fitnessClassId <= 0)
        {
            throw new DomainValidationException("A valid fitness class is required.");
        }

        MemberId = memberId;
        FitnessClassId = fitnessClassId;
        BookedAtUtc = DateTime.UtcNow;
        Status = BookingStatus.Confirmed;
    }

    public void CancelByMember()
    {
        if (Status != BookingStatus.Confirmed)
        {
            throw new BusinessRuleException("Only confirmed bookings can be cancelled.");
        }

        Status = BookingStatus.CancelledByMember;
    }

    public void CancelDueToClassCancellation()
    {
        Status = BookingStatus.CancelledByClass;
    }

    public bool CountsTowardPlanLimit()
    {
        return Status == BookingStatus.Confirmed;
    }
}
