using Catalog.Api.Entities;

namespace Catalog.Api.Dtos;

public static class ProductMapper
{
    public static ProductDto ToDto(Product product) => new(
        product.Id,
        product.Name,
        product.Description,
        product.Price,
        product.IsActive,
        product.CreatedAtUtc,
        product.UpdatedAtUtc);
}
