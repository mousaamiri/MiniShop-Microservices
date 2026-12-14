using System.ComponentModel.DataAnnotations;

namespace Payments.Api.Dtos;

public sealed class CreatePaymentRequest
{
    [NotEmptyGuid(ErrorMessage = "OrderId must be a non-empty GUID.")]
    public Guid OrderId { get; set; }

    [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than zero.")]
    public decimal Amount { get; set; }
}
