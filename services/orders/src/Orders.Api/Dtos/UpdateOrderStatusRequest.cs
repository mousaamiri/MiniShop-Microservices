using System.ComponentModel.DataAnnotations;
using Orders.Api.Entities;

namespace Orders.Api.Dtos;

public class UpdateOrderStatusRequest
{
    [Required]
    [EnumDataType(typeof(OrderStatus))]
    public OrderStatus Status { get; set; }
}
