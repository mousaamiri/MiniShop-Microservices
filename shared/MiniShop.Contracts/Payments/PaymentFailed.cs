namespace MiniShop.Contracts.Payments;

public sealed record PaymentFailed(
    Guid EventId,
    DateTime OccurredAtUtc,
    Guid PaymentId,
    Guid OrderId,
    Guid UserId,
    decimal Amount,
    string Reason);
