using Orders.Api.Entities;

namespace Orders.Api.Dtos;

public static class OrderMapper
{
    public static OrderDto ToDto(Order order) => new()
    {
        Id = order.Id,
        UserId = order.UserId,
        Status = order.Status.ToString(),
        TotalAmount = order.TotalAmount,
        CreatedAtUtc = order.CreatedAtUtc,
        Items = order.Items.Select(ToDto).ToList()
    };

    public static OrderItemDto ToDto(OrderItem item) => new()
    {
        Id = item.Id,
        ProductId = item.ProductId,
        ProductName = item.ProductName,
        UnitPrice = item.UnitPrice,
        Quantity = item.Quantity
    };
}
