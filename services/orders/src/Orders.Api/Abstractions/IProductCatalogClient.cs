namespace Orders.Api.Abstractions;

public sealed record ProductInfo(Guid Id, string Name, decimal Price, bool IsAvailable);

public interface IProductCatalogClient
{
    Task<ProductInfo?> GetProductAsync(Guid productId, CancellationToken cancellationToken);
}
