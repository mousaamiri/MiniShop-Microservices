namespace Orders.Api.Services;

public class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message)
    {
    }
}

public class ForbiddenException : Exception
{
    public ForbiddenException(string message) : base(message)
    {
    }
}

public class InvalidOrderStateException : Exception
{
    public InvalidOrderStateException(string message) : base(message)
    {
    }
}

public class ProductUnavailableException : Exception
{
    public ProductUnavailableException(Guid productId)
        : base($"Product '{productId}' is unknown or not available.")
    {
        ProductId = productId;
    }

    public Guid ProductId { get; }
}
