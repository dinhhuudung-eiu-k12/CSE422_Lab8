using FitnessCenter.Application.Interfaces;
using FitnessCenter.Domain.Entities;
using FitnessCenter.Domain.Enums;
using FitnessCenter.Domain.Records;

namespace FitnessCenter.Application.Patterns.Observer;

public interface IClassNotificationObserver
{
    NotificationChannel Channel { get; }
    NotificationMessage Notify(Member member, string subject, string body);
}

public interface IClassNotificationSubject
{
    void Subscribe(IClassNotificationObserver observer);
    void Unsubscribe(IClassNotificationObserver observer);
    IReadOnlyList<NotificationMessage> NotifyAll(IEnumerable<Member> members, string subject, string body);
}

public sealed class EmailNotificationObserver : IClassNotificationObserver
{
    private readonly IFitnessCenterLogger _logger;
    private readonly INotificationLogStore _store;

    public NotificationChannel Channel => NotificationChannel.Email;

    public EmailNotificationObserver(IFitnessCenterLogger logger, INotificationLogStore store)
    {
        _logger = logger;
        _store = store;
    }

    public NotificationMessage Notify(Member member, string subject, string body)
    {
        var message = new NotificationMessage(
            Guid.NewGuid(),
            member.FullName,
            member.Email,
            Channel,
            subject,
            body,
            DateTime.UtcNow);

        _store.Add(message);
        _logger.LogInfo("Observer.Email", $"Sent email to {member.FullName} <{member.Email}>: {subject}");
        return message;
    }
}

public sealed class SmsNotificationObserver : IClassNotificationObserver
{
    private readonly IFitnessCenterLogger _logger;
    private readonly INotificationLogStore _store;

    public NotificationChannel Channel => NotificationChannel.Sms;

    public SmsNotificationObserver(IFitnessCenterLogger logger, INotificationLogStore store)
    {
        _logger = logger;
        _store = store;
    }

    public NotificationMessage Notify(Member member, string subject, string body)
    {
        var message = new NotificationMessage(
            Guid.NewGuid(),
            member.FullName,
            member.PhoneNumber,
            Channel,
            subject,
            body,
            DateTime.UtcNow);

        _store.Add(message);
        _logger.LogInfo("Observer.Sms", $"Sent SMS to {member.FullName} ({member.PhoneNumber}): {subject}");
        return message;
    }
}

public sealed class PushNotificationObserver : IClassNotificationObserver
{
    private readonly IFitnessCenterLogger _logger;
    private readonly INotificationLogStore _store;

    public NotificationChannel Channel => NotificationChannel.Push;

    public PushNotificationObserver(IFitnessCenterLogger logger, INotificationLogStore store)
    {
        _logger = logger;
        _store = store;
    }

    public NotificationMessage Notify(Member member, string subject, string body)
    {
        var message = new NotificationMessage(
            Guid.NewGuid(),
            member.FullName,
            $"device:{member.MemberCode}",
            Channel,
            subject,
            body,
            DateTime.UtcNow);

        _store.Add(message);
        _logger.LogInfo("Observer.Push", $"Sent Push to {member.FullName} [device:{member.MemberCode}]: {subject}");
        return message;
    }
}

public sealed class ClassNotificationDispatcher : IClassNotificationSubject
{
    private readonly List<IClassNotificationObserver> _observers = new();

    public ClassNotificationDispatcher(IEnumerable<IClassNotificationObserver> observers)
    {
        foreach (IClassNotificationObserver observer in observers)
        {
            Subscribe(observer);
        }
    }

    public void Subscribe(IClassNotificationObserver observer)
    {
        if (!_observers.Contains(observer))
        {
            _observers.Add(observer);
        }
    }

    public void Unsubscribe(IClassNotificationObserver observer)
    {
        _observers.Remove(observer);
    }

    public IReadOnlyList<NotificationMessage> NotifyAll(IEnumerable<Member> members, string subject, string body)
    {
        var results = new List<NotificationMessage>();
        foreach (Member member in members)
        {
            foreach (IClassNotificationObserver observer in _observers)
            {
                results.Add(observer.Notify(member, subject, body));
            }
        }

        return results;
    }
}
