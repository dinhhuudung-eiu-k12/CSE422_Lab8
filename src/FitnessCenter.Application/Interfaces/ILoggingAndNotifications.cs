using FitnessCenter.Domain.Records;

namespace FitnessCenter.Application.Interfaces;

public sealed record LogEntry(
    Guid Id,
    DateTime TimestampUtc,
    string Level,
    string Category,
    string Message);

public interface IFitnessCenterLogger
{
    Guid InstanceId { get; }
    void LogInfo(string category, string message);
    void LogWarning(string category, string message);
    void LogError(string category, string message);
    IReadOnlyList<LogEntry> GetRecentLogs(int maxCount = 100);
}

public interface INotificationLogStore
{
    void Add(NotificationMessage message);
    IReadOnlyList<NotificationMessage> GetRecent(int maxCount = 100);
}
