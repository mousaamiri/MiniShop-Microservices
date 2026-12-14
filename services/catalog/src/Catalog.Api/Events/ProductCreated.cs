namespace Catalog.Api.Events;

public record ProductCreated(
    Guid EventId,
    DateTime OccurredAtUtc,
    Guid ProductId,
    string Name,
    decimal Price);
