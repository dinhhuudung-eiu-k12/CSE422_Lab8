using FitnessCenter.Domain.Enums;
using FitnessCenter.Domain.Events;
using FitnessCenter.Domain.Exceptions;
using FitnessCenter.Domain.Interfaces;

namespace FitnessCenter.Domain.Entities;

public sealed class FitnessClass : BaseEntity, ISchedulable
{
    public string ClassCode { get; private set; } = string.Empty;
    public string Title { get; private set; } = string.Empty;
    public int TrainerId { get; private set; }
    public Trainer? Trainer { get; private set; }
    public DateTime StartTime { get; private set; }
    public DateTime EndTime { get; private set; }
    public int Capacity { get; private set; }
    public ClassStatus Status { get; private set; }

    public ICollection<Booking> Bookings { get; private set; } = new List<Booking>();

    public event EventHandler<ClassCancelledEventArgs>? ClassCancelled;
    public event EventHandler<ClassChangedEventArgs>? ClassChanged;

    private FitnessClass()
    {
    }

    public FitnessClass(
        string classCode,
        string title,
        int trainerId,
        DateTime startTime,
        DateTime endTime,
        int capacity)
    {
        UpdateDetails(classCode, title, trainerId, startTime, endTime, capacity, raiseEvent: false);
        Status = ClassStatus.Scheduled;
    }

    public void UpdateDetails(
        string classCode,
        string title,
        int trainerId,
        DateTime startTime,
        DateTime endTime,
        int capacity,
        bool raiseEvent = true)
    {
        if (string.IsNullOrWhiteSpace(classCode))
        {
            throw new DomainValidationException("Class code is required.");
        }

        if (string.IsNullOrWhiteSpace(title))
        {
            throw new DomainValidationException("Class title is required.");
        }

        if (trainerId <= 0)
        {
            throw new DomainValidationException("A valid trainer must be assigned.");
        }

        if (endTime <= startTime)
        {
            throw new DomainValidationException("Class end time must be after start time.");
        }

        if (capacity <= 0)
        {
            throw new DomainValidationException("Class capacity must be greater than zero.");
        }

        string previousSummary = $"{Title} ({StartTime:yyyy-MM-dd HH:mm} - {EndTime:HH:mm})";

        ClassCode = classCode.Trim().ToUpperInvariant();
        Title = title.Trim();
        TrainerId = trainerId;
        StartTime = startTime;
        EndTime = endTime;
        Capacity = capacity;

        if (raiseEvent)
        {
            string changeSummary = $"Updated from {previousSummary} to {Title} ({StartTime:yyyy-MM-dd HH:mm} - {EndTime:HH:mm}).";
            ClassChanged?.Invoke(this, new ClassChangedEventArgs(Id, Title, changeSummary));
        }
    }

    public void Cancel(string reason)
    {
        if (Status == ClassStatus.Cancelled)
        {
            throw new BusinessRuleException("This class is already cancelled.");
        }

        Status = ClassStatus.Cancelled;

        foreach (Booking booking in Bookings.Where(b => b.Status == BookingStatus.Confirmed))
        {
            booking.CancelDueToClassCancellation();
        }

        string finalReason = string.IsNullOrWhiteSpace(reason) ? "Cancelled by fitness center staff." : reason.Trim();
        ClassCancelled?.Invoke(this, new ClassCancelledEventArgs(Id, Title, StartTime, finalReason));
    }

    public int GetConfirmedBookingCount()
    {
        return Bookings.Count(b => b.Status == BookingStatus.Confirmed);
    }

    public bool IsFull()
    {
        return GetConfirmedBookingCount() >= Capacity;
    }

    public bool OverlapsWith(ISchedulable other)
    {
        return StartTime < other.EndTime && other.StartTime < EndTime;
    }
}
