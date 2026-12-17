using FitnessCenter.Application.Interfaces;
using FitnessCenter.Application.Patterns.Factory;
using FitnessCenter.Domain.Entities;
using FitnessCenter.Domain.Enums;
using FitnessCenter.Domain.Exceptions;
using FitnessCenter.Domain.Plans;

namespace FitnessCenter.Application.Services;

public sealed class BookingService : IBookingService
{
    private readonly IBookingRepository _bookingRepository;
    private readonly IMemberRepository _memberRepository;
    private readonly IFitnessClassRepository _classRepository;
    private readonly IMembershipPlanFactory _planFactory;
    private readonly IFitnessCenterLogger _logger;
    private readonly IClassCacheInvalidator? _cacheInvalidator;

    public BookingService(
        IBookingRepository bookingRepository,
        IMemberRepository memberRepository,
        IFitnessClassRepository classRepository,
        IMembershipPlanFactory planFactory,
        IFitnessCenterLogger logger,
        IClassCacheInvalidator? cacheInvalidator = null)
    {
        _bookingRepository = bookingRepository;
        _memberRepository = memberRepository;
        _classRepository = classRepository;
        _planFactory = planFactory;
        _logger = logger;
        _cacheInvalidator = cacheInvalidator;
    }

    public Task<IReadOnlyList<Booking>> GetAllBookingsAsync(CancellationToken cancellationToken = default)
    {
        return _bookingRepository.GetAllWithDetailsAsync(cancellationToken);
    }

    public async Task<Booking> BookClassAsync(int memberId, int fitnessClassId, CancellationToken cancellationToken = default)
    {
        Member member = await _memberRepository.GetByIdAsync(memberId, cancellationToken)
            ?? throw new BusinessRuleException("Selected member does not exist.");

        FitnessClass fitnessClass = await _classRepository.GetWithBookingsAndTrainerAsync(fitnessClassId, cancellationToken)
            ?? throw new BusinessRuleException("Selected fitness class does not exist.");

        if (fitnessClass.Status != ClassStatus.Scheduled)
        {
            throw new BusinessRuleException("Cannot book a class that is cancelled or already completed.");
        }

        if (!member.IsMembershipActiveOn(fitnessClass.StartTime))
        {
            throw new BusinessRuleException("Member's membership is not active for the date of this class.");
        }

        if (fitnessClass.IsFull())
        {
            throw new BusinessRuleException("This fitness class is already full.");
        }

        IReadOnlyList<Booking> memberConfirmedBookings =
            await _bookingRepository.GetMemberConfirmedBookingsAsync(memberId, cancellationToken);

        if (memberConfirmedBookings.Any(b => b.FitnessClassId == fitnessClassId))
        {
            throw new BusinessRuleException("Member has already booked this fitness class.");
        }

        int activeMonthlyBookings = memberConfirmedBookings.Count(b =>
            b.CountsTowardPlanLimit() &&
            b.FitnessClass is not null &&
            b.FitnessClass.Status != ClassStatus.Cancelled &&
            b.FitnessClass.StartTime.Year == fitnessClass.StartTime.Year &&
            b.FitnessClass.StartTime.Month == fitnessClass.StartTime.Month);

        MembershipPlan plan = _planFactory.Create(member.PlanType);
        if (!plan.CanBookAdditionalClass(activeMonthlyBookings))
        {
            throw new BusinessRuleException(
                $"Monthly class limit reached for {plan.Name} plan ({plan.MaxClassesPerMonth} classes/month).");
        }

        bool hasTimeOverlap = memberConfirmedBookings.Any(b =>
            b.FitnessClass is not null &&
            b.FitnessClass.Status == ClassStatus.Scheduled &&
            b.FitnessClass.OverlapsWith(fitnessClass));

        if (hasTimeOverlap)
        {
            throw new BusinessRuleException("This class time overlaps with another confirmed booking for this member.");
        }

        var booking = new Booking(memberId, fitnessClassId);
        await _bookingRepository.AddAsync(booking, cancellationToken);
        await _bookingRepository.SaveChangesAsync(cancellationToken);
        _cacheInvalidator?.InvalidateCache();

        _logger.LogInfo(
            "BookingService",
            $"Member {member.MemberCode} ({member.FullName}) booked class {fitnessClass.ClassCode} ({fitnessClass.Title}).");

        return booking;
    }

    public async Task CancelBookingAsync(int bookingId, CancellationToken cancellationToken = default)
    {
        Booking booking = await _bookingRepository.GetWithDetailsAsync(bookingId, cancellationToken)
            ?? throw new BusinessRuleException($"Booking with ID {bookingId} was not found.");

        booking.CancelByMember();
        await _bookingRepository.UpdateAsync(booking, cancellationToken);
        await _bookingRepository.SaveChangesAsync(cancellationToken);
        _cacheInvalidator?.InvalidateCache();

        _logger.LogInfo(
            "BookingService",
            $"Booking #{booking.Id} for member {booking.Member?.MemberCode} in class {booking.FitnessClass?.ClassCode} was cancelled.");
    }

    public async Task<int> GetMemberMonthlyBookingCountAsync(
        int memberId,
        DateTime targetMonthDate,
        CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Booking> confirmedBookings =
            await _bookingRepository.GetMemberConfirmedBookingsAsync(memberId, cancellationToken);

        return confirmedBookings.Count(b =>
            b.CountsTowardPlanLimit() &&
            b.FitnessClass is not null &&
            b.FitnessClass.Status != ClassStatus.Cancelled &&
            b.FitnessClass.StartTime.Year == targetMonthDate.Year &&
            b.FitnessClass.StartTime.Month == targetMonthDate.Month);
    }
}
