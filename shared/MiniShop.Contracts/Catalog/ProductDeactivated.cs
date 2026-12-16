namespace Catalog.Api.Events;

public record ProductDeactivated(
    Guid EventId,
    DateTime OccurredAtUtc,
    Guid ProductId);
