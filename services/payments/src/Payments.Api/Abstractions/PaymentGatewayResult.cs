namespace Payments.Api.Abstractions;

public sealed record PaymentGatewayResult(bool Success, string? FailureReason);
