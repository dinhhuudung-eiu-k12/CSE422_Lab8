using FitnessCenter.Application.Interfaces;
using FitnessCenter.Application.Patterns.Observer;
using FitnessCenter.Domain.Entities;
using FitnessCenter.Domain.Enums;
using FitnessCenter.Domain.Exceptions;

namespace FitnessCenter.Application.Services;

public sealed class FitnessClassService : IFitnessClassService
{
    private readonly IFitnessClassRepository _classRepository;
    private readonly IRepository<Trainer> _trainerRepository;
    private readonly IClassNotificationSubject _notificationSubject;
    private readonly IFitnessCenterLogger _logger;

    public FitnessClassService(
        IFitnessClassRepository classRepository,
        IRepository<Trainer> trainerRepository,
        IClassNotificationSubject notificationSubject,
        IFitnessCenterLogger logger)
    {
        _classRepository = classRepository;
        _trainerRepository = trainerRepository;
        _notificationSubject = notificationSubject;
        _logger = logger;
    }

    public Task<IReadOnlyList<FitnessClass>> GetAllClassesAsync(CancellationToken cancellationToken = default)
    {
        return _classRepository.GetAllWithTrainerAndBookingsAsync(cancellationToken);
    }

    public Task<IReadOnlyList<FitnessClass>> FilterClassesAsync(
        int? trainerId,
        DateTime? date,
        CancellationToken cancellationToken = default)
    {
        return _classRepository.FilterAsync(trainerId, date, cancellationToken);
    }

    public Task<FitnessClass?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return _classRepository.GetWithBookingsAndTrainerAsync(id, cancellationToken);
    }

    public async Task<FitnessClass> CreateClassAsync(
        string classCode,
        string title,
        int trainerId,
        DateTime startTime,
        DateTime endTime,
        int capacity,
        CancellationToken cancellationToken = default)
    {
        string normalizedCode = classCode.Trim().ToUpperInvariant();
        if (await _classRepository.ClassCodeExistsAsync(normalizedCode, null, cancellationToken))
        {
            throw new BusinessRuleException($"Class code '{normalizedCode}' already exists.");
        }

        Trainer? trainer = await _trainerRepository.GetByIdAsync(trainerId, cancellationToken);
        if (trainer is null)
        {
            throw new BusinessRuleException($"Trainer with ID {trainerId} was not found.");
        }

        var fitnessClass = new FitnessClass(normalizedCode, title, trainerId, startTime, endTime, capacity);
        await _classRepository.AddAsync(fitnessClass, cancellationToken);
        await _classRepository.SaveChangesAsync(cancellationToken);

        _logger.LogInfo("FitnessClassService", $"Created class {fitnessClass.ClassCode} - {fitnessClass.Title}.");
        return fitnessClass;
    }

    public async Task UpdateClassAsync(
        int id,
        string classCode,
        string title,
        int trainerId,
        DateTime startTime,
        DateTime endTime,
        int capacity,
        CancellationToken cancellationToken = default)
    {
        FitnessClass fitnessClass = await _classRepository.GetWithBookingsAndTrainerAsync(id, cancellationToken)
            ?? throw new BusinessRuleException($"Fitness class with ID {id} was not found.");

        string normalizedCode = classCode.Trim().ToUpperInvariant();
        if (await _classRepository.ClassCodeExistsAsync(normalizedCode, id, cancellationToken))
        {
            throw new BusinessRuleException($"Class code '{normalizedCode}' is already used by another class.");
        }

        Trainer? trainer = await _trainerRepository.GetByIdAsync(trainerId, cancellationToken);
        if (trainer is null)
        {
            throw new BusinessRuleException($"Trainer with ID {trainerId} was not found.");
        }

        List<Member> affectedMembers = fitnessClass.Bookings
            .Where(b => b.Status == BookingStatus.Confirmed && b.Member is not null)
            .Select(b => b.Member!)
            .ToList();

        fitnessClass.ClassChanged += (_, args) =>
        {
            if (affectedMembers.Count > 0)
            {
                _notificationSubject.NotifyAll(
                    affectedMembers,
                    $"Class Updated: {args.ClassTitle}",
                    args.ChangeSummary);
            }
        };

        fitnessClass.UpdateDetails(normalizedCode, title, trainerId, startTime, endTime, capacity, raiseEvent: true);

        await _classRepository.UpdateAsync(fitnessClass, cancellationToken);
        await _classRepository.SaveChangesAsync(cancellationToken);

        _logger.LogInfo("FitnessClassService", $"Updated class {fitnessClass.ClassCode} - {fitnessClass.Title}.");
    }

    public async Task DeleteClassAsync(int id, CancellationToken cancellationToken = default)
    {
        FitnessClass fitnessClass = await _classRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new BusinessRuleException($"Fitness class with ID {id} was not found.");

        await _classRepository.DeleteAsync(fitnessClass, cancellationToken);
        await _classRepository.SaveChangesAsync(cancellationToken);

        _logger.LogWarning("FitnessClassService", $"Deleted class {fitnessClass.ClassCode} - {fitnessClass.Title}.");
    }

    public async Task CancelClassAsync(int id, string reason, CancellationToken cancellationToken = default)
    {
        FitnessClass fitnessClass = await _classRepository.GetWithBookingsAndTrainerAsync(id, cancellationToken)
            ?? throw new BusinessRuleException($"Fitness class with ID {id} was not found.");

        List<Member> affectedMembers = fitnessClass.Bookings
            .Where(b => b.Status == BookingStatus.Confirmed && b.Member is not null)
            .Select(b => b.Member!)
            .ToList();

        fitnessClass.ClassCancelled += (_, args) =>
        {
            _logger.LogWarning(
                "ClassCancelledEvent",
                $"Event raised for class {args.ClassTitle} ({args.ScheduledStartTime:yyyy-MM-dd HH:mm}). Reason: {args.Reason}. Affected members: {affectedMembers.Count}.");

            if (affectedMembers.Count > 0)
            {
                _notificationSubject.NotifyAll(
                    affectedMembers,
                    $"Class Cancelled: {args.ClassTitle}",
                    $"Your class '{args.ClassTitle}' scheduled at {args.ScheduledStartTime:yyyy-MM-dd HH:mm} has been cancelled. Reason: {args.Reason}. This class will not count toward your plan limit.");
            }
        };

        fitnessClass.Cancel(reason);

        await _classRepository.UpdateAsync(fitnessClass, cancellationToken);
        await _classRepository.SaveChangesAsync(cancellationToken);
    }
}
