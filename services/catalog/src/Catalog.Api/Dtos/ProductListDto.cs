namespace Catalog.Api.Dtos;

public record ProductListDto(
    IReadOnlyList<ProductDto> Items,
    int Page,
    int PageSize,
    int TotalCount);
