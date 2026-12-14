using Identity.Api.Abstractions;

namespace Identity.Api.Events;

public record UserRegistered(
    Guid EventId,
    DateTime OccurredAtUtc,
    Guid UserId,
    string Email,
    string FullName,
    string Role) : IDomainEvent;
