using Payments.Api.Abstractions;

namespace Payments.Api.Infrastructure;

public sealed class FakePaymentGateway : IPaymentGateway
{
    public Task<PaymentGatewayResult> ChargeAsync(
        Guid paymentId,
        decimal amount,
        bool simulateFailure,
        CancellationToken cancellationToken)
    {
        var result = simulateFailure
            ? new PaymentGatewayResult(false, "Simulated gateway failure.")
            : new PaymentGatewayResult(true, null);

        return Task.FromResult(result);
    }
}
