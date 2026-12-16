namespace MiniShop.Contracts.Identity;

public record UserRegistered(
    Guid EventId,
    DateTime OccurredAtUtc,
    Guid UserId,
    string Email,
    string FullName,
    string Role);
