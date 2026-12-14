namespace Payments.Api.Abstractions;

public interface IPaymentGateway
{
    Task<PaymentGatewayResult> ChargeAsync(
        Guid paymentId,
        decimal amount,
        bool simulateFailure,
        CancellationToken cancellationToken);
}
