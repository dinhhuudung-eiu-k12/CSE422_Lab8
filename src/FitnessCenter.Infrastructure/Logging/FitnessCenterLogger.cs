using System.Collections.Concurrent;
using FitnessCenter.Application.Interfaces;
using FitnessCenter.Domain.Records;

namespace FitnessCenter.Infrastructure.Logging;

public sealed class FitnessCenterLogger : IFitnessCenterLogger
{
    private const int MaxEntries = 200;
    private readonly ConcurrentQueue<LogEntry> _entries = new();

    public Guid InstanceId { get; } = Guid.NewGuid();

    public void LogInfo(string category, string message)
    {
        Enqueue("INFO", category, message);
    }

    public void LogWarning(string category, string message)
    {
        Enqueue("WARN", category, message);
    }

    public void LogError(string category, string message)
    {
        Enqueue("ERROR", category, message);
    }

    public IReadOnlyList<LogEntry> GetRecentLogs(int maxCount = 100)
    {
        return _entries
            .Reverse()
            .Take(Math.Max(1, maxCount))
            .ToList();
    }

    private void Enqueue(string level, string category, string message)
    {
        var entry = new LogEntry(Guid.NewGuid(), DateTime.UtcNow, level, category, message);
        _entries.Enqueue(entry);

        while (_entries.Count > MaxEntries)
        {
            _entries.TryDequeue(out _);
        }
    }
}

public sealed class InMemoryNotificationLogStore : INotificationLogStore
{
    private const int MaxNotifications = 200;
    private readonly ConcurrentQueue<NotificationMessage> _messages = new();

    public void Add(NotificationMessage message)
    {
        _messages.Enqueue(message);
        while (_messages.Count > MaxNotifications)
        {
            _messages.TryDequeue(out _);
        }
    }

    public IReadOnlyList<NotificationMessage> GetRecent(int maxCount = 100)
    {
        return _messages
            .Reverse()
            .Take(Math.Max(1, maxCount))
            .ToList();
    }
}
