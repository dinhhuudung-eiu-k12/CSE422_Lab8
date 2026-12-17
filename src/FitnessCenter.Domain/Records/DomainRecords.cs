using FitnessCenter.Domain.Enums;

namespace FitnessCenter.Domain.Records;

public sealed record FeeBreakdown(
    decimal BaseAmount,
    decimal DiscountRate,
    decimal DiscountAmount,
    decimal FinalAmount,
    string AppliedRule);

public sealed record NotificationMessage(
    Guid Id,
    string RecipientName,
    string RecipientContact,
    NotificationChannel Channel,
    string Subject,
    string Body,
    DateTime SentAtUtc);
