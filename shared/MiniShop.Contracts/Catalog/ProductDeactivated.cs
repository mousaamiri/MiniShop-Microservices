namespace MiniShop.Contracts.Catalog;

public record ProductDeactivated(
    Guid EventId,
    DateTime OccurredAtUtc,
    Guid ProductId);
