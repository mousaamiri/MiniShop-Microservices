namespace MiniShop.Contracts.Catalog;

public record ProductUpdated(
    Guid EventId,
    DateTime OccurredAtUtc,
    Guid ProductId,
    string Name,
    decimal Price);
