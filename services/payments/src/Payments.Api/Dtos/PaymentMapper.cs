using Payments.Api.Entities;

namespace Payments.Api.Dtos;

public static class PaymentMapper
{
    public static PaymentDto ToDto(Payment payment) => new(
        payment.Id,
        payment.OrderId,
        payment.UserId,
        payment.Amount,
        payment.Status.ToString(),
        payment.CreatedAtUtc,
        payment.UpdatedAtUtc);

    public static IReadOnlyList<PaymentDto> ToDtoList(IEnumerable<Payment> payments) =>
        payments.Select(ToDto).ToList();
}
