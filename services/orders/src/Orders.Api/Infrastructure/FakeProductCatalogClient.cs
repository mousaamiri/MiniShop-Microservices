using Orders.Api.Abstractions;

namespace Orders.Api.Infrastructure;

public class FakeProductCatalogClient : IProductCatalogClient
{
    public Task<ProductInfo?> GetProductAsync(Guid productId, CancellationToken cancellationToken)
    {
        if (productId == Guid.Empty)
        {
            return Task.FromResult<ProductInfo?>(null);
        }

        var price = 10m + (productId.ToByteArray()[0] % 90);
        var product = new ProductInfo(
            productId,
            $"Fake Product {productId.ToString()[..8]}",
            price,
            IsAvailable: true);

        return Task.FromResult<ProductInfo?>(product);
    }
}
