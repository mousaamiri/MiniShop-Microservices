namespace Catalog.Api.Events;

public record ProductUpdated(
    Guid EventId,
    DateTime OccurredAtUtc,
    Guid ProductId,
    string Name,
    decimal Price);
