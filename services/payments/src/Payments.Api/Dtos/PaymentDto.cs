namespace Payments.Api.Dtos;

public sealed record PaymentDto(
    Guid Id,
    Guid OrderId,
    Guid UserId,
    decimal Amount,
    string Status,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc);
