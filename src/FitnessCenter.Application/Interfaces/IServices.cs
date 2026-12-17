using FitnessCenter.Domain.Entities;
using FitnessCenter.Domain.Enums;
using FitnessCenter.Domain.Records;

namespace FitnessCenter.Application.Interfaces;

public interface IFeeCalculationService
{
    FeeBreakdown CalculateFee(PlanType planType, int durationMonths, string? discountStrategyName = null);
    IReadOnlyList<string> GetAvailableStrategyNames();
}

public interface IMemberService
{
    Task<IReadOnlyList<Member>> GetMembersAsync(string? searchQuery = null, CancellationToken cancellationToken = default);
    Task<Member?> GetMemberByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Member> CreateMemberAsync(
        string memberCode,
        string fullName,
        string email,
        string phoneNumber,
        PlanType planType,
        DateTime startDate,
        int durationMonths,
        string? discountStrategyName = null,
        CancellationToken cancellationToken = default);
    Task UpdateMemberAsync(
        int id,
        string memberCode,
        string fullName,
        string email,
        string phoneNumber,
        PlanType planType,
        DateTime startDate,
        DateTime endDate,
        bool isActive,
        CancellationToken cancellationToken = default);
    Task DeleteMemberAsync(int id, CancellationToken cancellationToken = default);
}

public interface ITrainerService
{
    Task<IReadOnlyList<Trainer>> GetAllTrainersAsync(CancellationToken cancellationToken = default);
    Task<Trainer?> GetTrainerByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Trainer> CreateTrainerAsync(
        string fullName,
        string email,
        string phoneNumber,
        string specialization,
        string certificationCode,
        CancellationToken cancellationToken = default);
}

public interface IFitnessClassService
{
    Task<IReadOnlyList<FitnessClass>> GetAllClassesAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<FitnessClass>> FilterClassesAsync(int? trainerId, DateTime? date, CancellationToken cancellationToken = default);
    Task<FitnessClass?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<FitnessClass> CreateClassAsync(
        string classCode,
        string title,
        int trainerId,
        DateTime startTime,
        DateTime endTime,
        int capacity,
        CancellationToken cancellationToken = default);
    Task UpdateClassAsync(
        int id,
        string classCode,
        string title,
        int trainerId,
        DateTime startTime,
        DateTime endTime,
        int capacity,
        CancellationToken cancellationToken = default);
    Task DeleteClassAsync(int id, CancellationToken cancellationToken = default);
    Task CancelClassAsync(int id, string reason, CancellationToken cancellationToken = default);
}

public interface IClassCacheInvalidator
{
    void InvalidateCache();
}

public interface IBookingService
{
    Task<IReadOnlyList<Booking>> GetAllBookingsAsync(CancellationToken cancellationToken = default);
    Task<Booking> BookClassAsync(int memberId, int fitnessClassId, CancellationToken cancellationToken = default);
    Task CancelBookingAsync(int bookingId, CancellationToken cancellationToken = default);
    Task<int> GetMemberMonthlyBookingCountAsync(int memberId, DateTime targetMonthDate, CancellationToken cancellationToken = default);
}
