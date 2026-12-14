namespace Catalog.Api.Dtos;

public record ProductDto(
    Guid Id,
    string Name,
    string? Description,
    decimal Price,
    bool IsActive,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc);
