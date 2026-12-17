namespace FitnessCenter.Domain.Enums;

public enum PlanType
{
    Basic = 1,
    Standard = 2,
    Vip = 3
}

public enum ClassStatus
{
    Scheduled = 1,
    Cancelled = 2,
    Completed = 3
}

public enum BookingStatus
{
    Confirmed = 1,
    CancelledByMember = 2,
    CancelledByClass = 3
}

public enum PaymentStatus
{
    Completed = 1,
    Pending = 2,
    Failed = 3
}

public enum NotificationChannel
{
    Email = 1,
    Sms = 2,
    Push = 3
}
