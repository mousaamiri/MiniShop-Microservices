namespace MiniShop.Contracts.Orders;

public sealed record OrderPlaced(
    Guid EventId,
    DateTime OccurredAtUtc,
    Guid OrderId,
    Guid UserId,
    decimal TotalAmount,
    int ItemCount)
{
    public static OrderPlaced Create(Guid orderId, Guid userId, decimal totalAmount, int itemCount, TimeProvider timeProvider) =>
        new(Guid.CreateVersion7(), timeProvider.GetUtcNow().UtcDateTime, orderId, userId, totalAmount, itemCount);
}
