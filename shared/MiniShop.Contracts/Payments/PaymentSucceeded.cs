namespace MiniShop.Contracts.Payments;

public sealed record PaymentSucceeded(
    Guid EventId,
    DateTime OccurredAtUtc,
    Guid PaymentId,
    Guid OrderId,
    Guid UserId,
    decimal Amount);
