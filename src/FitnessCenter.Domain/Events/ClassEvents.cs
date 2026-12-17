namespace FitnessCenter.Domain.Events;

public sealed class ClassCancelledEventArgs : EventArgs
{
    public int FitnessClassId { get; }
    public string ClassTitle { get; }
    public DateTime ScheduledStartTime { get; }
    public string Reason { get; }
    public DateTime CancelledAtUtc { get; }

    public ClassCancelledEventArgs(int fitnessClassId, string classTitle, DateTime scheduledStartTime, string reason)
    {
        FitnessClassId = fitnessClassId;
        ClassTitle = classTitle;
        ScheduledStartTime = scheduledStartTime;
        Reason = reason;
        CancelledAtUtc = DateTime.UtcNow;
    }
}

public sealed class ClassChangedEventArgs : EventArgs
{
    public int FitnessClassId { get; }
    public string ClassTitle { get; }
    public string ChangeSummary { get; }
    public DateTime ChangedAtUtc { get; }

    public ClassChangedEventArgs(int fitnessClassId, string classTitle, string changeSummary)
    {
        FitnessClassId = fitnessClassId;
        ClassTitle = classTitle;
        ChangeSummary = changeSummary;
        ChangedAtUtc = DateTime.UtcNow;
    }
}
